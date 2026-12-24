# SDK02 — erken sahiplik yöntemi değerlendirmesi ve tek kapsam önerisi01

2026-12-04 Asia/Baku. Yazar /root/sdk_pinned_document_transport_author_01; requested Codex inherited, actual model/effort unknown/unmeasured. Yalnız kaynak-kapsam önerisidir; yeni izin, Source14, API/Job/derleme denemesi veya GO değildir. Root somut öneriyi bağımsız tam inceletip mevcut yetkiyle karşılaştırmadan sahibine soru sormaz.

## Sonuç ve tek öneri

Mevcut no-Job/no-new-helper/no-PID-tree ve900/960s kapsamıyla pending native Start veya başarısız Kill/Wait sonrasında gerçek kapanış sorumluluğunu bütçe sonuna taşıyan somut protokol gösterilemiyor. Owner'ı gerçek close'a kadar süresiz tutmak960s'yi bozar; guard'ı kapatıp self-exit/UNKNOWN_STOP üretmek ise olası Python yaşamını kernel sorumluluğuna bağlamaz. Source13'e küçük patch ekleyerek bu belirsizlik sürdürülmemelidir. Mevcut edinim yöntemi HOLD kalır.

**Tek önerim:** yalnız kullanılmamış SDK02 file-acquisition slotunun host Python'ı için, doğumda atomik bağlanan private unnamed KILL_ON_JOB_CLOSE kernel Job ve bunu kuracak sınırlı host Win32 interop/managed assembly compilation-load iznini ayrı somut sahip kararına sunmak. PROC_THREAD_ATTRIBUTE_JOB_LIST association ilk Python yaratımının parçası olmalı; Job ilk Python isteğinden önce var, sahibi belli ve handle'ı noninheritable olmalıdır. PythonSupervisor'ın kendi içinde sonradan Job yaratması veya post-birth AssignProcessToJobObject bu öneri değildir.

Bu izin **ek SDK denemesi istemez**. Owner02'nin tek kullanılmamış A2 slotu, aynı exact resmi SDK8.0.428 win-x64 URL/hash, aynı900/960 ve dosya/byte/ZIP/closure koşulları korunur. Job/native host API ve mevcut PowerShell'de sınırlı typed-interop compilation/assembly load mevcut no-Job kararında yoktur. Rootun source13 tek-Python HOW yorumu yeni kernel kaynağını veya compilation'ı kendiliğinden onaylamaz. Bu nedenle tek yeni insan kapsam kararı gerekir; teknik TBD'ler onayla kapanmaz.

## Erken yöntem değerlendirmesi — olgu, çıkarım, ölçülmeyen

DIALOGUE02 tam19452B/SHA0c89c4b4ab276c0dd60e8876cd5e40186b29fd8840dc7fa630ec2149f7441c1a: UYGUN DEĞİL,0kritik/1engelleyici/1diğer. HIGH02 tam14990B/SHA89cc0825ce5b86e5049d8f503f7f858fec1a80dc0bce8bce0d003ebead47aff6: UYGUN DEĞİL,0/1/2. İki rapor tam okundu; reviewer'larla temas kurulmadı.

| Concern | Beklenen | Source13 gerçekliği | Runtime gerçekliği / Gap |
|---|---|---|---|
| Pending native Start | Doğumdan deadline/close'a sahiplik | Task pending iken export, hard guard Dispose ve launcher exit yolu var | Late-start/orphan ölçülmedi; actual association/exit olmadan owner ayrılabiliyor |
| Kill/Wait failure | Gerçek close veya bağımsız sahiplik sınırı | Kill hatası/Wait timeout kaydedilip exit_observed false ile exit98 mümkün | API hatası ölçülmedi; UNKNOWN fiziksel termination sorumluluğu değil |
| Bootstrap | Dış owner altında | Confirmed-start gözetimi ve iç Popen'ın kaldırılması olumlu | Eski özgül kusurlar azaldı; toplam lifetime engeli kaldı |
| Proxy normalization | Gerçek handler seçimi | Canonical/lower-collision unsupported STOP | Eski özgül ayrışma kaynak düzeyinde giderilmiş; örneklem sınırı sürer |

Çıkarım: daha uzun wait/retry veya ek metadata, native Start pending iken henüz bilinen process handle bulunmamasını çözmez. Managed retained Process'in tek başına yeterli olduğu savunulmuyor. Önerilen kernel boundary, owner'ın normal/abnormal çıkışından sonra lifecycle politikasını taşıyabilecek asgari ilave mekanizmadır. Bütün OS/kernel arızalarına mutlak hard-realtime garanti istenmiyor; tanımlı pending/kill/wait/owner-exit dallarının sorumluluğu isteniyor.

Rootun reviewer teknik açıklaması aktarılmış girdidir; current13 negatif verdict değişmedi. Owner02/PLANNED WP02 ve Rootun SOURCE12-HIGH-HOLD-CT01 provisional HOW yorumu tam okundu. SOP §12.1 kanıtlanmış blocker sonrası gereksiz inspection'ı durdurur; §19.4 STOP→classify→authority/plan→supersede/new WP→redispatch ister. Bu tur source14/pack/queue/onay kaydı açılmaz.

## Primary dayanak — Root sağladı, yazar ağ çağrısı yapmadı

- [UpdateProcThreadAttribute](https://learn.microsoft.com/en-us/windows/win32/api/processthreadsapi/nf-processthreadsapi-updateprocthreadattribute): Rootun okuduğu JOB_LIST açıklaması child creation'da job-handle association'ını; HANDLE_LIST açıklaması listed inheritable handles/bInheritHandles=true ve no pseudo-handle gereğini bildirir. JOB_LIST için Windows10+/Server2016+ desteği bildirilmiştir. Actual host OS build/nested-job kabulü ölçülmedi.
- [JOBOBJECT_BASIC_LIMIT_INFORMATION](https://learn.microsoft.com/en-us/windows/win32/api/winnt/ns-winnt-jobobject_basic_limit_information): Root aktarımı KILL_ON_JOB_CLOSE son Job handle kapanınca associated process termination politikasıdır; ExtendedLimitInformation yapısıyla ayarlanır. Pending CreateProcess/last-handle-close ilişkisi exact implementasyonda ayrıca kanıtlanmalıdır.
- [Job Objects](https://learn.microsoft.com/en-us/windows/win32/procthread/job-objects): Root private/nested Job ve TerminateJobObject tasarım metnini okudu. Genel nested destek, mevcut tool Job hiyerarşisinin uyumu veya normal-user başarısı kanıtı değildir.
- [Add-Type](https://learn.microsoft.com/en-us/powershell/module/microsoft.powershell.utility/add-type?view=powershell-7.5): Rootun okuduğu metin default source compilation'ı in-memory assembly olarak açıklar. Bu tek başına **incidental temp/cache/output IO yok** veya actual7.6.9 implementation kanıtı değildir.

Bu sayfalar yazar tarafından fetch edilmedi; köken Rootun primary-doc okuma notudur. Remote byte/hash uydurulmadı. HOST-API-AVAILABILITY01 PowerShell7.6.9 Core/CLR10.0.14/Process10 ve managed API/delegate availability bildirir; HOST-LENGTH-PROBE01 zararsız25000ASCII komut0'dır. ROOT-USER-BASELINE01 own-current-token/medium/unelevated örneklemidir. Bunlar Job/native CreateProcess/typed compiler/temp-IO/actual960 veya future same-context başarı testi değildir.

## Yeni dar izin ve resource seti

Mevcut resmi exec_command ve require_escalated actual araç güvenlik incelemesi, aynı normal kullanıcı/genuine chosen-parent env içinde kalır. RunAs/elevation/admin/token/ACL/DNS/proxy/cert/PATH/registry/security değişimi yoktur.

| Resource/işlem | İzin önerisinin sınırı |
|---|---|
| Job | Tek private unnamed Job; lpName=NULL; yalnız KILL_ON_JOB_CLOSE; owner handle noninheritable; named/global/open-existing Job yok |
| Python | Tek mevcut pinned python.exe -X utf8 -B -; cwd V; file-acquisition supervisor/checker only; existing process attach yok |
| Native handles | Bir Job, üç anonymous stdio pipe çifti(6 uç), dönen bir process ve bir thread handle: normal set en çok9; exact ownership/close tablosu future source'ta |
| Inheritance | Job ve parent pipe uçları noninheritable; HANDLE_LIST yalnız exact3 child stdio ucunu taşır; Job listede/inherited değildir; hidden duplicate yok |
| Environment | CreateProcessW lpEnvironment=NULL; genuine current normal-user inheritance; shell/logon/token override yok |
| Host compiler/assembly | Yalnız mevcut PowerShell built-in Add-Type/host compiler ile tam görünür typed interop ve in-memory host assembly load; yeni SDK/compiler/project/restore/package/module install/download yok |
| Readonly kaynak | Önceden hazırlanıp tam incelenmiş/pinlenmiş source07, host-interop ve Python supervisor full-source document'leri; runtime source input olarak okunur, yeni helper/script/log yazılmaz |
| Disk | Edinimde yalnız A2'nin mevcut onaylı yolları; Add-Type dahil incidental temp/cache/output yasağı ayrıca kanıtlanmalı; bu öneri bilinmeyen scratch yolu açmaz |

Host source compilation/assembly load gerçek yeni izin farkıdır; “hiç compilation yok” diye saklanmaz. SDK/harness/ürün projesi veya edinilecek SDK binary'si kullanılmadığından SDK build/native/CLR subject ölçümü değildir. Bununla birlikte mevcut owner02'den türetilmez; yeni kararın açık parçasıdır.

**Compiler IO sınırı:** Actual7.6.9 Add-Type implementation/reference/cache davranışı ve no-external-compiler/no-incidental-write kanıtı olmadan compilation çağrısı yapılmaz. Default in-memory metni yeterli değildir. Gerekli disposable host-compile scratch henüz kanıtlanmadığı için izin istenmiyor; A2 dışı veya A2 içinde yeni temp/cache yolları otomatik eklenmez. Kanıt sağlanamazsa STOP/TBD sürer ve somut ihtiyaç ayrı değerlendirilir.

Rootun işaret ettiği Reflection.Emit/DefinePInvokeMethod, C# compiler gerektirmeyen in-memory typed interop adayı olabilir. Ancak mevcut belgeler exact availability, type/signature/marshalling ve no-incidental-IO davranışını kanıtlamıyor. Bu tur kod/probe yapılmadı; bu ihtimal ikinci öneri veya sessiz backend değişikliği olarak benimsenmedi. Dar kaynak önerisi kullanıcıya gitmeden önce Root/bağımsız inceleme bu TBD'yi çözebilir; seçilen tek Job yönteminin izin farkı gizlenemez.

## Exact yeni native API sınırı

Yeni typed host interop P/Invoke DLL'si yalnız mevcut OS kernel32.dll olur. Keyfi DLL/entry-point veya NativeSDK subject yetkisi değildir. Win64 layout/size/calling convention future exact kaynakla bağlanmalıdır.

| API | Yalnız izinli amaç |
|---|---|
| CreateJobObjectW | lpName=NULL/default security ile tek private Job; existing Job açmamak |
| SetInformationJobObject | Yalnız ExtendedLimitInformation/KILL_ON_JOB_CLOSE; breakaway/UI/security/CPU policy eklememek |
| GetHandleInformation / SetHandleInformation | Own Job/pipe inheritance doğrulama/kurma |
| CreatePipe | Yalnız üç stdio anonymous pipe çifti |
| InitializeProcThreadAttributeList / UpdateProcThreadAttribute / DeleteProcThreadAttributeList | Yalnız JOB_LIST(single own Job) ve HANDLE_LIST(exact3 child stdio), typed buffer sizing/cleanup |
| CreateProcessW | Tek pinned Python, EXTENDED_STARTUPINFO_PRESENT + CREATE_NO_WINDOW, STARTF_USESTDHANDLES ve atomik JobList; lpEnvironment=NULL |
| WaitForSingleObject / GetExitCodeProcess | Yalnız CreateProcess'ten dönen own process handle üzerinde finite actual exit |
| QueryInformationJobObject | Yalnız own Job ExtendedLimitInformation/BasicAccountingInformation; KILL flag/ActiveProcesses; PID listesi yok |
| TerminateJobObject | Yalnız private host Job için STOP/deadline termination |
| CloseHandle | Yalnız explicit own-handle setini bir kez bırakmak; final Job release politikası |

Managed Marshal allocation/free, SafeHandle/stream/hash/time/UTF8 işlemleri yalnız bu typed buffer/stdio setini destekler. DuplicateHandle, OpenProcess(PID), OpenJobObject, post-birth AssignProcessToJobObject, Job PID-listesi, CIM/tree enumeration/kill, breakaway, ResumeThread/suspended alternatif, shell installer, LogonUser/CreateProcessAsUser/token mutation bu öneride yoktur. Yeni API ihtiyacı bu listenin otomatik genişlemesi değildir. Mevcut Python own-current-token readonly yorumu blanket privilege iznine dönüşmez.

## Sahiplik protokolü — uygulama kodu değil, proof koşulları

1. Entry'den mevcut960s clock/hard owner deadline başlar; kaynak okuma/compiler/setup da bu cap içindedir. Henüz Python yokken exact source/ref pinleri, no-incidental-write kanıtı ve izinler doğrulanır. Failure STOP; yeni process fallback yoktur.
2. Job ilk Python isteğinden önce yaratılır; KILL_ON_JOB_CLOSE set/query ile, noninheritance explicit olarak doğrulanır. Owner exception/normal exit/hard termination, son owner Job handle release'i üzerinden kernel lifecycle politikasına bağlanır. Python içinden geç Job yaratmak yeterli değildir.
3. Exact3 stdio handle inheritance tablosu ve JOB_LIST/HANDLE_LIST attribute buffer'ları ilk CreateProcessW'den önce hazırdır. Python atomik association olmadan runnable olarak doğmaz. Nested denial/unsupported OS/attribute/layout/pin farkı STOP; no breakaway/post-assign/retry.
4. Pending/late Start sorumluluğu yalnız sonra dönecek process handle'a bırakılmaz. **Kritik TBD:** pending CreateProcess ile final Job-close yarışı ve SafeHandle/marshalling lifetime primary semantik + exact source ile açıklanmalı; hidden duplicate/inherited Job handle policy'yi geciktirmemelidir. Bu yarış burada ölçülmüş veya kanıtlanmış değildir. Yeni permission bunu waiver ile kapatmaz.
5. Dönen own process/thread handles ve pipe uçları sahiplik tablosuyla tutulur/kapanır. Current-token baseline, genuine env, canonical proxy, tek DNS preflight ve literal-only checker korunur. DNS failure owner02 slotunu tüketir/A2 yoktur. Ayrı host yöntem ölçümü gerekirse exact kaynak/resource/bütçe/gates/Root phase GO gerekir; bu belge test/probe veya ekstra SDK/DNS/A2 denemesi vermez.
6. Normal completion actual process exit, iki EOF, stdin close, raw/hash/cap, payload SystemExit/proof ve A1/source119 post-preservation ister. STOP yolu aynı Job'da TerminateJobObject kullanır. Örnek rezerv T+950 stop, T+955 final handle release, en geçT+960 gözlem/report sınırıdır; gerçek kaynak eşitsizlikleri göstermeli,900/960 artırmamalıdır.
7. Owner normal/abnormal çıkışında final Job release kernel politikasını taşır; guard ancak resource sorumluluğu bitince disarm olur. ActiveProcesses=0 örneği pending creation yokluğunu veya process exit/pipe EOF'yi tek başına kanıtlamaz. Kernel ownership eylemi ve actual observation ayrı kaydedilir; eksik physical-close/EOF/raw UNKNOWN_STOP'tur, kapanış uydurulmaz.

Bu, source13'ün normal exit'te guard'ı Dispose edip olası process'i bırakmasına yeni kernel boundary adayıdır. Exact native association/last-handle proof yoksa aynı engel yeni adla kapatılmış sayılmaz; edinim HOLD kalır. Task/Process Dispose'unun kill olduğu ileri sürülmez. Bütün OS arızalarına mutlak garanti verilmez.

## Fizibilite kapıları — insan onayıyla otomatik kapanmaz

- **Atomic birth/close:** Actual OS/API/ABI/nested tool Job uyumu, normal-user hakları, pending native call/final-close/SafeHandle/attribute lifetime kanıtı. Unknown/denied → STOP; ancestor tool Job'ına dokunma yok.
- **Compilation ve IO:** Actual Add-Type/compiler/ref/pin/no-incidental-IO kanıtı. Yoksa compiler çağrısı yok; scratch izni bu öneride yoktur. Reflection.Emit olasılığı henüz kanıtlanmış seçim değildir.
- **Full source/25k:** Future full interop/supervisor document'leri edinimden önce frozen/pinned ve bütün independent/automatic reviewer'lara açık olmalı. Actual literal command wrapper dahil<25000UTF16 ölçülür. Readonly source-input şekli açık incelenir; hash-only gizleme/encoding/splitting veya actual tool rejection workaround'u yok. Güvenlik aracı full içerikle kabul etmiyorsa STOP.
- **IO ve actual close:** Own handles/pipes, bounded read/write/export/deadline ve tüm pending/kill/wait/owner-exit dalları full kaynakta gösterilmeli. Normal-user harmless host ölçümü gerekirse exact ayrı plan/gate/Root GO bekler; belirsiz probe/observer/native subject yetkisi verilmez.
- **Sıra:** Yeni owner method kararı → authority/plan/WP02 method revizyonu, eski prompt HOLD/supersede → exact kaynak → iki bağımsız tam review → normal gate/DoR → current ordinary-user baseline → immutable GO/full-source pins → actual tool acceptance → yalnız kalan tek acquisition slotu. Bugün yeni yöntem için gerçekleşmiş sayılmaz.

Future kod/hash/API başarı değerleri uydurulmadı. Normal-user baseline örneklemi future chosen context'i otomatik kanıtlamaz. Bu yeni MOD/pack talebi değildir; Blueprint discovery yapılmadı. Belgeler future plan türüdür; Rootun exact isteğiyle yalnız E altında iki hazırlık dosyası yazılır, repo/queue/onay/WP satırı değişmez.

## Değişmeyen edinim ve kanıt sınırları

A2=V/sdk-repair-8.0.428-02; slot kullanılmadı. A1 iki raporuyla, A2 yokluk durumu, W/e00/B/SRC/OldSDK/R/tarih korunur. Official metadata/checksum/binary üç URL ve SHA512 cce1dc5cfb2c5b73ddd9d3658f6009deb85be3a58dbec44a6dfe3910bb32b044ad2fc6bb28c77aded70c73270a204d207fe790dcb82ffca6c7b42c1335b51c21 aynıdır. Metadata/checksum60s, binary300s, ZIP preflight180s, extraction+closure300s, report60s, checker900/operation840 reserve/outer960; metadata2MiB/checksum128KiB/ZIP512MiB/tree2GiB/entry50000/single256MiB/report16MiB/free4GiB, raw/wire16MiB ve poll/control<=45s korunur. Kernel/compilation/setup outer960 içindedir; ek süre istenmez.

Source07 yalnız izinli A2/GO/honest diagnostic literal farklarıyla aynı kalır. Selector O1 tanı borcu açık; ret fail-closed, reporting logic eklenmez. HIGH02 O2 tarihsel e00 READY/provenance prompt düzeltmesi Root paketleme işidir. Host Job containment F2/V birth, SDK-CLR/native harness veya AC45 proof değildir. SDK --version/build/restore/compiler/assembly/native subject/Job test/IPC/test/runtime/measurement izni hâlâ yoktur; yeni Job yalnız file-acquisition host lifecycle'ıdır.

## Tek insan karar metni ve açık owner kararı

Önerilen kısa söz: **yalnız-host-Job-sahipliği**.

“Mevcut kullanılmamış ikinci-tek-deneme SDK02 slotuna ek edinim hakkı vermeden, yalnız file-acquisition host Python'ının sahipliği için bu önerideki tek private unnamed/noninheritable KILL_ON_JOB_CLOSE Job ve PROC_THREAD_ATTRIBUTE_JOB_LIST/HANDLE_LIST ile atomik doğum association'ı kapsam farkını onaylıyorum. Yalnız listelenen own-handle native API setiyle mevcut PowerShell built-in hostunda tam görünür typed interop'un sınırlı in-memory compilation/assembly load'una koşullu izin veriyorum; SDK/project/harness compiler, yeni araç, privilege, existing process/PID-tree-namespace taraması veya global değişim yoktur. Yazılar yalnız mevcut A2 izinli yollarıdır; incidental temp/cache/output olmadığı gösterilmeden compilation veya edinim yapılmaz. Atomic pending-start/last-close, nested compatibility, full readable kaynak/25k/cap/deadline/IO kanıtları, yeni independent review/normal gate/exact Root GO ve actual tool acceptance olmadan hiçbir Job/API/interop/edinim yürütümü başlamaz.900/960 ve tüm eski limitler/no retry korunur; belirsizlik STOP'tur. Bu izin SDK/runtime/F2/V/AC45 kabulü veya waiver değildir.”

Evet yalnız bu tek dar host Job/native-interop/managed compilation farkını ve kapılı sonraki hazırlığı yetkilendirir. Teknik TBD, Source13 olumsuz verdict, actual Job/ABI/close kanıtı veya execution GO kapanmaz; ekstra SDK denemesi verilmez. Hayır: no-Job sınırı ve yöntem HOLD sürer, Source14/Job/compiler/edinim başlamaz; kullanılmamış owner02 slotu korunur. Sahip bu yeni kararı henüz vermedi. Açık insan kararı bu birleşik dar farktır; blanket code/GO/hata muafiyeti değildir.

Bu tur yalnız okuma/hash ve iki belge yazımıdır. Source14/Job/interop kodu, Add-Type/compiler/assembly load, native API creation/test, process launch, DNS/HTTP/web, identity, A2/GO/gate/Git mutation veya yeni ajan/reviewer iletişimi yapılmadı.
