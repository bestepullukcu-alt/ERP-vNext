# Özel Job containment — kaynak hazırlığı kapsamı03
2026-12-02; inherited model/efor, fiilî bilinmiyor.01/02 korunur. **Source-only kapsam önerisi; kod/compile/probe/ölçüm GO yok.**

## Tek aday ve sınırı
02 dış PWSh O/private ACK sürer. O tek unnamed/non-inheritable J handle'ının tek owner'ıdır; duplicate/export yok. Yalnız KILL_ON_JOB_CLOSE; breakaway/UI/resource limit yok. J'ye yalnız PRIMARYdriver D atanır; O/root/global/parent job değişmez.
[CreateJobObjectW](https://learn.microsoft.com/en-us/windows/win32/api/jobapi2/nf-jobapi2-createjobobjectw) NULL name/attributes ile unnamed/noninherit all-access handle verir; yalnız J assign/set/query/terminate/close, elevation yok.

## Bootstrap sırası ve atomiklik
O managed Process.Start D receiver/SafeHandle'ını primary-borrow olarak tutar. Full-CIM/native/live-parent kabulü, J flags set/readback, retained D assignment ve exact-J membership doğrulanmadan BOOTSTRAP GO yok. Hata/early-exit/nested incompatibility: GO yok; creator D ile bounded STOP/failure, GREEN yok.
[Assign](https://learn.microsoft.com/en-us/windows/win32/api/jobapi2/nf-jobapi2-assignprocesstojobobject): job ASSIGN_PROCESS, process SET_QUOTA+TERMINATE; IsProcessInJob: job QUERY, process QUERY_INFORMATION/LIMITED. Aynı session/geçerli nested hierarchy gerekir; UI/parent-job hatasında “düzeltme” yok.
Bootstrap yalnız audited V/H launch'ını erteler. D ön-GO yalnız BCL bootstrap çalıştırır; own TLadapter/SDK yükü/static initialization GO sonrası deferred olur. Source/dependency load-order ve exact runtimeconfig/deps/dependency hash bağı incelenir. Önceden configured startup code V/H'yi erken yaratabiliyorsa resource-precondition STOP; global env/hook ayarı değiştirilmez.
Process.Start→assign aralığı kernel-atomik değildir: D/CLR/helper'lar başlamış olabilir; JobList varsayılmaz. Eski passive_limit/observed gaps korunur. Kernel-birth zorunluysa native CreateProcess/primary adapter E1 gerçek engelidir; seçilmedi.

## Emergency farkı
Atanmış D'nin CreateProcess çocukları J'yi miras alır. [Job Objects](https://learn.microsoft.com/en-us/windows/win32/procthread/job-objects) WMI istisnası/nested sınırını açıklar. Audited yol shell/WMI/broker/breakaway kullanmaz; escape/membership hatası STOP. Completion PID/full-identity veya job-empty→PASS yok.
D pre-ACK crash/hang: O yalnız J için TerminateJobObject(J,98); O ölürse son handle close J/alt-job üyelerini sonlandırır. Job TERMINATE hakkı gerekir. Ancestor job topluca hedeflenmez; yanlış J assignment ret sebebidir.
Kernel-owned emergency eski by-tree/PID-kill yasağından **yeni dar yetkidir**. Normal Stop-Owned full-CIM/native/retained receiver olarak sürer. Emergency ilk hata+invalid98; O crash raw exit'i aynen korunup infra sınıflanır. Terminate/job-empty cleanup PASS değildir: final process/listener/root/fixture/stream/disposal gerekir; unresolved başarı olmaz.

## Tek onaylanabilir hazırlık sınırı
Owner3af4cf4d… @11bbb833…, pack rev23/AC-45 ve S-117 kapsamında üç maddi fark birlikte sunulur: (1) CLI14argv yerine gerçek TLdriver argv/cwd/env ve genuine VSTest-result→driver OS-exit1/0 bağı; (2)02 private bootstrap/acceptance ACK, thread/watchdog rolleri; (3) yalnız özel J emergency containment ve observer'da yeni job P/Invoke/library-load yüzeyi.
Önerilen V/vt-launcher-source-preparation-03/ beklenen adlar: Driver.csproj/Driver.cs, deferred TLAdapter.csproj/TLAdapter.cs, JobInterop.csproj/JobInterop.cs, observe-case.ps1, run-matrix.py, source manifest. O4 asılları değişmez. Bridge yalnız CreateJobObject/Set+QueryInformation/Assign/IsProcessInJob/TerminateJobObject/CloseHandle; PRIMARY halen .NET Process, native receiver adapter yok. Ürün/test/harness/SDK/CI/ledger/global ACL/port/tenant/veri değişmez.
Hazırlık sekiz tüketici mapping'i, bootstrap load-order, tek-owner/close ve actual driver/event/TRX/classifier1/0 zincirini exact source/manifest ile karşılaştırılabilir yapar. Ayrı yetkili bounded kanıt assignment-failure, D pre-ACK crash/O loss/late ACK/early H exit ve16 stage'i ölçebilir; bugün çalışma/bütçe genişlemesi yok, başarı vaadi yok.
Normal registered prompt/full source review/Root kaynak GO olmadan kod yok; library ABI/marshalling/local nested-job/rights/original-deadline cleanup ayrı runtime Root kapısıdır. Yerel OS/API/SDK/probe ölçülmedi. Üyelik/crash cleanup kanıtlanamazsa **uygulamaya geçilemez**; onay teknik engeli çözmez.
AC-45 sekiz mutant/16 stage, actual exit/assertion/TRX, exact RAW restore, full kimlik/isolation/deadline/fixture zayıflatılmaz. CLI sınıf adı tek başına pack revizyonu gerektirmez; kanıtsız job-empty/derived exit kabulü veya kimlik/cleanup azaltılması acceptance değişimidir: açık pack revizyon/onayı gerekir. Runtime output/worktree/R5/revision/PR/main/ops yok.
