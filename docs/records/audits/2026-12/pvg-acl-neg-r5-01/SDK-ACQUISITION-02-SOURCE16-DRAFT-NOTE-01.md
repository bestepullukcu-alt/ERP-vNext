# Source16 — REVIEWABLE DRAFT / NOT FREEZE READY

2026-12-04 Asia/Baku. WP-0230-DL12-SDK-ACQUIRE-02 / MOD-0230 DL12. Yazar /root/sdk02_pending_ownership_solution_01; requested Codex HIGH/inherited, actual model/effort unknown/unmeasured. Owner04 ve method04 tam okundu. Bu kaynak hazırlığıdır; kaynak UYGUN, freeze, GO veya runtime sonucu değildir.

## Somut kaynak

Altı dosya yalnız SOURCE16-DRAFT-01/ altındadır. E kökündeki nihai VT-R5-…-16 isimleri yaratılmadı. HOST-INTEROP16 typed C#; START16 PS caller; SUPERVISOR16 görünür path0/bootstrap+same-process supervisor; PAYLOAD16 Source07'nin literal-derived tam review kopyası; PREPARATION16 pin/AST/API/lifetime/terminal karar kaydıdır. Kaynaklar gizli helper değildir; runtime yalnız önceden var olan tam görünür belgeleri byte/hash ile okur.

Owner04:4011B/107337253932f045b51b1a62ee00349c391b022dc146f0b706e38d00221d4dd2; method04:3388B/41dab6311c5961b4f37f375472e9fe95f28d89c4dcdd0736fc88634a2253cdab. GO ordinal02/attempt2 kalır. Owner02, PLANNED02, Source07, A1 iki rapor, approved plan02/ek ve original119 preservation zinciri korunur. Native/SDK/source07/selector/guard/interop yürütülmedi; C# derlenmedi. Python AST ve PS syntax parse dışında prepared source çalıştırılmadı.

## Kodlanan protokol ve olgu sınırı

- Yedi DllImport,18 CPython ve9 CRT dynamic export tam onaylı listededir. CreateProcess/Job/attach/process-tree/breakaway/process duplicate veya yeni terminal API yoktur. PyStatus32/Cdecl/by-value ve stable unmanaged config field+280/+344 adresleri kodlandı. Exact yeni primary preinit argc'nin de Py_ssize_t olduğunu gösterdi; delegate artık IntPtr argc kullanır. Config448/PreConfig44 ve build koşulları statik koşullu kalır; installed ABI ölçülmedi.
- Owner ctor yalnız Process nesnesiyle yetinmez, self.SafeHandle'ı retained tutar; managed process handle explicit IO8 hesabından ayrıdır. Prefix CTS guard compiler/source-ref aşamasını örter. C# compile sonrası native girişten önce QPC hard-guard Thread başlar; prefix callback registration senkron Dispose edilir. Yeni guard Kill'den önce aynı Stopwatch elapsed>=960000 sınar. TimerQueue clock/QPC aynı varsayılmaz. Native OS/scheduling failure için mutlak realtime garanti yoktur.
- Already-loaded Utility assembly içinden CmdletInfo(name,Type) kurulur; module0 tek başına STOP nedeni değildir. Import-Module/Assembly.Load/name-discovery fallback yoktur. Gerçek privileged-context metadata assembly=true der; bunu default sandbox assembly=false ile karıştırmadık. Current PSHOME v26-1203 host/ref pinleri henüz Root'un yeni chosen-context envanteriyle kapanmadı; eski v26-1201 pinleri kullanılmaz.
- C# tek dedicated OS thread'de init→StringFlags→new-ref cleanup→FinalizeEx yapar; controller/reader/guard Python C API çağırmaz. DLL unload/reinit yoktur. PyStatus error/exit veya StringFlags NULL STOP'tur; error print/exit helper yoktur. Source07 fresh globals'ta yürütülür. Runtime DLL/config/argv/source/delegate kaynakları pending işte OS ölümüne kadar retained kalır.
- configure_c_stdio=0/install_signal_handlers=0, genuine argv parse/orig_argv ve UTF8/-B kontrolü vardır. Path0 ilk supervisor importundan önce actual safe_path/isolated false ise tam bir empty prepend'dir; önce/sonra listesi receipt'tedir. Native owner PID ve GetModuleFileNameW(NULL) actual image ayrıca bağlanır; logical sys.executable Python EXE çalıştırıldığı iddiası değildir. fd0 yalnız occupied metadata kontrolü için _get_osfhandle ile görülür; caller fd0'ı read/write/dup/close/setmode/redirect etmez. CPython init_sys_streams yine fd0/io.open(closefd=False)/isatty yoluna girer; bütün stdin etkileri kapandı denmez.
- Pre-init context manifesti selected environment değerlerinin private hash/length'ini ve file/absence/directory-name durumlarını init'ten önce karşılaştırır; environment temizlenmez. Coverage, registry/user-site/customization/._pth/pyvenv ve genuine context güvenliği statik proof'a bağlıdır ve bugün açık kalır. Opaque adoption alanları bu eksik gövdeleri kendiliğinden kanıtlamaz.
- CRT aynı app-mode olmalı; fflush(NULL) yalnız no-other-output/writer/quiescence kanıtından sonra çağrılabilir. Her başarılı pipe/save/dup2 handle yaşamında clear-inherit+query, invalid sentinel ret ve borrowed handle'da CloseHandle yasağı kodlandı. Reader read fd'si tek reader sahibine transfer olur. Peak explicit IO8/steady6, restored fd1/fd2 ve saved exporter/reader kapanışları ayrı state'tedir. Internal CRT/_io/BCL temporary handle hesabı tam kanıt değildir.
- Finalize0→quiescent flush→current-fd restore/noninherit/mode/Win32 STD→iki gerçek _read0 EOF ve reader Thread.Join(0)→saved stderr close0→wire sırası uygulanır. Borrowed handle eski numeric değerle restore edilmez. Managed Console yalnız geçişten önce flush edilir; native aşamadan sonra kullanılmaz. Raw combined16MiB, strictUTF8, observed/retained/hash/EOF ayrıdır; _write short writes döngüsü gerçek byte sayısını ilerletir.

Legacy payload'ın SDK_or_assembly_executed/compile_runtime_test_native_Job_IPC_GO false alanları değiştirilmedi; bunlar SDK subject/test/native harness kapısıdır. İzinli host Add-Type/installed CPython yüklemesiyle bütün native/assembly işlemler hiç olmadı iddiası üretilemez. Yeni wrapper host rolünü ve kaynak sınırını ayrı taşır; gerçek yürütüm bu hazırlıkta0'dır.

## HIGH-F3: wire'dan sonraki close ve terminal

| Faz | Wire'ın gerçekten söyleyebildiği | Dış karar |
|---|---|---|
| finalize/restore/readers/saved stderr close başarısız | Olumlu wire yok | STOP/UNKNOWN_STOP; early failure Kill olabilir |
| candidate wire oluştu | İç raw/hash/two EOF, finalize0, current restore ve saved stderr close gözlendi; saved stdout close ve Kill henüz gözlenmedi | FILE_CANDIDATE_AWAITS_EXTERNAL_TERMINAL |
| ASCII length+SHA frame tam yazıldı; saved stdout close0 ve elapsed<958000 | Eski wire değiştirilmez | Yalnız bu branch erken normal self.Kill'a ulaşır |
| Frame başladıktan sonraki short write/close/cutoff/Kill exception | Eski wire'a başarı eklenmez; exportStarted erken failure Kill'ı engeller | QPC>=960000 hard guard beklenir |
| Tool output:string tam frame, actual known exit bits0xffffffff ve externally observed monotonic üst sınır<=959s | Source kontrol akışı ancak clock/tool binding de kanıtlıysa postexport close0 için terminal candidate argümanı verir | Actual dış kod korunur; bu hazırlıkta pozitif adoption yoktur |

Frame, aynı _write ve resmi tool output:string üzerinde ASCII JSON body length/SHA/başlangıç-son eşliğidir; yeni transport/API/helper değildir. Eksik/truncated/ek-output/yanlış hash frame reddedilir. Internal CPython stdout/stderr raw byte/hash ve gerçek _read0 EOF ölçüleri ile provider outer channel gözlemi farklıdır.

Resmi exec şeması ayrık outer stdout/stderr raw byte/hash, fdEOF veya precise terminal timestamp sağlamaz. PREPARATION'daki okunur external classifier yalnız mevcut output/exit_code/session_id ve Root'un gerçekten ölçülmüş monotonic lower/upper bounds girişlerini kullanır. Frame/inner capture/exit/time tutsa da gerekli external raw/EOF/clock-provider bağı henüz türetilemediği için UNKNOWN_STOP döndürür. Eksik alan uydurmaz; terminal_requested,0'a çevrilmiş nonzero code veya adoption bool ile PASS üretmez. Bu açık contract owner04 altında gevşetilmedi.

## Kapanmayan beş zorunlu grup

1. Exact installed build koşulları/binary-source/managed aggregate ABI ve header/layout uygulaması; C# compilation/native ABI ölçülmedi.18/9 export presence alt maddesi yeni statik witness'ta vardır; bundan runtime binding çıkmaz.
2. Pre-init registry/user-site/customization/getpath helper/_io/signal/DllMain/delay/dynamic dependency/no-child/no-app-IO closure. Aynı source init'ten önce unsafe context'e girmez argümanı eksiksiz değildir.
3. Same CRT/no-other-output/queued AnalysisCache/quiescent writer ve internal cap8. fflush() varlığı pending FILE/cache state yokluğunu kanıtlamaz.
4. Fresh host/ref/default compiler schema binding ve seçili loader/cache closure. Sonradan kanıt ajanı02 yeni official context metadata'sını (167 ref, loaded Utility assembly, selected env/registry/path fotoğrafı) ve MiscOps CommandInfo edge gövdesini sağladı. Bunlar somut ilerlemedir; bu draft caller'ın gelecekteki host/context manifest schema'larıyla otomatik eşlendiği veya bütün discovery/loader/cache closure'ın kapandığı iddia edilmez. Eski ref envanteri yenisinin yerine geçmez.
5. Provider external raw/EOF ve Root monotonic clock/actual terminal binding. Framing yalnız bütünlük alt kanıtıdır; bu required contract kapanmadan exact adoption/GO yoktur.

PREPARATION status DRAFT_NOT_FREEZE_READY ve açık sayı>0'dır; caller bunu Add-Type öncesinde durdurur. Mevcut GO/adoption/ref/context kayıtları yaratılmadı. Bu status'u tek başına değiştirmek kanıtları kapatmaz; kaynak/kanıt ve iki bağımsız exact-source incelemesi yeniden bağlanmalıdır.

## Seçilebilir dar terminal koşulu farkı — öneri, onay değil

Plan02:86'nın exact şartı: “Root bir olumlu **dosya sonucu** benimsemeden önce exact actual tool ham stdout/stderr ve byte/hash/EOF bütünlüğünü; tek tam envelope ve inner receipt'i; kaynak/GO pinlerini; gerçek actual session/process ended durumunu, gerçek dış exitcode'u ve timeout/cancel/interrupt olmadan outer960 içinde terminal gözlemini birlikte sağlamalıdır.”

**Tek karar farkı cümlesi:** Evet, actual tool'un ham ayrı stdout/stderr/EOF gözlemi yerine output:string içindeki tam ASCII frame, inner raw/hash/twoEOF ve dış exit/time bileşimini kabul etmek plan02:86'nın kanıt koşulunu değiştirir; owner04:9,11 bu değişikliği kendiliğinden vermez, bu yüzden yalnız bu dış-observation şartı için yeni dar scope/koşul kararı önerilir.

Mevcut plan02:86 literal dış raw stdout/stderr byte/hash/EOF koşulu korunursa görünen exec provider şemasıyla bu yöntem açılamaz. Tek somut alternatif karar önerisi şudur: yalnız dış-observation şartı, aynı retained _write üzerindeki tam ASCII length/SHA frame bütünlüğü + frame içinde iki gerçek inner pipe raw/hash/_read0 EOF + değiştirilmemiş actual exit_code/session-ended + doğrulanmış Root monotonic lower/upper bound ve exact postexport-close kontrol akışı bileşimi olarak yeniden tanımlansın; ayrık outer fdEOF/raw'ın doğrudan gözlendiği söylenmesin. Bunun dışında API/transport/helper/binary/path veya bütçe farkı önerilmez.

Gerekçe: elde olmayan provider alanını varsaymadan mevcut kanallarda ölçülebilen olgularla daha dar ve açık sonuç sınıflaması kurulabilir. Sınır: bu bileşim fiziksel outer raw fd/EOF ölçümüyle aynı kanıt değildir; clock/tool mapping ve late failure branch'leri ayrıca bağımsız source review ister. Bu koşul farkı owner04 altında kendiliğinden kabul edilmedi, classifier'a olumlu branch olarak konmadı. Root bunu ayrı reviewable koşul kararı olarak ele alır; mevcut koşullar karşılanmış sayılmaz. Karar/kanıt yoksa mevcut sonuç UNKNOWN_STOP'tur.

## Doğrulama ve koruma

PREPARATION gerçek dört operational source hashlerini, Source07 literal3/3/1/1/1/1 ve normalized operational AST eşliğini, API sayımını, PS syntax0/UTF16<25000, authority/source15 before-reference eşliğini, statik witness manifestini ve read limits'i taşır. C# parser/compiler veya ABI/native/runtime/probe/token/DNS/HTTP SDK/edinim/Git/gate çalışmadı. A2/GO/SDK slotu, R/W/product/AGENTS/.antigravity/A1/OldSDK/Source05/compile03/eski E girdileri değiştirilmedi. Source15 F1 ve negatif hükümler geriye dönük kapanmadı; V/F2/AC45/üç ret guardı/0pair/0stage sabittir.

Sıradaki somut iş: Root bu REVIEWABLE DRAFT'ın kodlanan lifetime/terminal state'lerini ve kalan5grup için hangi mevcut kapsam kanıtının gerçekten sağlanabildiğini değerlendirsin; teknik freeze/GO veya actual deneme açmasın. Ek API/path/binary/transport yetkisi bu taslaktan çıkmaz.
