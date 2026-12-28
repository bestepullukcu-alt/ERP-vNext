# R3 gerçek koşu01 — bağımsız başarısızlık sınıflandırması

2026-11-26. İnceleyen `/root/pvg_s86_r2_review`; istenen inherited/high, fiilî model/effort unknown. **FAILED / GREEN DEĞİL.** İlk durma nedeni exact P3 üreticisinin dependency-code kümesi karşılaştırmasındaki **HIGH kaynak kusurudur**. Native/SDK ortam onarımı bu denemede kendi sınırında gerçekten ölçüldü; tümE3/E4/ACbaşarısı çıkmaz. Kaynak/üretici değiştirilmedi,Collect/producer/verify/SDK/native/test/HTTPtekrarlanmadı.

P f3e5422b1e7741bc0d61329c6eed108b7ba2a737/raw9c4b54bace0d0f1ac18c73d53ed24ebbbe0519560bf52378ee265536ce421965;M2actualM22d30cc75b75215c6efc3094cebe0ef9c0c470b6/tree4065b3e81dc01e8db8c4be608ad0c9fd5888aeb5. WorkerPS1 disk immutablefinal ile aynı9c4baytlarında kaldı. Yeni Git/ref ölçümü yapmadım. Failedout=M2/docs/records/audits/2026-11/pvg-s86-rev22-verification-01/run-r3-20261126-01;private=V/s86-private-r3-01/s86-run-r3-20261126-01. Bu dizinler/ilkfailure korunur.

[R3-RUNTIME-01-FAILURE-REVIEW.proof.json](R3-RUNTIME-01-FAILURE-REVIEW.proof.json) SHA256 `709282c29b8c4ba2231c7859db011bbe8105423974b3a506c99fa7e43f7feebe`. Proof gerçekcapture/record/argv/artifact/index/raw30dosyapinini,actualnative ve7SDKprocessini,DLLdamgalarını,safe2bkodprojeksiyonunu,CIM/TCPnormalstop/refusalsample bağlarını taşır. Ham signingkey/token/authsentinel değeri kopyalanmadı;2blogunun yalnız beş güvenli dependencycode'u raporlandı.

## Gerçek kayıt/çıkış ve ilk hata

Actualoutercapture11:15:35.542926–11:16:35.503860UTC,runnerPID12464,exit_code0/operator_errornull. Bu0 runner'ın kaydı yazmasıdır. Canonicalrun-record-v1.json SHA256 `604d6bc329357822617677836eda05fd646f3a4c00ad92003e1e5db232798399`,2578B,**child exit15**. Sourcecommit/tree/tool37bd/cwdnokta/out/childargv exactruntimeJSONdb63 ile eş. CollectorPID26952,parent12464 ve tüm13çocukparent26952. Collector/run/childstart-finish pencereleri gerçekouterrun içine bağlanır;recordUTCsaniye hassasiyeti ayrı tutulur.

Recordartifactleri tam attempt-index66348B/d4f85ba5c2891444e1c50ca1d00d63eefc9feea335fdcfb811adc7ce7281737c,stderr42B/fcca0f3bc359fac33d0aa72342cefbca40f6033e65f84e5e220e33b0fc8a031a,stdout0B/e3b0c442…;diskhash/boyları birebir eş. stderr yalnız `S86 DEPENDENCY_CODE_SET exit=15 line=112`+CRLF'dir. line112 typedthrow satırıdır. Attempt firstError tam `{code:15,assertion:DEPENDENCY_CODE_SET,stage:refusal:2b}`;cleanupErrornull,finalListeners[]. Evidenceindex/filteredTRX yok;outtaki4dosya(record+3artifact) dışında ekdosya yok.

Mrunner106–160 yalnız cleanHEAD'de başlatır,sameHEAD/outside-out kontrolü sonrasıchildexit'i kaydeder ve kendi0'ını döndürür. verify_source194–241 integerchildexit'e0zorunluluğu koymaz;15'li gerçekfailedrecord doğru canonicalfailure olabilir. Burada actualsource/manifest/byte bağını dosyadan karşılaştırdım,üretimverify aracını koşturmadım. Root'un ayrıactualverify ve freshpostPID/TCP kaydı bu raporun ilk yazımı anında ayrıbeklenen tanıktır. Verify0 gelse bile child15 veyaGREENkararı değişmez. Başarılıcompletedrecord isteyenPInspect1545–1547'ye bufailedrecord'uGREENdiye okutmak doğru değildir.

## R3-RUNTIME-F1 · HIGH — `$codes` / `$Codes` yerel gölgelemesi

KesinP3 üstseviye73'te beklenen sabitbeşli ordinal sıradadır. Check-Refusal963'te `$codes=$body.Substring(...).Split(',')...` ile parsedenhamliste atanır. PowerShell değişken isimleri case-insensitive olduğundan `$codes` ve `$Codes` ayrı isim değildir. Fonksiyon yereli aynıisimli scriptbeklentisini gölgeler.964'teki `Same-Strings @($codes|Sort-Object) $Codes` bu nedenle **sıralanmış actual** ile **yerel ham actual** listeyi karşılaştırır;script73'teki sabitbeklenen listeye ulaşmaz.

Actual2b api_2b.out0B,api_2b.err1237B/SHA256 `98dd062e581a08519b33990c8f52e47c4569a87a8380c2552abf3a68488cb67d`. İki tamstream gerçekbytes okundu;err6satır,ilkUnhandledInvalidOperationException doğru güvenliprefix'i ve yalnız aşağıdaki kodları taşır:

1. PVG_DEPENDENCY_FIELD_SECURITY
2. PVG_DEPENDENCY_WORKFLOW_GATE
3. PVG_DEPENDENCY_EVIDENCE_LINK
4. PVG_DEPENDENCY_PERMISSION_GATE
5. PVG_DEPENDENCY_INTAKE_STORE

Bu **kayıt sırası**,M PvgServiceApiHost.cs31–38'deki RequiredDependencies dizisinin aynısıdır.250–264 missingkaydı aynıarray'den Select/ToArray ile üretir ve string.Join ile korur;ürün burada ordinal sıra vaat etmez. Beşli sıralanıncaP73'teki beklenen Evidence/Field/Intake/Permission/Workflow kümesiyle tam eş olur. Mhost'ta yeni dependency veyaürüngresyonu yok;yanlışsecret/typeadı da actualexceptionbody içinde yoktur. P964 ise sortedlisteyi hamField/Workflow/...listesiyle karşılaştırdığı içinfalsefail15vermiştir.

Eski değişmeyen Bashhelper57 ayrı DEP_CODES_SORTED sabitini kullanır;298–302 actualkodları `sort` edip bu sabitle karşılaştırır ve ayrıca typeadı reddeder. Nativeeşdeğerinin kaybettiği semantik exactset karşılaştırmasıdır. Ortak503health1d de aynı doğru beşliyi almış ve globalbeklentiye göre geçmiştir;CheckRefusal'ın lokalismi farklı davranışın nedenidir.

Aynı kusurun ikinci sonucu **kaynak çıkarımıdır,çalıştırılmadı**: yanlış/eksik fakat zaten sıralı güvenlikod listesi bu predicate'te kendi kendisiyle eş olabilir. Ayrı sabit üyelik/kardinaliteye bağlanmadığı için HIGH,kuralınfailopen tarafı da vardır. Gerçekkoşuda gözlenen kısım doğruürünçıktısınınfalsefail'idir;yanlışkodlu canlıhost veya sentetikacceptedJSON üretilmedi.

Bu fonksiyon P2'den R3'e byteeş taşınmıştı. Önceki tamstatikincelemelerimde `$codes`/`$Codes` casecollision'ını **kaçırdım**;o UYGUN'lar bu kusurun kapanmışkanıtı sayılmamalı. Gerçekçıktı yeni somut kaynak açığını ortaya koydu. R3env/native onarımının tekrartez bozulması,R1'in eski beş kanıt açığı veyaürünAC değişimi değildir. Aynıkökikiardışıktur/Y3eşiği bununla otomatikkanıtlanmaz;gerekliyenirework/yöntemkararını CT usuleuygun ayrıca sahiplenir.

En küçük gereklikapama aynıizinliPS1'de ayrıştırılmış actualliste ilebeklenenliste için **farklı isimler ve açık script-scope beklenti** kullanmaktır;exactcount+sortedmembership,type/disclosure/prefix kontrolleri korunur. Ürünlogunu/RequiredDependencies sırasını değiştirmek,hatayı atlamak veyaSetkararını zayıflatmak çözüm değildir. Burada kodfix veyaGO verilmedi. YeniPgelirsefullstatic,aynınewP'de6RED veexactruntimeinstruction/freshortam zinciri yeniden gerekir.

## Gerçekte ölçülen native/SDK onarımı — sınırlı sonuç

Actualnative_folders PID29820,parent26952,11:15:41.1893192→41.3146122Z,exit0;privatecwd,pinnedPython/exact-I-B-cargv. HamJSON/twoGUID/flags0/token0/64bit/envmap=savedmap;Local/Roaming HRESULT00000000 ve exactexistingprivate AppDataLocal/Roaming yolları actualolarak var. NativeoutJSON=attempt.nativeFolders,stderrboş ve rawhash/boyları eş. Parentprototype/.NET10 sonucu kullanılmadı.

| Adım | ActualPID | UTC start→finish | Exit |
|---|---|---|---|
| SDK --version |29656|11:15:41.6771822→41.9187224|0;raw8.0.428|
| restore_api |33092|11:15:42.9610929→46.0676732|0|
| build_api |30952|11:15:46.1970996→11:16:02.6696441|0|
| restore_gw |13104|11:16:02.7609804→05.3128558|0|
| build_gw |20400|11:16:05.4026735→13.3032222|0|
| restore_tests |30132|11:16:13.3825542→16.1203087|0|
| build_tests |19164|11:16:16.3291407→24.8643073|0|

BütünSDKimagechildren native.finished sonrasında;cwdM2,exactofflineargv/emptyfeed/privateNuGet.Config/cache bound.30rawindexedfile'ın tamamı gerçekbytes okundu/hash-boyu karşılaştırıldı. YeniAPI110080B/72195ed9660a943b9eacd6ab8c570222db3903328852033b914352c6c5688d81;Gateway56832B/94ce1bf2bf0e0562eed0b305038b1ed2aaa13866ecfd1fbcc047b083868b75c6;tests635904B/ee2ec46eae436ae8617a953af713d17783322af79a19446ed8adbe7d39a37e9c damgaları mevcutDLLbytes ile eş. Önceki PROGRAMFILES/nullpath1 ve nativeknownfolder önkoşulu buactualrun'da başarıyla aşılmıştır;çevreselbaşarı tümE3/E4'e veya geleceğe taşınmaz.

## Kısmi şeritler, ilk hata ve temizlik

Actualsample'lar yalnız1a,1b,1d,3d,2a,2b. Health1a200live/1b200ready/1d503not-ready-fivecodes/3d200ready,boundedlocaldev/nonoperational cevaplarıdır. APIdev/noAdapters/padded gerçekten M2DLLilebaşladı;normalstoprequest→tazeproofsample→ilkstopCalled→actualexit zincirleri sıralı. ProofPID/CIMparent/start/SDK/DLL ve127.0.0.1:5011ownedlistener alanları ochild'la eş;normalstop nestedstopCalled alanı korunmuş. Üç normalchildexit-1,ownedtermination kaydıdır;başarısızstartupret sayılmadı.

2a ve2b actualstartupchildexit-532462766,süre<1s;beklenengüvenlirefusalmetni vardır. 2aTCPquery2(adet1alive/1after-exit),2bTCPquery1straddled-exit;hepsi success=true/rows=[]/assigned5000,5011+ownedPIDscope,saklanmışgerçekzamanlıörnek. Bunlar tümzamandayokluk veya sürekliizleme değildir. 2b childzatenbitmişken yaşayan normalstopproof uydurulmadı.

CheckRefusal2b semantic15'te durduğu içinrefusal sonraki3a–6e,filteredtest/TRX/ikiledger/Gatewayhost/DL8/Options süreçleri yok. Processset yalnıznative+7SDK+5API=13;Gatewayhost/filteredtest/knownfailures child yok. 2b'den sonrafailfastüstcatch/finally,ilkDEPENDENCY_CODE_SET/stage korunarakattempt-index'e yazılmış. cleanupErrornull/finalListeners[] kayıtları temizlik yolunun ayrı kaldığını gösterir;freshpostPID/portgerçekRootölçümü bundan ayrıincelenmelidir. Sızıntı/cleanup/tamACGREEN veya209testPassedbuçıktıdan çıkarılamaz.

İlkfailure,record/attempt/rawprivate,DLL/buildçıktıları veeskiM1 arşivi korunmalıdır;aynıout/private'da tekrarkoşu yapılmaz. Bu rapor başarısızölçümü sınıflandırır ve kaynakREWORK gereğini bildirir. Eski6ACCEPTED/DL12IN_PROGRESS değişmez;successorAC,queuePASS,modülDONE/operasyon/push/yayın yetkisi yoktur. İnceleyen yalnızsaltokunurfile/JSON/hash/metin ve dışrapor/proof yazımı yaptı;ürün/guard/P/M/ref/queue değişikliği veyaactualruntime/producer/verify/native/SDK tekrarı yoktur.
