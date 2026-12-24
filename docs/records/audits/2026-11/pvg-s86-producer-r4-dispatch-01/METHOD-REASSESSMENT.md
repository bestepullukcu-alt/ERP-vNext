# R4 yöntem yeniden değerlendirmesi — dependency-code ortak kararı

2026-11-26. Bağımsız inceleyen `/root/pvg_s86_r2_review`; istenen inherited/high, fiilî model/effort unknown. **UYGUN — tek dar yöntem önerisi:** aynı izinli PS1'in Check-Refusal ortak2b/6b kararında parsed actual listeye casefold bakımından ayrı ad ve beklenen mevcutbeşliye açık script-scope bağ. Bu yöntemraporu resolvedCTkararı,formalHIGH/normalgate0,kodGO veya yeniP/kabul sonucu değildir. Root kaynakları okuyup çözümlenmişexactR4kararını ayrıca sahiplenmelidir.

[R4-METHOD-REASSESSMENT.proof.json](R4-METHOD-REASSESSMENT.proof.json) SHA256 `a5f552a0402485fa615bd1292b6662a0c839b836ba3ed7f95476802ea4c146a5` frozenkaynak/authorreports/26location/4Codesreference/yönetişim/evidencepinlerini taşır. Kod/Parser/producer/SDK/native/restore/build/test/Git/gate çalıştırılmadı veya repo/ref/source değiştirilmedi; yalnız saltokuma/hash/metinkarşılaştırması ve dışmethod/addendumproof yazıldı.

## Somut neden ve en küçük çözüm

FrozenfailedP3 f3e5422b1e7741bc0d61329c6eed108b7ba2a737/raw9c4b54bace0d0f1ac18c73d53ed24ebbbe0519560bf52378ee265536ce421965. İlkactualR3Collectchild15/DEPENDENCY_CODE_SET/stage refusal:2b;ürünün doğru5güvenlikodu reddedildi.963 local `$codes`,73 script-level `$Codes` ile PowerShellcase-insensitive aynıisimdir;964 sortedobserved ile localhamobserved'ı karşılaştırır. Sortedactual=fixedcanonicaldoğru;sortedactual=hamMdeclarationorderyanlış. Sıralıyanlışsubset'in aynıpredicate'te selfcompare riski kaynakçıkarımıdır,çalıştırılmışsabotaj değildir. Önceki bağımsız fullstatikUYGUN'um bu eski fonksiyondaki kusuru kaçırmıştı;immutableeski raporlar korunur,artık kapanmışsetkararı sayılmaz.

Değişmeyen v3/DL3A AC8 sözleşmesi **tambeş güvenlikodunun kümesidir**;Mhost logarrayorder'ı ordinal olmak zorunda değildir. Mhost31–38 FIELD/WORKFLOW/EVIDENCE/PERMISSION/INTAKE sırasını tanımlar,250–264 bu sırayı string.Join'a taşır. Eskihelper57 sabitcanonicalbeşli;298–302 actualkodları sort+bağımsızsabitkarşılaştırma ve typenamekontrolü yapar. Nativekodun niyeti budur;ürününbeklenensırasını değiştirmek yeniürünşartı olur ve gerekmez.

Teköneri,iki mevcut satırın bağını darca düzeltmektir:

- Gözlenenparseliste için `Codes` ile casefold eşleşmeyen açık ad kullanılır;örneğin observedDependencyCodes. Yalnız büyük/küçük harfi değiştirmek çözüm değildir.
- Beklenenargüman73'teki mevcutcanonicalbeşliyi **açık script-scope** üzerinden okur. Böylece current/callerlocalcasefold shadow beklenenüye kaynağı olamaz. Global arraydeğerleri değişmez;yenisabitservis/şema/SetVariable-Constant altyapısı gerekmez.
- Existing Same-Strings1264–1268 count veheröğe case-sensitive equality'yi korur. Sıralanmışactual bağımsızfixedfive'la tam eş olmalıdır;eksik/fazla/duplicate/yanlışkod count/elementkararında başarısızdır. Gözlemorder'ı keyfi olmakla birlikte exact üyelik zayıflatılmaz.
- Existingexactprefix/güvenlireason,exceptiontypeadıreddi,ACsurface/secretkontrolleri,hamstream/indexbağı,firstError/cleanup/attempt mekanizması değişmez. Ortakdal hem2b hem6b liveveoffline çağrılarda aynıkarardır.6b bufailedrun'da ölçülmedi,ileridesourcegörüşündenPASS üretilmez.

Bu yöntem yetkili işi somutolarak düzeltir. Operator-only workaround uygun değildir:gerçekhamçıktıyıyeniden sıralamak/değiştirmek gerçekkanıtşartınıbozar;ürünündependencyarray'ını sıralamak ürünscope'una girer;assertion'ıatlamak veya üyelikyerineyalnızcount aramak guard'ı gevşetir. Environment/SDK/WinAPIyönteminiyeniden değiştirmek bu nedene çözüm değildir.

## Salt isim taraması — sınırı korunmuş bağımsız kontrol

Yazar AUTHOR-RUNTIME-01-DIAGNOSIS.md ve NAME-SCAN.md/JSON tamamıyla okundu. JSONrawSHA2ebddbefaf3e4f698caf3bd0484339e428c5df7d6cffd77e8c5185db83c52643. Yazarın73declaredsharedname sayısı kendi regex toplamasıdır;tamPowerShellscope/otomatik/dinamik değişken kanıtı değildir. JSON'daki26hitin tamamının exactP3satırı,spelling'i,enclosingfunction'ı veglobalSiteskaynakları bağımsız dosyaokumasıyla eşlendi;8grubun anlamı aşağıda ayrıca değerlendirildi. TaramaParser/producerexecution değildir.

| Grup | Bağımsız kaynak/callpath sonucu |
|---|---|
| codes |73/963/964/1032 bütün4referans tekrar bulundu.963–964 somut yanlışbinding. Readiness1032 localcodes atamaz veCheckRefusal caller'ı değildir;doğru scriptbeşlisine erişir. LocalCheckRefusalassignment73scriptdeğerini kalıcıdeğiştirmez. Enküçükfix1032'yi veyaglobaldeğerleri değiştirmeyi gerektirmez;regressionokumasında1032korunur. |
| issuer /audience |Token871 explicitparametreleri;CollectPair1162 caller'ın mevcutissuer/audience değerlerini açıkargümanverir,Token874 claims'te kendi parametresini kullanır. Bu bağ kasıtlıdır. |
| path |CLI1778 localinputpathilePathparametreleri/foreach/rolelocal atamaları,fonksiyonlara açık taşınan farklıyolrolleridir.26hitlistesindekipathyerelleri kendi atanmışrol/argümanını okur;mainpath'ı sabitbeklenti sanan somutyanlışkarar gösterilmedi. |
| record |RememberError744 bilinçliErrorRecordparametresidir;Data/Exception alanlarını okur. CLIRecordfile çözümüne dolaylı bağlı değildir. |
| samples |CheckObservation1445 doc.samples bağını alır,offlineHTTP/normalstopkararlarına açık argümanlarla taşır. Aktifglobalmapyerine saveddoc kullanımı amaçlanır. |
| sentinels |CheckObservation1444 savedauthsentinel'ı çağrıbağlamına koyar;CheckAcSurface939 bununlaofflinefullstreamgizliliğini denetler. Offline belgeninmarkerlarını kullanmak burada kasıtlıbağdır. |
| wanted |CheckObservation1497 request-role tablosundan,ConfirmPhaseZero1636 RedExpectation'dan kendi localbeklentisini atar/kullanır. Main1781Redwanted'ına bilinçsizbağ gösterilmedi. |

Başka somutyanlışbinding çıkmadı. Bu sonuç bütünolasıdinamikscope/otomatikvariable için garanti değildir. 8adın/26yerelin toplucayenidenadlandırılması,scopequalifierseferberliği veyahelperrefactor'una gerekçe yoktur. Sadece Codes'unsomutsharedset kararını düzeltmek minimumdur;diğerfonksiyonlarınmevcutbyteeşliğiyeniPincelemesindeyardımcıizdir,tamokumanınyerinegeçmez.

## R4 usulü ve mevcut yetki

SOP28.2:exactfailedcriterion/evidence/rootcause/allowedscope/do-not-change/retest ileayrıreworkpaketi gerekir. AynıkökikiardışıkturdakapanmazsaARCHITECTURE_REASSESSMENT_REQUIRED'dır. **Burada bu eşikkanıtlanmadı:**R3'ü açan Windowsdirectory/nativeSDK nedeniactualnative0+7SDKexit0 ilebuactualrun'da aşıldı;bugünilkdefagerçekte2b'yeulaşan değişikdependencycomparator kusuru,aynıenvnedenininikinciyenilgisi değildir. Dahaeski statikmiss'ler aynıkoşununikiREWORKturu diye sayılmaz.

Buna karşılık kartY1/Y3/Y4(550–560),SOP29.5(1928–1932) veproductionct_queue.py508–532/1251–1267 **numara n>=3** için exactretry'abağlıçözümlenmişkararı mekanikister. Bu R4içindegeçerlidir. CT'nin olası yeni kayıt yolu `docs/records/decisions/2026-11/pvg-mod0230-s86-producer-r4-method-scope-01.md`,tekfrontmatterstatus approvedveyadecided veexact `work_packages: WP-0230-S86-PRODUCER-01-R4` olmalıdır. R3veyaoriginalWPkünyesiR4'eaktarılmaz;path@commit varsaaynıkayıt gerçekcommitnesnesindeboundolur. Dosyavar demekçözümvar demekdeğildir:CTbu somutneden/minimumfix/retainedcontract/retestsınırınıkararabağlar. Bu dışmethodraporu tekbaşına oresolveddecisiondeğildir.

KartY1uyarıncaoriginal/R1/R2/R3sondurumraporlarıkorunur,yeniR4satırı originalproducerWP'yidepends_on'dagösterir. KararçözülmedenR4açılmaz/dağıtılmaz. YeniDoR/keşif/exactprompt/independentHIGH/actualproductionreview-check+normalgate0/CTGO dağıtımusulü gerekir;bu rapor hiçbirini çalıştırmadı. Sonraki yazar yalnızizinliPS1,izinliParserkontrolü/tek normalyerelcommit/freeze usulüyle çalışır;producer/RED/SDK/native/runtime yazaradeğilRootölçücüyeaittir.

Mevcutdoğrudanonaylıv3 veverificationapprovalkararı aynıtekproducer'ın bu kodkümesi ölçütünü uygulamasını kapsar. **Bu minimumfix için yeniinsan kapsam onayı gerekçesi yoktur;v3yeterlidir.** CTresolvedR4reassessment/prosedür şartı ileinsanonayı birbirinekarıştırılmaz. YetkiaynıauditPS1'dir;ürün/test/guard/helper/ledger/CI/pack/domain/ocelot/kural/env/OS/SDKkurulumu/dependencyorder veya yeniAC yoktur. Rootkod yazmaz;ayrıyazar/bağımsızreviewer/Rootoperator-kabulayrımı sürer. Eski6ACCEPTED/DL12IN_PROGRESS veoperationalruntimefalse/yayınkapalılığı korunur.

## Yeni P ve yeniden ölçüm sınırı

1. KesinnewP'nin tümkaynağı özgün7/R2beş/R3dört/W1W2/v3 ilebağımsızincelenir. ChangedfunctionyalnızCheckRefusal darbağı;unchangedhelpersource/functionspan karşılaştırması yardımcıdır. Safebeşli73/readiness1032/Sort+count/type/gizlilik,liveveofflineshared2b/6b actual→persist→karar bağı açık doğrulanır. Bu HIGH kapanmadanstatikUYGUNverilmez.
2. YeniP/H'ye R4freshinputmanifest+receipt+observations atanır. M3 Rootappile `C:/Users/epenc/.codex/worktrees/pvg-s86-verify-r4/ERP-vNext-git` yolundahazırlanıyor;şuankidetached/sourcecheck/runnerLF hazırlığı tamamlandı/cleanHEADölçüldü diyeiddiayok. Hedefkaynak aynıM22d/tree4065/rev22d208/runner37bd'dir. PIDfixture'dakiyalnız6M2→M3DLL/CIM/identitypathalanı rebound,baselinecandidate yalnızowner15000→15001 farkı korunur;diğer3fixtureve2historicalinputhamlarıdeğişmez.
3. SameyeniP'de6gerçektargetREDyenidenkoşulur;actualargv/rawexit/stream/P/H/M3/inputhash/receipt/comparison veanlamayrıincelenir. P3altıRED'inewPmakbuzusayılamaz. Bu6REDdependency-code2b/6bbranch'ınınbütünbaşarılarınıölçmez;bugkapanışıstatikexpectedbindingveyeniboundedCollect'tekiactual2bve6bölçümleriyleayrıcaokunmalıdır. YeniürünAC/7'nciuydurmaREDşartıeklenmez.
4. Ancakgerçek6REDsonrasınewexactruntimeinstruction/source-isolationreview;freshM3HEAD/tree/status/runner/tool/hash/binobj/out/private/cache/ACL/actualCIM+TCPpreflight. Native/SDK4bağıyenidenactualnewPCollectiçindeölçülür;Rootprototype/P3SDKsuccessaktarılamaz. StandaloneSDK/localsönadımıeklenmez,ilkSDKNativeReadysonrasıdır.
5. TekboundedactualCollectvefirstfailpreserve;başarıvarsayılmaz. Başarılıysaactual209kimlik/Passednoskip/raw+sanitizedikiledger/HTTP/route/Options/firsterrorcleanup/privategizlilik/actualfinalPID-TCPveACbağlarıayrıincelenir. Verify0ilechildexit0/semantikGREENayrıdır. İlkzorunluhatadansonrakişerit açılmaz;failedM1/M2/private/out/DLL/ilkhamrecordlar olduklarıgibikorunur. Aynıout/privateyenidenkullanılmaz.

R3failureaddendum ayrıyazıldı:actualMrunnerverify0 child15'ikorur;11:20:31Zfreshnativepost15recordedPIDnone+ports[]/nokilldir. Bu,cleanup'ınkararlısonsnapshotınıdestekler;failureHIGH'ıkapatmaz. R4ölçümP/HEAD/branch/pack/prompt/queuepinleri henüz yeniCTpaketlemesinde kesinleşecektir;buradaGate/require/dispatch/implementation/runtimeGO veyaACCEPTEDüretilmedi.
