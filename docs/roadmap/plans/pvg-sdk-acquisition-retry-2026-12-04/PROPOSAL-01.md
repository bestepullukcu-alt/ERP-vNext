# VT-R5 SDK — ikinci-tek-deneme kapsam önerisi 01

2026-12-04 Asia/Baku. Yazar: /root/sdk_pinned_document_transport_author_01. Requested model/effort inherited; actual unknown/unmeasured. Durum: yalnız somut sahip kapsam kararı önerisi; onay, uygulama kodu veya edinim GO değildir. Root bu iki dosyayı bağımsız incelemeye sunacak; kullanıcı sorusu bundan sonra gelir.

## Okunan kaynaklar ve yetki

R = C:/Users/epenc/.codex/worktrees/pvg-ct-handoff/ERP-vNext-git.
V = C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d.
E = V/verification-raw/pvg-pr460-main-merge-01/GOVERNANCE-REVALIDATION-EXECUTION-01.
A1 = V/sdk-repair-8.0.428-01; önerilen yeni A2 = V/sdk-repair-8.0.428-02; yeni SDK kökü yalnız A2/dotnet.

R/docs/roadmap/plans/pvg-sdk-repair-8.0.428-2026-12-03/PROPOSAL-01.md ve R/docs/records/audits/2026-12/pvg-acl-neg-r5-01/SDK-REPAIR-OWNER-APPROVAL-01.md bu yazarın önceki hazırlığında tam okundu; burada yeniden dosya pinleri ölçüldü. Aynı görev zincirindeki AGENTS çekirdeği/daima kuralları geçerlidir. Bu turda R/.antigravity/rules/docs-organization.md, configuration-safety.md ve status-reporting-and-evidence.md ile R/docs/guides/operations/control-tower-sop.md §19.4 ve control-tower-operating-card.md S-117/§7 ilgili metinleri açıldı. Kaynakların tam boyut/SHA256 değerleri eş proof içindedir.

SOP §19.4: kapsam maddi değişirse STOP → değişikliği sınıflandır → yetki/planı güncelle → supersede veya yeni WP → yeniden dispatch. Ajan kendi kapsamını büyütmez. Kart §7 kapsam değişikliği için açık sahip onayı ister. Önceki öneri ilk STOP/no retry ve exact A1 kaynağına bağlıdır; ilk GO kullanılmıştır. Dolayısıyla ek girişim ve A2 yalnız rutin normal kapı tekrarı değildir: tek ayrı sahip kaynak/ek-deneme kararı gerekir. Bu belge WP, approval satırı, pack revizyonu, kabul muafiyeti veya kuyruğa yazı oluşturmaz; başarısız WP1 yeniden gönderilmez.

Belge gelecekteki işi anlatır; docs-organization beş sorusunda roadmap/plans türündedir. Root isteğiyle şimdilik E altında salt hazırlık girdisi olarak iki dosya yazılır. Depoya kayıt/yerleştirme ve resmi bağımsız inceleme Root'un ayrı işidir; bu yerel hazırlık yayımlanmış kabul kanıtı değildir.

## Ayrı kontrol — ilk actual edinim STOP

E/VT-R5-SDK-ACQUISITION-ACTUAL-01.json ile aynı adlı .stdout/.stderr mevcut gerçek worker-buffer ihracıdır; bu yazar programı yeniden çalıştırmadı. Node hücre girişi 2026-12-04T08:44:08.052Z, actual close 08:44:13.080Z; PID4036; exit98/signal null. Kill girişimi yok, spawn/stdin/stream hatası yok, buffer truncation yok. Stdout294 B/SHA256 dc22276b8fec4c9886ac1350774a5af2dce0f3ef4f5cd52c9adca84322b4ecf6; stderr0 B. Python STOP: URLError: <urlopen error [Errno 11001] getaddrinfo failed>, exception fazı preflight+metadata; rapor fazı post-preservation+report.

Kanıtta yalnız https://builds.dotnet.microsoft.com/dotnet/release-metadata/8.0/releases.json için tek GET girişimi var; başarılı metadata0, checksum0, binary0. İlk DNS hatasının destination mı effective proxy mi olduğu kanıtlanmadı. SDK executable/assembly, ZIP veya çıkarılmış SDK ağacı yok. A1 şu anda yalnız ACQUISITION-RESULT-01.md (262 B, SHA256 d10d041fb98253dfb131093ffbeb19e0e74046d1c3d66e912be046e2d9ad1445) ve ACQUISITION-RESULT-01.proof.json (679569 B, SHA256 311465b4b68bdb9ddd7182f1478a1451d9034ca10bddd56c3c1bd739812bc708) içeriyor. İki dosyanın pinleri ve A1 üst düzey exact iki adı bu turda dosya olarak okundu.

Mevcut proof post_preservation_verified=true ve before/after119 bildiriyor: source9, eski tool9, runtime97 surviving ve84 missing, compile immutable3. Bu yazar proof sayımlarını okudu; 119 kaynağı yeniden hash'lediğini iddia etmez. Root no-retry sınırına uydu; A1 korunur, tüketilmiş GO geri oynatılmaz. A2 bu turdaki salt okunur varlık kontrolünde yoktu; gelecekteki edinimden hemen önce yeniden fail-closed yokluk/canonical/reparse kontrolü gerekir.

## Ayrı kontrol — DNS gözlemi, çıkarım ve ölçülmeyenler

Root'un bu görev mesajında aktardığı gerçek tanı: normal kullanıcı exec_command(require_escalated; admin RunAs değil) bağlamındaki Resolve-DnsName builds.dotnet.microsoft.com için a441.dscd.akamai.net ve149.255.152.177/.178 döndürdü; özgün transcript exact zamanı ölçülmemiş. Root'un Node built-in DNS tanısı aynı ad için 08:53:20.430–08:53:20.451Z aralığında ENOTFOUND verdi, HTTP yapılmadı. Bu iki tanı burada yeniden koşulmadı; yerel ham DNS transcript dosyası bu yazara verilmediği için onlara uydurma dosya pini atanmaz. Kaynakları açıkça Root'un aktardığı araç gözlemleridir.

Çıkarım: ayrı araç bağlamlarındaki fark, Node bağlamına özgü kısıtlı ağ/çözümleme olasılığını destekler. Güncel izin profili network restricted, Node aracında escalation parametresi yok; exec_command resmi require_escalated inceleme yoluna sahiptir. Bu, kesin kök neden veya Microsoft genel DNS kesintisi kanıtı değildir. Proxy seçimi, ilk hatadaki effective failure host, yeni Python supervisor/child DNS davranışı, TLS/HTTP erişimi ve proxy/sertifika davranışı ölçülmedi. Normal kullanıcı yetkisi ve aynı kullanıcı kimliği gelecek actual bağlamda doğrulanmalıdır; require_escalated etiketi admin token ya da sınırsız izin anlamına gelmez.

## Tek kapsam önerisi — yalnız bir ek girişim, yalnız A2

Sahipten istenen tek kararın kısa adı ikinci-tek-deneme: eski A1'i dokunmadan koruyup yalnız yeni A2 altında en çok bir ilave dosya edinim girişimi ve bunun somut araç bağlamı farkını onaylamak. Önceki sürüm, resmi içerik pinleri, güvenlik kontrolleri ve tüm bütçeler aynen korunur. Bu onay ileride ayrıca incelenmemiş supervisor/launcher kodunu veya otomatik güvenlik kapısını peşinen onaylamaz.

Exact üç HTTPS URL:

- Metadata: https://builds.dotnet.microsoft.com/dotnet/release-metadata/8.0/releases.json
- Checksum: https://builds.dotnet.microsoft.com/dotnet/checksums/8.0.34-sha.txt
- Tek binary: https://builds.dotnet.microsoft.com/dotnet/Sdk/8.0.428/dotnet-sdk-8.0.428-win-x64.zip

Tek içerik .NET SDK8.0.428 win-x64 ZIP, runtime/reference pack8.0.34. SHA512 cce1dc5cfb2c5b73ddd9d3658f6009deb85be3a58dbec44a6dfe3910bb32b044ad2fc6bb28c77aded70c73270a204d207fe790dcb82ffca6c7b42c1335b51c21. Alternatif sürüm/vendor/host/URL, redirect, auth talebi, hash veya metadata farkı STOP. Hash/ZIP/CRC/full inventory,181 runtime girdisi,97 eski surviving dosya,9 tool/vendor byte eşliği ve targeted static command-dependency closure koşulları ilk onaylı önerideki gibi zorunludur. Belirsiz required closure STOP; dosya doğrulaması runtime başarısı değildir.

A2 altındaki izinli yollar ilk önerinin A1→A2 taşımasıdır: release-metadata-8.0.json; 8.0.34-sha.txt; dotnet-sdk-8.0.428-win-x64.zip.partial; doğrulama sonrası aynı alandaki exact .zip; dotnet/ altındaki doğrulanmış resmi girdiler; ACQUISITION-RESULT-01.md ve ACQUISITION-RESULT-01.proof.json. A2 önceden yok olmalı; exclusive create, no overwrite, canonical-contained ve no-reparse kontrolleri korunur. Acquisiton sırasında yeni helper/script/temp/log/report yolu açılmaz; mevcut source07 yalnız okunur execution input olur. Gelecekte kaynak hazırlama artefaktları edinim fazı dışında ayrıca hazırlanabilir; bugün hazırlanmaz.

A1 raporları, OldSDK, SRC/source9, W, B, R ve tarihsel kanıtlar değişmez; silme, yeniden kullanma, üstüne yazma, otomatik cleanup veya başka kopyadan DLL birleştirme yok. A2/dotnet ancak tam doğrulanırsa sonraki koşullu path relocation için aday olur; exact source/manifest/guard/matrix farkları ayrı bağımsız inceleme ve Root adoption almadan kullanılmaz. Geçmiş ölçümler yeni kök için sayılmaz.

Bütçeler artmaz: metadata+checksum toplam60s/istek başına30s, binary300s, hash+ZIP preflight180s, extraction+closure300s, rapor60s; Python toplam900s ve supervisor girişinden outer960s. Metadata2MiB, checksum128KiB, binary512MiB, expanded tree2GiB, entry50000, tek entry256MiB, iki rapor toplam16MiB, başlangıçta en az4GiB boş alan. Host stdout+stderr birlikte16MiB; outer süre source okuma/pin/ön kontrol dahil. Her wait/poll/control beklemesi en çok45s. Bütçe aşımında ilk STOP; yeniden deneme veya limit büyütme yok.

## Önerilen yürütme bağlamı ve zorunlu ön koşul

Önerilen araç, mevcut resmi exec_command ve açık sandbox_permissions=require_escalated üzerinden araç güvenlik incelemesidir; aynı OS kullanıcısı, admin RunAs/elevation veya global ayar değişimi yok. Bu, araç/sandbox ağ izni isteğidir; DNS/proxy/sertifika ya da güvenlik politikasını dolanma değildir. Exact okunabilir yöntem ve kaynak otomatik izin incelemesinden kabul almazsa STOP. require_escalated için yeni actual tool acceptance gerekir; eski Node kabulü taşınmaz.

İlk ön koşul: önerilen actual yürütme bağlamında, exact pinned Python ve aynı genuine inherited environment içinde bir tek salt okunur DNS/getaddrinfo preflight'ı. Destination builds.dotnet.microsoft.com ve varsa gerçekten seçilecek effective proxy host için her biri bir kez çözümleme yapılır; HTTP/HEAD/GET yok. Proxy parolası/credential içeren URL, raw environment veya proxy secret dump edilmez; yalnız gerekli gizlisiz host/sonuç kaydı tutulur. Effective proxy seçimi/bypass davranışı gelecekte exact launcher incelemesinde bağlanmalı; belirlenemiyorsa varsayım yerine STOP/TBD Root'a gider. Başarılı preflight TLS/HTTP başarısını veya downloader eşdeğerliğini kanıtlamaz. Bu preflight başarısızsa A2 yaratılmaz, edinim başlamaz ve bu ikinci-tek-deneme slotu STOP ile tüketilmiş sayılır; otomatik loop/ikinci preflight/deneme yok. Başka STOP da yeni sahip kararını gerektirir.

DNS sistemi, proxy, sertifika/trust store, PATH/env/registry, ACL, güvenlik kuralları veya privilege değiştirilmez. Çözülen IP'yi URL yerine zorla kullanma, hosts değişimi, proxy/DNS/cert workaround, encoded/split code ile inceleme sınırını aşma yok. Desteklenmeyen araç ağı erişimine başka yoldan geçilmez.

İleride hazırlanacak exact launcher kısa ve okunabilir literal inline mevcut pinned Python stdlib supervisor olacaktır; gerçek exec_command metni25000 Win32 UTF-16 code-unit sınırının altında bağlanacaktır. Supervisor, mevcut tam okunabilir E/VT-R5-SDK-ACQUISITION-COMMAND-DRAFT-07.txt belgesini pinleyerek execution input olarak okur; yeni yardımcı dosya yaratmaz. In-memory fark yalnız onaylanmış A2/NEW kaynak yolu, GO02 referansları ve dürüst host tanı metinleri ile sınırlanır; operasyonel checker mantığı korunur. Supervisor aynı pinned python.exe ['-X','utf8','-B','-'] çocuğunu sahipli Popen handle ile açar, exact UTF8 payload'ı stdin'e verir ve kapatır; cwd V, env argümanı yok/genuine chosen-parent inheritance. PowerShell/Node ortam eşdeğerliği iddia edilmez. Supervisor mevcut Python stdlib dışında dependency/package/installer indirmez.

Supervisor yalnız kendi elde tuttuğu çocuk handle'ına timeout/owned STOP uygular; generic PID/CIM/global kill veya cleanup yok.16MiB birleşik stdout/stderr sınırı, gerçek close/exit/signal/spawn/stdin hataları, ham byte/hash ve actual süreler kaydedilmelidir. Başlatma isteği OS spawn/success sayılmaz; context/tool session kaybı UNKNOWN_STOP, yeniden gönderme veya başarı iddiası yok. Python900s kendi faz sınırı değişmez; outer960s supervisor girişinden işler. Tek supervisor başlangıcı ve aynı session/handle için45s veya daha kısa bekleme kullanılır; program tekrar submit edilmez. Bu bölüm çalıştırılabilir kod değildir; actual launcher/payload/argv/cwd/genuine environment/budget/output bağları henüz hazırlanmadığı için geleceğin kod hash'i burada uydurulmaz.

## Sahip kararı sonrası sıra ve açık kararlar

1. Root bu somut öneriyi bağımsız tam inceletir ve sonra yalnız ikinci-tek-deneme kapsamını sahibine sorar.
2. Sahip evet derse SOP §19.4 uyarınca ayrı önerilen WP-0230-DL12-SDK-ACQUIRE-02 hazırlanır; owner karar kaydı/authority güncellenir. Bu isim henüz açılmış WP değildir; başarısız WP1 yeniden dispatch edilmez.
3. Ayrı implementer exact yeni launcher/supervisor, mevcut source07'nin tüm açık içeriği, izinli in-memory diff/payload, resmi araç izin isteği, genuine env/proxy davranışı ve tüm resource/output pinlerini incelemeye hazırlar. Yeni source/GO/launcher byte hash'leri ancak gerçek dosya/metin oluşunca ölçülür. Tam bağımsız inceleme, yeni normal gate ve ayrı exact Root acquisition-only GO gerekir. Yeni GO02 eski GO01'i tüketmez/yeniden kullanmaz. Full readable kaynak otomatik güvenlik incelemesine de açık olmalı; sadece hash veya gizli saved-source referansı yeterli değildir.
4. Exact require_escalated araç yöntemi actual otomatik güvenlik kabulü alırsa aynı actual bağlamdaki DNS preflight yapılabilir; sonra yalnız bir acquisition girişimi. DNS veya sonraki ilk STOP'ta durulur; A2 oluşmuşsa olduğu gibi korunur. Otomatik retry yok.

Açık Root/inceleme kararları: aynı normal kullanıcı kimliğinin actual bağlanması; araç tarafından fresh network permission acceptance; effective proxy'nin gizlisiz ve doğru seçilmesi; <=25000 Win32 code-unit inline metin ve gerçek960s/capture/handle semantiğinin somut kaynakta gösterilmesi; exact source/path/GO02/payload/record pinleri ve yeni normal gate. Bunlar garanti edilemiyorsa yürütme STOP/TBD kalır; geniş waiver istenmez. Sahip yalnız ek kaynak/deneme kapsamını onaylar, bu teknik açıkları onayla kapanmış saymayız.

Source9'un üç runtime ret guard'ı, V proof OPEN, F2 OPEN ve AC-45 açık kalır. --version dahil SDK binary/assembly çalıştırma, restore/build/compiler/native/Job/IPC/test/runtime/measurement izni yok; DL12/WindowsR1/kabul/actual TRX/fixture/sekiz mutant16-stage koşulları değişmez. Git/push/PR/merge, ürün/harness/guard/classifier veya .antigravity değişikliği yok.

## Tek önerilen insan karar metni ve evet/hayır etkisi

“İkinci-tek-deneme kapsamını onaylıyorum: ilk STOP/A1 ve eski kaynak/kanıtları koruyarak, bu önerideki aynı exact resmi SDK8.0.428 win-x64 URL/SHA512 ve değişmeyen900/960s/byte/disk/closure sınırlarıyla yalnız V/sdk-repair-8.0.428-02 altında bir ek edinim girişimine izin veriyorum. Yalnız mevcut resmi exec_command aracının require_escalated güvenlik incelemesiyle aynı normal kullanıcı bağlamı ve değişmeyen genuine environment önerisini kapsam farkı olarak kabul ediyorum; admin/global ayar veya güvenlik dolanması yok. Aynı actual bağlamdaki tek DNS preflight ve sonraki ilk STOP bu ek deneme hakkını tüketir; otomatik tekrar yok. Tam somut source/launcher/payload incelemesi, yeni normal gate, ayrı Root phase GO ve actual tool güvenlik kabulü olmadan hiçbir edinim başlamaz. Koşullu sonraki verified SDK path relocation yalnız ayrıca incelenmiş fark/Root adoption ile mümkündür; SDK/build/native/test/runtime/ölçüm veya kabul muafiyeti vermiyorum.”

Evet: yalnız bu ek kaynak/tek-deneme kapsamı ve yukarıdaki kapılı hazırlık sırası yetkilendirilir; kendiliğinden GO/launch olmaz. Hayır: ikinci deneme/WP2/GO02/A2 hazırlığı veya edinimi başlatılmaz; ilk STOP kanıtı ve A1 korunur, Root yeni kapsam kararı bekler. Bu belgede henüz insan kararı alınmış değildir.

## Kısmi inceleme ve bu tur yapılmayanlar

Yeni modül/pack talebi olmadığı için Blueprint/MOD keşfi yapılmadı. Actual readonly DNS transcriptleri burada dosya olarak yok; Root kaynaklı olgular ile yazarın dosya okuması ayrıldı. Yeni execution context, proxy, ağ, TLS/HTTP, disk free, resmi ZIP, full file closure ve geleceğin kod hash'leri ölçülmedi. Bu tur yalnız mevcut dosyalar okundu/hash'lendi ve bu iki plan dosyası yazıldı; DNS/network/HTTP, candidate/source/Python supervisor/parser, SDK/native, guard/gate, Git veya A2 yaratımı çalıştırılmadı. Peer mesajı/başka ajan görevlendirmesi yapılmadı.
