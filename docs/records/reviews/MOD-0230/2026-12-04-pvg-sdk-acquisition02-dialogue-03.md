# WP-0230-DL12-SDK-ACQUIRE-02 v3.0 — bağımsız inceleme

hedef: PROMPT.md @ a8ff8d809d46ac0e6b35b0abf649ccd35b99e4b5d0b7bddde6de5c2b7e0656e4
kaynak-paketi: normative74 @ 4c883bb62798193556983ca09a9701ed1a8df35b65a042c33c02ca948e3aa173

Hüküm: UYGUN DEĞİL. Açık sayılar: 0 kritik, 1 engelleyici, 4 diğer. Bu sonuç exact Source15'in bugünkü teknik benimsenebilirliği içindir. RK1 kaynak düzeltmesi doğrulanmıştır; pending native doğum ile owner son-handle bırakma ilişkisi henüz kanıtlanmamıştır. Bu, çalışan bir orphan veya uygulama dosya yazımı bulunduğu iddiası değildir.

İnceleyen /root/sdk02_transport_dialogue_review_03; yazar /root/sdk_pinned_document_transport_author_01; paketleyici Root. İstenen Codex HIGH/inherited; fiilî exact model ve effort unknown/unmeasured. Taze alt ajan, yalnız bu talep ve exact ZIP; canlı Git, web, başka inceleyenin canlı görüşü veya yazar iletişimi kullanılmadı. Root'tan yalnız ilerleme ve mevcut pending bulgusunun kanıt ihtiyacını daraltma talebi alındı; yeni kaynak veya verdict talimatı alınmadı.

## ZIP, bütünlük ve pin kontrolü

VT-R5-SDK-ACQUISITION-02-REVIEW-03.zip SHA256 a9c32d931eecfda1c92654f059de83e07f8a095cb6d6d3270e86362513af3a9d eşleşti. Dış ZIP 78 girdidir. EXTERNAL-ANNEX.zip 311 girdidir; SHA256 4aedb2df4de7641d6b1c9c0199fe6682af79d23761cb67858238dac5884550bf. Rekürsif 19 arşivin 908 girdisinde CRC testi temizdir. Dört SHA manifestinde 605 satır ve 31 JSON manifest/pin belgesinin yerelde karşılığı bulunan 458 hash satırı eşleşti. JSON belgelerindeki 32 hash içermeyen metadata/hata satırı başarı kanıtı sayılmadı. Source05 manifestinin mutlak yolları yalnız aynı arşivdeki tam hash eşleşen basename'lere bağlandı; eksik gövde varsayılmadı.

SOURCEPACK.stdout içindeki 74 yolun tamamında Git blob SHA1, gerçek dosya baytlarından yeniden üretildi. scripts/prompt_gate.py:1172-1173'teki yol + boşluk + blob, LF ile birleştirme formülüyle normative74 digest yeniden üretildi. Prompt hash'i ayrıca doğrulandı. Bu bütünlük kontrolü 74 belgenin tamamının semantik olarak satır satır incelendiği anlamına gelmez.

Altı Source15 pini tam eşleşti:

- HOST-INTEROP-15.cs.txt — 21240 B; 0cf936e4ece7af5c851d34cf8678b66bedcf4cefb90b79175e76749d708ccdb5.
- SUPERVISOR-15.py.txt — 19530 B; 00f04d16dd19727821423950ead341df1c6ff321687e83d77f5f6c117923ea78.
- START-15.ps1.txt — 13547 B; 124c70e65c2d147fbff230a5a0ddf2d710118e2128337764b171448df8598f09.
- PAYLOAD-15.py.txt — 70798 B; 7e7f71575ddd3fefedc020b19a95e11757b9d88cf8673a1fba078f035f67749e.
- TRANSPORT-PREPARATION-15.json — 64199 B; c95a706adb4b30f50e07c477aac76dba5a2407f51c429d88a1bb555e03c115a0.
- SOURCE-NOTE-15.md — 15549 B; ec355ca963978f246d2d252ed0ff0528318268e36aa5e1ab591b8a38196fb38b.

Source07 tam belge 70779 B / 10093cb4ba3fb4064844b73242aab624812b6d498b672150d97b6cf64721b62d; gövde [3:70690] 70687 B / 4b4925c5b953d7687bf9f1de917ce3f7d00891f63c846c3a47b43bd967365b85. Owner03 3400 B / d60a8fe7ecb8dde2ae6356923f5d6de8f3b24c6a27fb77aecd5c54b004deb0eb; method03 2770 B / 0ff57ecb853b9e1abbee9182c13fc1f145944ffe4ac3ba43852fba70c703ff26. Owner02, PLANNED02, iki proposal, A1 iki rapor, urllib request/parse ve evidence01–03 rapor/proof/source pinleri arşivdeki gerçek baytlarla karşılaştırıldı. Python EXE ve kurulu host/ref/compiler ikilileri arşivde yoktur; metadata pinleri vardır, bu inceleme actual binary eşliğini ölçmez.

## Tam kaynak ve eşlik kontrolü

Tam HOST-INTEROP15 1–366, START15 1–135, SUPERVISOR15 1–238 ve PAYLOAD15 1–829 okundu. Source07 wrapper ve tam gövdesi byte/hash ve AST olarak incelendi. Altı izinli literal grubunun sayıları 3/3/1/1/1/1; aynı dönüşümden üretilen baytlar PAYLOAD15'e tam eşit, PAYLOAD14 ile de eşittir. Yeni literal'lar yalnız ast.Constant string'lerinde ters çevrildiğinde operational AST eşittir; ortak ast.dump SHA256 04b25a00543ca04b1eff7bbfdb0348f01b7074f63338037bb4293be5ade96bdb. SUP15 için de ast.parse yapıldı. Hazırlanmış Python compile/exec/import edilmedi. C# veya PowerShell parser/compiler çalıştırılmadı; yazarın PS parse0 beyanı bağımsız ölçümüm değildir.

START15'in literal wrapper dahil uzunluğu 13547 UTF16 birimidir, 25000 sınırından küçüktür. Prompt içindeki komut ile START15 ve CS/Python hash bağları karşılaştırıldı. Tam kaynak belgelerinin actual safety reviewer'a açılması koşulu sürer; bu incelemede actual araç kabulü denenmedi.

RK1 dar düzeltmesi kaynakta vardır: CS15:136-149 CreatePipe OUT'larını locals'ta tutar; false dönüşten sonra candidate okumaz/close etmez. CS15:211-248 CreateProcessW result'u yalnız başarılı BOOL + pair shape doğrulamasından sonra owned process/thread/PID alanlarına aktarır. finally, başarısız OUT'u okumaz; daha önce sahiplenilen child stdio kopyalarını bırakır. PID snapshot'ı commit olmadan null'dır. Yeni Windows failure-zero garantisi varsayılmıyor. Bu, C# derleme veya native başarı ölçümü değildir.

## Bulgular

F-1 | ENGEL | CS15:298-310 ve START15:77-78,108-110,132-135 pending CreateProcessW sırasında explicit final Job close'u reddedip hard960 owner termination'a dayanıyor; supplied primary kanıt, bu kesişimde son handle bırakılmasıyla olası geç child association/runnable aşamasının ilişkisini açıklamıyor. Exact method-adoption alanları bu eksik ilişkiyi tek başına kanıtlamaz. | açık | - | -
F-2 | ORTA | START15:14-17,52-72 loaded-only/default compiler yolunu sınırlar; ancak application-IO sonucu için startup'tan önceden kuyruklanmış AnalysisCache ve seçili helper/loader sınırları henüz bağlanmış değildir. Concrete cache writer bulundu, Source15'te tetiklendiği gösterilmedi; bunu kapalı IO kanıtı diye kaydetmeyin. | açık | Root | 2026-12-05
F-3 | ORTA | EXTERNAL-ANNEX.zip!evidence/VT-R5-SDK-ACQUISITION-02-SOURCE15-REVIEW-TOOL-01.json:86-128 explicit14 allow-missing, ikamesiz bin/historical-test eksikleri ve directory/test sınırları içeriyor; mevcut 209-file package sonucu whole-module veya dispatch kapsamını kanıtlamaz. Actual Python/host/ref binary ve future adoption/GO girdileri pakette yoktur. | açık | Root | 2026-12-05
F-4 | DÜŞÜK | SOURCE-NOTE15:58 ve PREPARATION15:332,422,575,581 exact14/full14 etiketlerini taşıyor. Actual START/SUP15 schema ve pinleri doğrudur; future adoption/GO şablonunu kör kopyalamak yanlış sürümün review/receipt bağını doğurur. | açık | Root | 2026-12-05
F-5 | DÜŞÜK | PAYLOAD15:745 ve 789-791 yeni selector unknown_required sonucunu generic require ile durdururken yerel ayrıntının proof'a yerleşmesinden önce çıkabilir. Önceden açıklanan O1 tanı borcu sürüyor; operational checker literal-only sözleşmesi içinde sessizce değiştirilemez. | açık | Root | 2026-12-05

Diğer dört maddede Root, owner03:13'teki kapı/paketleme sorumluluğuyla takip sahibidir. 2026-12-05 incelemenin önerdiği takip tarihidir; insan taahhüdü ölçülmedi. Daha erken bir dispatch'ten önce ilgili önkoşul çözülmelidir. F-3 ve F-5'i bu hazırlık içinde ürün/selector düzeltme izni diye okumayın.

## Pending-create, ownership ve hata semantiği

CS15:153-190 tek unnamed/noninheritable Job, yalnız KILL_ON_JOB_CLOSE set/query, üç pipe ve tek JobList/exact3 stdio HandleList kurar. Native setin normal peak'i 9'dur; unmanaged attribute buffer handle sayılmaz. Owner Open'dan önce caller'da tutulur. Process/thread NULL security, lpEnvironment=NULL, explicit pinned Python/cwd/argv ve no-window/extended startup kullanılır. Listedeki 14 unique kernel32 girişinin dışına çıkan postassign, existing-process/PID/CIM/tree, duplicate, breakaway veya privilege yolu görülmedi.

CS15:194-248 CreateProcess boyunca gate tutmaz; Job/attribute/value/child-stdio bellekleri dönüşe kadar korunur. Raw IntPtr için SafeHandle koruması varsayılmaz. Parent stdio uçları tek SafeFileHandle/FileStream sahibine aktarılır; kısmi stream construction hataları çift-close yoluna dönüştürülmüyor. CS15:276-286 finite wait ile process close aynı gate altında seri kalır; pending wait handle'ı eşzamanlı kapatılmaz. CS15:326-344 native return olmadan attribute/value free veya child uç release etmez. Queued fakat henüz startRequested olmamış task, sonradan gate içindeki stop/boundary kontrolünde başlamadan reddedilir.

Pending bulgusunun tam iki olayı şunlardır: CreateProcessW henüz dönmemişken hard960'da owner termination ve OS'nin son kullanıcı Job handle'ını bırakması; aynı istekten bir çocuğun association/runnable aşamasına geçmesi. UPDATE-ATTRIBUTE.article.txt:150-162 JobList ve attribute-value ömrünü açıklar. CREATE-JOB.article.txt:89-90 ve JOB-LIMITS.article.txt:131-137 son handle kapandığında associated process termination'ı açıklar. OBJECT-LIFECYCLE.article.txt:49-79 kernel pointer reference ile handle count'u ayırır. TERMINATE-JOB.article.txt:41 yalnız o anda associated process'leri konu eder. Bu ifadeler, pending çağrının caller ölümünde iptal/rollback sırasını veya son-handle olayından sonra üyelik/runnable olasılığını dışlayan kuralı vermiyor.

Gereken ek kanıt dardır: bu exact JOB_LIST/CreateProcessW interrupted-call sıralamasında çocuk ya oluşmaz ya da son-handle termination kapsamından kaçamaz sonucunu destekleyen authoritative primary API/OS sözleşmesi veya exact uygulanabilir primary implementation/provenance argümanı. Aynı 960/tek-slot/API sınırını koruyan yeni bir protokol gösterilecekse o protokolün bu iki olay arasındaki ownership bağını ayrıca göstermesi ve yeniden incelenmesi gerekir. Mevcut corpus'tan böyle bir kod farkının yeterli olacağı çıkarılmadı. Süreyi uzatma, probe/native fixture veya yeni API yetkisi verilmez.

Bu talep bütün OS arızalarında mutlak realtime garanti değildir. Source15 ilgili pending dalını tasarlayıp açıkça kabul ettiği için o dalın sorumluluk bağı gereklidir. Belgede açık garanti bulamamak Windows'ta kesin orphan oluştuğu anlamına gelmez. Aynı şekilde genel object retention veya Job policy metni de bu dar yarışı otomatik kapatmaz. Source13'teki olası canlı süreçle normal guard disarm kusuru Source15'te görülmedi; yeni kernel-boundary adayının kanıt açığı ayrı kalır.

## Normal kapanış, ham çıktı ve süre kontrolü

START15:80-104 hem stdout/stderr okumalarını ve stdin write'ı task olarak tutar; write tamamlanıp Close olmadan stdin_closed olumlu olmaz. Native exit gözlemi, iki EOF ve tamamlanmış stdin birlikte aranır. ActiveProcesses=0 yalnız ek örneklemdir. Pozitif sonuç ayrıca Job boundary close, resource release, tam/strictUTF8 raw, tek SUPERVISOR15 receipt, gerçek payload SystemExit0 ve post-preservation ister. TerminateJobObject/CloseHandle başarısızlıkları fiziksel exit'e çevrilmez. CS Close başarısızlığında sahip alan tutulur; guard normal şekilde disarm edilmez.

950 stop, 955 boundary-close denemesi, 959 IO gözlem sınırı, 959.9 export wait ve 960 hard owner sınırı kaynakta vardır. Stopwatch kaynak/ref okuma, Add-Type, Job setup, Python bootstrap ve export'tan önce başlar. Checker900/operation840 ve report60 rezervi değişmemiştir. Read/source pin/DNS preflight <=45 ve call10 üst sınırları supervisor'dadır. Bu süreler source inequalities'dir; actual scheduling, callback, ABI, nested-job veya OS termination süresi ölçülmedi.

16MiB combined raw ve wire cap vardır. Aşan veya UTF8/receipt/export eksikliği olan yol UNKNOWN_STOP olur; wire fallback raw'ı çıkararak başarı üretmez. Döngüden hata ile erken çıkıldığında sonraki exit/EOF'nin tam gözlemi garanti edilmez; kayıt UNKNOWN_STOP ve guard/Job sorumluluğu sürer. Hard kill'de son receipt olmayabilir; Root bunu actual exit/full capture kanıtı diye kaydedemez.

## Compiler, loaded commands ve application IO kontrolü

Owner03:7-9, method03:5-11 ve exact9355f109 proposal'ın 39-95. satırlarıyla karşılaştırıldı. Yeni izin host typed compilation/assembly load + private at-birth Job/listed own API setidir. Aynı kullanılmamış owner02 SDK02 slotu, A2, üç resmi URL/SHA512, caps ve no-retry sınırı kalır. SDK subject/compiler/restore/build/harness/native fixture veya policy/cache değişimi yetkisi yoktur.

START15 Utility zaten loaded değilse durur; Add-Type/JSON CommandInfo'larını ExportedCmdlets üzerinden alır, AddType implementing type ve pinned Utility path'ini karşılaştırır. Missing command için yeni import/discovery fallback yazılmamıştır. Sabit Get-Module core lookup'unun actual host availability'si ölçülmedi. Host metadata/ref dosyaları, 167 default ref + SMA ve Roslyn files pinlenir; metadata binary-to-source reproducible build eşliği değildir.

AddType-installed-commit.cs.txt:555-625,643-715,994-1096,1175-1222'de seçili TypeDefinition/default library/default refs/no OutputAssembly/no CompilerOptions yolu Roslyn ve MemoryStream emit/load'a gider. Source15 C#'ta signing/resource/include/analyzer veya dosya yazan executable initializer yoktur. Cache sözlükleri burada bellektedir. Roslyn default null signing/provider ve null PDB/XML/resource stream parametreleri, Compilation.cs.txt:2784-2809,2944-3025,3268-3291; PeWriter.cs.txt:292-305 seçili PE stream'ine yazımı destekler. MetadataReference.cs.txt:241-280 read-only open bayraklarını gösterir. Exact VMR CLR shared loader:375-434 ve CoreCLR:72-82 MemoryStream→InternalLoad→AssemblyNative_LoadFromStream QCall bağını gösterir. Önceki dotnet/runtime404 artık bu iki managed gövdenin yokluğu değildir.

Somut uygulama cache yolu ayrıdır: CommandDiscovery.cs.txt:709-728,995 missing/discovery yolunu; AnalysisCache.cs.txt:665-695 queued Serialize,766 Directory.CreateDirectory,832 File.Create ve1031-1033 startup cleanup task'ını gösterir. Source15'in yeni discovery'yi tetiklediği veya actual cache yazdığı kanıtlanmadı. Loaded-only seçim yeni trigger'ı azaltır; geçmişten queue yokluğunu ölçmez.

EmitStream/SimpleEmitStreamProvider/StandardFileSystem helper gövdeleri, native QCall/dependency/callback closure ve startup pending-cache state bu supplied bounded evidence içinde kapanmamıştır. Bunlar unsafe source bulunduğu kanıtı değildir. F-2'nin düzeltmesi, future adoption'da seçili parametre/ref/callgraph argümanını, bu küçük somut kaynak sınırlarını ve gerçek chosen host için gerekli startup/loaded-command koşullarını açıkça bağlamaktır; gerekiyorsa ayrı yetkili ölçüm planı gerekir. Cache/log bastırma veya genel OS/JIT/background sıfır IO iddiası çözüm değildir. Root'un dar application helper/temp/cache/output yorumu makuldür; gerçek PowerShell application cache yazımını bu yorumun dışına atamaz.

START15:52-56 adoption status/source hashes ve pinlerin gerçek byte eşliğini kontrol eder; ispat içeriğinin yeterliliğini hesaplamaz. Yeni iki exact-source review, somut kanıt ve Root değerlendirmesi oluşmadan status string doldurmak F-1 veya F-2'yi kapatmaz. Bugün böyle bir adoption veya GO yoktur.

## Tam operational checker güvenlik ve koruma kontrolü

Tam PAYLOAD15 okumasında network yalnız resmi metadata/checksum/SDK URL'lerine ve NoRedirect opener'a gider; üç fetch'te tek application GET, status/URL/content-encoding/content-length/stream cap ve hard timer kontrolü vardır. Metadata SDK/runtime/date/RID/URL/SHA512 ve checksum exact filename uniqueness ile bağlanır; ZIP hem transferde hem diskte SHA512 doğrulanır. No SDK execution, import/load veya MSBuild evaluation yolu görülmedi.

ZIP preflight tüm adları extraction'dan önce casefold alias/file-dir collision, traversal/ADS/reserved name, reparse/type/method/extra ve sayı/byte caps ile sınırlar. Regular entry'ler xb ile çıkarılır; streamed size/CRC, tam dosya SHA envanteri ve exact directory seti diskle karşılaştırılır. Reparse/canonical kontrolleri path tabanlıdır; hostile eşzamanlı filesystem mutation'a karşı handle-based atomic proof değildir. Hash-pinned official archive, ordinary chosen context ve current no-reparse önkoşulu korunur.

Preservation zinciri source9 + immutable compile3 + tool9 + deps1 + surviving runtime97 = 119 distinct path mantığıdır; runtime181/missing84 ve source9 exact names ayrıca pre/post kontrol edilir. Source05 freeze SHA a3e7c03e... ve tam9 dosya pinleri arşivde doğrulandı. Driver.cs:34-43, observe-case.ps1:14-16 ve run-matrix.py:549-552 koşulsuz runtime ret guard'ları durur. Edinim host Job'ı F2/V native-harness kanıtı değildir.

Targeted XML selector yalnız frozen net8/C# üç project, shipped props/targets, analyzer/config, finite Csc/CoreCompile consumer map, declared compiler file ve dependency/PE-import/version/refpack closure üretir. Unknown required girdiler fail-closed kalır. Varsayılan binding, optional target, generated file, external editorconfig ve OS inbox import varsayımları açık sınırlardır; loader/MSBuild/target execution veya bütün SDK runtime closure'u değildir. OldSDK/source/config mevcut içeriği yeni build output'u diye kullanılmaz. O1 yalnız tanı kaybıdır; başarısızlığı başarıya dönüştürmez.

Supervisor aynı Python içinde fresh globals ile literal-derived checker'ı çalıştırmak üzere yazılmıştır; ikinci Python spawn etmez. Current process token'ını readonly sorgular, ordinary medium/unelevated/nonservice ve Root SID/authentication baseline eşliği ister; actual token sonucu ölçülmedi. Canonical proxy mapping, pinned urllib getproxies/ProxyHandler davranışıyla karşılaştırıldı: env nonempty önceliği, registry fallback, gerçek https seçimi/bypass ve unsupported/authenticated selection STOP korunur. Private pre/post snapshot raw değerleri public log'a dökülmez; per-request atomik proxy veya registry lock iddiası yoktur. Tek preflight çağrısı host başına getaddrinfo, first failure STOP; HTTP/A2 create DNS success'ten sonradır. Gerçek HTTP kendi resolver'ını tekrar kullanabilir; preflight IP pinleme veya DNS değişimi değildir.

A1 exact iki rapor pre/post sabittir. A2 varsa durur, yeni slot veya retry/cleanup yoktur. Hata/phase timeout kısmi A2'yi korur; timeout os._exit receipt/post-check bırakmayabilir, dış owner bunu UNKNOWN_STOP tutmalıdır. Report cap aşımı STOP üretir; reports yalnız A2 altında exclusive yazılır. Parent receipts'ini E'ye acquisition worker yazmaz.

## Kaynak, kayıt ve gerçek inceleme sınırı

Normative AGENTS ve daima altı kural tam okundu. Module/domain ilgili scope/operational-gate bölümleri, SOP HIGH/scope/review hükümleri, prompt_gate sourcepack/review parser bölümleri, queue rows ve owner03/method03/owner02/proposals kontrol edildi. Tüm Source15 çalışma gövdeleri tam okundu. NOTE15 ve evidence REPORT01–03 okundu; PREP15 JSON tamamı parse edildi, pin/template/resource/budget/evidence alanları ve full byte/AST değişim ilişkisi kontrol edildi. PREP'teki her tarihsel anlatı veya tüm normative74/module semantiği yeniden denetlenmiş değildir.

Primary AddType/Roslyn/CLR/Windows tam dosyaları hash'lendi; raporda adlandırılan seçili call-graph ve sözleşme satırları doğrudan okundu. Her transitif dependency veya bütün primary dosyaların her satırı semantik olarak taranmadı. Çok dosyalı ilk görüntülemelerde kesilen çıktılar tam okuma sayılmadı; tam dört operational source ayrı bütçelerle okundu. Historical reports yalnız iddia ve provenance girdisidir; eski olumlu sonuçlar yeni verdict'e taşınmadı.

Current tool-generated ZIP e45c3ee... / 209 dosya + manifest doğrulandı. Build0 historical packaging receipt'idir. Fourteen allow-missing, canonical extra yolları, ikamesiz generated bin ve historical tests/Diten.Pvg.Application.Tests/RegPvBase, directory-only listing ve test-name selection caps sınırlılıkları açık kalır. services/frontend tüm gövdeleri pakette değildir; whole-module/dispatch PASS çıkarılamaz.

Tarihsel e00 queue R5 READY, current queue R5 IN_PROGRESS ve SDK02 PLANNED ayrı görüldü; prompttaki READY satırı future target'tır. Source13 negative, Source14 Root RK1 HOLD ve Source15 yeni candidate ayrıdır. Source05 V/F2/AC45 açık, 0pair/0stage ve üç ret guardı korunur.

Bu inceleme sırasında yalnız archive/file/hash/JSON/AST/text okuması ve istenen üç yeni UTF8 LF çıktı yazımı yapıldı. Hazırlanmış C#/PS/Python/payload/selector/guard, Add-Type, compiler, assembly/native/Job, identity/DNS/HTTP, SDK, Git veya gate çalıştırılmadı. Runtime/ABI/nested/IO/token/DNS/deadline/security acceptance ölçülmedi. Normal gate, DoR, Root GO, method adoption, dispatch/launch veya SDK/runtime/kabul yetkisi verilmez.
