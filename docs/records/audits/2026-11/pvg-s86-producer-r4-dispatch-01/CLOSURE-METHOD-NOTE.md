# R4 producer kapanış usulü — salt okunur yöntem notu

2026-11-26. Yazar /root/pvg_s86_r2_writer. İstenen inherited/high; fiilî model/effort unknown. Bu kendi üretimimin bağımsız kabulü, CT kararı veya uygulama izni değildir. Yeni P, altı RED ve başarılı runtime varsayılmadı. Root normal kapısı sürerken salt dosya okuması yapıldı; Git/ref/index/stage, Parser, gate, acceptance aracı, SDK/native/producer/runtime çalıştırılmadı. Yalnız bu dış rapor oluşturuldu.

## Tek öneri

Mevcut R4 satırını kimliğini değiştirmeden, gerçek delilin hak ettiği ara durumda tut. İleride kesin yeni P'nin bağımsız tam statik incelemesi, aynı P'nin altı gerçek hedef RED anlamı ve onaylı bounded Collect/aynı-P offline doğrulaması tamamlanırsa, bağımsız doğrulayıcı kendi raporuyla VERIFYING → VERIFIED kapısını değerlendirebilir. Entegrasyon yazılı olarak gerekiyorsa VERIFIED → INTEGRATION_READY → INTEGRATED yalnız gerçek entegrasyon kapısı raporuyla ilerler. Bunlar bugünden verilmiş hükümler değildir. Normal CT-OPS-03 kabul sözleşmesi bu governance teslimini doğru kimlik ve kapsamla temsil etmeden ACCEPTED/WP Done yazılmamalı. Entegrasyon yapılmıyorsa VERIFIED'da; yapılmışsa gerçek INTEGRATED'da açık kabul engeli ve sıradaki yöntem kararı yazılır. Başarısız doğrulama halinde bu yol geçerli değildir; mevcut REWORK/failure kuralları uygulanır.

R4'ün işi audit PS1 üreticisidir; ürünün elli AC'si onun teslim listesi değildir. Bu inceleme `ortak:` ile satırı yeniden etiketlemeyi, yeni MOD/FU açmayı, product=false geçirmeyi, guard/tool kodu değiştirmeyi veya AC-8'i kolaylık için üretici ölçütü yapmayı önermiyor. Kalan kabul temsili sorunu Root'un ayrı yöntem kararı ve bağımsız incelemesine açıkça bırakılır. Kod GO ve mevcut frozen normal kapı bundan ayrı kalır.

## Üretim aracındaki somut neden

RootCT kaynak kökü C:/Users/epenc/.codex/worktrees/pvg-ct-handoff/ERP-vNext-git. Bu not disk kaynaklarını okur; yeni Git/ref kimliği ölçmez.

- scripts/ct_queue.py:1401 acceptance_checker, katı kuyruğun her ACCEPTED satırında scripts/acceptance_record.py üretim run_check'ini çağırır. queue=pvg, work_package=WP-0230-S86-PRODUCER-01-R4 ve module satırla birebir beklenir. record tam yol@commit olmalı; yetkili kayıt indeksi kuyrukla aynı ref'ten okunur. Kapsam kararı dosyasını record sütununda bırakmak kabul kaydı değildir.
- scripts/acceptance_record.py:80 PRODUCT_MODULE, `MOD-\d{4}` regex'idir. check_record:772 module alanında search yapar; promptun Görev sınıfı satırını bu sınıflandırma için okumaz. s5_acceptance:324, özellikle 357–360, kural altındaki product kaydı module_pack bağlamıyorsa ENGEL üretir. Mevcut R4 module=MOD-0230 bu yoldadır. `ortak:MOD-0230` da search'e yakalanır; yalnız önek eklemek çözüm değildir.
- Aynı dosya check_record:729–762: module_pack bağlanırsa listedeki her satır tam o sürümün AC-<n> ölçütü, birebir metin ve zorunluluk bayrağı olmalı; yardımcı producer kontrolleri reddedilir. Bir WP alt küme teslim edebilir; bütün elli AC'yi geçti yapmak gerekmez. Ancak bu olanak audit PS1 teslimini ürün AC teslimine dönüştürmez.
- check_record:604–648: required_evidence_source gerçek yol@commit:satır, bu WP'ye/module'e ait onaylı WP veya paket, tek açık gerekli seviye ister. SOURCE_STATUS:102 accepted sözlüğü approved/ready-for-dev/in-progress/review/done; decided yoktur. Mevcut yöntem kararı status=decided, work_packages çoğul, module=MOD-0230; mevcut DoR künyesizdir. Bunları sırf yöntem onaylı diye acceptance kaynağı gösteremeyiz. Ayrı onaylı ve tek work_package bağlı seviye kaynağı henüz bu okunan R4 kaynaklarında yoktur.
- check_record:675–701: evidence runner kaydı, künyenin commit alanıyla tam aynı kod commit'ine karşı doğrulanır; ham child exit0 gerekir. Kod→evidence commit farkı yalnız gerçek out ve o kaydın yeni kabul belgeleri olabilir. Bütün artefaktlar kayıttaki hash ve boyuyla bulunmalı. check_list:493/533–556 geçti satırını gerçek runner artefaktına ve görünür satıra/kriter kimliğine bağlar. Haricî inceleme MD'sini sonradan out'a eklemek otomatik kanıt yapmaz.
- check_record:706–709 farklı verifier/implementer ister. Author bu prosedür notuyla Verification Verdict veya CT Acceptance veremez. run_check:849 ve check_record:786–793 tek yetkili güncel kayıt/supersedes zincirini kontrol eder.

## P ile M ayrımı ve AC-8 değerlendirmesi

Yeni P gelecekteki PS1 commit'idir. Frozen ürün M=22d30cc75b75215c6efc3094cebe0ef9c0c470b6/tree4065b3e81dc01e8db8c4be608ad0c9fd5888aeb5. scripts/run_record.py başlık/153 ve verify_record:183 sonrası kod commit/tree/runner hash/argv/raw child exit/artefaktları bağlar. Mevcut yöntem Collect'i M'nin gerçek runner çocuğunda haricî exact P ile çalıştırır. Bu kayıt M koşusudur; P kimliği ayrıca pinlenir. Kabul kaydında commit=P yazıp aynı M run record'unu evidence göstermek tam kod eşliğini karşılamaz. commit=M yazmak da PS1 tesliminin kod ağacını yanlış temsil eder. Outer runner0 gerçek child0 yerine geçmez.

AC-8'in gerçek M2b/6b ret/sağlık bağı v3 içinde meşru ürün delili olabilir. Bu, altı eski ürün WP successor haritasında zaten tanımlanmış ürün kabul yoludur. R4'ün AC-8'i üstlenmesi ise iki ayrı şeyi karıştırır: ürün kriterinin M'deki anlamı ile üreticinin P'de bu delili doğru edinip reddetme kararı. Scoped AC kaydı için yalnız paketten birebir AC metni/bayrağı yetmez; gerçek ürün teslim kapsamı, doğru required source, commit=M/evidence=M-run zinciri ve bağımsız anlam kabulü de gerekir. Mevcut R4 scope yalnız iki PS1 satırıdır; bu inceleme bu kapsamdan ayrı ürün teslim yetkisi çıkarmaz. Bu nedenle R4'ü AC-8 üzerinden ACCEPTED yapma önerisi verilmedi. Eski altı ACCEPTED ve parentDL12 IN_PROGRESS değişmez. SUCCESSOR-AC-SOURCE-MAP.md ve EVIDENCE-COMMIT-ROUTE-REVIEW.md rotaları tekrar oluşturulmadı; oradaki ortak E ve parent E2 kapanışı bu notun konusu değildir.

## Kanıt seviyesi ve yaşam döngüsü

Kart §4/686–700 ve SOP §23/1644–1664: E1 statik/readiness, E2 build/unit/contract, E3 runtime API/UI smoke, E4 persistence/RBAC/tenant/audit/failure, E5 cross-module integrated/restart. Producer statik UYGUN'u E1 niteliğinde kaynak incelemesidir; tek başına runtime kabulü değildir. Altı RED'in beklenen sıfırdışı retlerini normal runner child0 gibi yeniden etiketlemeyiz. Gelecekte aynı-P bounded gerçek runtime davranışını E3 olarak raporlamak semantik bir öneri olabilir, fakat gerekli seviyeyi tayin eden onaylı R4 WP satırı ve CT/bağımsız yöntem kararı olmadan required_evidence_level=E3 kaydı üretilemez. Read-only Options ürün delili üretici WP'sine otomatik E4, audit yolunda dosya bulunması da E4 sağlamaz.

execution/delivery/ct-sop7-transitions.tsv:10–14 kapıları açıktır: VERIFYING→VERIFIED bağımsız PASS ve testli işte gerçek TRX known_failures0; VERIFIED→INTEGRATION_READY yazılı gereklilik+bağımlılıklar; INTEGRATION_READY→INTEGRATED gerçek integration PASS; INTEGRATED→ACCEPTED künyeli CT kaydı; integration gerekmezse VERIFIED→ACCEPTED için de yazılı gerekçe ve aynı kabul kaydı gerekir. ct_queue.py:269 yalnız terminalden çıkışı denetler; geçişlerin atlanmasını snapshot'lardan çıkarmadığını başlık açıkça söyler. Mekanik sessizlik geçiş kapısı kanıtı yerine geçmez.

Kart §5/704–713 üretici+tüketici ve mümkünse gerçek RED/GREEN ister; §6/715–734 Agent/Verification/CT ayrımını ve acceptance check0'ı ister. SOP §29.1/1844: required verification/integration PASS, kapsam ihlali yok, evidence stored, kayıtlar güncel ve CT ACCEPTED olmadan WP Done yoktur. §29.2 elli ürün AC kapsamını ayrıca modül kapanışına bağlar; producer teslimi Module Done/Release/operasyon izni vermez.

## Çalıştırılmamış gelecekteki argv taslakları

Bunlar şimdi çalıştırılmadı; yer tutucular gerçek yöntem/kanıt kararından sonra doldurulur. Kabul engeli çözülmeden ilk iki komutun 0 vereceği varsayılmaz. Üretici/SDK/Collect komutu tasarlanmadı; mevcut ayrı exact runtime talimatı geçerlidir.

    python -B scripts/acceptance_record.py check <R4-kabul-kaydi>@<gercek-kayit-commit> --queue pvg --wp WP-0230-S86-PRODUCER-01-R4 --module MOD-0230 --index-ref <ayni-queue-ve-yetkili-kayit-refi>
    python -B scripts/ct_queue.py validate --queue pvg --ref <ayni-queue-ve-yetkili-kayit-refi>
    python -B scripts/status_report.py --mode v2 --queue pvg --ref <ayni-ref>

ACCEPTED gelecekte meşru biçimde temsil edilebilirse normal kayıt REP-001 v2 olacaktır: queue=pvg, work_package tam R4, module kuyrukla aynı; ayrı decision/required_evidence_level/evidence_level/completion; doğru kod commit'i ve gerçek runner evidence@commit; docs/records/audits altında yeni kayıt+liste; farklı implementer/verifier; tek yetkili supersedes zinciri; her zorunlu satır gerçek geçti veya gerçekten uygulanamaz gerekçeli N/A. Gösterilmemiş ölçüt için toplu N/A veya inceleme-bekler ile ACCEPTED olmaz. Mevcut araçla bu exact R4 scope'unu doğru temsil eden normal kayıt yolu çözülmemiştir; bu note çalıştırılabilir kabul izni değildir.

## Okunan disk kaynaklarının raw SHA256 tanıkları

Bunlar CRLF checkout ham hash'leridir; canonical Git-LF/commit pin'i diye sunulmaz. Root frozen queue için yalnız okuma yapıldı; dosya değiştirilmedi.

| Kaynak | bytes | raw SHA256 |
|---|---:|---|
| scripts/acceptance_record.py | 153242 | 4050acd24126a45109ce9416009baec23e8f5ccf7506e823ada52a214c8e9d07 |
| scripts/ct_queue.py | 152200 | c8b4c1172566a87591abea1084cf81f6974ce6ab8b7bea88c836b6ef6ae1a551 |
| scripts/run_record.py | 20528 | 54c3b647065b522102e1d12cfdbe522c58e0096060a39244301bc22b1ba210b2 |
| docs/guides/operations/control-tower-operating-card.md | 102282 | 5fa81b64c681b955e7c48f9fa95a1fceb080e92cc7770ad8e935d630e0c6fcf0 |
| docs/guides/operations/control-tower-sop.md | 125497 | 63be068c6d68048ea36f4a35d5395e3349c8aeb739777e9f00b38518a2443839 |
| .antigravity/rules/status-reporting-and-evidence.md | 19590 | eb80e08031f6fda4b4e593a4b0e226c010cf8361916fbaa0bcaad4999dfe3e3e |
| execution/delivery/ct-sop7-transitions.tsv | 4739 | 09720d3d96371025ed5c6fc5ff140ec1140cc00b638c8e0155d41c66dcc4ad15 |
| execution/delivery/ct-queue-registry.tsv | 11729 | 2c640d1c173eb8062eb4740e07c478d5443d39688e4bad908ffd5fbdfa6df7ff |
| execution/domains/pharmacovigilance/work-packs/CT-QUEUE.tsv | 19681 | 51f00117073a1624207c9f51feff683d3a3016c7efa17a1de1fbbf132c604c33 |
| docs/records/decisions/2026-11/pvg-mod0230-s86-producer-r4-method-scope-01.md | 7074 | 03ca0b40d4e1457c5efb0a454730eb2adc32a587455e5fe60c5ea0acc302f444 |
| docs/records/audits/2026-11/pvg-s86-producer-r4-dispatch-01/DOR.md | 2006 | d86b9ee3c138c1aa4971a3fa15cfebe61357ad5e242435f4ca7c3efba8db9bad |

Arama sırasında bulunmayan R4 ayrı WP dosyası/yanlış kısaltılmış DoR yolu veri yokluğu hükmü sayılmadı; gerçek prompt ve doğru dispatch DoR yolu okundu. Root'ta PS1 henüz yoktur; frozen P3 arayüz başlığı yalnız gerçek writer checkout'tan salt okunur alındı. Üçüncü taraf ref içerikleri incelendi iddiası yoktur. Dosya bu bildirimden sonra değiştirilmeyecek.
