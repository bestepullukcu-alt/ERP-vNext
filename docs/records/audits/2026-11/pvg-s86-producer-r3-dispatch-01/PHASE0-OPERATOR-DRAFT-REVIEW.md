# R3 Faz0 operatör taslağı — bağımsız kaynak ön incelemesi

2026-11-26. İnceleyen `/root/pvg_s86_r2_review`; istenen inherited/high, fiilî model/effort unknown. **UYGUN — yalnız bu exact orkestrasyon taslağı ve aşağıdaki future preconditions için; açık somut blocker0.** FinalP3 henüz yoktur. Bu yeni P arayüz onayı,6gerçekRED, semantik kabul, normalgate veya GO değildir. Driver/producer çalıştırılmadı.

Son tam99satırlık dış `V/run_r3_phase0.py` rawSHA256 `d803a60c1b95c42eb799c05c8caf45faf3af073b085ca65f9283218170c8a386`,7692bayt, strictUTF8 ve yalnız ast.parse ile okundu. LF literal'leri gerçek10'dur; konsol/JSON escape gösteriminden kaynak bozulması çıkarılmadı. İlk60b449... ve araa51577... taslaklarındaki bulgular aşağıdaki son kaynakta tekrar okundu.

## Çağrı ve kaynak pinleri

Exact sys.argv sayısı3 (driver+P+H) zorunlu; P40hex/H64hex, eskiR2c77 P doğrudan reddediliyor. Bu tek başına verilen P'nin bağımsız incelendiğini kanıtlamaz: Root finalP3 fullstatic+kesininputreview+adoption sonrasında exact P/H'yi vermelidir. Önceden hazır metadata HEAD677'nin “yeniP” sayılması veya R2statik/RED'in aktarılması yoktur.

M2 `C:/Users/epenc/.codex/worktrees/pvg-s86-verify-r3/ERP-vNext-git`, M22d30cc75b75215c6efc3094cebe0ef9c0c470b6/tree4065b3e81dc01e8db8c4be608ad0c9fd5888aeb5; P checkout ayrı pvg-s86-producer. Future script ilk olarak gerçek M HEAD/tree, worker HEAD==P, iki temiz status, script disk==P Gitblob baytları ve rawSHA==H'yi denetleyecek. Bu inceleme o Git komutlarını çalıştırmadı; gelecekteki önkoşullar kaynakta okundu.

İncelenmiş childenv kaydı `R2-CHILD-ENV-PREFLIGHT.json` rawSHA3ec2f524fd5e8d293d5751ad56f78d5b9041dfa794e3d18932e72f4e5fcf4d58 gerçek dosyayla tekrar eşlendi. Driver buSHA'yı, initialGITisimlerini/COUNT10/remoteKEYisimlerini ve tamCOUNT+KEY0..9+VALUE0..9=21 setini pinliyor. Yalnız environment kopyasından bu21isim ayrılır, remainingGIT_PAGER eşliği aranır. SecretVALUE değerleri yazılmaz; global config/env değiştirilmez. Yeni yasak override veya beklenmeyen environment farkı setupSTOP'tur, RED değildir.

R3 input manifesti3f5e6ccf4aa8adc462491a8db3befa3f9fe8580f47aae084cce350e70e59be02 ve M2SourceRoot; her case'in actualbyte/hash/boyu; fresh-empty receipt dizini bağlanıyor. Historical manifest75633a23d90c15c89ac7c01bab60e84acb36b95fa750e2bc3d91aa387eb7119c ve listedeki gerçek dosya boy/hashleri ayrıca pinli. İki seçilen historical run-record tekildir: DL8-01 eski2398a907.../tree291613.../exit0, DL4D-01 eski2a1185fd.../treea1112a.../exit0. Bunlar R2makbuzu değil dokunulmamış eski girdilerdir; yeni P'nin aynı ortak kaynak karşılaştırmasına gerçekten ulaşması daha sonra receipt/comparison/ham veriyle bağımsız okunmalıdır.

## Altı çağrı ve ilk başarısızlık

| Sıra | Gerçek subprocess tasarımı / beklenen hedef |
|---|---|
| source-e3,source-e4 | Aynı finalP pwsh -NoProfile -NonInteractive -File/Pscript, ModeEvaluate, M/P/commit/SHA/RedCase, gerçek historical Record ve freshReceiptDirectory;10/SOURCE_FRESHNESS. Eski gözlenencommit/tree ile M beklenti ayrımı receipt/comparison'da sonradan okunacak. |
| missing | R3 manifestli inlineJSON;11/MISSING_CRITICAL_OBSERVATION. |
| pid | M2'ye6path alanı yeniden bağlanmış geçerli baseline/adayı;12/LISTENER_OWNER_MISMATCH. Yalnızowner15000→15001; tam yeniP kaynak bağının sonradan doğrulanması gerekir. |
| gateway | İki eş500/aynıbody veri;13/GATEWAY_TWO_401_EQUAL_BYTES. |
| options | HTTP200/geçerliJSON/yalnızson2reportTypes sırası ters;14/OPTIONS_MEMBERS_VALUES_ORDER. |

Case sırası tam altı isimle sabitlenir. Executable ve tüm args listeli subprocess.run ile, shell kullanılmadan M cwd'sinde çağrılır; ek CLIarg sessizce yutulmaz. `-Record` ve `-NegativeObservation` ayrımı doğrudur. Gelecek dosya arayüzü P3'te yeniden okunmalıdır; P2'ye karşı taslak uyumu finalP yerine geçmez.

Driver üretici veya receipt üreticisi değildir: actual P'nin receipt dosyasını okur, yazmaz; success JSON'u uydurmaz. Her child için rawstdout/stderr exclusive yeni dosyalara, gerçek start/finish/argv/cwd/P/H/inputSHA+boy ve actualexit ayrı capture'a girer. Receiptcode/assertion/case/M/tree/P/SHA ve exactcanonical inputpath+boy+SHA birlikte karşılaştırılır. Beklenmeyen setup/parse/source/native/çıkış, yanlışassertion veya receipt yokluğu matchedfalse yapar; ilkinde break olur. EskiR2 altı makbuzu okunmaz; fresh R3receipt ve unique observations dizini kullanılmalıdır.

Spawn/stream open, receipt read/JSON/objecttype ve inputbinding istisnaları safe exception-class+stage olarak saklanır. Gerçek child exit yoksa None kalır, hedefret diye kod üretilmez. Son kaynakta preflightinputboyu `ib` tuple'dan taşınıp reuse ediliyor; hata yakalandıktan sonra `p.stat()` tekrarından capture kaçışı kaldırılmıştır. stream_pin tek gerçek read_bytes ile len/SHA alır; okunamıyorsa safeerror+nullablepin ve matchedfalse olur. Bu hata yollarında mümkün olan gerçekstream/receiptbyte/hash korunur; ilkoperatorerror ezilmez. Capture ve SUMMARY ardından durma kaynakta açıktır. Capture dosyasının kendisi yazılamazsa disk/I/O arızasının başarı veya mevcutcapture diye sunulması mümkün değildir; Root dış komut capture'ı/gerçek kısmi dizini koruyup incelemelidir.

SUMMARY matched6 olsa bile `independent_meaning_review_pending=true`: gerçek6targetRED anlamı ayrıca incelenmeden runtime açılamaz. Receipt kodunun ve driver matched bayrağının tek başına canlıGREEN veya AC kabulü olmadığı doğru biçimde korunmuştur. İleride aynıobservations diziniyle sessiz yeniden deneme yok; ilkfailed run/dosya korunur ve yeni dizin/manifest bağları ayrıca hazırlanır.

## Ayrı P kopyası yorumumun düzeltilmesi

İlk okumada PLAN38'deki “ayrı salt okunur kopya” ifadesini mutlaka dışE'deki tekPS1 dosyası diye yorumlayıp workerpath'i blocker bildirdim. Bu ek zorunluluğu **geri çekiyorum**. Metin E klasörü veya tekdosya yerleşimi şartı koymuyor. Onaylıv3 ayrı temiz M ile sabit P ayrımını, P Gitblob/rawSHA/bayt eşliğini ve açık mutlak yolu ister. Approval kaydı25 ve CT-VERIFICATION-ROLE-REVIEW aynı sabitP'yi writer'dan ayrı operatörün değiştirmeden işletmesini destekler.

Gerçek P2 Check-Sources213–224 SourceRoot≠ProducerRoot, PSCommandPath==ProducerRoot/audit-relativeScript ve P HEAD/rawSHA/Gitblob eşliğini zorunlu kılar. Önceden incelenmiş RUNTIME-INSTRUCTIONS-v1.0:5/19 ile R2-RUNTIME-INSTRUCTIONS-REVIEW:18 zaten ayrı cleanfrozenPcheckout yolunu kullanır. Dolayısıyla ayrı M'den farklı temiz/sabit Pcheckout, writerfinalSTOP+noauthorwrites+Rootreadonlyoperate ve actualHEAD/status/blob/raw pinleri bu planın “ayrı salt okunur kopya” okumasını karşılar. Bu OSACL ile write'imkansızlığı veya kriptografik süreklilik iddiası değildir.

Zorunlu dışEcopy mevcutguard'da19/PRODUCER_PATH üretirdi; bu nedenle yorumumdan hareketle GuardSource değişikliği/beşinci kodkapsamı/yeniWP istenmez. Dış immutablecopy bağımsız kaynak okuma için tutulabilir, fakat mevcut exactP sözleşmesine aykırı executionpath diye dayatılmaz. YeniP3 bu sözleşmeyi korumalı ve final kaynak incelemesinde yeniden okunmalıdır.

## Koşullu sonuç ve sınır

Exactargc,21envpin,receiptinputpath+boy ve firstfailurecapture düzeltmeleri sonkaynakta kapalı; dışE zorunluluğu bulgu değildir. FinalP3raw/blob/commit/inputinterface/readonly P ownership ve actualM2clean tanıkları gelmeden taslak çağrılamaz. Normalgate/CTGO yalnız üretici yazarlığına ilişkin kendi sınırında ayrı kalır; bu rapor uygulama/runtimerotu açmaz.

Driver yalnız dosya/AST olarak okundu; Git/driver/producer/gate/Parser/SDK/native/RED/test/build/host/HTTP/port yürütülmedi, Root/P/M/ref/queue/source yazılmadı. Yalnız bu dış rapor yazıldı. YeniP3 tamkaynak/6RED/runtime kanıtı varsayılmadı.
