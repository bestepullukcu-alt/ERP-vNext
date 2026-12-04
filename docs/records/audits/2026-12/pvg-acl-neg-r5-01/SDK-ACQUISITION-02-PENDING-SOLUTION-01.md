# SDK02 pending sahiplik çözümü01 — kapsam önerisi

2026-12-04 Asia/Baku. WP-0230-DL12-SDK-ACQUIRE-02 / MOD-0230 DL-12. Yazar: /root/sdk02_pending_ownership_solution_01. İstenen Codex HIGH/inherited; kullanılan exact model/effort unknown/unmeasured. Bu belge teknik yazarın araştırma ve tek alternatif planıdır; bağımsız inceleme, CT kabulü, onay veya yürütüm kaydı değildir.

**Sonuç:** Source15 F1 mevcut kapsamda kapanmadı. Kanıtlı bir source16 düzeltmesi bulunmadı ve hazırlanmadı. Tek öneri: child Python yaratımını kaldırıp mevcut PowerShell sahibi içinde kurulu CPython3.13'ün tek interpreter'ını gömmek. Bu izin değişikliğidir; önce bağımsız kapsam incelemesi ve sahibi onayı gerekir. Yeni plan F1'e neden olan iki ayrı süreç arasındaki bağı kaldırır; bütün runtime/IO kapılarını kapattığı iddia edilmez.

## 1. Okunan girdiler ve ölçülen koruma

R salt okunur CT worktree'sidir; W/e00 frozen referanstır. Git/HEAD/status ölçülmedi ve bu işçi iki worktree'ye yazmadı. Root'un cbd2b482d/clean son mesajı bağımsız Git ölçümü sayılmadı. Yazılanlar yalnız E altındaki bu iki yeni belge ve SDK02-PENDING-SOLUTION-01/ kanıt dizinidir.

R AGENTS.md ve daima altı kural; configuration-safety/status-reporting kuralları; CT skill ve SOP17.1,20.4,21–24 ile kart scope/review hükümleri okundu. Module pack/domain-config'in ilgili scope/gate dilimi görüldü; tam modül semantik denetimi yapılmadı. owner03:7–11 ve method03:5–11 mevcut iznin at-birth Job/listelenmiş API + in-memory Add-Type olduğunu, yeni native yol eklemenin sessiz yapılamayacağını açık tutar.

Review03 ZIP SHA256 a9c32d931eecfda1c92654f059de83e07f8a095cb6d6d3270e86362513af3a9d ölçüldü. Formal03 rapor/proof/machine kaydı, yazar aktarımı, tam HOST15/START15/SUP15/NOTE15 ve ilgili F1 primary gövdeleri okundu. Aktarım özgün yazar transkripti değildir. Formal03 hükmü UYGUN DEĞİL,0 kritik/1 engel/4 diğer olarak korunur (REVIEW03.md:6,37–41).

STATIC-INSPECTION-01.json gerçek bayt/hashleri taşır. Source07 gövde70687B/4b4925c5…365b85; payload15 70798B/7e7f7157…749e. Literal3/3/1/1/1/1 ile exact payload yeniden üretildi; yalnız izinli string sabitleri ters çevrilince AST eşit, ortak AST SHA256 04b25a00543ca04b1eff7bbfdb0348f01b7074f63338037bb4293be5ade96bdb. START15 uzunluğu13547 UTF16<25000. Prepared kaynak exec/import/compile edilmedi; AST parsing çalıştırma değildir.

## 2. F1 — olgu ve çıkarım

**Olgu:** CS15:136–149 ve211–248 failed OUT'u owned handle/PID saymayan RK1 düzeltmesini içerir. Yeni plan bu kaynakları değiştirmez; yeni native kaynak olursa aynı success-only transfer kuralını taşımak zorundadır.

**Olgu:** CS15:214–216 CreateProcessW/JOB_LIST henüz dönmeden child stdio/attribute/Job lifetimeları tutulur. CS15:303–306 explicit son Job close'u pending çağrıda reddeder. START15:5–6,77–78,108–110,132–135 hard960 owner sonlandırmasını sürdürür. Pending dalında stdin kaynak verilmez; bu, bir kernel child'ın son-handle kapsamına girdiğinin kanıtı değildir.

**Primary dayanak:** Existing UPDATE-ATTRIBUTE.article.txt:150–162 JobList atamasını ve attribute value ömrünü; JOB-LIMITS.article.txt:131–137 associated process'lerin son handle kapanışında termination'ını; CREATE-JOB.article.txt:89–90 kapanışı; OBJECT-LIFECYCLE.article.txt:49–79 handle/pointer reference ayrımını; TERMINATE-JOB.article.txt:41–42 çağrı anındaki associated process'leri anlatır. Tam yedi mevcut gövde immutable annex'ten byte eş kopyalanıp hash'lendi. Bu ifadeler interrupted CreateProcess/caller death sırasında rollback veya geç association sırasını açıklamaz.

**Çıkarım:** Aynı iki olayı koruyup SafeHandle/refcount, daha erken terminate, timer sırası, tekrar ActiveProcesses=0 veya adoption string eklemek bu dar ispatı sağlamaz. JOB-LIMITS:206–210 active-limit reddini anlatır; in-flight association ile limit değişiminin bariyeri burada verilmez. Yeni DEBUG-KILL-ON-EXIT gövdesi L45,L53 already attached debuggee sözleşmesini verir; interrupted creation bağını ayrıca açıklamaz. Bu yollara çözüm hükmü verilmedi. Windows'ta orphan bulunduğu da ileri sürülmez.

Aranan dar sonuç değişmedi: exact interrupted-call sırasında child ya oluşmaz ya da son-handle termination kapsamından kaçamaz. Bütün OS arızaları için mutlak/realtime garanti istenmedi. Mevcut izin ve primary kanıtla bu sonuç gösterilemedi.

## 3. Tek somut alternatif — CPython aynı sahibi içinde

Yeni host interop hiçbir child oluşturmaz. Kurulu Python313/python313.dll ve yalnız kanıtlanmış kurulu host dependency'leri mevcut PowerShell sürecine yüklenir; tek main interpreter, tek dedicated managed OS thread üzerinde init → visible bootstrap/supervisor → değişmeyen operational07 → finalize yürütür. Subinterpreter, başka Python süreci veya yardımcı executable yoktur. Kurulu Python host kütüphanesi edinilen SDK subject'i değildir; A2/OldSDK altından DLL/assembly yükleme, SDK compiler/build/restore/harness/native subject yürütümü yasak kalır.

Bu bir uygulanmış kaynak değildir. CPython C API gövdeleri/header/kurulu DLL exact eşliği bu işte edinilmedi; bu yüzden C API seçimi uygulanabilirliği kanıtlanmış PASS sayılmaz. Aşağıdaki sonlu plan, kapsam incelemesinin ve sonraki kaynak yazarının somut sınırıdır.

### İstenen izin farkı

| Mevcut owner03 | Önerilen dar fark |
|---|---|
| Ayrı ilk Python EXE, JOB_LIST, exact3 inherited stdio, Job ve process/thread handle'ları | Child/CreateProcess/JOB_LIST/Job boundary kaldırılır; tek interpreter aynı mevcut PowerShell PID'sindedir. Eski9-handle cap yeni modele otomatik taşınmaz. |
| Yalnız onaylı kernel32 own-handle API'leri | Yalnız sabit kurulu host DLL'lerinin yüklenmesi/export çözümü: LoadLibraryExW, GetProcAddress, GetModuleFileNameW; kendi stdio için GetStdHandle/SetStdHandle; mevcut self-Kill hard guard korunur. Arbitrary DLL/export yolu yoktur. |
| Python EXE çalıştırma ve pinleme | Exact kurulu python313.dll + seçili host dependency closure execution izni. Python EXE pini korunur ama çalıştırıldığı söylenmez. Yeni supervisor gerçek owner image/PID ve loaded DLL yollarını ayrıca bağlar. |
| Çocuk stdio kopyaları; duplicate yasağı | Yalnız mevcut sahibin stdout/stderr CRT fd'leri için sonlu in-memory capture: aynı kurulu CRT'de _pipe,_dup,_dup2,_close,_read,_write,_get_osfhandle,_setmode. Bu dar own-stdio duplicate izni açıkça istenir; process/Job handle duplicate, existing-process attach ve PID lookup açılmaz. |
| Host Add-Type sınırlı compilation/load | Aynı built-in typed in-memory yol sürer; yeni CPython ABI/stdio gövdeleri iki independent review'a tam görünür. Helper/scratch/temp/cache/output yolu eklenmez. |

Önerilen CPython export listesi: Py_IsInitialized; PyPreConfig_InitPythonConfig; Py_PreInitializeFromBytesArgs; PyConfig_InitPythonConfig; PyConfig_SetBytesArgv; PyConfig_SetString; PyConfig_Read; Py_InitializeFromConfig; PyConfig_Clear; PyImport_AddModule; PyModule_GetDict; PyRun_StringFlags; PyErr_Occurred; PyErr_Clear; Py_DecRef; Py_FinalizeEx. Başka API gerekiyorsa scope'a sessiz eklenmez. PyConfig/PyPreConfig/PyStatus ve cdecl ABI'si exact3.13 header/source ile gösterilmeden kaynak dondurulmaz. Private/underscored CPython export, Python.NET/paket/installer veya SDK C/C++ compiler yoktur.

Loader çağrısı tam Python kurulum yoluna, DLL_LOAD_DIR|SYSTEM32 per-call bayraklarına ve doğrulanmış module path/hash'e bağlıdır. Global DLL search directory, PATH/env/registry/ACL/policy değişimi ve LOAD_IGNORE_CODE_AUTHZ_LEVEL yasaktır. DLL'nin DllMain/import extension etkileri IO/dependency kanıtının parçasıdır. Microsoft LOAD-LIBRARY-EX.webbody L92–98,L164–172 per-call arama ve redirection sınırını gösterir; yalnız path yazmak gerçek loaded-image eşliği kanıtı değildir.

### Kaynak yazarının uygulayacağı protokol

1. Entry Stopwatch ve mevcut self-process hard960 guard, source/ref okuma/Add-Type/CRT redirection/DLL load/preinit/init'ten önce kurulur. Hard callback CPython/GIL'e veya capture lock'una girmez. Delegate/process/thread sahipleri canlı tutulur; normal guard disarm son adımdır.
2. Saved own stdout/stderr CRT fd kopyaları retained olur; iki binary noninheritable memory pipe ve iki reader thread önce kurulur. CRT fd1/fd2 ve Win32 STD_OUTPUT/STD_ERROR yalnız bu pipe'lara yönelir. Normal yol stdout/stderr byte'larını birleştirilmiş16MiB sınırında hash/retain eder; aşım ilk STOP ve own-host termination'dır. Export saved stdout fd üzerinden capture dışında yapılır. Scope cap: iki pipe çifti4 + saved2 + fd1/fd2 writer copies2 = en fazla8 yeni explicit native IO handle; modül referansları ve zaten inherited tool stdio ayrı açıklanır. Kısmi başarısızlıkta successful own fd'ler bir kez kapanır.
3. Py_IsInitialized true ise dur; aynı thread'de tek config/init. Exact kurulu python.exe mantıksal program/executable alanıdır; argv/orig_argv '-X utf8 -B -', UTF8 mode, dont_write_bytecode, cwdV ve CLI ile eşdeğer stdlib/sys.path/registry/environment çözümü init config ile oluşturulur. Sonradan sys.executable/argv/sys.path atayıp eski guard'ı kandırmak yoktur. Genuine environment/normal token/proxy/DNS davranışı korunur. Gerçek process image PowerShell'dir; eski payload'ın actual_sys_executable değeri mantıksal CPython alanı olarak dürüst host-shape açıklamasına bağlanır.
4. Tam görünür Python bootstrap, aynı interpreter'ın __main__ globals'ında supervisor'ı çalıştırır. SUP15'in owner/method/transport/receipt bağları yeni onaylı modele göre revize edilir; operational07 yalnız mevcut altı literal grubu ile kalır. Host-shape literal yeni gerçek role döner; O1/selector mantığı değiştirilmez. Python C API'yi controller çağırmaz; init/run/finalize aynı OS thread'dedir. Native C çağrısı boyunca borrowed/new refs, marshalled strings/config buffers ve DLL/delegate ömrü açık tutulur; error output sahiplik sayılmaz.
5. Wrapper SystemExit'i Python içinde yakalayıp tam supervisor sonucunu üretir; Python900/operation840, preflight45/call10, outer960 ve poll<=45 değişmez. sys.exit/SystemExit0 tek başına yeterli değildir. Normal finalize tamamlanır, worker bitişi gözlenir; sonra CRT/Win32 stdio restore, writer close ve her iki reader EOF gerekir. Aynı main-thread finalize/GIL kontratı exact CPython kaynaklarıyla doğrulanır; Py_FinalizeEx pending veya Python thread açıkken DLL unload, source/buffer/free, ikinci init ya da guard disarm yoktur. Runtime DLL process exit'e kadar yüklü kalır.
6. StrictUTF8 raw, hash/bytes/EOF, finalize sonucu, tek inner receipt, gerçek payload SystemExit0/post-preservation ve exact GO/review pinleri tam ise sonuç file-only review-pending olabilir. Raw/wire16MiB, callerUTF16<25000; actual tool host exit/EOF'sini Root dışarıdan kaydeder. Kendi süreç sonlandırması self-observed exit sayılmaz. Fatal error/os._exit/hard kill/eksik raw veya receipt UNKNOWN_STOP; A2 korunur, slot tüketilir, retry yoktur.

## 4. F1'in kaldırılma argümanı ve sınırlılığı

Önerilen kaynakta state sırası: guard → host load/init → tek interpreter/checker → finalize → stdio EOF/export → host exit. Bu hallerin hepsi aynı mevcut process içinde gerçekleşir. Authored launcher'da process-creation çağrısı bulunmaz. Dolayısıyla F1'deki pending child creation + başka owner'ın son Job handle bırakması çifti yoktur. Hard stop, ayrı çocuğa ait bilinmeyen association sırasını beklemez.

Microsoft TERMINATE-PROCESS.webbody L32,L59–63 own process termination'ın bütün thread'leri durdurduğunu, pending IO completion/cancellation sınırını açıklar. EXIT-PROCESS.webbody L55–67 thread/handle kapanışı ve DLL-detach deadlock sınırını ayırır. Plan hard stop'ta mevcut self-Kill kullanır; cooperative Python exception/finalize veya ExitProcess DLL cleanup'ına dayanmaz. DLL thread'leri aynı process'tedir; child spawn yokluğu exact host/import callgraph'ında doğrulanmadan bu argüman uygulanmış sayılmaz. OS/kernel arızalarına mutlak zaman garantisi verilmez.

**Kaldırılan ihtiyaç:** interrupted CreateProcess/JOB_LIST late-association ispatı. **Yeni açık ihtiyaç:** exact embedded CPython host/dependency/config/C API/stdio/no-child/no-IO kanıtı. Eski Source15'e geriye dönük UYGUN veya F1-closed yazılmaz.

## 5. Bağımsız kapsam/kaynak incelemesinin somut geçiş ölçütleri

- Önce bu izin farkını sahibi kararından ayrı iki independent scope reviewer değerlendirir. Görüşleri source hazırlama/onay yerine geçmez; Root formal kayıt/paket/kapıları yönetir.
- İzin verilirse yeni immutable source16 tam CS/PS/Python/bootstrap/NOTE/PREPARATION ve pinleri hazırlanır. Eski15 değiştirilmez. AST eşliği/literal3/3/1/1/1/1, failed-OUT success-only ownership, complete full-readable caller ve <25000 UTF16 bağımsız yeniden ölçülür.
- Reviewer eski pending-init/run/finalize/stdio failure dallarını her adımda own-host kill'e kadar izler; CreateProcess/shell/subprocess/SDK load/export yokluğunu bütün seçili source/import/dependency yolunda doğrular. Hiçbir kaynak/handle released iken native iş devam etmez; BCL hard guard Python GIL'den bağımsızdır.
- CPython3.13 resmi source/header exact installed binary provenance, main-thread/GIL/SystemExit/finalize, argv/sys.path/UTF8/-B/genuine environment eşliği ve loaded-image closure gösterilir. Bu gövdeler mevcut pakette yoktur. Daha sonra salt okunur kanıt yetkisi gerekir; bu işin6-sorgu sınırı aşılmaz.
- CRT fd/Win32 stdio birlikte capture edilir; selected native extension/fatal/startup yazılarının bypass yapmadığı, own8 cap, no duplicate leak, partial failure/close/EOF/restoration argümanı kaynakla ölçülür. Bu yapılmadan 'complete raw' benimsenmez. Gerekirse ayrı yetkili ölçüm planı; şimdi probe yoktur.
- F2 application helper/temp/cache/output koşulu sürer: Add-Type AnalysisCache/startup queue ve CPython import/pycache/sitecustomize/config/extension IO closure ayrı before-GO kanıtıdır. -B yalnız bytecode koşuludur; bütün IO'nun yokluğu sayılmaz. Çevreyi bastırarak veya policy değiştirerek geçiş yoktur.
- Aynı unused SDK02/A2, resmi üç URL/SHA512, byte/disk/ZIP/119-preservation/no-retry sınırları; A1/OldSDK/Source05/W/B/tarih ve V/F2/AC45/üç ret guardı/0pair/0stage korunur. Normal gate/DoR, güncel baseline, iki exact-source review, exact method adoption/immutable GO ve actual tool acceptance daha sonra ayrı gerekir. Hiçbiri şimdi tamam sayılmaz.

## 6. Yeni kanıtın sınırı ve tek sonraki adım

Resmi Microsoft alanlarıyla tek bounded arama6 sorguda durdu. Local urllib ile7 doc-body denemesi DNS çözümünde başarısız oldu; SDK URL/DNS preflight değildir. Ardından web aracıyla aynı listedeki5 belgenin tüm numbered extracted satırları alındı. Toplam body-attempt12, farklı URL7; yeni full extracted body5. HTML/origin status erişilemedi: manifest status'u dürüstçe unknown olarak taşır. Web gövde hash'i tool-extracted UTF8 metnindir, original HTTP HTML hash'i değildir. Community/External Staff Q&A arama sonuçları API/OS garantisi sayılmadı. Yeni kaynaklar F1 sözleşmesini tamamlamadı.

Report/proof exclusiveUTF8LF; primary manifestler, tam5 web gövdesi ve tam7 mevcut byte-eş primary kopya SDK02-PENDING-SOLUTION-01/ içindedir. Tam49+19+7 tarihsel corpus'un her satırının yeniden semantik denetimi yapılmadı. Native/Job/compiler/Add-Type/assembly/prepared Python, token/host ölçümü, SDK HTTP/DNS, edinim, cleanup, Git/kuyruk/paket/onay/GO yazımı yapılmadı. Yeni A2 veya source16 oluşturulmadı.

**Root için tek sonraki adım:** bu embedded-CPython + own-stdio permission delta planını bağımsız kapsam incelemesine ver; ancak ardından sahibi somut izin farkını kararlaştırsın. Mevcut SDK02 slotunu çalıştırma; F1 Source15'te açık, yeni planda topolojik olarak kaldırılmak üzere tasarlanmış, henüz uygulanmamıştır.
