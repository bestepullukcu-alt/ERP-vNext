# R3 WIP-01 — tam bağımsız statik kaynak incelemesi

2026-11-26. İnceleyen `/root/pvg_s86_r2_review`; istenen inherited/high, fiilî model/effort unknown. **WIP-01 için REWORK:1MEDIUM somut R3offline zaman bağı açığı.** Bu immutable WIP nihai commit değildir. Kaynak değiştirilmedi/çalıştırılmadı. Tam1795satır1–300/301–600/601–900/901–1200/1201–1500/1501–1795 bloklarıyla bağımsız okundu; yalnızdiff incelemesi yapılmadı.

Exact WIP rawSHA `15913516552c6bfc0af7394657eefb0619d2856547562aafedf0eb0b86fd193a`,104213bayt/1795LF/CR0/BOMfalse. Referans P2c77ddc0b14eacbdc6e97379d0bcea039aa7743a0/raw83ad4614ee4f99fb9d825aa833441fae4a33a9310f83622e862a0a936b226345. Proof `WIP-01-STATIC-REVIEW.proof.json` SHA `f06918b51b52318acc8bda2f792936a64b333a495d85a335cb7c22ea32dd299c`.

## WIP-R3-M1 — MEDIUM / R3#4 offline ilk SDK zamanı

WIP01 Check-NativeFolders436–437 yalnız native_folders.finished < processes.sdk.started şartını saklanan completed kayıt için denetler. Check-Session1420–1423 bütün çocuklara genel collector/run penceresi uygular; Check-Observation1454–1457 restore/build komutlarının image/cwd/argv/exit'ini denetler fakat bu SDK çocuklarının native probe'dan sonra başlamasını aramaz.

Somut **kaynak çıkarımı** failuretrace: başka bakımdan geçerli bir completed gözlemde restore_api.started değerini doc.started sonrasında fakat native_folders.finished'dan hemen önce tut; restore_api.finished, sdk.started ve bütün argv/env/raw alanları aynı kalsın. Genel window ve build-command kararı geçer; named sdk.started halen probe'dan sonra olduğundan437 de geçer. Saklanan gerçek ilk SDK başlangıcı probe öncesine kaydığı halde offline NATIVE_FOLDER_SDK_ORDER reddi yoktur. Bu dinamik denenmiş negatif, üretilmişJSON veya gerçekRED sonucu değildir.

Live Start-Child451 NativeReady ile SDK'yı zaten korur; kusur persist→offline aynı “ilk SDK'dan önce” kararıdır. En küçük kapama probe.finished < bütün SDKimage çocuklarının started değeri veya gerçek earliestSDKstart karşılaştırmasıdır. Named sdk adımının gerçekSDK/image/cwd/--version/exit bağı da açık olmalıdır. Yeni ürün, sürekli izleme, kriptografik attestation veya beşinci kapsam istenmez. Root/yazar bulguyu kabul etti; WIP01 korunuyor. WIP02 kapanışı ayrı rapordadır.

Yazarın kendi bulduğu iki Directory.Exists→PlainPath sırası da320–321/345–346 kaynakta doğrulandı: yeni directory metadata sorgusundan önce mevcut canonical/network/reparse guard'ının gelmesi aynı ilk-erişim sınırına uygundur. WIP02 bu sıralamayı ayrıca darca düzeltir; bu not yeni ürün ölçütü değildir.

## Bütün yaşam döngüsü ve korunacak ölçütler

| Ölçüt | WIP01 gerçek kaynak izi / ön statik sonuç |
|---|---|
| Özgün1 tarihsel sourceRED |1534–1551 format/hamartifact/sourcecomparison ortakM/tree kararı;1614–1620 yalnız özgünhashpin sonrası aynı InspectRecord,1622–1649 replay. EskiSHA'ya özel ret yok. Kaynakta korunmuş. |
| Özgün2 fail-fast |704–730 Fetch response hamwrite/pin→aynı CheckSample;1079–1172 DL3→çiftHTTP/Options sırası;1651–1754 Collect ilk-error/cleanup ve sonrakişeritSTOP. Zorunlu gözlem edinildiğinde aynı karar çağrılıyor. |
| Özgün3 dualhost/TCP |606–657 tüm atanmışport veya ownedPID listener kümesi;707–727 Gatewaypeer+own ön/son;1492–1506 iki host zaman/owner bağları. YabancıPID/istek/kill yok; sürekliportyokluğu iddiası yok. |
| Özgün4 offline canonical |1337–1385 tamCollect/runner/test/ikiledger argv+cwd/exit/hamstream/TRX;1386–1431 processset/raw/runwindows;1534–1575 gerçek runnerrecord/manifest/receipt. Yeni native zaman eksiği M1 olarak ayrı açık; kalan korunmuş. |
| Özgün5 ilk erişim path/role |117–175 Full/PlainPath/Outside/Overlap ve rol/tür denetimleri;841–860 yeni privateACL;1310–1315 raw exactpath/hash. Yeni OSdirectory Exists sırası yazar notunda yukarıda. M/P ayrımı ve sourceguard209–233 korunmuş. |
| Özgün6 gizlilik |257–263 tam live sentinel/JWT kontrolü;928–931 AC genel örüntüleri;1317–1335 dört hashedauthsentinel/full devlog;989–1009 BadRef iki tamlog. Newnative yalnız11nonsecret OS/private alanını yazar; auth SessionSettings build sonrasıdır. |
| Özgün7 PID tek fark |630–674 doğruM DLL/CIM/SDK/parent/start/time/loopback dayanak ve tamnesne deepequality sonrası yalnızowner hedefi. Baseline setup hatası geçerliRED değil. |
| R2#1 normal stop |511–530 ilkstopAttempted/aynıhandle tazeCIM/TCP proof;771–794 sonHTTP→request/proof→ilkstopCalled→exit. Yaşamayan ret çocuğuna canlıproof uydurulmaz. |
| R2#2 ilk assertion/cleanup |105–112 typedStopProof;735–769 safe nativeid/firsterror birkez;511–598 stop/capture/content ayrı;1706–1751 attempt ve completionfailure. İçerik SENSITIVE_OUTPUT genelcleanup'a dönüşmez. |
| R2#3 cwd/ocelot |675–692 API SourceRoot/GWgatewaycwd;795–818 canonicalGitLF+rawocelot/fromactualcwd;1416–1419 aynıofflinecheck. |
| R2#4 refusal TCP |963–988 storedsamples/sıra/başarı/owner/boşliste/classification;1108–1128 gerçek polling edinimi. Queryerror ve ilk dolu örnek korunur; sayaç saklananlisteden. |
| R2#5 BadRef |684–691 gerçek4c marker uzunluk/hash;575–576 iki tamstreamdamgası;989–1009 her fullstream ve iki delimsizjoin hash karşılaştırması. Rawref indeks/rapora girmez. |
| R3#1 OS map |313–335 gerçekparent4env edinimi/safe11map;448–483 aynı builder/postExtra eşliği;1386–1431 herchild.env eşliği. Parent env genelpassthrough yok. |
| R3#2 privateprofile |324–334 gerçek AppDataLocal/Roaming oluşturma ve exact11expected private/env;337–356 ortaksaved/livecheck;1728–1735 indeks. Kısa parent gerçekWinAPI kararı yerine geçmez. |
| R3#3 nativeprobe |357–447 pinnedPython -I/-B/-c exactctypes program/GUID/flags0/token0/CoTaskMemFree;nativechild actualrawJSON2result+64bits/expectedpath;NativeReady yalnız validasyonsonrası.1651–1697 Callpath privateenv→probe→SDK. |
| R3#4 persist/offline |487–503 ownedPID/parent/start/image/cwd/argv/env, FinishChild rawstamps,920–921 livedoc,1728–1735 savedmap/native. Tekprobe processset1401–1404;commonCheckNativeFolders1434. İlkSDKorder M1 eksikliği nedeniyle bu bağ WIP01'de kısmi. |
| W1/W2/v3 |İlk normalStop/stopCalled retry'da ezilmez; exit metadata streamcapture başarısından ayrı tutulur; native first ErrorRecord gerçekphase/güvenliid ile, cleanup ayrı kalır.5E3/yalnızOptionsE4,exact209TRX/iki knownfailures0/Options6ad11reference,route4 ve gerçek M/P ayrımı korunmuş. |

84existing functionspan'ın79'u P2 ile text-byte eş, değişen5 Start-Child/Live-Document/Check-Session/Check-Observation/Collect;7newinternalfunction. Bu bağımsız text-span karşılaştırması tamokumayı destekler, PowerShell AST/test değildir. Make-Builds819–840 ve SDK/API/GW cwd/argv, helper/AC semantiğini taşıyan eski karar fonksiyonları korunmuştur. Üç eskihelper,pack,runner/ledger,API/option-set/ocelot sabitM kaynak pinleri proof'ta.

R3actualWinAPI başarısı, SDK restore,6yeniRED veya runtime ölçülmedi. YazarWIP01.json Parser7.6.9/errors0 aynıSHA'yı bağlar; ben Parser çalıştırmadım. WIP01 için sourceREWORK, aynı yetkiliR3 içinde precommit düzeltme geri bildirimidir; yeniWP/R4 veya yeniinsanonayı gereği çıkarılmadı. WIP02 ve kesinfinalP için ayrı hüküm gerekir.
