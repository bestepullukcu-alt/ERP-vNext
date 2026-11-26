# R4 runtime talimatı — bağımsız kaynak, rol ve yalıtım incelemesi

2026-11-26; inceleyen `/root/pvg_s86_r2_review`; istenen inherited/high,fiilî model/effort unknown. **UYGUN — aşağıdaki exacttalimat ve düzeltilmiş dışoperatör için source-only görüş; açık CRITICAL/HIGH/MEDIUM/blocking0.** Bu executionGO,actualnativepreflight/SDK/Collect başarısı veya kabul değildir. Rootayrıbenimsemesi vehemfreshsourcehemnativeönkoşullarısonrasıboundedGOgerekir.

## Değişmez girdiler ve tamokuma

| Dosya | ActualrawSHA256 / bayt |
|---|---|
|R4-RUNTIME-INPUTS-v1.0.json|b44cac1073b6e1af9c302883a4692c49a40ad1ac67e86566294c337a50f22ec8 /9626|
|R4-RUNTIME-INSTRUCTIONS-v1.0.md|09fc68517ef1b470b5d5603f6baf4c6b7d792647e500fb9edcb5d22be1455f08 /8544|
|V/run_r4_runtime.py düzeltilmiş|bbc7f05ae04aebe773364110dcfbbd103eed4b32d5c872a5d416b3cbd3d7b9a2 /5993|
|V/r4_runtime_source_preflight.py|a9683f352529e503dd715c63afbe69a110c7d250bc0dc9a143daa729cdf10934 /5679|

Bu dört dosyanın TAM metni okundu; operatörün önceki3cbe.../5009bayt43satırlık metni ve yeni60satırı ayrıca tam karşılaştırıldı. Eski exactdosya E/R4-RUNTIME-OPERATOR-DRAFT-01.py'de korunur. JSONveMDdeğişmedi. `R4-RUNTIME-INSTRUCTIONS-REVIEW.proof.json` SHA `aa6d07be8e5fa8a9eeb2a7d945708a978f5bf661b197187e517af626cd83cc1c` actualpinler,tam32runnerargv,6capture/receiptbağı,source-callpath,bulgukapanışı ve ölçümsınırlarını taşır. Hiçbirbuhelperçalıştırılmadı.

TalimatınR3paragrafı retainednativeyöntemi anlatır,currentP3değildir:MD5+35 veJSONP/H açıkça P4edb7fc2cb3e9338e5f5e4d708249e9a3c4368a66 /blob b1263ecddc4cbf136e8fe68c0ea1feff83c3266f /raw2ff1369e497f4ddd14afc8ba316365dd8df44c7c5ddcf598b619fdedc113fcba der. ExactM22d30cc75b75215c6efc3094cebe0ef9c0c470b6/tree4065b3e81dc01e8db8c4be608ad0c9fd5888aeb5/packd208/runner37bd sabittir. EskiM1/M2failurelarıveR3native+7SDK0/2b15kanıtı yeniR4GREENsayılmaz.

## Source, argv ve rol

JSONrunnerargv32eleman,pythonpinned -B scripts/run_record.py run --out docs/records/audits/2026-11/pvg-s86-rev22-verification-01/run-r4-20261126-01 -- ardından25elemanpwsh-NoProfile-NonInteractive-File physicalPscript -ModeCollect ve tümSourceRoot/ProducerRoot/P/H/out/private/ref/cache/receiptyollarını sourceCanonicalCollect1346–1351 ile aynı sırada taşır. SourceRootveactualcwdM3verification-r4checkout'tur. ProducerRoot ayrı frozenwriterR4checkout;Rootyazarkoduna dokunmaz,yazarSTOP. PSCommandPath224guard'ı physicalP/auditPS1'i ister;externalEcandidate yalnızincelemekopyasıdır,executionyeri diyezorlanmaz. Parent/currentcollector argv1352–1366gerçekCIM'den yeniden eşlenecektir;runrecordMkimliğinePyapıştırılmaz.

PLANv3b4a032...veCT-VERIFICATION-ROLE-REVIEWadd5fd...yeniden tamokundu:aynıapprovedv3altındaRootayrıbirfixed-tooloperatörüdür,authorayrı;reviewersource/verbatimraw/ACkararı verir. Rootaynıkendikoşusunubağımsızraporyerinekoyamaz. AyrıyeniürünWP/ekinsanonayıvarsayımıtüretilmez. Normalgatesuccess/staticUYGUN/6REDmeasurementveactualCollect/kabul birbirindenayrıdır.

Gerçek6RED12:27:36.246264–12:27:43.580540 veSUMMARY1e47f298...b44JSON'daki her6capture/receiptSHA/path/code/assertionla yenideneşlendi. E/R4-PHASE0-INDEPENDENT-REVIEW.md74c927.../proofd865...meaningUYGUN; eskiR2/R3proofyenidenetiketlenmez. ProducerCollect1672ConfirmPhaseZeroaynıP/H/M/tree/inputhash/comparison/retmantığını tekrar oynatır;6receiptUTCcollectbaşlangıcındanönceolmalıdır. AltıhedefREDgerçek2b/6bve209runtimePASSkanıtıdeğildir.

## Tekdeneme, firstfailure ve dışoperatörMEDIUMkapanışı

İlkoperatör3cbe...lines40–42'de gerçekrunnerwaitsonrasıstdout/stderrveyascriptreadOSErrorcatchdışındaydı;capture43'eulaşılmadan gerçekexit/PID/argv/UTCkaybolabilirdi. SomutMEDIUMRoot'aerkenbildirildi/kabuledildi. Bu producerkaynakdefekti/yeniWPdeğildir;dışmetadataorchestrationdarhata-yolukorunumudur.

Yenioperatorbbc7...38'e kadarbyteeş.39safeprimitivecaptureöncekurulur;41–43existsprobe,44–48herstreamread,49–51sourcepostreadayrıtryile safe stage/type/nullablepin kullanır.52–53ilkoperator_error ezilmez;55–59CreateNewcapturepersistdenenir. Persistarızasında dosyavariddiasıyok:60gerçekcapturemetadata(toolstdout)veexitnonzero korunur. Koşufailedçıkışkodu varsaaynıkodkalır;outer0olsaoperatorerrornonzeroSTOPverir. Retry/kill/üreticidüzeltmeeklenmedi;JSONMDargv/env/Native/SDKsırasıdeğişmedi. Bu sourceclosure'dır,dinamikIOsabotajtestiveyahostrunyapılmadı.

Operator7–31 actualpinnedJSON+RootGO/P/H/operationalfalse/publicationfalse/sourcechangesfalse,M3outabsent/privateempty,21envmapping/localGitHEAD/tree/clean,6capture/receiptSHA veçıktıcaptureabsence kontrol eder.32–37 tek gerçek Popen/actualPID/wait/stdout-stderrCreateNew;sonrakiartifactkayıtlarıMrunner'dan gelir. Outer0 yalnızrunnerkaydıyazılmışolabileceğianlamındadır;MD31run-record.exit0→gerçekMrunnerverify→samePfullargvEvaluate→independentrawACreviewister. Operator0otomatikGREEN/kabulsayılmaz.

## İzolasyon, paths ve pending preflight

M3yenioutM/audit/run-r4-20261126-01,privateParentV/s86-private-r4-01,derived s86-run-r4-20261126-01;referenceTRXE0/CI-IMPACT/pvg-api.trx SHAeb794...veexistingcacheC:/Users/epenc/.nuget/packagesayrırollerdir. MD9freshbinobj/out/private/path/reparse/type/ACLkontrolüister. Producer117–175/209–247aynıcanonical/local/network/ADS/reparse/overlap/sourcepinleriniactualinvocation'dayapar. NewPrivateRun850–869actualowner-onlyprotectedACLkurar;parentACLkorumalıbayrağıtrueölçülmüşvarsayılmaz.

Sourcepreflighthelpera968...tam51satır:input/MDCLIhash→localGitM/P/clean/onlyallowedpath/blob=disk→runnerGitLF37bd→ignoredallbinobjabsence→localnoReparseroles/freshout/private/6receipt→SDK/Python/pwsh/refbytepins+existingSDK8.0.428directory/packcanonicalLF→6capture/receiptpins→28directcachearchiveSHA512/nuspec/metadataavailability→CreateNewguardedresult. Bu yalnızavailabilitypreflight'dır;transitiverestorebaşarısıdeğildir. SDK--version/list/nugetlocals/WinAPI/CIM/TCP/host/test/HTTPçağrısıyoktur;standaloneSDKekadımıyok.

Reviewed3ec2...childenvpreflightaynı21COUNT/KEY/VALUEnamegrubunu yalnızcopy'dençıkarır;actualinitialnames/COUNT10/remoteKEYnames/remainingGITnames eşlenir. SecretVALUEprintkaydetmeyok;globalenv/config/Gitguard/source değişmez. FutureenvfarklıysaSTOP;bu incelemeguardiçinenvironmenttaklidiüretmez.

MD11freshnative ownCIM+5000/5011TCPquery+parent/receiptACLgerektirir. **BunlarınR4actualpreflightsonuçlarıhenüzsunulmadı;buradaPASSölçülmüşdiyeiddiaedilmez.** Rootsonandaactualsourcepreflightveaynıauthorizednativecontext/CIM/TCP/ACL/hash/cleanout/binobj/cachetanıklarınıokuyupayrıboundedGOverecek. R3prototype/.NET10/oldnativeözetiyeniCollectiçinkendiHRESULTkanıtıdeğildir. Emptyportanlıkbirörnektir;futurecontinuousabsencegarantisiyok.

Collect1704InitializeChildEnv→1705actualpinnedPython-I-B-cWinAPIprobe→1706MakeBuilds;NativeReadyStartChild460ve391–448ortakcheckerikiHRESULT0/privatepath/bits64/env/raw/processbağınıister;offline439–446HERSDKimagechildstart>nativefinished. İlkrealSDK--version828–831buvalidasyondansonrakendiCollect'indedurur. Mevcut8.0.428directory/filepinifreshhostversionkomutuçalıştırılmışgibisunulmaz.

## v3 darşerit, gizlilik, cleanup ve sonrakikabul

Yalnız5E3+read-onlyOptionsE4;5000/5011loopback,sentetiktemporaryJWT/tenant,offlineemptyNuGetfeed+existingcache,newcleanfreshbuilds;Mongo27017/sharedAuth/realcredential/grant/adapter/seed/tenantrecord/işletimverisiyok. OSnetworkblock/firewall/WSL/container/image/SDKinstall/downloadyetkisiyok. Scopefailolursadurnewsourcefixyapma. HTTPproxy/cookie/redirectkapalı,actualown+peerCIM/TCP/handle/doğruDLL/cwd/argvileherörnekbağlanır.

DL3retleri→selected209TRXidentities/Passed/sıfırskip+rawvesanitizediki known_failures0→dörtactualroute→DL8anon401equalbytes→darOptionsdualidentitytenant/200exact3members/order/controlledmissingdifferenttenant/reservedPUT404sırasıaynısource'ta. Options6isim11referencerunfullsuiteyeniölçümsayılmaz. R4fixactual2bVE6bsharedfixedfivekararınıgelecekboundedCollectgerçektengeçmelidir. İlkmandatoryfailure1715sonrakilane/HTTPaçmaz;ownedhandles/tazeidentityilecleanup,firstassertionvecleanupayrıattempt1745–1749,completionfail1753–1760korunur;RootdışarıdanPID/portöldürereksonucuGREENyapamaz. SonrecordedPID/finalports/privacykalıntılarıgerçekçıktıdanincelenecektir;hamsecretsdarprivateACL'desaklanıryayımlanmaz.

Sonucaçıklığı:outerrunner0≠child0;child0+verify0+samePEvaluateofflineconsistency+raw/TRX/ikiledger/HTTP/CIM/TCP/gizlilik/cleanup/ACindependentreviewgerekir. EskiACCEPTED6veDL12IN_PROGRESS/M1M2failurelarıkorunur;MrunPproduceracceptancerecordyerinegösterilmez. R4normalACCEPTEDrepresentationusulengelihâlâaçık;productACödünç/moduleetiketbypass/normalgatekapamayok. WPDone/parentINTEGRATED/ModuleDONE/push/PR/mainmerge/yayınkararıçıkarılmaz.

Reviewer yalnızdosya/metin/hash/JSONokudu,buikiimmutablefinaldışraporuyazdı. Hiçbirscript/Git/producer/Parser/native/SDK/gate/RED/test/build/host/HTTP/Collect/Evaluateruntimeçalıştırılmadı;repo/index/ref/queue/sourceyazılmadı. Bu finalrapor/proofsonradandeğiştirilmeyecek.
