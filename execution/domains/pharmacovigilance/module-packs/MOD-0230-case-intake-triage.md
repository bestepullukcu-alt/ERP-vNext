---
id: MOD-0230
name: Case Intake & Triage
domain: pharmacovigilance
service: Diten.PvgService
service_port: 5011
shell: tenant
golden_reference: compact
data_mode: server
entity_base: EntityBase
status: ready-for-dev
build_gate: open
revision: 23
approval_status: approved
risk: HIGH
operational_runtime_gate: closed
owner: PVG paket sahibi
branch: feature/pvg/mod-0230-case-intake-triage
started: 2026-08-04
approved: 2026-08-09
target: 2026-08-28
form_field_count: 25
slice: "Slice 1 - intake + triage + route. Archive/void and export are out of scope."
---

# MOD-0230 - Case Intake & Triage

## Revision 23 — onaylı dar ACL kaynak geçişi; ready-for-dev mekanik aday (2026-11-26)

Bu, mevcut MOD-0230 Case Intake & Triage için yeni ürün özelliği olmayan tek test kaynağı düzeltmesi ve bağlı doğrulama metadata'sıdır. Kimlik, 25 alan, compact/server, tenant shell, iş sözleşmeleri ve on iki dilim değişmez; master planda yeni plan kimliği/satırı yaratılmaz. AC-1…AC-44 ve AC-46…AC-50'nin tam fiziksel satırları bayt eşit korunur. Yalnız AC-45 bu yeni dar yöntem ve sekiz negatifle güncellenir; diğer 49 AC ve kanıt alt sınırları yeniden onaylanmış veya tamamlanmış sayılmaz. AC-50 içindeki “unchanged AC-45” ifadesi revision 22 sırasında yapılan tarihsel çapraz referansı anlatır; AC-50 satırı değiştirilmeden korunur, yeni kaynakta bağlı olduğu AC-45 revision 23 metnidir.

PR #460 eski üç dosyalı Windows hazırlığını ve rev22 ürün düzeltmelerini main'e zaten entegre etmiştir. Aşağıda saklanan PREP-WIN/PREP-WEB/WIP taşıma, 27 dosya ve eski hazırlık metinleri tarihsel teslim sözleşmeleridir; yeni WP'de eski patch tekrar uygulanmaz, eski iki harness/guard dosyasına ürün yazım izni verilmez ve eski işler READY'ye çevrilmez. Tarihsel adımların burada tutulması yeni uygulama talimatı değildir. Yeni düzeltmede tek ürün yolu ve tek metot sınırı aşağıdadır.

### Onay ve kapalı kalan kapılar

İnsan dar kapsam onayı `docs/records/decisions/2026-11/pvg-mod0230-acl-source-transition-owner-approval-01.md` @11bbb833150bd7f46f92dc8e980a6411b669f1bd, SHA256 `3af4cf4d6ddde6d24c731aaaae19d31d2e5d1f191609f000c4f7b34fa328fb27` ile verilmiştir. PROPOSAL.md ve ADDENDUM-01.md birlikte benimsenmiştir; iki açıklıkta ek esas alınır. Aynı dar metadata uyumu için yeniden insan kapsam onayı beklenmez. Bu revizyon 23 **ready-for-dev mekanik adayıdır**: status ready-for-dev, build_gate open ve approval_status approved yalnız verilmiş dar insan kapsam onayını yansıtır. Son exact baytların formal inceleme/HIGH ledger/onay kayıtları, normal registered dispatch gate 0 ve ayrı Root kod GO'su henüz yoktur. Bu mekanik promotion herhangi bir işçi READY/GO, VERIFIED/ACCEPTED/Done veya runtime başarısı değildir.

CT kod yazmaz; ayrı yazar ve bağımsız inceleyen kullanılır. Final exact pack/domain/PLAN/SOURCES baytları normal Git sürümüne bağlanır; gerekli author-separate formal/HIGH kayıtları, gerçek DoR/keşif kararları, exact source pack ve ExpectedHEAD, normal HIGH prompt incelemesi ve gerçek registered normal kapı 0 tamamlanır. Ardından Root ayrı ve kapsamı belirli kod GO verir. Üretici pin işi ve sonraki runtime kendi normal kapılarından geçer. Yeni kimlik/FU/ürün scope'u veya teslim dilimi yaratılmaz. DCP/başka modül, auth/grant/seed, ürün host/scanner/store, guard/ledger/CI ve operasyonel açılış bu kararla değişmez. Yeni push/PR/main merge/yayın yetkisi verilmez. Yetki veya ortam yetersizliğinde durulur; sahte PASS, product=false veya başka WP kimliği kullanılmaz.

### Bu revizyonun tek etkin yazım kapsamı

| Alan | Kesin sınır |
|---|---|
| `services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/PvgServiceApiHostTests.cs` | WP-0230-DL12-PREP-WIN-R1: yalnız `Configuration_scan_fails_closed_on_inaccessible_directory` Windows snapshot/restore/doğrulama gövdesi; dosyanın kalanı ve Unix dalı bayt eşit |
| `execution/domains/pharmacovigilance/module-packs/MOD-0230-case-intake-triage.md`, `execution/domains/pharmacovigilance/domain-config.md` | Yalnız aynı onaylı yöntem metadata uyumu; başka 49 AC, kimlik, dilim/kanıt seviyesi veya ürün davranışı değişmez |
| `docs/roadmap/plans/pvg-mod0230-rev22-acceptance-revalidation-01/PLAN.md`, `docs/roadmap/plans/pvg-mod0230-rev22-acceptance-revalidation-01/SOURCES.json` | v4 kaynak/kanıt zinciri; eski v3 @11bbb korunur; ölçülmemiş M′/P′ açık durumda |
| `docs/records/audits/2026-11/pvg-s86-rev22-verification-01/scripts/measure-native.ps1` (yeni dosya / to be created in a later task; Root ağacında yok, P4 dış kaynak yolu) | Bu test işine dahil değil; gerçek M′ oluştuktan sonraki ayrı normal görevde yalnız Main/Tree/PackHash değerleri |

Önceki geniş servis/frontend/CI/ledger listeleri veya PREP yetkileri yeni WP'yi genişletmez. `.antigravity/**`, AGENTS, Gateway/ocelot, CI/ledger/guard, using/helper/fixture/scanner, diğer testler ve üretim kodu korunur. Negatif için scratch izni gerçek ürün kaynağı yazım izni değildir.

Formal inceleyen araç koşulu için ayrıca doğrudan kullanıcı seçimi `docs/records/decisions/2026-11/pvg-mod0230-rev23-codex-review-selection-01.md`, SHA256 `9a2fd1c132ec3287ae0472ed969c59e38115be93769aecafc49877abddf015b9` kaydındadır: resmî inceleme ve HIGH bağımsız son bakış, ayrı geçmişsiz Codex ajanlarıyla yalnız exact S-94 istek + normal ZIP girdisi üzerinden yapılır. Gerçek reviewer codex, ölçülmeyen fiilî model/effort unknown yazılır; Claude çalışmış gibi kayıt yoktur. Bu seçim final bayt incelemesi, formal/approval satırı, registered gate 0 veya kod GO değildir. Kararın final metadata commit'i ve ZIP ref bağı Root tarafından ayrıca ölçülecektir; bu hazırlık Git ref ölçümü yapmaz.

### Kesin Windows metot sözleşmesi

Yalnız `Configuration_scan_fails_closed_on_inaccessible_directory` metodunun Windows snapshot, restore ve doğrulama bölümü değişebilir. Test adı, diğer metotlar, using bloğu, ortak helper, ScanFixture, scanner, üretim hostu ve Unix dalı bayt düzeyinde korunur. Yeni paket, framework, P/Invoke veya genel ACL aracı eklenmez. Mevcut .NET 8 türleri gerektiğinde metot içinde tam adlarıyla kullanılabilir.

Deny uygulanmadan önce özgün Access security descriptor bağımsız binary kopya olarak saklanır. Restore finally içinde yalnız Access bölümüne bu snapshot üzerinden yapılır. Owner, group veya SACL yazılmaz; yeni ayrıcalık istenmez. Hedef, reparse yönlendirmesi bulunmayan testin kendi özel ScanFixture/locked dizinidir. Yalnız mevcut test kimliğinin SID'sine, kalıtım yaymadan ListDirectory deny uygulanır; ReadPermissions/ChangePermissions ve geri yükleme hakkı korunur. Üst, paylaşılan veya genel dizinlerin izinleri değişmez.

Özgün ve geri okunan Access descriptor'larında DACL varlığı, null/boş ayrımı ve RawAcl binary içeriği birebir eşit olmalıdır. Revision, ACE sayısı, sırası, türü, SID, access mask, inheritance/propagation bayrakları ve varsa object/opaque veri bu tam eşliğe dahildir. Sıralayıp küme eşliğine veya tek SID'nin etkili haklarına indirgeme yapılmaz. ControlFlags eşliği zorunludur; yalnız özgünde olmayan `DiscretionaryAclAutoInherited` bitinin 0→1 geçişi açık istisnadır. Tam eşlik veya yalnız bu geçiş kabul edilebilir. AI 1→0, protected P, auto-inherit-request AR, present/defaulted veya başka bit farkı reddedilir; tüm AI/AR/P metnini silme veya bitleri topluca maskeleme yoktur. Başka fark görülürse kapsam genişletilmeden durulur.

### Aynı gerçek assertion bloğunda AI yönlülük ölçümü

Gerçek finally restore sonrasında özgün snapshot ve gerçek re-read descriptor çifti, tam DACL ve ControlFlags denetimlerinin tek fiziksel assertion bloğundan geçer ve başarı zorunludur. Aynı Windows metot gövdesindeki döngü bu aynı bloğu dört zorunlu descriptor vektörü için de kullanır: AI 0→0, 0→1 ve 1→1 kabul; AI 1→0 ret. Yeni helper/metot, using, test veya teori satırı eklenmez. İkinci yerde kopyalanmış karşılaştırma, gerçek çifte özel farklı doğrulama dalı veya vektörlerde ayrı doğrulayıcı yoktur. Gerçek çift önce değerlendirilir; onun hatası özgün assertion/stack ile dışarı çıkar ve beklenen sentetik ret diye tutulmaz.

Her vektör çifti aynı Access descriptor seed'inin birbirinden ve gerçek snapshot/re-read'den bağımsız binary kopyalarıdır; dizi/RawAcl alias'ı yoktur. AI dışındaki bütün control bitleri, DACL presence/null/empty durumu ve tam sıralı RawAcl binary içeriği iki tarafta aynıdır. Yalnız AI değerleri vektöre göre kurulur; AI 1→0 çiftinde tek fark bu bittir. Çiftlerin bağımsızlığı ve yalnız tanımlı AI farkı ortak assertion bloğundan önce doğrulanır. Vektörler OS ACL'ine yazılmaz; gerçek snapshot/re-read değiştirilmez.

Tek ControlFlags Assert.True assertion'ının sabit tanığı PVG_ACL_CONTROL_FLAGS_DIRECTION olur. Kabul bağıntısı: AI dışındaki bütün bitler eşittir ve (özgünde AI=0 veya geri okumada AI=1). AI 1→0 vektöründe yalnız bu aynı gerçek assertion'ın Xunit.Sdk.TrueException sonucu, sabit tanığı ve exact assertion source/stack bağıyla beklenen ret kabul edilir. RawAcl assertion hatası, başka exception veya kurulum hatası bu ret değildir. Beklenen ret gelmezse PVG_ACL_AI_REJECTION_MISSING assertion'ı named testi düşürür. Diğer üç vektörde ve gerçek çiftte herhangi bir exception başarısızlıktır; finally/erişim/temizlik hatası yutulmaz. Beklenen sentetik ret normal named testi intentional mutant RED'e çevirmez; normal hedef/tam süit/restore GREEN yine test exit0 ve known_failures exit0 ister.

İki yön AI maskesi kullanan bozuk karşılaştırma AI 1→0 retini üretmez ve normal named GREEN olamaz. Bu gövde içi dört vektör dokuzuncu derlenen mutant veya yeni test kimliği değildir. Sekiz ayrı derlenen tek kusurlu dış mutant aynen kalır; özellikle 7 gerçek re-read RawAcl bütünlüğünü, 8 gerçek re-read protected bitini aynı ortak blokta reddetmelidir. Vektörler gerçek deny, directory/scanner UnauthorizedAccessException, restore/re-access ve fixture cleanup kanıtının yerine geçmez. Final kaynak incelemesi tek fiziksel blok, bağımsız yalnız-AI çiftler ve değişmeyen test kimliklerini; aynı adayın normal hedef/tam süit GREEN TRX'i tüm zorunlu noktaların tamamlandığını bağlar. Bu hazırlık bu sonuçları ölçmüş değildir.

Hem gerçek `Directory.EnumerateFileSystemEntries(locked).ToArray()` hem gerçek scanner `Scan(fixture.Root)` aynı locked dizinden exact `UnauthorizedAccessException` üretmelidir. Windows yolunda ThrowsAny, skip, erken return, mock denial, IgnoreInaccessible=true veya erişilemez dizini atlama geçmez. Aynı nötr JSON dosyası deny öncesi ve restore sonrası hem listelenir hem gerçek scanner tarafından görülür. Finally hatası yutulmaz; tam DACL/diğer bit eşliği, yeniden erişim ve dış finally'da fixture disposal sonrası özel kökün gerçekten kalkması ayrı zorunlu kontrollerdir. Önceki try assertion'ını finally hatasının maskelemiş olabileceği raporlanır; eski TRX'ten try kontrolleri geçti sonucu çıkarılmaz. Unix chmod/restore/security dalının kaynak eşliği korunur; kaynak eşliği Unix runtime başarısı değildir.

### Aynı final adayda sekiz benzersiz derlenen negatif

| Hedef | Dış scratch'ta tek mutasyon | Gerçek isimli test ve beklenen kırılma | Tarihsel eşleme |
|---|---|---|---|
| 1 | Windows için --nounixsocket koşulsuz eklenir | `Pvg_mongo_launch_arguments_follow_the_host_platform_without_weakening_isolation`: Windows argüman assertion'ı | Eski AC-45/1 |
| 2 | Unix argümanından --nounixsocket düşürülür | Aynı isimli platform-argüman testi: Unix argüman assertion'ı; Unix runtime yerine geçmez | Eski AC-45/2 |
| 3 | ResolveBinary missing/relative korumaları kaldırılır | `Pvg_mongo_test_harness_refuses_port_27017_and_fails_without_mongod`: eksik/göreli binary ret assertion'ı | Eski AC-45/3 |
| 4 | 27017/default-port ret koruması kaldırılır | Aynı isimli Mongo güvenlik testi: port ret assertion'ı; gerçek development Mongo'ya bağlanılmaz | Eski AC-45/4 |
| 5 | Windows deny uygulaması kaldırılır | `Configuration_scan_fails_closed_on_inaccessible_directory`: gerçek dizin UnauthorizedAccessException önkoşulu kırılır | Eski AC-45/5 ve yeni ACL/deny |
| 6 | Gerçek deny dururken scanner fail-open yapılır | Aynı isimli ACL testi: dizin denial önkoşulu gerçek kalır, scanner'ın aynı dizin için exact exception assertion'ı kırılır | Eski AC-45/6 ve yeni ACL/scanner |
| 7 | Restore sonrasında yabancı ACE/access-mask bırakılır | Aynı isimli ACL testi: tam binary RawAcl eşliği assertion'ı kırılır | Yeni ACL/restore içeriği |
| 8 | DACL protected biti yanlış geri yüklenir | Aynı isimli ACL testi: AI dışındaki ControlFlags eşliği assertion'ı kırılır | Yeni ACL/restore protection |

Her hedef ayrı uygulanır ve derlenir; aynı değişmeyen final aday/hash'in GREEN'iyle kaynak, argv, test kimliği, beklenen assertion, gerçek exit ve özgün TRX üzerinden eşlenir. Hedef 5/6'nın iki sözleşmeye eşlenmesi toplamı sekizde tutar; on hedef veya birleşik mutant yoktur. Eski dört Mongo/argüman hedefi otomatik N/A değildir. Derleme, binary eksikliği, kurulum veya rastgele startup hatası mutant RED sayılmaz. Mutasyonlar dış scratch'ta kalır; gerçek işçi kaynağına, eski WIP'e, başarısız M3'e veya commit'e taşınmaz. Harness/guard/scanner yalnız bu negatif ölçüm için scratch'ta değişebilir; gerçek kaynak düzeltmesinin tek metot sınırı genişlemez.

### Doğrulama bütçesi ve gerekli kanıt

Mevcut gerçek kırmızı yeniden üretilmez. Normal kapılardan sonraki kesin düzeltilmiş Windows adayında normal hedef test bir kez, ardından aynı kaynakta tam PVG API Windows süiti bir kez ölçülür. Bu normal/restore GREEN kayıtlarında 0 Failed/0 Skipped ve bütün beklenen test/teori örneklerinde Passed gerekir; mevcut tam API beklentisi 456 testtir, bunun 35'i gerçek Mongo testidir. R4 filtreli 209 sayısı tam suite yerine kullanılamaz. Keşif sayısı/kimlik veya teori örneği azalması ve beklenmeyen skip durdurur. Onaylı sekiz ayrı derlenen intentional mutant RED, normal GREEN'den ayrı sınıftır ve aşağıdaki exact assertion/exit/TRX kuralına göre saklanır; aynı değişmeyen final adayın GREEN/hash bağını taşır. Tam süitteki Mongo testleri gerekçesiz ikinci süite bölünmez; mevcut iki hedef, 35 gerçek Mongo, API ve guard şartları, absolute mevcut DITEN_TEST_MONGOD, fully-qualified/existence retleri, replica-set/transaction, sabit test veritabanı ve tenant izolasyonu ile özel PID/port/data cleanup korunur. Ortak/development 27017 hiç kullanılmaz.

Gerçek son Unix CI mevcut `service-tests.yml` pvg-api/ubuntu-22.04 işinde hedef dahil tam API için 0 Failed/0 Skipped ve aynı job/run-attempt TRX sağlar. Final PR head H, base B ve gerçek checkout C ölçülür. C synthetic merge M ise H doğrudan parents(M) içinde olmalı; gerçek commit/base ilişkisi ve tree(M)==tree(H) kanıtlanmalı, checkout logu ve aynı job TRX bağlanmalıdır. API head_sha veya yorum yeterli değildir. Normal PR kaynak eşliği kanıtlanamıyorsa yalnız mevcut yetkili unfiltered workflow_dispatch ile C==H ve aynı job TRX yolu kullanılabilir; gereksiz ikinci matrix yoktur. Yeni H veya eşitsiz tree eski sonucu geçersiz kılar. Kaynakta Unix dalının değişmediğini okumak gerçek CI yerine geçmez. Yeni CI job/YAML/input/izin, push, PR açma veya main merge yetkisi burada verilmez.

Her gerekli ortamda önceden mevcut uygun SDK/runtime/binary/offline cache ve sahipli özel süreç/port/veri izolasyonu önkontrolle doğrulanır; bütçe ve sahipliği exact prompt'ta bağlanır. Eksikse STOP; indirme/kurulum, atlama, ledger muafiyeti veya başarı varsayımı yoktur. Normal hedef, tam suite ve mutasyonsuz/restore GREEN TRX'leri için gerçek test exit 0, üretim known_failures aracında doğrulanmış suite adıyla gerçek exit 0 ve kapsanan bütün beklenen test/teori örneklerinde Passed, 0 Failed/0 Skipped zorunludur. Onaylı sekiz intentional mutant RED ise farklı bir kanıt sınıfıdır: aynı final adaydan ayrı derlenmiş tek mutasyon, planlanan isimli testte tam beklenen assertion ile hedef FAIL, gerçek test exit 1 ve aynı TRX için üretim known_failures aracının gerçek exit 1 stdout/stderr/ham kaydıyla korunur. Bu intentional RED, GREEN, ürün kabulü veya ledger muafiyeti değildir; ledger değiştirilmez ve FAIL gizlenmez. Mutant koşusunda ilgisiz FAIL, setup/build/binary/start arızası, yanlış assertion/test, beklenmeyen skip ya da test exit 1/known_failures exit 1 bağının eksikliği hedef RED değildir ve STOP olur. known_failures exit 2 veya 3 bütün sınıflarda STOP'tur. Filtreli TRX tam suite kanıtı değildir. Bu güncel v4 ayrımı, aşağıdaki immutable tarihsel v3'ün genel TRX exit 0 ifadesini yalnız normal/restore GREEN için uygular; onaylı intentional RED'e yanlışlıkla GREEN şartı uygulamaz.

Sonraki normal exact kaynak ZIP'i, değişmeyen scripts/known_failures.py ve tests/known-failures.tsv yanında doğrudan sınıflandırıcı girdisi tests/known-failures-items.json dosyasını da aynı final ref'ten extra olarak içermelidir. C Git-LF SHA256 989a917cd54977d4c245c98006d42dad85585c329763085bbe0de50f81694e0d (15614 bayt); içerik değişmez, final ref/ZIP manifestiyle aynı canonical bayt yeniden doğrulanır. CRLF disk raw hash'i canonical pin yerine geçmez. Bu yalnız inceleme girdisini tamamlar; ledger/guard/items içeriği veya 0/1 çıkış sözleşmesi değişmez. Eksik/geçersiz registry/items ve exit2/3 STOP'tur.

Yeni exact iş `WP-0230-DL12-PREP-WIN-R1`, asıl `WP-0230-DL12-PREP-WIN` işine depends_on ile normal hazırlıkta bağlanacaktır; bu mekanik aday kuyruk satırı/READY oluşturmaz. Asıl INTEGRATED korunur. Düzeltmenin bağımsız E2'si normal INTEGRATED kararını destekleyebilir; mevcut DL-12 satırının gerekli kanıtı E4 olarak aynen kalır. G-23/KK-8 canlı kabul ertelemesi ve diğer E3/E4/E5 alt sınırları düşmez. E2 ile ACCEPTED verilmez; formal görev kartında required_evidence_source mevcut DL-12/E4 satırıdır. Bu mekanik aday ürünün veya kendi yazarının bağımsız kabulü değildir. Altı eski ACCEPTED, parent DL-12 IN_PROGRESS, R4 BLOCKED ve ayrı producer ACCEPTED temsil sorunu korunur.

### P4 kaynağının gerçek inceleme arşivi

Root CT ağacında orijinal çalıştırılabilir PS1 yolu henüz yoktur. P4'ün özgün Git blob'u 11bbb833150bd7f46f92dc8e980a6411b669f1bd sonrasında CT tarafından bayt eş metadata arşivine alınmıştır: `docs/records/audits/2026-11/pvg-acl-source-transition-01/P4-PRODUCER-SOURCE.txt` ve `docs/records/audits/2026-11/pvg-acl-source-transition-01/P4-SOURCE-PROVENANCE.json`. Arşiv SHA256 2ff1369e497f4ddd14afc8ba316365dd8df44c7c5ddcf598b619fdedc113fcba; 104747 bayt, 1804 LF, CR0; P4=edb7fc2cb3e9338e5f5e4d708249e9a3c4368a66 / blob b1263ecddc4cbf136e8fe68c0ea1feff83c3266f ile eş. TXT yalnız inceleme girdisidir; yeni üretici, ürün entegrasyonu, VERIFIED veya çalıştırma izni değildir. Normal final metadata commit'i bu iki gerçek dosyayı içerirse ZIP aynı ref üzerinden tam kaynağı okuyabilir. 01 önkontrolündeki iki untracked dosya fotoğrafı tarihsel gözlemdir. Bu 02 hazırlığında Root HEAD/index/status ölçülmedi; final metadata C'de arşiv/provenance Git bağını Root ayrıca doğrulayacaktır.

### Yeni M′ ve ayrı üretici pin görevi

S-86 v3'ün sabit M/test-değişmez sınırı yalnız 26 Kasım sahip kararıyla bu dar geçiş için değiştirilmiştir. Yeni M′ normal test düzeltmesi ve onaylı metadata entegrasyonundan gerçekten oluşacak ürün commit'idir; gerçek tree'si ve o ağaçtaki pack/domain Git-LF hashleri ölçülür. PLAN/SOURCES v4'ün tek canonical yolu mevcut `docs/roadmap/plans/pvg-mod0230-rev22-acceptance-revalidation-01/PLAN.md` ve komşu `SOURCES.json` olacaktır; immutable v3 bu iki yolun `11bbb833150bd7f46f92dc8e980a6411b669f1bd` commit'indeki sürümüdür. Henüz oluşmayan kimlikler uydurulmaz; kendi commit hash'i kendi içeriğine yazılarak döngü kurulmaz. Yeni M′/tree/test/pack/domain kimliklerini taşıyan ayrı final bağlama kaydı **yeni dosyadır, henüz oluşturulmadı ve repo yolu seçilmedi**. Gerçek M′ oluştuktan sonra normal metadata commit'ine bağlanır; M′ kendi kimliğini planına gömmek için yeniden adlandırılmaz. Bu nihai kimlikler test düzeltmesinin çıktısıdır, aynı düzeltmenin dispatch önkoşulu değildir. Test işinin başlaması mevcut temiz ExpectedHEAD/exact kaynak paketi ve normal kapılara; sonraki üretici pin işi gerçek M′/tree/pack'e bağlıdır. Yeni runtime ve parent/S-86 kapanışı tam final binding ister.

Yeni M′ belli olduğunda ayrı normal exact prompt ve kapıları geçmiş üretici görevi mevcut measure-native.ps1 içinde yalnız `$Main`, `$Tree`, `$PackHash` sabitlerinin mevcut 60/61/64. satırlarındaki değerleri mekanik günceller. Fresh izinli dal ve normal P′ commit'i kullanılır. Diğer sabit, fonksiyon, guard, helper, parametre, argv, ilk hata ve cleanup davranışı bayt düzeyinde korunur; yeni domain-hash validator'u eklenmez. Domain hash'i metadata zincirinde bağlanır, mevcut PS1 tarafından ayrıca denetleniyor diye sunulmaz.

Donmuş M=22d30cc75b75215c6efc3094cebe0ef9c0c470b6, P4=edb7fc2cb3e9338e5f5e4d708249e9a3c4368a66 ve başarısız M1/M2/M3/out/private/DLL/log/TRX korunur. Bu dış test kusuru otomatik R5 üretici kusuru değildir. Yeni P′ için bağımsız tam kaynak korunumu, aynı yeni P′/M′ çiftinde altı gerçek üretici RED'i, ayrı exact runtime talimatı ve taze checkout/out/private gerekir. Önceki altı RED veya 208 Passed yeni çiftin GREEN'i değildir. M′/tree/pack/P′ henüz ölçülmemiştir; bu mekanik aday kod, Parser, test, native ACL veya runtime başlatmaz.

<details>
<summary>Tarihsel revision 22 onayı ve PR #460 ile entegre edilen CI düzeltmesi; yeni iş yazım izni değildir</summary>

> **REVISION 22 READY-FOR-DEV — exact human scope consent, 2026-11-23; formal records / dispatch still gated.**
> The user directly approved the exact 27-file scope, XMC/shared-file exceptions, 154 new localized values plus the
> one French existing-value correction, adopted family placements and 23+4 single-writer arrangement. Source:
> `docs/records/decisions/2026-11/pvg-mod0230-rev22-owner-approval-01.md` (SHA-256
> `0fa566c24df9a3d0910e1ebd1b4febc68711d92ca22e64dbc754535fe217e0d7`). This revision's `ready-for-dev`, open
> build/test gate and `approval_status: approved` express that direct HUMAN consent only. They DO NOT mean the
> final-byte formal independent review/HIGH records, ordinary prompt reviews or actual dispatch gates have passed.
> Those fresh gates remain required before either named product worker starts. No worker GO or successful CI is claimed.
> Operational runtime, publication/deployment, main merge and new-SHA push remain unauthorized by this record.
> For this NEW CI-closure amendment, this banner and its exact scope control over retained historical revision 21
> wording. Earlier version-bound records, history, DL-1...DL-12 and AC-1...AC-45 are preserved, not retroactively
> rewritten or transferred. The `approved: 2026-08-09` date remains the historical initial approval date.

> **Historical authentication snapshots:** the later Required Interface Contracts cell's “No JWT validation in the service” and Layout & Shell Contract's “Today the controller carries `[Authorize]` only (G-4)” preserve earlier research snapshots, not current authentication/permission facts.
> At source `82bc773938baa6689f0089b89c765b60f4411932`, current service authentication/authorization is in `services/Diten.PvgService/src/Diten.PvgService.Api/PvgServiceApiHost.cs:71-72,153-161` and `PvgCaseIntakeTriageEndpoints.cs:27-33`.
> Current MVC page permission checks are in `frontend/Diten.Web/Controllers/PharmacovigilanceCaseIntakeTriageController.cs:58-85,249-250`; read these production paths and the current-principal evidence in Tenant Isolation Rules (`PvgCaseIntakeTriageEndpoints.cs:628-650`) as current source, not the two older snapshot claims.
> This is historical clarification only: no authentication/authorization work, approved scope/content/27-path allowlist change or operational permission is added.

## Revision 22 owner-consented CI-closure amendment (formal records and dispatch gated)

### Problem, identity and retained boundaries

This is a contained correction to the EXISTING MOD-0230 Case Intake & Triage UI obligations, not a new module,
FU, plan MVP, capability identity or thirteenth delivery slice. Existing identity/name and 25 form fields remain
unchanged; `golden_reference: compact`, `data_mode: server`, `_LayoutTenantShell` and proxy/Gateway behavior stay.
The live Compact pack/backend query+handler/frontend pages were read as context, not copied or refactored here.
The repo master-development-plan has no MOD-0230 row/plan capability identity supplied for this correction:
**plan satırı yok / plan kimliği yok**; registry MOD-0230 and this pack's existing twelve slices remain the mapping.
No identity is created/reserved; a new-ID discovery/preflight is not applicable to this same-ID revision.

Actual exact-H CI at `82bc773938baa6689f0089b89c765b60f4411932` (PR #460, run 45141578146) reports three JS assertion
failures: four missing help page codes (CASEINTAKETRIAGE, CASEINTAKETRIAGECREATE, CASEINTAKETRIAGEEDIT,
CASEINTAKETRIAGEDETAILS), and two untranslated verbs (`route`, `triage`) reached by the new PVG manifest. JS totals:
5565 tests, 5562 passed, 3 failed across 2 files; 39 PVG UI tests pass. Existing UI compliance separately emits
one new red: `CI-14 fr:equal:Nav.Domain.PHARMACOVIGILANCE`. These are observed failures, not waivers or a fabricated
local RED. The exact-base Git reader at `58eb6fa901683296a0049a06910dc4b12e970950` has neither help gap nor untranslated
verb; this is attribution from production readers, not a claim that all base CI passed.

The seven-language new help uses plain page purposes, the currently closed availability in ordinary language, and
synthetic-only/no-real-patient-data instructions on Create/Edit. It does not present CI, build pipelines, adapters,
implementation details or a successful save as a product flow. Operational use, saving/updating and triage/routing
are explicitly unavailable under the current closed gates. This text does not open them.

### Exact owner-consented product scope — 27 files, two disjoint writer groups

The table is EXHAUSTIVE for this amendment and is covered by the direct owner record above; implementation still
waits for fresh formal/prompt/dispatch gates. The old Repo Scope/Protected Paths sections below remain unchanged.
This subsection is the sole narrow owner-consented exception for these NEW edits; nothing broadens earlier DL-12, SharedResource, CI or another module's authority.
A path in the table is never whole-file permission: only the key/statement boundaries immediately after it apply.

| Exact repository path | Sole owner-consented writer |
|---|---|
| `frontend/Diten.Web/Resources/PageHelpResource.en.resx` | `pvg_r22_shared_writer` |
| `frontend/Diten.Web/Resources/SharedResource.en.resx` | `pvg_r22_shared_writer` |
| `frontend/Diten.Web/Resources/Views/Governance/RoleAssignments/RoleAssignmentsIndex.en.resx` | `pvg_r22_shared_writer` |
| `frontend/Diten.Web/Resources/PageHelpResource.tr.resx` | `pvg_r22_shared_writer` |
| `frontend/Diten.Web/Resources/SharedResource.tr.resx` | `pvg_r22_shared_writer` |
| `frontend/Diten.Web/Resources/Views/Governance/RoleAssignments/RoleAssignmentsIndex.tr.resx` | `pvg_r22_shared_writer` |
| `frontend/Diten.Web/Resources/PageHelpResource.fr.resx` | `pvg_r22_shared_writer` |
| `frontend/Diten.Web/Resources/SharedResource.fr.resx` | `pvg_r22_shared_writer` |
| `frontend/Diten.Web/Resources/Views/Governance/RoleAssignments/RoleAssignmentsIndex.fr.resx` | `pvg_r22_shared_writer` |
| `frontend/Diten.Web/Resources/PageHelpResource.es.resx` | `pvg_r22_shared_writer` |
| `frontend/Diten.Web/Resources/SharedResource.es.resx` | `pvg_r22_shared_writer` |
| `frontend/Diten.Web/Resources/Views/Governance/RoleAssignments/RoleAssignmentsIndex.es.resx` | `pvg_r22_shared_writer` |
| `frontend/Diten.Web/Resources/PageHelpResource.zh.resx` | `pvg_r22_shared_writer` |
| `frontend/Diten.Web/Resources/SharedResource.zh.resx` | `pvg_r22_shared_writer` |
| `frontend/Diten.Web/Resources/Views/Governance/RoleAssignments/RoleAssignmentsIndex.zh.resx` | `pvg_r22_shared_writer` |
| `frontend/Diten.Web/Resources/PageHelpResource.ar.resx` | `pvg_r22_shared_writer` |
| `frontend/Diten.Web/Resources/SharedResource.ar.resx` | `pvg_r22_shared_writer` |
| `frontend/Diten.Web/Resources/Views/Governance/RoleAssignments/RoleAssignmentsIndex.ar.resx` | `pvg_r22_shared_writer` |
| `frontend/Diten.Web/Resources/PageHelpResource.ru.resx` | `pvg_r22_shared_writer` |
| `frontend/Diten.Web/Resources/SharedResource.ru.resx` | `pvg_r22_shared_writer` |
| `frontend/Diten.Web/Resources/Views/Governance/RoleAssignments/RoleAssignmentsIndex.ru.resx` | `pvg_r22_shared_writer` |
| `frontend/Diten.Web/Views/Governance/RoleAssignments/_IndexL10n.cshtml` | `pvg_r22_shared_writer` |
| `frontend/Diten.Web/wwwroot/assets/js/Governance/RoleAssignments/perm-label.js` | `pvg_r22_shared_writer` |
| `frontend/Diten.Web/Views/Pharmacovigilance/CaseIntakeTriage/Index.cshtml` | `pvg_r22_views_writer` |
| `frontend/Diten.Web/Views/Pharmacovigilance/CaseIntakeTriage/Create.cshtml` | `pvg_r22_views_writer` |
| `frontend/Diten.Web/Views/Pharmacovigilance/CaseIntakeTriage/Edit.cshtml` | `pvg_r22_views_writer` |
| `frontend/Diten.Web/Views/Pharmacovigilance/CaseIntakeTriage/Details.cshtml` | `pvg_r22_views_writer` |

**Localized additions: exactly 154 values = 7 languages × (16 help + 4 page-name + 2 verb keys).** One additional
EXISTING French value is replaced, giving 155 resource values affected in total. No resource key is removed/renamed.
The `en,tr,fr,es,zh,ar,ru` files are all required in the three resource families, including tenant-facing RBAC labels.

1. Each PageHelpResource file: ONLY `Help.{CODE}.Purpose`, `Help.{CODE}.Audience`, `Help.{CODE}.Step1Title` and
   `Help.{CODE}.Step1` for the four normalized codes named above (16 keys per file, 112 values). Purpose/Audience plus
   one titled step form the UXH-001 minimum real help. No optional Immediate/Related/Tour key, new tour, icon or
   PageHelpCatalog entry is introduced; the existing default step icon is used. **Tur yok.**
2. Each SharedResource file: ONLY four NEW keys `Nav.Page.CASEINTAKETRIAGE`, `Nav.Page.CASEINTAKETRIAGECREATE`,
   `Nav.Page.CASEINTAKETRIAGEEDIT`, `Nav.Page.CASEINTAKETRIAGEDETAILS` (28 values). Owner-adopted values reuse that language's
   existing module `PageTitle`, `CreateTitle`, `EditTitle`, `DetailTitle` exactly, respectively. They are needed because
   the real help heading calls `NavNameLocalizer.Page`; a generic help-panel heading is not the page's own title.
   Additionally, ONLY in SharedResource.fr.resx, replace the existing `Nav.Domain.PHARMACOVIGILANCE` value
   `Pharmacovigilance` with **`Pharmacovigilance (surveillance des médicaments)`**. The technical French term is valid;
   this meaningful explanatory gloss meets the existing literal equality policy. It is an owner-adopted UX choice, not an
   ANSM-approved product label. Preserve the English and other five non-French domain values, all module labels and
   every other existing value. No whitespace-only/case-only workaround or language exception.
3. Each RoleAssignmentsIndex file: ONLY `ActionVerb_Triage` and `ActionVerb_Route` (14 values). The current resource
   marker/localizer remains. Only two entries in RoleAssignments/_IndexL10n.cshtml's EXISTING `ActionVerbs` map:
   `["triage"] = Localizer["ActionVerb_Triage"].Value` and `["route"] = Localizer["ActionVerb_Route"].Value`. No bridge
   rewrite, parser/fallback/casing normalization change or additional exposed RBAC operation.
4. perm-label.js: ONLY add the two WORDS to existing `ACTION_FAMILIES` rows. **Owner-adopted exact placements:**
   `triage` joins the existing row `tone: 'success', icon: 'bx-check-circle'` (already containing `decide`);
   `route` joins `tone: 'dark', icon: 'bx-user-check'` (already containing `assign` and `delegate`). The production array
   has no separate symbolic family-name field; these exact tone/icon rows identify it. Assessment decision versus
   handover motivates the adopted presentation choice. No new family, exception/fallback, action/key rename or RBAC/grant semantics.
   Merely translating/bridging the verbs is incomplete: actual production `resolveFamily` currently returns null and
   existing curated-verb guards would then turn red.
5. Four PVG views: ONLY add `ViewData["PageCode"]` in the existing Razor setup block. Index → CASEINTAKETRIAGE;
   Create → CASEINTAKETRIAGECREATE; Edit → CASEINTAKETRIAGEEDIT; Details → CASEINTAKETRIAGEDETAILS. Preserve layout,
   routes, fields, form modes, scripts, permissions and UAS behavior. The existing `CurrentPage.Resolve` consumes
   this override before menu matching; actual tenant navigation filters hidden descriptors and all PVG pages remain
   `IsNavigationVisible: false`. No shared CurrentPage/NavNameLocalizer/menu/layout code is editable.

The COMPLETE owner-adopted seven-language values and the single French before/after are hash-bound in
`docs/records/reviews/MOD-0230/2026-11-23-rev22-scope-01/localized-content.json`, SHA-256 **875b6a025a64bac11cb923092015858d5e6b7615b2d684a7172ffb2327b405e4**. The exact 27-path/key/statement and 23+4 writer manifest is
`docs/records/reviews/MOD-0230/2026-11-23-rev22-scope-01/scope.json`, SHA-256 **c1238043f7bced900b9b59224ada56e5cc5c9776a2be9c3a5c46077038d477ed**. These are the repository canonical-LF hashes. The owner-reviewed CRLF raw sources remain bound separately: content
`5157d2ec9e40bd835330f9117cbf6da08d13434391cb2ebb0680ee2c665c1d2a`, scope
`a386b1bfe016bfdde6f129fef9dcc54efbc90595be87c5c7bb80141ae99105a9`. The same directory
`SOURCE-MANIFEST.json` retains the raw hashes/lossless base64 originals, canonical-LF hashes and semantic equality.
No scope or wording changed during adoption. Their frozen draft/status
labels identify original proposal evidence, not a second approval mechanism. The source draft remains the external
`69d7ed9e8ab1dd155aa0e868c0319b30e0b11ca19804b472a870f4e6e6c16435` copy in the recorded review bundle.
No implementation is asserted. Changing content, keys, family placement or scope requires the applicable new bounded
scope decision and fresh final-version review, not worker improvisation. No native-language certification is claimed.

### Slice attribution, authority and owner decisions

No slice/AC evidence level is lowered and no prior acceptance row is reopened or rewritten by this revision.
- **DL-7** owns the help text/page heading and four PageCode overrides, closure checks AC-46 and AC-49 below.
  Its E4 minimum remains; build/test E2 for the change cannot close its deferred live acceptance (G-23 / KK-8).
- **DL-6** owns PVG's permission-label obligation (AC-47/49), while the actual nine RBAC screen/resource/script paths
  remain another module's files. Its E5 minimum remains; this amendment does not supply all DL-6 integration evidence.
- **DL-11** owns the one French domain-label correction (AC-48/49) within its existing two-Nav-key surface, now explicitly
  combined with the shared writer. Its historical INTEGRATED record is preserved. Its E5 minimum stays.
- **DL-1** records the bounded new scope/gates; DL-12/AC-45 retain exact final-source CI closure (AC-50 cross-reference).
  No thirteenth slice, new module/FU/WP identifier, new plan capability or unrelated feature is introduced.

**Known other-module owner:** `execution/domains/platform-shared-services/module-packs/MOD-0018-FU9-platform-governance-rbac-admin-ui.md`
frontmatter names `platform-team`; §3 lists tenant role-permission assignment and §4 assigns normal screen/JS/resource
implementation to `frontend-ui-ux`. `DCP-001-access-governance.md` names platform-team, but explicitly cannot replace
member pack authority. `module-implementation-status.md:53` maps actual RoleAssignments/UserRoleAssignments UI to FU9.
Its dated body statements about unstarted/draft runtime are historical and not proof that today's production screen
is absent. FU9's own separate approved-step conditions remain. The parent MOD-0018 excludes CRUD because this child
owns it; that exclusion is NOT evidence of missing ownership or permission for PVG to take it over.

| Approval/ownership item | Bound existing source / owner decision | State |
|---|---|---|
| Nine RoleAssignments resource/bridge/family paths | MOD-0018-FU9, platform-team / frontend-ui-ux; direct user XMC point consent in the revision 22 owner record binds only this PVG label addition | Human scope consent recorded; no ownership transfer or FU9 pack edit |
| Seven PageHelpResource paths and seven SharedResource paths | Direct user consent explicitly covers these 14 shared paths/key changes and this task's coordination/single writer; FU9 §4 implementation-role attribution does not become canonical PVG ownership | Exact shared-file point consent recorded; no broader file/family grant |
| Four module views | PVG paket sahibi; exact new four-PageCode scope, separate from prior DL-12 prompt allowance | Human scope consent recorded |
| Shared writer | `pvg_r22_shared_writer` alone for ALL 23 shared files, including the French existing-value correction | Named plan / single-writer consent recorded; not started or dispatched |
| View writer | `pvg_r22_views_writer` alone for four module views, disjoint from the shared writer | Named plan / single-writer consent recorded; not started or dispatched |
| Content / family placements | Owner record adopts the hash-bound 154 new values + French gloss and exact success/dark rows | Human presentation/content consent recorded; native-language certification not claimed |
| Governance consistency | This pack and matching revision 22 domain exception bind the same scope/record and existing FU9 point ownership; no DCP-004/FU9 policy or operational boundary expansion | Matching bounded pair prepared; final-byte formal checks pending |
| Exact-version formal/prompt/dispatch records | Author-separate final-byte review + fresh HIGH approval, then separate ordinary prompts and normal gates for both writers | **PENDING**; no formal UYGUN/HIGH/dispatch pass or worker GO is asserted |

This is a narrow existing-owner correction, not a new cross-cutting capability/DCP. No new identity is necessary.
The direct human consent record and this PVG pack/domain exception bind the existing FU9 ownership at the explicitly
approved points; FU9 itself is not rewritten or superseded, and its other separate-step conditions remain unchanged.
No authorization is inferred from DCP-001/DCP-004. The user point consent resolves the exact shared-path/XMC/content/
single-writer decision for this work; it does not approve other FU9 work or transfer canonical shared ownership.
If a different path or behavior is required, stop for that new bounded scope decision before editing it. All 23
shared files belong to the one named writer; the four module views belong to the other. Concurrent writers must be
excluded before dispatch. The previous generic instruction to continue was not used as consent; the new direct
**“onaylıyorum”** recorded above is the authority source. Do not ask again for already adopted routine choices.

### Ordinary execution, integration and source-bound closure

This is the owner-consented sequence, still **NOT DISPATCHED**. No queue/review/approval row is written by this
promotion. Human scope consent is recorded; after fresh exact-version formal gates pass, CT authors two separate
ordinary scoped prompts for `pvg_r22_shared_writer` and `pvg_r22_views_writer`, obtains the
normal prompt/HIGH review and passed dispatch gate for EACH. They have disjoint file lists (23 shared / 4 PVG views),
so they may run in parallel in isolated clean checkouts. No old DL12 FE/L10N/PREP prompt, queue state or authorization
expands. Normal task-source registration is a later CT action; no new task ID is invented in this revision.

The frozen FE6 six-file diff/evidence producer remains valid only for its historical six paths/source. It is NOT a
valid new 27-file allowlist or closure proof. Use a new ordinary source-bound scope/diff evidence capture for these
exact manifests; do not edit the old producer/guards to pretend it covers this amendment. Unlisted required writes
(including test/CI/harness source) stop for a new bounded scope decision. Existing tests may be RUN read-only; no
repository test/guard source is writable under the 27-path product allowance. An external private evidence harness
may exercise existing rebuilt production types/views without becoming committed product/test code or granting
production permissions; its source/output/hash/command must be reviewable and cannot replace the existing guards.

Workers return complete diff, baseline/final hashes and E2 source-bound checks without mutating the CT checkout.
Independent reviewer(s), separate from the relevant writer, verify scope and E2 including their negative evidence.
Root CT integrates verified worker commits by non-fast-forward merge under the ordinary approved Git policy, then
independently verifies the COMBINED resource/real-view behavior and exact 27-file delta. Root writes no product code.
Any new source H invalidates older exact-source results; retest/review only the changed/final-source obligations as
required, do not reuse a green result from a different tree. E2 INTEGRATED is not E4/E5 ACCEPTED/DONE.

Use the **same existing PR #460**, preserving its review history. After authorized integration/push, required CI must
run on the final exact H: `web-js-tests`, `ui-compliance`, Phase 1 and every other required check; no YAML, trigger,
permission, baseline, guard, ledger, waiver, skip or matrix change. The actual earlier CI REDs remain the independent
pre-fix evidence. Existing UI selector must turn GREEN in a fresh private LF Git clone (`core.autocrlf=false` before
checkout) using real base and final H, unchanged `python -B scripts/uic_changed_pages.py --base <real-base-sha>`.
The current Windows checkout's exit 2 (baseline CR precondition) is neither CI RED nor GREEN; never normalize the
shared checkout, mask exit 2 or fabricate a passing candidate. Preserve complete before/after stdout/exit/hash/source.

Even a resources/views-only new H invalidates the prior final-PR Unix/source binding demanded by **AC-45**. Preserve
its wording and rerun/observe the existing service-tests `pvg-api / ubuntu-22.04` target/full TRX against the final
source, 0 failed/0 skipped, with real checkout/event/run-attempt binding. For normal PR M, prove actual commit
objects: final H is a direct parent of M, base-B relation and tree(M)==tree(H), plus the existing same-job TRX binding;
head_sha alone is insufficient. Only if that source equivalence cannot be proved, use the existing unfiltered
dispatch proof on the final CT ref C==H, without CI edits or an unnecessary extra matrix. Phase 1 / JS / UI green
never substitutes for AC-45 Linux closure. Pending/red/unbound final evidence blocks PR merge and WP DONE.
Operational runtime, production use, validation, deployment, new clinical workflows or real patient data remain closed.

### Test expectations and remaining formal/dispatch blockers for this amendment

- Preserve AC-1...AC-45 verbatim. New AC-46...AC-50 below are additional obligations in the one existing Acceptance
  Criteria section. These tests/checks are requirements, not execution claims.
- Parse real XML: exactly the listed 154 unique additions and the one French old→new replacement; all original
  key/value sets otherwise identical to H, all seven languages complete/nonempty, six non-English values not English
  copies. Existing module title translations reused; no semantic/case/whitespace hack. Keep complete current
  report-only resx-check FAIL if inherited unrelated debts remain; its status cannot waive the real selector.
- Run unchanged existing JS tests `page-help-ledger.test.js`, `page-help-rule-contract.test.js`,
  `role-assignments-label-ledger.test.js`, `role-assignments-perm-label.test.js`. Require 0 failed/0 skipped and retain
  their source-bound commands/results. Then required CI web-js-tests proves the final integrated full suite.
- Rebuild normal frontend resources; run existing CurrentPageTests, NavManifestL10nGuardTests, PageHelpShellTests and
  PageHelpCatalogTests. Real four-view rendering/production CurrentPage.Resolve must demonstrate correct distinct
  normalized data-page-code, each language's localized page heading/purpose/titled step with no PVG menu entry.
  Merely grepping assignments or finding resource keys is insufficient. Use the existing synthetic test identity/
  rendering seam, never permissive production auth/field/audit adapters; all denied page behavior stays unchanged.
- Real production PermLabel/bridge output must show translated triage/route in all seven languages and the owner-adopted
  exact families; no raw slug, English fallback, permission/key/grant/checkbox-state/authorization change.
- A critical new protection must have independent negative evidence in an external private scratch copy only:
  omit one required help value/bridge mapping/family word or view override and show the corresponding unchanged
  production guard or real render/consumer check fails; restore original approved candidate and show GREEN. A
  failure of a hand-copied rule is not evidence. No sabotage, guard rewrite or extra repository test is committed.
- The list Index touch requires the existing DataTable touch protocol/verifier as a READ-ONLY observation before
  editing. Record any inherited Golden deviations and obtain the owner's defer/separate-fix decision as required;
  do not widen this 27-path task, change the reference, or hide a baseline defect. No new table/form feature is added.
- [x] Exact human XMC/shared-file/single-writer/content/family point decisions recorded in the revision 22 owner record,
  including the nine existing FU9 paths and named `pvg_r22_shared_writer` / `pvg_r22_views_writer` roles.
- [ ] Matching final pack/domain bytes have fresh author-separate formal review/HIGH records valid for those bytes.
- [ ] Both ordinary scoped prompts independently reviewed; each actual dispatch gate passes before its writer starts.
- [ ] No overlaps; exact-path/key rules, real production consumers and combined independent E2 are measured.
Only the human consent item is completed by this promotion. Remaining formal/prompt/dispatch/evidence gates are
unproved. `ready-for-dev` is not a worker READY/GO, VERIFIED/INTEGRATED/ACCEPTED/DONE or operational approval.

### Source provenance for the review bundle

- Frozen revision 21 source at H SHA-256 `ea4ff430d0b2f5f07c8c2482f34311e7897452be597b69b16b822da277b6f7f4`;
  domain SHA-256 `2411fa9500c7696b0751767be23661bc3db6c87468821ac43f7e9d56ba62ef8b`. Their older embedded approval-baseline
  hashes remain historical and are not substituted for current formal records.
- JS full real CI log SHA-256 `9ec6872af734bdba2d7aa8563c714274a58703a6fd8d01232b892e09fd2ae7f1`;
  diagnosis `pvg-pr460-js-diagnosis-01/diagnosis-and-proposal.txt` SHA-256
  `d36d82f1c6b1e878477444f1ff79c7775d0605bb67460733b5326981afcb9672`; static snapshot result SHA-256
  `79cf652b500336d780ad98c84df82ee7c3ce08dc76513ac32fac9dc574516c0e`.
- UI full real CI log SHA-256 `ca8edb6e962b75d7486e2a4e8d63cacf7b5bef7847213ec7f64761b9e8f933e8`;
  `pvg-pr460-ui-diagnosis-01/DIAGNOSIS.md` SHA-256
  `14a7c7dbb8901c6e13e602f9503cdb31bc0c7cf821178e05acf07b2c06e58b93`. Its French explanatory gloss is a design inference
  supported by the stated primary French terminology sources; the language-equality guard is literal, not semantic.
- Original JS text proposal SHA-256 `a9391e661ef7ea75ea428ec2523c0db75dd63c1dcca843272c214255ad3a98e9` is retained as
  historical diagnosis only. The NEW plain-language owner-adopted content hash above supersedes its help wording
  for this revision; key/value counts and file set remain 154 + 1 / 27. Worker content is bound only to the durable
  owner-adopted content hash above, never to the older diagnosis wording.

<!-- End revision 22 owner-consented amendment; revision 21 body below is preserved verbatim. -->

</details>

> Aşağıdaki revision 21 alıntıları tarihsel kaynaklarına bağlıdır. Revision 23 mekanik adayının durumu ve yeni dar görevin sınırı üstteki güncel sözleşmedir.


> **Revision 21 ready-for-dev, 2026-11-20: two direct human-approved narrow additions.**
> `docs/records/decisions/2026-11/pvg-mod0230-extra-scope-approval-01.md` binds the user's direct consent to
> the independently reviewed Windows ACL proposal at SHA-256
> `89e373028ecf7acdbe9d12f0de09fa2d06d4839f617bca24fb4d651a491eb758`, and separately to removal of the literal
> ,*.xml trigger token from exactly five fixed known-failure rows. The product addition is ONLY one existing test
> method body; the ledger metadata correction is a separate administrative worker, not a PVG feature/PREP path.
> The approved source baseline is revision 20 pack `186ad9675e2f5219d240080f93012c54f266561f6ce70451f96aaeddb242aa01`,
> domain `914c0c1dab0979d3ec48e3d4f6e08646ad0bf4494f9b73a97fa27bca4c5ead9c`, CT HEAD
> `ce70f5ddf5de1c12d9908521e8f63acfd635d1b5`. Earlier consent remains in pvg-mod0230-rev20-owner-approval-01.md.
> `status: ready-for-dev`, `build_gate: open`, `approval_status: approved` express human scope consent; they do NOT
> assert that these NEW revision 21 bytes passed formal review/HIGH ledger or any prompt/dispatch gate. New exact-
> version formal records and the worker's own normal HIGH prompt/gate are still required before work under this
> amendment. Earlier version approvals/reviews remain bound to their own hashes, not transferred to these bytes.
> AC-1 ... AC-44 retain their revision 20 text; revision 21 extends only AC-45. Identity, shell, form count, service,
> routes, other slices and other modules are unchanged. Live/production operation and publication remain unauthorized;
> operational_runtime_gate stays closed. WP state is read from CT-QUEUE and gate results, not fixed in pack metadata.
> The stopped WIN work is evidence of a known RED, not E2 completion; new ACL/Linux/sabotage success is unmeasured.
>
> **Historical draft-review provenance (opinions remain bound to their own bytes):**
> Revision 17 was independently reviewed in a separate chat: `docs/records/reviews/MOD-0230/2026-11-20-rev17-separate-chat-01.md`,
> target SHA-256 `ecd02b5e1af5173d003d32bf496ad9988507b26b76770e81005f3c6b0eb342e1`, result UYGUN DEĞİL.
> Revision 18, SHA-256 `058deb6bda47eae34d742b2c4a3014ddf1fa8fb8b1d32361fd8e60c9d833a61b`, was reviewed in
> `docs/records/reviews/MOD-0230/2026-11-20-rev18-separate-chat-01.md`: UYGUN DEĞİL; earlier F-1 ... F-5 closed in
> the draft, F-6 blocking and F-7 ... F-9 medium remained. Revision 20 narrowly aligns the existing Update regression
> expectation, browser antiforgery transport, null evidence elements and currently accepted API fixture fields.
> Revision 19 at SHA-256 `bfe12700a450d0605b19bd3e817bc21411c5fe6a199140b5a51303d09aa6a6b2` received KOŞULLU
> with no open blocking finding in `docs/records/reviews/MOD-0230/2026-11-20-rev19-separate-chat-01.md`; F-6 ... F-9
> closed in that draft. This single narrow revision 20 pass clarifies F-10 refusal precedence and F-11 independent
> antiforgery carrier assertions. That conditional opinion is bound to revision 19, not approval of these new bytes;
> formal exact-version review/HIGH approval remains OPEN. These are contract corrections, not implementation evidence.
> Formal reviews of the prior promoted bytes `7f612c2c7d714a487318f0a39313e324f8c1afc1d7414dfa4b3e6e9eddcb2b4c`
> returned UYGUN DEĞİL: `docs/records/reviews/MOD-0230/2026-11-20-rev20-formal-dialogue-01.md` and
> `docs/records/reviews/MOD-0230/2026-11-20-rev20-formal-blind-01.md`. This same-scope clarification addresses Windows
> fixture portability, separately gated preparation outputs, nonzero timestamp offsets and the current port record.
> Their adverse opinions remain bound to the old bytes; these new final bytes require fresh formal review/records.
> No implementation, build, tests, sabotages or clean-CI feasibility success is claimed by this administrative
> transition. Identity, service, shell, form count, routes, other slices and operational gates are unchanged.

> **Historical status change 2026-08-09.** DCP-004 was approved and earlier pack versions were promoted for build/test.
> This is earlier-version provenance; revision 20 consent is historical; revision 21 additions follow the extra-scope record above.
>
> **Revision 2026-10-21 (independent review 01).** Review 01 of pack version `f1b56737` returned "UYGUN DEĞİL" with
> seven blocking findings F-1 ... F-7 (`docs/records/reviews/MOD-0230/2026-10-21-f1b56737.md`). The Control Tower
> comparison note (`docs/records/reviews/MOD-0230/2026-10-21-f1b56737-ct-karsilastirma-01.md`) confirmed all seven and
> added further items. This revision replaces claims the code does not support with facts measured at commit
> `ce3be60cf`, returns unsigned owner contracts to open state, and lists every owner decision under "Open Decisions
> (Owner Decision Pending)". It approves nothing. A version-bound approval row (CT-APR-01 / CT-APR-02) is still
> required for this pack version; none exists (`scripts/pack_approval.py check` exit 1, measured 2026-10-21).
>
> **Revision 08 (2026-10-23, format only).** Acceptance criteria `BG-<n>` are renamed `AC-<n>` with the same numbers
> (all mandatory) so the CT-OPS-03 acceptance record can bind this pack; records and prompts written before this
> revision that cite `BG-<n>` mean `AC-<n>`. The unnumbered lists of that section (original planning pack, build/test
> gate state, operational runtime gate) moved unchanged to "Gate State and Acceptance History", which DL-1 covers. No
> criterion, decision or scope changed. A version-bound approval row for this version is still required.
>
> **Revision 09 (2026-10-23, format only).** Every acceptance criterion is on one physical line so the CT-OPS-03
> acceptance record binds its full text (review 08 F-1). Only line breaks inside criteria were removed; no word
> changed. A version-bound approval row for this version is still required.
>
> **Revision 10 (2026-10-26).** The delivery slices table carries a `gerekli kanıt` column, one level per slice
> (SOP §23.1; CT-Setup answer with owner approval, 2026-10-26) so an acceptance record can cite its required
> evidence level. No criterion, decision or scope changed. A version-bound approval row for this version is still
> required.
>
> **Revision 11 (2026-10-27).** The owner approved the waiting part of four open decisions; the owner holds the
> Enterprise Architecture decisions for MOD-0230 (`docs/records/decisions/2026-10/pvg-mod0230-mimari-sahibi-01.md`,
> MIMARI-01). OD-PVG-1: keys `pvg.case-intake-triage.{read,create,update,triage,route}`, `pvg.*` listed in PKS-001 §4,
> catalog and grant through the catalog→Auth sync path (owner as MOD-0018 / Auth owner). OD-PVG-2: the tenant / actor
> contract and the claim names `TenantId` and subject. OD-PVG-6: `Pvg:Runtime:ApprovalReference` is required when the
> runtime flag is true, and CI checks that the reference exists in the repo's approval records. OD-PVG-7: 5011 belongs
> to `Diten.PvgService` and `web-verify` moved to 5002; the `AGENTS.md` §3 table row waits for a setup PR that makes
> room. Records in the "Open Decisions" table. Only gate preconditions and decision states changed (Open Decisions,
> AC-2, AC-4, AC-5, AC-10, DL-3, DL-4, DL-6, and the places that called these four decisions pending); no acceptance
> criterion's measurement, slice, path, or scope changed, no gap is closed, and OD-PVG-3 and OD-PVG-9 still wait. A
> version-bound approval row for this version is still required.
>
> **Revision 12 (2026-10-27, owner "paket-12").** Four changes, measured against the repo on 2026-10-27:
> (1) AC-2 - the MVC permission check follows the Diten.Web house pattern: Diten.Web has no `[HasPermission]`
> attribute; tenant MVC controllers check keys with controller-private `RequirePage(<key>)` (page actions; bare 403
> re-executed to the shared `/Home/Status/403` page) and `RequireJson(<key>)` (JSON actions; 403 with a message body),
> both deciding by `PermissionClaims.HasPermission(User, <key>)` (`frontend/Diten.Web/Controllers/CRM/AccountsController.cs`).
> Same intent: 10 of 10 actions, every key from `pvg.case-intake-triage.*`, OD-PVG-1 approved. Aligned in "Layout &
> Shell Contract", "Authorization Convention", the OD-PVG-1 decision cell, "Test Expectations", DL-6, and DL-7.
> (2) AC-20 (a) - the screen uses the shared list component (`DitenDataTable.createList`, server mode): the browser
> sends DataTables `start` / `length`, and the MVC proxy maps them to the API's `pageNumber` / `pageSize` (page =
> start / length + 1, size at most 100). Test names unchanged; (b) states the same wire in one sentence (browser `start` / `length`, proxy `pageNumber=2`); (c), (d) unchanged. Aligned in G-16 and DL-7.
> (3) The tenant token claim is `tenant_id`, not `TenantId` (`docs/records/decisions/2026-10/pvg-mod0230-od-pvg-2-onay-02.md`,
> ODPVG2-02, owner "claim-duzelt" as MOD-0018 / Auth owner: AuthService issues `tenant_id`); the revision 11 note keeps
> `TenantId` as history; corrected in the OD-PVG-2 decision cell, the tenant isolation rules, AC-5's precondition, and DL-4. AC-5's measurement does
> not change (it says "token tenant claim").
> (4) Correction of the revision 11 note (review 11, F-1, DÜŞÜK): that note listed AC-10 among the lines where only a
> gate precondition changed, which understated AC-10. AC-10's precondition names the approved binding form
> (`Pvg:Runtime:ApprovalReference` plus a CI existence check, with the record format of
> `docs/records/decisions/2026-10/pvg-mod0230-runtime-onay-kaydi-01.md`, RTA-01), so AC-10's acceptance also needs the
> evidence of that CI check, not only the refusal test. AC-10's text is not changed by this revision.
> Changed acceptance lines: AC-2, AC-20, and AC-5 (precondition claim name only). No slice, path, required evidence level
> (`gerekli kanıt`), or scope changed; AC count stays 33. A version-bound approval row for this version is still
> required.
>
> **Revision 13 (2026-10-28, owner "secenek-servis").** Authority: `docs/records/decisions/2026-10/pvg-mod0230-secenek-kaynagi-01.md`
> (SECENEK-01, S-1 ... S-5; scope S-4 (a) ... (e)), `docs/records/decisions/2026-10/pvg-mod0230-ceviri-dl7b-01.md` (CEVIRI-01,
> C-3), `docs/records/decisions/2026-10/pvg-mod0230-dalga2-kararlari-01.md` K1 (the option sets stay in one place; screen
> copies are forbidden), the DL7A prompt review `docs/records/reviews/MOD-0230/prompts/WP-0230-DL7A-v1.2-inceleme-01.md` F-4,
> and the wave 5 DoR `docs/records/audits/2026-10/pvg-wave5-dor-01/DOR.md` ("CT okumaları" 1). Measured against the repo on
> 2026-10-28. Five changes:
> (1) New criterion AC-34 (DL-4, work package WP-0230-DL4D, after WP-0230-DL4B): a read-only service endpoint
> `GET /api/v1/pv-case-intake-triage/options` returns the report type codes, the product role codes, and the "unknown"
> country value, sourced only from `PvgIntakeOptionSets`, behind the DL4B JWT and tenant context check, with no tenant data
> and in stable ordinal order. It is reached through the existing Gateway item route `GET, PUT /api/pv-case-intake-triage/{intakeDraftId}`
> (intake draft ids are `pvg-draft-<guid>`, `InMemoryPvgIntakeDraftRepository.cs` line 125, so the fixed segment `options`
> never equals a draft id); `ocelot.json` does not change and AC-16 ("exactly the four MOD-0230 route entries") stands as
> written. A new criterion, not an extension of AC-31, because AC-31 belongs to another DL-4 work package with
> DL-2 preconditions (AC-21 ... AC-29) and its acceptance text must not grow under that work package. Aligned in "Gateway / API
> Routing Decision", "Option-Set Ownership", "Authorization Convention", "Test Expectations", DL-4, and DL-7.
> (2) AC-32 (S-2, S-5): the report type, product role, and "unknown" country options reach the screen only from that endpoint
> through the same-origin MVC proxy, under the read key `pvg.case-intake-triage.read`; views and JS hold no code list; the
> displayed name is the page resx value for the code, or the code itself when no value exists. The four triage validity
> criteria leave AC-32 and join AC-28's work after QPPV confirms AL-5 (AC-28 now names their API and screen tests). The
> company-recipient prefill and the picker tests stay, after the owner read contracts.
> (3) AC-14 (F-4, DoR CT reading 1): the known deviation is stated by OD-PVG-10's categories (bulk delete, export including
> the BL-452 server-export item, import, select-all, clear-selection, and the wiring tied to them), not by the count "13";
> none of the other five items may be printed. Aligned in OD-PVG-10, "Frontend File Contract", and DL-7.
> (4) AC-20 (S-4 (d)): the C# test layer of the proxy mapping (`frontend/Diten.Web.Tests`, test W7
> `List_proxy_maps_start_and_length_to_page_number_and_clamped_page_size`) is written out; that one test file is added to
> "Repo Scope" and to DL-7's paths (the DL7A DoR had read it as outside the letter of DL-7's paths).
> (5) AC-15 (CEVIRI-01 C-3): besides the same key set, no value in the six non-English files equals the `en` value
> except named language-independent exceptions (today `ChannelPortal` es "Portal", `TriageTitle` fr "Triage").
> Changed acceptance lines: AC-14, AC-15, AC-20, AC-28, AC-32; new AC-34; AC count 34. No criterion is narrowed: every
> measurement of revision 12 stays or is restated by category (AC-14) or by the stronger C# layer (AC-20). The `gerekli kanıt`
> column is unchanged: WP-0230-DL4D takes DL-4's E4 (the slice table holds slice rows `| DL-n |` only). Records bound to
> revision 12 (DL7A VERIFIED, wave 3-4 records) are not changed (K4); the WP-0230-DL8 acceptance is re-bound to this
> version by a new smoke run (SECENEK-01 regression assessment). A version-bound approval row for this version is still
> required.
> Correction within revision 13 (2026-10-29, before approval and dispatch; no new revision number): AC-32 corrected on
> review 13 (`docs/records/reviews/MOD-0230/2026-10-29-2d3f1177.md`) F-1 and F-2.
>
> **Revision 14 (2026-10-29, owner D-3 "Mongo'yu aç").** Authority: `docs/records/decisions/2026-10/pvg-mod0230-kalici-depo-01.md`
> (DEPO-01, KD-1 ... KD-6), `docs/records/decisions/2026-10/pvg-mod0230-kalici-depo-02.md` (DEPO-02: the owner alone approves
> the DCP-004 change), and `docs/records/decisions/2026-10/pvg-mod0230-kalici-depo-03.md` (DEPO-03: S-1 ... S-12 of the
> revision draft). Applied after WP-0230-DL4D and WP-0230-DL7B were dispatched (DEPO-01 regression assessment). Measured
> against the repo on <date of application>. Seven changes:
> (1) MOD-0230 may use one Mongo store under the build/test gate only (local / dev / CI): one collection, tenant-first
> indexes, and the startup schema bootstrap; never on a production-like host. DCP-004 (header note, §8.1, §10, §11)
> and domain-config carry the same exception. MOD-0231, MOD-0232, and MOD-0234 are unchanged (KD-2).
> (2) New slice DL-10 and new section "Build/Test Persistence (Mongo Store)": a separate `Diten.PvgService.Persistence`
> project (S-2); `TenantId` stored as the token's text (S-3); `CreatedBy` / `UpdatedBy` from the validated subject
> (S-4); every write in a Mongo transaction with a startup transaction probe (S-5); a third catalog index, tenant +
> received descending + draft id, and index direction in the catalog record (S-6); keys `Pvg:Persistence:Store`,
> `Mongo:ConnectionString`, `Mongo:DatabaseName` (S-7); the in-memory store stays the default (S-8).
> (3) AC-13 is rewritten - from "no Mongo driver" to named guards that keep Mongo in the persistence project, every
> index tenant-first, the store refused on a production-like host and never selected by committed configuration, soft
> delete, no delete member, and no unnamed hosted service - and moves from DL-2 to DL-10; new AC-35 measures the store
> itself (contract, tenant isolation, durability, actor fields, transactions, start refusal, readiness, test harness).
> AC count 35.
> (4) DL-5 gains one prerequisite, DL-10's acceptance (KD-3; since revision 15 its sequence meaning is WP-0230-DL10-R1 `INTEGRATED`, KK-7); AC-11, AC-18, AC-33 and the rest of DL-5 are not changed
> here (S-9).
> (5) Stale facts corrected: the AUD-001 K4 shared forwarder exists on `main` (`Diten.BuildingBlocks.CentralAudit`;
> "Dependencies" row, OD-PVG-9 facts); how PvgService enters it stays open (DEPO-01 open items: D-2); the store already
> carries a record version ("Validation Rules", update concurrency); G-10's owning slice; the `ReceivedAtUtc` index.
> (6) Aligned wording: the two-gates block, "Still forbidden", the WP-0230-03 note, "Ownership and Boundaries", "Owned
> Objects", "Repo Scope", "Still blocked", the "Runtime Constraints" persistence statement, "Startup Fail-Closed
> Requirements" (cross-reference), the `DB-level` paragraph, the runtime packet's forbidden list, DL-2 slice detail,
> "Test Expectations".
> (7) Two departures from the letter of DEPO-01 KD-4, both by its own reasons: domain-config line 45 binds only
> MOD-0231 / MOD-0232 / MOD-0234 and stays (KD-2); the architecture test `DenyAllRegPvBasePortTests` stays because the
> store lives in a separate persistence project (DEPO-03 S-2).
> Seed data, permission seed or grant, background jobs, and operational use stay unauthorized (KD-5; since revision 15
> narrowed only by "Closed Catalog Registration", slice DL-11). The
> WP-0230-DL8 acceptance is re-bound to this version (S-86). A version-bound approval row for this version is still
> required (KD-6: pre-review S-93, independent review, HIGH approval).
> Correction within revision 14 (2026-10-30, pre-review of request 16: AC-35 (e) - the replace test writes its first draft with the fail point off, the two commit-failure tests run sequentially in one non-parallel collection, turn the fail point off in `finally`, and count `commitTransaction` only after the fail point is on). Correction within revision 14 (2026-10-30, Codex review 15, `docs/records/reviews/MOD-0230/2026-10-30-985e5755.md`
> F-1 and F-2; before approval and dispatch; no new revision number): AC-35 (c2) - one negative fixture per actor
> field, two different validated actors for create and update, `CreatedBy` kept and `UpdatedBy` changed by the
> update, and a separate sabotage for each field; AC-35 (e) - a commit-failure scenario for `ReplaceAsync` on an
> existing draft (data and version unchanged; update, triage, and route all write through it); "Build/Test
> Persistence (Mongo Store)": a replace never changes `CreatedBy`. AC count (35) and slice table unchanged.
>
> **Revision 15 (2026-10-31, owner "Evet, sürsün" 2026-10-31, record `-03`; closed catalog registration).** Authority: `docs/records/decisions/2026-10/pvg-mod0230-kapali-kayit-01.md`
> (KK-1 ... KK-6 and its three CT readings), corrected by `docs/records/decisions/2026-10/pvg-mod0230-kapali-kayit-02.md` (a CT
> record), re-confirmed on that corrected information by `docs/records/decisions/2026-10/pvg-mod0230-kapali-kayit-03.md`, sequenced by `docs/records/decisions/2026-10/pvg-mod0230-kapali-kayit-04.md` (KK-7 ... KK-10), corrected after the store rejection by `docs/records/decisions/2026-11/pvg-mod0230-kapali-kayit-05.md` (KK-11 ... KK-15), and
> `docs/records/decisions/2026-10/pvg-mod0230-od-pvg-1-izin-01.md` (item 3: catalog and grant follow the catalog→Auth sync,
> no separate seed). Measured by reading the repo at commit `324ec6600`; nothing was built, run, or measured live, with one
> exception: the triage binding run recorded in `pvg-mod0230-kapali-kayit-04.md` (real host at commit `2bfe93f36`). Changed:
> (1) New section "Closed Catalog Registration" and new slice DL-11: `Diten.PvgService` carries a manifest for module
> code `case-intake-triage` with `IsTenantAssignable: false`, `IsBaseline` false, the four frontend routes, every page
> `IsNavigationVisible: false`, the actions the UI shows, and all five `pvg.case-intake-triage.*` keys. One startup push,
> not a background job; key and base URL from environment variables only. Two navigation text keys, `Nav.Module.CASEINTAKETRIAGE` and `Nav.Domain.PHARMACOVIGILANCE`,
> in the seven `SharedResource.*.resx` files.
> (2) New AC-36 (manifest matches the code), AC-37 (registration is inert and harmless), AC-38 (live, E5), and AC-39 (triage
> outcome binding, DL-4). AC count 39.
> AC-13 (f) gains one sentence: its named list grows by exactly one type when DL-11 lands. AC-35 (b) and AC-6 change as in
> (9). No other existing AC text changes.
> (3) New row OD-PVG-13 (the WP-0230-08 choice); new row OD-PVG-14 (working live screen, pending the owner, nothing
> authorized); new gaps G-23, G-24 (DL-4), and G-25 (owner decision, nothing authorized); the WP-0230-08 sentence under "Build Authorization"; the DL-7 "Kapsam dışı" pointer to DL-11;
> the Control Tower line of "Teslim dilimleri".
> (4) Lines that blocked this work now state the narrow exception and leave everything else blocked: the revision 14
> closing line, the two-gates paragraph, "Build Authorization" (authorized list and "Still forbidden"), "Ownership and
> Boundaries", "Repo Scope" (scope and "Still blocked"), "Runtime Constraints", "Build/Test Persistence (Mongo Store)"
> ("Not authorized"), "Service Port And Appsettings Policy", "Authorization Convention" (two lines), the runtime packet's
> forbidden list, "Follow-up Items", the MOD-0018 line of "Teslim dilimleri". "Audited Events" gains one note. "Test
> Expectations" gains a table row and an entry; "Ready-for-dev Checklist" gains one entry.
> (5) "Required Approval Gates" and "Validation Required Before Runtime Work Can Be Accepted" gain the `pvg.*` subscription
> tie (record, CT reading 2) and the catalog change.
> (6) DCP-004 (header note, §8 item 6, §8.1, §10 guard, gate, and "Audit trail gate" item 3, §11, packet list, change log),
> domain-config, and WP-0230-08 carry the same exception (KK-4), each once revision 15 is approved on main.
> (7) Sequencing (KK-7, KK-8, KK-9): a slice's sequence condition on another slice is the queue state `INTEGRATED`.
> WP-0230-DL10-R1 `INTEGRATED` is the condition for DL-5 and DL-11, in DL-5, DL-10, DL-11, DCP-004 §8 items 5 and 6, and
> WP-0230-08. WP-0230-DL10 went to `REWORK` on 2026-11-01, a final queue state; its delivery continues as WP-0230-DL10-R1, and
> R1's `INTEGRATED` covers the content of both. DL-10's own acceptance is not removed. Slices that cannot reach their evidence live stay `INTEGRATED`, with
> acceptance deferred, not lowered (G-23). OD-PVG-14 (b) reads "after DL-5 is `INTEGRATED`".
> (8) Who approves: the owner approves this DCP-004 change (`domain-config.md` line 96: DCP-004 changes by user approval).
> `docs/records/decisions/2026-10/pvg-mod0230-kalici-depo-02.md` covered revision 14 only and is not extended. The pack's HIGH
> approval path is unchanged.
> (9) This pass (2026-11-01, owner "Paketi düzelt"; `docs/records/decisions/2026-11/pvg-mod0230-kapali-kayit-05.md` KK-11 ... KK-15; `docs/records/audits/2026-10/pvg-wave8-verify-01/VERIFY-DL10.md`): AC-35 (b) measures the same answer
> as an unknown id, and its test is renamed (KK-11); AC-6 gains one sentence, and the cross-tenant 404 is written as open until
> DL-4's error-response work (KK-13); this revision's approval no longer waits for the store, while DL-11's start does (KK-12);
> AC-39 (b)'s sabotage and DCP-004 §10's mutation sentence are corrected (KK-14); the store delivery goes on in WP-0230-DL10-R1
> (KK-15), whose scope is set by its prompt, not here.
> Changed in existing delivery text, measured against commit `324ec6600`: AC-13 (f), AC-35 (b), AC-6; DL-4's finish (AC-39),
> DL-5's prerequisite, the DL-7 pointer, DL-10's last sentence. DL-11 is new. Not changed: the frontmatter; the measurement of
> any other acceptance criterion; any other content of DL-1 ... DL-10; `.antigravity/**`; MOD-0231, MOD-0232, MOD-0234. Seed data, grant code, menu entries, and operational
> use stay unauthorized; the catalog→Auth sync is the OD-PVG-1 path, not a seed; a person's role grant in dev, for
> measurement, is allowed; the operational runtime gate stays closed (KK-6). Open to the owner at this approval:
> `route` declared; the subscription tie; the automatic grants (SuperAdmin, Viewer); the two resx keys; the platform administrator's direct entitlement call (it writes a row for this module and, through the existing entitlement bridge, puts all five keys on that tenant's `Admin` role and the read key on its `Viewer` role; no menu entry). Order: this revision's approval does not wait for the store; DL-11 starts only after WP-0230-DL10-R1 is `INTEGRATED` (KK-12).
> A version-bound approval row for this version is still required (KK-4: pre-review, independent review, HIGH approval).
>
> **Revision 16 (2026-11-19, owner "şimdi düzelt" on G-25).** Authority: the owner's decision of 2026-11-19 on G-25
> ("şimdi düzelt") and on OD-PVG-15 and OD-PVG-16, recorded by the Control Tower in
> `docs/records/decisions/2026-11/pvg-mod0230-g25-karar-01.md` (committed with this revision's first text in `74fda9806`;
> the record is not a pack approval). Findings used: `docs/records/audits/2026-10/pvg-wave7-verify-01/VERIFY-DL7B.md` (the
> Edit finding), `docs/records/audits/2026-11/pvg-wave8-verify-02/VERIFY-DL10-R1.md` (DÜŞÜK-1), and
> `docs/records/audits/2026-11/pvg-wave10-verify-01/VERIFY-DL4E.md` (D-1). Measured by reading the repo at commit
> `36d10126a`; nothing was built, run, or measured live. Changed:
> (1) New section "Edit Keeps Stored Data" and new slice DL-12 (G-25): an update of a draft that was triaged or routed is
> refused with 409 and changes nothing; an update never erases `TriageOutcome`, `TriageReason`, or `RouteTargetQueue`; the
> item response returns the 15 stored fields G-25 names; the Edit form prefills every editable field, so a save without a
> change leaves every stored field as it was.
> (2) New AC-40 (update refused after triage or route), AC-41 (the item response carries the 15 fields), AC-42 (Edit
> prefill and round trip), AC-43 (the missing `" Mongo"` row; DL10-R1 DÜŞÜK-1), and AC-44 (`harness.Store.ReadCalls == 0`
> in AC-39 (a)'s test; DL4E D-1). AC count 44. No existing AC text changes: AC-39 stays as written; AC-44 measures its test file.
> (3) Two new decisions, both decided by the owner on 2026-11-19 (`pvg-mod0230-g25-karar-01.md` items 2 and 3): OD-PVG-15,
> option (a) - a new reason code, `PVG_INTAKE_DRAFT_NOT_EDITABLE` (constant `IntakeDraftNotEditable` in
> `PvgApplicationReasonCodes`), HTTP 409; OD-PVG-16 - under the build/test gate the item response returns all 15 fields,
> as a revision 16 exception to the "PHI/PII And Regulated Safety Controls" response rule and the MOD-0019 masking notes
> of "Entity Fields"; that rule and MOD-0019 masking of these fields stay mandatory conditions of the working live screen
> (OD-PVG-14) and of the operational runtime gate (DL-9), written there. No acceptance criterion of DL-12 waits for an
> owner decision.
> (4) Aligned: G-25 (owning slice) and the Build-Gate Gaps intro, "Build Authorization" (authorized list), the "Open
> Decisions" intro, the OD-PVG-14 row (the masking condition), "Entity Fields" (one sentence), "PHI/PII And Regulated
> Safety Controls" (one bullet), "Required Approval Gates" and "Validation Required Before Runtime Work Can Be Accepted"
> (one item each), "Failure Path to Verify" (one path), "Test Expectations" (one entry), "Ready-for-dev Checklist" (one
> entry), "Follow-up Items" (the G-25 sentence), and "Teslim dilimleri" (row and detail of DL-12).
> Not changed: the frontmatter (`form_field_count` stays 25; no field is added); DL-1 ... DL-11, their paths and their
> required evidence; the measurement of every other acceptance criterion; the gates (the operational runtime gate stays
> closed; nothing here replaces a deny-all adapter, OD-PVG-14); `.antigravity/**`; MOD-0231, MOD-0232, MOD-0234. DL-12's
> required evidence is E4 (state-changing UI, SOP §23.1); its work package integrates with E2 (tests), and its live
> acceptance is deferred, not lowered, because no write succeeds live (G-23; KK-8). Risk HIGH (contract and compliance).
> Correction within revision 16 (2026-11-19, independent review "KOŞULLU", no ENGEL; before approval and dispatch; no new
> revision number): the empty-field rule of AC-42 (d) is marked a CT reading (inference), with no words put in the owner's
> mouth (ORTA-1); the refusal tells the user its reason through one new page resx key in seven languages and its `form.js`
> mapping, measured by AC-42 (e), the text written by the l10n-agent (ORTA-2); the unreachable carrying guard is removed
> from the contract and from DL-12's paths, so the contract rules are now 1-5 (DÜŞÜK-1); AC-40 (d) - another tenant and a
> caller without the key never get `PVG_INTAKE_DRAFT_NOT_EDITABLE` (DÜŞÜK-2); AC-41 triages with `Duplicate` and gives
> every field its own fake text (DÜŞÜK-3); AC-43's line range (DÜŞÜK-4); the record's commit (DÜŞÜK-5); the end of the
> build/test exception if OD-PVG-14 path (b) is chosen (DÜŞÜK-6). AC count stays 44.
> A version-bound approval row for this version is still required.
>
> **Two gates, not one:**
>
> | Gate | State | Authorizes |
> |---|---|---|
> | **Build / test** | **OPEN** since 2026-08-09 | Backend code and tests in `services/Diten.PvgService/**`; starting the API host in local / dev / CI on its configured URL to run tests and smoke measurements; the single Gateway route family; the tenant UI. Local / dev / CI only. |
> | **Operational runtime** | **CLOSED** | Production or production-like use, supplier qualification, validation, real MOD-0019 / MOD-0023 / MOD-0031 adapters. |
>
> Not authorized under either gate today: seed data; permission seed or grant; background jobs; archive, void, export,
> delete, bulk-delete; AI behaviour. Mongo: since revision 14 (DEPO-01) the build/test gate authorizes the MOD-0230
> intake-draft store - one collection, tenant-first indexes, and the startup schema bootstrap, local / dev / CI only
> ("Build/Test Persistence (Mongo Store)", slice DL-10; DCP-004 §10 exception); no other collection, and no Mongo use
> under operational runtime without its own approval.
>
> Catalog: once revision 15 is approved on main (`docs/records/decisions/2026-10/pvg-mod0230-kapali-kayit-01.md`, `-02`, `-03`) the build/test gate authorizes one closed catalog
> registration of MOD-0230 ("Closed Catalog Registration", slice DL-11; DCP-004 §10 exception): a non-assignable, hidden
> manifest pushed once at start. That push is not a background job, and the catalog→Auth sync that carries its keys is
> the OD-PVG-1 path, not a seed. Seed data, grant code, menu entries, and operational use stay unauthorized; a person's
> role grant in dev, for the AC-38 measurement, is allowed.
>
> The operational runtime gate stays closed until real MOD-0019, MOD-0023, and MOD-0031 ship, the owner contracts in
> "MOD-0230 Owner-Approval Evidence Intake Template" are signed by their owners, a retention / legal-hold owner is
> named, and the operational runtime authorization row is approved. That row is `[ ]` and must not be checked.
> See DCP-004 §10 "Build gate vs operational runtime gate".

## Build Authorization (Non-Production) - 2026-08-09

**Historical build/test authorization of earlier versions (local / dev / CI only):**

Earlier-version approvals do not transfer. The direct 2026-11-20 owner records grant revision 21 scope/policy/shared-
file single-writer and bounded build/test preparation consent. The ready-for-dev metadata implements that human
approval; formal exact-version independent review/HIGH ledger records and a passed prompt/dispatch gate are still
required before a DL-12 product worker starts. Alias/RPC/clean-CI/Windows success remains unmeasured.

- `services/Diten.PvgService/**` - dedicated service (OD-7). The API host may be started in local / dev / CI on its
  default URL `http://127.0.0.1:5011` (`Program.cs`) or an `ASPNETCORE_URLS` override, only to run tests and E2/E3
  smoke measurements. Current `AGENTS.md` §3 allocates 5011 to PVG Service; `.claude/launch.json` keeps web-verify
  on 5002. Allocation is recorded; a local launch still does not prove that the port is free on a given machine.
- The tenant UI paths listed in "Repo Scope", including the MVC proxy controller
  `frontend/Diten.Web/Controllers/PharmacovigilanceCaseIntakeTriageController.cs`.
- `gateway/Diten.ApiGateway/ocelot.json` - the one MOD-0230 route family, via integration-agent only.
- Once revision 15 is approved on main: the closed catalog registration of MOD-0230 ("Closed
  Catalog Registration", slice DL-11), inside `services/Diten.PvgService/**`.
- DL-12 revision 21 has direct human scope/build-test consent: its exact paths and remaining record/dispatch gates are in its slice detail.
  Earlier revision 16 owner approval cannot authorize these changed bytes or permit current dispatch.
- Tests for the above.

**Slice 1 scope - commands and queries:**

| Surface | In slice 1 | Note |
|---|---|---|
| Create, Update | Yes | - |
| GetList, GetById | Yes | - |
| Triage, Route | Yes | Gated by `IPvgWorkflowTransitionGate` |
| **Archive / Void** | **No** | Requires `PVG-MOD0230-RetentionLegalHoldArchiveVoid-v1`; no compliance / legal-hold owner exists |
| **Export (incl. masked export)** | **No** | Requires a real MOD-0019 approval; masked-only export cannot be proven without a masking owner |
| Delete, BulkDelete | **Never** | Permanently excluded |
| Any AI behaviour | **No** | Governed-AI gates absent |

**Still forbidden:** production deployment, supplier qualification, validation approval, any Mongo collection /
index / schema bootstrap other than the MOD-0230 intake-draft store of DL-10 (revision 14), seed data, permission
seed / grant (a person's role grant in dev for the AC-38 measurement excepted; revision 15), background jobs (the one
registration push of DL-11 is a startup step, not a job; revision 15), menu entries, `.antigravity/**` edits, edits to
the `AGENTS.md` §3 port table without an Enterprise Architecture decision, other domains' packs, and any MedDRA data.

**Historical prerequisite (2026-08-09):** the stale ignored `services/Diten.PvgService/bin` and `obj` folders were to be
deleted before scaffolding. The tracked scaffold exists since commit `0860632f1` (2026-08-16).

**Implementation work packs:** `execution/domains/pharmacovigilance/work-packs/WP-0230-01` ... `WP-0230-07` carry
`status: ready`; `WP-0230-08` (module manifest / catalog) stays `blocked` until revision 15 is approved on main: the
choice it waited for is decided (OD-PVG-13), and its work is slice DL-11.
Two WP files
disagree with this pack and this pack wins by authority order (they are not changed by this revision):
`WP-0230-03` is titled "Mongo persistence"; until revision 13 persistence was in-memory only under the build/test
gate, and since revision 14 the build/test Mongo store is slice DL-10 of this pack, assigned through "Teslim
dilimleri", not through WP-0230-03 (DEPO-03 S-12: the WP file is not changed); and
`WP-0230-07` names the controller `CaseIntakeTriageController.cs` and the key family `pvg.case-intake-triage.*`
while the code uses `PharmacovigilanceCaseIntakeTriageController.cs` and `pvg.mod0230.intake.*`. Work is assigned
through "Teslim dilimleri".

> DCP-002 gate (2026-08-04): `python3 .antigravity/scripts/verify_module_id.py . --check-id MOD-0230 --name "Case Intake & Triage"` -> `OK MOD-0230: proven against Blueprint/registry.`

## Build-Gate Gaps (Measured 2026-10-21)

Static facts at commit `ce3be60cf`, plus the E2/E3 measurements of the PVG-M1-02 inspection
(`docs/records/audits/2026-10/pvg-m1-02-inspection-01/INSPECTION-NOTE.md`, measured 2026-10-20). Two statements in
that note are wrong and are corrected here: `ocelot.json` carries `AuthenticationOptions` on 2 routes (the
`/api/v1/uploads` pair), not 4; and the service does check permission keys (`pvg.mod0230.intake.*`). Each gap names
the delivery slice that owns it. Row G-16 and the 2026-10-22 additions to G-5 and G-15 are static facts measured at
commit `8e13f3787` (independent review 02, `docs/records/reviews/MOD-0230/2026-10-21-b48500cf.md`). Rows G-17 ... G-22
(revision 04, intake fields AL-1 ... AL-7) are static facts measured on 2026-10-22 at commit `0a900f634` (rebuilt as
`26384dceb`, same code tree; the branch history was rebuilt because approvals.tsv is append-only) (`grep` over
`services/Diten.PvgService/src`, `services/Diten.PvgService/tests`, and the MOD-0230 frontend paths of "Repo Scope").
Row G-23 (revision 15) is a static fact measured by reading on 2026-10-31 at commit `324ec6600`
(`pvg-mod0230-kapali-kayit-02.md`); no slice owns it. Row G-24 rests on the run recorded in `pvg-mod0230-kapali-kayit-04.md`;
row G-25 is measured by reading on 2026-10-31 at the same code; revision 16 read it again at commit `36d10126a`
(unchanged; facts in "Edit Keeps Stored Data").

| # | Gap | Measured fact | Owning slice |
|---|---|---|---|
| G-1 | No JWT validation in PvgService | `Program.cs` registers routing and the PVG host only; no authentication middleware. PvgService projects reference only their own projects; no `*.csproj` references `Diten.Platform.Common`. | DL-4 |
| G-2 | Tenant and actor come from request headers | `PvgCaseIntakeTriageEndpoints.cs` reads `X-Diten-Tenant-Context`, `X-Diten-Actor-Id`, `X-Diten-Actor-Kind`. The Gateway resolves the tenant into `X-Tenant-Id` (`gateway/Diten.ApiGateway/Middleware/TenantResolutionMiddleware.cs`) and neither writes nor strips `X-Diten-*`. The MVC proxy fills both headers from the session token, but a caller that reaches the Gateway or the service directly chooses its own tenant and actor. `multi-tenancy.md` names `X-Tenant-Id` via `TenantResolutionMiddleware` as the single tenant source, and `security-jwt.md` requires it to match the token's tenant claim. | DL-4 |
| G-3 | Permission keys differ from this pack | The service checks `pvg.mod0230.intake.{read,create,update,triage,route}` (`PvgIntakeDraftApplicationService.cs` lines 7-11), pinned by `PvgApplicationContractShapeTests.cs`. This pack proposes `pvg.case-intake-triage.*`. Neither family exists in `Diten.AuthService` or `Diten.Web`. Target family selected 2026-10-21 on the PVG side (OD-PVG-1): `pvg.case-intake-triage.*`; not applied yet (decision approved 2026-10-27, record `docs/records/decisions/2026-10/pvg-mod0230-od-pvg-1-izin-01.md`; implementation pending in DL-6). | DL-6 |
| G-4 | MVC controller carries `[Authorize]` only | `PharmacovigilanceCaseIntakeTriageController.cs`: class-level `[Authorize]`, zero `[HasPermission]` across its 10 actions; `Index`, `Create`, `Edit`, `Details` return views without a permission check (UAS-001 gap). | DL-7 |
| G-5 | No audit write | Mutations return a `PvgAuditIntent` built after the store write; the application service has no audit sink or outbox dependency; the host registers none; the API response drops the intent. `tests/architecture/audit-ledger/Diten.PvgService.md` records no trace and lists the four MOD-0230 write commands as known debt. No read audit either (added 2026-10-22): `GetDraftByIdAsync` (`PvgIntakeDraftApplicationService.cs` line 337) opens one safety case and writes no record; AUD-001 §7 requires one ("Audited Events", AC-18). | DL-5 |
| G-6 | Startup is not fail-closed for missing dependencies | `PvgServiceApiRuntimeOptions.ThrowIfUnsafe()` checks two flags only; the four ports and the store are registered only when `Pvg:Runtime:UseNonProductionAdapters` is true; `/health/ready` reports flags, not dependencies. E3 B3: production-like + `Pvg:Runtime:OperationalRuntimeAuthorized=true` + no adapters -> host starts, `/health/ready` 200, list call with full headers -> HTTP 500 with empty body. Test `Production_like_authorized_startup_does_not_register_non_production_adapters` asserts the five missing registrations as success. | DL-3 |
| G-7 | Operational runtime authorization is a configuration flag | `Pvg:Runtime:OperationalRuntimeAuthorized` is read from environment variables or command line (`Program.cs`, `PvgServiceApiHost.cs`); it is not bound to any approval evidence. | DL-3 |
| G-8 | Error model | Endpoints map `Succeeded` to 200, `Invalid` to 400, and every other outcome to 409 - including not-found (`IntakeDraftNotFound` is returned as `Blocked`), permission denied, and missing tenant / actor / correlation context. This pack requires 404 / empty for not-found and cross-tenant and 401/403 for unauthorized; `multi-tenancy.md` requires 400 for a missing tenant header. | DL-4 |
| G-9 | Validation runs before the permission gate | `CreateDraftAsync` and `UpdateDraftAsync` validate first; E3 f: an unauthorized caller receives field validation reason codes (safe codes only). Small. | DL-4 |
| G-10 | Persistence is in-memory | `InMemoryPvgIntakeDraftRepository` (process-local dictionary keyed by tenant); no Mongo driver, collection, index, or migration. `PvgIntakeDraftIndexCatalog` declares a collection name and two index definitions as data only. Revision 14 (DEPO-01): the build/test Mongo store is slice DL-10; this row stays a measured fact until DL-10 is accepted. | DL-10 |
| G-11 | Backend layout differs from Golden Reference | Code: `Application/RegPvBase/*` with one `PvgIntakeDraftApplicationService`; commands `CreateIntakeDraftCommand`, `UpdateIntakeDraftCommand`, `TriageIntakeDraftCommand`, `RouteIntakeDraftCommand`; queries `GetIntakeDraftListQuery`, `GetIntakeDraftByIdQuery`; no `Features/` folder; no `*Handler` classes; no MediatR. | DL-2 |
| G-12 | Port-conformance names are not in code | `docs/reference/architecture/pvg-reg-pv-base-port-contracts-v1.md` is committed and defines C-01 ... C-17 against `PvgStaticFieldPolicy`, `PvgStaticTransitionGate`, `PvgPendingEvidenceStore`, `IPvgSafetyPartnerAdapter`, `PvgPortResult`, `AddRegPvBasePorts`, and key `Pvg:RegPvBase:UseNonProductionAdapters`; none occurs in `services/Diten.PvgService` (`git grep`, 0 files) and no test names a C-id. Code uses `DenyAll*` adapters, a fourth port `IPvgPermissionGate` not in the document, and `Pvg:Runtime:*` keys. | DL-1 |
| G-13 | Port 5011 | Not in the `AGENTS.md` §3 table; `AGENTS.md` lists 5011 (`PvgService`) among ports in use awaiting an Enterprise Architecture decision. `.claude/launch.json` entry `web-verify` starts Diten.Web on 5011, so both cannot run locally on defaults. (Decision approved 2026-10-27, records `docs/records/decisions/2026-10/pvg-mod0230-od-pvg-7-port-01.md` and `-port-02.md`: `web-verify` moved to 5002; the `AGENTS.md` §3 table row is pending a setup PR that makes room.) | DL-3 |
| G-14 | DataTable verifier gaps | `python3 .antigravity/scripts/verify_datatable_page.py . --area Pharmacovigilance --module CaseIntakeTriage --reference compact --api-profile proxy --format gaps` printed 18 gaps: data mode undeclared; old skeleton instead of `_TableSkeleton`; `_Filter` and `_IndexL10n` partial includes not found; form view model not found under `frontend/Diten.Web/Models`; the remaining 13 items (bulk delete, export, import, select-all, reload-with-toast and clear-selection wiring) are tied to bulk / export features this pack excludes. Since this revision the frontmatter declares `data_mode: server` (OD-PVG-8); re-run after this edit (2026-10-21) still prints 18 gaps - the data-mode item names `_DataTable.cshtml`, which carries no `data-dt-data-mode` attribute yet (DL-7). | DL-7 |
| G-15 | No concurrency check on update | `InMemoryPvgIntakeDraftRepository.ReplaceAsync` overwrites without a version check (last write wins). Added 2026-10-22: no record version exists in any layer. `IPvgIntakeDraftStore.ReplaceAsync` (line 12) takes no expected version and returns `bool`; `PvgIntakeDraftApplicationService` reads `false` as `IntakeDraftNotFound` at all three call sites (update line 157, triage line 239, route line 321); the API request records in `PvgCaseIntakeTriageEndpoints.cs`, the MVC form inputs in `PharmacovigilanceCaseIntakeTriageController.cs`, and the JS carry no version (`git grep -i 'version\|etag\|rowversion\|concurrency'` over these paths finds only the `asp-append-version` cache-busting attribute in the views). Ownership: store contract and service calls DL-2 (AC-12); API transport DL-4 (AC-19); MVC / JS transport DL-7 (AC-20). | DL-2 |
| G-16 | The list shows at most the first 100 records | `wwwroot/assets/js/Pharmacovigilance/CaseIntakeTriage/index.js` `buildListUrl` (lines 28-35) sets `pageNumber=1` and `pageSize=100` on every request; the DataTable is not server-side (no `serverSide` option, no total fields); the MVC proxy `List` action clamps `pageSize` to 1 ... 100; `IPvgIntakeDraftStore.ListAsync`, `PvgIntakeDraftQueryResult`, and `PvgCaseIntakeApiResponse` return items only - no total or filtered count. A tenant with more than 100 intake drafts cannot reach the 101st: a functional defect of the build/test screen. `data_mode: server` and the table attribute alone do not fix it. WP-0230-07 has no acceptance record and is not counted as done while this holds. API-side counts: DL-4 (AC-19); screen: DL-7 (AC-20: the shared list component `DitenDataTable.createList` in server mode sends DataTables `start` / `length`, and the MVC proxy maps them to `pageNumber` / `pageSize`; revision 12). | DL-7 |
| G-17 | Product is one free-text field (AL-1) | `PvgIntakeField` has 16 members including `SuspectProductText = 10`; `SafetyCaseIntake.SuspectProductText` is `string?`; `PvgIntakeFieldDefinition.ApprovedFields` lists it as optional, regulated-safety. `SuspectProductText` occurs in 9 source files, `_Form.cshtml`, the MVC controller, and 5 test files (`PvgApplicationContractShapeTests.cs` pins it). No product list, product role, Global Product id, GSKU, or lot number exists: `grep -iE 'GlobalProduct\|Gsku\|LotNumber'` finds nothing. Model and validation DL-2 (AC-21, AC-22); API DL-4 (AC-31); screen DL-7 (AC-32). | DL-2 |
| G-18 | No awareness moment and no company recipient (AL-2) | The only timestamp of the record is `ReceivedAtUtc`; `grep -iE 'Awareness\|CompanyRecipient'` finds nothing. Model and validation DL-2 (AC-23, AC-24); API DL-4; screen DL-7. | DL-2 |
| G-19 | No event country and no report type (AL-3, AL-4) | Neither is a member of `PvgIntakeField` or a property of `SafetyCaseIntake`; `grep -iE 'EventCountry\|ReportType'` finds nothing. PvgService makes no `/api/lookups` call and holds no country list. Model and validation DL-2 (AC-25, AC-26, AC-27). | DL-2 |
| G-20 | No validity result (AL-5) | MOD-0230 code has no validity field. The only match in PvgService is MOD-0231's `SignalMinimumAssessment.CaseValidityStatus` / `CaseValidityReason` (`Domain/CaseProcessing/SignalMinimumAssessment.cs`) - another pack's field, not consumed here (XMC-001). Model and triage rule DL-2 (AC-28). | DL-2 |
| G-21 | Reporter is a type plus a free-text summary (AL-6) | `SafetyCaseIntake` holds `ReporterType` (`string`) and `ReporterContactSummary` (`string?`); no reporter source, source id, or snapshot fields; `grep -iE 'ReporterSource\|ReporterSnapshot'` finds nothing. Model and validation DL-2 (AC-29, AC-30). | DL-2 |
| G-22 | No read access to MOD-0290, MOD-0150, MOD-0288, or a country list | PvgService projects reference only their own projects (`*.csproj`); no `HttpClient` and no call to another service in `services/Diten.PvgService/src`. Each read waits for its owner contract ("Required Interface Contracts"); the pickers of the screen are DL-7 (AC-32). | DL-2 |
| G-23 | No working live screen exists under the build/test gate | `IPvgPermissionGate` has one production implementation, `DenyAllPermissionGate`, registered in the host (`PvgServiceApiHost.cs:90-96`). No slice or acceptance criterion replaces it: DL-5 covers the audit write and DL-6 the key constants. The real field-security adapter belongs to the operational gate (MOD-0019), so list and create would still be refused if the permission gate alone changed. Tests reach allowed paths only through allow stubs in test code. DL-11 opens the page, not the data ("Closed Catalog Registration"). Required evidence that cannot be reached live while this holds (slice table; `pvg-mod0230-kapali-kayit-02.md` counts tests with allow stubs as E2): DL-2 E4; DL-4 E4 (its refusal paths can be, the paths of a stored record cannot); DL-5 E5; DL-7 E4; DL-10 E4 (its start, bootstrap, and readiness can be, a write through the API cannot); DL-6 E5 in part (AC-38 reaches the key catalog and the MVC gate, not an allowed call in the service). DL-9 E5 is closed by design. DL-1 E1, DL-3 E3, DL-8 E3, and DL-11 E5 can be reached. No slice's level changes here. Acceptance of the listed slices stays deferred, not lowered; they remain `INTEGRATED` until a live path exists (`pvg-mod0230-kapali-kayit-04.md` KK-8; SOP §23.1). | open, OD-PVG-14 |
| G-24 | A triage with a chosen outcome stops at JSON binding | `Details.cshtml` requires a choice in `TriageOutcome`; `TriageFormInput.ToPayload` sends it as text; `PvgCaseIntakeTriageRequest.TriageOutcome` is `PvgTriageOutcome?`, a plain enum, and PvgService has no JSON string-enum converter. Measured (`pvg-mod0230-kapali-kayit-04.md`): the text `"Triaged"` gets 400 with an empty body before the permission gate; `null` and the number `1` get 409 with `PVG_PERMISSION_DENIED`. The proxy passes the empty body on as `{}` (`TenantShellProxyResponse.cs`), and `details.js` then shows its general error. So the `TRIAGE` button gets no controlled refusal today, and triage would still fail if the gates opened. `PvgCaseIntakeTriageWebTests.cs` measures the proxy side only. The fix and AC-39 are in `PvgCaseIntakeTriageEndpoints.cs`. | DL-4 |
| G-25 | Edit drops stored data | Measured by reading. The item response (`PvgCaseIntakeDraftResponse`) omits 15 stored fields: `IntakeChannel`, `SourceType`, `SourceReference`, `ReceivedAtUtc`, `ReporterType`, `ReporterContactSummary`, `PatientSubjectCode`, `EventOnsetDate`, `AdverseEventNarrative`, `Seriousness`, `IntakePriority`, `TriageOutcome`, `TriageReason`, `RouteTargetQueue`, `EvidenceLinkReferences`. `UpdateDraftAsync` has no status check and rebuilds the record (`BuildIntake`), so an update sets the status back to `IntakeUpdated` and erases `TriageOutcome`, `TriageReason`, and `RouteTargetQueue`. The Edit form does not prefill the optional `ReporterContactSummary`, `EventOnsetDate`, and `EvidenceLinkReferences`, so saving erases them too (`docs/records/audits/2026-10/pvg-wave7-verify-01/VERIFY-DL7B.md`). No test measures this. No write succeeds live today, so no data is lost yet. Revision 15 did not fix it. Revision 16 (owner, 2026-11-19, "şimdi düzelt"): read again at commit `36d10126a`, unchanged; fixed by slice DL-12 ("Edit Keeps Stored Data", AC-40 ... AC-42). | DL-12, authorized by revision 16 |

Gateway note: route-level `AuthenticationOptions` is absent on most routes by repo norm; the Gateway applies
authentication and `TenantResolutionMiddleware` pipeline-wide. E3 G1 / G4 (dev profile, 2026-10-20) observed anonymous
and forged-Bearer requests reaching the API; production-profile Gateway behaviour was not measured. The open security
gap is on the service side (G-1, G-2), not in the route entries.

## Open Decisions (Owner Decision Pending)

The owner marked all ten rows "Evet" (yes) on 2026-10-21, adopting the recommended option of every row. Record:
`docs/records/decisions/2026-10/pvg-mod0230-open-decisions-01.md@4fe62fdc3`. The last column states the result. Four
rows are fully decided (OD-PVG-4, OD-PVG-5, OD-PVG-8, OD-PVG-10). Six rows are decided on the PVG side only and wait
for another owner's approval named in that column (OD-PVG-1, OD-PVG-2, OD-PVG-3, OD-PVG-6, OD-PVG-7, OD-PVG-9); they
are not actionable until that approval is recorded, and the acceptance criteria that depend on them stay open.
Revision 11 (2026-10-27): the owner gave the waiting approval of OD-PVG-1, OD-PVG-2, OD-PVG-6, and OD-PVG-7 (record
paths in the last column); OD-PVG-3 and OD-PVG-9 still wait. Revision 13 (2026-10-28) adds to the OD-PVG-10 result
how AC-14 reads that decision (by category, not by count); no decision changed. This
section records decisions only: it is not the version-bound pack approval row (CT-APR-01 / CT-APR-02), not another
module owner's approval, and it does not open the operational runtime gate.

Revision 05 (2026-10-22) added two rows, OD-PVG-11 and OD-PVG-12, for behaviour the first two intake-field decision
records did not settle (review 04 F-3 and F-1). The owner decided both on 2026-10-22, adopting the recommended option:
`docs/records/decisions/2026-10/pvg-mod0230-intake-fields-03.md` KR-1 (OD-PVG-11) and KR-2 (OD-PVG-12); the same
record's KR-3 settles the country copied from a linked source ("What is stored" below). The rules are applied from
today; QPPV receives KR-1 and KR-2 for information. The answers of OD-PVG-1 ... 10 are unchanged.

Revision 15 (2026-10-31) adds two rows: OD-PVG-13, the WP-0230-08 choice (decided), and OD-PVG-14, a working live screen
under the build/test gate (pending the owner; nothing authorized). The answers of OD-PVG-1 ... 12 are unchanged. Of the
fourteen rows, eleven are fully decided; OD-PVG-3 and OD-PVG-9 wait for another owner's approval; OD-PVG-14 waits for the
owner.

Revision 16 (2026-11-19) adds two rows for slice DL-12, OD-PVG-15 (the reason code of the refused update) and OD-PVG-16
(the 15 stored fields in the item response before MOD-0019 masking); the owner decided both on 2026-11-19
(`docs/records/decisions/2026-11/pvg-mod0230-g25-karar-01.md`). The answers of OD-PVG-1 ... 14 are unchanged; the
OD-PVG-14 row gains the masking condition of OD-PVG-16. Of the sixteen rows, thirteen are fully decided; OD-PVG-3 and
OD-PVG-9 wait for another owner's approval; OD-PVG-14 waits for the owner.

| ID | Decision | Facts | Recommended option | Who decides | Owner decision (2026-10-21) |
|---|---|---|---|---|---|
| OD-PVG-1 | Single permission-key family | G-3. No key of either family is seeded, granted, emitted in a JWT, or enforced by a shipped `[HasPermission]`, so neither is "published" under PKS-001 §2. The `pvg.*` namespace is not yet listed in PKS-001 §4. | Adopt `pvg.case-intake-triage.{read,create,update,triage,route}`; change the five service constants and the shape test (DL-6); no alias is needed because no key is published. `triage` and `route` are registered here as PKS-001 Tier-3 actions. Reason: PKS-001 §1 makes the middle segment a resource, not a module ID (module code is not a permission namespace); the name matches the Gateway route family and MVC route; cost is five constants and one test. | PVG paket sahibi; MOD-0018 owner confirms catalog / grant ownership and the `pvg.*` namespace | PVG side decided 2026-10-21 (owner): target family `pvg.case-intake-triage.*`. **Approved 2026-10-27** (owner as MOD-0018 / Auth owner, "izin-evet"; `docs/records/decisions/2026-10/pvg-mod0230-od-pvg-1-izin-01.md`): keys `pvg.case-intake-triage.{read,create,update,triage,route}`; the `pvg.*` namespace row was added to PKS-001 §4 in that record's commit; catalog and grant follow the catalog→Auth sync path, no separate seed. Implementation pending: DL-6 (constants, shape test, AC-4), DL-7 (MVC permission checks through `RequirePage` / `RequireJson` over `PermissionClaims.HasPermission`, AC-2; revision 12). |
| OD-PVG-2 | Gateway-service tenant / actor context contract | G-1, G-2 | The service validates the JWT itself (issuer / audience as for other tenant services), takes the actor from the validated subject claim, takes the tenant from `X-Tenant-Id` as written by the Gateway and requires it to equal the token's tenant claim; `X-Diten-Tenant-Context` and `X-Diten-Actor-*` stop being authoritative and are ignored. Reason: one tenant source per `multi-tenancy.md`, claim match per `security-jwt.md`, and no change to Gateway code outside the route family (protected). | PVG paket sahibi with Enterprise Architecture (owner, MIMARI-01); MOD-0018 owner for claim names | PVG side decided 2026-10-21 (owner). **Approved 2026-10-27** (owner as Enterprise Architecture under MIMARI-01 and as MOD-0018 / Auth owner, "kimlik-evet"; `docs/records/decisions/2026-10/pvg-mod0230-od-pvg-2-onay-01.md`): the recommended contract; claim names: tenant `tenant_id` (corrected 2026-10-27 by `docs/records/decisions/2026-10/pvg-mod0230-od-pvg-2-onay-02.md`, ODPVG2-02, owner "claim-duzelt" as MOD-0018 / Auth owner: AuthService issues `tenant_id`; ODPVG2-01 wrote `TenantId`), actor the validated subject claim. Implementation pending in DL-4 (AC-5). |
| OD-PVG-3 | Error-model mapping | G-8 | Not-found and cross-tenant -> 404 with a safe reason code and no record data; missing or invalid token -> 401; permission denied -> 403; missing tenant context -> 400; validation -> 400; duplicate, workflow-blocked, evidence-blocked, concurrency conflict -> 409; unexpected failure -> 500 with a non-empty safe envelope. Reason: matches `multi-tenancy.md`, `security-jwt.md`, and "Failure Path to Verify". | PVG paket sahibi; MOD-0041 / Ops for the regulated envelope | PVG side decided 2026-10-21 (owner): status-code mapping decided; awaiting MOD-0041 / Ops approval of the regulated error envelope - not actionable until then. |
| OD-PVG-4 | Backend file convention | G-11 | Record the `Application/RegPvBase/*` application-service layout as a documented deviation (technical debt) for slice 1; do not rename. Reason: PvgService does not use MediatR; renaming the four commands would add new names to the audit ledger's known-debt list, which may only shrink (AUD-001); the API and RegPvBase suites pin the current names. Revisit when DL-5 lands. | PVG paket sahibi | Decided 2026-10-21 (owner): recommended option adopted. |
| OD-PVG-5 | Form of startup fail-closed | G-6 | When the host is production-like, refuse to start unless every constructor dependency of `PvgIntakeDraftApplicationService` resolves (checked during service registration or provider build); in every environment `/health/ready` returns 503 when a required port or the store is missing. Reason: refusal at start is the strongest form and matches the two existing flag refusals; the readiness check covers non-production hosts. | PVG paket sahibi; startup policy approval also sits in "Required Approval Gates" | Decided 2026-10-21 (owner): recommended option adopted. |
| OD-PVG-6 | Binding the operational-runtime flag to evidence | G-7 | Until the operational runtime authorization row is approved, `Pvg:Runtime:OperationalRuntimeAuthorized=true` is set only inside tests; a static CI scan fails when any committed configuration, launch profile, workflow, or deployment file sets it. When runtime is later approved, the host also requires a configured reference to that approval row. Reason: a flag cannot prove approval; the scan is cheap and measurable now. | PVG paket sahibi with Enterprise Architecture (owner, MIMARI-01) | PVG side decided 2026-10-21 (owner): CI scan decided. **Approved 2026-10-27** (owner as Enterprise Architecture under MIMARI-01, "bayrak-evet"; `docs/records/decisions/2026-10/pvg-mod0230-od-pvg-6-bayrak-01.md`): when `Pvg:Runtime:OperationalRuntimeAuthorized=true` the host also requires `Pvg:Runtime:ApprovalReference`; a missing, empty, or whitespace value refuses the production-like start; a CI check fails when a committed `ApprovalReference` value is not found in the repo's approval records. Record format, the file the check reads, and test names are set by the WP prompt. Implementation pending in DL-3 (AC-10). |
| OD-PVG-7 | Port allocation | G-13 | Enterprise Architecture allocates 5011 to `Diten.PvgService` in the `AGENTS.md` §3 table, and the `web-verify` entry in `.claude/launch.json` moves to another port. Reason: 5011 is already in `Program.cs`, the four Gateway routes, domain-config (OD-7), and DCP-004; moving `web-verify` touches one local launch entry. | Enterprise Architecture (owner, MIMARI-01); repo owner for `.claude/launch.json` | PVG side decided 2026-10-21 (owner): PVG takes the request to Enterprise Architecture. **Approved 2026-10-27** (owner as Enterprise Architecture under MIMARI-01 and as repo owner for `.claude/launch.json`, "port-evet"; `docs/records/decisions/2026-10/pvg-mod0230-od-pvg-7-port-01.md`, amended by `docs/records/decisions/2026-10/pvg-mod0230-od-pvg-7-port-02.md`): 5011 belongs to `Diten.PvgService`; `web-verify` moved to 5002 and the Gateway CORS origin for it from 5011 to 5002. The `AGENTS.md` §3 table row is **not** written: it does not fit the instruction-size budget (ODPVG7-02) and waits for a setup PR that makes room in `AGENTS.md`; until then `AGENTS.md` still lists 5011 among ports awaiting an Enterprise Architecture decision. |
| OD-PVG-8 | `data_mode` for the list | G-14; the list endpoint is server-paged (`pageNumber`, `pageSize`); intake records are unbounded. | `data_mode: server` in the frontmatter (declared there since this revision) and `data-dt-data-mode="server"` on the table (DL-7). Reason: `module-pack-standard.md` §3 maps an unbounded entity list to `server`. | PVG paket sahibi | Decided 2026-10-21 (owner): recommended option adopted. |
| OD-PVG-9 | Audit write path for K2-class commands | G-5. AUD-001 §4.3 K2: for GxP records, no audit record means no operation. AUD-001 §5 K4: PVG has no audit trace; new write commands are blocked until the shared forwarder package exists. Revision 14 (measured 2026-10-29): the package exists on `main` - `Diten.BuildingBlocks.CentralAudit` (BL-501, K4 = A), used by InventoryService and SupplyChainService. It runs as a MediatR `IPipelineBehavior` (`CentralAuditServiceCollectionExtensions.cs` line 42) and is K2-safe only when the event is written into the command's Mongo transaction (`CentralAuditTransaction.EnlistAsync`, `CentralAuditRecorder.cs` line 28); PvgService has no MediatR today (OD-PVG-4) and no Mongo store (G-10, DL-10). | Wait for the K4 shared forwarder (path `b`) and the MOD-0021 owner contract, then deliver DL-5; until then, keep every MOD-0230 mutation unable to succeed outside tests (deny-all permission gate). Reason: path `a` is Platform-only and copying the MDM forwarder is forbidden by AUD-001 §5. | Control Tower (K4 package); MOD-0021 owner; PVG paket sahibi | PVG side decided 2026-10-21 (owner). Revision 14: the K4 package exists; still awaiting the decision on how PvgService enters it (open, DEPO-01 open items: D-2) and its delivery, the MOD-0021 owner contract, and DL-10 (DEPO-01 KD-3) - not actionable until then; the deny-all permission gate stays. |
| OD-PVG-10 | Verifier items tied to excluded features | G-14 | Record the bulk-delete, export, import, select-all, and related wiring items as a "known deviation" for this module (they contradict the permanent exclusions); fix the other five items in DL-7. Reason: the list-screen touch protocol requires an owner answer; the exclusions are owner decisions already recorded in this pack. | PVG paket sahibi | Decided 2026-10-21 (owner): recommended option adopted. Revision 13 (2026-10-28): AC-14 states this deviation by these categories (bulk delete, export, import, select-all, clear-selection, and the wiring tied to them), not by the count "13" of 2026-10-21; the BL-452 server-export item the verifier adds in server mode is an export item (wave 5 DoR `docs/records/audits/2026-10/pvg-wave5-dor-01/DOR.md` "CT okumaları" 1; review `docs/records/reviews/MOD-0230/prompts/WP-0230-DL7A-v1.2-inceleme-01.md` F-4). |
| OD-PVG-11 | `ReporterCountry` = "unknown" and unchanged stored codes once the country list exists (revision 05) | Review 04 F-3. EK-1 (`pvg-mod0230-intake-fields-02.md`) makes "unknown" the only accepted value of both country fields **until** the list arrives; AL-3 gives the "unknown" option to the **event** country; no record says whether `ReporterCountry` accepts a new or changed "unknown" once the list is present or its read is interrupted, nor what an update does with an unchanged stored list code while the list read is interrupted or after the code has left the list. These were the open cells of the "Country rule table" ("Entity Fields") in the revision 05 draft; they are now filled by KR-1. | (a) `ReporterCountry` keeps accepting "unknown" in every list state, like `EventCountry`; it stays a non-identifier ("Reporter identifiers"). (b) An unchanged stored list code is kept on update in every list state; only a new or changed code is checked against the list. Reason: PV refuses no notification (EK-3); "unknown" and null already mean "no country" for the reporter; a GxP record is not changed by a later list change (AL-6 snapshot principle). | PVG paket sahibi; QPPV if the reporter-country value is treated as regulatory content | **Evet — intake-fields-03 KR-1** (owner, 2026-10-22): recommended option (a) and (b) adopted; applied in the "Country rule table", Validation Rules, and AC-26. QPPV: for information. |
| OD-PVG-12 | Removing a reporter link on update (revision 05) | Review 04 F-1. AL-6 and EK-4 say a link is made by selection or by the one-time CRM search and that the link id stays when the snapshot is edited; no record said whether a user may remove an existing link (turn a `Crm` / `PersonDirectory` reporter into `Manual`). Now settled by KR-2: removal only through the explicit `RemoveReporterLink` marker; an update without the selection pair and without the marker on a linked record stays rejected 400 (no silent unlink; AC-29). | Allow removal only as an explicit action: the update carries an explicit "remove link" marker instead of simply omitting the pair; the server then writes `ReporterSource = Manual`, clears `ReporterSourceId`, keeps the snapshot values as typed values, and the audit record names the change (field names only). Reason: an omitted pair cannot be told apart from a client defect; an explicit marker is measurable. | PVG paket sahibi; QPPV (the reporter link is the basis of MOD-0231's duplicate check, AL-7) | **Evet — intake-fields-03 KR-2** (owner, 2026-10-22): recommended option adopted; the marker is `RemoveReporterLink` (boolean), applied in the "Reporter selection contract", Validation Rules, Failure Path, and AC-29 / AC-31 / AC-32 / AC-33. QPPV: for information. |
| OD-PVG-13 | Catalog registration of MOD-0230: the WP-0230-08 choice - A defer, B register non-assignable, C register fully (revision 15) | Every screen action needs a key (AC-2); no `pvg.case-intake-triage.*` key exists under `services/Diten.AuthService`, so no role can hold one and nobody can open the screen (record, measured 2026-10-31 at `c89fda3c4`, by reading). Option A assumed the screen opens by direct address; since DL-7's permission check an unauthorized user gets 403 there. Option C advertises a regulated module whose masking, workflow, and evidence dependencies do not exist. | Option B, narrowed: `IsTenantAssignable: false`, every page `IsNavigationVisible: false`, pushed by `Diten.PvgService` when the key and the base URL are both set, the URL is a valid absolute http/https address, and the host is not production-like, no Platform or Auth code. All five keys are declared, `route` included (CT reading). | Owner | **Evet, sürsün** (owner, 2026-10-31; `docs/records/decisions/2026-10/pvg-mod0230-kapali-kayit-03.md`): `docs/records/decisions/2026-10/pvg-mod0230-kapali-kayit-01.md` KK-1 ... KK-6 hold with the corrections of `docs/records/decisions/2026-10/pvg-mod0230-kapali-kayit-02.md`; option B, narrowed, applied in "Closed Catalog Registration", slice DL-11. Open to the owner at this approval: `route` declared; the subscription tie; the automatic grants (SuperAdmin, Viewer); the two resx keys; the platform administrator's direct entitlement call (it writes a row for this module and, through the existing entitlement bridge, puts all five keys on that tenant's `Admin` role and the read key on its `Viewer` role; no menu entry). |
| OD-PVG-14 | Working live screen under the build/test gate (revision 15) | G-23. After DL-11 an authorized user sees the page and the form; the list returns no records and saving is refused. OD-PVG-9 and AUD-001 K2 make that deliberate. `domain-config.md` defines the ports as "interface + deny default only". `pvg-mod0230-kapali-kayit-03.md` re-confirms the closed registration with this known and leaves this row open. Required evidence that cannot be reached live while this holds (slice table; `pvg-mod0230-kapali-kayit-02.md` counts tests with allow stubs as E2): DL-2 E4; DL-4 E4 (its refusal paths can be, the paths of a stored record cannot); DL-5 E5; DL-7 E4; DL-10 E4 (its start, bootstrap, and readiness can be, a write through the API cannot); DL-6 E5 in part (AC-38 reaches the key catalog and the MVC gate, not an allowed call in the service). DL-9 E5 is closed by design. DL-1 E1, DL-3 E3, DL-8 E3, and DL-11 E5 can be reached. No slice's level changes here. | None; the two paths are stated, not chosen. (a) It stays refused until the operational gate opens. (b) Local / dev-only allowing adapters on synthetic data, refused on a production-like host, only after DL-5 is `INTEGRATED` (K2; `pvg-mod0230-kapali-kayit-04.md` KK-9). Path (b) would require changing the "interface + deny default only" rule in `domain-config.md`. | Owner | **Pending owner.** Nothing is authorized by this row or by this revision. Revision 16 (OD-PVG-16, owner 2026-11-19, `docs/records/decisions/2026-11/pvg-mod0230-g25-karar-01.md` item 3): whichever path is chosen, a working live screen is a **mandatory condition** of MOD-0019 field masking applied to the 15 stored fields of the item response ("Edit Keeps Stored Data", rule 3) and of the "PHI/PII And Regulated Safety Controls" response rule being met; the build/test exception of revision 16 does not carry over. |
| OD-PVG-15 | Reason code of the refused update (revision 16, DL-12) | "Edit Keeps Stored Data": no code in the service names "this draft can no longer be updated". `PvgApplicationReasonCodes` holds only `PVG_INTAKE_DRAFT_NOT_FOUND` and `PVG_INTAKE_DRAFT_VERSION_CONFLICT` (`PvgApplicationReasonCodes.cs:5-6`); `PVG_OPERATION_NOT_ALLOWED_IN_SLICE` (`PvgValidationReasonCodes.cs:8`) is a validation code and a validation result answers 400 (`PvgCaseIntakeTriageEndpoints.cs:233`), not 409; the `PvgSafeReasonCodes` name unavailable ports (`PvgSafeReasonCodes.cs:5-7`). | Two paths were offered: (a) one new constant in `PvgApplicationReasonCodes`, returned through `BlockedMutation` (409); the screen shows its existing `ControlledBlock: <code>` sentence (`form.js:370-372`). (b) Reuse `PVG_INTAKE_DRAFT_VERSION_CONFLICT`: no new name, but the refusal cannot be told apart from a stale version, and the screen shows `VersionConflict` ("Refresh the page and try again", `CaseIntakeTriageIndex.en.resx:33`), which cannot help. | Owner (PVG paket sahibi) | **Decided 2026-11-19** (owner, "Yeni kod"; `docs/records/decisions/2026-11/pvg-mod0230-g25-karar-01.md` item 2): option (a), HTTP 409; the version-conflict code is not reused. Name (this revision, following the measured pattern `PVG_INTAKE_DRAFT_<STATE>` of `PvgApplicationReasonCodes.cs:5-6`): constant `IntakeDraftNotEditable` = `"PVG_INTAKE_DRAFT_NOT_EDITABLE"`. `PvgApplicationReasonCodes.cs` is a DL-12 path. AC-40 is not blocked. |
| OD-PVG-16 | The 15 stored fields in the item response before MOD-0019 masking (revision 16, DL-12) | A conflict inside this pack, written and not resolved. Against returning them: "PHI/PII And Regulated Safety Controls" says "Allowed responses must use safe reason codes, metadata-only envelopes, redacted hashes, precision indicators, or controlled taxonomy codes where approved"; "Entity Fields" marks `ReporterContactSummary` (PII), `PatientSubjectCode` and `EventOnsetDate` (PHI) "Requires MOD-0019 masking / row-field policy before runtime" and says every field on a detail surface "must receive masking behavior, row/field access rules ... before slice 1 acceptance"; `AdverseEventNarrative` and `TriageReason` are PHI free text. For returning them: the Edit form cannot prefill without them (G-25); the read is gated as a whole by the field-security port before the store read (`PvgIntakeDraftApplicationService.cs:463-473`, `:551-559`), deny-all in the host (G-23), so no value leaves the service live today; "Runtime Constraints" lets a missing policy "deny the operation"; the item response already returns the PII fields `ReporterSourceId`, `ReporterNameOrInitials`, `ReporterProfession`, `ReporterCountry` (`PvgCaseIntakeTriageEndpoints.cs:517-521`). | Two readings were offered: (a) under the build/test gate the item response returns the fields, the whole-read field-security check is the fail-closed form, and per-field masking stays a precondition of live and operational use (MOD-0019). (b) Raw PHI / PII is not returned before MOD-0019 masking exists; AC-41 and AC-42 would wait for MOD-0019, and the Edit form would keep erasing the fields it cannot prefill. | Owner (PVG paket sahibi); QPPV and the MOD-0019 owner if it is treated as regulatory content | **Decided 2026-11-19** (owner, "Şimdi dönsün, canlıda maskeleme şart"; `docs/records/decisions/2026-11/pvg-mod0230-g25-karar-01.md` item 3): reading (a). Under the build/test gate the item response returns all 15 fields - a **revision 16 exception** to the "PHI/PII And Regulated Safety Controls" response rule and to the MOD-0019 masking notes of "Entity Fields", for this response only. The rule and MOD-0019 masking of these fields stay **mandatory conditions** of the working live screen (OD-PVG-14 row) and of the operational runtime gate (DL-9: "Required Approval Gates", "Validation Required Before Runtime Work Can Be Accepted"). AC-41 and AC-42 are not blocked. |

## Module Summary

MOD-0230 Case Intake & Triage is the first PVG member module in DCP-004. Its purpose is to define the
regulated Pharmacovigilance intake baseline: Safety Case intake records, intake artifacts, triage state,
routing decisions, and the evidence-pack boundary required before downstream Case Processing, MedDRA Coding,
and Signal Management planning can proceed.

Blueprint context:

| Field | Value |
|---|---|
| Domain / Landscape | Regulated Life-Sciences Extensions |
| Suite / Platform | Pharmacovigilance (PV) |
| Capability Group | Safety Case Operations |
| Blueprint Wave | W-3 |
| Placement | Domain App (Regulated Workflow) |
| Delivery Outcome / Value | PV intake baseline; controlled routing |
| Soft Pages | PV Case Inbox; Intake Forms; Triage Rules; Evidence Pack |
| Minimum Integration Contract | REG-PV-BASE |
| SoR Primary Object | Safety Cases |
| AI Enablement Tier / Risk | Governed-AI / High |

## Ownership and Boundaries

In scope for this build/test-ready pack:

- Safety Case intake contract boundary.
- Intake artifact contract boundary.
- Triage state and routing decision contract boundary.
- Evidence-pack handoff boundary.
- W-3A0 dependency map and production blockers.
- Future module-pack readiness questions.

Out of scope for this build/test-ready pack:

- Operational runtime, production deployment, supplier qualification, validation, seed data, any Mongo collection /
  index / schema bootstrap other than the build/test intake-draft store of DL-10 (revision 14), background jobs (the
  one registration push of DL-11 excepted; revision 15), permission seed or grant (a person's role grant in dev for the
  AC-38 measurement excepted; revision 15), menu entries, archive/void, export, delete, bulk-delete, and any surface
  outside slice 1.
- W-3A0 foundation remediation development.
- Full Case Processing, MedDRA Coding, Signal Management, reporting/submission, or PV quality runtime.
- AI summarization, extraction, recommendation, or routing implementation.

## Owned Objects

| Object | Ownership | Build/test status (measured 2026-10-21) |
|---|---|---|
| Safety Case Intake | MOD-0230 SoR for intake-stage Safety Case creation boundary | Domain type `SafetyCaseIntake` exists; stored in the in-memory store only (measured 2026-10-21); the build/test Mongo store is DL-10 (revision 14) |
| Intake Artifact | MOD-0230 SoR for intake-stage submitted artifacts and source references | Represented only as `SourceReference` and `EvidenceLinkReferences` fields |
| Triage State | MOD-0230 SoR for initial triage status and routing outcome | `PvgIntakeStatus`, `PvgTriageOutcome` exist |
| Routing Decision | MOD-0230 SoR for controlled routing decision metadata | Route command exists; `DenyAllWorkflowTransitionGate.EvaluateAsync` denies every route transition |
| Evidence Pack Boundary | MOD-0230 produces intake evidence-link requirements; MOD-0031 owns evidence-link service | Port `IPvgEvidenceLinkPort` with deny-all adapter only |

Write commands (each appears once in "Audited Events"): `CreateIntakeDraftCommand`, `UpdateIntakeDraftCommand`,
`TriageIntakeDraftCommand`, `RouteIntakeDraftCommand`. Queries: `GetIntakeDraftListQuery`, `GetIntakeDraftByIdQuery`
(the single-record read `GetIntakeDraftByIdQuery` also has a read row in "Audited Events", AUD-001 §7).
API endpoints: see "Gateway / API Routing Decision". Frontend route: `/Pharmacovigilance/CaseIntakeTriage`.
Permission keys: see "Authorization Convention" (OD-PVG-1).

Slice 1 runtime objects, endpoints, controllers, commands, queries, DTOs, frontend routes, and permissions may be
defined only inside the build/test gate. Operational runtime remains unauthorized.

## Entity Fields

Create/edit user-entered field count: `25` since revision 05 (2026-10-22). `module-pack-standard.md` ("Sayim Kurali",
lines 126-130) counts only the module fields the user fills in the **create/edit form**. Revision 04 recorded `32`
and the pack before it `16`; both counts wrongly included fields of the separate triage and route operations
(`TriageOutcome`, `TriageReason`, `RouteTargetQueue` in both; the four validity criteria in `32`). The true change of
revision 04 was 13 -> 25, not 16 -> 32 (independent review 04 F-4; Control Tower comparison note 04 §3 item 1).
Count per operation, one per distinct user-entered field; a repeating group counts its columns once, not once per row:

| Operation | Group | Fields | Count |
|---|---|---|---:|
| Create / Edit | Slice 1 fields kept (all but `SuspectProductText`) | IntakeChannel, SourceType, SourceReference, ReceivedAtUtc, ReporterType, ReporterContactSummary, PatientSubjectCode, EventOnsetDate, AdverseEventNarrative, Seriousness, IntakePriority, EvidenceLinkReferences | 12 |
| Create / Edit | AL-1 product list (columns of one line) | ProductRole, GlobalProductId, ProductNameAsReported, PresentationGskuId, LotNumber | 5 |
| Create / Edit | AL-2 | AwarenessAtUtc, CompanyRecipientPersonId | 2 |
| Create / Edit | AL-3 | EventCountry | 1 |
| Create / Edit | AL-4 | ReportType | 1 |
| Create / Edit | AL-6 reporter | Reporter selection (one search-and-select input; sends the pair `ReporterSelectionDirectory` + `ReporterSelectionId`), ReporterNameOrInitials, ReporterProfession, ReporterCountry | 4 |
| **Create / Edit total** | | | **25** |
| Triage (separate operation; **not counted**) | AL-5 criteria and triage decision | ValidityReporterIdentifiable, ValidityPatientIdentifiable, ValiditySuspectProduct, ValidityAdverseEvent, TriageOutcome, TriageReason | (6) |
| Route (separate operation; **not counted**) | Routing | RouteTargetQueue | (1) |

Golden Reference decision: `compact`, because the create/edit form has more than 8 user-entered fields and
regulated intake requires separate Create/Edit/Details review surfaces rather than Index-hosted offcanvas panels.
Neither the corrected 25 nor the earlier values cross the 8-field threshold of `module-pack-standard.md` ("Sayim
Kurali"); `compact` is unchanged.

Excluded from field count: `Id`, `TenantId`, audit fields, correlation id, workflow instance id, created/updated
metadata, system-generated case number, computed SLA/status timestamps, the inputs of the triage and route operations
(table above), the `RemoveReporterLink` marker (KR-2; an action of the reporter selection input on Edit - "remove
link" - not a module field: it holds no value of the case, is never stored, and is excluded like the action columns
named in "Sayim Kurali"), and the system-set fields (`ReporterSource`, `ReporterSourceId` - set by the server from the reporter
selection since revision 05 -, `ReporterCrmSearchState` - set by the server only, revision 06, KR-4 -,
`ValidityResult`, `ValidityMissingCriteria`).

| Field | Required | Sensitivity class | User-entered | Notes / blocker |
|---|---|---|---|---|
| IntakeChannel | Yes | public-metadata | Yes | Allowed values / source of options still requires approval. |
| SourceType | Yes | public-metadata | Yes | Allowed source taxonomy still requires approval. |
| SourceReference | No | confidential | Yes | External source ID policy must align with Blueprint MOD-0040 / TRACE-BUNDLE. |
| ReceivedAtUtc | Yes | regulated-safety | Yes | Must be UTC-normalized; client timestamp trust policy still requires approval. |
| ReporterType | Yes | public-metadata | Yes | Allowed values still require approval. Revision 04 (AL-6): stays the reporter's type on all three reporter paths; on the manual path it is the "bildiren türü" the user enters. An employee is a reporter only when reporting an own adverse event, with the consumer / employee type. |
| ReporterContactSummary | No | PII | Yes | Requires MOD-0019 masking / row-field policy before runtime. Revision 04 (AL-6): becomes the contact part of the reporter snapshot ("iletişim özeti"); copied from the source on a linked reporter, typed on a manual one; the 256-character rule is unchanged. |
| PatientSubjectCode | No | PHI | Yes | Requires MOD-0019 masking / row-field policy before runtime. |
| EventOnsetDate | No | PHI | Yes | Requires MOD-0019 masking / row-field policy before runtime. |
| AdverseEventNarrative | Yes | PHI | Yes | Raw narrative prohibited in logs/traces/audit payloads. |
| ~~SuspectProductText~~ | - | - | - | **Replaced in revision 04 (AL-1)** by the product list below. It does not stay as a separate field: its content is the `ProductNameAsReported` of one product line with role `Suspect`. Code change in DL-2 (G-17); no stored data is migrated because persistence is in-memory only (G-10). |
| ProductLines (list) | No at Create; at Triage a `Valid` result needs at least one line with role `Suspect` (AL-1, AL-5) | regulated-safety | Yes | Repeating group, at most 20 lines (EK-5, `pvg-mod0230-intake-fields-02.md`; review 04 assesses the limit). One line = the five fields below. |
| ProductLines[].ProductRole | Yes on every line | regulated-safety | Yes | PVG option set `Suspect` / `Concomitant` (AL-1: şüpheli / birlikte kullanılan). |
| ProductLines[].GlobalProductId | No | regulated-safety | Yes (product picker) | MOD-0290 Global Product id - optional link, set only for a company product. A non-company or unrecognised product has no id and is text only. Read through the MOD-0290 owner contract (open); PVG never writes to MDM (XMC-001). |
| ProductLines[].ProductNameAsReported | Yes on every line | regulated-safety | Yes | The name exactly as the reporter said it ("as reported"), kept on every line even when `GlobalProductId` is set. Free text; never in logs, traces, metrics, or audit payloads. |
| ProductLines[].PresentationGskuId | No | regulated-safety | Yes (picker) | MOD-0290 GSKU (presentation); allowed only on a line that carries `GlobalProductId` and must belong to it. |
| ProductLines[].LotNumber | No | regulated-safety | Yes | Lot / batch number as given; free text; never in audit payloads. |
| AwarenessAtUtc | Yes at Create (EK-2, `pvg-mod0230-intake-fields-02.md`) | regulated-safety | Yes | "Farkına varma anı" (day 0): the moment anyone in the company first learned the minimum information. Default value: `ReceivedAtUtc`; an earlier moment may be chosen when the information reached an employee before (EK-2). Rule: `AwarenessAtUtc` <= `ReceivedAtUtc`. When the information reached another employee first (for example a field representative), it is that employee's moment. Which timestamp counts as trusted is a QPPV decision (QPPV-02, REQ-PVG-CRM-01) - not applied until QPPV confirms. Regulatory wording here is general information; QPPV-verified. |
| CompanyRecipientPersonId | Yes at Create, enforced from the MOD-0288 read contract on (before it, a supplied value is rejected and none is required - an id that cannot be verified is not stored) | confidential | Yes (defaulted, changeable) | Company recipient: the employee who learned it (MOD-0288 person id). A case opened by hand on the PV screen defaults to the MOD-0288 person of the PV user who opens it; the user may change it (AL-2 clarification). Read through the MOD-0288 owner contract (open). Not the reporter (AL-6). |
| EventCountry | Yes at Create | regulated-safety | Yes | Country where the event occurred, chosen from the Platform reference country list, with an "unknown" option (AL-3). The "unknown" option is a PVG value; PVG adds no value to the reference list (XMC-001). Source of the list: see "Required Interface Contracts" (country-list row, open). Accepted values: "Country rule table" below. |
| ReportType | Yes at Create | regulated-safety | Yes | PVG option set `Spontaneous`, `Study`, `Literature`, `Solicited`, `Other` (AL-4). Values wait for QPPV confirmation, like the other PVG option sets whose values "still require approval". |
| ValidityReporterIdentifiable, ValidityPatientIdentifiable, ValiditySuspectProduct, ValidityAdverseEvent | Yes at Triage; absent at Create | regulated-safety | Yes (triage input; not in the create/edit count) | The four minimum criteria of a valid case (AL-5; ICH E2D, general information, QPPV-verified). `ValiditySuspectProduct` may be set only when at least one product line has role `Suspect`. Applied only after QPPV confirms (AL-5). |
| ValidityResult | Set at Triage | regulated-safety | No (system) | Derived: `Valid` when all four criteria hold; otherwise `InvalidFollowUpRequired`. An invalid notification is not deleted and stays a record (AL-5). Recorded beside `TriageOutcome`; it does not replace it. |
| ValidityMissingCriteria | Set at Triage when not valid | regulated-safety | No (system) | Codes of the criteria that do not hold (AL-5: "hangi ölçütün eksik olduğu"). |
| Reporter selection (request pair `ReporterSelectionDirectory` + `ReporterSelectionId`) | No - both or neither; exactly one of the two -> 400 | PII (`ReporterSelectionId`); public-metadata (`ReporterSelectionDirectory`) | Yes (search and select; one input) | Revision 05 (AL-6; review 04 F-1): the only request input of a reporter link. `ReporterSelectionDirectory` = `Crm` (MOD-0150 CRM contact) or `PersonDirectory` (MOD-0288 person); `ReporterSelectionId` = the id **in that directory**. The server resolves the id in the named directory, tenant-scoped; it never guesses the directory from the id. Not stored as such: the server turns it into `ReporterSource` + `ReporterSourceId`. Full rule: "Reporter selection contract" below. |
| RemoveReporterLink (request marker) | No; Update only; never together with the selection pair (-> 400) | public-metadata | Action of the reporter selection input on Edit ("remove link"); not counted (see the exclusions above) | KR-2 (`pvg-mod0230-intake-fields-03.md`): the only way to remove an existing reporter link. Boolean; not stored. When `true` on a linked record the server writes `ReporterSource = Manual`, clears `ReporterSourceId`, and keeps the snapshot values as typed values. Full rule: "Reporter selection contract" below. |
| ReporterSource | Yes (system; set at Create, Update, and by the one-time CRM search) | public-metadata | No (system; response only) | `Crm` / `PersonDirectory` / `Manual`, written by the server only (AL-6): `Crm` or `PersonDirectory` = the directory of a resolved reporter selection; `Manual` when no selection is given at Create or when `RemoveReporterLink` is set on Update (KR-2). A request that carries `ReporterSource` is rejected 400 (AC-31). |
| ReporterSourceId | Set by the server when `ReporterSource` is `Crm` or `PersonDirectory`; empty when `Manual` | PII | No (system; response only) | The resolved CRM contact id or MOD-0288 person id, copied by the server from the resolved selection. A request that carries `ReporterSourceId` is rejected 400 (AC-31). A reporter identifier: never in logs, traces, metrics, or audit payloads ("Runtime Constraints"). Read through the MOD-0150 / MOD-0288 owner contracts (open). |
| ReporterCrmSearchState | System; always set (`Pending` at Create) | public-metadata | No (system; response only; not counted - the user never fills it) | Revision 06 (KR-4, `pvg-mod0230-intake-fields-04.md`): stored state of the one-time CRM search of a typed reporter. `Pending` = the search has not run and no search call is made until the trigger save; `Searched` = it has run once (hit, no hit, or ambiguous); `ClosedByUserUnlink` = the user removed the link with `RemoveReporterLink` (KR-4 b). The search runs only while `Pending`, and only in the trigger save of KR-5 (revision 07, `pvg-mod0230-intake-fields-05.md`): the first Create or Update after which, with `ReporterSource = Manual`, `ReporterNameOrInitials` is filled and the MOD-0150 read contract is present; `Searched` and `ClosedByUserUnlink` never return to `Pending`. A request that carries it is rejected 400 (AC-31). Audit: field name only, no value ("Audited Events"). Full rule: "One CRM search for a typed reporter" below. |
| ReporterNameOrInitials | No at Create; at Triage `ValidityReporterIdentifiable` needs at least one reporter identifier or a link | PII | Yes (copied on a link) | Snapshot (AL-6): name or initials. |
| ReporterProfession | No | PII | Yes (copied on a link) | Snapshot (AL-6): profession. |
| ReporterCountry | No | PII | Yes (copied on a link) | Snapshot (AL-6): country, same country list as `EventCountry`. Accepted values: "Country rule table" below. A country copied from a linked source is written only if it fits the table at copy time, otherwise left null (KR-3). Null and "unknown" are **not** reporter identifiers (revision 05, review 04 F-2). |
| Seriousness | Yes | regulated-safety | Yes | Allowed values still require approval. This single value is for triage; the six seriousness criteria belong to MOD-0231 (AL-7, "Follow-up Items"). |
| IntakePriority | Yes | regulated-safety | Yes | Priority taxonomy and SLA linkage still require approval. |
| TriageOutcome | Yes at Triage | regulated-safety | Yes (triage input; not in the create/edit count) | Allowed states and transition rules require Workflow/Inbox contract. |
| TriageReason | No | PHI | Yes (triage input; not in the create/edit count) | Raw reason text prohibited in logs/traces/audit payloads. |
| RouteTargetQueue | Yes at Route | confidential | Yes (route input; not in the create/edit count) | Requires Workflow/Inbox route target contract and permission-filtered visibility. |
| EvidenceLinkReferences | No | confidential | Yes | Requires MOD-0031 Evidence-Link contract; no fake evidence pack fallback. |

Every field included in create/edit/list/detail/export surfaces must receive masking behavior, row/field access
rules, audit payload rules, evidence-link rules, and fail-closed tests before slice 1 acceptance. Export remains
out of slice 1 and still requires a real MOD-0019 approval before it can be added.
Revision 16 exception (OD-PVG-16, owner 2026-11-19, `docs/records/decisions/2026-11/pvg-mod0230-g25-karar-01.md`): under
the build/test gate only, the item response returns the 15 stored fields of "Edit Keeps Stored Data" rule 3 without
per-field masking, behind the whole-read field-security check; MOD-0019 masking of those fields stays a mandatory
condition of the working live screen (OD-PVG-14) and of the operational runtime gate (DL-9).

**Revision 04 field rules (AL-1 ... AL-7, 2026-10-22).** Authority:
`docs/records/decisions/2026-10/pvg-mod0230-intake-fields-01.md` (all seven rows "Evet", AL-2 and AL-6 with
clarifications), supplemented by `docs/records/decisions/2026-10/pvg-mod0230-intake-fields-02.md` (EK-1 ... EK-5 and
the AL-3 correction). Parts that the records mark "Ayrıca gereken onay" (QPPV, MDM MOD-0290, CRM MOD-0150, Platform
MOD-0288, and - after the AL-3 correction - MOD-0048 for the country list) are not applied until that approval is
recorded; the acceptance items that depend on them say "after ...".
Regulatory statements (ICH E2D, ICH E2B(R3), EU GVP Module VI) are general information with no source in the
repository; QPPV-verified.

Reporter (AL-6) - three paths, one record shape:

1. **From CRM by system - automatic.** Reporter = the physician of the CRM contact record (`ReporterSource = Crm`,
   `ReporterSourceId` = CRM contact id); company recipient = the representative who sends the report (the signed-in
   user's MOD-0288 person id); channel "field visit", source "CRM", source reference = CRM report id. The user does
   not type these. This path is part of the system-to-system intake contract that REQ-PVG-CRM-01 asks for; that
   contract is still deferred and needs operational runtime approval (see "Authorization Convention").
2. **Opened by hand on the PV screen - search first.** The reporter field is a search box over CRM contacts
   (physician / pharmacist) and the person directory (employee). A hit is selected and linked; the form sends the
   selection as the pair `ReporterSelectionDirectory` + `ReporterSelectionId` ("Reporter selection contract" below).
3. **Not in any system - typed.** Patient, relative, physician without a record: `ReporterType` plus at least one
   identifier (name or initials, profession, country, contact summary) typed by hand. Selection is not required; PV
   rejects no notification because "the person is not in the system". Decided (EK-3,
   `pvg-mod0230-intake-fields-02.md`; QPPV confirms together with AL-5): a reporter with no identifier is accepted at
   create, because PV refuses no notification; at triage it does not meet `ValidityReporterIdentifiable` (AL-5) and
   the case gets "invalid - follow-up required" (`InvalidFollowUpRequired`).

**Reporter identifiers (revision 05, review 04 F-2).** The reporter identifiers are: a resolved reporter link
(`ReporterSource` = `Crm` or `PersonDirectory`), a non-empty `ReporterNameOrInitials`, a non-empty
`ReporterProfession`, a non-empty `ReporterContactSummary`, and a `ReporterCountry` that is a code of the country list.
**`ReporterCountry` = "unknown" and `ReporterCountry` = null are not identifiers**: "unknown" says that the country is
not known, so it identifies nobody (EK-1 makes "unknown" the only accepted value until the list arrives; EK-3 and AL-5
make an unidentified reporter invalid at triage). Consequence for an unlinked reporter whose other identifiers are
empty and whose only value is `ReporterCountry` = "unknown": a triage that declares `ValidityReporterIdentifiable =
true` is rejected with a reason code and no field value; a triage that declares `false` gives `ValidityResult =
InvalidFollowUpRequired` with the reporter-identifiable criterion code. Acceptance: AC-28.

**Reporter selection contract (revision 05, AL-6; review 04 F-1).** One request contract for API and screen:

- **Request input.** A reporter link is requested only through the pair `ReporterSelectionDirectory` (`Crm` |
  `PersonDirectory`) + `ReporterSelectionId` (the id in that directory). Both come together or neither comes; exactly
  one of the two -> 400 with a reason code and no field value. Any other directory value -> 400.
- **Server resolution.** The server resolves `ReporterSelectionId` in the named directory only, tenant-scoped
  (`Crm` -> MOD-0150 read contract; `PersonDirectory` -> MOD-0288 read contract). It never tries the other directory and
  never infers the directory from the id: a CRM contact id sent with `PersonDirectory` (or a MOD-0288 person id sent
  with `Crm`) does not resolve and is rejected. An id that does not exist in the named directory for the tenant -
  including an id that belongs to another tenant - returns the pack's not-found shape: 404 with a safe reason code and
  no record data (OD-PVG-3: not-found and cross-tenant -> 404); the response does not tell the two cases apart. While
  the owner read contract of the named directory is absent, any selection naming that directory is rejected with a
  safe reason code (fail closed; AC-29).
- **What the server writes.** From a resolved selection the server writes `ReporterSource` (= the directory) and
  `ReporterSourceId` (= the resolved id) and copies the snapshot (name or initials, profession, country, contact
  summary). With no selection the server writes `ReporterSource = Manual` and an empty `ReporterSourceId`. The
  one-time CRM search of a typed reporter (below) is the only other way the server sets `Crm`; it uses the same
  resolution and runs only while `ReporterCrmSearchState = Pending` (revision 06, KR-4).
- **Response-only fields.** `ReporterSource` and `ReporterSourceId` are response fields. A create or update request
  that carries either of them is rejected 400 (AC-31). The screen never posts them (AC-32).
- **Update.** The Edit form sends back the pair the record holds, as read with the record (like the record version).
  An unchanged pair keeps the link and the stored snapshot without a new read of the source (a later change or deletion
  of the source does not change the case, AL-6; EK-4). A different pair is resolved as at create and copies a new
  snapshot. An update without the pair and without `RemoveReporterLink` on a record that holds a link is **rejected
  400** - a permanent rule, no silent unlink (KR-2).
- **Removing a link (KR-2, `pvg-mod0230-intake-fields-03.md`).** A link is removed only by an Update that carries the
  explicit marker `RemoveReporterLink = true` (boolean; the Edit screen's "remove link" action). The server then writes
  `ReporterSource = Manual`, clears `ReporterSourceId`, and keeps the snapshot values (name or initials, profession,
  country, contact summary) as typed values. The audit payload names the changed fields only, no value - produced
  locally in DL-2 (AC-29), written by the real audit path in DL-5 (AC-33). `RemoveReporterLink = true` together with the
  selection pair (either field of it) in the same request -> 400 with a reason code and no field value. The marker on a
  record without a link, or on Create, -> 400 (nothing to remove). `RemoveReporterLink = false` or absent means no
  removal.
- **Removal and the one-time CRM search (revision 06, KR-4, `pvg-mod0230-intake-fields-04.md`).** (a) In the save
  that carries `RemoveReporterLink = true` the one-time CRM search does not run: the result is `ReporterSource =
  Manual`, an empty `ReporterSourceId`, and the kept snapshot, even when CRM would return an exact match. (b) On a
  record whose link the user removed, the one-time CRM search runs in no later save. The server knows this from the
  stored system field `ReporterCrmSearchState`: the removing save sets it to `ClosedByUserUnlink`, and the search runs
  only while it is `Pending` (rule under "One CRM search" below). After a removal the link is made again only by the
  user's explicit selection pair; re-linking with the pair stores the link and a new snapshot as at create and leaves
  `ReporterCrmSearchState = ClosedByUserUnlink` unchanged (the state is never reopened, so a later removal again
  leaves no automatic search).
- **Reporter and company recipient.** A `PersonDirectory` selection equal to `CompanyRecipientPersonId` is accepted
  only with the consumer / employee reporter type (AL-6; AC-24).

**Country rule table (revision 05, review 04 F-3).** `EventCountry` and `ReporterCountry` follow one table. Rows: the
state of the approved MOD-0048 country list for PVG (EK-1). Columns: the value given. "List code" means an ISO 3166-1
alpha-2 code; "in list" / "not in list" means whether it is in the approved list. Every cell applies to a new value
(create) and to a changed value (update).

| List state | `EventCountry` null | `EventCountry` "unknown" | `EventCountry` list code | `ReporterCountry` null | `ReporterCountry` "unknown" | `ReporterCountry` list code |
|---|---|---|---|---|---|---|
| **Absent** (MOD-0048 approval not recorded; today) | Reject 400 (required, AL-3) | Accept (EK-1, AL-3) | Reject 400 - no list exists, no hardcoded list (EK-1) | Accept (optional; EK-3) | Accept (EK-1) | Reject 400 (EK-1) |
| **Present** (approved list delivered and readable) | Reject 400 | Accept (AL-3: the "unknown" option exists) | In list: accept. Not in list: reject 400 | Accept | Accept (KR-1 a); not an identifier | In list: accept. Not in list: reject 400 |
| **Interrupted** (list delivered, read unavailable at request time) | Reject 400 | Accept | Reject with a safe reason code - a code that cannot be verified is not stored (fail closed; "Failure Path to Verify", "Option-Set Ownership") | Accept | Accept (KR-1 a); not an identifier | Reject with a safe reason code (fail closed) |

- **Stored "unknown" kept on update.** A record that already holds `EventCountry` or `ReporterCountry` = "unknown" and
  receives the same "unknown" unchanged on update keeps it in every list state; the update is not rejected for that
  field. A changed value follows the table at that moment. Acceptance: AC-26.
- **Stored list code kept on update (KR-1 b, `pvg-mod0230-intake-fields-03.md`).** A record that already holds a list
  code in `EventCountry` or `ReporterCountry` and receives the same code unchanged on update keeps it in every list
  state - also while the list read is interrupted and after the code has left the list; the update is not rejected for
  that field. Only a new or changed code is checked against the list at that moment. Acceptance: AC-26.
- **Copied from a linked source (KR-3).** A country copied into `ReporterCountry` from a linked source (CRM
  `CountryRef`; the MOD-0288 person's country, if the directory holds one) is written only if it fits the
  `ReporterCountry` columns of this table at copy time; otherwise `ReporterCountry` stays null and the case is **not**
  rejected for it. Rules below ("What is stored").
- "Unknown" is a PVG value and is never added to the MOD-0048 list (XMC-001); no hardcoded country list in code or UI.
- Validation Rules rows `EventCountry` and `ReporterCountry` and acceptance items AC-25 and AC-26 point to this table.

What is stored: when linked, the source person id **and** a snapshot of the source's values at that moment (name or
initials, profession, country, contact summary). A later change or deletion of the source record does not change the
case (GxP record); when follow-up needs current contact data, the source record is read. The snapshot is personal data:
MOD-0019 masking and the audit rules apply unchanged. Editing the snapshot (EK-4, `pvg-mod0230-intake-fields-02.md`;
DL-2 scope): a snapshot copied from a linked source may be edited on the case; the change is written to the audit
record with the field name only (no value); the source record (CRM contact, person directory) is not changed, and the
link id (`ReporterSourceId`) stays. This holds for snapshots copied from CRM (MOD-0150) and from the person directory
(MOD-0288) alike. Country in the copy (KR-3, `pvg-mod0230-intake-fields-03.md`): the country of the linked source
(CRM `CountryRef`, a MOD-0048 location code; the MOD-0288 person's country if the directory holds one) is written to
`ReporterCountry` only if, at copy time, it fits the `ReporterCountry` columns of the "Country rule table" (today, with
the list absent, no list code fits); otherwise `ReporterCountry` stays null, the rest of the snapshot is copied, and
the case is not rejected for the country (EK-3: PV refuses no notification). The copy may be corrected by hand later
(EK-4); the source record is not changed (XMC-001). Acceptance is split by slice (revision 05, review 04 F-5): AC-30 (DL-2) measures the edit, the
unchanged source and link, and the audit payload produced **locally** by the Update command with the field name only;
a local test double or the in-memory `PvgAuditIntent` is **not** central audit acceptance. The real audit write of
that payload is DL-5 and is measured by AC-33.

One CRM search for a typed reporter (AL-6 clarification; trigger fixed by KR-5,
`pvg-mod0230-intake-fields-05.md`, revision 07): the person is searched in CRM once, in the **first** save (Create or
Update) in which, on a typed (`ReporterSource = Manual`) and not yet searched (`ReporterCrmSearchState = Pending`)
record, `ReporterNameOrInitials` is filled after the save and the search can be made (MOD-0150 read contract present);
a hit is linked (link + snapshot, as on path 2). The search runs inside that Create / Update command, in
the same unit of work - not as a new write command (AUD-001 §5 K4) and not as a background job (unauthorized,
"Runtime Constraints"). What counts as a hit is part of the MOD-0150 read contract; an ambiguous result links nothing.
After the MOD-0150 owner contract only.

"Once" is held by a stored state (revision 06, KR-4, `pvg-mod0230-intake-fields-04.md`). Measured on the revision 05
text (`94cbb2d5`): the pack said "searched in CRM once" but stored nothing that records whether the search has run - no
field, flag, or timestamp - so "once" could not be enforced across saves, and a removed link could be restored by a
later search. Revision 06 adds one system field, `ReporterCrmSearchState`, used for both facts:

| State | Set by | Effect on the one-time search |
|---|---|---|
| `Pending` | Create (initial value) | No CRM search call is made until the trigger save (KR-5); the search runs only in that save |
| `Searched` | The trigger save (KR-5), in which the one search runs (hit, no hit, or ambiguous result) | Never runs again on this record |
| `ClosedByUserUnlink` | The save that carries `RemoveReporterLink = true` (from any earlier state) | Never runs again on this record (KR-4 b); the removing save itself does not search (KR-4 a) |

- Priority in one save (KR-4 a): `RemoveReporterLink = true` is applied first and closes the search; no CRM read is made
  for the search in that save, even if CRM would return an exact match.
- No state returns to `Pending`. Re-linking with the selection pair does not change the state; the link then comes
  only from the user's selection (KR-4 b).
- **Trigger (KR-5, revision 07; replaces "when the record is completed").** The trigger save is a Create or Update in
  which all of the following hold, checked by the server: (1) `ReporterCrmSearchState` is `Pending` before the save;
  (2) after the save `ReporterSource = Manual`; (3) after the save `ReporterNameOrInitials` is filled (non-empty after
  trimming) - no "empty before" condition, whether the name was entered in this save or earlier; (4) the MOD-0150
  read contract is present, so the search can be made; (5) the save does not carry `RemoveReporterLink = true`
  (KR-4 a). The first save that meets all five is the trigger save: exactly one CRM search call is made and the state
  becomes `Searched`, whatever the result. Before it the state stays `Pending` and no CRM search call is made; after it
  no search runs again - "once" is held by the state, not by the name's history. KR-4 applies unchanged.
- **CRM read outage (reading of KR-5's own wording "the first save in which the search can be made"; not a new
  decision).** When the MOD-0150 read contract is present but CRM cannot be read in that save (outage, timeout), the
  search has not been made: the state stays `Pending`, the save is **not** rejected for it (EK-3: PV refuses no
  notification), nothing is linked, and the search is tried again in the next save that meets conditions (1)-(5). The
  outage is logged with a safe reason code only - no reporter id, name, or other field value. Acceptance: AC-30
  (`Crm_read_outage_keeps_pending_and_save_succeeds`).
- **Boundary cases (KR-5 as clarified by the owner on 2026-10-22, and KR-4; no further rule).**
  - Create with `ReporterNameOrInitials` filled, no selection pair, contract present: the Create itself is the trigger
    save - one search, `Searched`.
  - Create or Update without a name (the EK-3 reporter with no identifier, or other identifiers only): no search,
    `Pending`; the first later save after which the name is filled is the trigger save.
  - While the state is `Pending` (contract present), any save after which the name is filled triggers - including a save
    that only changes a filled name to another value, or one that fills it again after it was cleared; the state then
    becomes `Searched`.
  - Once the state is `Searched`, nothing triggers again: not a changed name, not a name cleared and filled again.
  - A linked reporter (`ReporterSource = Crm` / `PersonDirectory`): no search, even with the name filled (condition 2).
    If the user later removes the link, the state becomes `ClosedByUserUnlink` and no search follows (KR-4 b).
  - The save carrying `RemoveReporterLink = true`, even with the name filled: no search (KR-4 a).
- Before the MOD-0150 owner contract the search never runs (condition 4) and the state stays `Pending` (or becomes
  `ClosedByUserUnlink` by a removal). A `Manual`, `Pending` record whose name was entered before the contract is
  searched once in its first save (Create or Update) after the contract, if the name is still filled after that save
  (KR-5 clarification, owner, 2026-10-22, `pvg-mod0230-intake-fields-05.md`); no background job searches it in
  between ("Runtime Constraints").
- `ReporterCrmSearchState` is a system field, not user-entered: it is not in the create/edit count (`form_field_count`
  stays 25), is response-only (a request value -> 400, AC-31), sensitivity public-metadata (a state code that names no
  person), and its change enters the audit record by field name only, with no value ("Audited Events").
- Acceptance: AC-29 (state set by the removal, no contract needed), AC-30 (trigger, search priority, and permanence
  after the MOD-0150 contract), AC-33 (real audit write).

Reporter and company recipient are separate fields: the reporter tells the event (physician, patient); the company
recipient is the employee who learned it (representative). A representative is not the reporter; an employee is the
reporter only when reporting an own adverse event (type consumer / employee).

CRM pre-fill (REQ-PVG-CRM-01): automatic filling from a CRM visit report uses exactly these fields (`AwarenessAtUtc` =
the moment the representative learned it, `CompanyRecipientPersonId`, the reporter selection `Crm` + CRM contact id
from which the server sets `ReporterSource = Crm` and `ReporterSourceId`,
`ProductLines[].GlobalProductId` - the CRM visit report already holds products by Global Product id). The reporter
country of the pre-fill follows KR-3: the CRM contact's `CountryRef` is written to `ReporterCountry` only if it fits the
"Country rule table" at copy time, otherwise `ReporterCountry` stays null and the case is opened. The intake
contract itself stays deferred; this revision writes no contract.

## Repo Scope

Revision 23 için tek etkin kapsam üstteki “Bu revizyonun tek etkin yazım kapsamı” tablosudur. Eski geniş listeler yeni göreve izin vermez.

**Tarihsel entegre teslim kapsamı — aşağıdaki liste yeni WP için yeniden yazım/patch uygulama izni değildir:**

- `execution/domains/pharmacovigilance/module-packs/MOD-0230-case-intake-triage.md`
- `services/Diten.PvgService/**` - MOD-0230 slice 1 code lives in `src/*/RegPvBase/**`, `src/Diten.PvgService.Api/**`,
  since revision 14 `src/Diten.PvgService.Persistence/**` (DL-10, the only project that references the Mongo driver),
  since revision 15 `src/Diten.PvgService.Api/ModuleRegistration/**` (DL-11),
  `tests/Diten.PvgService.Api.Tests/**`, and `tests/Diten.PvgService.RegPvBase.Tests/**`. The MOD-0231 / MOD-0232 /
  MOD-0234 folders in the same service belong to their own packs.
- `services/Diten.PvgService/tests/Diten.PvgService.RegPvBase.Tests/PvgIntakeDraftApplicationServiceTests.cs` - OWNER-APPROVED / DISPATCH-GATED
  revision 21 DL-12 scope: in Cross_tenant_mutations_do_not_leak_existence_through_evidence_link_denial,
  change ONLY the Update row's permission-only call-log/no-field expectations to permission then the existing
  update field-policy calls before not-found, under the owner-adopted pre-read policy order. Preserve the
  not-found/safe/no-record/no-workflow/no-evidence assertions and Triage/Route rows. No other test/helper changes.
  Human consent is recorded above; bounded preparation follows that record. Exact-version formal review/HIGH
  records and a passed prompt/dispatch gate remain required before product-worker dispatch.
- `services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/PvgServiceApiHostTests.cs` - OWNER-APPROVED /
  DISPATCH-GATED revision 21 exception: PREP-WIN may change ONLY the BODY of
  Configuration_scan_fails_closed_on_inaccessible_directory for the Windows private-fixture ACL/test assertions
  defined below. Its DL-3 ownership remains; no other test, using block, helper, ScanFixture or scanner implementation
  is editable. No production/config/store/host change. New exact-version formal review/HIGH records and normal
  worker prompt/gate are required. This exception is not whole-file or whole-DL-3 authority.
- `tests/known-failures.tsv` - separate owner-approved ADMINISTRATIVE correction only, by a separate worker, NOT
  PREP-WIN, PREP-WEB or the module feature worker: remove the literal ,*.xml token ONLY from rerun_trigger in the
  five exact fixed rows identified below, under existing CT work package WP-0230-DL12-REGISTRY-01. No other row/cell,
  status/fingerprint/owner/review data or product/test/
  guard code change, no test suppression. Its own reviewed normal prompt/gate and single writer still apply.
- `frontend/Diten.Web/Controllers/PharmacovigilanceCaseIntakeTriageController.cs` - the same-origin MVC proxy
  controller (actual file name; WP-0230-07 still names it `CaseIntakeTriageController.cs`).
- `frontend/Diten.Web/Views/Pharmacovigilance/CaseIntakeTriage/**`
- `frontend/Diten.Web/Views/Pharmacovigilance/CaseIntakeTriage/_Form.cshtml` - OWNER-APPROVED / DISPATCH-GATED revision 21
  DL-12 scope: only the Edit-mode required attributes and matching required indicators for SourceReference and
  PatientSubjectCode; both are optional in the service. Create markup/validation stays unchanged. The broad historical
  view-root entry above does not widen this exact exception. Human consent and the single-writer scope are recorded;
  bounded preparation follows that record, and product dispatch requires valid final-version review/HIGH records and
  the passed prompt/dispatch gate.
- `frontend/Diten.Web/wwwroot/assets/js/Pharmacovigilance/CaseIntakeTriage/**`
- `frontend/Diten.Web/Resources/Views/Pharmacovigilance/CaseIntakeTriage/**`
- `frontend/Diten.Web/Models/CaseIntakeTriage/**` - listed in WP-0230-07; does not exist today (G-14).
- `frontend/Diten.Web/Resources/SharedResource.{en,tr,fr,es,zh,ar,ru}.resx` - once revision 15 is approved on main, exactly two keys, `Nav.Module.CASEINTAKETRIAGE` and `Nav.Domain.PHARMACOVIGILANCE`,
  through the l10n gate (DL-11). Nothing else in these shared files.
- `frontend/Diten.Web/tests/pvg-case-intake-triage-ui.test.js`
- `frontend/Diten.Web.Tests/Controllers/PvgCaseIntakeTriageWebTests.cs` - the C# tests of the MVC proxy controller
  (listed since revision 13; AC-20 W7, AC-32).
- `frontend/Diten.Web.Tests/Diten.Web.Tests.csproj` - OWNER-APPROVED / DISPATCH-GATED revision 21 scope: exactly one
  ProjectReference to `../../services/Diten.PvgService/src/Diten.PvgService.Api/Diten.PvgService.Api.csproj` with
  assembly alias `pvgapi`, used only by this module's connected tests. No package/framework/solution/other-reference
  change. The direct owner record approves this exact shared-file/single-writer scope and bounded preparation;
  product dispatch still requires valid final-version review/HIGH records and a passed prompt/dispatch gate.
  Every other change in this shared file remains protected.
- `.github/workflows/phase1-gates.yml` - OWNER-APPROVED / DISPATCH-GATED revision 21 scope: only two prerequisite steps
  before Run Phase 1 Gates, pinned actions/setup-node@49933ea5288caeca8642d1e84afbd3f7d6820020 with Node 22 and
  npm cache keyed by frontend/Diten.Web/package-lock.json, then npm ci --no-audit --no-fund in frontend/Diten.Web.
  No new workflow, package, framework, trigger, permissions, gate command or other job change. This exact shared CI
  file has direct human consent for exactly these steps with a single writer and bounded preparation; product
  dispatch requires valid final-version review/HIGH records and the passed prompt/dispatch gate. Other CI stays protected.
- `gateway/Diten.ApiGateway/ocelot.json` - only the four MOD-0230 route entries (upstream `/api/pv-case-intake-triage*`),
  integration-agent only.
- `tests/architecture/audit-ledger/Diten.PvgService.md` - removal of a known-debt row only, by DL-5, when that command
  is audited (the list only shrinks).

**Separate administrative metadata correction (not a delivery-slice or product addition).** The extra-scope
owner record consents to exactly the following test cells, all with suite TenantArchitecture.ArchitectureTests and
status fixed. In each, rerun_trigger loses ONLY its one literal ,*.xml substring; every other trigger token/order/cell and
all OTHER rows remain byte-identical. This does not alter an assertion, scanner/guard, runtime rule or feature scope.

- `TenantArchitecture.ArchitectureTests.DocsPathGuardTests.AuthorityFixture_ReadsExactFilesAndProvenance`
- `TenantArchitecture.ArchitectureTests.DocsPathGuardTests.AuthorityFixture_RejectsInvalidEvidence(scenario: "roadmap-active-tool")`
- `TenantArchitecture.ArchitectureTests.DocsPathGuardTests.AuthorityFixture_RejectsInvalidEvidence(scenario: "roadmap-neighbor")`
- `TenantArchitecture.ArchitectureTests.DocsPathGuardTests.AuthorityFixture_RejectsInvalidEvidence(scenario: "roadmap-wrong-hash")`
- `TenantArchitecture.ArchitectureTests.DocsPathGuardTests.NoCodeFilePointsIntoDocsOutsideTheFiveFolders`

The existing twelve DL rows and evidence levels stay unchanged; no new MOD/FU/AC identity or thirteenth slice is
created. The separately coordinated administrative work is the existing CT-registered WP-0230-DL12-REGISTRY-01,
named in the extra-scope approval record; this pack does not invent another worker identity. The file is not a
PREP-WIN/PREP-WEB/feature write allowance. Its recorded administrative acceptance requires the existing production
known_failures validator and check against the preserved independent normal Web TRX (suite Diten.Web.Tests) to pass;
restoring one old XML token in memory must make the existing tracked-source validator refuse. No guard source edit,
XML-scan waiver or Web VERIFIED/INTEGRATED claim before independent scope/diff/integration verification.

Record of an earlier scope breach: the controller (commit `0860632f1`) and the UI test (commit `b00093ea6`) were
committed on 2026-08-16 while this pack's Repo Scope did not list them. This revision lists them; it does not
retroactively approve that commit.

Still blocked:

- Production deployment, supplier qualification, and validation approval (operational runtime gate).
- Archive, void, and export surfaces (out of slice 1).
- Mongo collections, indexes, and schema bootstrap other than the DL-10 build/test intake-draft store (revision 14);
  seed data; permission seed / grant (MOD-0018 / AuthService own seed/grant). Revision 15: the closed catalog
  registration of DL-11 is not a seed, and the catalog→Auth sync it triggers is the OD-PVG-1 path; no PVG code writes a
  permission or a role grant. A person's role grant in dev, for the AC-38 measurement, is allowed.
- Menu entries, and any catalog work beyond the DL-11 registration (revision 15).
- Port allocation. The port source is the `AGENTS.md` §3 table, changed only by Enterprise Architecture decision
  (OD-PVG-7). `.antigravity/rules/ports.md` is not the port source.

## Protected Paths

- `.antigravity/**`
- `AGENTS.md` (port table changes only by Enterprise Architecture decision)
- `services/**` **except `services/Diten.PvgService/**`**
- `frontend/**` **except the frontend paths listed in "Repo Scope"**
- `frontend/Diten.Web.Tests/Diten.Web.Tests.csproj` is protected outside the single aliased PVG reference in Repo
  Scope; that exact owner-consented single-writer exception follows the bounded preparation and final-version
  record/dispatch gates above. No other frontend project or shared file becomes an exception.
- `frontend/Diten.Web/Views/Pharmacovigilance/CaseIntakeTriage/_Form.cshtml` is protected outside the exact owner-
  consented Edit-only optional-field change; Create and all other markup remain outside the exception.
- `.github/**` is protected except the exact two owner-consented prerequisite steps in phase1-gates.yml listed in
  Repo Scope, under its single-writer and record/dispatch gates. Other CI remains protected.
- `frontend/Diten.Web/Views/Shared/_Layout.cshtml`
- `frontend/Diten.Web/Controllers/Archive/**`
- `frontend/Diten.Web/Views/Archive/**`
- `gateway/**` except the four MOD-0230 route entries in `ocelot.json`, via integration-agent; this includes
  `gateway/Diten.ApiGateway/Middleware/**`
- `tests/architecture/audit-ledger/**` except the shrink-only row removal named in "Repo Scope"
- `services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/PvgServiceApiHostTests.cs` remains protected to
  PREP-WIN outside the single named method BODY. No using/helper/ScanFixture/scanner or unrelated DL-3 change.
- `tests/known-failures.tsv` remains protected outside the five exact fixed-row rerun_trigger token removals in
  Repo Scope; that exception belongs only to the separate administrative worker, never a PVG PREP/feature worker.
- `.github/workflows/service-tests.yml` is an EVIDENCE SOURCE ONLY; revision 21 grants no CI YAML/input/job/step/
  permission change to satisfy the Unix closure proof.
- `.claude/launch.json` (repo owner)
- `execution/portfolio/delivery-capability-packs/DCP-004-pvg-urgent-w3-development-block.md` (higher authority) and
  other domain module packs
- Runtime internals of other domains unless explicitly authorized by the user.

## Dependencies

W-3A0 dependencies are production blockers, not waived:

| Dependency | Owning module / source | Status for MOD-0230 |
|---|---|---|
| REG-PV-BASE | DCP-004 minimum integration contract | BLOCKER |
| SSO + RBAC/ABAC | MOD-0018 RBAC / permissions plus Platform/Auth foundations | BLOCKER |
| PHI/PII masking hooks | MOD-0019 Data Masking & Row/Field Security | BLOCKER |
| AuditEvent v1 | MOD-0021 Audit Trail Service | BLOCKER |
| Workflow/Inbox v1 | MOD-0023 Workflow Designer | BLOCKER |
| Evidence-Link | MOD-0031 Evidence Linking Service | BLOCKER |
| TRACE-BUNDLE: canonical ID, Correlation-ID, trace stitching, regulated error model | Blueprint MOD-0040 / platform trace standards | BLOCKER |
| OTel / operational telemetry | Platform observability foundations | BLOCKER |
| Audit forwarder for services without an audit trace | AUD-001 §5 K4 shared forwarder `Diten.BuildingBlocks.CentralAudit` (BL-501; on `main`, used by InventoryService and SupplyChainService) | BLOCKER for DL-5 until (a) how PvgService enters the forwarder is decided (open, DEPO-01 open items: D-2) and delivered - facts: the forwarder runs as a MediatR `IPipelineBehavior` and PvgService has no MediatR today (OD-PVG-4) - and (b) DL-10 delivers the Mongo store that the same-transaction write (`CentralAuditTransaction.EnlistAsync`) needs |
| Global Product / GSKU read (revision 04, AL-1) | MOD-0290 Product / Item / SKU Master (master-data-management) | Open - owner contract pending; blocks AC-22 and the product picker of AC-32. PVG does not write to MDM (XMC-001). |
| CRM contact read (revision 04, AL-6) | MOD-0150 Contact & Relationship Management (commercial-suite) | Open - owner contract pending; blocks AC-30 and the CRM part of the reporter search (AC-32). PVG does not write to CRM (XMC-001). |
| Person directory read (revision 04, AL-2, AL-6) | MOD-0288 Organization, Person & Position Directory (platform-shared-services) | Open - owner contract pending; blocks AC-24, the person-directory part of AC-30, and the directory part of the pickers (AC-32). PVG does not write to the directory (XMC-001). |
| Country list read (revision 04, AL-3, AL-6) | Platform reference data (MOD-0048 Reference Data Management) | Open — owner approval pending (EK-1 and the AL-3 correction, `pvg-mod0230-intake-fields-02.md`; see the country-list row below); blocks AC-26. PVG adds no value to the list (XMC-001). |
| QPPV confirmations (revision 04) | QPPV (PV process owner) | Open: trusted awareness timestamp (AL-2, QPPV-02), report type values (AL-4), validity criteria (AL-5). Blocks AC-28 and the "approved" status of the AL-4 values. |
| DCP-004 | PVG Urgent W-3 Development Block | **`approved` 2026-08-09**; build/test gate open, operational runtime gate closed |

MOD-0004 Metric & Semantic Registry and MOD-0063 Data Warehouse / Lakehouse are not direct MOD-0230 runtime
blockers unless this module's approved scope emits signal analytics, semantic metric IDs, or data-product outputs.
They remain downstream DCP-004 / MOD-0234-facing gates for Signal Management. If MOD-0230 later adds signal
analytics or data-product output, the pack must be revised to promote the relevant MOD-0004/MOD-0063 contracts
from downstream gates to direct MOD-0230 blockers.

### Required Interface Contracts for Build/Test and Operational Runtime

MOD-0230 separates build/test substitution from owner approval. A substitute satisfies the local build/test gate only;
it does not approve a contract and does not open operational runtime. No row in this table is closed.

| Owner | Required contract for MOD-0230 | Required MOD-0230 decision | Status |
|---|---|---|---|
| MOD-0018 RBAC / permissions | canonical permission keys, seed/grant ownership, actor context, tenant authorization context, optional data-scope shape | actor roles and permission matrix for read/create/update/triage/route; archive/export out of slice 1; delete and bulk-delete permanently excluded | **OPEN - owner contract pending.** Build/test substitute only: `IPvgPermissionGate` + `DenyAllPermissionGate`, registered only when `Pvg:Runtime:UseNonProductionAdapters` is true. No JWT validation in the service; tenant and actor come from request headers (G-1, G-2). PvgService references no `Diten.Platform.Common` project, so nothing is consumed from `Diten.Platform.Common/Authorization`. Real RBAC - JWT validation, Gateway-resolved tenant / actor context (OD-PVG-2), `pvg` permission evidence and tests - is required before operational runtime. Key family: OD-PVG-1. |
| MOD-0019 masking / row-field security | field sensitivity vocabulary, masking/omit/deny behavior, row-scope and field-scope evaluation, unavailable-policy behavior | per-field sensitivity matrix and fail-closed behavior for list/detail/create/update/audit; export out of slice 1 | **PORTED** - `IPvgFieldSecurityPolicy` + `DenyAllFieldSecurityPolicy`. Build gate satisfied by the substitute; **operational runtime still BLOCKER**. MOD-0019 registry row exists for planning traceability only; it is still unowned, missing a module pack, and has no runtime (see Implementation Notes) |
| MOD-0021 AuditEvent v1 | append/event shape, safe metadata envelope, redaction rules, critical audit failure policy, correlation propagation | audited operations, payload allow-list, failure behavior when audit append/outbox is unavailable | **OPEN - owner contract pending; no substitute.** The code builds a `PvgAuditIntent` only; no sink or outbox; the API response drops it (G-5). Nothing is consumed from the `Diten.Platform` audit feature. The audit-write path that blocks the mutation when the record cannot be written is a separate delivery (DL-5) and acceptance condition (AC-11). The single-record read audit (AUD-001 §7) depends on the same contract and the same K4 forwarder (OD-PVG-9); its write-failure behaviour is a required item of this contract (AC-18). |
| MOD-0023 Workflow/Inbox v1 | transition gate or inbox handoff API/event, assignment semantics, routing state, fail-closed behavior | triage states, routable states, route targets, transition reason codes, blocked/allowed behavior | **PORTED** - `IPvgWorkflowTransitionGate` + `DenyAllWorkflowTransitionGate`. Build gate satisfied by the substitute; **operational runtime still BLOCKER**. Queue registry, assignment, and SLA remain MOD-0023's and are not ported |
| MOD-0031 Evidence-Link | object reference shape, link/query API, evidence requirement/completeness rule, evidence-pack boundary | whether artifacts require evidence links at create, triage, route, and downstream handoff | **PORTED** - `IPvgEvidenceLinkPort` + `DenyAllEvidenceLinkPort`. Build gate satisfied by the substitute; **operational runtime still BLOCKER**. Today: `DenyAllEvidenceLinkPort.EvaluateAsync` returns `EvidenceLinkDenied` for every request and records nothing. Proposed, not in code: a non-production adapter that records a requirement as `Pending` (never as satisfied), only if the MOD-0031 owner approves a durable pending-evidence state |
| Blueprint MOD-0040 / TRACE-BUNDLE | canonical/external ID semantics, `X-Correlation-Id`, trace stitching, regulated error model | generated/manual intake ID policy, external source ID policy, correlation propagation, error reason-code policy | **OPEN - owner contract pending.** PvgService references no `Diten.Platform.Common` Observability or Tenancy code. Local behaviour only: `X-Correlation-Id` is required and checked (at most 128 characters, no whitespace) into `PvgCorrelationContext`; draft IDs are generated by the store; request DTOs carry no `Id` or `TenantId`; no shared correlation middleware and no trace stitching. Error model: G-8, OD-PVG-3. |
| MOD-0290 Product / Item / SKU Master (revision 04) | read of a Global Product by id and of the GSKUs (presentations) of a product, tenant-scoped, read-only; product search for the picker; behaviour when the master is unavailable | which product facts the case keeps (id only; the as-reported name is always typed); an id that cannot be verified fails closed | **Open - owner contract pending.** Registry row MOD-0290 (`execution/registries/module-id-registry.md` line 167): status `canonical`, pack `execution/domains/master-data-management/module-packs/MOD-0290-product-item-sku-master.md`. Nothing is read today (G-22). Until the contract is recorded, every non-empty `GlobalProductId` or `PresentationGskuId` is rejected (AC-21); text-only lines work. PVG reads, never writes. |
| MOD-0150 Contact & Relationship Management (revision 04) | read of a CRM contact (physician / pharmacist) by id and by search, tenant-scoped, read-only, returning the snapshot values (name, profession, country, contact summary); the match rule for the one-time search of a typed reporter | reporter link and snapshot; one search per completed record; an ambiguous match links nothing | **Open - owner contract pending.** Fact: the registry row MOD-0150 (line 268) says `reserved / planned`, while CRM code exists - `services/Diten.CrmService/src/Diten.CrmService.Domain/Entities/Contact.cs` is documented as "MOD-0150 Contact master" (fields include `DisplayName`, `ProfessionalTitle`, `Specialty`, `Phone`, `Email`, `CountryRef`). The mismatch is CRM's matter (XMC-001). Nothing is read today (G-22). Until the contract is recorded, a reporter selection with `ReporterSelectionDirectory = Crm` is rejected (AC-29). PVG reads, never writes. |
| MOD-0288 Organization, Person & Position Directory (revision 04) | read of a person by id and by search, and of the MOD-0288 person linked to the signed-in user, tenant-scoped, read-only | company recipient default and choice (AL-2); employee reporter (AL-6) | **Open - owner contract pending.** Registry row MOD-0288 (line 165): status `done`, runtime in `services/Diten.Platform`. Nothing is read today (G-22). Until the contract is recorded, a supplied `CompanyRecipientPersonId` is rejected and the field is not required, and a reporter selection with `ReporterSelectionDirectory = PersonDirectory` is rejected (AC-24, AC-29). PVG reads, never writes. |
| Platform reference country list (revision 04) | read-only country list for a tenant module; country code shape | `EventCountry` and `ReporterCountry` values; "unknown" stays a PVG value | **Open — owner approval pending.** Decided (EK-1, `docs/records/decisions/2026-10/pvg-mod0230-intake-fields-02.md`): PVG asks the MOD-0048 owner for an approved country list for PVG (ISO 3166-1 alpha-2, business reference data path); the AL-3 correction in the same record states that AL-3 needs the MOD-0048 owner's approval. Measured: `GET /api/lookups/countries` is Platform provisioning / support only, `PlatformActor` policy, and "any public country list requires a separate approved decision" (`execution/domains/platform-shared-services/module-packs/MOD-0048-lookups-reference-data.md` lines 392, 555); MOD-0048-FU01 holds an ISO 3166-1 alpha-2 country-market set as business reference data; the CRM contact's `CountryRef` is a MOD-0048 published location code. Until the MOD-0048 owner delivers the approved list, `EventCountry` and `ReporterCountry` accept only the PVG "unknown" value (EK-1; `EventCountry` test: AC-25); every list state is fixed by the "Country rule table" in "Entity Fields" (revision 05); PVG adds no value to the list; no hardcoded country list (`platform-lookups-reference-data.md`). |

### MOD-0230 Owner-Approval Evidence Intake Template

This template records the evidence required to convert a governance-only packet or approval gate into an
owner-approved MOD-0230 input. Every approval requires owner/team, approver, approval date, evidence artifact/link,
approved version, fail-closed proof, required test evidence, and caveats/exclusions. Empty or placeholder values mean
the approval remains blocked. The approver must be the owner of the contract named in the row; the PVG package owner
cannot approve another module's contract (no self-approval). Recording this template does not approve operational
runtime and does not authorize any surface outside the MOD-0230 build/test gate.

| Approval | Owner/team | Approver | Approval date | Evidence artifact/link | Approved version | Fail-closed proof | Required test evidence | Caveats / exclusions | Readiness decision |
|---|---|---|---|---|---|---|---|---|---|
| `PVG-MOD0230-RBAC-Contract v1` | MOD-0018 / AuthService / Platform access governance | MOD-0018 owner role - **Not approved - owner contract pending.** The 2026-08-09 entry named the PVG package owner as approver; that is not an owner approval. | Open | Build/test substitute only: `IPvgPermissionGate` + `DenyAllPermissionGate` (`services/Diten.PvgService/src/Diten.PvgService.Infrastructure/RegPvBase/DenyAllPermissionGate.cs`), registered only when `Pvg:Runtime:UseNonProductionAdapters` is true. PvgService projects reference no `Diten.Platform.Common` project (`*.csproj`), so the `Diten.Platform.Common/Authorization` types listed on 2026-08-09 are not consumed by this module. | n/a - no owner-approved version | Missing - required proof: deny on missing actor, tenant, permission, scope, seed/grant catalog, or auth context; JWT validated in the service; tenant and actor taken only from validated server context (OD-PVG-2); cross-tenant reads return 404/empty and mutations deny. | Missing - required tests: role/action allow-deny matrix, missing-permission denial, missing or invalid token 401, forged `X-Diten-*` headers without effect, cross-tenant denial, platform/partner/tenant actor behavior, seed/grant ownership proof, and no delete/bulk-delete surface. | **Not owner-approved.** The 2026-08-09 wording "Approved for the build/test gate" applies only to the deny-all substitute: it denies every call, so no permission is ever granted. Real RBAC - JWT validation, Gateway-resolved tenant / actor context, `pvg` permission evidence and tests - is required before operational runtime. Key family: OD-PVG-1; seed/grant ownership stays with MOD-0018 / AuthService. `archive` and `export` keys are out of slice 1; delete and bulk-delete keys are permanently excluded. | [ ] Owner-approved for MOD-0230 `ready-for-dev` consumption - **build/test gate satisfied by the deny-all substitute only (the box checked on 2026-08-09 covered only that substitute); operational runtime blocked** |
| `PVG-MOD0230-FieldSecurity-Contract v1` | MOD-0019 masking / row-field security owner | Not approved - no registered owner contract | Open | Build-gate substitute: `IPvgFieldSecurityPolicy` with `DenyAllFieldSecurityPolicy` | n/a - MOD-0019 contract does not exist | Missing - required proof: deny or omit/mask when field policy is missing or unavailable; raw PHI/PII/free text cannot enter UI/API output, logs, traces, metrics, audit metadata, validation errors, or exports. | Missing - required tests: every field of "Entity Fields" (25 create/edit user-entered since revision 05, plus the triage and route inputs and the system-set fields) across list/detail/create/update/export/audit, missing-policy denial, raw-value leak scans, and cross-tenant checks. | **Not owner-approved. Satisfied for the build/test gate only** by a deny-by-default port: every behaviour this row requires is a denial behaviour, and `DenyAllFieldSecurityPolicy` denies unconditionally. This row continues to **block operational runtime** until MOD-0019 ships and its owner signs. The port stores no policy data, hosts no engine, and persists nothing. | [ ] Owner-approved for MOD-0230 `ready-for-dev` consumption - **build gate satisfied by fail-closed port; operational runtime still blocked** |
| `PVG-MOD0230-AuditEvent-v1` | MOD-0021 AuditEvent / audit owner | MOD-0021 owner role - **Not approved - owner contract pending.** The 2026-08-09 entry named the PVG package owner as approver; that is not an owner approval. | Open | Code fact: mutations return a `PvgAuditIntent` (operation, status, permission, actor kind, timestamp) built after the store write; `PvgIntakeDraftApplicationService` has no audit sink or outbox dependency; the host registers none; the API response drops the intent. `tests/architecture/audit-ledger/Diten.PvgService.md`: no trace; the four MOD-0230 write commands are known debt. Nothing is consumed from the `Diten.Platform` audit feature. | n/a - no owner-approved version | Missing - required proof: no unaudited regulated mutation succeeds; an audit write failure blocks the mutation (AUD-001 K2) or uses only an owner-approved durable outbox in the same unit of work; payload redaction happens before persistence/export. | Missing - required tests: create, update, triage, route, denial/failure events; audit-writer failure leaves the store unchanged and the result not `Succeeded`; single-record read audit (AUD-001 §7) and its write-failure behaviour as this contract fixes it (AC-18); redaction; correlation propagation. | **Not owner-approved and not substituted.** No audit record is written today. Mutations cannot succeed outside tests only because the deny-all permission gate denies every call; that is not audit evidence. The audit-write path that blocks the mutation when the record cannot be written is a separate delivery (DL-5) and acceptance condition (AC-11). Planned audited operations: create, update, triage, route, denial/failure; archive and export events are out of slice 1; the payload allow-list excludes every PHI/PII field. | [ ] Owner-approved for MOD-0230 `ready-for-dev` consumption - **open; no build/test substitute** |
| `PVG-MOD0230-WorkflowTransitionGate-v1` | MOD-0023 Workflow/Inbox owner | Not approved - no registered owner contract | Open | Build-gate substitute: `IPvgWorkflowTransitionGate` with `DenyAllWorkflowTransitionGate` | n/a - MOD-0023 contract does not exist | Missing - required proof: gate runs before commit; blocked, unavailable, missing queue, missing assignment policy, missing reason code, tenant/object mismatch, or unapproved `NotApplicable` prevents lifecycle mutation. | Missing - required tests: gate-before-commit, allowed/blocked/not-applicable, outage, missing queue/assignment policy, cross-tenant denial, reason-code validation, correlation propagation, and no-PHI workflow event/log/error checks. | **Not owner-approved. Satisfied for the build/test gate only** by a deny-by-default port: every behaviour this row requires is a denial behaviour, and `DenyAllWorkflowTransitionGate` denies unconditionally. This row continues to **block operational runtime** until MOD-0023 ships and its owner signs. The port stores no policy data, hosts no engine, and persists nothing. | [ ] Owner-approved for MOD-0230 `ready-for-dev` consumption - **build gate satisfied by fail-closed port; operational runtime still blocked** |
| `PVG-MOD0230-EvidenceLink-v1` | MOD-0031 Evidence-Link owner | Not approved - no registered owner contract | Open | Build-gate substitute: `IPvgEvidenceLinkPort` with `DenyAllEvidenceLinkPort` | n/a - MOD-0031 contract does not exist | Missing - required proof: missing required evidence or unavailable Evidence-Link blocks triage, route, archive/void, or handoff unless MOD-0031 owner approves a durable pending-evidence state; no fake pack or duplicated content. | Missing - required tests: link/query shape, completeness, outage, cross-tenant denial, link/unlink audit, correlation propagation, workflow handoff blocked on missing evidence, no duplicated document content, and no-PHI evidence-content checks. | **Not owner-approved. Satisfied for the build/test gate only** by a deny-by-default port: every behaviour this row requires is a denial behaviour, and `DenyAllEvidenceLinkPort` denies unconditionally. This row continues to **block operational runtime** until MOD-0031 ships and its owner signs. The port stores no policy data, hosts no engine, and persists nothing. | [ ] Owner-approved for MOD-0230 `ready-for-dev` consumption - **build gate satisfied by fail-closed port; operational runtime still blocked** |
| `PVG-MOD0230-TraceBundle-v1` | Enterprise Architecture / platform trace authority for Blueprint MOD-0040 / TRACE-BUNDLE | Enterprise Architecture / trace authority role - **Not approved - owner contract pending.** The 2026-08-09 entry was recorded by the PVG package owner against `Diten.Platform.Common` types that PvgService does not reference. | Open | Code fact: correlation is a PVG-local read of `X-Correlation-Id` into `PvgCorrelationContext`; draft IDs are generated by the store; request DTOs carry no `Id` or `TenantId` (E3 f2: a body `tenantId` is not accepted); no shared correlation middleware; no trace stitching. | n/a - Blueprint MOD-0040 standard version not approved for MOD-0230 | Missing - required proof: no untraceable regulated mutation succeeds; external IDs are non-authoritative; duplicate or mismatch ambiguity rejects, conflicts safely, or routes only through owner-approved durable duplicate review/outbox. | Missing - required tests: server-generated canonical IDs, client-supplied ID rejection, external-ref non-authority, duplicate/mismatch handling, missing/valid/invalid `X-Correlation-Id`, and trace propagation through intake, audit, workflow, evidence, error, and outbox/events. | **Not owner-approved.** MOD-0230 pack rules that bind this module's code (not an approval of the trace contract): canonical IDs are server-generated; client-supplied `Id` and `TenantId` are rejected; `SourceReference` is non-authoritative; duplicate handling returns 409 with no silent overwrite. The repo registry row for `MOD-0040` is a deprecated alias to MOD-0288 and is **not** the authority here - the Blueprint MOD-0040 standard is. | [ ] Owner-approved for MOD-0230 `ready-for-dev` consumption - **open; local correlation check only; operational runtime blocked** |
| `PVG-MOD0230-ObservabilityErrorModel-v1` | MOD-0041 / Ops / platform observability and regulated error-model owner | MOD-0041 / Ops owner role - **Not approved - owner contract pending.** The 2026-08-09 entry was recorded by the PVG package owner against `Diten.Platform.Common/Observability` types that PvgService does not reference. | Open | Code fact: `Program.cs` registers no log enrichment, redaction, OTel, or health response writer; API responses carry safe reason codes; one measured path returns HTTP 500 with an empty body (E3 B3, G-6). | n/a - no owner-approved version | Missing - required proof: raw PHI/PII/free text never enters logs, traces, metrics, validation errors, or error payloads; missing approved telemetry/error policy blocks regulated mutation or uses an explicitly approved degraded path. | Missing - required tests: trace/log/error redaction, correlation propagation across UI/API/service/audit/workflow/evidence/outbox, invalid/missing correlation behavior, safe metric labels, and telemetry outage behavior. | **Not owner-approved.** MOD-0230 pack rules that bind this module's code: reason codes are taxonomy values only; raw exception text, field values, narratives, patient codes, and reporter details are excluded from logs, traces, metrics, validation errors, and error payloads. Leak-scan tests are mandatory before slice 1 is accepted. | [ ] Owner-approved for MOD-0230 `ready-for-dev` consumption - **open; operational runtime blocked** |
| `PVG-MOD0230-RetentionLegalHoldArchiveVoid-v1` | Compliance / legal-hold / records-retention owner, with MOD-0019, MOD-0021, trace, workflow, and evidence owner alignment where applicable | Not approved - no compliance / legal-hold owner assigned | Missing | Missing | Missing | Missing - required proof: archive/void remains unavailable before approval; legal hold blocks archive and void; missing retention, legal-hold, masking, audit, trace, workflow, or evidence policy denies or blocks with a regulated safe error and no fallback mutation. | Missing - required tests: archive/void blocked before approval, blocked under legal hold, denied for unauthorized actors, denied or masked when MOD-0019 is unavailable, blocked or queued only if MOD-0021 approves durable audit behavior, required metadata captured on allowed paths, evidence/trace references preserved, and hard delete/bulk delete absent. | **Not owner-approved. Removed from slice 1 scope instead:** archive and void surfaces are not implemented in slice 1, so this approval is not on the critical path. It becomes required the moment archive/void is added. No market-specific PV retention period is accepted. | [ ] Owner-approved for MOD-0230 `ready-for-dev` consumption |
| MOD-0230 operational runtime authorization | User / PVG system owner / Enterprise Architecture, with platform operations and validation approval where required | Missing | Missing | Missing | Missing | Missing - required proof: approved runtime scope, service boundary, port allocation in `AGENTS.md` §3, appsettings policy, tenant isolation, no client `TenantId`, safe telemetry/errors/audit metadata, no delete/bulk-delete, archive/void absent or approved, all exposed-surface contracts fail closed, and `Pvg:Runtime:OperationalRuntimeAuthorized` bound to this approval (OD-PVG-6). | Missing - required tests: startup/config fail-closed checks, no port/appsettings/Gateway/frontend/collection/seed/job without approval, tenant isolation, no-PHI telemetry/errors, RBAC/masking/audit/workflow/evidence/trace outage behavior, and phase-gate evidence for every authorized surface. | **NOT AUTHORIZED.** Build/test gate only: local, dev, and CI. Not operational runtime, not production use, not supplier qualification, not validation approval. Requires real MOD-0019, MOD-0023, MOD-0031, signed owner contracts, and a named retention / legal-hold owner. A configuration flag set to `true` is not this authorization. | [ ] Operational runtime authorized - **remains closed** |

### External Owner-Evidence Submission Checklist

External reviewers must answer against the exact MOD-0230 approval artifact named below. A design basis, draft
packet, generic platform capability, or informal note can support review, but it cannot approve the MOD-0230
contract unless the owner explicitly approves the named artifact/version and supplies fail-closed and test evidence.

| Required approval artifact | Who must approve | Evidence reviewers must supply | What cannot count as approval | Exact condition to mark approved |
|---|---|---|---|---|
| `PVG-MOD0230-RBAC-Contract v1` | MOD-0018 / AuthService / Platform access governance | Approver, approval date, artifact/link, approved version, RBAC deny proof, role/action allow-deny tests, cross-tenant denial, platform/partner/tenant actor behavior, seed/grant ownership proof, no delete/bulk-delete proof | Packet recorded only, draft matrix, informal email, unversioned notes, partial permission list, approval by the PVG package owner | All evidence fields are supplied and owner explicitly approves MOD-0230 `ready-for-dev` consumption |
| `PVG-MOD0230-FieldSecurity-Contract v1` | MOD-0019 masking / row-field security owner | Approver, approval date, artifact/link, version, rules for every field of "Entity Fields" (25 create/edit user-entered since revision 05, plus the triage and route inputs and the system-set fields), missing-policy fail-closed proof, raw PHI/PII/free-text leak tests, list/detail/create/update/export/audit tests | Sensitivity vocabulary alone, draft field matrix, generic masking standard, untested policy | Owner-approved artifact proves allow/mask/omit/deny behavior and tests pass for every required surface |
| `PVG-MOD0230-AuditEvent-v1` | MOD-0021 AuditEvent / audit owner | Approver, approval date, artifact/link, version, append/event shape, outage fail-closed/outbox proof, redaction proof, create/update/triage/route/archive/export/denial tests, single-record read audit test and its write-failure behaviour (AUD-001 §7) | Generic audit capability, unapproved event names, audit notes without failure-mode proof, an in-memory audit intent, approval by the PVG package owner | Owner approves the PVG event contract and required audit/outage/redaction tests are supplied |
| `PVG-MOD0230-WorkflowTransitionGate-v1` | MOD-0023 Workflow/Inbox owner | Approver, approval date, artifact/link, version, gate-before-commit proof, queue/assignment/reason-code behavior, outage and blocked transition tests, cross-tenant denial, no-PHI workflow event/log/error proof | Draft workflow states, queue names without owner approval, untested `NotApplicable` behavior | Owner approves the transition gate contract and all blocked/unavailable/missing-policy paths fail closed |
| `PVG-MOD0230-EvidenceLink-v1` | MOD-0031 Evidence-Link owner | Approver, approval date, artifact/link, version, link/query shape, completeness rules, outage behavior, cross-tenant denial, link/unlink audit, no duplicated content, no-PHI evidence-content tests | Fake evidence pack, duplicated documents, live URL references as authority, generic evidence-link notes | Owner approves the EvidenceLink contract and evidence completeness/outage behavior is test-proven |
| `PVG-MOD0230-TraceBundle-v1` | Enterprise Architecture / platform trace authority for Blueprint MOD-0040 / TRACE-BUNDLE | Approver, approval date, artifact/link, version, canonical ID policy, external ID non-authority proof, duplicate/mismatch handling, correlation header behavior, trace propagation tests | External IDs as primary keys, unversioned trace notes, generic correlation convention only | Owner approves trace identity/correlation behavior and tests prove no untraceable regulated mutation |
| `PVG-MOD0230-ObservabilityErrorModel-v1` | MOD-0041 / Ops / platform observability and regulated error-model owner | Approver, approval date, artifact/link, version, safe reason-code taxonomy, no-PHI telemetry/error policy, redaction tests, correlation propagation, safe metric labels, telemetry outage behavior | Raw exception logging, generic OTel policy, untested error envelope, PHI/PII-bearing logs/traces | Owner approves error/telemetry model and tests prove no PHI/PII/free-text leakage |
| `PVG-MOD0230-RetentionLegalHoldArchiveVoid-v1` | Compliance / legal-hold / records-retention owner, aligned with MOD-0019, MOD-0021, trace, workflow, evidence owners as applicable | Approver, approval date, artifact/link, version, retention/legal-hold/archive/void rules, archive/void blocked-before-approval proof, legal-hold block proof, no hard delete/bulk-delete proof | Market-generic retention assumption, draft retention matrix, unapproved archive/void wording, missing legal-hold proof | Owner approves class-specific policy and tests prove archive/void/delete paths fail closed as required |
| MOD-0230 operational runtime authorization | User / PVG system owner / Enterprise Architecture, with platform operations and validation approval where required | Approver, approval date, artifact/link, version, approved runtime scope, service boundary, port allocation, appsettings policy, tenant isolation, safe telemetry/errors/audit metadata, no delete/bulk-delete, archive/void status, all exposed-surface fail-closed tests | Local scaffold approval, docs-only planning approval, supplier paper, draft service boundary, untested startup/config behavior, a configuration flag | Explicit operational runtime authorization is granted and the row can be marked approved |

### MOD-0040 / MOD-0288 Identity Clarification

- Use **Blueprint MOD-0040 / TRACE-BUNDLE** for canonical ID, external ID, correlation header, trace stitching, and
  regulated error-model decisions.
- Use **MOD-0288 Organization, Person & Position Directory** only if MOD-0230 routing, assignment, or search
  explicitly consumes organization/person/position references. Since revision 04 it does: the company recipient
  (AL-2) and the employee reporter (AL-6) are MOD-0288 person ids, read under an owner contract that is still open.
- Do **not** reference legacy deprecated repo `MOD-0040` as the organization/person source. In this repo,
  organization/person/position ownership is canonicalized to MOD-0288.

## Runtime Constraints

- **Gate boundary (single statement).** Under the build/test gate the API host may be started in local / dev / CI on
  its configured URL (default `http://127.0.0.1:5011`, or an `ASPNETCORE_URLS` override) to run tests and E2/E3 smoke
  measurements, behind the single Gateway route family and the tenant UI. Operational runtime - production or
  production-like use, supplier qualification, validation, real MOD-0019 / MOD-0023 / MOD-0031 adapters - is closed.
  "MOD-0230 Runtime Authorization Packet (Draft / Not Approved)" governs only operational runtime.
- **Persistence (single statement).** Since revision 14 (DEPO-01; DCP-004 §10 exception) the build/test gate
  authorizes one Mongo store for intake drafts - local / dev / CI only, never on a production-like host - with one
  collection, the tenant-first indexes of `PvgIntakeDraftIndexCatalog`, and the startup schema bootstrap, as fixed by
  "Build/Test Persistence (Mongo Store)" (slice DL-10; AC-13, AC-35). The in-memory store
  (`InMemoryPvgIntakeDraftRepository`) stays the default store (DEPO-03 S-8). Every other `DB-level` entry of
  "Validation Rules" is a plan only. Any other collection, index, or migration, and any Mongo use under operational
  runtime, needs the approved runtime authorization packet.
- Seed data, permission seed / grant, and background jobs are unauthorized. Revision 15 narrows this for one thing
  only, under the build/test gate: the closed catalog registration ("Closed Catalog Registration", slice DL-11) - one
  startup push, not a job; the catalog→Auth sync it triggers is the OD-PVG-1 path, not a seed; grant code stays
  unauthorized, and a person's role grant in dev for the AC-38 measurement is allowed.
- **Configuration keys (single source: the code).** The host reads `Pvg:Runtime:ProductionLike` (default `false`; the
  environment name `Production` also counts as production-like), `Pvg:Runtime:OperationalRuntimeAuthorized` (default
  `false`), and `Pvg:Runtime:UseNonProductionAdapters` (default `true` when the host is **not** production-like,
  `false` when it is). Configuration comes only from environment variables and the command line; no
  `appsettings*.json` exists. When `ASPNETCORE_ENVIRONMENT` is unset, `Program.cs` uses `Production`, so a default
  start is refused (E3 B1). The key `Pvg:RegPvBase:UseNonProductionAdapters` and its "defaults to false" rule in the
  port-contract document are not what the code reads; for this pack the `Pvg:Runtime:*` keys are the reference.
- **Operational runtime flag.** `Pvg:Runtime:OperationalRuntimeAuthorized` is a configuration value, not an
  authorization. It must be bound to approval evidence before it can mean anything (OD-PVG-6, AC-10).
- All REG-PV-BASE consumption ports are deny-by-default. The host refuses a production-like start with
  non-production adapters (E3 B2). It does not yet refuse a start with missing adapters (G-6).
- BE-01 downstream service registrations for MOD-0231 / MOD-0232 / MOD-0234 application services are
  **composition-only** host wiring for local/dev/CI health-host construction. They do not map endpoints, expose
  routes, authorize downstream runtime, create downstream data, or relax the separate MOD-0231 / MOD-0232 /
  MOD-0234 operational gates. Domain-config states that those modules have no API host and does not carry this
  composition-only exception; this pack is the higher authority, and the difference is recorded, not resolved.
- Archive, void, export, delete, and bulk-delete surfaces must not exist in slice 1.
- The service boundary is a dedicated `Diten.PvgService` with a hybrid partner-aware integration
  posture. The service is expected to own the Diten-controlled intake contract, tenant workflow boundary, audit /
  evidence / workflow integration, and partner adapter boundary if a PV safety partner system is selected.
- `service` is `Diten.PvgService`. `service_port: 5011` follows the current `AGENTS.md` §3 PVG Service row and
  OD-PVG-7. The local web-verify launch override is 5002. The former missing-table-row follow-up is complete;
  this does not open operational runtime or claim that a port is free in any particular environment.
- `entity_base: EntityBase` remains correct for Diten-owned tenant records, projections, archive/void metadata, and
  outbox/audit-linked records under the future PVG boundary. Partner-native records remain outside the repo entity
  model unless an adapter contract later maps them.
- Runtime must resolve tenant isolation, regulated data masking, audit, evidence links, workflow/inbox handoff, OTel,
  correlation ID, and error model before acceptance.
- Tenant-owned data must carry server-resolved `TenantId`; client payloads must not accept `TenantId`. Cross-tenant
  reads or mutations must return 404 / empty result with no metadata leak. Today they answer like an unknown id, 409 with
  `PVG_INTAKE_DRAFT_NOT_FOUND` (G-8); 404 comes with AC-6 (DL-4).
- Any sensitive field whose MOD-0019 policy cannot be evaluated must fail closed: deny the field, omit/mask the
  field, or deny the operation according to the field matrix. No implementation may invent a permissive fallback.
- Raw PHI/PII, reporter identifiers, patient identifiers, source document content, free-text safety narratives,
  and unrestricted search/export payloads must not be written to logs, traces, metrics, or audit payloads.
- Delete policy is locked: no hard delete, no bulk delete, and no normal user delete. Archive/void may be introduced
  only after retention/legal-hold approval; it requires reason, actor, UTC timestamp, correlation id, and AuditEvent.
  Archive/void is blocked under legal hold.

## Build/Test Persistence (Mongo Store)

Authority: `docs/records/decisions/2026-10/pvg-mod0230-kalici-depo-01.md` (DEPO-01), `-03.md` (DEPO-03), and the
DCP-004 §10 exception (revision 14). Build/test gate only: local, dev, and CI. Slice DL-10; acceptance AC-13 and AC-35.

- **Where Mongo may appear.** Only `src/Diten.PvgService.Persistence` references `MongoDB.*`. Domain, Application,
  Infrastructure (deny-all adapters, in-memory store, index catalog), and Api reference no Mongo assembly; Api calls
  one registration extension of the persistence project. Dependency direction: the persistence project references
  Domain, Application, and Infrastructure (for the index catalog); only `Diten.PvgService.Api` and the MOD-0230 test
  projects (`Diten.PvgService.Api.Tests`, `Diten.PvgService.RegPvBase.Tests`) reference the persistence project; a
  reference from Domain, Application, or Infrastructure would be a project cycle and fails the build.
- **Store.** One Mongo implementation of `IPvgIntakeDraftStore`. The versioning contract is unchanged; the method
  signatures change in one place: `AddAsync` and `ReplaceAsync` also take the actor id (`PvgActorContext.ActorId`, resolved from the validated subject, OD-PVG-2); the
  in-memory store takes it too. One collection, `PvgIntakeDraftIndexCatalog.CollectionName`. Every query, count, and
  write filters by the server-resolved `TenantId` and `IsDeleted = false`; a draft of another tenant is never read,
  counted, or replaced. The PVG database holds only named collections: today `pvg_case_intake_drafts`.
- **Identity.** `_id` is the GUID inside the draft id, stored as a string ("D" format); the API id stays
  `pvg-draft-{guid:N}` in `IntakeDraftId`; the unique index is tenant-first (`TenantId`, `IntakeDraftId`).
- **Version.** The stored `Version` starts at 1; a replace is one conditional write on tenant, draft id,
  `IsDeleted = false`, and the expected version, and sets version + 1; a write that matched nothing is reported as
  `NotFound` or `VersionConflict` without a second write.
- **Transactions.** Every `AddAsync` and `ReplaceAsync` runs in one Mongo transaction on a client session (read concern
  snapshot, write concern majority), so the audit write of DL-5 can join it. The deployment must support transactions
  (a replica set; tests use a single-node replica set).
- **Fields beyond the domain record.** `IsDeleted` (false on every write), `DeletedAt` (null), `CreatedAt`,
  `UpdatedAt` (UTC, set by the store), `CreatedBy` (on create; a replace never changes it) and `UpdatedBy` (on create
  and replace) - the actor id
  of the validated subject, never a value from a request body or header. No delete, bulk-delete, archive, void, or
  export member exists in the store contract or the persistence project. Recorded deviations from
  `entity-base-template.md`: `TenantId` is the token's text, not normalized (DEPO-03 S-3); the draft id and the actor
  ids are strings (PVG contracts OD-PVG-2 and AC-34); `Version` is `long`.
- **Indexes.** `PvgIntakeDraftIndexCatalog` declares three: `ux_pvg_case_intake_drafts_tenant_intake` (`TenantId`,
  `IntakeDraftId`; unique), `ix_pvg_case_intake_drafts_tenant_status_received` (`TenantId`, `Status`,
  `ReceivedAtUtc`), and `ix_pvg_case_intake_drafts_tenant_received` (`TenantId`, `ReceivedAtUtc` descending,
  `IntakeDraftId`). The catalog record carries the descending fields
  (`PvgPersistenceIndexDefinition.DescendingFields`). The bootstrap creates exactly these - names, fields, order,
  direction, uniqueness - and each starts with `TenantId`. Every `DescendingFields` entry is one of the same
  definition's `Fields`. A status-filtered list uses the second index and finishes its sort in memory; that is
  accepted under the build/test gate and is reviewed again before operational runtime.
- **Schema bootstrap.** `PvgMongoSchemaBootstrap` runs once at start, before the host serves requests: it creates the
  collection and the catalog indexes outside any transaction (idempotent), then runs a transaction probe (start, read,
  abort). If either fails the host does not start (`PVG_PERSISTENCE_STORE_UNREACHABLE`,
  `PVG_PERSISTENCE_TRANSACTIONS_UNAVAILABLE`). It is a startup step, not a background job: no loop, no timer, no
  `BackgroundService`. No data is migrated. Its public method is not named `EnsureIndexesAsync` (repository guard on
  test code, DB-010).
- **Where it may run.** Selected only by `Pvg:Persistence:Store = Mongo`; the default is `InMemory` (DEPO-03 S-8); any
  other value refuses the start (`PVG_PERSISTENCE_STORE_UNKNOWN`). The persistence check is the first check of the
  start: a production-like host (environment name unset or `Production`, or `Pvg:Runtime:ProductionLike = true`) that
  selects Mongo is refused with `PVG_PERSISTENCE_BUILD_TEST_ONLY` whatever the other runtime flags are, before any
  connection attempt. No committed appsettings, launch profile, or workflow file selects the Mongo store.
- **Configuration.** `Mongo:ConnectionString` (through the secrets provider) and `Mongo:DatabaseName` are required when
  Mongo is selected; the database name is given by the work-package prompt and is not a constant in code; no value is
  committed. The store's client uses a 5-second server selection timeout, so the bootstrap and the readiness ping
  fail within seconds instead of waiting for the driver's 30-second default. The persistence project's registration
  extension takes an optional `Action<MongoClientSettings>` used only by tests (AC-35 (e)); `PvgServiceApiHost` never
  passes it.
- **Readiness.** With the Mongo store selected, `/health/ready` returns 503 with `PVG_DEPENDENCY_INTAKE_STORE_UNREACHABLE`
  when the store does not answer.
- **Data.** Test and dev data are synthetic; no real PHI/PII is written to any Mongo store under this gate.
- **Not authorized by this section.** Seed data, permission seed or grant, background jobs, any other collection or
  index, central-audit wiring (DL-5), and any operational use. The closed catalog registration of DL-11 is authorized by
  its own section below, not by this one (revision 15).

## Closed Catalog Registration

Authority: `docs/records/decisions/2026-10/pvg-mod0230-kapali-kayit-01.md` (KK-1 ...
KK-6), `docs/records/decisions/2026-10/pvg-mod0230-kapali-kayit-02.md` (corrections and measures), `docs/records/decisions/2026-10/pvg-mod0230-kapali-kayit-03.md` (the owner's "Evet, sürsün"), `docs/records/decisions/2026-10/pvg-mod0230-kapali-kayit-04.md` (KK-7 ... KK-10),
`docs/records/decisions/2026-10/pvg-mod0230-od-pvg-1-izin-01.md` (item 3), and the DCP-004 §10 exception (revision 15). Build/test gate only: local, dev, and CI. Slice DL-11; acceptance AC-36, AC-37, AC-38. This section states a target.
Measured by reading at commit `324ec6600`; none of it is built, run, or measured live, with one exception: the triage binding
run recorded in `pvg-mod0230-kapali-kayit-04.md` (real host at commit `2bfe93f36`, fake values, no proxy, no Gateway).

- **Why.** Every screen action needs a key (AC-2), and no `pvg.case-intake-triage.*` key exists in AuthService. No role
  can hold one, so nobody can open the screen. Registration is the path OD-PVG-1 approved for creating those keys.
- **Where it lives.** In `Diten.PvgService`, not in Platform (KK-2): code in Platform would reach every environment
  Platform runs in. Provider `src/Diten.PvgService.Api/ModuleRegistration/PvgCaseIntakeTriageManifestProvider.cs` and hosted
  service `PvgModuleRegistrationHostedService` in the same folder; DL-11 writes both, neither exists today. They use the
  shared records and
  `ModuleRegistrationRetry` of `services/Diten.Building.Blocks/src/Diten.BuildingBlocks.ModuleRegistration.Abstractions`
  (one project reference from `Diten.PvgService.Api.csproj`; that project is not changed). Platform and Auth code do not
  change (KK-3). The push goes straight to Platform: `POST {base URL}/api/internal/module-catalog/register-manifest`
  with header `X-Internal-Api-Key`, whose value Platform compares with its own `AuthService:InternalApiKey`
  (`InternalModuleRegistrationController`). `/api/internal` has no Gateway route and none is added. The push carries no
  user identity; Platform records its actor as `module-manifest-push` (`RegisterModuleManifestCommandHandler`).
- **When it runs.** At service start, when the key and the base URL are both set, the URL is a valid absolute http/https address, and the host is not production-like.
- **Files.** All in `src/Diten.PvgService.Api/ModuleRegistration/`: `IModuleManifestProvider.cs`,
  `PvgCaseIntakeTriageManifestProvider.cs`, `PvgModuleRegistrationHostedService.cs`, `PvgModuleRegistrationEnvironment.cs` (the
  environment reader, one interface with a default that reads the process environment), and
  `PvgModuleRegistrationServiceCollectionExtensions.cs`, whose `AddPvgModuleRegistration` registers the provider, the reader,
  the named `HttpClient` `PvgModuleRegistration` (`AllowAutoRedirect` false, so `X-Internal-Api-Key` never travels to a redirect
  target; the category `System.Net.Http.HttpClient.PvgModuleRegistration` filtered to `LogLevel.None`), and the hosted service.
  The registration line is one call in `AddPvgServiceApiHost`, right after `AddPvgJwtAuthentication`. The hosted service is
  registered on every host and decides at start whether to call. The test assembly `Diten.PvgService.Api.Tests` clears both
  variables in a module initializer, so existing host tests never reach a real Platform from a developer's shell.
- **Module.** ModuleCode `case-intake-triage` (Platform stores `CASE-INTAKE-TRIAGE`). ModuleName and DisplayName `Case
  Intake & Triage`. Domain `Pharmacovigilance`, Service `PvgService`. ModuleVersion `1.0.0`. SortOrder `230`, which no provider
  uses today. Icon `bx-shield-quarter`, already used by three providers. `IsTenantAssignable: false` (KK-1). `IsBaseline`
  false. No `ApiPermissions`: every key has a page or a button (standard §2d). No `NotificationEvents`. No
  `PermissionOwnerModuleCode` on any page or action: the module owns all five keys.
- **Labels.** `InternalPermissionsController.Sync` overwrites a key's display name on every sync, so the last row of a push
  wins. So every page and action that carries a key has that key's one label, in the language of every manifest: `read` -
  `View Case Intake`; `create` - `Create Case Intake`; `update` - `Edit Case Intake`; `triage` - `Triage Case Intake`;
  `route` - `Route Case Intake`.
- **Pages** - the four view routes of `frontend/Diten.Web/Controllers/PharmacovigilanceCaseIntakeTriageController.cs`,
  verbatim. `IsNavigationVisible: false` on every page. `/api/*` proxy actions are not pages. PageType values are from the
  closed list `ModulePageType` (List, Details, Create, Edit, Report, Wizard, Dashboard, Custom); the reconcile turns any other
  value, such as `Detail`, into `List`.

| PageCode | DisplayName | RoutePath | RequiredPermission | ParentPageCode | PageType | SortOrder |
|---|---|---|---|---|---|---|
| `CASE_INTAKE_TRIAGE` | View Case Intake | `/Pharmacovigilance/CaseIntakeTriage` | `pvg.case-intake-triage.read` | none | List | 10 |
| `CASE_INTAKE_TRIAGE_CREATE` | Create Case Intake | `/Pharmacovigilance/CaseIntakeTriage/Create` | `pvg.case-intake-triage.create` | `CASE_INTAKE_TRIAGE` | Create | 11 |
| `CASE_INTAKE_TRIAGE_EDIT` | Edit Case Intake | `/Pharmacovigilance/CaseIntakeTriage/Edit/{intakeDraftId}` | `pvg.case-intake-triage.update` | `CASE_INTAKE_TRIAGE` | Edit | 12 |
| `CASE_INTAKE_TRIAGE_DETAILS` | View Case Intake | `/Pharmacovigilance/CaseIntakeTriage/Details/{intakeDraftId}` | `pvg.case-intake-triage.read` | `CASE_INTAKE_TRIAGE` | Details | 13 |

- **Actions** - the buttons the UI really shows, on the page that shows them (standard §2). None is dangerous. WP-0230-08
  listed Triage and Route as row actions; the code shows them as forms on Details, and the code wins. ActionType values are
  from the closed list `ModulePageActionType` (View, Toolbar, RowAction, FormAction, BulkAction, System, Custom). A `Toolbar`
  row has `IsToolbarAction` true and `IsRowAction` false; a `RowAction` row the reverse.

| Page | ActionCode | DisplayName | PermissionKey | ActionType | SortOrder | Where the UI shows it |
|---|---|---|---|---|---|---|
| `CASE_INTAKE_TRIAGE` | `CREATE` | Create Case Intake | `pvg.case-intake-triage.create` | Toolbar | 10 | `Index.cshtml`, link to Create |
| `CASE_INTAKE_TRIAGE` | `VIEW` | View Case Intake | `pvg.case-intake-triage.read` | RowAction | 20 | `index.js`, `quickView`, opens Details |
| `CASE_INTAKE_TRIAGE` | `EDIT` | Edit Case Intake | `pvg.case-intake-triage.update` | RowAction | 30 | `index.js`, `edit`, opens Edit |
| `CASE_INTAKE_TRIAGE_CREATE` | `SAVE` | Create Case Intake | `pvg.case-intake-triage.create` | Toolbar | 10 | `_Form.cshtml`, submit |
| `CASE_INTAKE_TRIAGE_EDIT` | `SAVE` | Edit Case Intake | `pvg.case-intake-triage.update` | Toolbar | 10 | `_Form.cshtml`, submit |
| `CASE_INTAKE_TRIAGE_DETAILS` | `EDIT` | Edit Case Intake | `pvg.case-intake-triage.update` | Toolbar | 10 | `Details.cshtml`, link to Edit |
| `CASE_INTAKE_TRIAGE_DETAILS` | `TRIAGE` | Triage Case Intake | `pvg.case-intake-triage.triage` | Toolbar | 20 | `Details.cshtml`, `pvg-triage-form` submit |
| `CASE_INTAKE_TRIAGE_DETAILS` | `ROUTE` | Route Case Intake | `pvg.case-intake-triage.route` | Toolbar | 30 | `Details.cshtml`, `pvg-route-form` submit |

- **Keys.** All five `pvg.case-intake-triage.*` keys are declared, and only those; each equals a constant in
  `PvgIntakeDraftApplicationService` and in the MVC controller (AC-36). `/Pharmacovigilance/...` is not a `/Platform/`
  route, so the sync scopes them `Tenant` (`ModulePageDescriptorNormalizer.ScopeFromRoute`).
  **`route` is a CT reading, open to the owner at this revision's approval** (record, "CT okumaları" 1): the key is real
  and the service always refuses it today (`DenyAllWorkflowTransitionGate`). WP-0230-08 worried that a tenant could grant
  in good faith a right nobody can use. The operational gate requires the real MOD-0023, so the key cannot reach live
  use before that module does, and declaring it lets the refusal be measured live (AC-38 (i)).
- **Deliberate exception to the standard.** `.antigravity/rules/module-self-registration-standard.md` §2 expects
  `IsNavigationVisible: true` on the top-level page, and its §3 checks that page. Here the top-level page carries `false`.
  This is a pack-scoped exception, valid only until the operational gate opens (KK-1); the standard is not edited. When
  the gate opens the page changes to `true` and the exception ends.
- **The push is one startup step, not a background job.** `PvgModuleRegistrationHostedService` implements `IHostedService`
  directly. It does not derive from `BackgroundService`, because AC-13 (f) refuses any PvgService type that does; the
  house `ModuleRegistrationHostedService` is therefore not copied as it stands. `StartAsync` starts one task, does not
  await it, and returns. It must not block startup, because Platform may be down, and on this host a port accepts no
  connection until every `StartAsync` has returned (CT measurement, 2026-10-30,
  `execution/domains/pharmacovigilance/work-packs/prompts/WP-0230-DL10-v1.0.md`). `StopAsync` cancels that task and waits
  for it. Retry is bounded: at most 5 attempts, waits of 2, 4, 8, and 16 seconds, and a 5-second timeout per attempt. So
  the task ends within about 55 seconds. There is no timer, and nothing runs after success or give-up. It pushes again
  only when the service restarts; Platform's reconcile is idempotent (standard §4).

| State or answer | Calls | Safe log code | Result |
|---|---|---|---|
| Key or URL missing, empty, or whitespace-only, or a URL that is not an absolute http/https address | 0 | `PVG_MODULE_REGISTRATION_SKIPPED_NOT_CONFIGURED` | The service starts |
| Production-like host | 0 | `PVG_MODULE_REGISTRATION_SKIPPED_PRODUCTION_LIKE` | The service starts |
| 2xx | Stops at this call | `PVG_MODULE_REGISTRATION_SUCCEEDED` | The task ends |
| 4xx, 3xx (no redirect is followed), or any other answer that is not a 5xx | Stops at this call | `PVG_MODULE_REGISTRATION_REFUSED` | The task ends; no retry |
| Connection failure, timeout, or 5xx | Up to 5 | `PVG_MODULE_REGISTRATION_RETRYING`, then `PVG_MODULE_REGISTRATION_GAVE_UP` after the fifth | The task ends |
| Stop signal during the push | No further call | `PVG_MODULE_REGISTRATION_STOPPED` | The task ends |

- **Key and base URL: environment variables only.** `PlatformRegistration__InternalApiKey` and
  `PlatformRegistration__BaseUrl`, read from the process environment through one small reader that tests can replace, and
  not through `IConfiguration`, so neither the command line nor a configuration file can supply them. Nothing goes in `appsettings*.json` or launch settings
  ("Service Port And Appsettings Policy"). Neither value is logged. Log entries carry a safe code, the attempt number, and
  the status code; never the key, the URL, an exception object, or an exception message. The house service logs the
  exception, whose text can carry the address; that is not copied either. The framework's own `HttpClient` request logging
  writes the request address, so it must not reach a log for this call. PvgService adds no logging provider today
  (`PvgServiceApiHost`, `Program.cs`), so this rule is measured with a capturing provider (AC-37 (g)).
- **Missing key or URL: no call, and the service still starts.** Missing, empty, and whitespace-only all count as missing,
  and so does a URL that is not an absolute http/https address.
  This does not weaken fail-closed: no registration means no permission in AuthService, no permission means no role can
  hold it, and `RequirePage` / `RequireJson` then answer 403, so the screen stays closed. The registration is not a
  dependency of `PvgIntakeDraftApplicationService` and is not in `RequiredDependencies` ("Startup Fail-Closed
  Requirements"). The limit: keys are additive (standard §4), so skipping a later push removes nothing an earlier push
  created. It never opens anything either.
- **Production-like host: no call,** whatever values are set, because the exception is build/test only (the two-gates
  table above: "Local / dev / CI only").
- **A failed push changes nothing.** It never changes service behaviour, `/health/ready`, or `/health/live`, and no
  exception reaches the host. The catalog entry, or its absence, is not a readiness condition.
- **The push's answer is not proof of the result.** A 2xx does not prove the keys exist: `RegisterModuleManifestCommandHandler`
  returns 200 with skipped pages listed, and `CatalogPermissionSyncService` swallows an AuthService failure. A failed answer
  does not prove nothing happened either; the reconcile may have finished. The service does not read the answer's body and
  does not act on it. AC-38 (a) and (b) read the catalog and AuthService themselves. If Auth was down, the next restart
  repeats the push.
- **Effects of the existing catalog path (measured by reading; not written by this work, and DL-11 adds no code for
  them).** The first two are recorded in `pvg-mod0230-kapali-kayit-02.md` Düzeltme 2, which corrects the first record's "the
  role grant is made by hand"; they are on the owner's list at this approval.
  1. `InternalPermissionsController.Sync` calls `FullCatalogPermissionGrantService` when a key is first created, so all
     five keys land on the `SuperAdmin` role of the default tenant.
  2. `DefaultRolePermissionTemplate.SelectFor` gives a default `Viewer` role every `Tenant`-scoped `read` key. So a
     `Viewer` role created after the first push (`DefaultRoleProvisioningRule`) holds `pvg.case-intake-triage.read`.
     Existing roles are not changed. The exclusion list `EntitlementOnlyViewerPermissions` is Auth code and is not
     changed here.
  3. A tenant administrator in that environment sees the five keys on the role screen and can grant them (record,
     "Gerileme değerlendirmesi"). `IsTenantAssignable: false` closes subscription, not the role screen.
  4. The first push adds the domain `Pharmacovigilance` to Platform's domain lookup
     (`RegisterModuleManifestCommandHandler.ResolveOrRegisterDomainCodeAsync`).
  5. `IsTenantAssignable` is an operator-owned catalog value after the first push, so the closed state rests on the
     catalog row as well as on the manifest. AC-36 measures the manifest; AC-38 measures the row.
  6. The lists that offer modules for assignment read `GetAssignableAsync`, so they do not offer this one. The direct
     entitlement call does not check the value: `POST /api/platform/tenants/{tenantId}/commercial/module-entitlements`, platform
     administrators only, passes `TenantModuleEntitlementCommandSupport.ValidateModuleAsync` and enqueues
     `TenantEntitlementAddedV1`. **Such a row grants keys** (read from the code, not run; `pvg-mod0230-kapali-kayit-04.md`
     KK-10). `EntitlementSyncConsumer` reads Platform's entitled modules. That read lists every physical row
     (`GetTenantModuleEntitlementsQueryHandler`), `TenantModuleEntitlementAccessEvaluator` does not read `IsTenantAssignable`,
     and `GetTenantEntitledModulePermissionsQueryHandler` returns the five keys the pages and actions declare. Then
     `EntitlementPermissionSyncService.GrantModuleWithKeysAsync` writes module grants in that tenant: `Admin` gets all five
     keys, `Viewer` gets `pvg.case-intake-triage.read` (`SelectForRole`). No person grants them, and a user holding them opens
     the screen. Delivery needs the event bus between Platform and AuthService. Later sync runs apply the row too
     (`InternalEventsController`, the subscription-change event). Disabling the row revokes those module grants. The row gives no
     menu entry (`GetTenantNavigationMenuQueryHandler` reads the same list) and no answer from
     `MongoAuthoritativeEntitlementDecisionSource`, which says `NotApplicable`. The platform system tenant gets nothing
     (`TenantModuleAccessService`). This limit is on the owner's list at this approval.
- **What the screen does after registration (read from the code, not run; `pvg-mod0230-kapali-kayit-02.md` Düzeltme 1).**
  An authorized user sees the page, the form, and the option lists (report type, product role, the "unknown" country; they
  need the read key, AC-32, and the service's options read calls no permission gate, AC-34). The list returns no records
  and saving is refused, because four host adapters deny (`PvgServiceApiHost.cs:90-96`):
  - `DenyAllPermissionGate` and `DenyAllFieldSecurityPolicy` on all six operations (list, open, create, update, triage,
    route);
  - `DenyAllWorkflowTransitionGate` on triage and route;
  - `DenyAllEvidenceLinkPort` on triage and route, and on create and update when they carry evidence links.

  The permission gate runs first, so the reader meets its refusal, `PVG_PERMISSION_DENIED`. One exception today: a triage
  from the real form with a chosen outcome stops at JSON binding with 400 and an empty body, before any gate (G-24), until
  AC-39 lands. This is deliberate for the deny adapters; the binding failure is a defect: OD-PVG-9
  keeps the deny-all gate until the audit path exists, and AUD-001 K2 allows no unaudited write. DL-7's E4, and the other levels listed in G-23, cannot be produced
  live under this pack: no slice replaces the permission gate (G-23), and whether one should is OD-PVG-14. Accepting DL-11
  does not close DL-7 and does not open the operational gate.
- **Two navigation text keys.** `frontend/Diten.Web.Tests/Navigation/NavManifestL10nGuardTests.cs` derives its expected keys
  from every `*ManifestProvider.cs` under `services/`, whether or not a page is visible, and standard §8 requires the same.
  So DL-11 adds exactly `Nav.Module.CASEINTAKETRIAGE` and `Nav.Domain.PHARMACOVIGILANCE` to the seven
  `frontend/Diten.Web/Resources/SharedResource.*.resx` files, in all seven languages, through the l10n gate
  (`pvg-mod0230-kapali-kayit-02.md` Düzeltme 3; AC-36 (f)). The rest of frontend stays out of scope. No screen prints these
  keys while the module is hidden. That record is not an owner decision, so this scope is on the owner's list at this
  approval.
- **Required evidence: E5.** SOP §23.1 sets E5 for a "Cross-module capability seam", and this slice crosses PvgService,
  Platform, and AuthService with lasting records. AC-38 is the evidence. E5 needs two things from it: the cross-module run
  (push, catalog row, keys in AuthService, a person's role grant, login, page, refusal from the service) in one environment,
  and the restart control.
- **Baseline and a throwaway run: the limit.** A catalog row cannot be deleted by hand (standard §5), so the baseline is read
  once. A throwaway run was checked by reading only and was not run. Platform and AuthService read
  `MongoDbSettings:ConnectionString` and `MongoDbSettings:DatabaseName`, and PvgService reads `Mongo:*`, so environment
  variables can point all three at another Mongo. On an empty database in Development, `AdminAccountSeed` reaches
  `DevAccountSeed` for the accounts. Whether Platform then has what a tenant login needs, without the broker and mail setup in
  `docs/guides/operations/dev-environment.md`, is not established. So a throwaway run is not promised: if it cannot be set
  up, the acceptance record says the baseline was not measured. Roles must exist before the first push, or a new `Viewer` role
  takes the read key.
- **State of the code.** The G-3, G-4, and OD-PVG-1 rows, AC-2's "not applied in code yet", the "Layout & Shell Contract" and
  "Authorization Convention" `Today` lines, and the "Ready-for-dev Checklist" lines describe the state before delivery. At
  commit `a333dedba` the code has: the five `pvg.case-intake-triage.*` constants in `PvgIntakeDraftApplicationService` and the
  MVC controller; `RequirePage` / `RequireJson` on all eleven controller actions; `_LayoutTenantShell` on the four pages; JWT
  validation in the service (`AddPvgJwtAuthentication`); the options endpoint; and the four Gateway routes. AC-36 reads that
  code, so it can go green against that base.
- **Not authorized by this section.** Seed data, grant code, menu entries, Ctrl+K entries, other jobs, other catalog
  entries, any Platform or Auth change, any other frontend change, any Gateway route, tenant subscription, any allowing
  adapter (OD-PVG-14), and any operational use (KK-6). A person's
  role grant in dev, for the AC-38 measurement, is allowed: the owner makes it and the CT measures it (record, "Sonuç").

## Edit Keeps Stored Data

Revision 16 (owner, 2026-11-19, "şimdi düzelt" on G-25); slice DL-12. Measured by reading the repo at commit
`36d10126a`; nothing was run. "Inference" marks what is read from the code and not run. Paths without a folder are under
`services/Diten.PvgService/src/` or `frontend/Diten.Web/` as their names show.

**Measured facts.**

- Update: `UpdateDraftAsync` (`PvgIntakeDraftApplicationService.cs:131-247`) validates (`:154-160`), reads the stored
  draft (`:162-166`), checks the reporter link (`:168-180`), and then rebuilds the whole record with `BuildIntake` and
  status `IntakeUpdated` (`:209-223`); no line between `:162` and `:225` reads `stored.Status`. `BuildIntake`
  (`:816-857`) passes no triage or route value, so the constructor leaves `TriageOutcome`, `TriageReason`, and
  `RouteTargetQueue` null (`SafetyCaseIntake.cs:15-17`); `ReplaceAsync` then writes the record (`:225-231`). Both stores
  refuse a replace without the matching version (`InMemoryPvgIntakeDraftRepository.cs:50`, `PvgMongoIntakeDraftStore.cs:79-92`).
- Statuses written by the code: create `IntakeCreated` (`PvgIntakeDraftApplicationService.cs:113`); update
  `IntakeUpdated` (`:212`, `:219`); triage `Triaged` (`MarkTriaged`, `SafetyCaseIntake.cs:64-69`, called at `:320`);
  route `RoutePending` (`MarkRoutePending`, `SafetyCaseIntake.cs:71-75`, called at `:416`). `Draft`, `TriagePending`, and
  `Routed` (`PvgIntakeStatus.cs:5`, `:8`, `:11`) are written by no code under `services/Diten.PvgService/src` (grep). The
  route path reads the status only to pass it to the workflow gate (`:391-403`); inference: when the gate allows, a route
  can follow a create without a triage.
- Reason codes and the 409 pattern: see OD-PVG-15 (facts; decided 2026-11-19). A refusal is `BlockedMutation(<code>)`
  (`PvgIntakeDraftApplicationService.cs:640-641`), which `ToHttpResult` answers with 409 (`PvgCaseIntakeTriageEndpoints.cs:228-236`).
- Item response: `PvgCaseIntakeDraftResponse` (`PvgCaseIntakeTriageEndpoints.cs:507-539`) has 14 members and none of the
  15 fields G-25 names. Both stores keep all 15: the in-memory store holds the `SafetyCaseIntake`; the Mongo mapper writes
  them (`PvgIntakeDraftDocumentMapper.cs:45-63`) and reads them back (`:101-122`). The item read asks the field-security
  port for every non-public field before the store read (`PvgIntakeDraftApplicationService.cs:13-17`, `:463-473`); one
  refusal blocks the whole read (`:551-559`); the host's adapter is deny-all (G-23).
- Edit form: `loadVersion` reads the proxy's `/detail/{id}` (`wwwroot/assets/js/Pharmacovigilance/CaseIntakeTriage/form.js:292-311`);
  `prefillFromDraft` (`form.js:261-281`) fills awareness, report type, event country, reporter country, reporter name,
  profession, product lines (role, name, lot), and the reporter link - none of the twelve slice 1 fields of "Entity
  Fields". The proxy sends every field on each save (`CaseIntakeFormInput.ToPayload`,
  `Controllers/PharmacovigilanceCaseIntakeTriageController.cs:410-455`); an empty input becomes null or an empty list
  (`Clean`, `:491`; `SplitReferences`, `:514-520`), and the service replaces the whole record. Inputs:
  `Views/Pharmacovigilance/CaseIntakeTriage/_Form.cshtml:51-217` (`ReporterContactSummary` `:111`, `EventOnsetDate`
  `:138`, `EvidenceLinkReferencesRaw` `:217`).
- Not reachable today, so outside DL-12: `GlobalProductId`, `PresentationGskuId`, and `CompanyRecipientPersonId` have no
  form input (`ProductLineFormInput`, controller `:459`), and the validator refuses a value until the owner read contracts
  exist (`PvgIntakeDraftValidator.cs:283`, `:368-379`), so none can be stored (AC-22, AC-24, AC-32).
- The 409 alert: `safeMessage` (`form.js:357-375`) shows `VersionConflict` for `PVG_INTAKE_DRAFT_VERSION_CONFLICT` and
  `ControlledBlock: <code>` for every other 409 code.

**Contract (DL-12, owner-approved revision 21; WP state is tracked in CT-QUEUE and dispatch gates).**

1. **Editable states.** Only `IntakeCreated` and `IntakeUpdated`, with none of `TriageOutcome`, `TriageReason`,
   `RouteTargetQueue` set, are editable. Other states, including `Triaged`, `RoutePending`, `Draft`, `TriagePending`
   and `Routed`, are refused. Keep the allow-list, existing code and 409 mapping.
2. **Snapshot, proposed policy order and refusal.** Tenant, actor/correlation/permission and request validation
   retain their authoritative order. **Owner-adopted order:** the 2026-11-20 direct owner record selects the current
   update field-policy decision after those validations but BEFORE the tenant-scoped store read, analogous to
   GetDraftByIdAsync. This hides existence as well as editability and reporter-link details with the existing safe
   refusal, without changing policy adapters or store contracts. Today update reads first and an absent ID returns
   IntakeDraftNotFound before policy; the approved order changes that observable behavior only for callers denied
   field policy. It is not a general 404/error-model change. Formal final-version review/HIGH records and a passed
   prompt/dispatch gate remain required; no policy choice is pending from the user for this unchanged scope.
   Under this adopted order, policy denial returns the identical existing safe decision for editable/closed records,
   same-tenant absent IDs and cross-tenant IDs (absent in caller scope), with no record-specific code/values, zero
   store reads and zero writes. Policy-allowed requests read PvgPersistedIntakeDraft so Intake and Version come from
   one tenant-scoped snapshot; do not discard Version via GetDraftAsync. Existing not-found behavior remains when
   policy allows. An excluded state or populated triage/route field returns
   BlockedMutation(PvgApplicationReasonCodes.IntakeDraftNotEditable), PVG_INTAKE_DRAFT_NOT_EDITABLE, 409 through unchanged
   ToHttpResult, before reporter-link-specific checks. No ReplaceAsync, fields or version change. For an editable
   snapshot, preserve the existing precedence of applicable reporter-link checks and evidence-link policy checks:
   their safe refusal is returned before client-version equality is considered. In particular a missing version plus
   evidence denial returns the existing safe evidence denial, as the unchanged regression test requires. Only after
   those applicable checks pass, missing, stale or guessed-future client ExpectedVersion returns the existing version
   conflict. Both refusal paths call ReplaceAsync zero times and leave all fields/version unchanged. On equality
   ReplaceAsync uses that SAME snapshot version; triage/route committed after the snapshot wins and update conflicts,
   with no newer-version reread to force the old update through. This preserves both existing regressions:
   Update_denied_by_evidence_link_preserves_existing_draft_without_sensitive_echo and the Update row of
   Mutation_without_expected_version_is_version_conflict_and_leaves_store_unchanged. Neither test is proposed for
   modification, nor is any extra scope granted in its test file. Neither store, its contract, tenant filter nor
   other commands/queries change.
   **Existing regression alignment under the adopted policy.** The RegPvBase test
   Cross_tenant_mutations_do_not_leak_existence_through_evidence_link_denial currently forbids every field-policy
   call for all three operations. Only its Update row must instead assert permission then the existing ordered
   update/edit field-policy calls (for the current controlled field set) before tenant-scoped not-found. Retain the
   exact safe not-found result, no record/id/audit intent, no workflow/evidence call and all Triage/Route expectations.
   This changes a test expectation of the proposed order, not tenant isolation or policy allow/deny behavior.
3. **Item response.** Add exactly the 15 G-25 stored members to PvgCaseIntakeDraftResponse/From: IntakeChannel,
   SourceType, SourceReference, ReceivedAtUtc, ReporterType, ReporterContactSummary, PatientSubjectCode,
   EventOnsetDate, AdverseEventNarrative, Seriousness, IntakePriority, TriageOutcome (enum name, not its number),
   TriageReason, RouteTargetQueue, EvidenceLinkReferences. Existing revision 04 response fields remain. List items
   stay PvgIntakeDraftSummary (id/status/version). Keep the item-read field-policy gate, store tenant scope and
   no-data cross-tenant/not-found behavior. OD-PVG-16's unmasked exception stays build/test-only; MOD-0019 masking
   remains mandatory before a working live screen (OD-PVG-14) or operational use (DL-9).
4. **Lossless untouched values and deliberate edits.** Prefill all editable fields and retain unknown select codes.
   A save with no user change must preserve every accepted stored editable value: optional text including leading,
   trailing and whitespace-only content; null versus empty optional values; evidence-array element contents including
   commas, embedded CR/LF, empty and null elements, order and duplicates; and ReceivedAtUtc/AwarenessAtUtc at supported UTC
   tick precision. Visible seconds or one-reference-per-line rendering do not authorize lossy serialization.
   Untouched raw timestamps must not be rounded through JavaScript Date/ToISOString or TryNormalizeUtc. A deliberately
   changed time keeps existing UTC semantics and server validation. A field intentionally emptied is cleared under
   the existing full-replacement API contract; a deliberate nonempty edit carries the user's new value. Neither a
   blanket old-value fallback nor a partial server update is allowed. Form-only preservation metadata cannot set
   server-owned identity/tenant/response fields or bypass version, policy, permission and authoritative validation.
   Clean/SplitReferences retain their unchanged Create/other callers, but may not normalize untouched update values.
   This REPLACES the revision 16 Known limit: delimiter-containing references are accepted and stored today; the
   blanket no-loss acceptance cannot exclude them as hypothetical. Source inspection also finds only a count check
   on evidence collections, HasEvidenceReferences ignores null/whitespace entries, and BuildIntake carries the accepted
   array unchanged; string annotations alone do not reject JSON null elements. Therefore the proposed lossless corpus
   includes [null] and mixed string/null arrays. Future actual API create/read must first measure their acceptance
   under existing test allow ports, then the connected Edit save must preserve every null, string, position and
   duplicate exactly. No such runtime acceptance measurement is claimed here; a contrary measured result is a blocker
   to reconcile explicitly, not permission to harden/coerce the API silently. Declared production types remain unchanged.
   Create behavior is not silently changed.
   **Complete Edit read before save.** A usable version alone never enables Save. Require a non-null plain draft
   object with every member of the item-response contract explicitly present, including nullable members, plus the
   matching nonempty route id and positive integer version. Validate member shapes before prefill or preservation;
   an absent property is not an explicit null. The exact member/shape and fail-closed tests below are mandatory.
   Missing/malformed/inconsistent detail leaves Save disabled and sends zero update requests even if visible required
   inputs are filled and submit is invoked. Do not fill omitted members with defaults or an old snapshot.
   **Real Razor validation.** _Form.cshtml currently marks SourceReference and PatientSubjectCode required although
   the domain marks both optional. The conditional Edit-only correction removes those two required constraints and
   matching required indicators; all Create behavior and other constraints remain unchanged. Both previously empty
   values and deliberate clearing must pass the actual rendered Edit form's checkValidity and full connected save.
5. **Localized refusal.** After permission and field policy allow, say that triage/routing makes the case no longer
   editable. Keep the one DraftNotEditable key in the seven CaseIntakeTriageIndex page resx files (en/tr/fr/es/zh/ar/ru),
   its one _IndexL10n bridge line and the one form.js safeMessage mapping. l10n-agent writes genuine text in every
   language, no non-English value echoes English, no placeholder and no raw reason code alone. AC-15 is unchanged.

**Connected-test contract and unmeasured readiness gate.** The existing Diten.Web.Tests.csproj references only Web; its
PvgCaseIntakeTriageWebTests Wire returns fixed fake Gateway replies. Those replies cannot prove MVC-to-service/store
round-trip equality. The owner-approved minimal scope is one ProjectReference in
`frontend/Diten.Web.Tests/Diten.Web.Tests.csproj` to
`../../services/Diten.PvgService/src/Diten.PvgService.Api/Diten.PvgService.Api.csproj`, with assembly alias `pvgapi`.
Both apps declare global Program; use alias-qualified PvgServiceApiHost only in the module's exact C# test file so
existing WebApplicationFactory<Program> continues to select Web. No package, framework, solution or other reference
change is authorized. The direct owner record consents to this exact shared-file/single-writer scope and bounded
preparation; formal final-version review/HIGH records and a passed gate are still required for product dispatch.
The connected round trip runs from each named C# test in the existing module C# test file. It starts Node with
an embedded raw-string jsdom program via node -e; no new JS runner file is proposed. Actual rendered Edit HTML and
production form.js are supplied/read by that program. Bounded stdin/stdout RPC forwards its real requests to the real
MVC HttpClient; the MVC Gateway handler forwards to the real PVG test host/application/store. The actual form
submission goes through MVC binding/ToPayload unchanged, preserving each FormData name/value, order, repetition,
empty value and whitespace; the bridge never constructs a replacement PUT. The actual Razor HTML includes its
browser-visible SYNTHETIC __RequestVerificationToken input. That request token goes to Node/jsdom in the HTML;
production form.js reads it into the RequestVerificationToken header and includes the form input in actual FormData.
Both are forwarded unchanged. The paired antiforgery cookie, session cookies and signed test JWT remain on the C#
side; only the module's allowed same-origin requests are forwarded. The bridge never injects, repairs or substitutes
an antiforgery request token/header/input. A missing token in BOTH browser header and form, or an invalid token, must
be refused by real MVC antiforgery validation with zero Gateway/API updates; do not claim header absence alone fails
when a valid form token remains. A valid positive control must traverse the unmodified production JS/header/FormData. The C# test rereads the actual store. Existing JS module
tests remain independent UI regressions, not a disconnected substitute for that chain. No handwritten replacement
PUT, canned consumer success, fixture-only transformation or HTTP-status-only assertion satisfies the test.
Node 22 and the already locked jsdom are external prerequisites. The test performs no npm install/download and never
skips or reports success when Node/jsdom, RPC, actual form.js execution or the update leg is missing. Child timeout,
start failure, exit failure, malformed protocol, bridge failure and missing execution/submission receipts fail
the SAME named C# test. A success-expected save requires exactly one observed real update; refusal/incomplete-read
cases instead require zero updates. Missing runtime never becomes a skip, conditionally absent test or fake fallback. Use only
synthetic values, bounded child lifetime and temporary isolation; do not print tokens or payloads to test logs.
**Owner-consented clean Phase 1 preparation, not measured:** its workflow currently sets up .NET/jq only; npm ci in web-js-tests runs on
another runner and supplies nothing to Phase 1. The exact owner-consented .github/workflows/phase1-gates.yml exception adds
only the existing pinned setup-node step (Node 22, npm cache and frontend lock path) and npm ci --no-audit --no-fund
in frontend/Diten.Web before the unchanged Run Phase 1 Gates step. Human shared-file/single-writer consent is
recorded; final-version formal review/HIGH records and a passed gate are still required for product dispatch.
No CI file is edited by this administrative promotion.
A clean checkout's reproducible connected-test command sequence is Node 22 setup; npm --prefix frontend/Diten.Web ci
--no-audit --no-fund; dotnet test frontend/Diten.Web.Tests/Diten.Web.Tests.csproj -c Debug --filter
FullyQualifiedName~PvgCaseIntakeTriageWebTests. Preparation evidence records the exact same prerequisites/dotnet-test
command in a clean LOCAL workspace, Node/npm versions, dependency installation, current transport observations and
negative controls. Another job's npm setup is insufficient. The REAL GitHub Linux Phase 1 run, executing these tests
in its own runner with the two prerequisite steps, is a closure gate of the single final PR, not a pre-development
requirement for a PR that does not yet exist. The final lossless connected scenarios still require all named checks.
The ProjectReference alias build, embedded Node/RPC compilation, clean-local feasibility and negative controls have
NOT been implemented or measured. Their evidence is OUTPUT of the separately gated preparation work below, not a
prerequisite to dispatch that same preparation. Final no-loss behavior is not assumed or required before its feature
implementation. Missing Node/jsdom and suppressed JS/update legs fail the applicable feasibility test; no write or
fake success substitutes for the failure. Extra paths/dependencies still require an explicit scope change.

<details>
<summary>Tarihsel revision 21 PREP/WIP taşıma ve altı negatif sözleşmesi; PR #460 sonrası yeniden uygulanmaz</summary>

**DL-12 preparation and feature sequence (same approved scope; all are product-class work).**
There are two independent preparation WPs under this existing slice: WP-0230-DL12-PREP-WIN and WP-0230-DL12-PREP-WEB.
Each requires its OWN ordinary version-bound product prompt, HIGH prompt review, valid final-version formal pack
review/HIGH approval records and passed dispatch gate before its worker starts. Neither --prepare nor the name
"preparation" grants permission or bypasses any gate. The human owner consent supplies scope, not a passed tool gate.
The PREP WPs do not depend on the parent DL-12 feature WP and do not require their own not-yet-produced feasibility
outputs before dispatch. They may proceed independently with non-overlapping writers after their respective gates.

- WP-0230-DL12-PREP-WIN retains the two existing Mongo harness/guard-test paths and adds ONLY the named ACL
  test-method BODY in PvgServiceApiHostTests.cs. The third file remains DL-3-owned outside that exception. Windows
  full-API/target/Mongo and six independent sabotage proofs below are its E2 OUTPUT, not its dispatch precondition.
  WIN v1.2 stopped at full API 394 PASS/1 FAIL/0 skip; no completed E2, sabotage or commit is inferred. Preserve that
  dirty tree unchanged; after new final-version records and normal HIGH prompt/gate 0, a clean replacement worker
  receives the frozen exact two-file patch with canonical-LF content/hash verification, then fixes the one method.
  No checkpoint/RED-test commit exception is requested or granted. Only the final verified commit can integrate
  after independent E2. Unix runtime is the final PR/WP closure condition below, not a circular PREP/feature entry gate.
- WP-0230-DL12-PREP-WEB writes ONLY the existing module C# Web test file, its one aliased Api ProjectReference in the
  exact Web test csproj, and the exact two prerequisite steps in the existing Phase 1 workflow. No production service,
  response DTO, MVC controller, form.js, _Form, l10n, extra JS runner or JS test file changes are in PREP-WEB.
  Its OUTPUT is alias/host construction and the actual jsdom/production-JS to MVC to PVG host/store transport under
  CURRENT production behavior, using accepted synthetic fixtures, plus missing-runtime/start/timeout/bridge/receipt/
  update-leg negative failure controls and clean-local command evidence. No repaired payload or canned success.
  PREP-WEB does not require the final lossless acceptance scenarios to pass before feature implementation; known
  current loss/complete-detail RED is explicitly retained in evidence and assigned to the feature work, not hidden
  by weakened expected values, skips, bypass adapters or a claim that final acceptance passed. Its E2 evidence is
  independently verified and integrated; the actual GitHub Linux Phase 1 result remains the final PR closure gate.
- The main WP-0230-DL12 feature worker can dispatch ONLY after BOTH preparations' independent E2 evidence and
  integration, plus its own ordinary prompt/HIGH review, valid final-version formal pack approval records and
  passed dispatch gate. That feature work implements and measures the existing full lossless/version/policy/l10n
  acceptance contract; it cannot treat preparation transport success as completed final acceptance.

This retains the consented feasibility-then-feature flow; revision 21 adds only the explicitly approved third-file
method exception and separately scoped administrative correction, with no new module or capability. Test-only allow ports never replace production deny defaults; random loopback ports never
use 5011 or development Mongo 27017. E2 output does not open E4/live acceptance or operational runtime.


**Revision 21 Windows ACL, preserved WIP and final Linux closure contract (AC-45).** The immutable approved proposal
pvg-mod0230-windows-acl-scope-proposal-2026-11-20.md at SHA-256
89e373028ecf7acdbe9d12f0de09fa2d06d4839f617bca24fb4d651a491eb758 supplies the following exact boundaries:

1. ONLY the body of Configuration_scan_fails_closed_on_inaccessible_directory may change in PvgServiceApiHostTests.cs.
   Windows uses the existing private ScanFixture/locked directory and current test identity SID. Verify the target
   stays in that own fixture, with no reparse redirection or parent/shared/global ACL change. Preserve an independent
   copy of the original access DACL before mutation. Existing .NET 8 ACL APIs deny only ListDirectory on this directory
   without inheritance propagation; do not deny FullControl or ReadPermissions/ChangePermissions or prevent restore.
   No new package/framework, using block/helper/class, fixture/scanner/production host/store/config change.
2. Both Directory.EnumerateFileSystemEntries(locked).ToArray() AND the actual scanner Scan(fixture.Root) call must
   raise UnauthorizedAccessException from that same locked directory. ThrowsAny<Exception>, unrelated errors, skip,
   early return, fabricated denial and weaker assertions do not qualify. Keep IgnoreInaccessible=false. Before deny
   and after restoration, the same neutral JSON file must be listable and actually seen by the scanner. In finally,
   restore the original DACL/access-inheritance state even after assertion/scan failure, verify restoration/re-access,
   and prove the private root is removed after fixture disposal. Do not swallow restoration errors or treat the
   helper's best-effort cleanup as proof. Keep the Unix chmod/restore calls, permission values and security conditions intact and compare their source;
   source comparison is not a Unix runtime PASS. No ACL/runtime success is claimed by this pack edit.
3. Preserve the stopped old dirty worktree without edits, stage, checkpoint commit or deletion. Its baseline HEAD is
   58920519a17e8f4c085738642b33e36689bc8fee. The frozen Windows disk SHA-256 values are
   f8a91d03ab788143a62b2578f774d74c76b847e3a3fbb7a513f6edf06a78b053 (PvgMongoTestHarness.cs) and
   763b3305f1207d7228e099437babc87bafb8140d43956b46b6aaf8933bba068a (PvgPersistenceBoundaryScanTests.cs).
   The saved worker-wip.diff raw SHA-256 is bd7ebf58ac4866fdba94729d0dfb29f688ec87e8a26d7cc80d1f7bbb9c50617f;
   capture.json and green-hashes.json under docs/records/audits/2026-11/pvg-dl12-prep-win-01/stopped-v1.2/ bind it.
   After new formal pack/domain records, create a clean separately authorized replacement worktree; measure its clean
   ExpectedHEAD/source package and full source/patch chain. ONLY AFTER its renewed HIGH prompt normal dispatch gate 0
   apply that exact two-file patch. Verify raw snapshot hashes first, then both resulting canonical LF contents AND
   SHA-256 equality against the frozen snapshot; disk CRLF and Git LF hashes are distinguished, never conflated.
   No silent patch/hunk repair or unrecorded source change; stop on mismatch. Then implement only the approved ACL
   method and measure the THREE files together from baseline 58920519 through the final candidate. Old WIP remains
   recoverable; rollback of the new method never destroys it or affects WEB. ACL rollback belongs in test finally,
   not a later Git rollback. No RED-test delivery/checkpoint exception exists; final verified commit integrates only
   after ordinary conditions and independent E2. The separate ledger worker does not edit these three files.
4. Windows target test and full API suite require 0 failed/0 skipped without reduced test counts. Re-run existing
   Mongo guards, both target tests and 35 real Mongo tests; preserve 27017/default-port refusal, fully-qualified/
   existence binary checks, replica-set/transactions, private PID/port/data isolation and cleanup. Independent E2
   covers both WIP files plus the ACL method, not just the new method. Six separate compiling external-scratch RED
   mutations are mandatory, each paired with the original candidate GREEN and exact source hashes: (1) unconditional
   Windows --nounixsocket; (2) drop Unix --nounixsocket; (3) drop ResolveBinary missing/relative safeguards; (4) drop
   the 27017 guard; (5) remove the Windows ACL deny; (6) with deny still real, make the scanner fail-open via
   IgnoreInaccessible=true/inaccessible skipping. Cases 1-2 bind to the named platform-argument test, 3-4 to the named
   existing Mongo safety test, 5-6 to the named ACL test. Case 6 must retain the actual UnauthorizedAccessException
   precondition and break the scanner's same-exception assertion. No combined-mutant substitute, omitted old four
   cases, skips or count reduction; no mutation is committed or run against development Mongo. Windows results and
   these six proofs are independently verified preparation E2 outputs before integration, not preconditions to the
   same gated preparation. PREP integration/feature dispatch do not wait for a not-yet-existing PR run.
5. Unix runtime remains OPEN until the single final PR's existing service-tests.yml pvg-api/ubuntu-22.04 job measures
   the target and entire API suite 0 failed/0 skipped. Phase 1 builds PVG API and tests Web; neither replaces this API
   job. Its same run/attempt TRX, checkout C and event PR head H/base B must prove actual-tested-source==final-H.
   Normally C is synthetic merge M: require H ∈ parents(M), meaning H is a DIRECT parent of M; real commit objects
   must prove this and the relation to B;
   real Git tree objects must show tree(M)==tree(H). Record H/B/C, parents, tree IDs, checkout log and the SAME job TRX;
   workflow/run API head_sha or comments alone do not prove checkout/source identity. If needed the final branch must
   already include current main, with the changed final H re-tested. A tree mismatch cannot be waved through.
   Only if normal PR source equality cannot be proved, the EXISTING workflow_dispatch at the final CT branch ref
   may measure actual checkout C==H and the same pvg-api TRX. There is no suite-filter input; use the ordinary PR
   proof first and create no unnecessary second matrix run. These are two measurements of one source-equality
   condition, not new CI scope. Any changed H or failed relation/tree equality invalidates the old result. Pending,
   red or unbound Linux evidence prevents final PR/main merge and WP DONE, not earlier PREP work/integration or
   feature dispatch. No service-tests workflow change/extra step/permission or Unix PASS is authorized/claimed here.

</details>

Revision 23 için güncel Windows DACL ve sekiz negatif sözleşmesi üsttedir; eski iki WIP dosyası yalnız okunur.

**Out of scope:** 404/error-envelope completion (AC-6/DL-4), audit implementation/refusal logging (DL-5), adapters or
permissive defaults, live screen/operation, archive/void, Details/list/triage/route forms and scripts, views other than
the single bridge and the exact conditional Edit-only _Form change, resx beyond the one key, stores/persistence/contracts, other modules/services, Gateway/ocelot,
AGENTS.md and .antigravity. Exact frontend exceptions follow the owner record and final-version record/dispatch gates in domain-config.

## Service Port And Appsettings Policy

- **Port source.** The single source is the `AGENTS.md` §3 table, which currently lists PVG Service at 5011.
  OD-PVG-7 assigns that port to Diten.PvgService; no further allocation/setup PR is pending. The historical
  missing-row notes describe earlier source states. This module changes neither AGENTS nor port settings.
- **Build/test gate.** The host may bind 5011 (default) or an ASPNETCORE_URLS override in local/dev/CI. The current
  `.claude/launch.json` web-verify entry uses 5002. This is no claim that either port is free on a given machine.
- **Operational runtime gate.** The port-allocation prerequisite is fulfilled. Other operational requirements remain
  open and operational_runtime_gate stays closed; satisfying the port item does not authorize operation.
- **Appsettings.** No `appsettings*.json` or `launchSettings.json` exists for PvgService today. Approved
  `appsettings*.json` content must be service-local, local/dev/CI scoped, and minimum necessary. It may carry
  non-secret feature flags and safe endpoint placeholders only if missing or disabled configuration fails closed. It
  must not contain secrets, partner credentials, PHI/PII, sample patient/reporter data, permissive fallback flags,
  `Pvg:Runtime:OperationalRuntimeAuthorized=true`, or policy values that bypass RBAC, masking, audit, workflow,
  evidence, trace, or observability gates.
- **Registration values (revision 15).** The catalog registration key is a secret, so it can never go in such a file.
  The base URL could pass as a "safe endpoint placeholder" under the sentence above; it does not use that allowance.
  Both come from environment variables only and are never logged ("Closed Catalog Registration", AC-37). With neither
  set, the service makes no call and still starts.

## Startup Fail-Closed Requirements

Today (G-6): a production-like host with `Pvg:Runtime:OperationalRuntimeAuthorized=true` and no adapters starts,
`/health/ready` returns 200, and a list call with full headers returns HTTP 500 with an empty body (E3 B3). The
existing test treats the missing registrations as success.

Measurable acceptance (AC-8). Form decided by OD-PVG-5 (owner, 2026-10-21; recommended option adopted). Both parts
are binding:

1. **Production-like host:** the host refuses to start (exception during service registration or provider build,
   non-zero process exit) when any constructor dependency of `PvgIntakeDraftApplicationService` - field security,
   workflow gate, evidence link, permission gate, intake store - does not resolve; **and**
2. **Every environment:** `/health/ready` returns 503, naming only safe dependency codes, when a required port or the
   intake store is missing.

An empty-body 500 from a business endpoint stays unacceptable in every environment ("Audit / Workflow / Evidence /
Trace / Error Requirements").

Test rules:

- A test must fail when a required dependency is missing. The test
  `Production_like_authorized_startup_does_not_register_non_production_adapters` must be replaced or extended so that
  asserting the missing registrations is no longer counted as success.
- Sabotage evidence: removing one required registration turns a named test red.
- The two existing refusals (production-like without authorization; production-like with non-production adapters)
  keep their tests.
- The operational runtime flag is not approval: AC-10 (OD-PVG-6) must hold before any production-like start is
  treated as authorized.
- Revision 14 (DL-10): three more start refusals live in "Build/Test Persistence (Mongo Store)" - the Mongo store
  selected on a production-like host (`PVG_PERSISTENCE_BUILD_TEST_ONLY`, checked before every other refusal), an
  unknown store value (`PVG_PERSISTENCE_STORE_UNKNOWN`), and a selected Mongo store that cannot be reached or cannot run
  transactions (`PVG_PERSISTENCE_STORE_UNREACHABLE`, `PVG_PERSISTENCE_TRANSACTIONS_UNAVAILABLE`) - and `/health/ready`
  also returns 503 (`PVG_DEPENDENCY_INTAKE_STORE_UNREACHABLE`) when the selected Mongo store stops answering. Tests:
  AC-13 (c), AC-35 (d), (e). The AC-8 tests of this section stay as they are.

No degraded path may silently allow a regulated create, update, triage, or route mutation unless the owning authority
has approved that degraded path and the behavior is covered by tests.

## Tenant Isolation Rules

Applies to the build/test code now and to any later runtime.

- Tenant context must be server-resolved. **Historical G-2 source assessment:** the request-header authority and
  `X-Diten-Tenant-Context`/actor headers described under Build-Gate Gaps (Measured 2026-10-21), commit `ce3be60cf`,
  describe that earlier source, not a current implementation instruction or a pending reimplementation request.
  OD-PVG-2 was approved 2026-10-27 (`docs/records/decisions/2026-10/pvg-mod0230-od-pvg-2-onay-01.md`), with `tenant_id`
  fixed by `docs/records/decisions/2026-10/pvg-mod0230-od-pvg-2-onay-02.md` (ODPVG2-02).
- **Current source evidence, not a new runtime result:** PvgCaseIntakeRequestContext.From in
  `services/Diten.PvgService/src/Diten.PvgService.Api/PvgCaseIntakeTriageEndpoints.cs` (591–650) takes X-Tenant-Id,
  parses it as a Guid and requires equality with the verified principal's tenant_id claim. Mismatch fails closed;
  actor id/kind come from that principal (NameIdentifier/sub and actor_type), not retired X-Diten actor headers.
  Preserve this existing contract; the historical header-authority gap must not be reintroduced. This source note
  adds no endpoint, write path, permission, grant or operational authorization.
- Client payloads, query strings, route values, or headers must not supply authoritative `TenantId` or actor identity.
- Cross-tenant reads must return safe 404/empty/not-found style behavior with no existence leak (today: 409, G-8).
- Cross-tenant mutations must deny before mutation and must not disclose the target tenant, object existence, or raw
  request values.
- Tenant values must not appear in validation errors, regulated error payloads, logs, traces, metrics, audit metadata,
  or safe result shapes.

## PHI/PII And Regulated Safety Controls

- Raw patient identifiers, reporter identifiers, contact details, safety narratives, triage free text, source document
  content, and external reference values must not enter logs, traces, metrics, validation errors, regulated errors, or
  audit metadata.
- Allowed responses must use safe reason codes, metadata-only envelopes, redacted hashes, precision indicators,
  or controlled taxonomy codes where approved.
- Revision 16 exception (OD-PVG-16, owner 2026-11-19, `docs/records/decisions/2026-11/pvg-mod0230-g25-karar-01.md`): under
  the build/test gate only, the item response (`PvgCaseIntakeDraftResponse`) returns the 15 stored fields of "Edit Keeps
  Stored Data" rule 3, so the Edit form can prefill them. The bullet above and MOD-0019 masking of these fields remain
  mandatory conditions of the working live screen (OD-PVG-14) and of the operational runtime gate (DL-9); the exception
  ends when either opens. If OD-PVG-14 path (b) is chosen, the revision that writes it also writes a measurable
  acceptance criterion for the end of this exception (no unmasked field in the item response on that path).
- Missing FieldSecurity, ObservabilityErrorModel, AuditEvent redaction, or trace policy must block regulated mutation or
  use only an explicitly approved fail-closed/degraded behavior.

## Audit / Workflow / Evidence / Trace / Error Requirements

- Audit: create, update, triage, route, denial, and failure paths need owner-approved audit append behavior.
  An audit write failure must block the mutation (AUD-001 K2) or use only an owner-approved durable outbox written in
  the same unit of work. Today only an in-memory `PvgAuditIntent` exists (G-5); the write path is DL-5 (AC-11).
- Read audit: opening one safety case (`GetIntakeDraftByIdQuery`) is audited through the central path only (AUD-001
  §7; "Audited Events" read row, AC-18). Today no read is audited (G-5).
- Workflow: triage and route transitions must call the gate before commit. Missing queue, assignment, reason code,
  tenant/object mismatch, unavailable gate, or blocked transition must prevent mutation.
- Evidence: required evidence links and completeness rules must be owner-approved. Missing or unavailable EvidenceLink
  must block required lifecycle gates; no fake evidence pack or duplicated content is allowed.
- Trace: canonical IDs must be server-generated; external references are non-authoritative; missing/invalid correlation
  must block regulated mutation; duplicate or mismatch ambiguity must fail safely.
- Errors/observability: regulated errors, logs, traces, and metrics must carry only safe codes and safe metadata. Raw
  exception messages, stack traces, PHI/PII, tenant values, and free text must not be emitted. An empty-body 500 is
  not an acceptable error (G-6, G-8).

## Layout & Shell Contract

`shell: tenant`

MOD-0230 is a tenant/domain operational workflow surface, not a platform-admin configuration module.

- Razor layout: every `.cshtml` page explicitly sets `Layout = "_LayoutTenantShell";` (measured 2026-10-21 in
  `Index`, `Create`, `Edit`, `Details`).
- MVC route: `/Pharmacovigilance/CaseIntakeTriage`, served by `PharmacovigilanceCaseIntakeTriageController`
  (`[Route("Pharmacovigilance/CaseIntakeTriage")]`).
- View root: `frontend/Diten.Web/Views/Pharmacovigilance/CaseIntakeTriage/**`.
- Every controller action checks a key of the family chosen in OD-PVG-1 (target `pvg.case-intake-triage.*`; approved
  2026-10-27, applied in DL-7 after DL-6), in addition to `[Authorize]`, through the Diten.Web house pattern (Diten.Web
  has no `[HasPermission]` attribute): page actions through a controller-private `RequirePage(<key>)` (bare 403,
  re-executed to the shared `/Home/Status/403` page), JSON actions through a controller-private `RequireJson(<key>)`
  (403 with a message body), both deciding by `PermissionClaims.HasPermission(User, <key>)`, as in
  `frontend/Diten.Web/Controllers/CRM/AccountsController.cs` (revision 12). Today the controller carries `[Authorize]` only (G-4).
- UAS-001: a user without the read permission receives no page skeleton of this module (no DataTable, form, or filter
  markup) and is not redirected into the module; the shared unauthorized response applies.
- Frontend API profile: same-origin MVC proxy. Browser JavaScript calls the MVC proxy surface, never the Gateway
  directly and never a service port. The proxy calls the Gateway server-side with the session bearer token.

Frontend implementation is authorized for the build/test gate. It remains unauthorized for production until the
operational runtime gate opens.

## Backend File Convention

`service: Diten.PvgService` (port 5011 by OD-PVG-7 and the current `AGENTS.md` §3 table; see "Service Port And Appsettings Policy")

Boundary resolved by OD-7: dedicated `Diten.PvgService` with a hybrid partner-aware integration posture.

- Do not host MOD-0230 inside `Diten.Platform`, `Diten.AuthService`, `Diten.DevEnablementService`, or
  `Diten.EnterpriseStrategyService`.
- If a buy/partner PV safety system is selected, `Diten.PvgService` should act as the controlled wrapper /
  orchestration layer for Diten tenant UI, intake contract, audit, evidence, workflow, correlation, and adapter
  semantics. It must not become a direct frontend-to-partner bridge.
- Internal build scope is limited to the Diten-controlled contract, tenant UI boundary, workflow/audit/evidence
  integration, and adapter layer after approval; it must not become a full standalone PV safety platform under
  MOD-0230.

**Measured layout (G-11).** The code does not follow the Golden Reference CQRS shape:

```text
services/Diten.PvgService/src/
├── Diten.PvgService.Api/            Program.cs, PvgServiceApiHost.cs, PvgCaseIntakeTriageEndpoints.cs
├── Diten.PvgService.Application/RegPvBase/
│   ├── CreateIntakeDraftCommand.cs, UpdateIntakeDraftCommand.cs, TriageIntakeDraftCommand.cs, RouteIntakeDraftCommand.cs
│   ├── GetIntakeDraftListQuery.cs, GetIntakeDraftByIdQuery.cs
│   ├── PvgIntakeDraftApplicationService.cs   (one service; no *Handler classes; no MediatR)
│   ├── PvgIntakeDraftValidator.cs
│   └── IPvg*Port / IPvgPermissionGate / IPvgIntakeDraftStore and request/result records
├── Diten.PvgService.Domain/RegPvBase/        SafetyCaseIntake and field/status/outcome types
└── Diten.PvgService.Infrastructure/RegPvBase/ DenyAll* adapters, InMemoryPvgIntakeDraftRepository, PvgIntakeDraftIndexCatalog
```

The Golden Reference shape this pack originally prescribed:

```text
Features/CaseIntakeTriage/
├── Commands/
├── Queries/
├── Handlers/CommandHandlers/
├── Handlers/QueryHandlers/
├── Validators/
└── CaseIntakeTriageModels.cs
```

with commands `CreateCaseIntakeTriageCommand`, `UpdateCaseIntakeTriageCommand`, `TriageCaseIntakeTriageCommand`,
`RouteCaseIntakeTriageCommand`, queries `GetCaseIntakeTriageListQuery`, `GetCaseIntakeTriageByIdQuery`, handlers
`*Handler`, validators `*Validator`.

**Decision OD-PVG-4 (owner, 2026-10-21; recommended option adopted):** the measured `Application/RegPvBase/*`
application-service layout is a **documented deviation (technical debt) from the Golden Reference for slice 1**. The
four commands, the two queries, and the application service are not renamed; the Golden Reference shape above stays
recorded as the reference, not as a slice 1 requirement. Revisit when DL-5 lands. Reason: see "Open Decisions (Owner
Decision Pending)".

Rules that hold regardless of the deviation:

- **Out of slice 1:** archive, void, and any export command.
- Permanently forbidden: delete and bulk-delete commands, DELETE endpoints, and bulk-delete endpoints.
- No `CommandHandler`, `QueryHandler`, or `RequestHandler` suffix; no `CommandValidator` suffix.

## Frontend File Contract

`golden_reference: compact` · `data_mode: server` (OD-PVG-8, decided 2026-10-21; the table attribute
`data-dt-data-mode="server"` is DL-7 work)

Declaring `data_mode: server` and the table attribute does not make the list server-paged. Today `index.js`
`buildListUrl` sends `pageNumber=1` and `pageSize=100` on every request and the API returns no total counts, so records
beyond the first 100 are unreachable (G-16). The fix is measured by AC-20 (screen, DL-7) and AC-19 (API counts, DL-4).

The create/edit field count is 25 (revision 05; revision 04 recorded 32 and the pack before it 16, both including triage / route inputs; see "Entity Fields"), so MOD-0230 follows Golden Reference Compact:

- `frontend/Diten.Web/Controllers/PharmacovigilanceCaseIntakeTriageController.cs` (MVC proxy; 10 actions; revision 13:
  AC-32 adds one JSON action that serves the options of AC-34 under the read key).
- `Views/Pharmacovigilance/CaseIntakeTriage/Index.cshtml`, `Create.cshtml`, `Edit.cshtml`, `Details.cshtml`,
  `_Form.cshtml`, `_Filter.cshtml`, `_DataTable.cshtml`, `_IndexL10n.cshtml`, `CaseIntakeTriageIndex.cs`.
- `wwwroot/assets/js/Pharmacovigilance/CaseIntakeTriage/index.js`, `index.l10n.js`, `form.js`, `details.js`.
- `Resources/Views/Pharmacovigilance/CaseIntakeTriage/CaseIntakeTriageIndex.{en,tr,fr,es,zh,ar,ru}.resx` - tenant
  module, all seven languages.
- `Models/CaseIntakeTriage/**` form view model (missing today, G-14).
- `frontend/Diten.Web/tests/pvg-case-intake-triage-ui.test.js` (vitest).

Compact must not include Slim-only `_CreateEditOffcanvas.cshtml` or `_DetailsQuickView.cshtml`.

DataTable verifier (G-14): 18 gaps at `ce3be60cf`. Five are real gaps fixed in DL-7 (data mode, `_TableSkeleton`,
the `_Filter` and `_IndexL10n` partial includes, form view model). The other 13 concern bulk delete, export, import,
select-all, and their wiring (reload-with-toast, clear-selection), which this pack permanently excludes; by OD-PVG-10
(owner, 2026-10-21) they are recorded as this module's **known deviation** (list-screen touch protocol answered: no
silent fix and no silent skip). Since revision 13 the deviation is read by category, not by the count of 2026-10-21:
bulk delete, export (including the BL-452 server-export item the verifier adds in server mode), import, select-all,
clear-selection, and the wiring tied to them (AC-14; OD-PVG-10).

Frontend API calls use the same-origin MVC proxy profile. Direct browser-to-Gateway calls and direct service-port calls
are forbidden for this regulated tenant surface.

## Validation Rules

Recorded 2026-08-09 for slice 1 as the PVG package owner's rules for this module's own fields; binding on
implementation. `Pre-check` is server-side validation before persistence. `DB-level` records a planned Mongo
index/constraint decision. Since revision 14 (DEPO-03 S-6) `PvgIntakeDraftIndexCatalog` holds three index
definitions - tenant + draft id (unique); tenant + status + received; tenant + received descending + draft id - and
the DL-10 store creates exactly these under the build/test gate ("Build/Test Persistence (Mongo Store)"). The
`ReceivedAtUtc` row below is the third of them. Every other `DB-level` entry stays a plan; this revision adds none.

Order of checks (G-9): tenant / actor / correlation context and the permission check run **before** field validation,
so an unauthorized caller never receives validation reason codes. Today validation runs first.

**Route is intentionally unsatisfiable in slice 1.** Today (code at `8e13f3787`): `IPvgWorkflowTransitionGate`
defines one member, `EvaluateAsync`; `RouteDraftAsync` calls it for the route transition and passes `null` as the route
target queue (`PvgIntakeDraftApplicationService.cs` line 302); `DenyAllWorkflowTransitionGate.EvaluateAsync` returns
`WorkflowTransitionDenied` for every request, so Route never succeeds. Proposed, not in code: a route-target resolution
against the MOD-0023 queue registry - named `ResolveRouteTargetAsync` in
`docs/reference/architecture/pvg-reg-pv-base-port-contracts-v1.md` and WP-0230-01 (G-12) - whose shape (separate member
or part of `EvaluateAsync`) is set by `PVG-MOD0230-WorkflowTransitionGate-v1`. The queue registry belongs to MOD-0023
and does not exist. The `Route` command, endpoint, permission key, audit event, and fail-closed test are all built in
slice 1 and become functional only when a real MOD-0023 client replaces the deny adapter. Any implementation that makes
Route succeed by inventing a queue list must be rejected in review.

| Field | Required | Rule | DB-level | Pre-check | Sensitivity / fail-closed requirement |
|---|---|---|---|---|---|
| IntakeChannel | Yes | Controlled option set; no free text | Planned index `(TenantId, IntakeChannel)` | Value must exist in the PVG lookup; unknown value rejected 400 | unknown channel fails closed for routing decisions |
| SourceType | Yes | Controlled option set; no free text | Planned index `(TenantId, SourceType)` | Value must exist in the PVG lookup; unknown value rejected 400 | unknown source fails closed for routing decisions |
| SourceReference | No | Max 128 chars; trimmed; non-authoritative external ID | Planned non-unique index `(TenantId, SourceType, SourceReference)` | Duplicate `(SourceType, SourceReference)` in the same tenant returns 409 with a duplicate-candidate reason code; never a silent overwrite | confidential; never authoritative, never a primary key, never raw in logs/audit |
| ReceivedAtUtc | Yes | UTC instant; rejected if later than server time + 5 min skew or earlier than 1900-01-01 | Index `(TenantId, ReceivedAtUtc desc, IntakeDraftId)` in `PvgIntakeDraftIndexCatalog` (`ix_pvg_case_intake_drafts_tenant_received`; revision 14, DEPO-03 S-6), created by the DL-10 store | Server re-normalizes to UTC; a client-supplied offset is converted, never trusted as-is | regulated-safety; server-side UTC normalization is mandatory |
| ReporterType | Yes | Controlled option set | Planned index `(TenantId, ReporterType)` | Value must exist in the PVG lookup | public-metadata |
| ReporterContactSummary | No | Max 256 chars; summary only - no full address, no national ID, no account number | Not indexed | Minimum-necessary check: rejected if it exceeds 256 chars | PII; deny/mask/omit when field policy is unavailable |
| PatientSubjectCode | No | Max 64 chars; pseudonymous code only; no whitespace; must not contain the at-sign character or more than 2 consecutive digit groups resembling a national identifier | Not indexed | Rejected if it fails the pseudonymity pattern | PHI; never returned or audited raw without an approved policy |
| EventOnsetDate | No | Date-only; not in the future; not before 1900-01-01; must be on or before `ReceivedAtUtc` date | Not indexed | Cross-field check against `ReceivedAtUtc` | PHI; mask/omit by actor policy |
| AdverseEventNarrative | Yes | Max 8000 chars; required non-empty after trim | Not indexed; **excluded from any text index** | Length and non-empty check | PHI; raw free text prohibited in logs/traces/metrics/audit payloads and error responses |
| ~~SuspectProductText~~ | - | Replaced by `ProductLines` (revision 04, AL-1); its 512-character limit carries over to `ProductNameAsReported` | - | - | - |
| ProductLines | No at Create; at Triage a `Valid` result needs at least one line with role `Suspect` | 0 ... 20 lines (EK-5) | Not indexed | Line count check; triage cross-check with `ValiditySuspectProduct` / `ValidityResult` | regulated-safety |
| ProductLines[].ProductRole | Yes on every line | Controlled option set `Suspect`, `Concomitant` | Not indexed | Value must exist in the PVG lookup; unknown value rejected 400 | regulated-safety |
| ProductLines[].ProductNameAsReported | Yes on every line | Max 512 chars (carried from `SuspectProductText`); required non-empty after trim; kept even when `GlobalProductId` is set | Not indexed; **excluded from any text index** | Length and non-empty check | regulated-safety; free text never in logs/traces/metrics/audit payloads/error responses |
| ProductLines[].GlobalProductId | No | MOD-0290 Global Product id; optional | Not indexed | **Before the MOD-0290 read contract: a non-empty value is rejected (fail closed).** After it: the id must resolve in MOD-0290 for the tenant, otherwise rejected with a safe reason code | regulated-safety; no copy of MDM data beyond the id |
| ProductLines[].PresentationGskuId | No | Allowed only when `GlobalProductId` is set on the same line | Not indexed | Same fail-closed rule as `GlobalProductId`; after the contract: the GSKU must belong to that product | regulated-safety |
| ProductLines[].LotNumber | No | Max 64 chars (EK-5); trimmed | Not indexed | Length check | regulated-safety; never in audit payloads |
| AwarenessAtUtc | Yes at Create (EK-2) | UTC instant; default value `ReceivedAtUtc`, an earlier moment may be chosen; `AwarenessAtUtc` <= `ReceivedAtUtc`; same bounds as `ReceivedAtUtc` (not later than server time + 5 min skew, not before 1900-01-01) | Not indexed (planned index decision deferred to MOD-0233 reporting needs) | Server re-normalizes to UTC; awareness later than received rejected 400 with its own reason code; trust policy for the timestamp waits for QPPV (QPPV-02) | regulated-safety; server-side UTC normalization is mandatory |
| CompanyRecipientPersonId | Yes at Create from the MOD-0288 read contract on | MOD-0288 person id. Default on a case opened by hand: the MOD-0288 person of the PV user who opens it; changeable | Not indexed | **Before the MOD-0288 read contract: a supplied value is rejected, the field is not required.** After it: the id must resolve in MOD-0288 for the tenant; no person linked to the user -> no default, the user selects | confidential |
| EventCountry | Yes at Create | One code from the approved country list, or the PVG value "unknown" (AL-3) | Not indexed | **Exactly the `EventCountry` columns of the "Country rule table" ("Entity Fields")**: null rejected in every list state; "unknown" accepted in every list state; a list code rejected while the list is absent (EK-1), accepted only if in the list once it is present, rejected with a safe reason code while the list read is interrupted (these list-code rules apply to a new or changed code). A stored "unknown" or a stored list code received unchanged on update is kept in every list state (KR-1 b). No hardcoded country list in code or UI (AC-25, AC-26) | regulated-safety |
| ReportType | Yes at Create | Controlled option set `Spontaneous`, `Study`, `Literature`, `Solicited`, `Other` (values wait for QPPV) | Planned index `(TenantId, ReportType)` | Value must exist in the PVG lookup; unknown value rejected 400 | regulated-safety |
| ValidityReporterIdentifiable, ValidityPatientIdentifiable, ValiditySuspectProduct, ValidityAdverseEvent | Yes at Triage, absent at Create (after QPPV confirms AL-5) | Boolean each. `ValiditySuspectProduct = true` requires at least one product line with role `Suspect`; `ValidityReporterIdentifiable = true` requires a linked reporter or at least one reporter identifier; `ReporterCountry` null or "unknown" is **not** an identifier (revision 05, "Reporter identifiers"): an unlinked reporter whose only value is `ReporterCountry` = "unknown" cannot be declared identifiable (true rejected; false gives `InvalidFollowUpRequired`, AC-28) | Not indexed | Cross-field checks; a value at Create is rejected | regulated-safety |
| ValidityResult, ValidityMissingCriteria | System, set at Triage | `Valid` when all four criteria hold, otherwise `InvalidFollowUpRequired` with the missing criteria codes; a client-supplied value is rejected | Planned index `(TenantId, ValidityResult)` | Derived on the server only | regulated-safety; an invalid record is never deleted (no delete surface exists) |
| ReporterSelectionDirectory + ReporterSelectionId (request pair) | No - both or neither | `ReporterSelectionDirectory` in `Crm` / `PersonDirectory`; `ReporterSelectionId` = an id in that directory ("Reporter selection contract", "Entity Fields") | Not stored as such | Exactly one of the two -> 400; other directory value -> 400. **While the owner read contract of the named directory (MOD-0150 for `Crm`, MOD-0288 for `PersonDirectory`) is absent: rejected (fail closed).** After it: resolved in the named directory only, tenant-scoped; never tried in the other directory (a CRM id sent with `PersonDirectory` is rejected); not found or another tenant's id -> 404 with a safe reason code and no record data (OD-PVG-3), the two cases indistinguishable. Update: an unchanged pair keeps link and snapshot without a new read; a missing pair without `RemoveReporterLink` on a linked record -> 400 (permanent rule, KR-2) | PII (`ReporterSelectionId`); never in logs/traces/metrics/audit payloads |
| RemoveReporterLink (request marker, Update only) | No | Boolean; `true` removes an existing reporter link (KR-2) | Not stored | `true` together with either field of the selection pair -> 400; `true` on Create or on a record without a link -> 400; on a linked record: server writes `ReporterSource = Manual`, clears `ReporterSourceId`, keeps the snapshot values as typed values, sets `ReporterCrmSearchState = ClosedByUserUnlink`, and runs no CRM search in that save (KR-4 a); audit payload names the changed fields only | public-metadata |
| ReporterCrmSearchState | System; always set | `Pending` / `Searched` / `ClosedByUserUnlink` (revision 06, KR-4) | Not indexed | **Response only: a request that carries it is rejected 400** (AC-31). Server transitions only: `Pending` at Create; `Pending` -> `Searched` in the trigger save of KR-5 (revision 07: the first save with state `Pending` before it, `ReporterSource = Manual` and `ReporterNameOrInitials` non-empty after trimming after it, the MOD-0150 read contract present, and no `RemoveReporterLink = true`), which makes exactly one CRM search call; any state -> `ClosedByUserUnlink` in a save with `RemoveReporterLink = true`; no transition back to `Pending`. No CRM search call in any other save | public-metadata; audit by field name only |
| ReporterSource | System; always set | `Crm` / `PersonDirectory` / `Manual`, written by the server from the resolved selection (or the one-time CRM search, only while `ReporterCrmSearchState = Pending`); `Manual` when no selection or after `RemoveReporterLink` | Not indexed | **Response only: a request that carries it is rejected 400** (AC-31) | public-metadata |
| ReporterSourceId | System; set with `Crm` / `PersonDirectory`, empty with `Manual` | The resolved CRM contact id or MOD-0288 person id, copied by the server | Not indexed | **Response only: a request that carries it is rejected 400** (AC-31). Reporter = company recipient only with the consumer / employee reporter type (AC-24) | PII; reporter identifier - never in logs/traces/metrics/audit payloads |
| ReporterNameOrInitials | No at Create | Max 128 chars (EK-5); trimmed | Not indexed | Length check; copied from the source on a link | PII; deny/mask/omit when field policy is unavailable |
| ReporterProfession | No | Max 128 chars (EK-5); trimmed | Not indexed | Length check; copied from the source on a link | PII; deny/mask/omit when field policy is unavailable |
| ReporterCountry | No | Same list as `EventCountry`. **Exactly the `ReporterCountry` columns of the "Country rule table" ("Entity Fields")**: null accepted in every list state; "unknown" accepted in every list state (EK-1, KR-1 a); a new or changed list code rejected while the list is absent, accepted only if in the list once present, rejected with a safe reason code while the list read is interrupted. A stored "unknown" or a stored list code received unchanged on update is kept in every list state, also while the list read is interrupted and after the code has left the list (KR-1 b; AC-26). A country copied from a linked source is written only if it fits these rules at copy time, otherwise left null without rejecting the case (KR-3; AC-30). Null and "unknown" are not reporter identifiers (AC-28) | Not indexed | Country rule table | PII (snapshot) |
| Seriousness | Yes | Controlled option set | Planned index `(TenantId, Seriousness)` | Value must exist in the PVG lookup | regulated-safety |
| IntakePriority | Yes | Controlled option set; SLA linkage deferred to MOD-0023 | Planned index `(TenantId, IntakePriority)` | Value must exist in the PVG lookup; no SLA is computed in slice 1 | regulated-safety |
| TriageOutcome | Yes at Triage, absent at Create | Controlled option set: `Triaged`, `Rejected`, `Duplicate` | Planned index `(TenantId, TriageOutcome)` | Transition must return `Allowed` from `IPvgWorkflowTransitionGate.EvaluateAsync` **before** commit (today the deny-all gate denies every triage) | invalid or unapproved transition fails closed |
| TriageReason | Required when `TriageOutcome` is `Rejected` or `Duplicate`, otherwise optional | Max 1000 chars; a taxonomy reason code is mandatory, free text is supplementary only | Not indexed | Reason code must exist in the taxonomy; free text alone is rejected | PHI; raw reason text prohibited in logs/traces/metrics/audit payloads |
| RouteTargetQueue | Yes at Route | Today: the value is not passed to the gate (`null`, line 302) and `DenyAllWorkflowTransitionGate.EvaluateAsync` denies every route. Proposed, not in code: the value is resolved against the MOD-0023 queue registry through the route-target resolution described above | Not indexed | **Denied for every request in slice 1** - the queue registry is MOD-0023's and does not exist | confidential; visibility must be permission-filtered; no hardcoded queue list is permitted |
| EvidenceLinkReferences | No | Max 20 references; each is an object reference only, never document content | Not indexed | Today: `DenyAllEvidenceLinkPort.EvaluateAsync` returns `EvidenceLinkDenied` and records nothing, so a create or update that carries references, and every triage and route, is blocked. Proposed, not in code: requirements recorded as `Pending`, only if the MOD-0031 owner approves a durable pending-evidence state. Completeness never returns `Allowed` in slice 1 | confidential; no fake evidence pack when the evidence service is unavailable |

Update concurrency (G-15): an update, triage, or route based on a stale read must return 409 with no silent
overwrite. On 2026-10-22 no record version existed in any layer. Measured 2026-10-29: the store contract carries it -
`IPvgIntakeDraftStore.ReplaceAsync` takes `expectedVersion` and returns `PvgIntakeDraftReplaceResult` (`Replaced`,
`NotFound`, `VersionConflict`), `PvgPersistedIntakeDraft` carries `Version`, and the in-memory store compares it.
Since revision 14 the DL-10 Mongo store keeps the same versioning contract: the version is a stored field, a replace is one
conditional write filtered by tenant, draft id, not-deleted, and expected version that sets the next version, and a
write that matches nothing is reported as `NotFound` or `VersionConflict` without a second write (AC-35). Required
shape and ownership:

| Layer | Required change | Slice | Prerequisite |
|---|---|---|---|
| Store contract (`IPvgIntakeDraftStore.cs`, `InMemoryPvgIntakeDraftRepository.cs`) | Each stored draft carries a version; `ReplaceAsync` takes the expected version and returns a result that separates not-found from version conflict (not a `bool`) | DL-2 | none |
| Application (`PvgIntakeDraftApplicationService.cs` `ReplaceAsync` call sites at lines 157, 239, 321; command, request, and result types; `PvgApplicationReasonCodes.cs`) | Update, triage, and route commands carry the expected version; a conflict maps to its own reason code, never to `IntakeDraftNotFound`; read results return the current version | DL-2 | none |
| API (`PvgCaseIntakeTriageEndpoints.cs` request and response records) | PUT, `/triage`, and `/route` bodies carry the expected version; item and list responses return it; a conflict is HTTP 409 | DL-4 | DL-2 (AC-12) |
| MVC proxy and JS (`PharmacovigilanceCaseIntakeTriageController.cs` form inputs, `form.js`, `details.js`, Edit / Details views) | The version read with the record is sent back on save, triage, and route; a conflict shows the controlled-failure alert, not success | DL-7 | DL-4 (AC-19) |

Acceptance: AC-12 (DL-2), AC-19 (DL-4), AC-20 (DL-7).

### Option-Set Ownership

Option-set ownership recorded for draft planning for future validation and UI contracts:

| Option set | Owner / source | Ownership type |
|---|---|---|
| IntakeChannel | PVG-controlled lookup | Static controlled PVG lookup |
| SourceType | PVG-controlled lookup, partner/source-system extensible | Static controlled PVG lookup with controlled extensions |
| ReporterType | PVG-controlled lookup | Static controlled PVG lookup |
| Seriousness | PVG/compliance-controlled lookup | Static controlled PVG lookup |
| IntakePriority | PVG lookup plus workflow/SLA policy owner | Workflow/reference-owned |
| TriageOutcome | MOD-0023 Workflow/Inbox transition contract plus PVG state model | Workflow-owned |
| RouteTargetQueue | MOD-0023 Workflow/Inbox queue registry, possibly backed by reference service | Workflow/reference-owned |
| ReportType (revision 04, AL-4) | PVG-controlled lookup; values confirmed by QPPV | Static controlled PVG lookup (values pending QPPV) |
| ProductRole (revision 04, AL-1) | PVG-controlled lookup (`Suspect`, `Concomitant`) | Static controlled PVG lookup |
| ReporterSource (revision 04, AL-6) | PVG system values (`Crm`, `PersonDirectory`, `Manual`); not user-editable | PVG-owned system enumeration |
| ValidityResult and missing-criteria codes (revision 04, AL-5) | PVG state model; criteria confirmed by QPPV | PVG-owned, derived (pending QPPV) |
| EventCountry, ReporterCountry (revision 04, AL-3, AL-6) | Platform reference data country list (source open, "Required Interface Contracts"); "unknown" is a PVG value | Reference-owned, read-only |
| GlobalProductId, PresentationGskuId (revision 04, AL-1) | MOD-0290 Product / Item / SKU Master | MDM-owned reference, read-only |
| ReporterSourceId (revision 04, AL-6) | MOD-0150 CRM contact or MOD-0288 person; set by the server from the reporter selection pair (revision 05) | CRM- / directory-owned reference, read-only |
| CompanyRecipientPersonId (revision 04, AL-2) | MOD-0288 person directory | Directory-owned reference, read-only |

Static controlled PVG lookups may be planned as PVG-owned reference data only after the approved reference-data
publication path is selected. Workflow/reference-owned option sets must fail closed when the owning contract is
unavailable; no hardcoded UI fallback is allowed.

Revision 13 (SECENEK-01 S-1, S-2; DALGA2-01 K1): `PvgIntakeOptionSets`
(`services/Diten.PvgService/src/Diten.PvgService.Domain/RegPvBase/PvgIntakeOptionSets.cs`) stays the single place of the
ReportType and ProductRole codes and of the PVG "unknown" country value; measured 2026-10-28, no other file under
`services/Diten.PvgService/src` holds one of these codes as a string literal. The screen reads them only through the
read-only endpoint `GET /api/v1/pv-case-intake-triage/options` (AC-34) via the same-origin MVC proxy (AC-32); views and
JS hold no code list; the displayed name is the page resx value for the code, or the code itself when no value exists.
When the reference-data publication path is selected, the set moves there (K1) and the endpoint's source moves with it.
The endpoint serves no other option set (`ReporterSelectionDirectories`, IntakeChannel, SourceType, ReporterType,
Seriousness, IntakePriority, TriageOutcome, RouteTargetQueue are not part of it).

Every field included in the final create/edit/list/detail/export surface must have at least one matching test
expectation proving unauthorized, cross-tenant, missing-policy, and masking-denied behavior.

## Failure Path to Verify

Each path lists the required behaviour and, where measured, today's behaviour (E3, 2026-10-20). Status codes follow
OD-PVG-3 (PVG side decided 2026-10-21; awaiting MOD-0041 / Ops approval of the regulated error envelope - not applied
until then).

- **Missing required intake field**
  - Expected: 400 validation response; no intake record created. Today: 400 - but returned before the permission
    check (G-9).
- **Duplicate or conflicting intake identifier**
  - Expected: 409 or approved duplicate-handling response; no silent overwrite.
- **Concurrent update on a stale version**
  - Expected: 409 with a version-conflict reason code distinct from not-found; no silent overwrite. Today: last write
    wins; no version exists in any layer (G-15; AC-12, AC-19, AC-20).
- **Update of a triaged or routed draft** (revision 16, DL-12)
  - Expected: 409 with `PVG_INTAKE_DRAFT_NOT_EDITABLE` (OD-PVG-15); record and version unchanged; `TriageOutcome`, `TriageReason`, and
    `RouteTargetQueue` never erased (AC-40). Today (read at `36d10126a`): the update succeeds, sets the status back to
    `IntakeUpdated`, and erases the three fields (G-25).
- **Unauthorized actor / missing or invalid token**
  - Expected: 401 for missing or invalid token, 403 for missing permission; no data leakage. Today: no token
    validation; 409 `PVG_PERMISSION_DENIED` from the deny-all gate (G-1, G-8).
- **Client-supplied tenant or actor header**
  - Expected: `X-Diten-Tenant-Context` / `X-Diten-Actor-*` sent by a caller have no effect; tenant and actor come from
    validated server context. Today: they are authoritative (G-2).
- **Missing tenant context**
  - Expected: 400 per `multi-tenancy.md`. Today: 409 `PVG_TENANT_CONTEXT_REQUIRED`.
- **Cross-tenant access / unknown id**
  - Expected: 404 with no record data. Today: 409 (`IntakeDraftNotFound` returned as `Blocked`).
- **Unmasked sensitive field**
  - Expected: request/response blocked or masked according to MOD-0019 contract.
- **Missing MOD-0019 policy for a sensitive field**
  - Expected: field omitted/masked or operation denied according to the field matrix; no permissive fallback.
- **Unauthorized field-level read**
  - Expected: non-sensitive envelope may return only if approved; restricted field is masked/omitted or request is denied.
- **Sensitive input appears in audit/log/trace**
  - Expected: test fails; raw PHI/PII/free text must not be persisted to audit payloads, logs, traces, metrics, or error details.
- **Evidence-link unavailable**
  - Expected: fail-closed or explicitly degraded behavior; no fake evidence pack.
- **Workflow/Inbox unavailable**
  - Expected: triage/routing transition blocked; no untraceable routing.
- **Product, person, or country read unavailable, or an id that cannot be verified (revision 04)**
  - Expected: the request carrying that id or code is rejected with a safe reason code and no field value; text-only
    product lines, a manual reporter, and the "unknown" country stay possible; no invented or hardcoded list. Exceptions
    (`pvg-mod0230-intake-fields-03.md`): a stored country code received unchanged on update is kept (KR-1 b); a country
    copied from a linked source that cannot be verified at copy time is left null and the case is not rejected (KR-3).
    Today: no such field and no read exist (G-17 ... G-22).
- **Reporter selection incomplete, in the wrong directory, unknown, or of another tenant (revision 05)**
  - Expected ("Reporter selection contract"): only one of `ReporterSelectionDirectory` / `ReporterSelectionId`, or a
    request carrying `ReporterSource` / `ReporterSourceId` -> 400 with a reason code and no field value; an id that
    does not exist in the named directory for the tenant, an id of the other directory, or an id of another tenant ->
    404 with a safe reason code and no record data, the cases indistinguishable (OD-PVG-3); directory read unavailable
    -> rejected as in the path above; nothing is linked in any of these cases. Today: no selection field exists (G-21).
- **Reporter link dropped or removed wrongly (KR-2)**
  - Expected ("Reporter selection contract"): an update of a linked record without the selection pair and without
    `RemoveReporterLink` -> 400, the link unchanged (no silent unlink); `RemoveReporterLink = true` together with
    either field of the selection pair -> 400; `RemoveReporterLink = true` on Create or on a record without a link ->
    400; no record changed in any of these cases. Today: no link and no marker exist (G-21).
- **Removed link restored by the one-time CRM search (revision 06, KR-4)**
  - Expected: never. In the save with `RemoveReporterLink = true` no CRM search runs (KR-4 a); on a record with
    `ReporterCrmSearchState = ClosedByUserUnlink` no later save runs it (KR-4 b); only the user's selection pair links
    again. A request that carries `ReporterCrmSearchState` -> 400. Today: no search, no link, and no state exist (G-21,
    G-22).
- **CRM unreadable during the one-time search (revision 07, KR-5)**
  - Expected: the save succeeds; nothing is linked; `ReporterCrmSearchState` stays `Pending`; the search is tried
    again in the next save that meets the trigger conditions; the outage is logged with a safe reason code and no
    reporter id, name, or other field value. This differs from the "read unavailable" path above: there the request
    carries an id that cannot be verified and is rejected; here the request carries no CRM id (AC-30). Today: no
    search exists (G-22).
- **Awareness later than received (revision 04)**
  - Expected: 400 with its own reason code; no record created or changed.
- **Audit write fails**
  - Expected: regulated mutation not committed; result not `Succeeded`; store unchanged (AUD-001 K2). Today: no audit
    write exists (G-5).
- **Read audit for a single-record open cannot be written**
  - Expected: the behaviour fixed by the MOD-0021 contract `PVG-MOD0230-AuditEvent-v1` (OD-PVG-9; AC-18). AUD-001 §7
    requires the read audit but does not state this behaviour; this pack does not invent one. Today: no read audit
    exists (G-5).
- **Required dependency missing at startup**
  - Expected (OD-PVG-5, decided 2026-10-21): a production-like host refuses to start; in every environment readiness
    returns 503 with safe dependency codes; no business endpoint returns an empty-body 500.
    Today: ready 200 and HTTP 500 with empty body (G-6).
- **Correlation/trace context missing**
  - Expected: regulated request blocked with a safe reason code; no untraceable regulated state change. Today: blocked
    with `PVG_CORRELATION_CONTEXT_REQUIRED` / `PVG_CORRELATION_CONTEXT_INVALID` (409).
- **Delete/archive/export attempted**
  - Expected: operation absent. Today: reserved segments return 404; `DELETE` returns 405 (direct) / 404 (Gateway).

## Authorization Convention

**Historical G-3/G-4 assessment:** the former pvg.mod0230.intake.* family, header-supplied context and MVC-only
Authorize observation belong to Build-Gate Gaps (Measured 2026-10-21), source commit ce3be60cf. They are historical
provenance, not today's implementation contract; do not restore those earlier gaps or treat their correction as
unimplemented work. The single canonical key family remains **OD-PVG-1**, selected 2026-10-21 on the PVG side and
approved 2026-10-27 by the owner as MOD-0018 / Auth owner
(`docs/records/decisions/2026-10/pvg-mod0230-od-pvg-1-izin-01.md`). Catalog/grant follow the catalog→Auth sync path;
pvg.* is listed in PKS-001 §4. **Current source evidence:**
`services/Diten.PvgService/src/Diten.PvgService.Application/RegPvBase/PvgIntakeDraftApplicationService.cs` (7–11)
contains the canonical pvg.case-intake-triage.{read,create,update,triage,route} constants; the MVC controller's current
constants and action checks use the same family. This is a source comparison, not a new grant or runtime PASS.
Catalog, seed, and grant ownership stay with MOD-0018 / AuthService; MOD-0230 only defines and consumes keys, and since
revision 15 declares them in its manifest ("Closed Catalog Registration").

Policy and enforcement (PKS-001 format, tenant shell):

- MVC controller: current source has `[Authorize]` AND key checks on all **11 actions**: Index/Create/Edit/Details
  use RequirePage (4); List/Options/Detail/CreateDraft/UpdateDraft/TriageDraft/RouteDraft use RequireJson (7).
  `frontend/Diten.Web/Controllers/PharmacovigilanceCaseIntakeTriageController.cs` (58–182, helpers 193–200) shows
  both helpers enforce `PermissionClaims.HasPermission(User, <key>)` with the canonical keys. The old 10-action/
  Authorize-only statement was the historical G-4 assessment, not an instruction to weaken the existing gates.
- Service: retain the existing permission-before-business-validation/port/store contract using validated actor and
  tenant context (OD-PVG-2). Current source uses the canonical constants above and the verified context described in
  Tenant Isolation Rules; the old header-supplied-context observation is historical. Deny-by-default prerequisites,
  Auth ownership and independent test/runtime acceptance gates remain; no new permission implementation is requested.
- UAS-001: no page skeleton for a user without the read key.
- Actor types: tenant_user (UI), system integration actor (approved intake contract only); platform_admin has no
  special access to PHI fields without MOD-0019 policy.

Permission keys - **canonical family** (OD-PVG-1 approved 2026-10-27; current source consumes the five slice-1 keys, with archive/export still out of slice):

```text
pvg.case-intake-triage.read
pvg.case-intake-triage.create
pvg.case-intake-triage.update
pvg.case-intake-triage.triage
pvg.case-intake-triage.route
pvg.case-intake-triage.archive   (out of slice 1)
pvg.case-intake-triage.export    (out of slice 1)
```

`triage` and `route` are PKS-001 Tier-3 domain actions registered by this pack. The `pvg.*` namespace is listed in
PKS-001 §4 since 2026-10-27 (OD-PVG-1 record; the owner gave the PKS-001 change as MOD-0018 / Auth owner).

Explicitly excluded permission keys:

```text
pvg.case-intake-triage.delete
pvg.case-intake-triage.bulk-delete
```

Initial role / permission matrix - **proposal** (not approved; MOD-0018 owner approval required):

| Role | read | create | update | triage | route | archive | export |
|---|---:|---:|---:|---:|---:|---:|---:|
| PVG Intake Agent | Assigned / own queue | Yes | Pre-triage only | No | No | No | No |
| PVG Triage Lead | Yes | Yes | Yes | Yes | Yes | Only after retention/legal-hold approval | No |
| PVG Safety Manager | Yes | Yes | Yes | Yes | Yes | Only after retention/legal-hold approval | Masked export only |
| PVG Compliance Auditor | Read-only | No | No | No | No | No | Masked export only |
| PVG System Integration | Approved intake contract only (none exists; see REQ-PVG-CRM-01 below) | Yes | No | No | No | No | No |

PVG System Integration: no system-to-system intake contract is written. The CRM visit-report adverse-event request
`execution/domains/pharmacovigilance/work-packs/REQ-PVG-CRM-01-visit-report-adverse-event-msl.md` (2026-10-21, open,
deferred) asks for one; this pack only references it and defines no contract. Since revision 04 the fields such a
contract would fill exist in "Entity Fields" (AL-6 path 1: awareness moment, company recipient, CRM reporter link,
Global Product id); the contract itself stays deferred and needs operational runtime approval.

Revision 04 adds no permission key: the new fields are read and written under the existing `read`, `create`,
`update`, and `triage` keys. Reading MOD-0290, MOD-0150, and MOD-0288 data needs those owners' read authorization,
which their contracts settle ("Required Interface Contracts"); this pack grants nothing in their namespaces.

Revision 13 adds no permission key either (SECENEK-01 S-1, S-2): the service endpoint
`GET /api/v1/pv-case-intake-triage/options` requires the validated JWT and the tenant context check of DL4B (AC-5) and
calls no permission gate, because it returns no tenant data and no record (AC-34); the MVC proxy action that serves the
options to the screen checks the existing key `pvg.case-intake-triage.read` through `RequireJson` before any Gateway call
(AC-32).

Open authorization decisions:

- Key family: OD-PVG-1 - approved 2026-10-27 (`pvg.case-intake-triage.*`); implementation pending in DL-6 / DL-7.
- Final actor role names and actor type mapping require MOD-0018 / AuthService approval; catalog and grant follow the
  catalog→Auth sync path with no separate seed (OD-PVG-1, 2026-10-27).
- Archive permission is unusable until retention/legal-hold policy is approved.
- PHI/PII field-level authorization must align with MOD-0019 before runtime.
- Export is masked-only unless a later field policy approval explicitly permits more.

No permission seed is authorized by this pack. Revision 15: the five keys reach AuthService only through the
catalog→Auth sync (OD-PVG-1 item 3; "Closed Catalog Registration"), which is not a seed. No code of this module writes a
permission or a role grant. A person may grant a key to a role on the existing role screen in dev, for the AC-38
measurement.

## Audited Events

Rule: `.antigravity/rules/audit-trail-standard.md` (AUD-001). Ledger: `tests/architecture/audit-ledger/Diten.PvgService.md`
records **no audit trace** in PvgService and lists all four commands below as known debt. PvgService is one of the
services without a trace; AUD-001 §5 K4 blocks new write commands there until the shared forwarder package exists.
These four commands predate that rule (commit `0860632f1`, 2026-08-16); this pack adds no write command.

All four are **K2 class** (GxP regulated safety record, PHI-bearing): if the audit record cannot be written, the
command must fail (AUD-001 §4.3). No fail-closed path exists today. Mutations cannot succeed outside tests only because
the deny-all permission gate denies every call; any change that lets a MOD-0230 mutation succeed before DL-5 lands
breaks K2. Path: **OD-PVG-9** - PVG side decided 2026-10-21 (owner): wait for the K4 shared forwarder (path `b`)
and the MOD-0021 owner contract, keep the deny-all permission gate until then; not actionable until both exist.
Revision 15 adds no write command and no read of a safety record: the registration push writes no PVG record, and Platform
audits it (`RegisterModuleManifestCommandHandler`, actor `module-manifest-push`). A person's role grant is audited by
AuthService (`AssignPermissionCommandHandler`, `RoleAuditEvents.PermissionGranted`).
Event names below are proposals.

| Command | Event name (proposal) | Object (type) | Path | Before/after or changed fields | Exception class + reason |
|---|---|---|---|---|---|
| `CreateIntakeDraftCommand` | `pvg.case-intake.created` | SafetyCaseIntake | none today - dependency: K4 forwarder (path `b`) + MOD-0021 contract | After: status, IntakeChannel, SourceType, ReporterType, Seriousness, IntakePriority (taxonomy codes only); since revision 04 also ReportType, EventCountry code, ReporterSource, CompanyRecipientPersonId, and per product line ProductRole, GlobalProductId, PresentationGskuId (codes and ids only); since revision 06 `ReporterCrmSearchState` by field name only (KR-4) | - (K2 class) |
| `UpdateIntakeDraftCommand` | `pvg.case-intake.updated` | SafetyCaseIntake | none today - same dependency | Before/after of changed taxonomy-coded fields and of the revision 04 codes and ids listed for create; for any other changed field (for example `AwarenessAtUtc`, `LotNumber`, `ProductNameAsReported`, the reporter snapshot, a reporter link made by the one-time CRM search) the field name only; a link removal with `RemoveReporterLink` (KR-2, `pvg-mod0230-intake-fields-03.md`) is recorded by field names only (`ReporterSource`, `ReporterSourceId`, and since revision 06 `ReporterCrmSearchState`), no values; any other change of `ReporterCrmSearchState` (KR-4, `pvg-mod0230-intake-fields-04.md`) is recorded by field name only | - (K2 class) |
| `TriageIntakeDraftCommand` | `pvg.case-intake.triaged` | SafetyCaseIntake | none today - same dependency | Before/after: status, TriageOutcome, triage reason code; since revision 04 also the four validity criteria, ValidityResult, and the missing-criteria codes | - (K2 class) |
| `RouteIntakeDraftCommand` | `pvg.case-intake.routed` | SafetyCaseIntake | none today - same dependency | Before/after: status, route target queue code | - (K2 class) |
| `GetIntakeDraftByIdQuery` (**read**; `GetDraftByIdAsync`) | `pvg.case-intake.viewed` | SafetyCaseIntake | none today - dependency: the same K4 forwarder (path `b`) + MOD-0021 contract (OD-PVG-9); central path `a` / `b` only, path `c` (equivalent trail) is not allowed for reads (AUD-001 §7) | Read: object type and id, actor, server-resolved tenant, correlation id, UTC time, outcome; no field value | - (AUD-001 §7: a patient-safety record - a pharmacovigilance case - opened singly) |

**Read row (added 2026-10-22, independent review 02 F-1).** AUD-001 §7 audits no read by default, except three
classes; one of them is a pharmacovigilance case opened singly. `GetIntakeDraftByIdQuery` is that open (today it
returns the draft id and status only; the class does not depend on how many fields the detail returns). The read row
adds no write command, so AUD-001 §5 K4 is not breached by it; it shares the write rows' dependency and is not
actionable until OD-PVG-9's two dependencies exist - no separate decision is opened for it. Not audited:
`GetIntakeDraftListQuery` (`ListDraftsAsync`) - a list page is not a single-record open, and it is not a bulk export of
personal data (export is out of slice 1), so none of the three §7 classes applies.

- Today: `GetDraftByIdAsync` (`PvgIntakeDraftApplicationService.cs` line 337) writes no audit record. The deny-all
  permission gate stops every read outside tests; that is the absence of reads, not a read audit, and it does not stand
  in for one. Any change that lets a single-record open succeed outside tests before AC-18 holds breaks AUD-001 §7.
- Write-failure behaviour: AUD-001 §7 requires the read audit and its central path; it does not state what happens when
  the read record cannot be written. §4.3 states fail-closed for the K2 class in terms of commands and for bulk
  personal-data export only. This pack does not extend either to reads on its own authority: the behaviour is a
  required item of `PVG-MOD0230-AuditEvent-v1` (MOD-0021 owner), reached through OD-PVG-9, and AC-18 pins it with a test.
- No architecture test measures read audit (AUD-001 §9: "§7 Okuma denetimi - Hiçbir test"); AC-18 therefore names
  PVG's own tests.

Never written to the audit record: `ReporterContactSummary`, `PatientSubjectCode`, `EventOnsetDate`,
`AdverseEventNarrative`, `TriageReason` free text, raw `SourceReference`, tokens, tenant values beyond the
server-resolved tenant key; since revision 04 also every value of `ProductLines[].ProductNameAsReported` (replaces
`SuspectProductText`), `ProductLines[].LotNumber`, `AwarenessAtUtc`, `ReporterSourceId` (a reporter identifier,
"Runtime Constraints"), and the rest of the reporter snapshot (`ReporterNameOrInitials`, `ReporterProfession`,
`ReporterCountry`). Revision 04 payload rule: only taxonomy codes and ids enter the audit payload; a snapshot,
as-reported text, or contact data never does - a change to such a field is recorded by field name only. The revision
adds no write command and no read row; the one-time CRM search runs inside Create / Update (DL-2) and is audited as
part of that command.

## Gateway / API Routing Decision

Decision: one Gateway route family is **authorized for the build/test gate** since 2026-08-09, integration-agent-owned.

**Correction 2026-08-09 (NET-001).** Upstream `/api/{resource}`; the `v1` prefix is on the downstream template only.

| | Template |
|---|---|
| Upstream (Gateway, port 5000) | `/api/pv-case-intake-triage` and `/api/pv-case-intake-triage/{intakeDraftId}` (+ `/triage`, `/route`) |
| Downstream (`Diten.PvgService`, `localhost:5011`) | `/api/v1/pv-case-intake-triage` and `/api/v1/pv-case-intake-triage/{intakeDraftId}` (+ `/triage`, `/route`) |

Measured 2026-10-21: four route entries in `gateway/Diten.ApiGateway/ocelot.json` - collection (GET, POST), item
(GET, PUT), `/triage` (POST), `/route` (POST). No OPTIONS method: browsers never call the Gateway for this module
(same-origin MVC proxy), so none is needed while that profile holds. No route-level `AuthenticationOptions`, which is
the repo norm; authentication and `TenantResolutionMiddleware` run pipeline-wide. The Gateway writes `X-Tenant-Id`
and neither writes nor strips `X-Diten-*` (G-2); the service-side contract is OD-PVG-2 and needs no Gateway change.

Slice 1 sub-resources:

```text
/api/pv-case-intake-triage
/api/pv-case-intake-triage/{id}
/api/pv-case-intake-triage/{id}/triage
/api/pv-case-intake-triage/{id}/route
```

**Options read (revision 13; SECENEK-01 S-1, S-4 (a); AC-34).** The read-only service endpoint
`GET /api/v1/pv-case-intake-triage/options` is reached through the existing item route: upstream
`GET /api/pv-case-intake-triage/options` matches `/api/pv-case-intake-triage/{intakeDraftId}` (methods `GET`, `PUT`) with
`intakeDraftId = options`, and the Gateway forwards it to `/api/v1/pv-case-intake-triage/options`. In the service the
literal segment `options` is its own GET endpoint, which routing prefers to `{intakeDraftId}`; `options` also joins the
reserved id segments (`ReservedIntakeDraftIdSegments`, `PvgCaseIntakeTriageEndpoints.cs` line 13), so PUT, `/triage`, and
`/route` on it return 404 like `export` or `archive`. No intake draft id can equal `options`: the store generates every id
as `pvg-draft-<guid>` (`NewDraftId()`, `InMemoryPvgIntakeDraftRepository.cs` line 125) and no request carries an id.
Therefore `ocelot.json` does not change, no fifth route entry is added, and AC-16 ("exactly the four MOD-0230 route
entries") stands as written. Measured 2026-10-28: the item route's upstream methods are `GET`, `PUT`
(`gateway/Diten.ApiGateway/ocelot.json` lines 2873-2886); the service maps GET and PUT on `{intakeDraftId}`
(`PvgCaseIntakeTriageEndpoints.cs` lines 26 and 28). The browser never calls this path: it reads the options through the
MVC proxy (AC-32).

Out of slice 1 - must not be routed:

```text
/api/pv-case-intake-triage/{id}/archive
/api/pv-case-intake-triage/export
```

Permanently excluded:

```text
DELETE /api/pv-case-intake-triage/{id}
/api/pv-case-intake-triage/bulk-delete
```

Changes to `ocelot.json` are made only by integration-agent. Frontend consumption uses the same-origin MVC proxy;
direct browser-to-Gateway and direct service-port calls are forbidden for MOD-0230.

## Acceptance Criteria

A checked box records a fact; it is not acceptance evidence (AUDIT-FU-01). Acceptance is measured by the REP-001
acceptance record.

**Build/test slice acceptance (measurable; added 2026-10-21).** Each item names its slice and stays open until its
command or test shows the stated result. Items that depend on an open decision cannot be checked before it is decided.

- [ ] AC-1 (zorunlu) — DL-7: Every `.cshtml` under `Views/Pharmacovigilance/CaseIntakeTriage/` that renders a page sets `Layout = "_LayoutTenantShell";` (`grep -L` over `Index`, `Create`, `Edit`, `Details` prints nothing).
- [ ] AC-2 (zorunlu) — DL-7; OD-PVG-1 approved 2026-10-27 with the catalog-grant path and the `pvg.*` namespace (owner as MOD-0018 / Auth owner, `docs/records/decisions/2026-10/pvg-mod0230-od-pvg-1-izin-01.md`): each of the 10 actions of `PharmacovigilanceCaseIntakeTriageController` (10 of 10) checks a key from the target family `pvg.case-intake-triage.*` before any other work, through the Diten.Web house pattern (Diten.Web has no `[HasPermission]` attribute; measured 2026-10-27): the page actions `Index`, `Create`, `Edit`, `Details` through a controller-private `RequirePage(<key>)` that returns a bare `StatusCode(403)`, re-executed to the shared `/Home/Status/403` page, and the JSON actions `List`, `Detail`, `CreateDraft`, `UpdateDraft`, `TriageDraft`, `RouteDraft` through a controller-private `RequireJson(<key>)` that returns 403 with a message body (revision 13: the JSON action that AC-32 adds for the options of AC-34 is the 11th action and follows the same rule with `pvg.case-intake-triage.read`, so the count becomes 11 of 11 once it exists; SECENEK-01 S-2); both decide by `PermissionClaims.HasPermission(User, <key>)` (`frontend/Diten.Web/Security/PermissionClaims.cs`), as in `frontend/Diten.Web/Controllers/CRM/AccountsController.cs` (not applied in code yet).
- [ ] AC-3 (zorunlu) — DL-7: UAS-001: a signed-in tenant user without the read key requesting `/Pharmacovigilance/CaseIntakeTriage` receives the shared unauthorized response; the body contains no `dt-pvg-case-intake-triage` table, form, or filter markup; a named test proves it.
- [ ] AC-4 (zorunlu) — DL-6; OD-PVG-1 approved 2026-10-27 with the catalog-grant path and the `pvg.*` namespace (owner as MOD-0018 / Auth owner, `docs/records/decisions/2026-10/pvg-mod0230-od-pvg-1-izin-01.md`): Scan limited to the MOD-0230 surface (narrowed 2026-10-22, review 02 F-2): `git grep -n 'pvg\.' -- 'services/Diten.PvgService/src/*/RegPvBase/*' services/Diten.PvgService/src/Diten.PvgService.Api/PvgCaseIntakeTriageEndpoints.cs frontend/Diten.Web/Controllers/PharmacovigilanceCaseIntakeTriageController.cs services/Diten.PvgService/tests/Diten.PvgService.RegPvBase.Tests/PvgApplicationContractShapeTests.cs` prints only keys of the target family `pvg.case-intake-triage.*` (today it prints the five `pvg.mod0230.intake.*` constants and the five shape-test strings, measured 2026-10-22); the shape test pins the same family, and "Authorization Convention" lists the same strings. The MOD-0231 keys `pvg.mod0231.case-processing.*` (`Application/CaseProcessing/PvgCaseProcessingApplicationService.cs` lines 7-10) are outside this scan: they are the MOD-0231 pack's subject, not this pack's (XMC-001).
- [ ] AC-5 (zorunlu) — DL-4; OD-PVG-2 approved 2026-10-27: the contract by the owner as Enterprise Architecture (MIMARI-01) and the claim names `tenant_id` and subject by the owner as MOD-0018 / Auth owner (`docs/records/decisions/2026-10/pvg-mod0230-od-pvg-2-onay-01.md`; tenant claim name corrected to `tenant_id` by `docs/records/decisions/2026-10/pvg-mod0230-od-pvg-2-onay-02.md`, ODPVG2-02): No bearer or an invalid bearer -> 401; a caller-supplied `X-Diten-Tenant-Context` or `X-Diten-Actor-Id` that differs from validated context has no effect (test reads no data of the injected tenant); tenant header and token tenant claim mismatch -> denied.
- [ ] AC-6 (zorunlu) — DL-4; after OD-PVG-3 and MOD-0041 / Ops approval of the regulated error envelope: Target mapping: unknown id and cross-tenant id -> 404 with no record data; missing or invalid token -> 401; permission denied -> 403; missing tenant context and validation -> 400; duplicate, workflow-blocked, evidence-blocked, concurrency conflict -> 409; unexpected failure -> 500 with a non-empty safe envelope; no endpoint returns an empty-body 500; tests in `Diten.PvgService.Api.Tests`. Not applied until that approval. When it is applied, `Cross_tenant_get_and_put_on_the_mongo_store_answer_like_an_unknown_id` (AC-35 (b)) also measures 404.
- [ ] AC-7 (zorunlu) — DL-4: An unauthorized caller with an invalid body receives the context / permission outcome, never a validation reason code (test).
- [ ] AC-8 (zorunlu) — DL-3; form decided by OD-PVG-5, 2026-10-21: "Startup Fail-Closed Requirements" holds: a production-like host refuses to start when a dependency of `PvgIntakeDraftApplicationService` does not resolve, and in every environment `/health/ready` returns 503 when a required port or the store is missing; removing one required registration turns a named test red.
- [ ] AC-9 (zorunlu) — DL-3: A static test fails if any committed `appsettings*.json`, launch profile, workflow, or deployment file sets `Pvg:Runtime:OperationalRuntimeAuthorized` to `true` or sets `Pvg:Runtime:UseNonProductionAdapters` for a production-like environment.
- [ ] AC-10 (zorunlu) — DL-3; OD-PVG-6 approved 2026-10-27 by the owner as Enterprise Architecture (MIMARI-01, `docs/records/decisions/2026-10/pvg-mod0230-od-pvg-6-bayrak-01.md`), binding form: `Pvg:Runtime:ApprovalReference` required when the flag is true, plus a CI check that every committed `ApprovalReference` value exists in the repo's approval records: A production-like start with `Pvg:Runtime:OperationalRuntimeAuthorized=true` is refused unless the approval-evidence binding is satisfied; a test proves the refusal.
- [ ] AC-11 (zorunlu) — DL-5; after OD-PVG-9 and the Control Tower K4 shared forwarder package plus the MOD-0021 owner contract: No MOD-0230 mutation succeeds without its audit record written in the same unit of work; with the audit writer forced to fail, the result is not `Succeeded` and the store is unchanged (test); the ledger's known-debt list shrinks by the audited commands.
- [ ] AC-12 (zorunlu) — DL-2: Stale update at the store and application layer ("Validation Rules", update concurrency table): `IPvgIntakeDraftStore.ReplaceAsync` takes the expected version and its result separates not-found from version conflict; update, triage, and route map a conflict to their own reason code, never to `IntakeDraftNotFound`, and the store is unchanged; read results return the current version. Named tests in `tests/Diten.PvgService.RegPvBase.Tests` (names required): `ReplaceAsync_with_stale_version_returns_conflict_not_not_found`, `Update_with_stale_version_returns_version_conflict_and_leaves_store_unchanged`, `Triage_and_route_with_stale_version_return_version_conflict` (with allow-stub ports in the test only).
- [ ] AC-13 (zorunlu) — DL-10; revision 14 (DEPO-01, DEPO-03; replaces "No Mongo driver reference in PvgService"): Mongo stays a build/test persistence detail. Every new named test in (a)-(f) has a sabotage that compiles, turns at least that test red, and touches only DL-10 paths; it is applied in a repository-shaped scratch copy outside the work tree and never committed. (a) Test `Only_the_persistence_project_references_the_Mongo_driver` reads every `*.csproj` under `services/Diten.PvgService/src` and the referenced assemblies of Domain, Application, Infrastructure, and Api, and allows `MongoDB.*` only in `Diten.PvgService.Persistence` (sabotage: a `MongoDB.Driver` package reference, version 2.27.0 - the persistence project's version, so restore raises no NU1605 downgrade error - added to `Diten.PvgService.Api.csproj`; or `PvgServiceApiHost.cs` code that calls a `MongoDB.Driver` member directly through the persistence project's transitive reference); test `Only_the_Api_and_MOD0230_test_projects_reference_the_persistence_project` calls a pure check that takes project paths and texts and returns every project reference to `Diten.PvgService.Persistence` from a project other than `Diten.PvgService.Api`, `Diten.PvgService.Api.Tests`, and `Diten.PvgService.RegPvBase.Tests` - once with every `*.csproj` found under `services/Diten.PvgService` (expects none, and - positive control - expects the set of files it read to include `Diten.PvgService.Api.csproj` and `Diten.PvgService.Persistence.csproj`) and once with a fixture project text held as a string in the test code (a non-allowed project that references the persistence project; expects exactly that finding) (sabotage: the allowed list widened to every project, or the check made to return nothing - the fixture finding disappears; or the scan root pointed at a wrong directory - the positive control fails); a reference from Domain, Application, or Infrastructure is a project cycle that fails the build. (b) Test `Mongo_store_creates_exactly_the_catalog_indexes_each_starting_with_TenantId` runs `PvgMongoSchemaBootstrap` against the test's own mongod and compares every index of the collection `pvg_case_intake_drafts` (except `_id_`) with `PvgIntakeDraftIndexCatalog` - same names, fields, order, direction, uniqueness, first key `TenantId` (sabotage: the bootstrap creates one extra index without a leading `TenantId`, or skips one catalog index); test `Pvg_database_holds_only_the_named_collections` compares the collection names of the PVG database after the bootstrap with a named list - today `pvg_case_intake_drafts` only; DL-5 adds its outbox to that list (sabotage: the bootstrap creates one more collection); test `Catalog_declares_the_tenant_received_index_with_received_descending` also asserts that every `DescendingFields` entry is one of the same definition's `Fields` (sabotage: `DescendingFields` of the third definition emptied, or set to a name that is not in its `Fields`); the existing `Persistence_indexes_are_tenant_first_and_do_not_create_global_unique_ids` stays (sabotage: a catalog definition whose first field is not `TenantId`). (c) Test `Mongo_store_is_refused_on_a_production_like_host` with `Pvg:Persistence:Store=Mongo` in two cases - environment `Production` with no other runtime flag, and environment `Development` with `Pvg:Runtime:ProductionLike=true`, `Pvg:Runtime:OperationalRuntimeAuthorized=true`, and a valid `Pvg:Runtime:ApprovalReference` - expects in both a start refusal whose message is `PVG_PERSISTENCE_BUILD_TEST_ONLY` and carries no connection value (sabotage: the persistence check removed, or moved after `ThrowIfUnsafe`'s other checks - the first case then fails with the operational-runtime message, the second with the missing-dependency message); test `In_memory_store_is_the_default_and_mongo_is_opt_in` resolves `IPvgIntakeDraftStore` to the in-memory type without the key and to the Mongo type with `Mongo` (sabotage: the code default changed to `Mongo`); test `Unknown_store_value_refuses_start` (sabotage: an unknown value falls back to `InMemory`); test `No_committed_configuration_selects_the_mongo_store` calls a pure check that takes file paths and texts and returns every setting of `Pvg:Persistence:Store` / `Pvg__Persistence__Store` to `Mongo` - once with the committed files found by name pattern (every `appsettings*.json` and `launchSettings.json` in the repository, `.claude/launch.json`, `.github/workflows/*`; expects none, and - positive control - expects the set of files it read to include `.claude/launch.json` and `.github/workflows/service-tests.yml`) and once with a fixture launch-profile text held as a string in the test code (expects exactly that finding) (sabotage: one of the two key spellings dropped from the check, or the check made to return nothing - the fixture finding disappears; or the scan root pointed at a wrong directory - the positive control fails). (d) Test `Mongo_store_never_reads_counts_or_replaces_a_soft_deleted_draft` (a document with `IsDeleted=true` written by the test is absent from find, list, and count, and a replace returns `NotFound`; sabotage: the `IsDeleted` filter removed from the find query); test `Mongo_store_writes_IsDeleted_false_and_no_DeletedAt_on_create` reads the raw document (sabotage: the insert mapping leaves `IsDeleted` out). (e) Test `Store_contract_and_mongo_store_have_no_delete_bulk_delete_archive_void_or_export_member` covers `IPvgIntakeDraftStore` and every type of the persistence project (sabotage: a public `DeleteAsync` method added to the Mongo store class). (f) Test `Pvg_host_registers_only_the_named_hosted_services` builds the host with `InMemory` and with `Mongo` and compares `GetServices<IHostedService>()` with a named list - the set measured on today's host in the DL-10 DoR, plus `PvgMongoSchemaBootstrap` with `Mongo` - and finds no PvgService type deriving from `BackgroundService` (sabotage: one `AddHostedService<>` registration added to `PvgServiceApiHost`). When DL-11 lands, this named list grows by exactly one type, `PvgModuleRegistrationHostedService` (revision 15, AC-37), and by nothing else. (g) Existing guards stay green: `DenyAllAdapters_are_stateless_and_do_not_reference_persistence_or_network_libraries` (`DenyAllRegPvBasePortTests.cs`), `Persistence_boundary_has_no_delete_bulk_delete_archive_void_or_export_methods` (`PvgIntakeDraftPersistenceBoundaryTests.cs`), the Application-assembly scans in `PvgApplicationContractShapeTests.cs` and `PvgIntakeDraftApplicationServiceTests.cs`, the MOD-0231 / MOD-0232 / MOD-0234 type scans, and the repository guards `MongoClientInstantiation_MustStayInAllowedBootstrapFiles` and `MongoTestDatabaseGuardTests`; this revision claims no new sabotage for them; suite `tests/architecture/TenantArchitecture.ArchitectureTests` 0 failed.
- [ ] AC-14 (zorunlu) — DL-7; OD-PVG-8 and OD-PVG-10 decided 2026-10-21; category wording since revision 13 (review `docs/records/reviews/MOD-0230/prompts/WP-0230-DL7A-v1.2-inceleme-01.md` F-4, wave 5 DoR "CT okumaları" 1): The DataTable verifier shows no gap other than the recorded known deviation, stated by OD-PVG-10's categories and not by a count: every item the verifier prints belongs to one of bulk delete, export (including the BL-452 server-export item the verifier adds unconditionally in server mode), import, select-all, clear-selection, or the wiring tied to these (for example reload-with-toast) (G-14, OD-PVG-10); none of the other five - data mode (`data-dt-data-mode="server"` on the table), `_TableSkeleton`, the `_Filter` and `_IndexL10n` partial includes, form view model - is printed; they are fixed in DL-7. History: on 2026-10-21 the category held 13 items and the verifier printed 18 gaps.
- [ ] AC-15 (zorunlu) — DL-7: The seven `CaseIntakeTriageIndex.*.resx` files exist and carry the same key set; since revision 13 (CEVIRI-01 C-3, `docs/records/decisions/2026-10/pvg-mod0230-ceviri-dl7b-01.md`; SECENEK-01 S-4 (e)) also: in each of the six non-English files (tr, fr, es, zh, ar, ru) no value equals the `en` value of the same key, except the language-independent values named in the test's exception list - today `ChannelPortal` (es "Portal") and `TriageTitle` (fr "Triage"); every other equal value is red. Test `pvg resources carry the same key set in seven languages without english echo` in `frontend/Diten.Web/tests/pvg-case-intake-triage-ui.test.js` (name unchanged; since revision 13 it checks every key, not only the keys one work package adds); sabotage: copying the `en` value of one key into a non-English file, outside the exception list, turns it red. A new exception is named (key and language) in an approved work-package prompt, never added by the worker.
- [ ] AC-16 (zorunlu) — DL-8: `ocelot.json` holds exactly the four MOD-0230 route entries and no archive, export, delete, or bulk-delete route.
- [ ] AC-17 (zorunlu) — DL-1: Every command in "Test Expectations" reports 0 failed and `known_failures.py check` exit 0.
- [ ] AC-18 (zorunlu) — DL-5; after OD-PVG-9 and the Control Tower K4 shared forwarder package plus the MOD-0021 owner contract; added 2026-10-22, review 02 F-1: Single-record read audit (AUD-001 §7, "Audited Events" read row): every `GetDraftByIdAsync` call that returns the record (`Succeeded`) writes exactly one `pvg.case-intake.viewed` record through the central path (`b`) carrying object type and id, actor, server-resolved tenant, correlation id, UTC time, and outcome, and no field value from the never-written list - test `GetById_success_writes_one_read_audit_record_without_field_values` (name required); with the read-audit writer forced to fail, the result is the behaviour fixed by `PVG-MOD0230-AuditEvent-v1` - test `GetById_when_read_audit_cannot_be_written_follows_the_MOD0021_contract` (name required). This item cannot be checked before that contract is signed. The deny-all permission gate does not satisfy it.
- [ ] AC-19 (zorunlu) — DL-4; after DL-2 AC-12; does not wait for OD-PVG-2 / OD-PVG-3 - 409 is today's mapping for every non-success and also OD-PVG-3's target for a concurrency conflict; added 2026-10-22, review 02 F-3 and F-5: API: (a) PUT, `/triage`, and `/route` bodies carry the expected version, GET item and list items return it, and a stale PUT returns 409 with the version-conflict reason code and leaves the store unchanged - test `Put_with_stale_version_returns_409_version_conflict`; (b) the list response carries a total count (all of the tenant's drafts) and a filtered count (after the status filter): with 101 drafts, `pageNumber=2&pageSize=100` returns 1 item, total 101, filtered 101 - test `List_with_101_drafts_returns_second_page_and_total_counts`; with a status filter the filtered count equals the matching drafts - test `List_with_status_filter_returns_filtered_count` (names required; tests in `Diten.PvgService.Api.Tests`). DL-4 owns the whole API-side count: the store count member, `PvgIntakeDraftQueryResult`, `ListDraftsAsync`, and the API response.
- [ ] AC-20 (zorunlu) — DL-7; after DL-4 AC-19; added 2026-10-22, review 02 F-3 and F-5: Screen, measured in `frontend/Diten.Web/tests/pvg-case-intake-triage-ui.test.js` and, for the proxy mapping of (a), in `frontend/Diten.Web.Tests` (names required): (a) page parameters are passed - the list is the shared list component `DitenDataTable.createList({ dataMode: 'server', … })` (`wwwroot/assets/js/diten-datatable.js`; `index.js` writes no own page request, no `serverSide`, no `ajax.data`, and no fixed `pageNumber=1` / `pageSize=100`), so the browser request for page n carries the DataTables `start=(n-1)×length` and `length` (the table's page size), and the MVC proxy `List` action maps them to the API's `pageNumber = start / length + 1` and `pageSize = length` clamped to at most 100 (house example `GlobalProductsController.BuildListQuery`); the `pageNumber=2` of (b) is this mapped value - test `pvg list sends the requested page number and page size` (asserts the browser's `start` / `length` for page n and the proxy's mapping to `pageNumber=n` and the clamped `pageSize`); the proxy's mapping and the clamp to 100 are measured in C# by running the controller's `List` action with a recording Gateway handler, not by vitest source text or a JS double (revision 13; independent review 12 F-1) - test `List_proxy_maps_start_and_length_to_page_number_and_clamped_page_size` (W7) in `frontend/Diten.Web.Tests/Controllers/PvgCaseIntakeTriageWebTests.cs`, run by `dotnet test frontend/Diten.Web.Tests/Diten.Web.Tests.csproj`, with at least the rows `start=100&length=100` -> `pageNumber=2&pageSize=100`, `start=50&length=25` -> `pageNumber=3&pageSize=25`, and `start=0&length=500` -> `pageNumber=1&pageSize=100`; sabotage: a fixed `pageNumber=1`, a removed clamp, or `pageNumber = start / length` without `+ 1` turns it red; (b) with at least 101 records the next page is reachable - given a proxy response with 100 items and total 101, moving to page 2 makes the browser send `start=100&length=100`, the proxy request the API with `pageNumber=2`, and the screen render the 101st record - test `pvg list reaches the 101st record on page 2`; (c) the totals are correct - the table's total and filtered counts come from the API's total and filtered counts, not from the number of rows received - test `pvg list shows the API total and filtered counts`; (d) the version read with the record is sent back on save, triage, and route, and a 409 version conflict shows the controlled-failure alert - test `pvg form sends the record version and shows a conflict as a controlled failure`.

**Intake fields - revision 04 (AL-1 ... AL-7, decision record
`docs/records/decisions/2026-10/pvg-mod0230-intake-fields-01.md`; added 2026-10-22).** Tests in
`tests/Diten.PvgService.RegPvBase.Tests` unless stated; names required. Items that depend on another owner or on QPPV
say "after ..." and cannot be checked before that approval is recorded.

- [ ] AC-21 (zorunlu) — DL-2: Product list (AL-1, G-17): `PvgIntakeField` and `SafetyCaseIntake` carry no `SuspectProductText` and carry the product list; a create with zero product lines passes field validation - test `Create_without_product_lines_passes_field_validation`; a line without `ProductNameAsReported` is rejected with a reason code and no field value - test `Product_line_without_as_reported_name_is_rejected`; a role outside `Suspect` / `Concomitant` is rejected - test `Product_line_role_outside_option_set_is_rejected`; a GSKU without a Global Product id on the same line is rejected - test `Product_line_gsku_without_global_product_is_rejected`; while the MOD-0290 read contract is absent, a non-empty `GlobalProductId` is rejected (fail closed) - test `Product_line_global_product_id_is_rejected_while_MOD0290_contract_is_absent`. The shape test `PvgApplicationContractShapeTests` pins the new field set.
- [ ] AC-22 (zorunlu) — DL-2; after the MOD-0290 owner read contract: A `GlobalProductId` that does not resolve for the tenant is rejected - test `Product_line_with_unresolved_global_product_id_is_rejected`; a GSKU that does not belong to the line's product is rejected - test `Product_line_gsku_of_another_product_is_rejected`; MOD-0290 unavailable -> the line is rejected with a safe reason code, a text-only line still passes - test `Product_read_unavailable_rejects_linked_line_and_keeps_text_only_line`.
- [ ] AC-23 (zorunlu) — DL-2: Awareness moment and the recipient before MOD-0288 (AL-2, G-18): missing `AwarenessAtUtc` is rejected - test `Create_without_awareness_is_rejected`; an `AwarenessAtUtc` equal to `ReceivedAtUtc` (the default value) and an earlier chosen moment are both stored unchanged (EK-2) - test `Awareness_equal_to_received_default_or_earlier_is_stored_unchanged`; `AwarenessAtUtc` later than `ReceivedAtUtc` is rejected with its own reason code - test `Awareness_later_than_received_is_rejected`; an offset value is stored as UTC - test `Awareness_with_offset_is_normalized_to_utc`; while the MOD-0288 read contract is absent, a supplied `CompanyRecipientPersonId` is rejected and none is required - test `Company_recipient_is_rejected_while_MOD0288_contract_is_absent`. The trusted-timestamp policy is not part of this item (QPPV-02).
- [ ] AC-24 (zorunlu) — DL-2; after the MOD-0288 owner read contract: Company recipient and employee reporter (AL-2, AL-6): a manual create without a recipient gets the MOD-0288 person of the acting user - test `Manual_create_defaults_company_recipient_to_acting_users_person`; a chosen recipient replaces the default - test `Chosen_company_recipient_replaces_the_default`; an unresolved person id is rejected - test `Unresolved_company_recipient_is_rejected`; a reporter equal to the company recipient is rejected unless the reporter type is consumer / employee - test `Reporter_equal_to_company_recipient_requires_consumer_or_employee_type`; reporter selection in the person directory (revision 05, "Reporter selection contract"): a MOD-0288 person id sent with `ReporterSelectionDirectory = PersonDirectory` stores `ReporterSource = PersonDirectory`, that id, and the snapshot - test `Person_directory_selection_sets_source_and_snapshot_on_the_server`; a CRM contact id sent with `ReporterSelectionDirectory = PersonDirectory` is rejected and nothing is linked - test `Crm_contact_id_sent_as_person_directory_selection_is_rejected`; a person id of another tenant gives the same not-found result as a missing id (404 shape, no record data) - test `Person_directory_selection_of_another_tenant_is_not_found`.
- [ ] AC-25 (zorunlu) — DL-2: Event country before the source is settled ("Country rule table" row "Absent"; AL-3, EK-1, G-19): missing `EventCountry` is rejected - test `Create_without_event_country_is_rejected`; the "unknown" value is accepted - test `Event_country_unknown_is_accepted`; any other code is rejected - test `Event_country_code_is_rejected_while_country_source_is_unsettled`; `ReporterCountry` null and "unknown" are accepted and a list code is rejected - test `Reporter_country_accepts_null_and_unknown_only_while_list_is_absent`; `grep` over the MOD-0230 service and frontend paths finds no hardcoded country list.
- [ ] AC-26 (zorunlu) — DL-2; after the country source is settled with the MOD-0048 owner, see "Required Interface Contracts": Every cell of the "Country rule table" rows "Present" and "Interrupted" ("Entity Fields", revision 05; KR-1): `EventCountry` accepts a code of the list and "unknown" and rejects null and a code not in the list - test `Event_country_accepts_reference_list_codes_and_unknown`; `ReporterCountry` accepts null and a code of the list and rejects a code not in the list - test `Reporter_country_accepts_null_and_reference_list_codes`; list read interrupted -> a list code in either field is rejected with a safe reason code, `EventCountry` "unknown" and `ReporterCountry` null still pass - test `Country_list_unavailable_rejects_codes_other_than_unknown`; a record that holds `ReporterCountry` = "unknown" (stored while the list was absent) and receives it unchanged on update keeps it after the list is present - test `Stored_unknown_reporter_country_is_kept_on_update_after_list_arrives`; the same for `EventCountry` - test `Stored_unknown_event_country_is_kept_on_update`; a new or changed `ReporterCountry` = "unknown" is accepted with the list present and with the list read interrupted (KR-1 a, `pvg-mod0230-intake-fields-03.md`) - test `Reporter_country_unknown_is_accepted_in_every_list_state`; a stored list code received unchanged on update is kept while the list read is interrupted - test `Stored_country_code_is_kept_on_update_while_list_is_interrupted` - and after the code has left the list - test `Stored_country_code_is_kept_on_update_after_it_left_the_list` (KR-1 b; both fields).
- [ ] AC-27 (zorunlu) — DL-2; the five values count as approved only after QPPV confirms them: Report type (AL-4, G-19): missing `ReportType` is rejected - test `Create_without_report_type_is_rejected`; a value outside the PVG option set is rejected - test `Report_type_outside_option_set_is_rejected`.
- [ ] AC-28 (zorunlu) — DL-2; after QPPV confirms AL-5: Validity result (AL-5, G-20): triage with all four criteria and at least one `Suspect` line gives `Valid` - test `Triage_with_four_criteria_and_suspect_product_is_valid`; without a `Suspect` line `ValiditySuspectProduct = true` is rejected - test `Suspect_product_criterion_without_suspect_line_is_rejected`; a missing criterion gives `InvalidFollowUpRequired` with that criterion's code - test `Missing_criterion_gives_invalid_with_missing_criterion_code`; the invalid record is still returned by `GetDraftByIdAsync` after triage - test `Invalid_case_remains_a_record_after_triage`; a client-supplied `ValidityResult` is rejected - test `Client_supplied_validity_result_is_rejected`; "unknown" country is not a reporter identifier (revision 05, "Reporter identifiers"): for an unlinked reporter whose other identifiers are empty and whose only value is `ReporterCountry` = "unknown", `ValidityReporterIdentifiable = true` is rejected with a reason code and no field value - test `Reporter_identifiable_true_with_only_unknown_reporter_country_is_rejected`; the same record declared `false` gives `InvalidFollowUpRequired` with the reporter-identifiable criterion code - test `Reporter_with_only_unknown_country_declared_false_gives_invalid_follow_up_required`. Triage inputs (revision 13, SECENEK-01 S-5; moved here from AC-32 and delivered in the same work as this item, after QPPV confirms AL-5): the `/triage` API request carries the four criteria `ValidityReporterIdentifiable`, `ValidityPatientIdentifiable`, `ValiditySuspectProduct`, `ValidityAdverseEvent` and the item response returns the derived `ValidityResult` and `ValidityMissingCriteria` (DL-4) - test `Post_triage_with_the_four_criteria_returns_the_derived_validity_result` in `Diten.PvgService.Api.Tests`; the triage form has the four criteria and posts them through the same-origin MVC proxy (DL-7) - test `pvg triage form posts the four validity criteria` in `frontend/Diten.Web/tests/pvg-case-intake-triage-ui.test.js`.
- [ ] AC-29 (zorunlu) — DL-2: Reporter record and the reporter selection contract (AL-6, G-21; revision 05, "Reporter selection contract"): a manual reporter with no identifier is accepted at create - test `Manual_reporter_without_identifier_is_accepted_at_create`; a create without a reporter selection stores `ReporterSource = Manual` and an empty `ReporterSourceId`, both set by the server - test `Create_without_reporter_selection_stores_manual_source`; a selection with only `ReporterSelectionDirectory` or only `ReporterSelectionId` is rejected with a reason code and no field value - test `Reporter_selection_with_only_directory_or_only_id_is_rejected`; a directory value outside `Crm` / `PersonDirectory` is rejected - test `Reporter_selection_directory_outside_option_set_is_rejected`; while the MOD-0150 / MOD-0288 read contracts are absent every selection is rejected and only `Manual` results - test `Reporter_selection_is_rejected_while_owner_contracts_are_absent`. Removing a link (KR-2, `pvg-mod0230-intake-fields-03.md`; the linked record is placed directly in the in-memory store, so these tests do not wait for the read contracts): an update without the pair and without `RemoveReporterLink` on a linked record is rejected 400 and the link is unchanged (permanent rule) - test `Update_without_reporter_selection_on_linked_record_is_rejected`; an update with `RemoveReporterLink = true` on a linked record stores `ReporterSource = Manual`, an empty `ReporterSourceId`, the unchanged snapshot values as typed values, and `ReporterCrmSearchState = ClosedByUserUnlink` (revision 06, KR-4), and its locally produced audit payload names the changed fields only, with no value - test `Remove_reporter_link_sets_manual_clears_source_id_and_keeps_snapshot`; a new record starts with `ReporterCrmSearchState = Pending` - test `Create_sets_reporter_crm_search_state_pending`; `RemoveReporterLink = true` together with the selection pair is rejected 400 - test `Remove_reporter_link_with_selection_pair_is_rejected`; `RemoveReporterLink = true` on Create or on an unlinked record is rejected 400 - test `Remove_reporter_link_without_existing_link_is_rejected`. The shape test `PvgApplicationContractShapeTests` pins that create and update commands carry `ReporterSelectionDirectory` and `ReporterSelectionId`, the update command also `RemoveReporterLink`, and neither carries `ReporterSource`, `ReporterSourceId`, nor `ReporterCrmSearchState`.
- [ ] AC-30 (zorunlu) — DL-2; CRM parts after the MOD-0150 owner read contract, person-directory parts after the MOD-0288 owner read contract: CRM link, snapshot, snapshot edit with a **local** audit payload, and the one-time search (AL-6, EK-4): a CRM contact id sent with `ReporterSelectionDirectory = Crm` stores `ReporterSource = Crm`, that id, and the snapshot, all set by the server - test `Crm_selection_sets_source_and_snapshot_on_the_server`; a MOD-0288 person id sent with `ReporterSelectionDirectory = Crm` is rejected - test `Person_directory_id_sent_as_crm_selection_is_rejected`; a CRM contact id of another tenant gives the same not-found result as a missing id - test `Crm_selection_of_another_tenant_is_not_found`; a later change of the source record does not change the case - test `Linked_reporter_snapshot_does_not_change_when_source_changes`; editing a copied snapshot field on the case (EK-4) leaves the source record and `ReporterSourceId` unchanged, and the audit payload the Update command produces locally (today the in-memory `PvgAuditIntent`) names the field only, with no value - for a CRM (MOD-0150) snapshot, test `Edited_crm_snapshot_field_keeps_source_and_link_and_local_payload_names_field_only`, and for a person-directory (MOD-0288) snapshot, test `Edited_person_directory_snapshot_field_keeps_source_and_link_and_local_payload_names_field_only`. This item measures the payload only: a local test double or the in-memory intent is **not** central audit acceptance; the real audit write is DL-5 (criterion 33). Country in the copy (KR-3, `pvg-mod0230-intake-fields-03.md`): with the country list absent, a CRM contact whose `CountryRef` holds a country code is selected - the code is not copied, the case is opened, `ReporterCountry` is null, and the rest of the snapshot is copied - test `Crm_country_code_is_not_copied_while_list_is_absent_and_case_opens_with_null_reporter_country`; the same for a MOD-0288 person whose directory record holds a country, if the MOD-0288 read contract returns one - test `Person_directory_country_is_not_copied_while_list_is_absent`. Trigger of the one-time search (revision 07, KR-5, `pvg-mod0230-intake-fields-05.md`; the CRM read port counts its search calls in every test below): a typed reporter is searched in CRM exactly once, in the first save after which, on a `Manual` and `Pending` record with the contract present, `ReporterNameOrInitials` is filled, and that save sets `ReporterCrmSearchState = Searched`; a later save makes no CRM search call - test `Typed_reporter_is_searched_in_crm_once_on_save`; a record opened without a reporter identifier (EK-3) ends the Create with `Pending` and zero search calls - test `Create_without_reporter_name_keeps_pending_and_makes_no_crm_search`; a later Update after which `ReporterNameOrInitials` is filled makes exactly one search call and sets `Searched` - test `Update_that_first_fills_reporter_name_searches_crm_once`; a further save (name unchanged, changed, or cleared and filled again) makes zero search calls - test `Save_after_searched_state_makes_no_crm_search`; a record whose name was entered while the MOD-0150 read port was absent stays `Pending` with zero calls, and its first save after the port is present (name still filled, no other change needed) makes exactly one search call and sets `Searched`; the next save makes none (KR-5 clarification) - test `Record_named_before_crm_contract_is_searched_once_on_first_save_after_contract`; with the contract present but the CRM read port failing (outage or timeout) in the trigger save, the save succeeds, nothing is linked, the state stays `Pending`, the log entry carries only a safe reason code (no reporter id or name), and the next qualifying save makes exactly one search call and sets `Searched` - test `Crm_read_outage_keeps_pending_and_save_succeeds`; a Create with `ReporterNameOrInitials` filled makes exactly one search call in that Create and sets `Searched` - test `Create_with_reporter_name_searches_crm_once_in_that_save`; a linked reporter (`Crm` / `PersonDirectory`) with the name filled makes zero search calls and stays `Pending` - test `Linked_reporter_with_name_makes_no_crm_search`; an ambiguous match links nothing and still sets `Searched` - test `Ambiguous_crm_match_links_nothing`; no background job is registered (existing host composition tests stay green). Removal versus the one-time search (revision 06, KR-4, `pvg-mod0230-intake-fields-04.md`; the CRM read port returns an exact match for the snapshot in every test below, and the test counts its search calls): (a) a save with `RemoveReporterLink = true` on a CRM-linked record ends with `ReporterSource = Manual`, an empty `ReporterSourceId`, the kept snapshot, `ReporterCrmSearchState = ClosedByUserUnlink`, and zero search calls - test `Remove_reporter_link_with_exact_crm_match_stays_manual_and_keeps_snapshot`; (b) a later Update of that record (snapshot unchanged or edited, no selection pair) is not linked again and makes zero search calls - test `Record_with_user_removed_link_is_not_relinked_by_crm_search_on_later_save`; the same for a record linked from the person directory (MOD-0288) and then unlinked - test `Person_directory_unlinked_record_is_not_relinked_by_crm_search`; (c) after a removal, an Update with the selection pair links again (source, id, and a new snapshot set by the server) and the state stays `ClosedByUserUnlink` - test `Selection_pair_relinks_record_after_user_removed_link`; removing that new link again leaves `Manual` and makes zero search calls - test `Second_removal_after_relink_makes_no_crm_search`.
- [ ] AC-31 (zorunlu) — DL-4; after DL-2 AC-21, AC-23, AC-25, AC-27, AC-29: API (G-17 ... G-21): create and update request records carry the revision 04 user-entered fields, the reporter link only as the pair `ReporterSelectionDirectory` + `ReporterSelectionId` (revision 05, "Reporter selection contract"); item responses return the fields, including the server-set `ReporterSource` and `ReporterSourceId`, through the field-security port; `ValidityResult`, `ValidityMissingCriteria`, `ReporterSource`, `ReporterSourceId`, and `ReporterCrmSearchState` (revision 06) are response-only (a request value is rejected 400); a request with only one field of the selection pair is rejected 400; an update request carries the `RemoveReporterLink` marker (KR-2) and is rejected 400 when the marker comes with the selection pair; a selection that does not resolve in the named directory, or resolves only in another tenant, returns 404 with no record data; a validation failure on a revision 04 field returns its reason code and no field value. Tests in `Diten.PvgService.Api.Tests`: `Post_with_revision04_fields_round_trips_codes_and_ids`, `Post_with_client_validity_result_is_rejected`, `Post_with_reporter_source_or_source_id_is_rejected`, `Post_with_reporter_crm_search_state_is_rejected`, `Post_with_only_one_reporter_selection_field_is_rejected`, `Put_with_remove_reporter_link_and_selection_pair_is_rejected`, `Put_with_remove_reporter_link_round_trips_manual_source`, `Post_with_unresolved_or_cross_tenant_reporter_selection_returns_404` (after the MOD-0150 or MOD-0288 read contract), `Validation_failure_on_revision04_field_returns_code_without_value`.
- [ ] AC-32 (zorunlu) — DL-7; field inputs after DL-4 AC-31; option lists (report type, product role, the "unknown" event country) after DL-4 AC-34 (WP-0230-DL4D; revision 13); pickers and the company-recipient prefill after the MOD-0290, MOD-0150, and MOD-0288 owner read contracts and the country-source decision: Screen: `_Form.cshtml` has the product list, awareness, company recipient (prefilled with the acting user's person, changeable), event country with "unknown", report type, and the reporter search with a manual path; no option list (country, report type, product role) is hardcoded in views or JS; option source (revision 13, SECENEK-01 S-2): the report type and product role options and the event country's "unknown" value come only from `GET /api/v1/pv-case-intake-triage/options` (AC-34) through a same-origin MVC proxy action that checks `pvg.case-intake-triage.read` through `RequireJson` before any Gateway call (the AC-2 house pattern); the hardcoding check is bound to the value source of the report type and product role inputs only (review 13 F-1): in the view, the markup of these two inputs holds no `<option>` other than the placeholder, and no JS file of the module holds a code list (array or object constant) that fills these inputs - their options come only from the proxy response; the separate `SourceType` field (not served by the AC-34 endpoint, "Option-Set Ownership") and the code-to-name label mappings of the resx / `_IndexL10n.cshtml` bridge are not option lists; the displayed name of an option is the page resx value for its code, and a code without a resx value is shown as the code itself; when the options read fails, the option inputs and save are disabled; pickers call only the same-origin MVC proxy; every new label exists in all seven `CaseIntakeTriageIndex.*.resx` files (criterion 15). The four triage validity criteria are not part of this item since revision 13: they are measured with AC-28, after QPPV confirms AL-5 (SECENEK-01 S-5). Tests in `frontend/Diten.Web/tests/pvg-case-intake-triage-ui.test.js`: `pvg form posts the product lines and the reporter selection reference` (a reporter picked in the search posts `ReporterSelectionDirectory` and `ReporterSelectionId` together - after the MOD-0150 / MOD-0288 owner read contracts -, a manual reporter posts neither, and no form post carries `ReporterSource` or `ReporterSourceId` - revision 05, "Reporter selection contract"), `pvg edit form sends back the stored reporter selection`, `pvg remove link action posts RemoveReporterLink without the selection pair` (KR-2: the Edit screen's "remove link" action posts `RemoveReporterLink = true` and neither field of the pair; the action exists only on a linked record), `pvg option lists come only from the proxy` (revision 13: the options are drawn from the proxy response; the report type and product role inputs hold no `<option>` in the view other than the placeholder, and no JS code list (array or object constant) fills them - `SourceType` and the resx / `_IndexL10n.cshtml` label mappings are not counted (review 13 F-1); a failed options read disables the option inputs and save; sabotage: a fixed `<option value="Spontaneous">` added to the report type input, or a code list added to the JS that fills these inputs, turns it red), `pvg option without a resx name shows the code itself` (revision 13: a code the proxy returns with no page resx value is shown as the code), `pvg event country offers only unknown while no country list exists` (revision 13; review 13 F-2: bound to the "Country rule table" row "Absent", today's state - the only event country value is the "unknown" value of the options response; no country code input. After the country-source decision the event country input offers the list codes together with "unknown" (row "Present", AC-26); that is measured by the country picker measurement after the country-source decision named in this item's precondition, not by this test), `pvg form prefills the company recipient and allows a change` (after the MOD-0288 owner read contract), `pvg pickers call only the mvc proxy` (after the MOD-0290, MOD-0150, and MOD-0288 owner read contracts). C# test in `frontend/Diten.Web.Tests/Controllers/PvgCaseIntakeTriageWebTests.cs` (revision 13): `Options_action_checks_the_read_key_first_and_passes_only_codes` - without `pvg.case-intake-triage.read` the options action answers 403 and the recording Gateway handler is not called; with the key the proxy passes the service's codes unchanged.
- [ ] AC-33 (zorunlu) — DL-5; after OD-PVG-9 and the Control Tower K4 shared forwarder package plus the MOD-0021 owner contract; the snapshot-edit part also after criterion 30, i.e. the MOD-0150 / MOD-0288 owner read contracts: Audit payload of the revision 04 fields ("Audited Events"): create, update, and triage records carry only the listed codes and ids; no as-reported text, lot number, awareness value, reporter source id, or snapshot value - test `Audit_payload_carries_no_reporter_snapshot_or_as_reported_text`. Real audit write of a snapshot edit (EK-4; moved here from criterion 30 in revision 05, review 04 F-5): an Update that edits a copied snapshot field writes, through the real audit path (K4 forwarder, path `b`, under `PVG-MOD0230-AuditEvent-v1`), a record that names the field and carries no value - for a CRM (MOD-0150) snapshot, test `Edited_crm_snapshot_field_is_audited_by_field_name_only`, and for a person-directory (MOD-0288) snapshot, test `Edited_person_directory_snapshot_field_is_audited_by_field_name_only`; the test asserts the record received by the audit path, not a local test double. Real audit write of a link removal (KR-2): an Update with `RemoveReporterLink = true` writes, through the same real audit path, a record that names the changed fields (`ReporterSource`, `ReporterSourceId`, and since revision 06 `ReporterCrmSearchState`) and carries no value - test `Removed_reporter_link_is_audited_by_field_name_only`. Real audit write of the search state (revision 06, KR-4; also after criterion 30): the save in which the one-time CRM search runs writes a record that names `ReporterCrmSearchState` and carries no value - test `Reporter_crm_search_state_change_is_audited_by_field_name_only`.

**Option source - revision 13 (decision record `docs/records/decisions/2026-10/pvg-mod0230-secenek-kaynagi-01.md`,
SECENEK-01 S-1, S-3, S-4 (a); added 2026-10-28).** Tests in `tests/Diten.PvgService.Api.Tests`; names required.

- [ ] AC-34 (zorunlu) — DL-4 (WP-0230-DL4D); after WP-0230-DL4B (AC-5: service JWT validation and tenant context): Options read (SECENEK-01 S-1): `GET /api/v1/pv-case-intake-triage/options` is a read-only endpoint that returns 200 with exactly three members - `reportTypes` (the codes of `PvgIntakeOptionSets.ReportTypes`), `productRoles` (the codes of `PvgIntakeOptionSets.ProductRoles`), and `unknownCountry` (`PvgIntakeOptionSets.UnknownCountry`) -, each list in `StringComparer.Ordinal` order; its only source is `PvgIntakeOptionSets` (`Domain/RegPvBase/PvgIntakeOptionSets.cs`, not changed by this item); it requires the validated JWT (no bearer or an invalid bearer -> 401) and passes the same tenant context check as the list endpoint (`PvgCaseIntakeRequestContext.From`: the Gateway `X-Tenant-Id` must equal the token's `tenant_id`; a missing or differing tenant is refused with the list endpoint's status and reason code); it reads no store, calls no port and no permission gate, and returns no tenant id, draft id, or record field; it is reached through the existing Gateway item route, `ocelot.json` does not change, and AC-16 stays as written ("Gateway / API Routing Decision"); `options` is a reserved id segment, so PUT, `/triage`, and `/route` on it return 404. Tests: `Options_returns_exactly_the_option_set_codes_in_ordinal_order` (the body equals `PvgIntakeOptionSets` in ordinal order and the five report type codes, the two product role codes, and "unknown" written in the test; sabotage: a value removed from `PvgIntakeOptionSets`, or a value dropped or reordered in the response, turns it red), `Options_endpoint_holds_no_copy_of_the_option_codes` (no `.cs` file under `services/Diten.PvgService/src/Diten.PvgService.Api` holds a code of the sets or "unknown" as a string literal; sabotage: a fixed list written into the endpoint's response turns it red), `Options_without_a_valid_token_is_401` (no bearer and an invalid bearer; the body carries no code), `Options_with_a_missing_or_different_tenant_is_refused_without_codes` (header missing, and header differing from the token's `tenant_id`; same status and reason code as the list endpoint; the body carries no code), `Options_answer_is_the_same_for_every_tenant_and_reads_no_store` (two tenants with seeded drafts receive byte-identical bodies with no tenant id, draft id, or narrative; the store and the permission gate receive no call), `Options_segment_is_reserved_and_never_read_as_an_intake_draft_id` (GET `options` never reaches `GetDraftByIdAsync`; PUT, `/triage`, and `/route` on `options` return 404). Suite `pvg-api` 0 failed.

**Build/test persistence - revision 14**

- [ ] AC-35 (zorunlu) — DL-10; revision 14 (DEPO-01, DEPO-03): the Mongo store works as the store contract says. Every new named test below has a sabotage that compiles, turns at least that test red, and touches only DL-10 paths; it is applied in a repository-shaped scratch copy outside the work tree and never committed. API-level tests ((b) second test, (c), (c2)) replace the four deny-all adapters in the test host with allow stubs, as `PvgCaseIntakeApiContractTests.cs` already does; the stubs exist only in test code and the non-production branch of `PvgServiceApiHost` stays deny-all, so no mutation succeeds outside tests (AUD-001 K2 unchanged). Tests that stop a mongod or set a fail point ((d) second test, (e)) start their own dedicated mongod and never touch the instance the other tests share. (a) The store contract tests run on both stores (theory over in-memory and Mongo): test `Mongo_ReplaceAsync_with_stale_version_returns_conflict_not_not_found` (sabotage: the expected version dropped from the replace filter); test `Mongo_list_orders_by_received_descending_then_draft_id_and_pages` (sabotage: the list sort made ascending); test `Mongo_count_with_and_without_status_matches_the_in_memory_store` (sabotage: the status filter ignored in the count). (b) Tenant isolation: test `Mongo_store_never_reads_counts_or_replaces_another_tenants_draft` (sabotage: the tenant filter removed from the count); test `Cross_tenant_get_and_put_on_the_mongo_store_answer_like_an_unknown_id` through the API host with `Pvg:Persistence:Store=Mongo`, allow stubs, and two signed tenants - positive control first: the owning tenant's GET returns 200 with the draft; then the other tenant's GET and PUT get the same status code and the same body as an unknown id, carry no record data, and the PUT leaves the record unchanged (sabotage: the tenant filter removed from the find query). Today that answer is 409 with `PVG_INTAKE_DRAFT_NOT_FOUND` (G-8); 404 comes with AC-6. The cross-tenant 404 rule (AGENTS.md core rule 2, AC-6) stays unmet until DL-4's error-response work, which waits for MOD-0041 / Ops approval. (c) Durability: test `Draft_survives_a_host_restart_on_the_mongo_store` creates a draft through the API host, disposes it, and reads the same draft and version from a new host (sabotage: the host registers the in-memory store even when `Mongo` is selected). (c2) Actor fields (DEPO-03 S-4; after WP-0230-DL4B, measured as in DL-10's prerequisites): test `Mongo_store_writes_CreatedBy_and_UpdatedBy_from_the_validated_subject` creates a draft with a token of subject A and updates it with a token of a different subject B of the same tenant (two different validated actors are mandatory), each request also carrying a forged `X-Diten-Actor-Id` header with a third value; it expects `CreatedBy` = A and `UpdatedBy` = A after the create, and `CreatedBy` still A and `UpdatedBy` = B after the update (sabotages, each turning it red on its own: the Mongo store's `ReplaceAsync` stops writing `UpdatedBy` - it stays A; the replace overwrites `CreatedBy` with the updating actor - it becomes B); test `Create_and_update_requests_do_not_accept_CreatedBy_or_UpdatedBy` calls a pure check that takes types and returns every property named `CreatedBy` or `UpdatedBy` (any casing) - once with the application requests (`PvgCreateIntakeDraftRequest` and the update request) and the HTTP body records (`PvgCaseIntakeCreateRequest`, `PvgCaseIntakeUpdateRequest`) (expects none) and once with two fixture records declared in the test code, one carrying only `CreatedBy` and one carrying only `UpdatedBy` (expects exactly one finding for each) (sabotages, each turning it red on its own: `CreatedBy` dropped from the check's names - the first fixture finding disappears; `UpdatedBy` dropped - the second disappears; the check made to return nothing - both disappear); test `Body_createdBy_and_updatedBy_never_reach_the_store` posts a body carrying `createdBy` with a token of subject A, then puts a body carrying `updatedBy` with a token of subject B, and finds `CreatedBy` = A and `UpdatedBy` = B, not the body values, in the stored document (sabotages, in `PvgServiceApiHost.cs`, each turning it red on its own: the JWT bearer `OnTokenValidated` event calls `EnableBuffering` on the request, reads the body as JSON, rewinds the body stream to position 0, ignores a JSON parse error, and, when the body holds `createdBy` - in the second sabotage `updatedBy` -, replaces the `ClaimTypes.NameIdentifier` claim - the mapped `sub`, which the endpoint reads first - with that value; the endpoint then passes the body value as the actor id; requests without that field or with a body that is not JSON are unchanged, so the other actor test stays green). (d) Start refusals and readiness: test `Unreachable_mongo_store_refuses_start` (a connection string to a closed local port; refusal `PVG_PERSISTENCE_STORE_UNREACHABLE` within 15 seconds, no connection value in the message; sabotage: the bootstrap logs the failure and lets the host start); test `Ready_returns_503_when_the_selected_mongo_store_stops_answering` starts its own dedicated mongod, waits for a ready host, stops that mongod, and expects 503 within 15 seconds (sabotage: the readiness check no longer pings the Mongo store). (e) Transactions (DEPO-03 S-5): test `Mongo_write_is_lost_when_its_transaction_commit_fails` runs on its own dedicated single-node replica set with test commands enabled and sets a `failCommand` fail point on `commitTransaction` with `mode: alwaysOn`, `data.appName` equal to the application name of the store's own client, `errorCode: 2` (`BadValue`, not retryable), and `errorLabels: []`; the test builds the Mongo store through the persistence project's registration extension with its test-only `MongoClientSettings` hook, which sets that application name and subscribes to `CommandStartedEvent` on the store's own client; it expects `AddAsync` to fail, no document to exist, and - counted by that subscription - exactly one `commitTransaction` sent (the driver did not retry the commit) (sabotage: the insert written without the session - no commit runs and the document stays); test `Mongo_replace_is_lost_when_its_transaction_commit_fails` uses the same dedicated replica set, store client, and fail point: it writes a draft first (version 1) while the fail point is off, then turns the fail point on and calls `ReplaceAsync` with expected version 1 - the write path of update, triage, and route -; it expects the replace to fail, the stored fields and the version (1) to stay as they were, and exactly one `commitTransaction` sent by the store's client (sabotage: the session removed from the replace call - the replace is written without a transaction, no commit runs, and the stored draft changes); both commit-failure tests run one after the other in one non-parallel test collection, each turns its fail point off in a `finally` block, and each counts `commitTransaction` only from the moment its fail point is turned on; test `Mongo_store_refuses_start_without_transaction_support` against its own standalone mongod expects `PVG_PERSISTENCE_TRANSACTIONS_UNAVAILABLE` (sabotage: the transaction probe removed from the bootstrap). (f) Test harness: test `Pvg_mongo_test_harness_refuses_port_27017_and_fails_without_mongod` checks the harness's pure resolution - a configured address on port 27017 is refused, and no mongod binary is an error, never a skip (sabotage: the 27017 check removed, or a missing binary returns a value instead of an error); Mongo tests share one fixed database name and isolate by a fresh `TenantId` per test (`MongoTestDatabaseGuardTests` stays green; sabotage: `Guid.NewGuid()` bound to a variable named `databaseName` in a PVG test - the identifier the guard matches). Suites `pvg-regpv-base` and `pvg-api` 0 failed, 0 skipped.
- [ ] AC-36 (zorunlu) — DL-11; revision 15 (`pvg-mod0230-kapali-kayit-01.md` KK-1, KK-3): the manifest matches the code. Every named test below has a sabotage that compiles, turns at least that test red, and touches only DL-11 paths; it is applied in a repository-shaped scratch copy outside the work tree and never committed. Every sabotage below is made on a DL-11 path (the provider, the test code, or a `SharedResource.*.resx` file); the controller and the views are read, not changed. (a) While the operational gate is closed ("Closed Catalog Registration"), test `Case_intake_manifest_is_not_assignable_not_baseline_and_hidden` expects ModuleCode `case-intake-triage`, `IsTenantAssignable` false, `IsBaseline` false, `IsNavigationVisible` false on every page, and no `ApiPermissions` (sabotages, each turning it red on its own: ModuleCode changed; `IsTenantAssignable: true`; `IsBaseline: true`; `IsNavigationVisible: true` on the top-level page; `IsNavigationVisible: true` on a child page; one `ApiPermissions` entry added). Test `Case_intake_manifest_carries_the_recorded_values` compares ModuleName, the module's DisplayName, ModuleVersion, SortOrder, Icon, Domain, Service, every page's DisplayName, PageType, ParentPageCode, and SortOrder, and every action's DisplayName, ActionType, SortOrder, the two placement flags, and `IsDangerous` false with the tables of "Closed Catalog Registration". It requires no `NotificationEvents`, no `PermissionOwnerModuleCode` on any page or action, and one DisplayName per key across pages and actions (sabotages, each turning it red on its own: PageType `Detail` on a page, a value outside the closed list; a second label for one key; ModuleName changed; ParentPageCode removed from a child page; a page SortOrder changed; `IsDangerous: true` on an action; one `NotificationEvents` entry added; `PermissionOwnerModuleCode: "legal-entity"` on a page; the same on an action). (b) Test `Case_intake_manifest_pages_are_exactly_the_four_frontend_view_routes` reads `frontend/Diten.Web/Controllers/PharmacovigilanceCaseIntakeTriageController.cs` as text, builds the route set from the class `[Route]` and every `[HttpGet]` whose template does not start with `api/`, finds exactly four, and compares them with the manifest's `RoutePath` values in both directions (sabotages in the provider: `{intakeDraftId}` changed to `{id}` in the Edit route; a fifth page added). (c) Test `Case_intake_manifest_declares_exactly_the_five_keys_and_each_is_a_real_constant` collects every page `RequiredPermission` and action `PermissionKey`, finds exactly five, and compares that set with the five `*Permission` string constants reflected from `PvgIntakeDraftApplicationService` and with the five `*Permission` constants read from the controller text (sabotages: the `ROUTE` action removed - four keys; one key misspelled as `pvg.case-intake-triage.routes`). (d) Test `Case_intake_manifest_page_permissions_match_the_controller_gates` compares each page's `RequiredPermission` with the key of that view action's `RequirePage` call in the controller text (sabotage: the Details page set to the update key). (e) Test `Case_intake_manifest_actions_are_the_buttons_the_ui_shows` calls a pure extractor that takes the texts of `Index.cshtml`, `index.js`, `_Form.cshtml`, and `Details.cshtml` and returns every (page, button) pair: the link to Create on the list; each `key` of the list's `renderActions` call; the form's submit on Create and on Edit; the link to Edit and the two `data-pvg-command-form` forms on Details. It runs once with the real files, compared in both directions with the manifest's (page, action) pairs, and once with a fixture text held in the test code that carries one more button (expects exactly that extra pair). It also requires unique page codes, unique routes, and unique action codes per page (sabotages: the `TRIAGE` action moved to the list page; the `VIEW` action removed; the extractor made to return nothing - the fixture pair disappears). (f) `NavManifestL10nGuardTests` is green with the provider in place: `dotnet test frontend/Diten.Web.Tests/Diten.Web.Tests.csproj -c Debug --filter "FullyQualifiedName~NavManifestL10nGuardTests"` 0 failed (sabotage: `Nav.Module.CASEINTAKETRIAGE` removed from one `SharedResource.*.resx` file; `Nav.Domain.PHARMACOVIGILANCE` removed from one). Suite `pvg-api` 0 failed, 0 skipped.
- [ ] AC-37 (zorunlu) — DL-11; revision 15 (`pvg-mod0230-kapali-kayit-01.md` KK-2, KK-6): registration is inert and harmless. Every named test below has a sabotage that compiles, turns at least that test red, and touches only DL-11 paths; it is applied in a repository-shaped scratch copy outside the work tree and never committed. The tests count calls on a stub HTTP handler and make no network call outside the loopback address of test (i). Every wait in these tests is bounded, so a sabotage turns a test red and never hangs it. (a) Test `Case_intake_registration_posts_the_manifest_once_to_the_internal_endpoint`: with both values set and a 200 answer, exactly one `POST` to `{base URL}/api/internal/module-catalog/register-manifest`, with the key in `X-Internal-Api-Key` and the provider's manifest as the body; a trailing slash on the base URL gives the same address (sabotages: the header name changed; the provider's manifest replaced by another; the trailing-slash handling removed). (b) Test `Case_intake_registration_makes_no_call_without_key_or_url` covers, with the other value valid, the key missing, empty, and whitespace-only, and the URL missing, empty, whitespace-only, relative, and `ftp://`. Each case expects zero calls, the code `PVG_MODULE_REGISTRATION_SKIPPED_NOT_CONFIGURED`, and a started host. The URL has one check, an absolute http/https address, which already refuses a missing, empty, or whitespace-only value, so it has no separate sabotage for those. Sabotages, each turning the test red on its own: the key check removed - every key case makes a call; the key check narrowed to `null` only - the empty and whitespace-only key cases make a call; the key check narrowed to null-or-empty - the whitespace-only key case makes a call; the URL check removed - the `ftp://` case reaches the stub and the other URL cases lose the skip code; the URL check narrowed to any absolute address - the `ftp://` case reaches the stub. Test `Case_intake_registration_makes_no_call_on_a_production_like_host` with both values set: zero calls (sabotage: the production-like check removed). (c) Test `Case_intake_registration_values_come_only_from_the_environment` builds the host with both values in `IConfiguration` and none in the environment reader: zero calls (sabotage: the values bound from `IConfiguration`). Test `No_committed_configuration_carries_the_registration_values` calls a pure check that takes file paths and texts and returns every setting of `PlatformRegistration` / `PlatformRegistration__*` - once with every `appsettings*.json` and `launchSettings.json` under `services/Diten.PvgService`, `.claude/launch.json`, and `.github/workflows/*` (expects none, and - positive control - expects the set of files it read to include `.claude/launch.json` and `.github/workflows/service-tests.yml`) and once with a fixture text held as a string in the test code (expects exactly that finding) (sabotage: one spelling dropped from the check, or the check made to return nothing - the fixture finding disappears; or the scan root pointed at a wrong directory - the positive control fails). Test `Test_assembly_clears_the_registration_variables_before_any_host_starts`: the module initializer of `Diten.PvgService.Api.Tests` clears both variables, so a host started by any test in that assembly finds none even when the developer's shell sets them. The initializer calls a method that takes the setter as a parameter. The test never writes to the process environment: it calls that method with a recording setter and expects both names cleared, finds `[ModuleInitializer]` on the initializer by reflection, and reads both variables as unset (sabotages: one name dropped from the method; the `[ModuleInitializer]` attribute removed). (d) Test `Case_intake_registration_start_returns_before_the_push_finishes` uses a handler that does not answer until the test releases it; it allows `StartAsync` at most 5 seconds, expects it to have returned while the call is still open, and releases the handler in `finally` (sabotage: `StartAsync` awaits the push - the 5-second limit fails the test). Test `Case_intake_registration_stop_cancels_the_pending_push`: `StopAsync` during an open call or a wait ends the task within 5 seconds with no further call (sabotage: `StopAsync` does not cancel). (e) Test `Case_intake_registration_stops_after_the_bounded_attempts` uses an injected delay and a short attempt timeout set by the test, with these five answers in order: connection failure, 500, timeout (the handler waits for the attempt's cancellation), 503, connection failure. It expects exactly 5 calls, waits of 2, 4, 8, and 16 seconds recorded by the injected delay, and no further call (sabotages: the attempt limit raised; a loop added after give-up; a timeout treated as the end of the push). Test `Case_intake_registration_attempt_timeout_defaults_to_five_seconds` reads the default value, with no real wait (sabotage: the default changed). Test `Case_intake_registration_stops_after_success_or_a_refusal`: exactly one call after a 200 and exactly one after a 401 (sabotages: a 4xx made retryable; the push repeated after success). (f) Test `Case_intake_registration_failure_changes_neither_start_nor_readiness`: with a handler that always fails, the host starts and `/health/ready` returns the same status and body as with the values unset (sabotages: the push's exception rethrown from `StartAsync`; a failed push made a missing dependency). (g) Test `Case_intake_registration_logs_neither_key_nor_url` builds the client through the host's own registration with a stub primary handler and a capturing provider at the lowest level, and captures every log entry of every category on each row of the state table: an invalid URL value, a production-like host with both values set, success, refusal, give-up with a handler exception whose message holds the URL, and a stop during the push. It finds neither the key nor the URL in any message or exception (sabotages: the exception object passed to the logger; the base URL added to a log message; the key added to a log message; the framework's `HttpClient` request logging left on for this client). Test `Case_intake_registration_logs_the_safe_code_of_each_state` expects the code of each row of the state table (sabotage: the give-up path logs the refused code). (h) `Pvg_host_registers_only_the_named_hosted_services` (AC-13 (f)) names `PvgModuleRegistrationHostedService` (sabotages: its registration removed from `PvgServiceApiHost`; the type made to derive from `BackgroundService`). (i) Test `Case_intake_registration_does_not_follow_a_redirect` starts a loopback server whose register path answers 307 to a second path, and expects no request on the second path and the refused code (sabotage: `AllowAutoRedirect` left on, so the key would travel to the redirect target). Suite `pvg-api` 0 failed, 0 skipped.
- [ ] AC-38 (zorunlu) — DL-11; revision 15 (`pvg-mod0230-kapali-kayit-01.md` KK-1, KK-3; `pvg-mod0230-kapali-kayit-02.md`; `pvg-mod0230-kapali-kayit-03.md`; live, this slice's E5 evidence; not measured yet). Preconditions: PvgService, Platform, Auth, Diten.Web, the Gateway, and PvgService's Mongo store run in dev; PvgService has `JwtSettings__Secret`, `JwtSettings__Issuer`, and `JwtSettings__Audience` equal to AuthService's values, because without them every protected endpoint answers 401 and (f), (g), (i) would show the session message instead of the refusal; the CT sets `PlatformRegistration__BaseUrl` (Platform's direct address) and `PlatformRegistration__InternalApiKey` at process start, takes the key from Platform's own dev configuration (`AuthService:InternalApiKey`), and never writes or logs it. Baseline: on the dev database, before the first push, the CT reads once that the row of (a) and the keys of (b) do not exist. A catalog row cannot be deleted by hand. If a row or a key already exists, AC-38 runs on a throwaway local Mongo for all services and the record says why; if that run cannot be set up, the record says the baseline was not measured ("Closed Catalog Registration", limit). An acceptance record then shows all of: (a) `GET /api/platform/module-catalog?search=CASE-INTAKE-TRIAGE` as a platform administrator returns one row `CASE-INTAKE-TRIAGE` with `IsTenantAssignable` false; (b) the five `pvg.case-intake-triage.*` keys exist in AuthService with `Scope` = `Tenant` (a read-only query of the permission catalog, plus their presence in `GET /api/permissions/tenant-assignable`); (c) `GET /api/platform/module-catalog/assignable` does not list the module; (d) a user whose role holds `pvg.case-intake-triage.read` opens `/Pharmacovigilance/CaseIntakeTriage`: 200, with the `datatables-pvg-case-intake-triage` table markup; (e) a user without it gets the shared 403 (`/Home/Status/403`) with neither that table markup nor `pvg-case-intake-form`; (f) for the user in (d), the list is refused under control: a 4xx carrying `PVG_PERMISSION_DENIED`, never a 5xx, the page keeps its table and shows its refusal sentence in `pvg-list-alert` (`ControlledBlock` while the API answers 409, G-8; `NotAuthorized` once AC-6 maps a permission denial to 403), with no script error, no blank page, and no code standing alone; (g) a user holding the create key and the read key (the form's options need the read key) fills `/Pharmacovigilance/CaseIntakeTriage/Create` with synthetic values and saves: the same refusal, shown in `pvg-form-alert`, and the form stays on the page; (h) the store is unchanged by that save: a read-only count of `pvg_case_intake_drafts` for that tenant is the same before and after (Mongo store, because the in-memory store cannot be read while the list is refused); (i) with an unknown draft id, a user holding the read key and the update, the triage, or the route key posts directly to `/Pharmacovigilance/CaseIntakeTriage/api/update/{id}`, `api/triage/{id}`, or `api/route/{id}` with the antiforgery token of the `Details` page, and gets the controlled refusal: a 4xx carrying `PVG_PERMISSION_DENIED`, never a 5xx. Code order: the antiforgery filter; the proxy's key check; for update only, the proxy's date and link-removal checks, so the update call carries readable dates and no link removal with a selection; the Gateway; the binding of the JSON body; the service's tenant, actor, and correlation checks; the permission gate, which runs before any store read. The triage call sends `TriageOutcome` empty, which `TriageFormInput.ToPayload` sends as null; it stays so until AC-39 lands, and from then on the outcome as the form sends it must get the same refusal. Measured on 2026-10-31 (`pvg-mod0230-kapali-kayit-04.md`) by running the real PvgService host at commit `2bfe93f36` with fake values, without the proxy or the Gateway: the JSON string `"Triaged"`, which the proxy sends for a chosen outcome, gets 400 with an empty body before the permission gate, because `PvgTriageOutcome` is a plain enum and the host has no JSON string-enum converter; `null` and the number `1` get 409 with `PVG_PERMISSION_DENIED`. A user without that key (the read-only user of (d)) gets 403 from the proxy with no Gateway call. Today's refusal sentence ends with the safe reason code (`safeMessage` in `index.js` and `form.js`); (f) and (g) accept that and refuse a code without the sentence. (f), (g), (h), and (i) hold while the host registers the deny adapters (G-23); if OD-PVG-14 changes that, they are read again. An allowed update, triage, or route needs a stored draft, which cannot exist live while create is refused, so AC-38 measures only their refusal. The role grant is made by a person on the existing role screen (`/RoleAssignments`), not by code, and takes effect at the next login. The users in (e), and the keyless user of (i), hold no `*` claim and no role the catalog path filled by itself (`SuperAdmin` of the default tenant; a `Viewer` role created after the first push; "Closed Catalog Registration"). A live measurement has no compiled sabotage; its controls are: the baseline above; the same user gets 403 before the grant and 200 after it, and 403 again after the grant is revoked; the service restarted with the two variables leaves one catalog row, five keys, and `IsTenantAssignable` false (the restart control E5 needs); and the service restarted without them makes no call (Platform logs no `Module manifest registered` entry for that start, and PvgService has no log provider to read), while the screen behaves the same for both users. For (f): a direct `GET /Pharmacovigilance/CaseIntakeTriage/api/options` by the same user returns 200, so the service is up and the refusal is its own; with PvgService stopped, the list shows the list component's outage message instead, not this sentence. For (g): the same save by a user without the create key gets 403 from the MVC proxy with no Gateway call. For (h): the collection is listed in the database (created by the schema bootstrap), so an unchanged count is not a count of a wrong name. For (i): one id, one user at a time, the only difference being the key held. This measures a refusal; no record is listed or saved (G-23, OD-PVG-14). Accepting AC-38 does not close DL-7 (E4) or open the operational gate.
- [ ] AC-39 (zorunlu) — DL-4; revision 15 (G-24, `pvg-mod0230-kapali-kayit-04.md` KK-10): a triage body with the outcome as the form sends it binds and reaches the permission gate. Every named test below has a sabotage that compiles, turns at least that test red, and touches only DL-4 paths; it is applied in a repository-shaped scratch copy outside the work tree and never committed. Both tests run the real host and its middleware chain, not the endpoint method directly. (a) Test `Triage_with_the_outcome_as_the_form_sends_it_reaches_the_permission_gate` posts `"TriageOutcome"` as each of the texts `Triaged`, `Rejected`, and `Duplicate`, with the deny-all permission gate, and expects the permission refusal with `PVG_PERMISSION_DENIED` and a non-empty body for each (sabotage: the binding change removed from `PvgCaseIntakeTriageEndpoints.cs` - the answer is 400 with an empty body). (b) Test `Triage_with_an_unknown_outcome_text_is_refused_with_a_4xx` posts a text outside the enum, with the deny-all permission gate, and expects 400, no `PVG_PERMISSION_DENIED` in the response, and no store write, because binding refuses the text before the gate (sabotage: the unknown text mapped to `Triaged` - the request then reaches the gate and gets the permission refusal with `PVG_PERMISSION_DENIED`, which fails both the 400 and the absence check). Suite `pvg-api` 0 failed, 0 skipped.

**Edit keeps stored data - owner-approved revision 21** (historical objective from owner, 2026-11-19, "şimdi düzelt" on G-25; "Edit Keeps Stored Data"; slice
DL-12; WP state follows CT-QUEUE and the dispatch gate). For the new protection criteria below, every critical named test has a sabotage that compiles and turns at least that test red; it is applied
in a repository-shaped scratch copy outside the work tree and never committed, and it touches only DL-12 paths unless the
criterion says otherwise. "The real host" means `PvgServiceApiHost.CreatePvgServiceWebHostBuilder` (Development, Kestrel
on loopback with a random port, never 5011) through its whole middleware chain, with a signed test JWT, the tenant header,
and an `HttpClient`, as `PvgCaseIntakeTriageBindingTests.cs` does, never the endpoint method called directly; where a
write must succeed, the four deny-all adapters are replaced by allow stubs in test code only, as `Persistence/PvgMongoApiHost.cs`
does, and the non-production branch of `PvgServiceApiHost` stays deny-all; the store is the host's in-memory store, read
for assertions through the host's `IPvgIntakeDraftStore`.

- [ ] AC-40 (zorunlu) — DL-12; revision 20 (G-25); OD-PVG-15 decided 2026-11-19 (`PVG_INTAKE_DRAFT_NOT_EDITABLE`, `docs/records/decisions/2026-11/pvg-mod0230-g25-karar-01.md`): an update of a triaged or routed draft is refused and changes nothing ("Edit Keeps Stored Data", rules 1 and 2). Tests on the real host with allow stubs. (a) Test `Update_of_a_triaged_or_routed_draft_is_refused_and_changes_nothing` (rows: create then triage; create then route; create, triage, then route) sends a valid PUT with the current version and expects 409, `Outcome` `Blocked`, `PVG_INTAKE_DRAFT_NOT_EDITABLE`, no validation reason code, and the stored draft unchanged - the same version, status, `TriageOutcome`, `TriageReason`, `RouteTargetQueue`, and every other field (integration regression only: these real transitions set triage/route markers, so removing only the status check need not produce 200; the isolated status sabotage is measured in (b)). (b) Test `Update_is_allowed_only_in_intake_created_and_intake_updated` first proves two successful real-host updates (status IntakeUpdated and new version); independent fixtures then seed each excluded status Triaged, RoutePending, Draft, TriagePending and Routed with ALL THREE markers null, using otherwise valid editable values. Each valid current-version PUT gets 409/not-editable with every value/version unchanged and no replace. Compiling sabotage removing only the status predicate, retaining all marker checks, makes this named test RED: isolated rows incorrectly update with 200. A second compiling sabotage narrowing exclusion to Triaged/RoutePending makes the Draft/TriagePending/Routed rows RED. These synthetic inconsistent states isolate defensive status coverage; they do not replace (a)'s actual transitions. (c) Test `Update_never_erases_triage_or_route_fields` has THREE independent rows with editable status IntakeUpdated and exactly ONE non-null marker: TriageOutcome=Duplicate, TriageReason with its own nonempty text, or RouteTargetQueue with its own nonempty queue; the other two are null. Every current-version PUT returns 409/not-editable, zero replace and all stored fields/version unchanged. Three separate compiling sabotages each remove ONLY its corresponding marker predicate (status and other marker predicates intact), causing only that row to incorrectly update with 200 and this named test to turn RED. (d) Test `Update_refusals_for_another_tenant_or_a_caller_without_the_key_never_say_not_editable`: a draft of tenant A is triaged; then (1) tenant B, with allow stubs, sends a valid PUT with the current version and gets the not-found answer - today 409 with `PVG_INTAKE_DRAFT_NOT_FOUND` (G-8), 404 once AC-6 lands (DL-4, outside DL-12), as AC-35 (b) states - and the record is unchanged; (2) a tenant A caller refused by the permission gate gets `PVG_PERMISSION_DENIED` (409 today, 403 with AC-6); neither body contains `PVG_INTAKE_DRAFT_NOT_EDITABLE` (sabotages, each turning it red on its own: the not-found branch of `UpdateDraftAsync` returns `IntakeDraftNotEditable`; the store read and the status check moved before the permission check). (e) `Update_requires_the_version_read_with_the_editability_snapshot` uses editable snapshots with applicable reporter-link/evidence checks passing to prove success with client/snapshot n, existing version-conflict refusal without ReplaceAsync for missing, stale n-1 and guessed n+1 versions, and same-snapshot-version write on equality (sabotage: remove equality and pass unchecked client version). Applicable reporter-link/evidence refusals keep their existing precedence over equality: with evidence denied and ExpectedVersion missing the safe evidence denial wins, while with the ports allowed the missing version produces version conflict; each path has zero ReplaceAsync and unchanged stored fields/version. Preserve the existing Update_denied_by_evidence_link_preserves_existing_draft_without_sensitive_echo test and Mutation_without_expected_version_is_version_conflict_and_leaves_store_unchanged Update row without edits. Compiling sabotage moving equality before the applicable evidence check makes the unchanged evidence-denial regression RED; no wider test-file scope is proposed. (f) `Concurrent_triage_between_update_read_and_replace_is_not_overwritten` deterministically commits triage between the update snapshot and its replace, without timing sleeps; update returns existing version conflict, triage fields/version survive (sabotage: use a newer reread version to overwrite with the old update). Exercise the production application path over both stores, using coordinating test adapters only, not a copy of its logic. (g) `Field_policy_denial_does_not_disclose_draft_editability` compares valid same-tenant/update-key requests against editable and triaged/routed drafts while field policy refuses: identical safe policy refusal, no not-editable code, no record values and no write; allow-policy positive control gets not-editable. The same named test also covers two editable-draft reporter-link cases under field-policy denial: a linked reporter with neither a selection pair nor RemoveReporterLink, and a manual reporter with RemoveReporterLink=true. Both return that same safe policy refusal, no reporter-specific validation reason, no not-editable code, no record values and no write. With field policy allowed, positive controls preserve the existing ReporterLinkRemovalRequired and ReporterLinkAbsent validation reasons respectively, without writes. Independent compiling sabotages each turn this named test RED: put the record-specific status guard before policy; restore ONLY the linked-record missing-selection/removal validation branch before policy; or restore ONLY the manual-record RemoveReporterLink=true validation branch before policy. Each reporter-specific sabotage leaves the not-editable guard after policy and independently fails its corresponding case of this named test. The test `Field_policy_denial_does_not_disclose_record_existence` adds same-tenant nonexistent and cross-tenant-existing IDs (absent in caller scope), comparing each with existing editable/closed IDs under otherwise valid context/key/request and the same denied policy. HTTP status, Outcome, reason, validation-code set, absence of draft/record values and response shape are identical; store ReadCalls=0 and writes=0 for every row. This is observable contract equality, not a constant-time claim. Policy-allowed positive controls preserve existing not-found/cross-tenant behavior, not-editable and reporter validation reasons. Compiling sabotage moving only the not-found read/return ahead of policy makes the absent-ID rows and read-count assertion RED while leaving state/reporter guards after policy. Under the owner-adopted policy, the named existing RegPvBase cross-tenant mutation test changes ONLY its Update row's permission-only/no-field assertions to the ordered update/edit field-policy calls; its safe not-found/no-record/no-workflow/no-evidence assertions and Triage/Route rows remain intact. Run the full pvg-regpv-base suite with 0 failed/0 skipped as well as the API suite. Human policy/scope consent is recorded; final-version formal review/HIGH records and a passed prompt/dispatch gate remain required. Suite `pvg-api` 0 failed, 0 skipped.
- [ ] AC-41 (zorunlu) — DL-12; revision 20 (G-25; response behavior retained); OD-PVG-16 decided 2026-11-19 (build/test exception; `pvg-mod0230-g25-karar-01.md`): the item response carries the 15 stored fields ("Edit Keeps Stored Data", rule 3). Tests on the real host. (a) Test `Get_by_id_returns_the_fifteen_stored_fields` (allow stubs) creates a draft filling the TODAY ACCEPTED editable create fields: each unconstrained text gets a distinct synthetic sentinel within its current length/content constraints, while closed lookups/enums use currently valid codes (distinct sentinels do not override code lists or country/time rules). CompanyRecipientPersonId and each product line's GlobalProductId and PresentationGskuId are explicitly null because the absent owner read contracts reject nonempty values; assert those members are present and null in the read response. Do not supply a bypass adapter or open the owner-contract gates, triages it with the outcome `Duplicate` (not `Triaged`, which is also a status name) and its own reason, routes it with its own queue, and reads it: the `draft` object carries each of the 15 members `intakeChannel`, `sourceType`, `sourceReference`, `receivedAtUtc`, `reporterType`, `reporterContactSummary`, `patientSubjectCode`, `eventOnsetDate`, `adverseEventNarrative`, `seriousness`, `intakePriority`, `triageOutcome` (the text `Duplicate`), `triageReason`, `routeTargetQueue`, and `evidenceLinkReferences`, each with the stored value (sabotage: `PatientSubjectCode` dropped from `PvgCaseIntakeDraftResponse.From` - the member is missing; a second sabotage, `TriageOutcome` written as its number, fails the text check). (b) Test `Get_by_id_refused_by_field_security_returns_none_of_the_fifteen_values`, on a draft built as in (a) (distinct accepted text sentinels, valid closed codes, explicit owner-contract-bound nulls and outcome `Duplicate`) - positive control first: with the allow stub the read returns the values; then, with a field-security stub that refuses, the answer is the blocked outcome with no `draft` and none of the 15 fake values in the raw body, and a list answer for the same tenant carries none of them either (sabotage: the field-security call skipped in `GetDraftByIdAsync` - the values appear). The existing test `Get_by_id_of_another_tenants_draft_returns_no_draft_fields` and AC-35 (b) stay green unchanged. Suite `pvg-api` 0 failed, 0 skipped.
- [ ] AC-42 (zorunlu) — DL-12; revision 20 (G-25); after AC-41 (the screen reads the fields from the item response): the Edit form prefills every editable field and a save without a change keeps every stored field ("Edit Keeps Stored Data", rules 4 and 5). (a) Test `pvg edit form prefills every editable field from the stored draft` in `frontend/Diten.Web/tests/pvg-case-intake-triage-ui.test.js`: given a proxy `/detail` answer with a value in each of the twelve slice 1 fields and in the fields prefilled today, after load each form input holds the stored value - `ReceivedAtUtc` visibly in UTC seconds while retaining its untouched raw tick value, `EventOnsetDate` as `yyyy-MM-dd`, `EvidenceLinkReferencesRaw` as human-readable text while retaining the untouched original array, and a select's stored code kept when it is not among the options (sabotage: the `ReporterContactSummary` line removed from `prefillFromDraft` - the textarea is empty; a second sabotage, the `EvidenceLinkReferences` line removed, also turns it red). (b) Test `pvg edit save without a change sends back every stored value` in the same file: after load, the form is submitted untouched, and the posted form data carries every stored value, the optional `ReporterContactSummary`, `EventOnsetDate`, and `EvidenceLinkReferencesRaw` included (sabotage: the `EventOnsetDate` line removed from `prefillFromDraft` - the posted value is empty). (c) Test `Update_with_the_values_read_back_keeps_every_stored_field` on the real host with allow stubs: create a draft with every TODAY ACCEPTED editable create field filled using distinct synthetic text within current constraints and valid closed lookup/enum codes; CompanyRecipientPersonId and each product line GlobalProductId/PresentationGskuId are explicitly null and asserted present/null in both reads because their owner read contracts are absent (no bypass or owner-contract gate change); read it, PUT a body built only from the editable fields of the read `draft` and its version, read again - every one of the 15 fields and of the revision 04 fields equals the first read, the status is `IntakeUpdated`, and the version grew by one (sabotage: the update's `BuildIntake` path stops carrying `ReporterContactSummary` - the stored value is erased). (d) The empty-field rule - CT reading (inference), not the owner's words: a field the user does not touch goes back with its stored value, so it is never erased by a save; a field the user empties on purpose is cleared, because the update stays a full replacement - test `pvg edit save sends an optional field the user emptied as empty` in `pvg-case-intake-triage-ui.test.js`: after load, the user empties `ReporterContactSummary` only and saves; the posted value of that field is empty and every other field carries its stored value (sabotage: the submit refills an empty input with the value read at load - the emptied field is posted with its stored value). (e) The refusal says why ("Edit Keeps Stored Data", rule 5): test `pvg edit refusal after triage shows the not-editable sentence` in `pvg-case-intake-triage-ui.test.js`: a save answered 409 with `PVG_INTAKE_DRAFT_NOT_EDITABLE` shows the bridge's `DraftNotEditable` text in `pvg-form-alert`, not the code standing alone and not the `VersionConflict` text, and the form stays on the page (sabotage: the mapping removed from `safeMessage` - the alert shows `ControlledBlock: PVG_INTAKE_DRAFT_NOT_EDITABLE`); the key is in all seven `CaseIntakeTriageIndex.*.resx` files and in `_IndexL10n.cshtml`, and the existing tests `pvg resources carry the same key set in seven languages without english echo` and `keeps browser localization references backed by PVG resources or shared localizer keys` stay green (AC-15); the values are the l10n-agent's. (f) `Mvc_update_preserves_untouched_stored_text_and_reference_sequence` in PvgCaseIntakeTriageWebTests.cs follows the SINGLE connected chain above from real service create/read through actual rendered Edit form, production form.js serialization, real MVC binding/proxy, API/application/store and reread; optional whitespace/null/empty cases and comma/embedded-CRLF/empty/duplicate reference elements preserve accepted values, order and count. Include independent actual API create/read fixtures for evidenceLinkReferences=[null] and a mixed array such as ["ref-A", null, "", null, "ref-A"]; first assert API success and exact stored/read acceptance, then execute the connected unchanged Edit save and compare every element including null identity, position, order, empty strings and duplicates. This is a future runtime measurement, not an acceptance claim from annotations; contrary acceptance results require explicit reconciliation, with no silent API hardening or string coercion; only status becomes IntakeUpdated and version increases once. For SourceReference and PatientSubjectCode independently, and both together, actual API-created/read optional values null and empty remain unchanged through the actual Razor Edit form; checkValidity succeeds, one real update is observed, and store equality is asserted. `Edit_optional_source_reference_and_patient_code_match_service_validation` checks actual rendered Edit HTML has neither required attribute nor required indicator on these two fields, and rendered Create retains its existing required attributes/indicators; remaining form constraints are retained. Independently restoring either Edit required attribute turns the corresponding connected empty-field case RED, without stubbing checkValidity or removing attributes in the test. (g) `Edit_round_trip_preserves_subsecond_received_and_awareness_instants` follows that same actual API create/read to untouched real Edit to service/store reread chain with distinct seven-fractional-digit DateTimeOffset instants and nonzero sub-millisecond ticks. The accepted input corpus includes Z AND positive/negative nonzero +/-hh:mm offsets for ReceivedAtUtc and AwarenessAtUtc, with awareness/received bounds valid; first measure actual API create/read acceptance, then compare original/readback UTC ticks exactly, without expected-value rounding. The item read may retain or normalize an offset according to existing behavior; format normalization may not change the semantic instant/UTC ticks. A Z-only or zero-offset-only detail gate must fail this named test rather than disable Save for an accepted record. No new schema, DTO or validation rule is introduced. (h) `Edit_round_trip_clears_only_the_optional_field_the_user_emptied` and `Edit_round_trip_sends_the_users_nonempty_change` follow that chain after one deliberate form edit; only that field changes and all other editable values remain equal. The deliberate-empty test is parameterized separately for ReporterContactSummary, SourceReference and PatientSubjectCode, with initially nonempty stored values; each real Razor form passes checkValidity, issues exactly one update and persists the existing full-replacement empty/cleared meaning for that field alone. Replacing empty with an old-value fallback makes each relevant row RED. Every chain runs production MVC ToPayload and the actual service/store; no fixed Wire success body, handwritten replacement PUT, disconnected fake success or HTTP-status-only assertion satisfies it. Sabotages independently restore SplitReferences/Clean on untouched updates, truncate either raw time, refill an emptied field, or force an old value over a deliberate nonempty edit; each corresponding named test fails. Existing (a)-(e) still run. (i) `Edit_requires_a_complete_well_shaped_detail_before_enabling_save` runs actual rendered Razor/production form.js and, for EACH necessary response member, omits it independently from an otherwise complete valid response; a valid items[0].version alone, missing/null/non-object/array draft, wrong member type, mismatched id or version, and missing/wrong nested product member keep Save disabled and produce ZERO update requests after filling remaining visible required controls and attempting submit. The exact required draft own-properties are intakeDraftId, status, version, productLines, awarenessAtUtc, companyRecipientPersonId, eventCountry, reportType, reporterSource, reporterSourceId, reporterCrmSearchState, reporterNameOrInitials, reporterProfession, reporterCountry, intakeChannel, sourceType, sourceReference, receivedAtUtc, reporterType, reporterContactSummary, patientSubjectCode, eventOnsetDate, adverseEventNarrative, seriousness, intakePriority, triageOutcome, triageReason, routeTargetQueue, evidenceLinkReferences. Require nonempty matching string id and positive integral version consistent with the summary version, string status/codes and required text, valid DateTimeOffset timestamp strings denoting UTC instants, accepting Z and nonzero positive/negative +/-hh:mm offsets with supported fractional precision (never a Z-only gate), productLines as an array of objects with all five own-properties productRole, globalProductId, productNameAsReported, presentationGskuId and lotNumber (role/name strings, optional others string/null), evidenceLinkReferences as an array whose elements are string OR explicit null (including [null] and mixed arrays), and eventOnsetDate as valid yyyy-MM-dd string/null; declared nullable text/reference/triage members permit explicit null or their declared string type, never an absent property. Nullable members are sourceReference, reporterContactSummary, patientSubjectCode, eventOnsetDate, companyRecipientPersonId, reporterSourceId, reporterNameOrInitials, reporterProfession, reporterCountry, triageOutcome, triageReason and routeTargetQueue. Tests explicitly distinguish null from missing for EACH nullable member, and empty arrays from missing arrays; evidence collection null/absence and number/object elements are invalid-shape negative cases, whereas explicit null ELEMENTS must retain their accepted stored value; complete valid null-bearing responses and complete stored unknown-select strings proceed with the existing server validation preserved. A full valid detail response still exercises the existing version-conflict submit test. Independent sabotages enabling Save from version alone, defaulting a missing member to null/empty, or accepting a malformed collection make this named test RED. (j) Each named connected C# test above itself launches the embedded Node/jsdom program and validates production form.js execution plus actual MVC-to-service/store update/reread; the existing JS test file remains UI regression coverage. `Connected_edit_test_fails_when_browser_runtime_or_update_leg_is_unavailable` measures missing Node, missing jsdom, omitted JS execution receipt and suppressed browser-to-MVC update in isolated child fixtures: the corresponding connected test FAILS (never skips/passes), with zero writes. PREP-WEB clean-LOCAL evidence runs the same prerequisite/filtered dotnet-test command described above against current behavior and transport, as output of its own gated product WP, not its own dispatch precondition. Final no-loss scenarios remain the main feature acceptance; known current RED stays explicit. The actual GitHub Linux Phase 1 run is required at final PR closure, not before opening the preparation work. Dependency setup in a separate job is not transport evidence. `Connected_edit_submission_preserves_browser_antiforgery_request_token` uses actual Razor HTML with the synthetic request token and actual production form.js header/FormData; the C# bridge forwards both unchanged without injection/repair/substitution. The named test independently asserts at BOTH observation points (jsdom output and the request actually forwarded to real MVC) that (1) the RequestVerificationToken HEADER is present and exactly equals the synthetic token rendered by Razor, and (2) the __RequestVerificationToken FormData MEMBER is present and exactly equals that same token. These are four explicit equality/presence assertions; a successful update alone cannot substitute for either carrier assertion. A valid control reaches one real update. Independent sabotages dropping only the header or only the form member at either observation boundary break the corresponding assertion even if MVC can accept the remaining carrier. Token values are not logged. Removing the request token from BOTH browser header and form, or corrupting it, is refused by actual MVC antiforgery validation with zero Gateway/API updates and zero writes. A bridge sabotage that repairs the invalid browser token makes this negative control RED. A compiling sabotage accepting missing JS receipts or replacing the real update leg with a fixed success fails the corresponding equality/one-update assertion. Independent sabotages filtering/coercing null evidence elements, changing their positions, or rejecting null elements in the complete-detail shape gate make the corresponding null-array connected case RED. Human consent covers the same exact aliased test-host/CI/single-writer scope. PREP-WEB must pass its own normal prompt/HIGH review, formal pack approval and dispatch gate; its feasibility evidence is its output. Main feature dispatch needs both preparation WPs independently verified at E2 and integrated, plus its own passed gate. No success is assumed or measured by this text. vitest module tests, PvgCaseIntakeTriageWebTests and pvg-api have 0 failed, 0 skipped.
- [ ] AC-43 (zorunlu) — DL-12; revision 16 (`docs/records/audits/2026-11/pvg-wave8-verify-02/VERIFY-DL10-R1.md` DÜŞÜK-1): the theory `Unknown_store_value_refuses_start` (`services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Persistence/PvgMongoStartRefusalTests.cs:58-77`) gains the row `[InlineData(" Mongo")]` (a leading blank), refused with `PVG_PERSISTENCE_STORE_UNKNOWN` like the other rows; no other row and no host code changes. Sabotage, on a path outside DL-12 because the host file is not one, in the scratch copy only: `TrimStart()` applied to the store value before the ordinal switch of `PvgServiceApiHost.cs` (`:220-226`) - the new row turns red (`VERIFY-DL10-R1.md` V10). Suite `pvg-api` 0 failed, 0 skipped.
- [ ] AC-44 (zorunlu) — DL-12; revision 16 (`docs/records/audits/2026-11/pvg-wave10-verify-01/VERIFY-DL4E.md` D-1): AC-39 (a)'s test `Triage_with_the_outcome_as_the_form_sends_it_reaches_the_permission_gate` (`services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/PvgCaseIntakeTriageBindingTests.cs:33-48`) also asserts `harness.Store.ReadCalls == 0` (`Assert.Equal(0, harness.Store.ReadCalls)`) for each of its three rows, as AC-39 (b)'s test already does (`:69`); AC-39's text and the test's other assertions do not change. Sabotage: a store read (`FindByIdAsync`) added in `TriageDraftAsync` before the permission gate (`PvgIntakeDraftApplicationService.cs:249-269`) - the three rows turn red. Suite `pvg-api` 0 failed, 0 skipped.
- [ ] AC-45 (zorunlu) — DL-12 test-only environment preparation and bounded source follow-up, revision 23: the actual Mongo launch-argument path still includes --nounixsocket on Unix and omits it on Windows; Pvg_mongo_launch_arguments_follow_the_host_platform_without_weakening_isolation measures that path. Existing Pvg_mongo_test_harness_refuses_port_27017_and_fails_without_mongod retains fully-qualified/existence binary checks, null/empty/relative/missing refusal, 27017/default-port prohibition, random loopback/private PID/data isolation, fixed database/tenant isolation, replica-set/transaction flags and verified cleanup. Earlier platform/fixture preparation is already integrated through PR #460: no saved WIP patch is reapplied and neither harness/guard file is a new product write path. The only new product edit for WP-0230-DL12-PREP-WIN-R1 is the Windows snapshot/restore/verification BODY of Configuration_scan_fails_closed_on_inaccessible_directory in PvgServiceApiHostTests.cs, under owner decision pvg-mod0230-acl-source-transition-owner-approval-01.md @11bbb833150bd7f46f92dc8e980a6411b669f1bd. Before mutation preserve an independent binary Access security descriptor. Restore only Access in finally; owner/group/SACL, parent/shared/global ACLs and restore rights are untouched. Current SID/private non-reparse ScanFixture/locked ListDirectory-only nonpropagating deny remains real. Directory enumeration and actual scanner each throw exact UnauthorizedAccessException for that same locked directory; before/after listing and scanner positives on the same neutral JSON, complete restoration and verified fixture-root removal are mandatory even after failure. DACL presence/null/empty state and entire RawAcl binary contents, revision, ACE count/order/type/SID/mask/inheritance/propagation/object/opaque data must match exactly. ControlFlags must match exactly except solely DiscretionaryAclAutoInherited 0-to-1 may be accepted; AI 1-to-0 and every other bit difference, including protected, auto-inherit-request and present/defaulted, fail. No set-sorting, effective-rights-only comparison or blanket AI/AR/P masking. Other methods, using/helper/fixture/scanner/production host/store/config/dependencies and Unix branch stay byte-identical; no skip, early return or weaker Windows exception assertion. Prior real R4 failure is preserved, not rerun merely to reproduce RED; its finally assertion may mask an earlier try failure, so no prior denial/scanner PASS is inferred. After normal exact final pack/domain formal HIGH, DoR/source pack/ExpectedHEAD, independent HIGH prompt and actual registered gate 0 plus separate CT GO, run corrected Windows target once and full API once at the same final candidate with 0 failed/0 skipped and complete test identities/theory counts; existing two targets/35 real Mongo tests/guards and isolation/cleanup remain covered without redundant suites. Eight separate compiling external-scratch mutants on this same final source/hash must fail the named intended assertion and pair with the unmutated candidate GREEN: unconditional Windows flag and dropped Unix flag in the named platform-argument test; dropped missing/relative binary safeguards and dropped 27017 guard in the named Mongo safety test; deny removal in the ACL test's real directory-denial precondition; scanner fail-open while that precondition remains real in its exact scanner-exception assertion; foreign restored ACE/access-mask in its complete RawAcl assertion; wrong protected bit in its non-AI ControlFlags assertion. Deny/scanner are the two shared historical/new targets, so the total is eight, not ten; old four are not N/A. Setup/build/binary/start failures are not mutant RED; mutations never enter product commits or old failed workspace. Every result binds actual argv/exit/TRX/test identity/expected assertion/unmutated and mutant source hashes, with independent E2. Missing pre-existing offline SDK/binary/cache or owned process/port/data isolation stops work, never install/download/27017/skip/waiver. Unix source preservation is not runtime PASS: final closure requires existing service-tests pvg-api/ubuntu-22.04 target/full same-job/run-attempt TRX 0 failed/0 skipped tied to final H, base B and actual checkout C. For synthetic merge M, real Git objects prove H is a DIRECT parent of M, B relation and tree(M)==tree(H), plus checkout log and same-job TRX; head_sha alone is insufficient. Only if normal PR source equality cannot be proved may existing authorized unfiltered dispatch prove C==H with same-job TRX; no YAML/job/input/permission expansion or unnecessary second matrix. Changed H/source invalidates older results; pending/red/unbound Unix blocks final merge/DONE without fabricating earlier integration/live acceptance. Required DL-12 evidence remains E4 with live acceptance deferred; E2 is not ACCEPTED. Final M-prime/tree/test/pack/domain pins are measured outputs of the source correction and normal integration, not a circular prerequisite for that same test-fix dispatch. Separate normally gated producer work changes only existing Main/Tree/PackHash literal values (current lines 60/61/64) in a fresh normal P-prime after actual M-prime exists; all other script bytes unchanged, no new domain-hash guard. New P-prime/M-prime needs independent full source preservation, its own six actual producer REDs and separate exact runtime instructions/fresh checkout/out/private before new measurement. Frozen M/P4 and all failed evidence remain. This amendment grants no code GO, source success, operational authorization or publication; separate ledger work and historical 27-path scopes are not new write permissions. Normal/restore GREEN TRX requires actual test exit 0, actual known_failures exit 0 and all expected results Passed with no failure/skip. Each approved intentional compiling mutant RED instead requires the planned named target FAIL at its exact expected assertion, actual test exit 1 and actual known_failures exit 1 on that same TRX, preserving both raw outputs; it is negative evidence, not GREEN, product acceptance or a ledger waiver. Unrelated FAIL, wrong assertion, setup/build/binary/start failure, unexpected skip or missing exit binding stops the task; known_failures exit 2 or 3 always stops it. The immutable historical v3 general zero-TRX rule applies to normal/restore GREEN, while this current v4 rule governs the eight approved intentional REDs. The same named Windows body must send the actual snapshot/re-read pair and independent binary-clone AI 0-to-0, 0-to-1, 1-to-1 and 1-to-0 descriptor vectors through ONE physical DACL/ControlFlags assertion block. Only AI differs in each vector pair; all non-AI flags and complete ordered RawAcl bytes are equal and actual descriptors remain untouched. The first three vectors and actual pair must pass. AI 1-to-0 must trigger specifically the same PVG_ACL_CONTROL_FLAGS_DIRECTION Assert.True / Xunit.Sdk.TrueException assertion, with its marker and exact assertion source/stack binding; every other exception fails. Missing rejection fails at PVG_ACL_AI_REJECTION_MISSING. No copied comparator, helper/new method, new test/theory identity, vector OS ACL write, ninth mutant or combined defect is allowed. The eight separate compiling one-defect mutants remain unchanged; targets7/8 still reject actual re-read ACE/mask and protected-bit differences in the same block. Vectors never replace actual denial/scanner/restore/access/cleanup. Normal source-bound named/full GREEN and unchanged identities bind completion of all mandatory points; expected internal rejection remains test exit0. The next normal source ZIP includes unchanged tests/known-failures-items.json from the final ref with canonical Git-LF hash/manifest verification; no registry/items/guard edits.


- [ ] AC-46 (zorunlu) — DL-7; revision 22 owner-consented / formal-record-and-dispatch-gated: the four existing hidden PVG pages carry their own real seven-language help. Exactly the 16 PageHelpResource keys and four SharedResource page keys named in the revision 22 amendment exist once, nonempty and properly localized in all seven languages; each actual Index/Create/Edit/Details Razor view sets only its own normalized PageCode. Rebuilt production CurrentPage.Resolve plus real view/help rendering without PVG menu entries produces each page's localized name, purpose, audience and one titled step. Existing layout, UAS/403, RBAC, routes, fields and closed availability remain unchanged. Resource presence or grepped assignments alone cannot pass. Existing page-help guards and production rendering/consumer checks turn RED with an omitted value or override in an external scratch copy, then GREEN after restoration; no test/guard edit, ledger row, ceiling increase or new tour. Operational use and saving/updating/triage/routing remain unavailable; synthetic-only/no-real-patient-data guidance matches the current gate.
- [ ] AC-47 (zorunlu) — DL-6 obligation / MOD-0018-FU9-owned nine-file exception, revision 22 owner-consented / formal-record-and-dispatch-gated: precisely ActionVerb_Triage and ActionVerb_Route in seven RoleAssignmentsIndex files plus the two existing-map bridge entries yield real translated role-screen verbs in every tenant language. Exactly two ACTION_FAMILIES word additions produce the owner-adopted existing rows; owner-adopted triage→success/bx-check-circle (decide row), route→dark/bx-user-check (assign/delegate row), bound to the direct owner record. Existing label/family tests and production consumer checks fail on independently omitted mapping/family word in external scratch, then pass restored; no raw slug/English placeholder, new family/fallback, key/action rename, permission/grant/checkbox/RBAC semantics or other FU9 behavior change. Direct user consent to this exact existing-FU9 XMC point is recorded in pvg-mod0230-rev22-owner-approval-01.md; fresh formal/prompt/dispatch gates still apply before edits.
- [ ] AC-48 (zorunlu) — DL-11, revision 22 owner-consented / formal-record-and-dispatch-gated: only the existing French Nav.Domain.PHARMACOVIGILANCE value changes from Pharmacovigilance to Pharmacovigilance (surveillance des médicaments), in the same SharedResource writer's allowlist. All seven original module/domain keys remain unique/nonempty, English and other five non-French domain values unchanged. The unmodified production selector in a fresh private LF clone at real base/final H removes the actual prior CI-14 fr:equal red, produces no new red and exits 0; a current-checkout CR precondition exit 2 is never GREEN. Preserve real before/after full output/source/hash and the recorded owner adoption of the French wording. No case/space workaround, semantic exception, baseline, ledger, guard or workflow edit.
- [ ] AC-49 (zorunlu) — DL-7/DL-6/DL-11 bounded CI closure, revision 22 owner-consented / formal-record-and-dispatch-gated: final diff contains exactly the approved 27 product paths, exactly 154 new localized values plus the one allowed French existing-value replacement and only four PageCode/two bridge/two family-word additions. Every other original resource key/value and code behavior is preserved; no test/CI/guard/ledger/schema/catalog/routes/API/auth/store/audit change or operational permission. The shared 23-file single writer and disjoint four-view writer each require exact human consent, final-version independent HIGH records, an ordinary reviewed scoped prompt and passed dispatch gate. Author-separate reviewers verify source-bound E2 and negative evidence; CT integrates by ordinary no-ff and independently verifies combined production behavior. The historical FE6 producer cannot certify this scope. Existing complete required CI suites must pass on the final integrated source; no scope/method/skip waiver or synthetic success assertion replaces them. Prior DL evidence minima E4/E5 and live deferral remain unchanged.
- [ ] AC-50 (zorunlu) — final PR #460 closure, revision 22 owner-consented / formal-record-and-dispatch-gated; cross-reference unchanged AC-45: after authorized integration and push to a new final H, all required checks (including web-js-tests, ui-compliance and Phase 1) must pass on that final source, and the existing pvg-api/ubuntu-22.04 same-job target/full TRX must satisfy AC-45 with 0 failed/0 skipped. Actual H/M/B commit/tree/checkout/event/run-attempt/TRX proof is retained; old-H/source results are invalidated by any new H. Existing unfiltered dispatch C==H is a fallback only if normal PR source equivalence cannot be proved; no CI edit/extra routine matrix. Pending/red/unbound final evidence blocks merge/DONE. No operational/runtime/deployment authorization is supplied by this acceptance.

## Gate State and Acceptance History

The lists below are recorded facts and gate states carried from earlier revisions of this pack; they are not acceptance criteria.

**Original planning pack:**

- [x] Pack exists at `execution/domains/pharmacovigilance/module-packs/MOD-0230-case-intake-triage.md`.
- [x] Status started as `draft`; later set to `ready-for-dev` for the build/test gate only.
- [x] Canonical name is exactly `Case Intake & Triage`.
- [x] DCP-002 preflight passed for MOD-0230.
- [x] W-3A0 dependencies are recorded as production blockers, not waived.
- [x] No operational runtime implementation is authorized.
- [x] Form field count recorded as `16` (planning value; `32` in revision 04; `25` since revision 05, 2026-10-22 - create/edit only, triage and route inputs not counted).
- [x] Golden Reference recorded as `compact`.
- [x] Shell recorded as `tenant`.
- [x] Entity base recorded as `EntityBase` for the dedicated PVG service boundary.
- [x] Delete and bulk-delete are explicitly excluded; archive/void is blocked until retention/legal-hold approval.
- [x] Service boundary recorded as dedicated `Diten.PvgService`.
- [x] Build/buy/partner strategy recorded as hybrid, partner-aware internal control wrapper.
- [x] Tenant MVC route, view root, same-origin MVC proxy profile, and Gateway route are recorded.
- [x] Option-set ownership is recorded for the field model.

**Build / test gate state (recorded 2026-08-09; corrected 2026-10-21 - not all items are closed):**

- [x] DCP-004 is `approved` / `ready-for-execution`.
- [x] Frontmatter `status: ready-for-dev` recorded 2026-08-09.
- [ ] Version-bound approval row for the current pack version (CT-APR-01 / CT-APR-02) - none exists;
      `scripts/pack_approval.py check` exit 1 (measured 2026-10-21). Requires an independent review with no open
      blocking finding and an approval by someone other than the author.
- [x] `service` resolved to `Diten.PvgService` (OD-7).
- [x] Current-source correction: `AGENTS.md` §3 lists PVG Service 5011 and `.claude/launch.json` web-verify uses
      5002; the former missing-allocation item is complete. Other recorded gate gaps below remain independent.
- [x] Three consumption ports exist with deny-by-default adapters (`DenyAllFieldSecurityPolicy`,
      `DenyAllWorkflowTransitionGate`, `DenyAllEvidenceLinkPort`), plus a fourth `DenyAllPermissionGate`.
- [ ] Port conformance suite C-01 ... C-17 mapped to tests - not mapped (G-12).
- [ ] Interface contracts for MOD-0018, MOD-0021, and Blueprint MOD-0040 / TRACE-BUNDLE - open; not closed against
      any runtime (PvgService references no `Diten.Platform.Common` project).
- [x] Interface contracts for MOD-0019, MOD-0023, and MOD-0031 substituted for the build gate by fail-closed ports
      (not approved).
- [x] Retention / legal-hold removed from the critical path by dropping archive/void from slice 1.
- [x] Build/buy/partner integration boundary decided as hybrid, partner-aware internal control wrapper (OD-7).
- [x] Gateway route family in NET-001 upstream/downstream form (four entries measured).

**Operational runtime gate (all open - do not check without owner evidence):**

- [ ] MOD-0018 owner signs `PVG-MOD0230-RBAC-Contract v1`.
- [ ] MOD-0019 Data Masking & Row/Field Security ships and its owner signs `PVG-MOD0230-FieldSecurity-Contract v1`.
- [ ] MOD-0021 owner signs `PVG-MOD0230-AuditEvent-v1` and the audit-write path (AC-11) is in place.
- [ ] MOD-0023 Workflow/Inbox v1 ships and its owner signs `PVG-MOD0230-WorkflowTransitionGate-v1`.
- [ ] MOD-0031 Evidence Linking Service ships and its owner signs `PVG-MOD0230-EvidenceLink-v1`.
- [ ] The trace authority signs `PVG-MOD0230-TraceBundle-v1`; MOD-0041 / Ops signs `PVG-MOD0230-ObservabilityErrorModel-v1`.
- [ ] A retention / legal-hold owner is named and signs `PVG-MOD0230-RetentionLegalHoldArchiveVoid-v1` before archive/void is added.
- [ ] Port allocated in `AGENTS.md` §3.
- [ ] All non-production port adapters and the `Pvg:Runtime:UseNonProductionAdapters` switch are removed from the environment.
- [ ] MOD-0230 operational runtime authorization is granted and the runtime flag is bound to it.
- [ ] Revision 04: the MOD-0290, MOD-0150, and MOD-0288 owners sign their read contracts, the country-list source is
      settled with the MOD-0048 owner, and QPPV confirms the AL-2 timestamp trust, the AL-4 values, and AL-5.

## MOD-0230 Runtime Authorization Packet (Draft / Not Approved)

This packet records the minimum evidence required before MOD-0230 can enter **operational runtime**. It authorizes
nothing. Build/test work - including starting the host locally, the Gateway route family, and the tenant UI - is
authorized by "Build Authorization (Non-Production) - 2026-08-09", not by this packet. The "Allowed Paths" and
"Forbidden" lists below apply only to the first operational-runtime slice.

Current decision: **NO-GO for PVG operational runtime**. The only future runtime path that may be requested first is
MOD-0230 backend-only, fail-closed runtime. MOD-0231, MOD-0232, and MOD-0234 operational runtime remain blocked until
MOD-0230 runtime handoff evidence and their own downstream gates are approved.

### Current Handoff Evidence - `MOD0230HandoffReference v0.1` Build/Test

The current implemented handoff shape is **`MOD0230HandoffReference v0.1` for build/test only**. It is a narrow,
non-operational reference used to prove local class-library handoff shape and downstream fail-closed behavior. It is
not the future owner-approved operational handoff contract.

Implemented v0.1 fields:

| Field | Status | Notes |
|---|---|---|
| `IntakeDraftId` | Implemented in v0.1 | Local build/test intake draft reference only. |
| `IntakeNumber` | Implemented in v0.1 | Trace/display reference; not a client authority for canonical identity. |
| `ReceivedAtUtc` | Implemented in v0.1 | Timestamp handoff context only. |
| `TriageOutcomeCode` | Implemented in v0.1 | Triage outcome code reference only; workflow owner approval still required for operational routing. |
| `RouteTargetQueueCode` | Implemented in v0.1 | Queue code reference only; MOD-0023 queue/assignment authority still required. |
| `EvidenceLinkReferenceIds` | Implemented in v0.1 | Evidence link references only; MOD-0031 evidence completeness remains blocked. |

External server context, not client-supplied handoff fields:

- `TenantId` is server-resolved from tenant context. It must not be supplied by client payload, query string, or
  handoff message body as authoritative data.
- Correlation / trace context is server-resolved from Blueprint MOD-0040 / TRACE-BUNDLE behavior, including the
  approved correlation header path. It is not a client-owned handoff business field.

Future `MOD0230HandoffReference v1` operational handoff remains blocked until owner approval. The following planned
operational fields are **not produced by BE-01 or BE-02** and must not be treated as available downstream:

- intake/source context such as `IntakeChannel`, `SourceType`, `SourceReference`, and `ReporterType`
- restricted PHI/PII context such as `ReporterContactSummary`, `PatientSubjectCode`, `EventOnsetDate`,
  `AdverseEventNarrative`, and `SuspectProductText` (replaced by the product list in revision 04)
- regulated safety context such as `Seriousness`, `IntakePriority`, `TriageReason`, and workflow lifecycle metadata
- the revision 04 intake fields (product list, `AwarenessAtUtc`, `CompanyRecipientPersonId`, `EventCountry`,
  `ReportType`, the validity criteria and result, reporter source, link, and snapshot)
- workflow instance / assignment metadata beyond the v0.1 `RouteTargetQueueCode` reference
- evidence completeness status or evidence-pack content beyond v0.1 reference IDs

Downstream modules may consume v0.1 only as build/test evidence. They must continue to block operational runtime
until the v1 owner-approved handoff contract, masking, workflow, evidence, audit, tenant, and trace proofs are closed.

### Required Approval Gates

All gates below must be owner-approved and evidence-backed before MOD-0230 operational runtime work starts:

- [ ] MOD-0230 operational runtime authorization explicitly granted by the user / PVG system owner / Enterprise Architecture.
- [ ] MOD-0018 RBAC owner approval for runtime permission enforcement, JWT validation, actor context, seed/grant ownership, tenant scope, and deny behavior.
- [ ] MOD-0019 FieldSecurity / masking owner approval for all MOD-0230 fields and every exposed surface.
- [ ] Mandatory (revision 16, OD-PVG-16, `docs/records/decisions/2026-11/pvg-mod0230-g25-karar-01.md`): MOD-0019 field
      masking applied to the 15 stored fields the item response returns ("Edit Keeps Stored Data", rule 3), and the
      "PHI/PII And Regulated Safety Controls" response rule met; the build/test exception of revision 16 does not carry
      into operational runtime.
- [ ] MOD-0021 AuditEvent owner approval for append/event shape, outage behavior, redaction, and correlation propagation.
- [ ] MOD-0023 Workflow/Inbox owner approval for gate-before-commit triage/route behavior.
- [ ] MOD-0031 EvidenceLink owner approval for required evidence links, completeness rules, outage behavior, and no fake packs.
- [ ] TRACE-BUNDLE / Blueprint MOD-0040 trace authority approval for canonical IDs, external-reference non-authority, and correlation.
- [ ] MOD-0041 / Ops observability and regulated error-model owner approval for telemetry/error redaction and outage behavior.
- [ ] Retention / legal-hold / archive-void decision approved, even if archive/void remain absent in the first runtime slice.
- [x] Port prerequisite complete in current source: `AGENTS.md` §3 PVG Service 5011; local web-verify override 5002 (OD-PVG-7). This alone does not open operational runtime.
- [ ] Service-local `appsettings*.json` policy approved.
- [ ] Startup fail-closed policy approved (OD-PVG-5) and the runtime flag bound to approval evidence (OD-PVG-6).
- [ ] No-PHI/PII logs, traces, metrics, audit metadata, validation errors, and regulated errors proof supplied.
- [ ] Tenant isolation proof supplied, including the Gateway-service context contract (OD-PVG-2).
- [ ] Revision 04 read contracts (MOD-0290, MOD-0150, MOD-0288), the country-list source (MOD-0048), and the QPPV
      confirmations for AL-2, AL-4, and AL-5 recorded.
- [ ] `pvg.*` keys tied to the tenant's subscription on the role screen and at login (revision 15; record
      `pvg-mod0230-kapali-kayit-01.md`, CT reading 2, open to the owner at that revision's approval). Today
      `GetTenantAssignablePermissionsQueryHandler` (role screen) and `AssignPermissionCommandHandler` (grant) check only the
      permission's scope, and `TenantEffectivePermissionResolver` (login and token refresh) filters by subscription only
      PPM keys. `IsTenantAssignable: false` closes subscription, not the role screen: once the keys exist in an
      environment, that environment's tenant administrators see them and can grant them. This change is Auth code; ask
      first when it is due (XMC-001). The default `Viewer` template and the `SuperAdmin` auto-grant ("Closed Catalog
      Registration") are read at the same time.
- [ ] The catalog value changed as well as the code. `IsTenantAssignable` is seed-once in
      `RegisterModuleManifestCommandHandler`: a re-push never overwrites it, so a manifest change alone leaves the module
      non-assignable. Opening needs the catalog row changed (`UpdateModuleCatalogItemCommandHandler`) and the top-level
      page set to `IsNavigationVisible: true`, which ends the pack-scoped exception.

### Allowed Paths After Explicit Runtime Approval

Only these paths may be considered for the first approved MOD-0230 operational runtime slice:

- `services/Diten.PvgService/src/Diten.PvgService.Api/**`
- `services/Diten.PvgService/src/Diten.PvgService.Application/RegPvBase/**`
- `services/Diten.PvgService/src/Diten.PvgService.Domain/RegPvBase/**`
- `services/Diten.PvgService/src/Diten.PvgService.Infrastructure/RegPvBase/**`
- `services/Diten.PvgService/tests/**`
- service-local solution/project files required to wire the approved backend runtime slice
- service-local `appsettings*.json` only when it contains no secrets, no PHI/PII, no partner credentials, and no permissive fallback

### Forbidden Until Separately Approved

For the operational runtime slice (build/test work under the build/test gate is unaffected):

- `frontend/**`
- `gateway/**`
- seeds, fixtures, sample PHI/PII, or sample regulated safety data
- jobs, collections, migrations, repositories, Mongo, or persistence paths unless specifically approved in the runtime packet (the build/test Mongo store of DL-10, revision 14, and the closed catalog registration of DL-11, revision 15, do not carry into operational runtime)
- partner integration
- AI behavior
- archive, void, export, delete, or bulk-delete
- MOD-0231, MOD-0232, or MOD-0234 operational runtime
- production use, supplier qualification, CSV validation, or deployment

### Validation Required Before Runtime Work Can Be Accepted

- `git diff --check`
- focused `Diten.PvgService` build and tests
- API startup fail-closed tests
- no client-supplied `TenantId` tests
- cross-tenant read/write denial tests
- missing RBAC, FieldSecurity, AuditEvent, WorkflowTransitionGate, EvidenceLink, trace/correlation, and error-model block tests
- no sensitive echo tests for results, logs, traces, metrics, validation errors, regulated errors, and audit metadata
- per-field masking tests for the 15 stored fields of the item response (revision 16, OD-PVG-16): a field the MOD-0019
  policy masks or denies is masked or absent in the response
- appsettings policy tests proving no permissive fallback and no production use of non-production adapters
- role-screen and login tests proving that a `pvg.*` key is neither listed, nor grantable, nor carried in the token for a tenant without the subscription (revision 15, `GetTenantAssignablePermissionsQueryHandler`, `AssignPermissionCommandHandler`, `TenantEffectivePermissionResolver`), and a catalog read showing the `IsTenantAssignable` change, which `RegisterModuleManifestCommandHandler` does not make on a re-push
- no forbidden path changes
- no archive, void, export, delete, or bulk-delete runtime surface

## Test Expectations

Slice 1 test expectations - **required before slice 1 is accepted**. Thresholds: 0 failed in every listed suite and
`known_failures.py check` exit 0 (there are no PVG rows in `tests/known-failures.tsv`, so any red fails).

| What | Command (repo root) | Threshold |
|---|---|---|
| API suite (CI suite `pvg-api`) | `dotnet test services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Diten.PvgService.Api.Tests.csproj -c Debug --logger "trx;LogFileName=pvg-api.trx"` | 0 failed; baseline 36/36 (E2, 2026-10-20) |
| RegPvBase suite (CI suite `pvg-regpv-base`) | `dotnet test services/Diten.PvgService/tests/Diten.PvgService.RegPvBase.Tests/Diten.PvgService.RegPvBase.Tests.csproj -c Debug --logger "trx;LogFileName=pvg-regpv-base.trx"` | 0 failed; baseline 88/88 |
| Other PVG suites sharing the host (`pvg-case-processing`, `pvg-meddra-coding`, `pvg-signal-management`) | `dotnet test` on each project under `services/Diten.PvgService/tests/` | 0 failed |
| Known failures | `python3 scripts/known_failures.py check <trx> --suite <suite>` for each TRX | exit 0 |
| UI test | `npx vitest run tests/pvg-case-intake-triage-ui.test.js` in `frontend/Diten.Web` | 0 failed |
| MVC proxy C# tests (revision 13; AC-20 W7, AC-32) | `dotnet test frontend/Diten.Web.Tests/Diten.Web.Tests.csproj -c Debug --filter "FullyQualifiedName~PvgCaseIntakeTriageWebTests"` | 0 failed |
| Nav l10n guard (revision 15; AC-36 (f)) | `dotnet test frontend/Diten.Web.Tests/Diten.Web.Tests.csproj -c Debug --filter "FullyQualifiedName~NavManifestL10nGuardTests"` | 0 failed |
| DataTable verifier | `python3 .antigravity/scripts/verify_datatable_page.py . --area Pharmacovigilance --module CaseIntakeTriage --reference compact --api-profile proxy --format gaps` | only recorded known deviations (AC-14) |
| DCP-002 identity | `python3 .antigravity/scripts/verify_module_id.py . --check-id MOD-0230 --name "Case Intake & Triage"` | exit 0 |
| Whitespace | `git diff --check` | clean |

Behaviour that the suites must cover (each with at least one named test):

- Tenant isolation: cross-tenant read and write answer like an unknown id with no data, today 409 (AC-35 (b)), 404 with
  AC-6 (DL-4); caller-supplied tenant / actor
  headers have no effect (AC-5).
- Authorization: 401 / 403 paths; permission before validation (AC-7); one key family (AC-4); controller
  permission checks (`RequirePage` / `RequireJson`) and UAS-001 (AC-2, AC-3).
- Per-field PHI/PII sensitivity, masking, row/field deny, and missing-policy fail-closed tests.
- Audit write failure blocks the mutation (AC-11); single-record read audit and its write-failure behaviour (AC-18);
  correlation/TRACE-BUNDLE, evidence-link, workflow/inbox failure-path tests.
- Raw PHI/PII/free text absent from logs, traces, metrics, audit payloads, validation errors, and regulated error
  responses.
- Startup fail-closed (AC-8) and configuration scans (AC-9, AC-10). The configuration key for scans is the code's
  `Pvg:Runtime:*` family.
- Gate-before-commit: no state-changing path commits without an `Allowed` transition result in the same correlation
  scope.
- Concurrency 409 (AC-12 store and application, AC-19 API, AC-20 screen).
- List paging beyond 100 records with correct total and filtered counts (AC-19 API, AC-20 screen).
- Revision 04 intake fields (2026-10-22, decision record `docs/records/decisions/2026-10/pvg-mod0230-intake-fields-01.md`):
  product list and the MOD-0290 fail-closed rule (AC-21, AC-22); awareness <= received and the recipient
  (AC-23, AC-24); event country with "unknown" and no hardcoded list (AC-25, AC-26); report type (AC-27); validity
  result, the "at least one suspect product" rule, "unknown" country not an identifier, and no deletion of an invalid
  record (AC-28); the reporter selection contract (directory + id pair, server-set source), link, snapshot, local
  snapshot-edit payload, the one-time CRM search with its KR-5 trigger (first save with the reporter name filled and
  the MOD-0150 contract present, including records named before the contract), and its
  priority and permanence after a user's link removal
  (`ReporterCrmSearchState`, KR-4) (AC-24, AC-29, AC-30); the country rule table and the kept stored
  "unknown" (AC-25, AC-26); API shape (AC-31); screen and seven-language labels (AC-32); audit payload of codes and ids
  only and the real audit write of a snapshot edit, CRM and person directory (AC-33). Items marked "after ..." are measured only after that owner or
  QPPV approval; until then their fail-closed tests (AC-21, AC-23, AC-25, AC-29) are the measurable part. The
  existing `SuspectProductText` tests (5 test files, G-17) are changed in DL-2, not deleted without replacement.
- Revision 13 (2026-10-28, `docs/records/decisions/2026-10/pvg-mod0230-secenek-kaynagi-01.md`,
  `docs/records/decisions/2026-10/pvg-mod0230-ceviri-dl7b-01.md`): the options endpoint serves only `PvgIntakeOptionSets`,
  in ordinal order, behind the JWT and the tenant context check, with no tenant data, and `options` is a reserved id
  segment (AC-34); the screen reads options only through the MVC proxy under the read key and shows the resx name or the
  code itself (AC-32); the four triage criteria end to end after QPPV (AC-28); the proxy page mapping in C# (AC-20, W7);
  no English echo in the six other languages outside named exceptions (AC-15); the verifier's known deviation by
  category (AC-14).
- Revision 14 (2026-10-29, `docs/records/decisions/2026-10/pvg-mod0230-kalici-depo-01.md`, `-03.md`): the Mongo driver
  only in `Diten.PvgService.Persistence`, every index tenant-first and as the catalog declares it, the Mongo store
  refused on a production-like host and never selected by committed configuration, soft delete honoured by every read,
  no delete member, only named hosted services (AC-13); the store contract on the Mongo store, tenant isolation at the
  store and the API, a draft that survives a host restart, `CreatedBy` / `UpdatedBy` from the validated subject, writes
  inside a Mongo transaction, a start refused when the store or transactions are unavailable, readiness 503 for an
  unreachable store, and the test harness rules (AC-35). Mongo tests start their own single-node replica set from
  `DITEN_TEST_MONGOD` (never port 27017), share one fixed database name, isolate by a fresh `TenantId` per test
  (DB-010), and are never skipped. The architecture suite `tests/architecture/TenantArchitecture.ArchitectureTests`
  reports 0 failed after DL-10.
- Revision 15 (2026-10-31, `docs/records/decisions/2026-10/pvg-mod0230-kapali-kayit-01.md`): the manifest
  matches the code - non-assignable, hidden, four pages, five keys, each a real constant in the service and the
  controller (AC-36); the registration is inert and harmless - no call without key or URL or on a production-like host,
  values from the environment only, start not blocked, bounded attempts, no effect on readiness, nothing secret logged,
  one named hosted service (AC-37); the nav l10n guard green with the two keys (AC-36 (f)); the live catalog, Auth,
  assignable-list, 200 / 403, and controlled-refusal measurement with an unchanged store (AC-38); a triage body with the
  outcome as the form sends it reaches the permission gate (AC-39, DL-4).
- Revision 16 (2026-11-19, owner "şimdi düzelt" on G-25; slice DL-12): an update of a triaged or routed draft refused
  with 409 and nothing changed, only `IntakeCreated` / `IntakeUpdated` updatable, the triage and route fields never
  erased (AC-40); the 15 stored fields in the item response, and none of them when field security refuses (AC-41); the
  Edit form prefilled, a save without a change that keeps every stored field, and the refusal sentence in seven languages
  (AC-42); another tenant and a caller without the key never told "not editable" (AC-40 (d)); the `" Mongo"` row (AC-43); no
  store read before the permission gate in AC-39 (a)'s test (AC-44). Service tests run the real host with an
  `HttpClient`; allow stubs exist in test code only.
- REG-PV-BASE port conformance C-01 ... C-17: the document `docs/reference/architecture/pvg-reg-pv-base-port-contracts-v1.md`
  is committed, but its type names and configuration key are not in the code (G-12). **Until the type names are
  aligned with the code, or a C-id-to-test mapping is recorded, this criterion is unmapped and cannot be checked.**
- Gateway route smoke through `http://localhost:5000/api/pv-case-intake-triage` after any route change (E3 G-series).
- Browser smoke of the tenant UI (Diten.Web -> proxy -> Gateway -> service): not run yet; requires Auth, Mongo, and a
  tenant login.

Revision 20 adds snapshot/race/policy, lossless actual MVC-to-store round trip, exact UTC ticks, intentional edits,
complete-detail fail-closed checks, Edit-only optional-field validation, independent marker guards and AC-45 platform-
harness tests described above. These are requirements, not results. Test alias/reference, embedded Node/RPC and same-
runner CI preparation remain unbuilt/unmeasured; no test execution is claimed. Human bounded build/test consent is recorded, with final-version record/dispatch gates still open.

<details>
<summary>Tarihsel revision 21 test bütçesi ve WIP prosedürü</summary>

Revision 21 extends only the existing Windows environment-preparation criterion. Its target ACL test must measure
both exact UnauthorizedAccessException paths, real before/after access, original DACL/finally and private cleanup.
The candidate/source interval is baseline 58920519 through all three final test-file changes; all six separate
compiling RED/original GREEN/hash pairs and Windows full-API/Mongo evidence are PREP E2 outputs. Unix chmod stays
source-preserved, with no runtime claim until existing service-tests pvg-api/ubuntu-22.04 provides final-PR source-
bound target/full TRX 0 failed/0 skipped. Use H ∈ parents(M) and tree(M)==tree(H) proof first, existing dispatch
exact-checkout proof only if needed; no workflow edit, new step/input or extra routine matrix run. Changed H, pending,
red or unbound results block final PR merge/WP DONE, not the earlier gated PREP/feature sequence. Old dirty WIP is
preserved and transplanted only after clean replacement normal gate 0 with canonical LF/hash proof, never checkpointed.
The independent five-fixed-row ledger correction has its own worker/prompt and no product/test acceptance waiver.

</details>

Revision 23 test bütçesi ve gerekli kanıt üstteki güncel bölümde tanımlıdır: tek metot, hedef + tam Windows API, sekiz ayrı derlenen negatif ve gerçek final Unix CI. Eski patch taşınmaz; yeni kaynağa eski PASS aktarılmaz.

## Ready-for-dev Checklist

- [x] Revision 23 dar insan kapsam onayı 26 Kasım kararında kayıtlıdır.
- [ ] Revision 23 exact son bayt formal/HIGH kayıtları, normal prompt/registered gate 0 ve ayrı Root GO henüz yoktur; ready-for-dev metadata tek başına üretim koduna izin vermez.

Aşağıdaki eski checklist maddeleri tarihsel sürümlere bağlıdır; yeni revizyonun kapı sonucu değildir.

- [x] Required governance files read.
- [x] DCP-002 preflight passed.
- [x] Revision 21 retains ready-for-dev/build-open human scope consent, including the two narrow additions in pvg-mod0230-extra-scope-approval-01.md; operational runtime stays closed. New exact-version formal review/HIGH records and normal prompt/dispatch gates remain separate requirements.
- [ ] Version-bound approval row for the current pack version (CT-APR-01 / CT-APR-02) - none; independent reviews 01
      and 02 returned "UYGUN DEĞİL"; review 03 (`execution/approvals/reviews.tsv` row 4) returned "UYGUN" for version
      `f5ca98e3`, and no approval row for that version remains: the unpushed approval-row commit and its revert were
      dropped when the branch history was rebuilt on 2026-10-22 (approvals.tsv is append-only; the intake-fields
      decision record names option a, which this rebuild replaced). Revision 04 (2026-10-22) changes the pack and needs
      review 04 and a new row.
- [x] DCP-004 promoted to `approved` / `ready-for-execution` (2026-08-09).
- [x] W-3A0 scope per OD-2: W-3A0-Lite gates build/test; W-3A0-Full gates operational runtime.
- [ ] MOD-0018 RBAC / permission contract - **open**. Build gate substituted by `DenyAllPermissionGate` only; no JWT
      validation; header-supplied context (G-1, G-2). Corrected 2026-10-21 from "resolved against merged runtime".
- [~] MOD-0019 masking / row-field security - **ported**, not resolved. Build gate satisfied by `DenyAllFieldSecurityPolicy`; operational runtime blocked.
- [ ] MOD-0021 AuditEvent v1 - **open**; no audit write and no substitute (G-5). Corrected 2026-10-21 from "resolved".
- [~] MOD-0023 Workflow/Inbox v1 - **ported**, not resolved. Build gate satisfied by `DenyAllWorkflowTransitionGate`; operational runtime blocked.
- [~] MOD-0031 Evidence-Link - **ported**, not resolved. Build gate satisfied by `DenyAllEvidenceLinkPort`; operational runtime blocked.
- [ ] Blueprint MOD-0040 / TRACE-BUNDLE - **open**; local correlation header check only. Corrected 2026-10-21 from "resolved".
- [ ] MOD-0041 observability / regulated error model - **open** (G-6, G-8).
- [x] `service` resolved to `Diten.PvgService`.
- [x] Port allocated: current `AGENTS.md` §3 lists PVG Service 5011; `.claude/launch.json` web-verify is 5002.
      No AGENTS/launch/port change is part of this slice; other operational blockers remain.
- [x] `shell` resolved as `tenant`.
- [x] `entity_base` recorded as `EntityBase` for the dedicated PVG service boundary.
- [x] Create/edit user-entered fields defined and marked required/optional.
- [x] PHI/PII/sensitive-field matrix recorded for every intake field.
- [x] `form_field_count` recorded as `25` (revision 05, 2026-10-22: create/edit fields only; revision 04 recorded `32` and the pack before it `16`, both including triage / route inputs); `golden_reference` recorded as `compact` (unchanged).
- [x] `data_mode` declared - `server` in the frontmatter (OD-PVG-8, decided 2026-10-21).
- [x] Validation rules recorded (max lengths, cross-field rules, planned index decisions, fail-closed behaviour).
- [x] Option-set ownership recorded for intake, source, reporter, seriousness, priority, triage outcome, and route queue;
      revision 04 adds report type, product role, reporter source, validity result, country, product, and person
      references (owners in "Option-Set Ownership").
- [ ] Permission-key family and actor/role matrix approved - **open** (OD-PVG-1: key family
      `pvg.case-intake-triage.*` approved 2026-10-27; the actor/role matrix still needs MOD-0018 owner approval).
      Corrected 2026-10-21 from "approved".
- [ ] Backend File Convention matches Golden Reference - **no**; the measured deviation (G-11) is a documented
      deviation (technical debt) for slice 1 by owner decision OD-PVG-4 (2026-10-21).
- [ ] Audited Events table covers every write command with a path - table present; no path exists (OD-PVG-9: PVG
      side decided 2026-10-21; awaiting the K4 shared forwarder package and the MOD-0021 owner contract). The
      single-record read row (AUD-001 §7) was added 2026-10-22 under the same dependency (AC-18).
- [n/a] Retention, archive/void activation, and legal-hold policy - **removed from slice 1 scope**; required before archive/void is ever added.
- [x] Build/buy/partner integration boundary recorded as hybrid, partner-aware internal control wrapper.
- [x] Gateway route family defined per NET-001 and assigned to integration-agent.
- [ ] Test expectations concrete - commands and thresholds listed; C-01 ... C-17 unmapped (G-12).
- [ ] Page help texts (UXH-001) - not measured in this revision.
- [ ] Revision 04 intake fields (AL-1 ... AL-7) - recorded in this text; not in code (G-17 ... G-22); read contracts
      with MOD-0290, MOD-0150, MOD-0288, the country-list source, and the QPPV confirmations are open. Independent
      review 04 returned "UYGUN DEĞİL" (1 ENGEL, 4 ORTA); revision 05 addresses F-1 ... F-5 and needs independent
      review 05 and a new version-bound approval row. Owner decisions OD-PVG-11 and OD-PVG-12, opened in revision 05,
      are closed by `pvg-mod0230-intake-fields-03.md` KR-1 and KR-2 (2026-10-22); KR-3 settles the country copied from a
      linked source. Independent review 05 of revision 05 returned "KOŞULLU" (0 ENGEL, 1 ORTA: F-1); revision 06
      addresses F-1 under `pvg-mod0230-intake-fields-04.md` KR-4. Independent review 06 of revision 06 returned
      "KOŞULLU" (0 ENGEL, 1 ORTA: F-1, unmeasurable search trigger); revision 07 addresses F-1 under
      `pvg-mod0230-intake-fields-05.md` KR-5 and needs independent review 07 and a new version-bound approval row for
      its version.
- [ ] Revision 15 closed catalog registration (DL-11, AC-36 ... AC-38) - recorded in this text; not in code. Needs
      this revision's pre-review, independent review, and HIGH approval (KK-4). Its approval does not wait for the store
      (KK-12, which changes KK-5 and KK-7). WP-0230-DL10-R1 `INTEGRATED` in the queue is DL-11's own prerequisite in "Teslim
      dilimleri"; this order adds no prerequisite to any other slice (DCP-004 §8 item 6). DL-5's existing prerequisite on DL-10
      is the same state.
- [x] Revision 20 base consent remains recorded in
      pvg-mod0230-rev20-owner-approval-01.md; revision 21 adds only the ACL method and separate five-row administrative
      correction under pvg-mod0230-extra-scope-approval-01.md. New formal version records are not marked complete.
- [ ] Each PREP-WIN/PREP-WEB product WP needs its own normal prompt/HIGH review, final-version formal pack approval
      and passed dispatch gate; its feasibility is output, not its dispatch precondition. Main feature needs both E2
      outputs independently verified/integrated and its own gate. The real GitHub Linux Phase 1 result remains a final
      PR closure condition. Actual WP state is in CT-QUEUE/gate; no implementation/test/sabotage success is claimed.

## Implementation Notes

- **2026-08-09 promotion.** DCP-004 is `approved`; this pack is `ready-for-dev` for the **build/test gate only**.
  The operational runtime gate remains closed. Do not read `ready-for-dev` as production authorization.
- **2026-10-21 revision after independent review 01.** Findings F-1 ... F-7 and the Control Tower comparison note
  items are addressed in this text: RBAC, AuditEvent, TRACE-BUNDLE, and observability contracts returned to open;
  self-approval entries withdrawn as owner approvals; permission-key mismatch, controller scope, startup
  fail-closed, configuration key, gate boundary, port source, error model, check order, persistence, file layout, and
  conformance-suite mapping recorded as facts with open decisions; delivery slices rebuilt.
- **2026-10-21 owner decisions OD-PVG-1 ... OD-PVG-10.** Recorded in "Open Decisions (Owner Decision Pending)" from
  `docs/records/decisions/2026-10/pvg-mod0230-open-decisions-01.md@4fe62fdc3`. Applied in this revision: frontmatter
  `data_mode: server` (OD-PVG-8), the documented backend deviation (OD-PVG-4), the binding startup form (OD-PVG-5),
  the verifier known deviation (OD-PVG-10). The six rows that wait for another owner change no code target until that
  approval is recorded.
- **2026-10-22 revision after independent review 02.** Review 02 of pack version `b48500cf` returned "UYGUN DEĞİL"
  with F-1 ... F-5 (`docs/records/reviews/MOD-0230/2026-10-21-b48500cf.md`; Control Tower comparison note
  `docs/records/reviews/MOD-0230/2026-10-21-b48500cf-ct-karsilastirma-02.md`). Addressed in this text: single-record
  read audit row bound to OD-PVG-9 with AC-18 (F-1); AC-4 scan narrowed to the MOD-0230 surface (F-2); stale-update
  ownership across DL-2 / DL-4 / DL-7 with AC-12, AC-19, AC-20 (F-3); "today" vs "proposed, not in code" for the route
  target and evidence `Pending` wording (F-4); list paging gap G-16 with AC-19 and AC-20 (F-5); the comparison note's
  §3 items 2-4 (read row tied to OD-PVG-9, G-16, REQ-PVG-CRM-01 reference in the role matrix). No decision, approval, or
  frontmatter field changed.
- **2026-10-22 revision 04 - intake fields AL-1 ... AL-7.** Authority: owner decision record
  `docs/records/decisions/2026-10/pvg-mod0230-intake-fields-01.md` (all seven rows "Evet"; AL-2 and AL-6 with
  clarifications), prepared from the owner's questions and REQ-PVG-CRM-01. Applied in this text: product list replacing
  `SuspectProductText` (AL-1), `AwarenessAtUtc` and the company recipient (AL-2), event country (AL-3), report type
  (AL-4), validity criteria and result (AL-5), reporter source, link, snapshot, and the one-time CRM search (AL-6), and
  the hand-off of later items to MOD-0231 / MOD-0233 / an E2B FU (AL-7, "Follow-up Items"). Frontmatter: only
  `form_field_count` changed (16 -> 32); `golden_reference: compact` unchanged (threshold not crossed). Not applied
  until recorded: QPPV (AL-2 timestamp trust, AL-4 values, AL-5), MOD-0290, MOD-0150, and MOD-0288 read contracts; each
  dependent acceptance item says "after ...". New measured gaps G-17 ... G-22; new acceptance items AC-21 ... AC-33. The
  pack version `f5ca98e3` reviewed in review 03 is superseded; no approval row for it remains (unpushed commits dropped
  in the 2026-10-22 branch rebuild; approvals.tsv is append-only); review 04 and a new approval row are required.
  The five points the first record did not settle are decided by the owner in
  `docs/records/decisions/2026-10/pvg-mod0230-intake-fields-02.md` (2026-10-22): the country-list source (EK-1, with
  the AL-3 correction - AL-3 needs the MOD-0048 owner's approval; until the approved ISO 3166-1 alpha-2 list arrives,
  `EventCountry` and `ReporterCountry` accept only "unknown"); `AwarenessAtUtc` required at create with default
  `ReceivedAtUtc` and an earlier moment allowed (EK-2); a reporter with no identifier accepted at create and invalid at
  triage (EK-3); an editable snapshot with field-name-only audit, source unchanged, link kept (EK-4, DL-2); and the
  limits 20 product lines, `LotNumber` 64, reporter name and profession 128 characters (EK-5; review 04 assesses
  them). Still open: the QPPV confirmations (EK-2 trusted timestamp QPPV-02, EK-3 with AL-5) and the MOD-0048 owner's
  approval of the country list (EK-1). Regulatory statements stay general information, QPPV-verified.
- **2026-10-22 revision 05 - independent review 04 findings F-1 ... F-5.** Review 04 of pack version `23c49893`
  (commit `778ccaf05`, the version compared for this revision) returned "UYGUN DEĞİL" with one ENGEL and four ORTA
  (`docs/records/reviews/MOD-0230/2026-10-22-23c49893.md`, sha256
  `bfb5c82f07671fc363220e2e73492c24a78c98461e78f2176b97a28953c6f8b3`; Control Tower comparison note
  `docs/records/reviews/MOD-0230/2026-10-22-23c49893-ct-karsilastirma-04.md`). Applied in this text:
  F-1 (ENGEL) - the reporter selection contract: the request carries the pair `ReporterSelectionDirectory` (`Crm` |
  `PersonDirectory`) + `ReporterSelectionId`, both or neither (one alone -> 400); the server resolves the id in the
  named directory only, tenant-scoped, not-found and cross-tenant -> 404 (OD-PVG-3); the server alone writes
  `ReporterSource` and `ReporterSourceId` (`Manual` without a selection); both are response-only and rejected 400 in a
  request; the same contract in "Entity Fields", "Validation Rules", AC-24, AC-29 ... AC-32, DL-4, and DL-7; AC-32's
  test now measures the selection reference, not a posted reporter source (authority AL-6). F-2 - "Reporter
  identifiers": `ReporterCountry` "unknown" and null are not identifiers; true rejected, false gives
  `InvalidFollowUpRequired` (AC-28; EK-1, EK-3). F-3 - one "Country rule table" for `EventCountry` and
  `ReporterCountry` (list absent / present / interrupted x null / "unknown" / list code), a stored "unknown" received
  unchanged on update is kept, Validation Rules and AC-25 / AC-26 bound to it; cells the decision records do not settle
  are the new open decision OD-PVG-11. F-4 - `form_field_count: 25`; the count table is split by operation; the
  triage inputs (four validity criteria, `TriageOutcome`, `TriageReason`) and the route input (`RouteTargetQueue`) are
  listed separately and not counted; `compact` unchanged. Correction of the record: the first count of 16 already
  included the three triage / route fields, so the true change of revision 04 was 13 -> 25, not 16 -> 32 (comparison
  note 04 §3 item 1). F-5 - AC-30 split: DL-2 keeps the snapshot edit and the locally produced field-name-only payload
  (a local test double is not central audit acceptance); the real audit write moved to DL-5 / AC-33; both cover CRM and
  person-directory (MOD-0288) snapshots (EK-4). Found while writing F-1: removing an existing reporter link on update is
  not settled by any record -> new open decision OD-PVG-12 (until decided, an update that drops the pair on a linked
  record is rejected 400). OD-PVG-1 ... 10 unchanged. No other frontmatter field changed. Author: `module-pack-author`
  sub-agent; effort: declared 15, applied: high. Needs independent review 05 and a new version-bound approval row.
  Closed in the same revision 05 (owner, 2026-10-22): OD-PVG-11, OD-PVG-12, and the CRM country-copy gap are settled by
  `docs/records/decisions/2026-10/pvg-mod0230-intake-fields-03.md` KR-1 ... KR-3 - `ReporterCountry` "unknown"
  accepted in every list state and an unchanged stored list code kept in every list state (KR-1, "Country rule table",
  Validation Rules, AC-26); link removal only through the explicit `RemoveReporterLink` marker, marker plus selection
  pair -> 400, an update of a linked record without pair and marker -> 400 as a permanent rule (KR-2, "Reporter
  selection contract", Validation Rules, Failure Path, AC-29, AC-31, AC-32, AC-33); a country copied from a linked
  source is written only if it fits the table at copy time, otherwise `ReporterCountry` stays null and the case is
  opened (KR-3, "What is stored", CRM pre-fill, AC-30). `RemoveReporterLink` is an action marker, not a module field:
  `form_field_count` stays 25.
- **2026-10-22 revision 06 - independent review 05 finding F-1.** Review 05 of pack version `94cbb2d5` (commit
  `67fe7446c`, the version compared for this revision) returned "KOŞULLU" with one ORTA finding
  (`docs/records/reviews/MOD-0230/2026-10-22-94cbb2d5.md`, sha256
  `11a95e61395a67f0e25222380ebb389f1e7651f635ab5d24445af75d5cc0ffe5`; Control Tower comparison note
  `docs/records/reviews/MOD-0230/2026-10-22-94cbb2d5-ct-karsilastirma-05.md`, §1 annex and §3). Authority:
  `docs/records/decisions/2026-10/pvg-mod0230-intake-fields-04.md` KR-4 (owner, 2026-10-22). Applied in this text:
  KR-4 (a) - the save that carries `RemoveReporterLink = true` runs no one-time CRM search and ends `Manual` with an
  empty `ReporterSourceId` and the kept snapshot, even on an exact CRM match; KR-4 (b) - a record whose link the user
  removed is never searched again; only the selection pair links it again. Measured before the change: the revision 05
  text stored nothing that records whether the one-time search had run, so "once" was not enforceable across saves.
  One new system field, `ReporterCrmSearchState` (`Pending` / `Searched` / `ClosedByUserUnlink`), holds both facts;
  it is server-set, response-only, public-metadata, audited by field name only, and not counted
  (`form_field_count` stays 25). Updated: "Entity Fields" (field row, exclusions, "Reporter selection contract", "One
  CRM search"), Validation Rules, Failure Path, Audited Events, AC-29, AC-30, AC-31, AC-33, DL-2, DL-4, DL-5. OD-PVG-1
  ... 12 unchanged; no other frontmatter field changed. Author: `module-pack-author` sub-agent; effort: declared 15,
  applied: high. Needs independent review 06 and a new version-bound approval row.
- **2026-10-22 revision 07 - independent review 06 finding F-1.** Review 06 of pack version `31f02845` (commit
  `5aff9aade`, the version compared for this revision; unchanged in merge `a4fa3e107`) returned "KOŞULLU" with one
  ORTA finding: the trigger of the one-time CRM search ("when the record is completed") was not measurable
  (`docs/records/reviews/MOD-0230/2026-10-22-31f02845.md`, sha256
  `47eb73e47787c28aaa96850cfba0d167a97e036163845f6c9322db02ab1f429d`; Control Tower comparison note
  `docs/records/reviews/MOD-0230/2026-10-22-31f02845-ct-karsilastirma-06.md`, §1 and §3). Authority:
  `docs/records/decisions/2026-10/pvg-mod0230-intake-fields-05.md` KR-5 (owner, 2026-10-22, option A, with the
  owner's clarification of the same day). Applied in this text: the search runs in the **first** save (Create or
  Update) on a `Manual`, `Pending` record after which `ReporterNameOrInitials` is filled (non-empty after trimming)
  and the MOD-0150 read contract is present - exactly one search call, state `Searched`; before it `Pending` and zero
  calls; after it no search. There is no "empty before" condition: "once" is held by `ReporterCrmSearchState`, so a
  record named before the contract is searched once in its first save after the contract. The five server-checked
  conditions and the boundary cases are written under "One CRM search for a typed reporter"; the sentence that kept
  the old trigger is removed; KR-4 applies unchanged. Updated: "Entity Fields" (`ReporterCrmSearchState` row, "One
  CRM search"), Validation Rules, Failure Path, AC-30 (trigger tests, including
  `Record_named_before_crm_contract_is_searched_once_on_first_save_after_contract` and
  `Crm_read_outage_keeps_pending_and_save_succeeds`), Test Expectations, DL-2. A CRM read outage in the trigger save
  keeps `Pending`, does not reject the save (EK-3), and the search is tried again in the next qualifying save - a
  reading of KR-5's "the first save in which the search can be made", not a new decision. The "empty before, filled
  after" condition of the first draft changed with the owner's clarification of KR-5. OD-PVG-1
  ... 12 and the frontmatter unchanged (`form_field_count: 25`). Author: `module-pack-author` sub-agent; effort:
  declared 15, applied: high. Needs independent review 07 and a new version-bound approval row.
- **MOD-0231 validity field (fact only).** MOD-0231's `SignalMinimumAssessment` carries `CaseValidityStatus` and
  `CaseValidityReason` (G-20). How MOD-0231 consumes the MOD-0230 validity result is the MOD-0231 pack's matter
  (XMC-001); this pack changes nothing there.
- **Platform.Common is not consumed.** The 2026-08-09 text said several contracts were "consumed directly from merged
  `Diten.Platform.Common`". No PvgService project references `Diten.Platform.Common`; authorization, correlation,
  tenancy, and observability are PVG-local or absent.
- **W-3A0-Lite ports.** MOD-0019, MOD-0023, and MOD-0031 do not exist as runtime. MOD-0230 consumes them through
  three PVG-owned ports with deny-by-default adapters, plus a PVG-owned `IPvgPermissionGate`. A port is an interface
  plus a deny default and nothing else - it stores no policy data, hosts no workflow engine, and persists no evidence.
  If a port starts making regulated decisions on its own authority it has become an unauthorized reimplementation and
  must be rejected in review.
- **Port-contract document.** `docs/reference/architecture/pvg-reg-pv-base-port-contracts-v1.md` is committed. Its
  type names, project path (`tests/Diten.Pvg.Application.Tests/RegPvBase/`), and configuration key differ from the
  code (G-12). DCP-004 §10 still says this material is "pending ... not normative until committed"; DCP-004 is not
  changed by this pack.
- **Registry defect - MOD-0019.** As of 2026-08-09, `MOD-0019 Data Masking & Row/Field Security` is
  Blueprint-canonical (W-3, Build, `SEC-DATA-BUNDLE`) but had **no row** in
  `execution/registries/module-id-registry.md`. A row has been added, but MOD-0019 still has no owner and no module
  pack, which is why `PVG-MOD0230-FieldSecurity-Contract v1` could never have been signed.
- **Registry defect - MOD-0040.** The repo registry row for `MOD-0040` is a **deprecated alias to MOD-0288**
  (Organization, Person & Position Directory). The Blueprint MOD-0040 is `Canonical ID & Correlation Standard`.
  This pack means the Blueprint one. Do not resolve `MOD-0040` through the registry row.
- **Route correction.** The earlier `/api/v1/pharmacovigilance/case-intake-triage` **upstream** proposal violated
  NET-001. Corrected to upstream `/api/pv-case-intake-triage`, downstream `/api/v1/pv-case-intake-triage`.
- **Port.** The 2026-08-09 text called 5011 "verified free" and pointed to `.antigravity/rules/ports.md`. Both are
  withdrawn: the port source is `AGENTS.md` §3, where 5011 awaited an Enterprise Architecture decision, and
  `.claude/launch.json` used 5011 for `web-verify` (G-13). Since 2026-10-27 (OD-PVG-7) 5011 belongs to
  `Diten.PvgService` and `web-verify` uses 5002; the §3 table row waits for a setup PR that makes room.
- **Inspection note corrections.** The PVG-M1-02 inspection note says 4 Gateway routes carry `AuthenticationOptions`
  (actual: 2) and that no `pv.*` key exists in the repo (the service checks `pvg.mod0230.intake.*`). This pack uses
  the corrected facts; correcting the note itself is Control Tower work.
- **Domain-config wording.** Domain-config says MOD-0231 / MOD-0232 / MOD-0234 have no API host; the MOD-0230 host
  registers their application services as composition-only wiring ("Runtime Constraints"). This pack is the higher
  authority; the wording difference is recorded only.
- Frontmatter decisions: `shell: tenant`, `entity_base: EntityBase`, `form_field_count: 25` (revision 05; 32 in revision 04 and 16 before it, both including triage / route inputs),
  `golden_reference: compact`, `data_mode: server` (OD-PVG-8), `service: Diten.PvgService`, `service_port: 5011` (OD-PVG-7 approved 2026-10-27; not yet in the `AGENTS.md` §3 table).
- Route/API profile: tenant MVC route `/Pharmacovigilance/CaseIntakeTriage`, view root
  `frontend/Diten.Web/Views/Pharmacovigilance/CaseIntakeTriage/**`, same-origin MVC proxy, Gateway family
  `/api/pv-case-intake-triage` upstream to `/api/v1/pv-case-intake-triage` downstream.
- Option-set ownership reconciled 2026-08-04: static PVG controlled lookups cover IntakeChannel, SourceType,
  ReporterType, and Seriousness; IntakePriority, TriageOutcome, and RouteTargetQueue require workflow/reference
  ownership contracts as recorded in Validation Rules.
- Delete policy reconciled 2026-08-04: no hard delete, no bulk delete, no normal user delete. Archive/void only
  after retention/legal-hold approval, with reason, actor, UTC timestamp, correlation id, and AuditEvent; blocked
  under legal hold.
- MOD-0230 is Blueprint W-3. MOD-0231/MOD-0232/MOD-0234 urgent W-3 slice handling is governed by DCP-004 and does not change this pack's canonical identity.
- REG-PV-BASE is the minimum integration contract for this module: SSO+RBAC/ABAC, PHI/PII masking hooks, AuditEvent v1, Workflow/Inbox v1, Evidence-Link, OTel, Correlation-ID, and Error Model.
- MOD-0004 and MOD-0063 remain downstream DCP-004 / MOD-0234-facing gates unless MOD-0230 explicitly emits
  signal analytics, semantic metric IDs, or data-product outputs in a later approved scope.
- Governed-AI / High-risk Blueprint markers are recorded as blockers for AI behavior, not implementation permission.

## Follow-up Items

MOD-0230's own follow-ups (other owners' work is listed under "Teslim dilimleri" as outside every slice):

- Close build-gate gaps G-1 ... G-22 through slices DL-2 ... DL-8 (G-17 ... G-22: revision 04 intake fields). G-23 has no
  slice; it waits for OD-PVG-14. G-24 belongs to DL-4 (AC-39). G-25 belongs to DL-12 (revision 16, owner 2026-11-19; AC-40 ... AC-42).
- Revision 04: ask the MOD-0290, MOD-0150, and MOD-0288 owners for their read contracts and the MOD-0048 owner for the
  country-list source; ask QPPV for AL-2 timestamp trust, the AL-4 values, and AL-5. Drafts only; nothing is sent by
  this pack.
- Record the owner answers to OD-PVG-1 ... OD-PVG-10 in this pack - done in this revision (2026-10-21). The other
  owners' approvals named for OD-PVG-1, 2, 6, and 7 were given on 2026-10-27 (revision 11); still open for OD-PVG-3
  and 9, and the `AGENTS.md` §3 row for 5011 waits for a setup PR.
- Align the port-contract document's type names and configuration key with the code, or record a C-id-to-test map (G-12).
- After real MOD-0019, MOD-0023, and MOD-0031 ship: replace the three non-production adapters and remove the
  `Pvg:Runtime:UseNonProductionAdapters` switch.
- Declare `data_mode` in the frontmatter (OD-PVG-8) - done in this revision (`data_mode: server`).

Out of slice 1, requiring their own approval:

- Archive / void surfaces, export surfaces, background jobs, seed data. (The one registration push of DL-11 is a startup
  step, not a background job; revision 15.)
- Any AI-assisted intake, extraction, summarization, or routing behaviour.

Named for later modules by AL-7 (2026-10-22) - **future requirements, not that pack's decision**; they are written
into the named pack only by its owner (MOD-0231 / MOD-0233 owners are TBD today), and MOD-0230 does not build them:

- The six seriousness criteria (death, life-threatening, hospitalisation, persistent disability, congenital anomaly,
  medically important) - MOD-0231 Case Processing. The single `Seriousness` value of MOD-0230 is for triage only.
- Duplicate-case check - MOD-0231 (the AL-6 reporter link is its basis).
- Regulatory due date and reporting clock - MOD-0233 Reporting & Submissions (`AwarenessAtUtc` is the input MOD-0230
  provides).
- Case intake via E2B(R3) - a later follow-up (FU) of MOD-0230, only by a separate owner decision; no FU identity is
  reserved here (DCP-002).
- Follow-up of a case - MOD-0231.
- REQ-PVG-CRM-01 system-to-system intake contract - still deferred; it will fill the revision 04 fields (AL-6 path 1).

## Teslim dilimleri

| dilim | ad | kapsadığı bölümler | gerekli kanıt |
|---|---|---|---|
| DL-1 | ortak çerçeve ve kapsam | Build Authorization (Non-Production) - 2026-08-09, Build-Gate Gaps (Measured 2026-10-21), Open Decisions (Owner Decision Pending), Module Summary, Ownership and Boundaries, Repo Scope, Protected Paths, Dependencies, Required Interface Contracts for Build/Test and Operational Runtime, MOD-0230 Owner-Approval Evidence Intake Template, External Owner-Evidence Submission Checklist, MOD-0040 / MOD-0288 Identity Clarification, Runtime Constraints, Acceptance Criteria, Gate State and Acceptance History, Test Expectations, Ready-for-dev Checklist, Implementation Notes, Follow-up Items | E1 |
| DL-2 | sözleşme alanları ve doğrulama | Owned Objects, Entity Fields, Validation Rules, Option-Set Ownership, Backend File Convention | E4 |
| DL-3 | host açılışı ve yapılandırma | Service Port And Appsettings Policy, Startup Fail-Closed Requirements | E3 |
| DL-4 | kimlik doğrulama, kiracı bağlamı ve hata modeli | Tenant Isolation Rules, Failure Path to Verify, PHI/PII And Regulated Safety Controls | E4 |
| DL-5 | denetim yazımı | Audited Events, Audit / Workflow / Evidence / Trace / Error Requirements | E5 |
| DL-6 | izin anahtarı sözleşmesi | Authorization Convention | E5 |
| DL-7 | tenant UI ve MVC proxy | Layout & Shell Contract, Frontend File Contract | E4 |
| DL-8 | Gateway route ailesi | Gateway / API Routing Decision | E3 |
| DL-9 | operasyonel runtime kapısı (kapalı) | MOD-0230 Runtime Authorization Packet (Draft / Not Approved), Current Handoff Evidence - `MOD0230HandoffReference v0.1` Build/Test, Required Approval Gates, Allowed Paths After Explicit Runtime Approval, Forbidden Until Separately Approved, Validation Required Before Runtime Work Can Be Accepted | E5 |
| DL-10 | kalıcı depo (yapı/test, Mongo) | Build/Test Persistence (Mongo Store) | E4 |
| DL-11 | kapalı katalog kaydı (yapı/test) | Closed Catalog Registration | E5 |
| DL-12 | düzenleme saklı veriyi korur (G-25) | Edit Keeps Stored Data | E4 |

`gerekli kanıt` is the minimum evidence level (SOP §23.1) an acceptance record of a work package of that slice must
reach; it is not lowered under the build/test gate; the acceptance record cites this table row as
`required_evidence_source`.

## Dilim ayrıntıları (sahip olunan yollar · önkoşul · kapsam dışı · ölçülebilir bitiş koşulu):

- **DL-1** — Yollar: yalnız bu paket dosyası; kod yok. Önkoşul: yok.
  Kapsam dışı: her kod yolu, WP dosyaları, DCP-004. Bitiş: OD-PVG-1…10 için sahip yanıtı pakete yazılmış ya da
  "açık" kalmış; bağımsız inceleme açık engelsiz; `scripts/pack_approval.py check` çıkış 0; AC-17.
- **DL-2** — Yollar: `services/Diten.PvgService/src/Diten.PvgService.Domain/RegPvBase/**`, `Application/RegPvBase/`
  içindeki komut, sorgu, istek ve sonuç tipleri (`PvgIntakeDraftSummary.cs` dahil), `PvgApplicationReasonCodes.cs` ve
  `PvgIntakeDraftValidator.cs`, `Application/RegPvBase/IPvgIntakeDraftStore.cs` (`ReplaceAsync` beklenen sürümü alır,
  sonuç bulunamadı ile sürüm çakışmasını ayırır), `PvgIntakeDraftApplicationService.cs` içindeki üç `ReplaceAsync` çağrısı
  (satır 157, 239, 321) ve sonuçlarının yorumu, `Infrastructure/RegPvBase/InMemoryPvgIntakeDraftRepository.cs`,
  `PvgIntakeDraftIndexCatalog.cs`, `tests/Diten.PvgService.RegPvBase.Tests/**`. Önkoşul: OD-PVG-4 kapandı (2026-10-21; belgelenmiş sapma);
  başka dilim önkoşulu yok — DL-4 (AC-19) ve DL-7 (AC-20) sürüm taşımasında DL-2'yi bekler.
  Kapsam dışı: Mongo koleksiyonu, indeks, şema kurulumu (revizyon 14'ten beri DL-10); komut adlarının değiştirilmesi;
  API ve MVC/JS sürüm taşıması (DL-4, DL-7); liste toplam sayısı (DL-4). Bitiş: AC-12; `pvg-regpv-base` 0 kırmızı
  (AC-13 revizyon 14'te DL-10'a geçti).
  Revizyon 04 alım alanları (AL-1…AL-7, G-17…G-22) bu dilimdedir: alan tanımları (`PvgIntakeField`,
  `PvgIntakeFieldDefinition`, `SafetyCaseIntake`; `SuspectProductText` ürün listesine dönüşür), doğrulama
  (`PvgIntakeDraftValidator.cs`, yeni neden kodları), `PvgIntakeDraftApplicationService.cs` içinde Create / Update /
  Triage alan eşlemesi, şirket alıcısı varsayılanı, geçerlilik sonucunun türetilmesi ve elle girilen bildiren için tek
  seferlik CRM araması (aynı komut içinde; yeni yazma komutu ve arka plan işi yok), sahip okuma sözleşmeleri
  geldikten sonra `Application/RegPvBase/` altındaki okuma portları ve `Infrastructure/RegPvBase/` uyarlayıcıları,
  ilgili testler ve `PvgApplicationContractShapeTests.cs`'teki alan kümesi. Önkoşul: ölçülebilir kısım (AC-21, AC-23,
  AC-25, AC-27, AC-29) için yok; AC-22 MOD-0290, AC-24 MOD-0288, AC-26 ülke listesi kaynağı (MOD-0048), AC-28 QPPV
  onayından sonra; AC-30'un CRM kısmı MOD-0150, kişi dizini kısmı MOD-0288 okuma sözleşmesinden sonra.
  Revizyon 05: bildiren seçimi sözleşmesi (istekte `ReporterSelectionDirectory` + `ReporterSelectionId`, ikisi birlikte
  ya da hiçbiri; `ReporterSource` / `ReporterSourceId` sunucu yazar), bağın yalnız `RemoveReporterLink` işaretiyle
  kaldırılması (KR-2) ve revizyon 06'dan beri `ReporterCrmSearchState` durumu (KR-4: bağ kaldırılan kaydetmede ve
  sonraki kaydetmelerde tek seferlik CRM araması çalışmaz; arama yalnız durum `Pending` iken çalışır,
  `pvg-mod0230-intake-fields-04.md`; revizyon 07'den beri tetikleyici KR-5: arama, `ReporterSource = Manual` olan
  ve `Pending` kayıtta, kaydetmeden sonra `ReporterNameOrInitials`'ın dolu olduğu ve MOD-0150 okuma sözleşmesinin
  bulunduğu ilk kaydetmede tek kez çalışır; sözleşmeden önce adı girilmiş kayıt sözleşmeden sonraki ilk kaydetmesinde
  bir kez aranır, `pvg-mod0230-intake-fields-05.md`), "unknown" ülkenin tanımlayıcı sayılmaması, ülke kuralı tablosu ve kayıtlı kodun korunması
  (KR-1), bağlı kaynaktan gelen ülkenin tabloya uymuyorsa null kalması (KR-3) bu dilimdedir
  (`pvg-mod0230-intake-fields-03.md`). Anlık kopya düzenlemesinde (EK-4) bu dilim yalnız düzenlemeyi ve denetim yükünün
  **yerelde** yalnız alan adıyla üretilmesini teslim eder (AC-30; CRM ve kişi dizini kopyaları); yerel test ikamesi ya
  da bellek içi `PvgAuditIntent` merkezi denetim kabulü **sayılmaz**. Gerçek denetim yazımı DL-5'tir (AC-33).
  Kapsam dışı: MDM, CRM ve kişi dizinine yazma (XMC-001); sabit ülke ya da seçenek listesi; MOD-0231 / MOD-0233
  alanları (AL-7); merkezi denetim yazımı (DL-5). Bitiş (revizyon 05): AC-21…AC-30; `pvg-regpv-base` 0 kırmızı.
- **DL-3** — Yollar: `src/Diten.PvgService.Api/Program.cs`, `PvgServiceApiHost.cs`, `tests/Diten.PvgService.Api.Tests/PvgServiceApiHostTests.cs`.
  Önkoşul: OD-PVG-5 kapandı (2026-10-21); AC-10 için OD-PVG-6 kapandı (karar 2026-10-27, sahip Enterprise Architecture
  sıfatıyla; bağ biçimi: bayrak `true` ise `Pvg:Runtime:ApprovalReference` zorunlu, CI değerin depodaki onay
  kayıtlarında bulunduğunu ölçer; `pvg-mod0230-od-pvg-6-bayrak-01.md`). Kapsam dışı: port tahsisi (OD-PVG-7), üretim açılışı, sırlı appsettings.
  Bitiş: AC-8, AC-9, AC-10 yeşil; bir kayıt silinince adı belli test kırmızı (sabotaj kanıtı).
- **DL-4** — Yollar: `src/Diten.PvgService.Api/PvgCaseIntakeTriageEndpoints.cs` (istek ve yanıt kayıtlarında sürüm
  alanı, liste yanıtında toplam ve süzülmüş sayı dahil), `Program.cs` içindeki kimlik doğrulama kaydı
  (DL-3 ile aynı dosya: DL-3 önce ya da aynı WP), `PvgIntakeDraftApplicationService.cs` içindeki kontrol sırası ve
  `ListDraftsAsync`, liste sayımı için `IPvgIntakeDraftStore.cs` / `InMemoryPvgIntakeDraftRepository.cs` sayım üyesi ve
  `PvgIntakeDraftQueryResult.cs` (DL-2 ile aynı dosyalar: DL-2 önce), API testleri. API tarafı toplam sayının tamamı bu dilimdedir.
  Önkoşul: AC-5 için OD-PVG-2 kapandı (karar 2026-10-27; sözleşme ve claim adları `tenant_id` ile konu claim'i onaylı,
  `pvg-mod0230-od-pvg-2-onay-01.md`; kiracı claim adı `pvg-mod0230-od-pvg-2-onay-02.md` ile `tenant_id` olarak düzeltildi, ODPVG2-02),
  AC-6 için OD-PVG-3 (PVG tarafı karar 2026-10-21; düzenlenmiş hata zarfı MOD-0041 / Ops onayını bekliyor); AC-19 için
  DL-2 (AC-12) — AC-19 OD-PVG-2 / OD-PVG-3'ü beklemez. Kapsam dışı: Gateway ara katmanı, izin tanımı/grant, MOD-0018 sözleşmesi;
  MVC/JS sayfalama ve sürüm taşıması (DL-7). Bitiş: AC-5, AC-6, AC-7, AC-19, AC-39 (G-24; revizyon 15); `pvg-api` 0 kırmızı.
  Revizyon 04: `PvgCaseIntakeTriageEndpoints.cs` istek ve yanıt kayıtlarında yeni alanlar ve API testleri.
  Revizyon 05 (bildiren seçimi sözleşmesi): istekte bildiren bağı yalnız `ReporterSelectionDirectory` +
  `ReporterSelectionId` çiftiyle gelir (ikisi birlikte ya da hiçbiri; yalnız biri 400); türetilmiş geçerlilik sonucu,
  `ReporterSource` ve `ReporterSourceId` yalnız yanıttadır, istekte gelirse 400; seçilen kimlik belirtilen dizinde
  bulunmazsa ya da başka kiracıya aitse 404 (kayıt verisi yok); güncelleme isteği `RemoveReporterLink` işaretini taşır,
  işaret seçim çiftiyle birlikte gelirse 400 (KR-2); `ReporterCrmSearchState` yalnız yanıttadır, istekte gelirse 400
  (revizyon 06, KR-4). Önkoşul: DL-2 (AC-21, AC-23, AC-25, AC-27, AC-29).
  Kapsam dışı: alan doğrulaması (DL-2), ekran (DL-7). Bitiş: AC-31.
  Revizyon 13 (SECENEK-01 S-1, S-3, S-4 (a); `pvg-mod0230-secenek-kaynagi-01.md`): iş paketi **WP-0230-DL4D** bu
  dilimdedir — salt okunur `GET /api/v1/pv-case-intake-triage/options` ucu. Yollar: `PvgCaseIntakeTriageEndpoints.cs`
  (yeni uç; `options` ayrılmış kimlik parçalarına eklenir; yanıt kaydı Api projesinde) ve
  `tests/Diten.PvgService.Api.Tests/**`; kaynak yalnız `PvgIntakeOptionSets` (`Domain/RegPvBase/PvgIntakeOptionSets.cs`
  okunur, değiştirilmez — DL-2 yolu). Önkoşul: WP-0230-DL4B (servis JWT doğrulaması ve kiracı bağlamı, AC-5).
  Gerekli kanıt: dilim tablosundaki DL-4 satırı, E4; dilim tablosu yalnız `| DL-n |` satırı taşır
  (`scripts/pack_approval.py`, `SLICE_ROW`), iş paketi için ayrı satır açılmaz ve seviye dilim satırının altına inmez.
  Kapsam dışı: `ocelot.json` (mevcut öğe route'u kullanılır; AC-16 değişmez), yeni izin anahtarı ve izin kapısı çağrısı,
  MVC vekili ve ekran (DL-7, AC-32), seçenek değerlerinin değişmesi (QPPV, AC-27). Bitiş: AC-34; `pvg-api` 0 kırmızı.
  Revizyon 13 (S-5): triyajın dört geçerlilik ölçütünün `/triage` istek alanları AC-28'in işiyle, QPPV AL-5 onayından
  sonra yapılır (test `Post_triage_with_the_four_criteria_returns_the_derived_validity_result`).
- **DL-5** — Yollar: `PvgIntakeDraftApplicationService.cs` içindeki denetim çağrıları (dört yazma komutu ve
  `GetDraftByIdAsync` okuma denetimi), `Application/RegPvBase/` altında denetim yazıcı portu, ilgili testler, defterde yalnız
  borç satırı silme. Önkoşul: OD-PVG-9 (PVG tarafı karar 2026-10-21;
  K4 ortak iletici paketi (Control Tower) + MOD-0021 sahip sözleşmesi bekleniyor) ve WP-0230-DL10-R1 kuyrukta `INTEGRATED` (revizyon 14, DEPO-01 KD-3; revizyon 15, KK-7); okuma satırı aynı bağımlılığa bağlıdır, ayrı karar açılmadı.
  Kapsam dışı: ileticinin ya da merkezi günlüğün yapımı; liste okumasının denetimi (AUD-001 §7 sınıfı değil).
  Bitiş: AC-11, AC-18 (tekil açılış okuma denetimi); `AuditTrailStandardTests` yeşil ve borç listesi küçülmüş.
  Revizyon 04: yeni alanların denetim yükü yalnız taksonomi kodları ve kimlikler ("Audited Events"); aynı önkoşul.
  Revizyon 05: anlık kopya düzenlemesinin (EK-4) gerçek denetim yazımı bu dilimdedir — DL-2'nin yerelde ürettiği,
  yalnız alan adını taşıyan yük gerçek denetim yolundan (K4 iletici, yol `b`) yazılır; kabul testi CRM (MOD-0150) ve
  kişi dizini (MOD-0288) kopyalarının ikisini de ölçer ve yerel test ikamesini değil, denetim yolunun aldığı kaydı
  doğrular. Bağın `RemoveReporterLink` ile kaldırılmasının (KR-2) gerçek denetim yazımı da buradadır (yalnız alan
  adları); revizyon 06'dan beri `ReporterCrmSearchState` değişikliği de yalnız alan adıyla yazılır (KR-4).
  Önkoşul: aynı (OD-PVG-9, K4, MOD-0021) ve AC-30 (MOD-0150 / MOD-0288 okuma sözleşmeleri).
  Bitiş: AC-33.
- **DL-6** — Yollar: `PvgIntakeDraftApplicationService.cs` satır 7–11'deki izin sabitleri,
  `tests/Diten.PvgService.RegPvBase.Tests/PvgApplicationContractShapeTests.cs`. Önkoşul: OD-PVG-1 kapandı (karar 2026-10-27,
  hedef `pvg.case-intake-triage.*`; `pvg.*` PKS-001 §4'te, katalog→Auth eşitleme yolu; sahip MOD-0018 / Auth sahibi
  sıfatıyla, `pvg-mod0230-od-pvg-1-izin-01.md`).
  Kapsam dışı: katalog, seed, grant (MOD-0018 / AuthService); denetleyici izin denetimleri (DL-7); MOD-0231'in
  `pvg.mod0231.case-processing.*` anahtarları (MOD-0231 paketinin konusu, XMC-001). Bitiş: AC-4 (MOD-0230 yüzeyine daraltılmış tarama).
- **DL-7** — Yollar: `frontend/Diten.Web/Controllers/PharmacovigilanceCaseIntakeTriageController.cs` (form girdilerinde
  sürüm alanı, liste vekilinde `start` / `length` → `pageNumber` / `pageSize` eşlemesi (sayfa = start / length + 1,
  boyut en çok 100) ve on eylemin izin denetimi dahil: sayfa eylemlerinde denetleyiciye özel `RequirePage(<anahtar>)`,
  JSON eylemlerinde `RequireJson(<anahtar>)`, ikisi de `PermissionClaims.HasPermission(User, <anahtar>)` üzerinden;
  Diten.Web'de `[HasPermission]` özniteliği yok), görünüm kökü, JS (`index.js` sayfalaması: `buildListUrl` yerine
  ortak liste bileşeni `DitenDataTable.createList` sunucu modu, tarayıcı `start` / `length` gönderir;
  `form.js` / `details.js` sürüm taşıması dahil), resx,
  `Models/CaseIntakeTriage/**`, `frontend/Diten.Web/tests/pvg-case-intake-triage-ui.test.js`,
  `frontend/Diten.Web.Tests/Controllers/PvgCaseIntakeTriageWebTests.cs` (revizyon 13). Önkoşul: DL-6; OD-PVG-8 kapandı (2026-10-21);
  OD-PVG-10 kapandı (2026-10-21); AC-20 için DL-4 (AC-19: API'de sürüm ve toplam/süzülmüş sayı alanları).
  Kapsam dışı: `_Layout.cshtml`, ortak partial'lar, menü; manifest ve katalog kaydı (DL-11); servis yolları (API tarafı toplam sayı DL-4).
  Bitiş: AC-1, AC-2, AC-3, AC-14, AC-15, AC-20; vitest 0 kırmızı.
  Bilinen sapma (OD-PVG-10): toplu silme, dışa aktarma, içe aktarma, tümünü seç ve bağlantıları (reload-with-toast,
  clear-selection) - doğrulayıcının 13 maddesi; kalan beş madde (veri modu, `_TableSkeleton`, `_Filter` ve `_IndexL10n`
  partial'ları, form ViewModel'i) DL-7'de düzeltilir. Revizyon 13: sapma sayıyla değil kategoriyle okunur — toplu silme,
  dışa aktarma (sunucu modunda koşulsuz basılan BL-452 sunucu dışa aktarma maddesi dahil), içe aktarma, tümünü seç,
  seçimi temizle ve bunlara bağlı kablolama; "13" 2026-10-21 sayımıdır; kalan beş maddeden hiçbiri basılmaz (AC-14).
  Revizyon 04: `_Form.cshtml` ve triyaj formunda yeni alanlar (ürün listesi, farkına varma anı, şirket alıcısı,
  olay ülkesi "bilinmiyor" ile, rapor türü, bildiren arama + elle giriş, dört geçerlilik ölçütü), denetleyici form
  girdileri, `form.js` / `details.js`, yedi dilde yeni etiketler, seçiciler (ürün, kişi, ülke) yalnız aynı kökenli MVC
  vekili üzerinden; revizyon 05: bildiren seçimi formdan `ReporterSelectionDirectory` + `ReporterSelectionId` çifti
  olarak gider, form `ReporterSource` / `ReporterSourceId` göndermez, düzenleme formu okunan çifti geri gönderir;
  bağlı kayıtta "bağı kaldır" eylemi çift olmadan `RemoveReporterLink = true` gönderir (KR-2).
  Önkoşul: alan girdileri için DL-4 (AC-31); seçiciler için MOD-0290, MOD-0150, MOD-0288 okuma
  sözleşmeleri ve ülke listesi kaynağı. Kapsam dışı: servis tarafı doğrulama (DL-2); seçicilerin veri kaynağı yeni
  bir Gateway route'u isterse o DL-8 / integration-agent işidir ve bu revizyonla yetkilendirilmez. Bitiş: AC-32.
  Revizyon 13 (SECENEK-01 S-2, S-3, S-5; CEVIRI-01 C-3): AC-32'nin önkoşullarına **WP-0230-DL4D** (AC-34) eklenir —
  rapor türü ve ürün rolü seçenekleri ile olay ülkesinin "bilinmiyor" değeri yalnız bu uçtan, aynı kökenli MVC
  vekilinde okuma anahtarıyla (`RequireJson` ile `pvg.case-intake-triage.read`) korunan eylem üzerinden gelir; görünüm
  ve JS'te seçenek kodu listesi yoktur; görünen ad koda göre sayfa resx'inden gelir, karşılığı yoksa kodun kendisi
  gösterilir. Seçenek ucu mevcut öğe route'undan geçer; yeni Gateway route'u gerekmez. Triyaj formundaki dört geçerlilik
  ölçütü AC-32'den çıkar; QPPV AL-5 onayından sonra AC-28 ile aynı işte yapılır (yukarıdaki revizyon 04 satırındaki
  "dört geçerlilik ölçütü" o işe aittir; test `pvg triage form posts the four validity criteria`). AC-15'e altı dilde
  en ile aynı değer olmaması kuralı eklenir (adlı istisnalar: `ChannelPortal` es, `TriageTitle` fr). Vekil sayfalama
  eşlemesinin C# testi (W7, `PvgCaseIntakeTriageWebTests.cs`) AC-20'de adıyla yazılıdır.
- **DL-8** — Yollar: `gateway/Diten.ApiGateway/ocelot.json` içindeki dört MOD-0230 route girdisi (yalnız integration-agent).
  Önkoşul: bugünkü durum için yok. Kapsam dışı: Gateway ara katmanı ve diğer route'lar.
  Bitiş: AC-16; Gateway üzerinden smoke çağrısı servisin sonucunu döndürür.
- **DL-9** — Yollar: operasyonel runtime paketi onaylanana kadar yok. Önkoşul: "Required Approval Gates"in tamamı.
  Kapsam dışı: bugün her şey; hiçbir WP bu dilimi şimdi alamaz. Bitiş: operasyonel runtime yetki satırı sahip kanıtıyla onaylı.
- **DL-10** — Yollar: `src/Diten.PvgService.Persistence/**` (yeni proje: Mongo mağazası, eşleme, `PvgMongoSchemaBootstrap`,
  DI uzantısı); `Infrastructure/RegPvBase/PvgIntakeDraftIndexCatalog.cs` (üçüncü index ve `DescendingFields`) ve
  `InMemoryPvgIntakeDraftRepository.cs` (aktör parametresi); `Application/RegPvBase/IPvgIntakeDraftStore.cs` (aktör
  parametresi) ve `PvgIntakeDraftApplicationService.cs` içindeki `AddAsync` / `ReplaceAsync` çağrılarının argümanı;
  `src/Diten.PvgService.Api/PvgServiceApiHost.cs` ve `Diten.PvgService.Api.csproj` (mağaza seçimi, ilk sıradaki
  kalıcılık denetimi, hazırlık); `tests/Diten.PvgService.RegPvBase.Tests/**`, `tests/Diten.PvgService.Api.Tests/**`.
  Önkoşul (DoR'da ölçülür): DEPO-01 ile DCP-004 ve domain-config istisnası aynı committe; PVG kuyruğunda
  (`execution/domains/pharmacovigilance/work-packs/CT-QUEUE.tsv`) WP-0230-DL2A, DL2B, DL3A, DL3B, DL3C, DL3D
  `INTEGRATED` ve DoR koşusunda AC-12'nin üç adlı testi ile AC-8 ve AC-10 testleri yeşil (`pvg-regpv-base`, `pvg-api`
  0 kırmızı; DL-3 ile ortak dosya `PvgServiceApiHost.cs`); WP-0230-DL4D ve DL7B dağıtılmış. `CreatedBy` /
  `UpdatedBy` kısmı (AC-35 (c2)) WP-0230-DL4B'yi bekler (DEPO-03 S-4): ölçüsü kuyrukta `INTEGRATED` ve AC-5 testlerinin
  DoR'da yeşil olması; bu koşul tutmazsa WP bu kısım dışında teslim edilir ve AC-35 (c2) açık kalır. İmza değişikliği:
  `AddAsync` / `ReplaceAsync`'e eklenen aktör parametresi için test ikameleri (ör. `PvgServiceApiHostTests.cs`
  içindeki `TestIntakeDraftStore`) ve test dosyalarındaki doğrudan çağrılar güncellenir; AC-12'nin adlı testleri aynı
  adla ve aynı iddialarla kalır. Sabotaj kanıtı (AC-13, AC-35): depo biçimli, çalışma ağacı dışındaki karalama
  kopyada; yalnız bu dilimin yollarına dokunur; commit edilmez. DoR ölçümleri: dev mongod'un replica set olup olmadığı salt
  okunur (DEPO-03 S-11); bugünkü hostun `IHostedService` kümesi (AC-13 (f)'nin taban listesi); `AuditTrailStandardTests`
  PvgService sayımı (yeni proje taramaya girer; değişmemeli). Kapsam dışı: denetim yazımı ve `AddCentralAudit` (DL-5),
  MediatR, seed, izin seed'i / grant, arka plan işi, operasyonel kullanım, API / ekran sözleşmesi, MOD-0231 / MOD-0232 /
  MOD-0234 kodu, `tests/architecture/**`, `.github/workflows/**`. DOĞRULA sırası: önce testin kendi tek düğümlü
  replica set'i (`DITEN_TEST_MONGOD`, 27017 asla), sonra host; dev smoke'ta önce Mongo, sonra PvgService (Mongo
  seçiliyken ulaşılamayan depo açılışı reddeder). Bitiş: AC-13, AC-35; `pvg-regpv-base`, `pvg-api`,
  `pvg-case-processing`, `pvg-meddra-coding`, `pvg-signal-management` ve `tests/architecture/TenantArchitecture.ArchitectureTests`
  0 kırmızı, atlanan 0. DL-5, WP-0230-DL10-R1'in kuyrukta `INTEGRATED` olmasını bekler (DEPO-01 KD-3; KK-7); DL-10'un kendi kabulü
  kaldırılmaz, canlı yol açılana kadar ertelenir (KK-8).
- **DL-11** — Yollar: `services/Diten.PvgService/src/Diten.PvgService.Api/ModuleRegistration/**` (bildirim sağlayıcı, açılış
  gönderimi, ortam değişkeni okuması, kayıt uzantısı), `services/Diten.PvgService/src/Diten.PvgService.Api/PvgServiceApiHost.cs` (tek kayıt satırı),
  gerekirse `services/Diten.PvgService/src/Diten.PvgService.Api/Diten.PvgService.Api.csproj`
  (`Diten.BuildingBlocks.ModuleRegistration.Abstractions` başvurusu), `services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/**`,
  yedi `frontend/Diten.Web/Resources/SharedResource.*.resx` dosyası (yalnız `Nav.Module.CASEINTAKETRIAGE` ve
  `Nav.Domain.PHARMACOVIGILANCE` anahtarları, yedi dilde, l10n kapısından).
  Önkoşul: WP-0230-DL10-R1 kuyrukta `INTEGRATED` (KK-7, KK-12; WP-0230-DL10 `REWORK` oldu, teslimi R1 ile sürer; iki iş de `PvgServiceApiHost.cs` dosyasına dokunur, AC-13 (f) listesi DL-10'dan gelir); WP-0230-DL4B,
  WP-0230-DL6, WP-0230-DL7A, WP-0230-DL7B-R1, WP-0230-DL7C, WP-0230-DL4D ve WP-0230-DL8 kuyrukta `INTEGRATED` ya da `ACCEPTED`
  (AC-36 ve AC-38 bunların kodunu ölçer; WP-0230-DL7B kuyrukta `REWORK`, yani son durumda; düzeltmesi WP-0230-DL7B-R1'dir).
  Kapsam dışı: Platform ve Auth kodu, Gateway ve `ocelot.json`, `.antigravity/**`, frontend'in geri kalanı, menü; seed, grant kodu,
  operasyonel kullanım (KK-6); MOD-0231 / MOD-0232 / MOD-0234. Rol izni geliştirme ortamında elle verilir; bu adımı
  sahip yapar, CT ölçer. Sabotaj kanıtı (AC-36, AC-37): depo biçimli, çalışma ağacı dışındaki karalama kopyada; yalnız bu
  dilimin yollarına dokunur; commit edilmez. Gerekli kanıt E5 (SOP §23.1 "Cross-module capability seam"); kanıt AC-38'dir: tek
  koşuda çapraz modül akışı ve yeniden başlatma kontrolü. Bitiş: AC-36 (`NavManifestL10nGuardTests` yeşil dahil), AC-37, AC-38;
  `pvg-api`, `pvg-regpv-base`, `pvg-case-processing`, `pvg-meddra-coding`, `pvg-signal-management` ve
  `tests/architecture/TenantArchitecture.ArchitectureTests` 0 kırmızı, atlanan 0. Bu dilimin kabulü DL-7'yi kapatmaz (E4; G-23,
  OD-PVG-14) ve operasyonel kapıyı açmaz.
Revision 23 takip işi WP-0230-DL12-PREP-WIN-R1, asıl PREP-WIN işine depends_on ile normal hazırlanır; henüz READY/GO yoktur. DL-12/AC-45 gerekli E4 seviyesi değişmez; bağımsız E2 kaynak/test doğrulaması canlı kabul değildir. Yeni etkin yollar üstteki tek metot + ayrı üç pin tablosudur. Aşağıdaki revision 21 ayrıntıları entegre teslimin tarihsel kaydıdır.

<details>
<summary>Tarihsel DL-12 revision 21 dosya ve hazırlık ayrıntıları; yeni WP allowlist değildir</summary>

- **DL-12** - revision 21, risk HIGH; ready-for-dev human scope/build-test consent recorded 2026-11-20.
  Policy and exact shared-file/single-writer scope are adopted in pvg-mod0230-rev20-owner-approval-01.md. Bounded
  alias/embedded-RPC/clean-local/Windows preparation follows WP-0230-DL12-PREP-WIN and WP-0230-DL12-PREP-WEB, each
  product-class with its own normal prompt/HIGH review, formal final-version pack approval and passed dispatch gate.
  Feasibility is OUTPUT of those gated WPs, not their dispatch precondition; neither depends on the parent feature WP.
  WIN writes the same two harness/guard-test paths PLUS ONLY the newly approved ACL method BODY below; WEB only
  the module C# Web test, single-reference csproj and
  two-step Phase 1 workflow paths below. Main feature dispatch needs both independently verified E2 outputs integrated
  and its own normal prompt/HIGH review/formal pack approval/passed gate. Real GitHub Linux Phase 1 is the final PR
  closure gate; clean-local same-prerequisite/same-test feasibility is a preparation output. Actual WP state comes
  from CT-QUEUE and gate results. The ACL file remains DL-3-owned outside its sole PREP exception; all other slice
  boundaries remain. Revision 21 exact formal/HIGH records and renewed normal HIGH prompt/gate are not presumed passed.
  The full Windows ACL/WIP/six-sabotage/Unix-source-bound closure contract above applies; service-tests is read-only.
  The separate five-row ledger metadata correction is not any PVG product/PREP writer's file allowance.
  Exact owner-consented paths and method boundaries (service-relative paths under `services/Diten.PvgService/`):
  - `src/Diten.PvgService.Application/RegPvBase/PvgIntakeDraftApplicationService.cs`: update-only versioned snapshot
    read, policy ordering, state guard, client/snapshot equality and same-version replace; minimum update-local helper.
    No other command/query behavior, store contract, tenant filter or global validation changes.
  - `src/Diten.PvgService.Application/RegPvBase/PvgApplicationReasonCodes.cs`: only IntakeDraftNotEditable constant.
  - `src/Diten.PvgService.Api/PvgCaseIntakeTriageEndpoints.cs`: only item response record and From.
  - `tests/Diten.PvgService.RegPvBase.Tests/PvgIntakeDraftApplicationServiceTests.cs`: OWNER-APPROVED / DISPATCH-GATED,
    only Cross_tenant_mutations_do_not_leak_existence_through_evidence_link_denial's Update-row call-log/no-field
    expectations aligned to the owner-adopted pre-read update/edit field-policy calls. Preserve
    not-found/safe/no-record/no-workflow/no-evidence assertions, Triage/Route rows and every other test/helper.
    Same final-version formal review/HIGH record and passed prompt/dispatch gates apply to product dispatch.
  - `tests/Diten.PvgService.Api.Tests/PvgCaseIntakeEditKeepsStoredDataTests.cs`: AC-40/41/42(c) and snapshot/race/policy
    tests; synthetic inputs and allow adapters stay in tests, never production host registration.
  - `tests/Diten.PvgService.Api.Tests/Persistence/PvgMongoStartRefusalTests.cs`: only AC-43's InlineData row.
  - `tests/Diten.PvgService.Api.Tests/PvgCaseIntakeTriageBindingTests.cs`: only AC-44's ReadCalls assertion.
  - `tests/Diten.PvgService.Api.Tests/Persistence/PvgMongoTestHarness.cs`: only --nounixsocket platform selection and
    minimum argument helper used by the actual launch; no weaker binary/port/data/replica-set/transaction/cleanup safety.
  - `tests/Diten.PvgService.Api.Tests/Persistence/PvgPersistenceBoundaryScanTests.cs`: only AC-45 platform-argument,
    own Windows replica-set/process-isolation proof, and platform-fully-qualified synthetic missing/positive binary
    fixture paths in Pvg_mongo_test_harness_refuses_port_27017_and_fails_without_mongod. Preserve EVERY security
    assertion, ResolveBinary fully-qualified/existence requirements, null/empty/relative/missing rejection and 27017
    prohibition; no weaker isolation/cleanup. Only fixture portability changes inside that existing safety test.
  - `tests/Diten.PvgService.Api.Tests/PvgServiceApiHostTests.cs`: ONLY BODY of
    Configuration_scan_fails_closed_on_inaccessible_directory for own-fixture Windows ACL, exact denial/scanner
    exceptions, before/after positives and original DACL/finally cleanup. Unix chmod/security branch preserved.
    No using/helper/ScanFixture/PvgConfigurationScanner/other test edit; no production host/config/store change.
    Exact new human consent is pvg-mod0230-extra-scope-approval-01.md; new formal/HIGH and normal prompt gate required.
  - `frontend/Diten.Web/wwwroot/assets/js/Pharmacovigilance/CaseIntakeTriage/form.js`: prefill/helpers, update-only
    lossless actual submission and original time/array/null/empty handling, one safeMessage mapping; Create unchanged.
  - `frontend/Diten.Web/Controllers/PharmacovigilanceCaseIntakeTriageController.cs`: only update-specific form input,
    validation/ToPayload preservation and minimum update-local helpers; no route, auth/header, generic error or Create
    behavior changes; form metadata cannot set API/server-owned fields or weaken service validation.
  - `frontend/Diten.Web.Tests/Controllers/PvgCaseIntakeTriageWebTests.cs`: real MVC transforms, aliased PVG host,
    embedded node -e jsdom program and bounded stdin/stdout RPC for actual browser-to-MVC-to-service/store tests;
    no test-internal install/download or missing-runtime skip; retain existing tests.
  - `frontend/Diten.Web.Tests/Diten.Web.Tests.csproj`: OWNER-APPROVED / DISPATCH-GATED scope of exactly one PVG Api ProjectReference
    with assembly alias pvgapi (details in Edit Keeps Stored Data). No packages/framework/solution/other references.
    Human shared-file/single-writer and bounded preparation consent is recorded; product dispatch requires valid
    final-version formal review/HIGH records and the passed prompt/dispatch gate.
  - `frontend/Diten.Web/tests/pvg-case-intake-triage-ui.test.js`: AC-42 UI regression tests/edge corpus, complete-detail
    shape/fail-closed assertions and production form.js behavior; no new runner or fake consumer-success acceptance.
    The actual connected round trip starts from the named C# tests above, not a handoff to a disconnected JS test.
  - `frontend/Diten.Web/Views/Pharmacovigilance/CaseIntakeTriage/_Form.cshtml`: OWNER-APPROVED / DISPATCH-GATED, only Edit-mode
    required attributes/indicators for SourceReference and PatientSubjectCode; Create and other markup unchanged.
    Same human consent and final-version formal record/dispatch gates apply.
  - `.github/workflows/phase1-gates.yml`: OWNER-APPROVED / DISPATCH-GATED, only pinned setup-node Node 22 and npm ci steps
    before the unchanged Phase 1 command, as specified in Repo Scope; no trigger/permissions/job/gate changes.
    Human CI-path/single-writer consent is recorded; final-version formal record/dispatch gates remain open.
  - `frontend/Diten.Web/Views/Pharmacovigilance/CaseIntakeTriage/_IndexL10n.cshtml`: only DraftNotEditable bridge line.
  - `frontend/Diten.Web/Resources/Views/Pharmacovigilance/CaseIntakeTriage/CaseIntakeTriageIndex.{en,tr,fr,es,zh,ar,ru}.resx`:
    exactly these seven files, only DraftNotEditable, true texts by l10n-agent; no SharedResource edits.
  Domain-config's owner-consented exceptions for the controller, exact C# test, aliased test-project reference, Edit-only
  _Form and two-step Phase 1 CI preparation follow the same bounded preparation and final-version record/dispatch gates. Needed additional files require a new scope proposal; do not silently widen.
  DoR checks no overlapping writer, no existing triaged/routed-success expectation, exact-version approval, field-policy
  order (owner-adopted), test/CI wiring and new prompt readiness. The source v1.1 Mac prompt stays immutable and non-dispatchable here.
  Out of scope: stores/persistence/interfaces, production host/Program, Gateway/ocelot, 404/error-envelope completion,
  audit implementation (DL-5), permissive adapters, operational/live screen, retention/archive/void, Details/list/
  triage/route forms or scripts, views beyond the one bridge and exact conditional Edit-only _Form change, resx
  beyond the one key, CI beyond the exact two prerequisite steps, other modules, AGENTS.md,
  .antigravity, solutions and packages. AC-43 sabotage may touch PvgServiceApiHost only in the external scratch copy.
  Each critical new protection has its compiling RED/GREEN sabotage in an external repository-shaped scratch copy;
  no sabotage is committed. E2 may support INTEGRATED only after complete implementation/test gates; required E4 is
  not lowered. Live acceptance remains deferred under KK-8/G-23 and operational runtime stays closed. Finish requires
  AC-40 ... AC-45, actual connected transformation, the full pvg-regpv-base suite 0 failed/0 skipped (including
  the narrowly aligned cross-tenant Update row), and no new regression/required skip or scope drift.

</details>

Başka sahiplerin işi (XMC-001) — hiçbir dilimde değil; bu paket bunları yapmaz, yalnız bekler:

- MOD-0019 sahibi (platform-shared-services): modül paketi, sahip ve runtime; "Entity Fields" hassasiyet matrisi (revizyon 05'ten beri 25 oluşturma/düzenleme alanı, triyaj ve yönlendirme girdileri ve sistem alanları) ilk tüketici gereksinimi olarak verilir.
- MOD-0023 sahibi: triage durum kümesi ve route hedefi gereksinimi.
- MOD-0031 sahibi: kanıt tamlığı gereksinimi.
- MOD-0018 sahibi / AuthService: seçilen anahtar ailesinin katalog ve grant'ı (katalog→Auth eşitleme yolu, OD-PVG-1 2026-10-27; revizyon 15'ten beri bu modülün manifest bildirimi DL-11'dedir, Auth kodu ve grant kodu burada kalır); `pvg.*` ad alanı PKS-001 §4 tablosuna 2026-10-27'de eklendi.
- MOD-0021 sahibi ve Control Tower (AUD-001 K4 ortak iletici paketi): denetim yolu.
- MOD-0041 / Ops ve iz otoritesi (Enterprise Architecture): hata modeli, gözlemlenebilirlik ve TRACE-BUNDLE sözleşmeleri.
- Kurulum takibi tamamlandı: güncel `AGENTS.md` §3 PVG Service için 5011'i içeriyor; `.claude/launch.json` web-verify 5002'yi kullanıyor (OD-PVG-7). Bu dilimde AGENTS/launch/port değişikliği veya yeni tahsis işi yok.
- Uyum / yasal saklama sahibi: arşiv/iptal eklenmeden önce saklama politikası.
- Portföy sahibi: `execution/portfolio/master-development-plan.md` ve teslim panosuna MOD-0230 satırları.
- MOD-0290 sahibi (master-data-management): Global Ürün ve GSKU okuma sözleşmesi ve PVG okuma yetkisi (AL-1).
- MOD-0150 sahibi (commercial-suite): CRM kişi okuma sözleşmesi, tek seferlik arama eşleşme kuralı ve PVG okuma
  yetkisi (AL-6); kimlik kaydındaki "reserved / planned" durumunun kodla uzlaştırılması CRM'in konusudur.
- MOD-0288 sahibi (platform-shared-services): kişi dizini okuma sözleşmesi, kullanıcıya bağlı kişinin okunması (AL-2,
  AL-6).
- MOD-0048 sahibi (platform-shared-services): kiracı modülünün okuyacağı ülke listesi kaynağı (AL-3); PVG için onaylı
  ISO 3166-1 alfa-2 ülke listesi (EK-1, `pvg-mod0230-intake-fields-02.md`; liste gelene kadar yalnız "bilinmiyor").
- QPPV: güvenilir farkına varma zaman damgası (AL-2, QPPV-02), rapor türü değerleri (AL-4), geçerlilik ölçütleri (AL-5).
- MOD-0231 / MOD-0233 sahipleri (bugün TBD): AL-7'de adlandırılan gelecek gereksinimler; o paketlerin kararıdır.
- Control Tower: WP-0230-03 başlığı ile WP-0230-07 denetleyici adı ve anahtar ailesinin bu paketle uzlaştırılması; PVG kuyruğundaki sahip alanının rol etiketiyle hizalanması; PVG-M1-02 inceleme notundaki iki yanlışın düzeltilmesi. WP-0230-08 seçimi OD-PVG-13'tür (sahip, "Evet, sürsün", 2026-10-31, `pvg-mod0230-kapali-kayit-03.md`); işi DL-11'dedir.
