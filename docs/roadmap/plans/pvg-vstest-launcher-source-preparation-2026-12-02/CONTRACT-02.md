# VSTest dış observer + bounded ACK — sözleşme taslağı 02
2026-12-02; inherited model/efor, fiilî bilinmiyor. **Statik aday; GO yok.**01 korunur. Düzeltme: child creator≠observer receiver olabilir; süreklilik O'nun ilk ediniminden aranır. Creator-borrow aynılığı yalnız PRIMARY içindir.01'in aynı-heap/private-wrapper engeli fazla güçlüydü.

## Tek seçili parent / owner / exit topolojisi
| Rol | Sahiplik ve kanıt |
|---|---|
| Dış mevcut PWSh observer O | Yeni TLdriver'ı gerçek PRIMARY olarak Process.Start ile yaratır; aynı Process/SafeHandle registry'ye borrow, yalnız launcher tek Dispose. R4 primary sözleşmesi sürer. |
| TLdriver D | Public Wrapper(path,ConsoleParameters), IsDebug=false callback; testhost'u kendi Process.Start receiver'ıyla yaratır/tutar. Creator handle'ı gözlemciye taşınmaz. |
| Wrapper console V | OS parent=D; private framework Process/handle, SDK'nin iç owner'ı. O, full-CIM sonrası kendi birkez GetProcessById receiver'ıyla bu child'ı pinler; private framework receiver'a eşitlik aranmaz. |
| Testhost H | OS parent=D, logical --parentprocessid=V. O aynı snapshot'ta D'nin live retained primary'sini doğrular; logical V bağı ayrıca kaydedilir. D-creator ve O-observer handle'ları ayrı owner/Dispose makbuzlarıdır. |
| Gerçek sonuç | O'nun doğrudan native PRIMARY exit'i D'nin exit'idir. V veya H exit'i onun yerine yazılmaz; V private ExitCode erişimi yeni zorunlu kapı değildir. |

D, H'nin creator handle'ını tutar; PID ACK'ini **O'nun full-CIM/native/live-parent kabul ACK'sine kadar** döndürmez. Native/listener/cleanup/Dispose hep aynı O child receiver/handle ile yapılır. JSON/PID/pipe Process/handle taşımaz.
Yakın17.11.1/17.11.2 sırası callback→PID ACK→channel→StartTestRun; startup/connect/parent-exit erken H çıkışı STOP. Exact baseline af6d91883e4bd2435e368b92a34fee14f404a2d1, exact source/IL eşliği doğrulanmadı.

## Seçili özel IPC ve ACK adımları
O readiness öncesi stage'e özel tek duplex named-pipe server açar: CurrentUserOnly, maxInstances1, Asynchronous; random stage nonce ve exact case/stage/source/build hash bağı. Pipe adı/nonce yalnız child env'sinde. [Windows .NET kaynak92–137](https://raw.githubusercontent.com/dotnet/runtime/v8.0.34/src/libraries/System.IO.Pipes/src/System/IO/Pipes/NamedPipeServerStream.Windows.cs) CurrentUserOnly/ilk instance davranışını gösterir; canlı PWSh/driver uyumu ölçülmedi.
O ana poll thread'i tek query/registry yazarı, pipe pump yalnız mesaj kuyruğu; D'de TL/callback ve deadline watchdog thread'leri. Yeni thread/IPC scope'u, query kapsamı aynı.
1. O hazırken D'yi başlatıp primary full kimliğini creator-borrow ile kabul eder. D/pipe/env bağı yoksa STOP.
2. Callback provisional H için BIRTH(PID,creator start/image,argv/env hash) yollar; kimlik otoritesi değildir. O full genel CIM snapshot'ında H+D/V ve native bracket'i kendi receiver'ıyla doğrular.
3. O tam associationId/full tuple ACK'si yollar. Yanlış stage/nonce, duplicate/out-of-order ACK, partial kimlik, early exit/pipe loss STOP. D atomic BIRTH→ACKED/STOP; yalnız ACKED+alive PID döndürür; geç ACK STOP'u açamaz.
4. ACK connect/read/write/acceptance mevcut5000ms gap/kalan stage payını kullanır; yeni saat yok.300s stage/420s outer, readiness30+10s, cleanup10s, Kill3000ms/streams10000ms gerçek duvar saati; vendor sonsuz wait/retry bütçeyi büyütmez.

## STOP / cleanup sınıfları
| Tetik | Tek seçili yol / gerçek sınır |
|---|---|
| ACK gelmez, pipe bozulur, H erken çıkar | D watchdog ilk STOP'u kilitler; PID başarı dönüşü yok. Yalnız kendi yarattığı ve sürekli tuttuğu H receiver'ıyla creator emergency Kill/3000ms düşünülebilir. **Pre-CIM kill yeni yetkidir**, eski Stop-Owned makbuzu değildir; tüm stage geçersizdir. |
| Tam kabul sonrası STOP | O mevcut current full-CIM+native bracket, deepest-first retained Process.Kill/3000ms ve son yokluk yolunu kullanır. D creator emergency ile O termination aynı anda sahiplik yarışı yapamaz; ACKED sonrası normal kill owner O'dur. |
| D responsive fakat test/runner takılır | O→D STOP; D tek AbortTestRun mesajı ve normal EndSession shutdown. Cancel fallback/retry yok. VSTest private Kill/Dispose baseline SDK iç lifecycle'ıdır; O nativeRegistry ile aynı receiver veya verified-cleanup makbuzu sayılmaz. |
| Callback hiç dönmez / D crash / O kaybı / query hang | Broken pipe/deadline STOP'tur. D hayattaysa watchdog sadece tutulmuş creator H'yi kapatabilir. D ölürken H henüz O tarafından pinlenmemişse yaşayan yetkili receiver kalmayabilir; framework parent-exit davranışı bounded cleanup garantisi değildir. **Açık teknik engel:** original bütçede orphan/final-absence/receipt güvence zinciri henüz kurulmadı; by-name/tree/PID-reopen/privilege yedeği yok. |

D/O kendi receiver'ını tek Dispose eder. Crash'te OS handle kapanması Dispose makbuzu değildir. Provisional/cleanup belirsizliği PASS olmaz; yalnız semantik onay teknik engeli çözmez.

## Sekiz mevcut tüketici / korunacak fark
| O4 grup |02 karşılığı |
|---|---|
|859–877 readiness/primary launch | O aynı kalır, direct primary artık D;14CLI argv değişir. |
|340–376 acquire | D primary creator-borrow; H/V O'nun ayrı child receiver edinimi; H için ACK öncesi kabul. |
|320–325 ve parent validation | O aynı typed Process/SafeHandle/native/full-CIM/live-parent bracket; creator nesnesine eşitlik yok. |
|505–589 listener pins | O entry/receipt/pre-TCP snapshot aynı; IPC ACK tek başına yetmez. |
|811/runner592 exit | Gerçek D exit=outer observer exit; driver-result semantiği aşağıdaki yeni sözleşme. |
|813–832 Stop-Owned | Kabul edilmiş O receiver için aynen; pre-CIM creator emergency ayrı scope/makbuz. |
|937/941–959 coverage+FSW | Unique full H, observed gaps, fixture/Mongo0/late-event/final absence aynen. |
|326–338/963–976 + runner574–591 | O primary borrow/registry single Dispose aynen; D creator ve vendor internal owners ayrı ek roller. |

## Gerçek sonuç ve materyal scope kararı
Actual argv/cwd/env/image: D direct, resolved V ve H testhost.exe/dotnet-exec ayrı. Git21 sanitizer/case delta/std streams bağlanır; absolute runner path resolved dotnet kanıtı değildir.
RunComplete gerçek CLI exit değildir. D exit0/1 yalnız gerçek nonaborted/noncancelled/error-free VSTest tek-test outcome ile aynı runner TRX logger'ının fresh exact stage path'indeki outcome/count/FQN/testId/executionId/storage/source/PE/PDB/checksum/assertion bağının uyuşmasından türetilir: Passed0, Failed1, eksik/çelişik/altyapı98. Expected-stage değeri exit üretmez. Üretim known_failures.py aynı gerçek hash'li TRX'te ayrıca gerçek classifier1/0 verir. **Bu yeni D OS-exit bağını eski dotnet-test CLI-exit şartıyla eşit saymak semantik değişimi gizler.**
Owner3af4cf4d… @11bbb833…, pack rev23/AC-45 ve S-117 çerçevesinde **tek dar onaylanabilir kapsam:** dış O korunarak nondebug TLdriver+özel bounded ACK ölçüm yönteminin; direct argv/sonuç eşleme ve yalnız creator-owned pre-CIM emergency STOP istisnasıyla değerlendirilmesi. Güçsüz kimlik/cleanup PASS istisnası istenmez. Kabul sayısı sekiz mutant/16 fresh-build stage; exact RAW restore/fixture/bütçeler değişmez.
Etki dosyaları external run_matrix-r4-02b.py/observe-case-r4-02b.ps1 ve yeni managed driver project/source; yeni path ayrılmadı. Bugün yalnız E/CONTRACT-DRAFT-02+proof/inceleme yetkili. Kod/build/test/feasibility/measurement, SDK/cache/global/privilege, worktree/Git/ürün-harness-classifier-CI edit yok. Runtime output/R5/pack revision/GO ayrılmadı.
Private-wrapper/same-heap engeli kapanır; argv/result/IPC/emergency scope ve pre-ACK driver-loss cleanup kanıtı açık. Exact local API/own-code+ayrıca yetkili bounded karşıörnekler belirli yolları ölçebilir; tüm vendor kaynağı/insan durağı/kernel-tam garanti önşartı yok. Ali örnekleri garanti değildir; uygulama uygunluğu verilmedi.
