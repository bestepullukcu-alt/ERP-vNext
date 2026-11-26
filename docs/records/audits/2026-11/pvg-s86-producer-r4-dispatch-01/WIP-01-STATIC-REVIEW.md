# R4 WIP-01 — bağımsız tam statik kaynak incelemesi

2026-11-26. İnceleyen `/root/pvg_s86_r2_review`, yazar `/root/pvg_s86_r2_writer`; istenen inherited/high, fiilî model/effort unknown. **UYGUN — yalnız immutable WIP-01 kaynak hükmü. Açık CRITICAL/HIGH/MEDIUM/blocking bulgu0.** Tarihsel R3 HIGH dependency-code karşılaştırma kusuru kaynakta kapalıdır. Bu hüküm kesin yeniP, commit izni, altı yeni gerçekRED, runtimeGREEN, CTACCEPTED veya WPDone değildir.

## Exact kaynak ve bağımsız yöntem

`WORKER-PRODUCER-R4-01/WIP-01.measure-native.ps1` SHA256 `2ff1369e497f4ddd14afc8ba316365dd8df44c7c5ddcf598b619fdedc113fcba`,104747bayt/1804LF/CR0/BOMfalse; raw baytlardan hesaplanan GitblobSHA1 `b1263ecddc4cbf136e8fe68c0ea1feff83c3266f`. Metadata parentHEAD `3e6926ce869d45e6ab35422f9ff62d114becb963`; yeni codecommit henüz yoktur. Referans P3 `f3e5422b1e7741bc0d61329c6eed108b7ba2a737`,raw9c4b54bace0d0f1ac18c73d53ed24ebbbe0519560bf52378ee265536ce421965.

Tüm1804satır 1–300/301–600/601–900/901–1200/1201–1500/1501–1804 bloklarıyla bağımsız yeniden okundu. Yalnız diff veya önceki UYGUN'un yükseltilmesi yapılmadı. İki immutable kaynak ham karşılaştırmasında yalnız963–964 farklı; kalan1802satır byteeş. Top73/sabitbeşli,CheckHealth1032 veSameStrings1264–1268 eş. Yazar Parser haritasındaki92 ASTextent'in her birinin metni immutableWIP'ten bağımsız çıkarılıp hash'lendi:92/92tam eş; P3ile91eş, yalnız Check-Refusal farklı. Önceki regex top-level91/90 sayımı nested Token/Base64Url872'yi ayrıca saymaz; ParserAST92/91 bununla tutarlıdır. Bu hesap Parser çalıştırılması değildir.

`WIP-01-STATIC-REVIEW.proof.json` SHA256 `4c75de0ca5fa73304577530667aa92a552969ab7c38be6e0ca4019a406cc3074` tam92extent eşliğini, dosya pinlerini, yöntem/plan/approval/prompt bağlarını ve ölçüm sınırlarını taşır. Yazar SOURCE-MAP116227.../STAGED5b135.../diff4dc71... tam kaynağın yerine kullanılmadı.

## Tarihsel HIGH — fixedfive kararı kapalı

P3'te case-insensitive `$codes` ataması `$Codes`'u aynı fonksiyon scope'unda gölgeliyordu. Böylece gerçek doğru fakat declaration-order gelen beşli sortedobserved ile unsortedobserved karşılaştırılıp yanlış reddedilmişti; yanlış bir sortedsubset için self-comparison riski de kaynak çıkarımıydı. Önceki statik UYGUN incelememde bu kusuru kaçırdığımı R3 failure raporunda kabul ettim. R3 koşusu15/DEPENDENCY_CODE_SET/refusal:2b olarak kalır; geriye dönük başarılı sayılmaz.

Yeni963 gerçek fullraw exception body'den listeyi `$parsedobservedDependencyCodes` adına ayırır.964 sortedobserved değerini açık `$script:Codes` ile karşılaştırır. Script73'teki beş canonical değer değişmez; yerel veya caller `$Codes` gölgesi artık bu expected erişiminin hedefi değildir. Yeni observed adı yalnız bu iki satırda vardır.1264–1268 SameStrings sayıyı ve her elemanı `-cne` ile denetler: doğru beş üye sırasız geldiğinde aynı fixedsortedfive'a indirgenir; eksik/ek/duplicate/wrongcase/wrongmember liste eş olamaz. Bu statik sonuçtur; örnek PS1 çalıştırılmadı, yeni ret veya geçiş ölçülmedi.

942–962'deki case/type/nonzeroexit/gerçekDLL/CIM/TCP/timing/fullstreams/no-listening/UnhandledException/ACsurface/reason/exactprefix şartları ve964'teki IPvg/Diten./System. sızıntı reddi değişmez. Health1032 kendi sözleşmesini sürdürür; log veya producthost sırası değiştirilmez. Live Collect1708→CollectHosts1088–1141,2b/6b rawstreams FinishChild sonrası1137 aynı CheckRefusal'a girer. Offline InspectRecord1583→CheckObservation1473 aynı fonksiyonu çağırır. İlk hata `refusal:$case` aşamasında RememberError744–758 ile korunur; CloseCase/finally/attemptindex cleanup bunu ezmez. Şema/helper/guard/hostenv/argv değişikliği yoktur.

## Özgün yedi ölçüt — bütün yaşam döngüsü

| Ölçüt | WIP exact edinim → saklama → ortak offline karar |
|---|---|
|1 tarihsel sourceRED|RunRed1623–1630 gerçek historicalhash sonrası Inspect1543–1584;1559 actualsourcecomparison,1560 ortak M/tree.1631–1659 altı receipt replay. EskiSHA'ya özel ret veya eski sonucu yeni ölçüm sayma yok.|
|2 gerçek anlam/fail-fast|Fetch713–740 gerçekresponse'u rawstamp ile saklar ve aynı CheckSample'a hemen verir. Collect1708–1713 DL3→tests→DL8→Options;ilkcatch1715 ve1745–1749 sonrakişeridi açmaz. Required1260 kritik eksik gözlemi reddeder. Refusal963–964 fix yukarıda kapalı.|
|3 dualhost/listener|Listeners615–623/Proof627–638/Checker639–666 gerçek port veya ownedPID kümesi,PID/start/CIM/image/parent/argv/DLL/loopbackowner. Fetch713–740 peer+own önce/sonra;offline1501–1517 iki host ve zamanları denetler. Sürekliportyokluğu iddiası yok.|
|4 canonicaloffline|1346–1394 runner/Collect/test/iki ledger exactargv/cwd/exit/raw/TRX;1395–1440 exactprocessset/hash/windows;Inspect1543–1584 actualrunnerrecord/artifactmanifest/receipt;Observation1441–1541 aynısemantik. JSON canlı başarı yerine geçmez.|
|5 ilk erişim/path/rol|117–175 canonical/network/ADS/reparse/overlap/freshrole;209–233 ayrıM/P,HEAD/tree/blob/raw/runner/pack pinleri;854–869 privateACL;1319–1325 exactrawpath/hash.320–322/346–348 canonical→PlainPath→Exists korunur.|
|6 gizlilik/fullraw|257–264 sentinel/JWT;937–941 ACsurface;1326–1345 fullDevelopmentlog+dört hash/lengthauthsentinel;998–1018 iki fullstreamBadRef.1232–1258 TRX identity/outcome korunup free-text/attachment/machine attrs arındırılır;raw ve sanitized iki gerçek ledger kararı vardır.|
|7 PID tekfark|667–683 baseline aynı CheckListener'ı geçer,candidate tümnesneDeepEquals yalnızownerfarkını doğrular,sonraaynıchecker. Hatalıbaseline/setup12 hedefi diye sunulamaz. FinalPfixture bağları ayrıca gerekir.|

## R2 beş bağ, W1/W2 ve R3 dört bağ

| Bağ | WIP kaynakta korunmuş kapanış |
|---|---|
|R2#1/W1 normalstop|520–607 ilkstopAttempted request+freshPID/start/CIM/TCP proof'u ve ilkstopCalled'ı retry'da korur;780–803 sonHTTP→request/proof→stopCalled→gerçekexit. Fallback yaşayan normalçocuk kanıtının yerine geçmez.|
|R2#2/W2 firsterror/cleanup|105–115 typedStopProof;744–779 actualErrorRecord/safe nativeid+gerçekphase/firstonce;FinishChild stream/exit/stop bağımsız.1745–1749 firsterror/cleanup ayrı attempt;1753–1760 completioncheck hatası da korunur.|
|R2#3 cwd/ocelot|684–702 APIcwdM/GWcwdM/gateway/Diten.ApiGateway;804–827 gerçekcwd'den rawocelot+canonicalGitLF;offline1425–1427/1299–1318 aynıkarar. CRLFham ile GitLF karıştırılmaz.|
|R2#4 actualrefusalTCP|1117–1137 gerçekquery örnekleri listede start/finish/success/rows/owner/scope/sequence olarak saklanır;972–997 aynılisteyi denetler. Unreadablequery boşport değildir; ilk doluörnek korunur,sayaç somutlisteden gelir,zaman child/collector/samplecompletion'a bağlıdır.|
|R2#5 real4c/fullstreams|684–702 gerçekBadRef40length/hash;FinishChild tamikistreamhashboyu;998–1018 herfullstream ve iki delimsizjoin actualmarkerhash ile denetlenir. Hamreferans rapor/indekse girmez.|
|R3#1 actual4OSdir|313–337 yalnız4nonsecretparentOSvar doğrulanır;StartChild457–519 clear+darbuilder+postExtra;338–358 safe11map ve1395–1440 childenvsnapshot ortak karar. Genelcredential/proxy/GITpassthrough yok.|
|R3#2 privatealignedprofile|325–335 actualAppDataLocal/Roaming oluşturulur;338–358 canonical/privatealignment;USERPROFILE/HOME/CLI/TEMPprivate;1737–1744 map/native persist. Gerçekuserprofilefallback veya kısa yol tekbaşına başarı kanıtı yok.|
|R3#3 nativepreSDK|359–385 exactpinnedPython-I-B-c/ctypes/GUID/flags0/token0/freefinally;391–456 ownedPID/privatecwd/env/rawstrictJSON/bits64/twoHRESULT0/expectedpath. NativeReady ancak ortakchecksonrası;StartChild460 SDK'yı önce açmaz;1704–1706 init→native→build.|
|R3#4 nativepersist/offline/ilkSDK|StartChild/FinishChild actualownedprocess+env+ikifullraw;1395–1440 exacttek-nativeprocessset;1443 ortakCheckNativeFolders.439–441 sdklabelrealimage/cwd/--version/exit0,442–446 SDKimage olan HERçocuğun started>probe.finished bağıdır. Yeni negativeRED yolunun önüne nativeCollect taşınmamıştır.|

## v3/helper/AC sınırı ve gerekli sonraki kanıt

MakeBuilds828–849 SDKexe/version/freshbinobj/offlineemptyfeed/config/cache/fixedrestorebuildargv/DLL;ReadTrx1182–1230 actual209selected identities/M456reference/repositoryconfiguration;Options6ad11Passedreference filteredrun'a fullsuite iddiası yapmaz.CollectTests1232–1258 gerçekTRX raw/sanitized için iki known_failures0 gerekir.CollectPair1142–1181/CheckSample1037–1087 anonymous401/equalbytes,exactOptions200/3members/order,ikiidentitytenant,missingdifferenttenant controlledret,reservedPUT404;Routes1299–1318 mevcutdört rota/yöntem/5011target. Bu korunmuş fonksiyonlar ve main byteeş olup tam okunmuştur; ürünAC sonuçları henüz yoktur.

Onaylıv3 5E3/yalnız read-onlyOptionsE4/synthetictemporaryauth/5000–5011loopback ve boundedownedcleanup korunur. OSnetworkblock/continuousmonitoring/cryptoattestation/yeniAC/helper/kurulum/indirme yok. M22d/tree4065/rev22d208 kaynak kimliği değişmez; başarısızM1/M2/private/out ve öncekiREDler korunur. Altı eskiACCEPTED ile DL12IN_PROGRESS durumundan yeni başarı türetilmez. PLAN38 ayrıreadonlycopy;M'den ayrı frozenPcheckout+writerSTOP+Rootreadonlyoperate+exactHEAD/blob/raw şeklindedir;209–233 mevcutPSCommandPathguard korunur,externalEexecution zorunluluğu icat edilmez.

## Parser kanıtı ve açık usul sapması

PARSE-WIP-01.json67a353... gerçek yazar ölçümüdür:12:13:15.5727160Z,PS7.6.9,ParseFile,error0,AST92. Reviewer Parser koşturmadı. ÖzgünJSON whole-scriptSHA/OSargv/path/outerexit içermez. Değiştirilmeden korunan JSON'a ayrı retrospective addendum JSONdbb7f929.../MDa898df... literaltoolcmd,actualcombinedouterexit0 ve12:12:47ön/12:14:16son aynıWIPbyte tanığını bağlar. GeçmişOSargv/exepath unknown; sonraki mevcuttool-shell ölçümü geçmişsürecin kanıtı sayılmaz. Bağımsız92extenthash eşliği exactWIP bağını destekler; eşzamanlıParseFileSHA veya yeniParser ölçümü diye sunulmaz.

**Usul sapması açık:** prompt DOĞRULA4 WIPkapanışısonrası stage isterken yazar önce stage etti. PROCESS-NOTE9cf279... bunu kabul eder; actualseconds ayrı ölçülmedi,Parser12:13:15.572716→STAGED12:14:16.023250 aralığı vardır. STAGED5b135... yalnızizinliPS1/indexblob=disk=WIP/unstagedempty/diffcheck0 bildirir; bu yazar tanığıdır,reviewer yeniGitkoşturmadı. Commitbekliyor. Bu temporal sapma gizlenmedi veya fakeunstaging ile silinmedi; scope/code/runtime genişlemesi olmadığı için kaynaktaolmayanHIGH eklenmedi. Root devamı öncesi freshHEAD/tekpath/index=disk=WIP tanığı gerekir; bu rapor staging sırasını geriye dönük uygun saymaz.

Yalnız immutableWIP statik UYGUN. Root rapor/proof'u gerçekten okuyup benimserse ayrı normalcommit kararı kendisine aittir. KesinP gelince tamkaynak/commit/blob/raw/status bağının ayrı finalhükmü ve exactR4input/operatorbinding gerekir; sonra altı YENİ gerçekRED+independentmeaningreview→yeni exactruntimeinstructionsreview+freshM3preflight→bir boundedCollect. R4normalACCEPTED temsili usul engeli ayrıca açık kalır; kaynak UYGUN veya runtimeGREEN onu otomatik kapatmaz.

Reviewer repo/source/index/ref/queue yazmadı; Git/Parser/producer/native/SDK/gate/RED/test/build/host/HTTP/port/runtime çalıştırmadı. Salt dosya/metin/hash okuması ve bu dışrapor/proof yazımı yapıldı. Bu finaldosya yayınlandıktan sonra değiştirilmeyecektir.
