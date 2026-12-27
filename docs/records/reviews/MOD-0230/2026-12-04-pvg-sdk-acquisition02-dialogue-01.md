# Bağımsız DIALOGUE HIGH kaynak incelemesi — SDK edinimi 02

Karar: **UYGUN DEĞİL**. Açık bulgular: **kritik 0 · engelleyici 2 · diğer 1**. Bu sonuç yalnız aşağıdaki exact kaynak sürümü içindir; yürütme, DoR, READY, normal registered gate 0, Root GO, araç güvenlik kabulü, SDK/runtime doğrulaması veya ürün kabulü oluşturmaz.

İnceleyen: /root/sdk02_transport_dialogue_review_01; kaynak yazarı: /root/sdk_pinned_document_transport_author_01; paketleyen: Root. İstenen model/effort inherited; fiilî model/effort unknown/unmeasured. Host tarih bağlamı 2026-12-04 Asia/Baku. İnceleme talebindeki dispatch öncesi CT commit b48ec8fb93958e70f6aff1cbf48b36e10110da9c yalnız talep metadata'sıdır; canlı Git ile doğrulanmadı. POLICY-REVIEW-START bildirimi ilk çalışmadan önce verildi.

## İstek ve paket doğrulaması

İnceleme girdisi yalnız exact S94 istek ve current review ZIP oldu. Ağ, SDK, hazırlanan program, selector, guard, gate, DNS, token/identity veya native subject API çalıştırılmadı. Arşiv çıkarılmadı; host ZIP/file/hash/JSON/XML/AST/metin işlemleri kullanıldı.

| Girdi | Gerçek bayt | SHA256 |
|---|---:|---|
| VT-R5-SDK-ACQUISITION-02-REVIEW-01.zip | 7970437 | a324d3003345882e36cbb4bd2dc666795033cfbf5ca243b6859f8e48a625efe5 |
| PROMPT.md, WP-0230-DL12-SDK-ACQUIRE-02 v2.0 | 41571 | 6ef07eca376250d672f4d1f77d373703ab5bbbf36a85e55add04301efabbebc7 |
| EXTERNAL-ANNEX.zip | 2253620 | 529a263a60b93531770899f760e04e86e2769781cc3230efcdd55718f60c9dc9 |
| source07 belge | 70779 | 10093cb4ba3fb4064844b73242aab624812b6d498b672150d97b6cf64721b62d |
| SUPERVISOR12 | 21592 | e747250ac8c8b37a4959a950795a5878ab8fe9f4fa9188e020bbf9352780c5a4 |
| START12 | 21984 | b999797704e8b6dfcde8e973c01c434039830ca8da07ef5b2fa05895f96f77f6 |
| PAYLOAD12 | 70779 | af4e03d27bc633afa3e5aa259acac60802daba21a1c78630c0f419e57a9319be |

S94 istek SHA256 5b70da1fcccaa13ed6cb0463851e1d813592f2152802477d8ef13093ea23b1c9 ile eşleşti ve tamamı okundu. Dış MANIFEST 77/77; annex MANIFEST 158/158 satırı arşiv gövdelerinden yeniden hash'lendi, uyuşmazlık yok. ZIP okuması CRC kontrolünü de uyguladı. Bunlar iki manifestin satır sayılarıdır; bütün tarihsel iç içe arşivlerin transitif manifest denetimi değildir.

Normative 74 girdinin Git blob kimlikleri, arşivdeki gerçek baytlardan Git blob başlığıyla SHA1 hesaplanarak 74/74 eşleşti. scripts/prompt_gate.py:1172-1173 formülüyle sıralı "path blob" satırları, son LF olmadan yeniden hesaplandı: **4c883bb62798193556983ca09a9701ed1a8df35b65a042c33c02ca948e3aa173**. İlk denenen farklı serileştirme bu canonical formül değildi; sonuç olarak yalnız kaynak kodundaki formülle doğrulanan bu değer kullanıldı.

Owner02 2547B/711771a120100245d4daddb1c7f9b5719c97029336790f90d64f122f4e7c473a; WP02 PLANNED kaydı 1974B/184c301e914e1692f171342c7a82774259351f79c6fc182ec70ff8d28bdf504e; exact retry PROPOSAL01 16261B/883dc46d99012edc16158910dcc79f1f2eb9d9d598162bef54186761c18b5060, annex gövdeleriyle eşleşiyor. Source12 PREPARATION ve SOURCE-NOTE pinleri ile host urllib kaynak pinleri manifest üzerinden eşleşiyor.

## Engelleyici B1 — girişten itibaren 960 saniye korunmuyor

Konum: annex evidence/VT-R5-SDK-ACQUISITION-02-SUPERVISOR-12.py.txt:3-6,30,170-172; aynı START12 içindeki literal gövde. Sözleşme: current-CT/docs/roadmap/plans/pvg-sdk-acquisition-retry-2026-12-04/PROPOSAL-01.md:48,60,69; PROMPT.md:30,342.

ENTRY ağır importlardan önce ölçülüyor; fakat soft/hard Timer thread'leri importlar ve bütün yardımcı tanımlardan sonra kuruluyor. Önceki import/başlangıç bir okumada veya native import yolunda takılırsa 960 saniyede çalışacak watchdog henüz yoktur. START12 PowerShell wrapper'ında da sahibi olduğu Python süreci için bağımsız deadline bulunmuyor. Dolayısıyla süreyi sonradan ENTRY'ye göre hesaplamak sonlu bootstrap'ı hesaba katar; takılmış bootstrap'ı sınırlamaz.

Etkisi: owner'ın sabit outer960 koşulu kaynak tarafından karşılanmıyor. SOURCE-NOTE12:7 aynı sınırı dürüstçe bildiriyor; bu bağımsız incelemenin kaynak üzerinden teyit ettiği açık teknik engeldir. Bir Root metadata yorumu, ölçülmüş başarı veya gate geçişi bu kaynak açığını kapatmaz.

Düzeltme: giriş/bootstrap dahil sahibi olduğu gerçek yürütme yaşam döngüsünü sınırlayan somut launcher/deadline bağı hazırlansın; uygulanabilir en erken watchdog kurulumu da gösterilsin. Yalnız timer satırını erkene almak, ondan önce kalan bootstrap aralığını tek başına çözmez. Yeni helper, Job, generic PID kill, ortam veya izin genişlemesi eklenmeden nasıl sağlandığı yeniden full-source incelemede gösterilmeli; sağlanamıyorsa edinim STOP kalmalı. Düzeltilmiş gerçek komut ve pinler yeni inceleme ister.

## Engelleyici B2 — timeout/kill/spawn hata yolunda gerçek çocuk kapanışı zorunlu değil

Konum: SUPERVISOR12:43-48,170-172,220-224,245-248,269-276. İlgili gerçek stdlib: annex host-python-source/Lib/subprocess.py:1553-1578,1597-1612. Sözleşme: retry PROPOSAL01:48,58,60; PROMPT.md:30,349.

Popen ana thread'de senkron çalışıyor; state['child'] ancak constructor döndükten sonra atanıyor. Stdlib CreateProcess çağrısı ve pipe kapatma yolu gerçek retained handle'ın kaydedilmesinden önce gerçekleşiyor. Constructor duraklaması sırasında soft abort çocuğu henüz göremez; hard timer yalnız supervisor'a os._exit uygular. Bu aralıkta Windows'un başlatmış olabileceği çocuk için kaynakta bağlanmış bir termination/close kanıtı yoktur.

Daha doğrudan hata yolu: child.kill() hatası yalnız state errors'a eklenir; ardından en çok üç saniyelik wait hatası tamamen yutulur. finally, actual_exit_observed false veya pipe EOF'leri false olsa bile kendi JSON'unu çıkarmaya ve supervisor'u os._exit ile sonlandırmaya ilerler. Hard timer da elde tutulan çocuğu kapatmayı garanti eden bir yol değildir. STOP/UNKNOWN_STOP doğru sonuç etiketidir; çalışan çocuğun 960 saniye içinde bitmiş olduğunu kanıtlamaz. Bu, B1'den ayrı olarak watchdog kurulduktan sonraki spawn/kill/teardown açığıdır.

Etkisi: izinli edinimin gerçek çocuk/stdio yaşam döngüsünün bounded olduğu gösterilmemiştir; supervisor kapanışı child kapanışı yerine geçebilir. Burada gerçek bir orphan veya kill hatası ölçülmedi; bulgu kaynakta açıkça izin verilen başarısız kontrol akışı ve eksik kapanış bağı hakkındadır.

Düzeltme: spawn başlamasından gerçek own-handle exit ve stream kapanışına kadar sorumluluğu taşıyan somut, deadline ile bağlı bir sahiplik yolu gösterilsin. Başlatma dönmemesi, retained-handle kill hatası ve wait timeout dalları ayrı bağlansın; kapanış kanıtı eksikken yalnız supervisor'u terk eden yol kaynakta çözülmeli. Generic PID/CIM kill, Job veya yeni ayrı helper eklemek onaysız çözüm değildir. Aynı sabit süre/izin altında çözülemiyorsa STOP ve teknik planın yeniden değerlendirilmesi gerekir.

## Diğer O1 — yeni SDK selector STOP ayrıntısı rapora aktarılmıyor

Konum: annex evidence/VT-R5-SDK-ACQUISITION-02-PAYLOAD-12.py.txt:745,807-808; karşılaştırma için 668-669 ve 789-791.

Yeni SDK üzerinde selected_tasks hesaplanıp unknown_required için require çağrılıyor; selected_tasks bu kontrolden önce proof'a konmuyor. Bu dal STOP olursa rapor yalnız genel "targeted official SDK import/analyzer closure unresolved" hatasını taşır; hesaplanmış eksik expression/path listesi kaybolur. İlk OLD preflight ve sonraki resolved_imports dalları listeyi önce proof'a aldığı için bu tanı farkı gerçektir.

Etkisi: reddetme doğru kalır ve A2 korunur; tam failure raporundan hangi yeni required dependency'nin çözülemediği doğrudan okunamaz. Düzeltme: gizli/raw-env değerlerini kaydetmeden sanitizeli selected_tasks/unknown_required tanısını require öncesi proof'a bağla. Bu bir checker gevşetmesi veya yeniden deneme izni değildir.

## Tam kaynak, taşıma ve izin değerlendirmesi

Supervisor 276 satırı ve payload 829 satırı baştan sona okundu. START'ın gerçek wrapper prefix/suffix'i okundu; supervisor'un tamamının START içinde tam bir kez ve START'ın tamamının promptta tam bir kez bulunduğu bayt/metin karşılaştırmasıyla doğrulandı. PowerShell Language.Parser.ParseInput yalnız parse için kullanıldı: 0 hata, 57 token. Python ast.parse yalnız parse yaptı; supervisor ve payload çalıştırılmadı.

Source07 exact wrapper/body ayrımı doğrulandı: body 70687B, SHA256 4b4925c5b953d7687bf9f1de917ce3f7d00891f63c846c3a47b43bd967365b85. Supervisor'un altı izinli replacement kuralı AST literal verisi olarak okundu; gerçekleşen adetler 3/3/1/1/1/1. Kaynak07 gövdesine yalnız bunlar metin olarak uygulanınca PAYLOAD12'nin tamamı bayt bayt aynı çıktı. Böylece tam kaynak07 operasyonel checker semantiği bu değişiklikler dışında korunmuş; ikinci kopya otoritesi veya yalnız diff incelemesi kullanılmamıştır.

Gerçek START12 metni wrapper dahil **21980 Win32 UTF16 code unit**, 25000'den küçük. Bu tam START kaynak metni ölçümüdür; exec_command servisinin nihai command-line serileştirmesi veya actual platform kabulü ölçülmedi. Metin gizli/encoded/split değil; mevcut source07 belge yürütme girdisidir ve payload gözden geçirme kopyasıdır. Tam source07, derived payload ve supervisor otomatik güvenlik incelemesine görünür tutulmalı. Araç yalnız hash/saved-source referansını görüp tam kaynağı inceleyemiyorsa STOP gerekir; bu inceleme actual tool acceptance yerine geçmez.

Tek Popen, aynı pinned python.exe, -X utf8 -B -, cwd V, shell false, üç PIPE ve env keyword olmaması kaynakta mevcut. PowerShell OutputEncoding UTF8/noBOM yerel olarak değiştirilip finally'de geri alınıyor; bu process environment mutasyonu değildir. Kontrol çocuğunun environment'i taşınmıyor. Python/stdlib ve gerçek OS token bağları burada çalıştırılıp ölçülmedi.

Identity helper yalnız kendi supervisor pseudo-handle'ı veya Popen'ın retained child handle'ı üzerinden TOKEN_QUERY ile token bilgisi okuyor. OpenProcess(PID), privilege ayarlama, RunAs, grant, SDK/native subject API veya güvenlik değişimi yok. SID, AuthenticationId, elevation, enabled-admin ve medium integrity koşulları çocuk stdin'i verilmeden karşılaştırılıyor. Root'un bu dar host kimlik okumasını same-normal-user önkoşulunun uygulanması sayması teknik olarak scope ile uyumludur; bütün native/SDK çalıştırma iznine dönüşmez. Gerçek ordinary-user SID/logon baseline'ı ve receipt henüz yoktur; future GO'ya uydurulamaz. Kullanılan Win32/ctypes ABI bu turda native çağrıyla doğrulanmadı.

## Proxy, DNS, IO ve slot sınırı

SUPERVISOR12:121-156,195-209; gerçek urllib/request.py:762-794,2518-2588,2656-2677,2715-2804 karşılaştırıldı. Environment önceliği, boş env map'te registry fallback, HTTPS seçimi ve proxy_bypass çağrısı değiştirilmeden kullanılıyor. Bypass varsa direct; seçili proxy varsa _parse_proxy/unquote ve host syntax/scheme/credential kontrolleri var. Authenticated proxy, desteklenmeyen scheme, belirsiz host ve farklı gözlenen private örnekler STOP. Empty map stdlib direct kararıdır; registry'nin devre dışı/erişilebilir/atomik kararlı olduğunun kanıtı değildir. Registry KEY_QUERY_VALUE salt okunur; secret/raw proxy/env/registry haritası dışa yazılmıyor.

Üç URL aynı HTTPS destination'ını kullanıyor. Destination ve farklı seçili effective proxy host için birer getaddrinfo; çağrı başına en çok 10s, bütün preflight 45s. Preflight HTTP yapmıyor; başarı TLS/HTTP/SDK başarısı değildir. Parent pre/before-spawn/post private örnek eşliği zamanlı gözlemdir; child her isteğinin atomik selection ölçümü veya aradaki transient registry değişiminin yokluğu değildir. Bu sınırlılık açıkça yazılmış ve direct seçim zorlanmamıştır.

DNS başarısızsa payload verilmez, child/A2 başlatılmaz; A2 child'da daha sonraki pin/static-selector kontrollerinden sonra exclusive oluşturulur. A1 exact iki isim ve iki pin ile supervisor pre/post denetleniyor. Slot tüketimi GO ve dış Root/worker tek-submit sorumluluğudur; kod GO'yu değiştirmediği için anti-replay kalıcı kaydı kendi başına üretmez. Bu dış bağ belirtilmiş; A2 yokluğu yeniden dispatch yetkisi sayılmaz. Kayıp session/context, bilinmeyen kapanış veya actual rejection yeni slot oluşturmaz.

Raw stdout+stderr tek kilit altında toplam 16MiB retained cap; ayrı tam akış byte/hash sayacı; overflow STOP; writer tam UTF8 payload'ı kapatıyor; okuyucular EOF işaretliyor. Ana child wait en çok5s, hata wait en çok3s, bounded yardımcı çağrılar en çok10s veya kalan süre. Final JSON wire 16MiB'ı aşarsa raw kaldırılıp açık incomplete/STOP yazılıyor; tam raw/başarı iddia edilemiyor. Root'un tamamlanan çağrıdan sonraki gerçek metadata/raw kaydı edinim worker'ına ek yol yazma izni değildir. B1/B2 bu olumlu IO kontrollerinin toplam hard960/close kanıtına yükselmesini engelliyor.

## Tam edinim denetleyicisinin değerlendirmesi

PAYLOAD12:1-161,621-829 ve selector 163-619 tam incelendi; selector/candidate/vendor Target çalıştırılmadı.

- Exact üç resmi HTTPS URL, sabit SHA512, no-redirect handler, response URL/status/content-encoding, Content-Length ve streamed-byte sınırları korunuyor. Metadata2MiB, checksum128KiB, tek ZIP512MiB; release8.0.34/date2026-11-10/SDK8.0.428/win-x64 kayıt ve checksum uniqueness kontrolleri kaynakta var. Burada resmi sunucu içeriği ölçülmedi.
- Başlangıç free4GiB; fazlar60/300/180/300 ve final60; child900 ve operasyon840 rezervi var. OldSDK/SRC/B girdileri yazılmıyor; A2 altında yalnız onaylı metadata/checksum/partial/final ZIP/dotnet tree/iki report yolu yazılıyor. İlk STOP alanı koruyor; cleanup/retry/alternate yok.
- ZIP SHA512 diskten yeniden okunuyor. Entry50000, expanded2GiB, tek256MiB, method/flags/version/extra/type ve Windows path/reserved-name/traversal/ADS/casefold/file-directory collision kontrolleri extraction öncesi bütün isimlere uygulanıyor. Exclusive extraction actual byte/CRC, ardından full file SHA256 ve directory inventory eşliği var. Bunlar source kontrolleridir; resmi yeni ZIP hiç edinilmedi.
- Old runtime deps arşiv gövdesinden 181 unique runtime/native asset yeniden sayıldı. Tarihsel tanı84 missing/97 surviving diyor; current host varlığı yeniden ölçülmedi. Planın pinned tool/reference union'ı9 unique yol. Denetleyici 181'in tamamının yeni ZIP'te varlığını,97 surviving ile9 tool pininin exact byte/hash eşliğini, deps/version/.version/runtimeconfig bilgilerini denetliyor. Candidate dosya profili runtime/compiler/official installed SDK ispatı sayılmıyor.
- XML Import/UsingTask, analyzer/config, deps/runtimeTargets ve PE import/version metadata'sını bounded static profil olarak kapsıyor; unknown required STOP. Generated outputs deferred; historical B generated çıktıları reused/evaluated değil. Csc finite attribute/CoreCompile input matrisi, CLI/source/env önceliği, explicit task environment/tool/search/file override kontrolleri ve external ancestor config pre/post hash bağı var. OS inbox adları listeleme, gerçek loader/OS availability kanıtı değildir. Bütün vendor Target/scheduler/provider/loader semantik audit'i bu incelemenin kapsamı değildir.
- Source05 freeze/ZIP pinleri ve9 dosyanın gerçek gövdeleri hash olarak eşleşti. Üç csproj literal net8.0; Source05 Driver.cs:34-43, observe-case.ps1:14-16 ve run-matrix.py:549-552 unconditional ret guard'ları doğrudan okundu. Guard'lar değişmiyor; V/F2 OPEN,0 yeni çift,0 stage, AC45 açık.
- Preservation kaynak9 + old tool9 + runtime-survivor97 + compile immutable3 + runtime deps1 =119 yol mantığını koruyor. Bu119 host dosyanın güncel hash ölçümü yapılmadı. Raporda pre/post eşliği ve missing84 yokluk kontrolü var; timeout raporu preservation false üretebilir ve bu başarı değildir. Raporlar exclusive, toplam16MiB; büyük kanıt STOP özeti oluyor. O1 yeni selector failure ayrıntısı açığını belirtir.

## Yönetişim ve inceleme sınırı

Normative W/e00 74 paket ile current-CT annex ayrı tutuldu. Current-CT CT-QUEUE.tsv:57-59 R5 IN_PROGRESS, WP01 REWORK ve WP02 PLANNED bildiriyor. PROMPT.md:18-21 READY row'u gelecekteki hedef diye açıkça ayırıyor. Owner02:7-11 yalnız bir ek A2 girişimi ve kapılı hazırlığa yetki veriyor. Normal HIGH kayıt/review commit/registered gate0, DoR/READY, yeni exact GO02, gerçek ordinary-user baseline ve actual require_escalated tool acceptance hâlâ gelecektir. Bunların bugün yokluğu source-only adayın beklenen durumudur; tamamlandı diye işaretlenmedi. --prepare/replayWP01/GO01 veya PLANNED→IN_PROGRESS kestirmesi yok.

Promptun numbered 74 kaynak dosyası hash/blob kapsamı tam doğrulandı; bütün74 gövde semantik olarak baştan sona okunmuş sayılmadı. Daima kuralları archive gövdelerinden okundu; module/domain ve CT SOP/gate/queue kurallarının bu işe ilişkin bölümleri açıldı. Peer review MD/proof sonuçları bağımsız verdict için kullanılmadı; source note/metadata içindeki yazar ve önceki review atıfları bağımsız kanıt yerine geçmedi. Root/owner karar gövdeleri kaydedilmiş yetki kanıtı olarak okundu; sohbet, geçmiş oturum, peer/author iletişimi veya canlı Git kullanılmadı.

Mevcut Python executable, A1 özgün iki rapor, bütün OldSDK binary/runtime dosyaları veya gelecekteki downloaded ZIP paket içinde yeniden ölçülebilir tam runtime kapanışı olarak mevcut değildir; bunların fiilî pin/preservation doğrulaması future acquisition ve bağımsız result review koşuludur. Bu source-only inceleme onlar için gerçekleşmiş doğrulama iddia etmez. Zorunlu readable source07/supervisor/START/payload, owner02/proposal ve Source05 bu pakette tamdır; future runtime girdilerinin mevcut olmaması kapı veya edinim izniyle kapatılmış sayılmaz.

Yalnız üç istenen review artefaktı exclusive UTF8/LF olarak yazıldı. Kaynak, repo, queue, approval, guard, SDK alanı veya GO değiştirilmedi. Bu sürümle edinim yapılmamalı; B1/B2 somut kaynakta giderilip yeni exact full-source inceleme tamamlanmalıdır.
