# R4 koşusunu durduran Windows ACL testi için takip önerisi

26 Kasım 2026. Hazırlayan: /root/pvg_s86_r2_writer. İstenen profil inherited/high; fiilî model ve effort bağımsız ölçülemedi, unknown. Bu belge salt okunur teşhis ve onaya sunulabilecek bir kapsam önerisidir. Test metodu veya üretici değiştirilmedi; test, Parser, SDK, native ACL deneyi, Collect ya da başka runtime çalıştırılmadı. Git yalnız HEAD ve mevcut kaynak blobunu okumak için kullanıldı; index, ref ve repo değişikliği yapılmadı.

## Gözlenen hata ve kanıtın sınırı

R4 Collect koşusunun gerçek filtreli TRX dosyasında 209 yürütülen test, 208 Passed, 1 Failed ve 0 atlanan test var. Tek başarısız test, PvgServiceApiHostTests.Configuration_scan_fails_closed_on_inaccessible_directory. Stack trace, mevcut test dosyasının 1909. satırını gösteriyor. Bu satır, DACL geri yüklendikten sonra özgün SDDL metni ile yeniden okunan SDDL metninin birebir eşliğini istiyor. Hata mesajındaki ilk fark, beklenen D: başlangıcına karşı gerçek D:AI başlangıcı.

Bu, erişim reddi önkoşulunun geçersiz olduğu veya scanner'ın erişilemez dizini atladığı şeklinde yorumlanamaz. Ancak bu iki kontrolün geçtiği de yalnız bu hata mesajından çıkarılamaz: finally içindeki hata, try bloğundaki daha erken bir assertion hatasını maskelemiş olabilir. Geri yükleme sonrası AssertAccessible çağrısı da 1909'daki assertion nedeniyle çalışmamış olabilir. xUnit beklenen ve gerçek SDDL metinlerini kısaltmış; TRX bütün ACE'lerin aynı olduğunu kanıtlamıyor.

Mevcut kaynakta 1907–1908 özgün erişim SDDL'sini yeni DirectorySecurity nesnesine yükleyip SetAccessControl çağırıyor. Hata, bu çağrıdan sonraki metin karşılaştırmasında. Microsoft'un tanımına göre SDDL'deki AI, SE_DACL_AUTO_INHERITED denetim bitini gösterir; ACE içindeki inherited bayrağıyla veya DACL protection bitiyle aynı alan değildir. Bu bitin Windows tarafından değişmesi kaynak ve kayıtla uyumlu bir açıklamadır; gerçek ACE eşliği henüz ayrıca ölçülmedi. Bu nedenle AI farkını genel bir zararsız metin farkı ilan etmiyorum. [SDDL biçimi](https://learn.microsoft.com/en-us/windows/win32/secauthz/security-descriptor-string-format), [Windows security descriptor denetim bitleri](https://learn.microsoft.com/en-us/windows/win32/secauthz/security-descriptor-control).

## Tek somut düzeltme önerisi

Ayrı ve sınırlı bir test düzeltme adımı açılsın. Tek kaynak yolu services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/PvgServiceApiHostTests.cs; yalnız Configuration_scan_fails_closed_on_inaccessible_directory metodunun Windows dalındaki özgün DACL'i saklama, geri yükleme ve doğrulama bölümü değişsin. Testin adı, diğer metotlar, using bloğu, ScanFixture, scanner, üretim hostu ve Unix dalı aynı kalsın. Yeni paket, framework, ortak helper, P/Invoke veya genel ACL aracı gerekmesin. Mevcut .NET 8 türleri metot içinde tam adlarıyla kullanılabilir.

Özgün erişim DACL'i, herhangi bir deny değişikliğinden önce bağımsız binary security descriptor kopyası olarak saklansın; mevcut SDDL tanığı teşhis için tutulabilir. Restore yine finally içinde yapılsın ve yalnız Access bölümünü özgün snapshot'tan geri yazsın. Owner, group veya SACL yazılmasın; onları okumak için yeni ayrıcalık talep edilmesin. Deny yalnız mevcut test SID'sinin bu özel locked dizinindeki ListDirectory hakkına, kalıtım yaymadan uygulanmaya devam etsin. ReadPermissions, ChangePermissions, üst dizinler veya genel kullanıcı grupları değiştirilmesin.

1909'daki tek SDDL string eşliği, daha açık ve daha sıkı bir yapısal geri yükleme kontrolüyle değiştirilsin. Özgün ve geri okunan Access descriptor'ları RawSecurityDescriptor olarak karşılaştırılsın. DACL'in varlığı ile null/boş ayrımı korunsun. RawAcl binary içeriği, dolayısıyla revision, ACE sayısı, sırası, türü, SID, access mask, inheritance/propagation bayrakları ve varsa object/opaque ACE verisi birebir aynı olmalı. Üyeleri sıralayıp küme eşliği yapmak veya yalnız mevcut SID'nin haklarına bakmak yeterli değildir. Mevcut managed API'ler bu yapıları sunar; bu öneride çalıştırılabilir kod yazılmadı. [RawSecurityDescriptor](https://learn.microsoft.com/en-us/dotnet/api/system.security.accesscontrol.rawsecuritydescriptor?view=net-8.0).

Denetim bitlerinde yalnız şu açık istisna öneriliyor: özgünde bulunmayan DiscretionaryAclAutoInherited bitinin geri okumada eklenmesi kabul edilebilir. Eşlik veya yalnız bu tek 0→1 farkı dışında kalan her fark testi düşürmeli. Ters yöndeki 1→0 farkı, DACL protected durumu, auto-inherit-request, present/defaulted veya başka bir bit farkı sessizce maskelenmemeli. Özellikle bütün control flag'leri silmek ya da SDDL'den tüm AI/AR/P metinlerini çıkarmak yasak olsun. Bu öneri, access-inheritance durumuna dair eski sözleşmeyi sessizce yeniden yorumlamıyor: bu tek OS bitine verilecek açık eşdeğerlik istisnası bağımsız inceleme ve kapsam kararında yazılmalı. Gerçek kalan descriptor farkı bu dar açıklamaya uymuyorsa düzeltme genişletilmeden durulsun.

Hem directory enumeration hem gerçek scanner çağrısı aynı locked dizinden UnauthorizedAccessException üretmeye devam etmeli. Skip, early return, ThrowsAny ile Windows beklentisini gevşetme, izin denetimini taklit etme veya scanner'da IgnoreInaccessible=true kullanma yok. Aynı nötr JSON dosyası kilitlemeden önce listelenmeli ve scanner tarafından görülmeli; geri yükleme sonrasında aynı iki pozitif kontrol tekrar yapılmalı. Restore hatası yutulmasın. Mümkünse geri yükleme sonrası descriptor tanığı önce alınsın, pozitif erişim kontrolü ve yapısal eşlik birbirinin yerine geçmeden doğrulansın. Her durumda mevcut dış finally özel fixture'ı dispose etsin ve fixture kökünün gerçekten kalktığı assertion korunsun. Var olan try/finally arızası maskeleme sınırı yeni sonuç raporunda gizlenmesin.

Bu yaklaşımın amacı yalnız metin assertion'ını kaldırmak değildir. Windows'un tek auto-inherited bit geçişini açıkça ayırırken DACL'in bütün izin içeriğini, diğer güvenlik bayraklarını, gerçek erişilebilirliği ve kalıcı deny bırakılmadığını birlikte doğrulamaktır. Uygulama sırasında bu tek metot gövdesi yetmezse işçi durmalı; başka yere sessizce helper veya düzeltme eklememeli.

## Eski onay ile yeni kaynak izni arasındaki fark

20 Kasım tarihli insan onayı, aynı test metodunun Windows ACL uyarlamasını zaten kapsıyor. Onaylanan önerinin canonical LF özeti 89e373…; docs/records/decisions/2026-11/pvg-mod0230-extra-scope-approval-01.md bunu açıkça kaydediyor. Güncel rev22 module pack, 1818 ve devamında, ayrıca AC-45'te bu tek metot istisnasını ve gerçek denial, tam DACL geri yükleme, erişim ve cleanup koşullarını koruyor. Domain config 206–214 de aynı sınırı taşıyor. Aynı eski dosya istisnasını yeniden istemek bu önerinin gerekçesi değildir.

Yeni karar gerektiren fark, 25 Kasım'da onaylanan S-86 v3'ün ürün ve test kaynağını değiştirmeden temiz M=22d30… üzerinde ölçüm istemesidir. Güncel doğrulama onayı bunu açıkça sabitler ve test kaynağı değişikliğini yasaklar. Bir test düzeltmesi yeni bir kaynak ağacı M′ oluşturur; eski M'nin yeni başarılı sonucu diye sunulamaz. Eski yöntem onayı veya CT'nin R4 üretici kod GO'su bu kaynak değişikliğine otomatik izin vermez.

Bu nedenle kullanıcıya sunulacak tek somut ek onay şu olabilir: “Mevcut MOD-0230 ACL test metodunun yalnız Windows geri yükleme doğrulamasını, bütün DACL içeriği ve diğer denetim bitleri aynı kalırken yalnız auto-inherited bitinin 0→1 geçişini kabul edecek şekilde düzeltmeyi; gerçek denial/scanner, erişim ve cleanup kontrollerini korumayı; bu test değişikliğinden oluşan kesin yeni M′ kaynağında S-86 doğrulamasını yeniden bağlamayı ve aşağıdaki sınırlı doğrulama adımlarını onaylıyorum.” Bu metin henüz verilmiş bir onay değildir. Yayın, push, PR açma, main merge ve operasyon izni içermez.

Bu, donmuş R4 üreticisine R5 etiketi verilmesini gerektiren yeni bir üretici kusuru olarak paketlenmemeli. Önce ayrı test kaynağı düzeltmesi, sonra onun yeni M′ kimliğine göre normal doğrulama hazırlığı yapılmalı. R4 P=edb7fc2c… ve M3 başarısız kanıtı olduğu gibi kalır. Mevcut P sabit M/tree/pack pinleri taşır; onu değişmeden yeni M′'yi kabul ediyor gibi göstermek de doğru değildir. Yeni kaynakla uyumlu üretici pin/versiyon bağı gerekiyorsa bu ayrıca açık yöntem ve normal kaynak kapılarıyla ele alınmalı; bu öneri PS1'de örtülü pin değişikliği veya kaynak kontrolünü atlama izni değildir.

## Normal kapılar ve sınırlı test bütçesi

Öneri önce bağımsız kaynak/yöntem incelemesinden geçsin. Sahibin yeni M′ ve bu dar AI istisnası için kararı alındıktan sonra pack/domain'in ilgili metot ve doğrulama metni yeni kesin baytlara uyumlansın. Eski sürümün resmî onayı yeni sürüm yerine kullanılmasın; gereken son sürüm bağımsız inceleme ve formal HIGH kayıtları normal üretim araçlarıyla bağlansın. CT ayrı gerçek işi, DoR, keşif gerekiyorsa gerçek bulgu kararları, exact source pack, normal HIGH prompt incelemesi ve registered gate0 hazırlasın. Ayrı işçi yalnız bu metot için çalışsın; bağımsız doğrulayıcı kendi üretimini kabul etmesin. Bu rapor WP kimliği uydurmuyor veya dağıtmıyor.

Başarısız M3'te aynı kırmızıyı yeniden üretmek için ikinci test ya da Collect gerekmiyor; mevcut gerçek TRX yeterli başlangıç tanığıdır. Onaydan sonraki dar uygulama bütçesi:

1. Düzeltilmiş adayda Windows hedef test bir kez; ardından aynı kesin kaynakta tam PVG API süiti bir kez. Her ikisinde 0 Failed ve 0 Skipped, değişmeyen keşif kimlikleri ve gerçek TRX gerekir. Tam süitin içerdiği Mongo testlerini ayrıca gereksiz ikinci koşuya bölme; ancak var olan binary/replica-set/transaction, 27017 yasağı ve özel PID/port/data cleanup koşulları aynen sağlanmalı. Eksik ortam skip veya PASS olamaz.
2. Dış scratch'ta ayrı derlenen ACL negatifleri: deny uygulamasını kaldırma; gerçek denial önkoşulu yerindeyken scanner'ı fail-open yapma; restore sonrasına özgün olmayan bir ACE/access-mask farkı koyma; DACL protected bitini yanlış geri yükleme. Her biri ilgili isimli testte belirli assertion ile RED vermeli ve değiştirilmemiş aynı adayın GREEN'i ile hash çiftine bağlanmalı. AI dışında bitleri topluca maskeleyen bir karşılaştırma son negatifte reddedilmeli. Negatifler gerçek işçi kaynağına commit edilmez ve yalnız kendi fixture'ını etkiler. Bu dört hedef, yeni metot düzeltmesinin güvenlik anlamını ölçer.
3. Mevcut AC-45'in eski hazırlık için tanımladığı altı ayrı negatif ve diğer kapanış koşulları bu öneriyle silinmez. Önceki dört Mongo/argüman kontrolünün kaynağı değişmiyorsa eski kanıtın kapsamı ayrı belirtilir; eski kaydı M′'de yeniden ölçülmüş gibi gösterme veya zorunlu yeniden ölçümü otomatik N/A yapma. Final pack/prompt, mevcut zorunlu kapanış ölçümlerinden hangisinin yeni kaynakta tekrar gerektiğini açıkça bağlamalı. Yeni dört ACL delta kontrolü tarihsel altı sonuç yerine toplu PASS değildir.
4. Gerçek son Unix CI, mevcut pvg-api/ubuntu işinde hedef test dahil tam API süiti için 0 Failed/0 Skipped ve aynı run/attempt TRX ile tested source bağını göstermeli. Kaynakta Unix dalının değişmediğini okumak runtime başarısı değildir. CI YAML, job, izin veya workflow değiştirilmesin; mevcut normal PR checkout/tree eşliği ya da mevcut yetkili dispatch yolu kullanılsın. Gelecekteki CI, PR/push yetkisini kendiliğinden vermez.

Bu adımlar geçtikten sonra düzeltmenin bağımsız E2 ve normal entegrasyon kararı ayrı alınır. Sonraki S-86 denemesi ancak yeni M′ commit/tree/test/pack hash'leri, güncellenmiş v3 kaynak planı ve gerekli üretici pinleri, aynı üretici için gerçek altı kaynak/semantik RED ve ayrı runtime talimatı hazır olduğunda açılabilir. Eski P/M çiftindeki negatifler yeni çiftin ölçümü diye taşınmaz. Taze checkout, out, private dizini ve input/receipt bağları kullanılmalı; süreçler yeni DLL'lere ve yeni kaynak kaydına bağlanmalı. İlk hatada yine durulmalı.

## Korunacak başarısız kanıt ve pinler

M3 run dizini ve özel ham dosyalar olduğu yerde korundu; bu inceleme hiçbirine yazmadı. Gerçek run record exit16, attempt-index ilk hata TOOL_EXIT_filtered_tests / tool-exit:filtered_tests. Bu, 208 geçen testin kalan tek hata için kabul sağlamadığı ve R4 runtime'ın başarılı olmadığı anlamına gelir. Eski altı ACCEPTED, parent DL12 IN_PROGRESS ve ayrı producer kabul temsili sorunu bu öneriyle değişmez.

| Kaynak veya kanıt | Kimlik / SHA-256 |
|---|---|
| Donmuş M ve M3 HEAD | 22d30cc75b75215c6efc3094cebe0ef9c0c470b6 |
| Donmuş M tree | 4065b3e81dc01e8db8c4be608ad0c9fd5888aeb5 |
| Testin M Git blob'u | c87488cee787fead28332a3db946fde0a8014f23 |
| Testin canonical Git-LF içeriği | 816eb80ade69d4823570cdb0574fa082ba906ee5bb8b868e6b559677dd856e83 |
| M3 test disk ham içeriği | d1d855789e25723acf2b50103cf55149ca9e4cf15b99829a2c361862aec116d9; 129901 bayt; CRLF→LF sonrası M blobuyla eş |
| R4 üretici P | edb7fc2cb3e9338e5f5e4d708249e9a3c4368a66 |
| R4 PS1 ham içeriği | 2ff1369e497f4ddd14afc8ba316365dd8df44c7c5ddcf598b619fdedc113fcba |
| Eski onaylı ACL önerisi | 89e373028ecf7acdbe9d12f0de09fa2d06d4839f617bca24fb4d651a491eb758 |
| Eski doğrudan kapsam onayı | a9a1ec5dece8855baffec75ab2265de49599e139c5f8307c4d2690760eddb345 |
| Güncel rev22 module pack | d20813b2a4290bc299d29c4c72fbb7c64c095908294213b820533e6fafeafd0b |
| Güncel domain config | 0aa1706ebd4fd1d434b7b9fec78e8c8043c7340076f3d935544dd4853d5f2298 |
| S-86 sabit M insan onayı | b2495c9fbec027ba1ab8392ebcaab410556bbb76f638ac760632754104a38df5 |
| v3 PLAN | b4a03299147b5d10124748823347ea420ed1540d3f5deb330a5b5603136db9be |
| Gerçek filtreli TRX, özel alanda | 7be1d86ccd58c1a67d468294ce70b4e89a75442bd97d92b584cdb298324ecf39; 380005 bayt |
| M3 run-record-v1.json | 1ec64afd8a86026096611a9771deec6821ec12f3518b45791e0d8e37c54f69ee |
| M3 attempt-index.json | eb8a2f5754287079a31e0b21818d9c0e61b299f732c0e2d49bf4abbb9899c580 |

M3 çıktı yolu: C:/Users/epenc/.codex/worktrees/pvg-s86-verify-r4/ERP-vNext-git/docs/records/audits/2026-11/pvg-s86-rev22-verification-01/run-r4-20261126-01. Özel TRX: V/s86-private-r4-01/s86-run-r4-20261126-01/test-results/filtered.trx; V bu oturumun 01a1f7d8-bf54-7703-ae91-a8ba29312b0d görselleştirme köküdür. Tam özel auth/sentinel/ref değerleri bu rapora alınmadı; yalnız güvenli test adı, sayaçlar, prefix farkı ve hashler kullanıldı.

Bu öneri yeni kaynak veya runtime başarısı üretmez. Tek onay sorusu, mevcut test iznini yeniden istemek değil, yukarıdaki dar düzeltme ile sabit M/test-değişmez v3 sınırından yeni kesin M′ ölçümüne geçişi kabul edip etmemektir. Karar ve normal kapılar gelene kadar yazar STOP.
