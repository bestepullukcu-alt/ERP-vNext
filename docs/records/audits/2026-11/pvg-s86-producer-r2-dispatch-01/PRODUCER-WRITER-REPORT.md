# WP-0230-S86-PRODUCER-01-R2 — kesin yazar teslimi

Teslim yalnız üreticidir. Tek izinli normal yerel commit oluşturuldu ve yazar durdu. Kendi üretimime bağımsız kabul vermiyorum; tam kesin-P kaynak incelemesi, altı gerçek Faz0 ve koşullu canlı ölçüm ayrı sorumlulardadır.

İstenen model/çaba inherited/high (kesin prompt GPT-6.2-astra/high). Fiilî model/çaba bağımsız görünmedi: unknown.

## Kimlik ve yetkili yürütme

- Worktree: C:/Users/epenc/.codex/worktrees/pvg-s86-producer/ERP-vNext-git
- Dal: feature/pvg/mod-0230-s86-producer-r2
- İlk HEAD ve son commit parent: 75c43758063e6e3f3bed927006e93bdfe42d4844
- Kesin P: c77ddc0b14eacbdc6e97379d0bcea039aa7743a0
- Mesaj: test(pvg): close five S-86 observation replay gaps
- Başlangıç ve son gerçek porcelain boş. Commit öncesi yalnız açık izinli yol stage edildi, staged isim kümesi tek yoldu. Son staged küme boş.
- Tek değişen yol: docs/records/audits/2026-11/pvg-s86-rev22-verification-01/scripts/measure-native.ps1
- Başlangıç P′ blob a97cac950b17a6f70b083dc13f838b3142bd71a2, raw63378f0650f4e83eceda7e7ec9e65bdee213be4c149ce00a29117a40fa512acd.
- Son blob ff5be167b4ea94c8e0d73538082d5de92cab598e.
- Son raw SHA256 83ad4614ee4f99fb9d825aa833441fae4a33a9310f83622e862a0a936b226345;95007 bayt,1642 LF,0 CR,BOM yok.
- Kesin final disk, Git blob, immutable WIP-02 ve dış final kopyası byte eşit. Commit diff 311 ekleme/57 çıkarma;tek dosya.

Kesin prompt raw31d5016f8eebf33ae2c9c2414db18baabadb29751c12cff02cd97e5228024f4b ve gerçek production pack53/digest5dbff496a91ec1db64080423276e47c0c098939f4a0b0a14239a7c112e8c39d5 önce doğrulandı. Root CT'nin E/R2-DISPATCH.capture.json dosyasındaki gerçek registered normal HIGH check exit0,2026-11-26T08:59:01.200424Z ve frozen8files+3refs eşliği okundu. Ayrı CT GO sonrası yeniden HEAD/branch/status/blob/raw doğrulandı; BAŞLADI2026-11-26T09:02:33.2754994Z gönderildi. Aktif CT'de exact R2 DISPATCHED satırı görüldü; kendi miras READY snapshot'ım değiştirilmedi. Sonraki CT metadata hareketi işçi kaynağına merge/rebase edilmedi.

## Yalnız izinli doğrulama

PowerShell7.6.9, mevcut native pwsh.exe üzerinde System.Management.Automation.Language.Parser.ParseFile; hata0. Tam gerçek host argv, çalıştırıcı yolu, hedef/hash, UTC ve hata listesi PARSE-FINAL.json içindedir. PS1 dot-source edilmedi ve kipleri çağrılmadı. Bu ayrıştırma sonucu davranış testi değildir.

Git diff --check ve staged diff --check0. Staged tam byte'lar okunan çalışma kopyası ve WIP-02 ile eş; tam staged diff, okunan tam unstaged diff ile eş. Başlangıçtan korunan26 ortak fonksiyon gövdesinin kaynak byte eşliği PRECOMMIT-SCOPE.json içinde hashlerle kayıtlıdır. Özellikle özgün1/5/7'nin kaynak/receipt/yol/PID kararları ve TRX/HTTP/Options ortak semantik karar gövdeleri aynıdır. Bu kaynak eşliği dinamik regresyon testi veya sabotaj ölçümü değildir.

## Beş dar bağ — edinim / saklama / ortak offline kaynak haritası

Bütün satırlar kesin P'deki aynı tek measure-native.ps1 dosyasınındır.

| Bağ | Canlı edinim | Saklanan somut alan/artefakt | Ortak offline karar |
| --- | --- | --- | --- |
| 1 normal stop | 366–397: normal api_dev/api_noAdapters/api_padded/api_dl8/gw_dl8/api_options/gw_options için aynı sahipli handle, taze Listener-Proof473–483/CIM/TCP alınır. Beklenmedik erken exit378'de reddedilir. | processes[tag].normalStop tag/kind/requested/proof/stopCalled; gerçek exit414–415. Child.stopAttempted372 ve null stopCalled kontrolü392 ilk örneği retry'de ezmez. Proof doğrulanmadan önce481'de saklanır. Son HTTP'nin sample.after/peerAfter saatleri ayrı kalır. | Check-NormalStop626–648: aynı Check-Listener485–512, beklenen rol/port, child başlangıcı, taze örnek zamanı, son HTTP/peer HTTP ve stop/exit sırası. Check-Observation1310–1312 beklenen yedi normal host için zorunlu çağırır. Erken metadata arızasında387–397 gerçek handle temizliği sürer; bitmiş refusal çocuğuna sahte normal örnek üretilmez. |
| 2 ilk hata/cleanup | Stop-Proof102–110 ilk hedef assertion/kodu doğrudan sabitler. Remember-Error590–604 ErrorRecord'dan typed StopProof verisini ayırır; bilinmeyen native hataya güvenli16/NATIVE_MEASUREMENT_ERROR ve gerçek stage verir. Finish-Child435–448 içerik kararını kendi kimliğiyle korur. | firstError={code,assertion,stage}, ayrı cleanupError olay dizisi={process,code,assertion,stage,observed}; ham stream path/boy/hash ve değişmeyen ilk damga423–433. Gerçek exit stream sonucundan bağımsız408–418. attempt-index1583–1586; son completed-check hatası1594–1598 de ayrı attempt indeksi üretir. | FirstIssue yalnız bir kez602; gerçek stop/stream/read/port/handle/mutex sonuçları605–606,612–624,1557–1571 ayrı tutulur. Son exit/identifier1638–1640 ilk hata varsa onu kullanır. SENSITIVE_OUTPUT genel cleanup etiketine dönüşmez; eski ilk hata sonraki cleanup ile ezilmez. İlk hata veya cleanup varken sonraki şerit ilerlemez. |
| 3 cwd/ocelot | Start-Child gerçek StartInfo cwd310–359; Start-HostCase530–547 aynı api=M kökü/gw=M/Gateway rol kararını çağırır. API cwd davranışı değişmez. Gateway'in göreli kaynağı655–663 ve1145–1163 doğrulanmış cwd'den okunur. | Her gw process.gatewaySource: gerçek path/raw.path/raw.bytes/raw.sha256 ve ayrı gitBlob/canonicalSha256. RawCRLF yalnız canonical kıyas için LF'ye çevrilir; ham damga değişmez. | Check-HostCwd650–654 canlı ve Check-Session1267–1270 offline aynıdır. Check-GatewaySource665–673 aynı cwd'den disk/raw/GitLF bağını yeniden kurar; Check-Routes1145–1163 tam dört route'u buradan inceler. Yanlış host cwd, başka yerdeki doğru ocelot ile kapanmaz. |
| 4 gerçek refusal TCP | Collect-Hosts963–978 her gerçek sorguyu doğrulamadan önce saklar. 5000/5011+owned PID kapsamı, handle PID/start, query start/end, sıra, başarı ve gerçek rows alınır. Boş başarı ve query exception ayrıdır. | samples[case].tcpScans dizisi; process/pid/childStarted/ports/owner/sequence/started/finished/success/rows; hata varsa failure. portScans yalnız gerçek diziCount'tan türetilir. İlk dolu/hatalı örnek963–974'te korunur; sample.finished981. | Check-Refusal788–812 aynı Check-RefusalScans818–843'ü canlı ve offline çağırır. Kimlik/kapsam, collector/child/sample zamanları, artan sıra, boş rows, başarı ve türetilmiş sayaç denetlenir. Refusal-ScanClass813–817 gerçek exit'e göre alive/straddled-exit/after-exit ayırır; en az bir exit öncesinde başlayan sorgu gerekir. Sorgu araları için kesintisiz yokluk iddiası yok. |
| 5 gerçek 4c marker | Start-HostCase538–544 marker'ı gerçekten aynı child'a verilen Settings.Pvg__Runtime__ApprovalReference değerinden edinir: yalnız length40 ve SHA. Gerçek senaryolar4a–4c,Refusal-Specs762–764. | processes.api_4c.badReference case/process/length/sha256/streams. İki tam özgün api_4c.out/.err için ayrı path/bytes/SHA423–432; aynı raw indeksine bağlanır. Raw özel değer yayımlanmaz. | Check-BadReference844–864 aynı case/child/tanık ve iki tam raw stamp'ı Read-Raw1165–1171 ile diskten bağlar. Tam metinler ayrı ve iki yönde delimitersiz birleştirilerek aynı özel ASCII SHA kararıyla taranır; parça/dosya sınırında kaçış yok. Eksik/yanlış tanık/stream veya SENSITIVE_OUTPUT STOP. Dört auth sentinel1177–1190 ve AC genel regex783–787 korunur. |

## Özgün yedi ölçüt ve v3 kaynak haritası

| Ölçüt | Kesin P kaynak karşılığı |
| --- | --- |
| 1 ortak kaynak/tazelik | Inspect-Record1384–1424 gerçek run/child exit/artifact pininden sonra1400–1401 ortak observedCommit/tree ile beklenen M/tree kararını kurar. Run-Red1464–1471 eski pinleri ayrı doğrular; Confirm-PhaseZero1472–1499 aynı receipt/girdi/kararı replay eder. Tarihsel commit'e özel erken ret eklenmedi. |
| 2 ilk yetersizlik/sıra | Check-Health865–882,Check-Refusal788–864,Check-Sample883–933; Collect-Hosts934–987,Collect-Pair988–1027. Collect1545–1552 DL3→TRX/iki ledger→route→DL8→Options sırasını korur. İlk hata/cleanup590–648,1554–1598. |
| 3 gerçek iki süreç | Listener-Proof473–483 ve Check-Listener485–512; Fetch559–586 Gateway için iki host'un önce/sonra proof'larını kullanır. Normal stop366–452/626–648 eklendi. Owned PID'nin tüm TCP satırları ile atanmış porttaki yabancı owner ortak kararda kalır. |
| 4 offline tüm zincir | Canonical-CollectArgv1192–1197,Check-RunnerInvocation1198–1212,Check-TestCommands1213–1240,Check-Session1241–1282,Check-Observation1283–1382,Inspect-Record1384–1424,Confirm-PhaseZero1472–1499. Yeni host cwd/ocelot,stop ve ret sorguları aynı mevcut zincire eklenir. |
| 5 dış yol sınırı | Full/Below/PlainPath/Overlaps/New-PathGuard/Outside114–145,Check-Inputs146–172,PutJson180–185; receipt replay1480–1482 ve CreateNew ret makbuzu1623–1627. Gövdeler başlangıçla aynı; iki checkout eşitliği/descendant/reparse/UNC/network/ADS koşulları korunur. |
| 6 gizlilik | Check-AcSurface783–787,Check-DevLog1172–1176,Check-SentinelHashes1177–1190; gerçek4c marker844–864. Genel SDK/test loglarına AC sözcük filtresi genişletilmedi; mevcut özel stream Check-Leak korunur. |
| 7 tek owner farkı negatifi | Check-PidNegative513–529 ve Check-Listener485–512; özel hedef Red-Expectation1453–1462/Run-Negative1426–1451. Dayanak/tek-fark/özgün owner assertion gövdeleri değişmedi. Genel image/port/kurulum retleri PID RED sayılmaz. |

| V3 şerit/sözleşme | Kaynak karşılığı |
| --- | --- |
| DL3A AC8 | 1d health503/tam üye/beş kod865–882;2b/6b tam kod kümesi788–812; üç filtreli mevcut sınıfın gerçek kimlik/outcome/özel test keşfi1028–1077. |
| DL3B AC9 | 5a/5b spec749–773,gerçek ret örnekleri934–987; Repository_configuration... adlı testin tekil keşfi1028–1077. |
| DL3C AC8 | 3a/3b/3c ayrı environment749–773; ayrı child probe954–957 ve Check-EnvironmentProbe778–782. |
| DL3D AC10 | 4a/4b/4c749–773; gerçek4c edinim538–544/tam stream844–864 ve runtime/config test karşılaştırması1028–1077. |
| DL8 AC16 | Dört exact route/yöntem ve yasak route0 kontrolü1145–1163; iki anonim401+byte eşitliği1127–1129; gerçek iki süreçli sıra988–1027. |
| DL4D AC34 yalnız Options | Sentetik token akışı717–726,988–1027;3 üye/sabit sıra1130–1144;anonim401,iki tenant,eksik/farklı header listeyle aynı ret,reservedPUT404883–933. M CI referansındaki6 ad/11 örnek ve filtreli209Passed kaynak karşılığı1028–1077. |
| Runner/M/P/build/TRX | Check-Sources206–230 ve Check-Workspace231–244 ayrı temiz M/üretici kimliğini korur. Build674–713; ham/arındırılmış gerçek TRX ve ayrı iki known_failures çağrısı1078–1104; gerçek komut/argv/stream/çıkış yeniden bağı1213–1240. Completed run kontrolü1384–1424 Collect ortasında istenmez. |
| Faz0 ve yapay örnek sınırı | İki eski gerçek source reddi+missing/PID/eşit500/Options hedefleri1426–1499. Bu yazar hiçbirini çalıştırmadı; offline başarılı tutarlılık mesajı1635 canlı GREEN veya CT kabulü değildir. |

## Dış evidence ve açık sınır

Bu dizindeki PREFLIGHT.md; immutable measure-native.WIP-01.ps1 ve measure-native.WIP-02.ps1; immutable final measure-native.ps1; PARSE-FINAL.json; PRECOMMIT-SCOPE.json; STAGED-SCOPE.json; FINAL-UNSTAGED.diff; FINAL-STAGED.diff; FINAL-COMMIT.diff; HANDOFF.json. WIP-01 native first-error/stop retry kaybı ön geri bildirimi ve WIP-02 kapanışları parent/reviewer mesajlarında korunur. WIP dosyaları final diye yeniden adlandırılmadı/değiştirilmedi.

Bilinen dinamik eksik: üretici hiç çalıştırılmadı. Altı gerçek Faz0 RED sayısı0; runtime GREEN0; yeni TRX/host/HTTP/PID/cleanup başarı gözlemi yok. Henüz altı tarihsel kabulün güncel rev22 geçerliği ölçülmedi. Yalnız Parser/diff/byte/source kontrolleri ve tek yerel commit yapıldı. Bağımsız kesin-P tam statik karar bekleniyor; sonraki adımlar CT'nindir.

M/RootCT/queue/ledger/pack/domain/ürün/test/helper/guard/CI/ocelot/kural/eski kanıt dosyası değiştirmedim. Kendi READY snapshot'ım aynı kaldı. Receipt dizinine yazmadım. Build/test,Collect/Evaluate/RED,host,HTTP,port sorgusu/bind,install/download,push/PR/main işlemi veya hook atlama yapılmadı. Mevcut hook yapılandırması salt okunur kontrolünde aktif hook görülmedi. Yeni yardımcı kod dosyası yok; yalnız izinli tek PS1 değişti.
