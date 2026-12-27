# SDK edinimi 02 — bağımsız HIGH kaynak incelemesi 01

POLICY-REVIEW-START. Karar: **UYGUN DEĞİL**. Açık kritik: **0**, engelleyici: **2**, diğer: **1**. Bu hüküm exact v2.0 prompt ve source12 içindir; kaynak düzeltmesi, edinim/SDK/runtime GO veya kabul değildir.

İnceleyen /root/sdk02_transport_high_review_01; yazar /root/sdk_pinned_document_transport_author_01; Root paketleyicidir. İstenen inceleme Codex HIGH / inherited; fiilî model ve effort bu oturumda ölçülmedi, unknown/unmeasured. Ayrı geçmişsiz görev girdisi exact S94 istek + exact ZIP'tir. Yazar/peer ile temas, başka sohbet/geçmiş, canlı Git, ağ, DNS, identity API veya hazırlanmış kaynak yürütmesi kullanılmadı. Gönderim öncesi CT b48ec8fb93958e70f6aff1cbf48b36e10110da9c yalnız istek beyanıdır; Git ile doğrulanmadı.

## Pinler ve okuma sınırı

E, bu raporun bulunduğu GOVERNANCE-REVALIDATION-EXECUTION-01 dizinidir. Z = E/VT-R5-SDK-ACQUISITION-02-REVIEW-01.zip. Aşağıdaki `EXTERNAL-ANNEX.zip!` yolları Z içindeki arşiv üyeleridir; canlı dosya okuması iddiası değildir.

- S94 istek SHA256: d333cf002156e3d35b92cd53b76f29e73fc95c49c3bf246da3ec7844e6a7c7ee.
- Z: 7970437 bayt; SHA256 a324d3003345882e36cbb4bd2dc666795033cfbf5ca243b6859f8e48a625efe5.
- PROMPT.md: 41571 bayt; SHA256 6ef07eca376250d672f4d1f77d373703ab5bbbf36a85e55add04301efabbebc7. Tüm prompt, embedded START ve kalan kısımlar okundu.
- EXTERNAL-ANNEX.zip: 2253620 bayt; SHA256 529a263a60b93531770899f760e04e86e2769781cc3230efcdd55718f60c9dc9.
- Dış manifest 77/77, annex manifest 158/158 satır SHA256 eşliği; her iki arşiv CRC taraması hatasız. Bu sayılar farklı fiziksel dosya ölçümü veya tüm iç içe manifestlerin semantik denetimi değildir.
- Normative74: 74 Git blob nesne SHA1'i arşiv baytlarından yeniden hesaplandı. scripts/prompt_gate.py:1172–1173 algoritması bağımsız host metin/hash işlemiyle uygulandı; canonical digest 4c883bb62798193556983ca09a9701ed1a8df35b65a042c33c02ca948e3aa173 eşleşti. Araç import/exec edilmedi.

Supervisor12'nin 276 satırı, payload12'nin 829 satırı ve START12 wrapper'ı tam incelendi. Full07 wrapper/body baytları okundu; full payload ile exact replacement/diff ve AST karşılaştırması yapıldı. Altı replacement grubu sayıları 3,3,1,1,1,1; body07 70687 bayt/4b4925c5b953d7687bf9f1de917ce3f7d00891f63c846c3a47b43bd967365b85. Türetilmiş payload exact 70779 bayt/af4e03d27bc633afa3e5aa259acac60802daba21a1c78630c0f419e57a9319be; yalnız izinli literal farklar ters çevrilince AST eşit. AST parse, hazırlanmış programı yürütmek değildir.

Supervisor SHA256 e747250ac8c8b37a4959a950795a5878ab8fe9f4fa9188e020bbf9352780c5a4; START SHA256 b999797704e8b6dfcde8e973c01c434039830ca8da07ef5b2fa05895f96f77f6. START tam supervisorı literal taşır ve promptta aynen vardır. START UTF8 21984 bayt, UTF16 21980 birim: sağlanan komut metni 25000 altındadır. Gerçek exec_command/Win32 launcher serialization veya actual otomatik güvenlik kabulü ölçülmedi. Yeni PowerShell parse yapılmadı; wrapper metin eşliği ve Python AST parse bağımsız doğrulandı.

74 normatif dosyanın hepsinin bayt/blob kimliği kontrol edildi; hepsinin her satırının semantik denetimi yapılmadı. İlgili AGENTS/rule metinleri, SOP/gate format ve yaşam döngüsü, owner yöntem kaydı, pack/domain ilgili sınırları ve queue satırları okundu. Pack'in bütün ürün sözleşmesini veya bütün vendor MSBuild/Python/OS semantiğini denetledim iddiası yoktur. Annex'te owner02/WP02/proposal tam metinleri; source05/freeze; compile plan; metadata; urllib proxy, subprocess handle/termination ve ctypes/socket ilgili metinleri incelendi. Kısmi inceleme sınırı O1 ve aşağıda açıktır.

## B1 — engelleyici / açık: girişten itibaren 960 saniyelik yaşam döngüsü korunmuyor

Exact kaynak: EXTERNAL-ANNEX.zip!evidence/VT-R5-SDK-ACQUISITION-02-SUPERVISOR-12.py.txt:3–6,169–172,220–224,274–276; EXTERNAL-ANNEX.zip!evidence/VT-R5-SDK-ACQUISITION-02-START-12.ps1.txt:1–5,281–287. Sözleşme: aynı annex içindeki current-CT/docs/roadmap/plans/pvg-sdk-acquisition-retry-2026-12-04/PROPOSAL-01.md:48,58–60,69; PROMPT.md:29,342,349.

ENTRY, importlardan önce saat başlatır; ancak timer thread'leri bütün import ve fonksiyon tanımlarından sonra kurulur. START yalnız Python'a pipe yapıp çıkışı bekler; bu aralığı kapsayan sahipli dış deadline yoktur. Örneğin os/urllib/ctypes/winreg importu veya başlangıç işlemi timer kurulmadan takılırsa 960 saniyeyi durduracak kod henüz çalışmamıştır. Geçen süreyi sonradan ENTRY'den çıkarmak sonlandırma sınırı kurmaz. Bu sonuç doğrudan kaynak sırasından çıkar; bir takılma yaşandığı ölçülmedi. Author note B1'i açıkça belirtmesi kusuru kapatmaz.

Ayrıca Popen çağrısı senkron ve timeout'suzdur; retained handle state'e ancak dönüşünden sonra girer. Soft abort o sırada child=None görebilir; hard callback sadece supervisor os._exit(98) yapar. Bunun bootstrap/spawn/kapanış zincirinin tümünü bounded ve child-close kanıtlı yaptığı ileri sürülemez. Own-handle cleanup tasarımı normal Popen dönüşü sonrasında uygundur; bootstrap/spawn aralığı için yeterli sahiplik/deadline bağı yoktur. Unknown STOP sınıflaması dürüsttür, zorunlu 960s kaynağı yerine geçmez.

En küçük düzeltme: giriş/bootstrap ve spawn dahil bütçeyi kapsayan, yalnız sahipli süreç/handle üzerinde çalışan somut launcher/deadline bağı hazırlansın; en erken watchdog kurulumu ve spawn/STOP/close yarışı bu bağla açıklansın. Sadece timerı birkaç import yukarı taşımak kalan bootstrap aralığına mutlak sınır kanıtı değildir. Yeni kaynak/START/prompt pinleriyle bağımsız inceleme gerekir; bütçe artırımı veya GO öncesi çalıştırma önerilmez.

## B2 — engelleyici / açık: registry scheme harf biçimi proxy seçimini ayırıyor

Exact kaynak: EXTERNAL-ANNEX.zip!evidence/VT-R5-SDK-ACQUISITION-02-SUPERVISOR-12.py.txt:134–155,195–209; EXTERNAL-ANNEX.zip!evidence/VT-R5-SDK-ACQUISITION-02-PAYLOAD-12.py.txt:89–98. Dayanak stdlib: EXTERNAL-ANNEX.zip!host-python-source/Lib/urllib/request.py:766–775,777–792,2739–2749,2764–2771. Sözleşme: exact proposal:54,69 ve PROMPT.md:28,347–349.

Supervisor `mapping.get('https')` kullanır. Registry parser protocol anahtarını geldiği harf biçimiyle saklar; ProxyHandler ise her anahtarı lower() yaparak https_open metodunu kurar. Private snapshot'ların eşit olması bu semantik farkı yakalamaz.

Statik karşı örnek: genuine env proxy map boş, registry ProxyEnable=1 ve ProxyServer metni `HTTPS=http://proxy.example:8080` olsun. getproxies_registry map'i `HTTPS` anahtarıyla döndürür. Supervisor selected=None sayar, direct raporlar ve yalnız destination DNS ön kontrolü yapar. Aynı map ile çocuğun build_opener/ProxyHandler'ı HTTPS anahtarını `https`e indirir ve isteği proxyye yollar. Karışık `https` ve `HTTPS` anahtarlarında son handler ataması ile ilk exact-key seçimi de farklı olabilir. Bu örnekte ağ/DNS/registry çalıştırılmadı; sonuç iki kaynak parçasının eşleştirilmesidir. Önceki boş-map gözlemi bu registry dalının doğru olduğunu kanıtlamaz.

En küçük düzeltme: ProxyHandler'ın gerçek anahtar normalleştirme/son-atama davranışıyla seçim bağlansın veya kanonik olmayan/çakışan scheme anahtarları DNS ve child öncesinde açık unsupported STOP olsun. Bypass, credential/scheme/host doğrulaması ve private snapshot sınırları korunsun; process env/proxy ayarı değiştirilmesin. Bu değişiklik supervisor/prompt hash'lerini ve bağımsız incelemeyi yeniler.

## O1 — diğer / açık: A1 asıl iki rapor gövdesi pakette yok

Exact referans: EXTERNAL-ANNEX.zip!evidence/VT-R5-SDK-ACQUISITION-02-SUPERVISOR-12.py.txt:22–23,78–79,177,251–253; PREPARATION12 JSON A1_preserved_reports; current-CT exact proposal:20–24.

A1/ACQUISITION-RESULT-01.md 262 bayt/d10d041fb98253dfb131093ffbeb19e0e74046d1c3d66e912be046e2d9ad1445 ve corresponding proof 679569 bayt/311465b4b68bdb9ddd7182f1478a1451d9034ca10bddd56c3c1bd739812bc708 için full baytlar Z'de bulunmadı. İç içe ZIP üyelerinde en çok beş derinlikte hash araması da bu iki özeti bulmadı. Current plan/CT ve önceki inceleme metadata'sı pin/sayıları bildirir; bu oturum için özgün full rapor yerine geçmez. Önceki reviewer hükmü yeni teknik hükmün dayanağı yapılmadı.

Etkisi: iki tarihsel rapor içeriği, ilk actual ham taşıma ve 119 preservation iddiası bu paketten bağımsız yeniden doğrulanamaz. Supervisor'ın gelecekte exact2 ad + pre/post byte/hash kontrolü yapacağı kaynakta görülebilir. O1 bu kontrolün kaldırılması için gerekçe değildir ve B1/B2'yi azaltmaz. Düzeltme: iki özgün full rapor ve gerekiyorsa özgün taşıma raw'ları yeni exact review paketine konulsun; mevcut A1 korunur, yeniden koşu yapılmaz. Python/SDK executable ve yaşayan 97 dosyanın actual baytları da bu kaynak incelemesinde açılmadı; executable pinleri ve runtime119 durumu actual measurement olarak sunulmaz.

## Tam acquired-checker kaynak değerlendirmesi

Bu inceleme yalnız transport diff'iyle sınırlı değildir. Payload12:7–14 exact A2/NEW/URL/SHA512/source05/compile pinlerini; 17–74 status, exclusive raporlar ve timer/phase davranışını; 75–112 Windows path ve tek HTTP GET akışını; 114–161 statik PE import/version okumasını; 163–619 bütün targeted selector/condition/compiler-file sınıflandırmasını; 621–635 ve 637–829 acquisition/preservation/ZIP/disk/closure/hata/raporu içerir. Bütün bu kaynak satırları incelendi, fonksiyonlar çağrılmadı.

- Resmî üç URL, pinned SHA512, no redirect ve metadata/checksum/binary birer istek; status/URL/identity encoding/Content-Length/cap/stream byte eşliği korunur. HTTP'nin kendi gerçek DNS/TLS başarısı iddia edilmez.
- Metadata2MiB/checksum128KiB/binary512MiB/tree2GiB/entry50000/single256MiB/report16MiB/free4GiB ve phases60/300/180/300/60, child900/operation840 reserve kaynakta kalır. Gerçek disk/byte/süre ölçümü yapılmadı. Dış960 kusuru B1'dir.
- ZIP isimlerindeki traversal/Windows reserved/colon/control/casefold alias/file-directory/type/extra/method/flag sorunları extraction öncesi STOP; her dosya xb, streamed size/CRC/SHA256 ve tüm disk file+directory inventory eşliği gereklidir. Partial alan ilk STOP'ta korunur; cleanup/retry yoktur.
- Arşivlenmiş old runtime deps JSON'unda 181 unique runtime/native girdisi bağımsız sayıldı. Compile plan'ın iki listesi 10 satırdan 9 unique tool üretir; dotnet.exe tekrar eder. Kaynak 181/84 missing ve 97 surviving eşliğini, 9 tool vendor hash eşliğini, deps/version/RID/root/runtimeconfig/selected file closure kontrollerini yapar. Bu oturum old fiziksel 97 survivor/84 yokluğu veya acquired ZIP eşliğini ölçmedi.
- Selector source projelerini net8.0/C# ve exact planla bağlar; hedef gövdeleri schedule/exec etmez. Unknown required path/compiler selection/external input STOP; generated B girdileri deferred ve eski B olarak yüklenmez. Analyzer/config/ref/deps/PE file closure sınırlı dosya profili olarak kalır. Tüm MSBuild Target semantiği, loader/OS availability, gerçek compiler/SDK seçimi veya build çalışabilirliği kanıtı değildir.
- Source05 freeze SHA256 a3e7c03e931e52b5e98857e49ce600539542afe4e76fffdb6a66cd0b1a02186a; nine files full size/hash eşleşti. ZIP'in manifest üyesi taşıma metadata'sıdır; canlı exact9 kaynağa onuncu kaynak ekleme izni değildir. Driver.cs:34–43, observe-case.ps1:14–16 ve run-matrix.py:549–552 ret guardları metin olarak görüldü. V/F2 OPEN; 0 geçerli çift/0 runtime stage; AC45/E4 açık kalır.
- report() yalnız A2 yaratılmışsa iki exact raporu xb yazar. Öncesindeki STOP A2 yaratmaz; supervisor sınırlı stdout metadata'sı üretir. İki raporun arasında IO hatası veya hard exit tam rapor/PASS sayılmaz. Future result reviewer raw buffers/exit/EOF/pins/tam raporları gerçek olaylardan karşılaştırmalıdır.

## Kimlik, ortam, izin ve kalan kapılar

Supervisor:81–120 yalnız own/current process handle üzerinde TOKEN_QUERY (0x8), SID/elevation/group/integrity/logon okur; OpenProcess(PID), token/privilege mutation veya SDK/native subject action yoktur. Token handle CloseHandle ve SID string LocalFree ile bırakılır. Aynı normal kullanıcı şartını ölçmek için bu dar host-readonly yorumunu kaynak düzeyinde makul buluyorum; blanket native/SDK veya admin yetkisi vermez. Baseline actual SID/LUID ve Windows ABI/kimlik sonucu burada ölçülmedi. Fresh ordinary-user Root baseline receipt ve çocuğun retained handle kimliği payload stdin'den önce eşleşmeden gelecek GO tamamlanamaz. Yetki yorumu, teknik kusurları kapatmaz.

Popen argv exact pinned Python/-X utf8/-B/-, cwd V, shell=False, PIPE*3; env keyword yoktur. PowerShell OutputEncoding yerel UTF8/noBOM seçilip finally geri alınır. Genuine parent inheritance, kontrol çocuğu env override'ı taşımama ve global env/proxy/DNS/cert/IP/ACL/security değiştirmeme kaynakta korunur. Parent private proxy örnekleri sadece örneklemdir; atomik global durum/per-request child gözlemi kanıtı değildir. B2 ayrıca somut selection uyumsuzluğudur.

DNS preflight explicit getaddrinfo en çok bir destination ve bir farklı effective proxy host; çağrı başına10s/ön kontrol toplam45s, HTTP yoktur. DNS hatasında child/A2 başlamaz. stdin writer ve iki output reader daemon; birleşik retained16MiB/raw-wire16MiB; wait en çok5s, mevcut session poll üst sınırı45s. Hard exit/session loss/eksik JSON/EOF/actual close, UNKNOWN_STOP ve tüketilmiş slot gerektirir. Başlangıç tekrar submit edilmez; resubmit izni A2 yokluğundan türetilmez. Root'un completed call sonrasında receipt yazması acquisition işçisinin ek path yazısı değildir.

Owner02:7–11 ek tek denemeyi, A2'yi, aynı resmî require_escalated incelemesini ve aynı normal kullanıcı/genuine env/tek DNS sınırını onaylar. Kaynak/supervisor/GO/araç kabulü peşinen onaylanmamıştır. Current-CT queue:57–59, R5 IN_PROGRESS / WP01 REWORK / WP02 PLANNED; PROMPT:19 gelecekteki READY hedef satırıdır, bugünün dağıtılabilir kaydı değildir. W/e00 normative74 ile current-CT annex ayrımı dürüstçe korunur; pack ready-for-dev (revision23) runtime/edinim sonucu değildir.

B1/B2 düzeltmesi ve yeni exact bağımsız inceleme; current review commit/normal registered HIGH check0; DoR/READY; Root ordinary-user baseline; yeni immutable GO02 ve gerçek exact tool safety acceptance hâlâ zorunludur. --prepare, WP01/GO01 replay, kapsam muafiyeti veya gate çalıştırma yapılmadı. Bu rapor yalnız kaynak incelemesidir. SDKbinary/assembly/build/native subject/test/runtime/measurement yapılmadı, kaynak değiştirilmedi.
