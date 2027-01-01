# PVG İş Takibi

Son güncelleme: **2026-12-28 (Asia/Baku)**. CT dalı `chore/ct/pvg-ct-01`; PR #460 kesin başı `b5639b2569ce44ecb836a3a941e4bb56803ad11e`, main merge `22d30cc75b75215c6efc3094cebe0ef9c0c470b6`. Bu güncelleme yerel CT kayıtlarıdır; yeni ürün, push veya canlı kullanım izni değildir. Çelişkide kuyruk ve kesin kaynağa bağlı kayıt esas alınır.

Artifact/ArtifactData aracı bu ortamda yok; kullanıcının verdiği claude.ai bağlantısı web okuyucusunda erişilemedi, içeriği/rolü doğrulanmadı. Yeni bir site veya farklı tasarım açılmadı. SOP22.2/9 uyarınca aynı iş listesi bu Markdown dosyasında tutulur; uygun Artifact aracı geldiğinde mevcut tek sayfayla eşleştirilir. Onay kutuları durum gösterimidir; değişiklik için PVG Control Tower sohbetine yazılır.

## Güncel odak

- **Belge:** Kullanıcının tek PR gönderme talimatıyla main `4bfac330b` CT dalına, CT birinci ebeveyn kalacak biçimde çakışmasız alındı. Main'e karşı 33 dosyalık hazırlık farkı ayrı içerik incelemesinde UYGUN/açık0 ve mekanik belge kontrolünde uygun bulundu; yeni yayın kanıt kopyaları Root tarafından ayrıca birebir doğrulandı. İki yeni MOD-0230 taslağı ve iki MOD-0231/0232 hazırlık notu birlikte tek belge PR'ına hazırlanır; ürün/test/workflow/pack/kuyruk/onay defteri değişmez. Kod0/ana belge4.

- **Karar:** Birleşme sonrası gerçek history kontrolü0; MOD-0231/0232 paket kontrolleri1 (exact HIGH onay satırı yok). Doğru `pvg` kuyruk çağrısı420s zaman aşımı/UNKNOWN; main tekrar okuması kontrollü durduruldu/UNKNOWN, validator FAIL veya PASS değildir. İlk yanlış dosya-yolu seçicili çağrılar kuyruk doğrulaması sayılmadı. Sonuç sayısı/eşliği veya eski6hata yeniden ölçülmüş sayılmaz. Bu eksik nedeniyle tek PR **taslak** olarak gönderilir; tam yayın-hazır ya da kod GO kararı yoktur. PR #611'in eski40/40 sonucu yeni başa taşınmaz. Yeni PR'ı CT merge etmez. Kaynak `docs/records/audits/2026-12/pvg-preparation-publication-33/PUBLICATION-RECEIPT.json`.


- **Karar:** Sonraki canlı GitHub gözlemi, PR #611'in 28 Aralık **12:26:23 UTC'de MERGED** olduğunu doğruladı (gözlem12:29:53UTC, APPROVED,40/40 yeşil, aynı uzak `23268afc7`). CT birleştirmedi. PR #611'e bağlı koşullu yayın beklemesi gerçekleşmiştir; önceki12:14 OPEN/hold kayıtları tarihlidir. İki readiness notunun yalnız zaman paragrafları ayrı ajana düzelttirildi; F-1 ORTA kapandı, bağımsız delta incelemesi UYGUN/açık0 ve Root benimsedi. Kod0/belge2 zaman güncellemesi. Yeni hazırlıklar yereldedir; bu tur push/yeniPR/merge yoktur. Mevcut ayrı izinler yeniden tanımlanmaz; PR onayı exact paket HIGH/normal kapı/kod GO veya operasyon izni değildir. Kaynak `docs/records/audits/2026-12/pvg-landing-readiness-preparation-32/PR611-MERGE-FOLLOWUP.json`.


- **Belge:** MOD-0231/MOD-0232 mevcut dispatch hazırlık notları iki ayrı teknik yazarla güncellendi. E25/E26 brief/karar/DoR kopyalarının PR #611 başında gerçekten bulunduğu doğrulandı; eski dış-kopya ve PR #568 bekleme ifadeleri tarihlendi. İlk 0231 producer-only tek yeni test dosyası/sıfır ürün tipi ve 0232 ilk19/T2 sınırları korunur. Geçmişsiz bağımsız inceleme UYGUN/açık0; Root 100 Git pini kaydı, 12 dış girdi ve 24 bağlantıyı doğrulayıp sonucu benimsedi. Kod0/belge2 güncelleme. Kaynak: `docs/records/audits/2026-12/pvg-landing-readiness-preparation-32/ROOT-INTEGRATION.json`.

- **Karar:** Kullanıcı önceki PR #611 raporunu Beste'ye ilettiğini bildirdi; bu bildirim alınmış HIGH onayı değildir. 28 Aralık 12:14 UTC ölçümü: PR #611, uzak `23268afc7`, OPEN/Ready, 40/40 yeşil, REVIEW_REQUIRED. Güncel kullanıcı sınırı PR #611 birleşene kadar push ve merge yoktur; bu tur ikisi de yapılmadı. Yeni hazırlıklar yalnız yerel CT dalında kalır. Exact iki HIGH onayı 23 Aralık belirlemesinden beri bekleniyor (5 gün); DL-5 ve operasyonel/mobil kullanım kapalıdır. Yeni WP/READY/worker/kod GO üretilmedi.


- **Test:** 28 Aralık 12:04 UTC son gözleminde PR #611, uzak HEAD `23268afc7`, **40/40 başarılı; bekleyen/hata 0**. Koşu `52286374821` deneme 2'de gerçek Auth Test, sıfır atlama, sonuç yükleme ve toplu sonuç başarılıdır. Ayrı ajanın terminal kanıtı Root tarafından doğrulandı; tek failed-only tekrar kullanıldı. PR açıklaması güncellendi, incelemeye hazır ve çakışmasız; Beste incelemesi bekleniyor. Bu tur push ve merge yok. İki yeni hazırlık yerel `5f0e894fe` commit'indedir ve PR #611'e dahil değildir. Kapanış: `docs/records/audits/2026-12/pvg-ci-and-operational-evidence-preparation-31/CI-ATTEMPT2-CLOSEOUT.json`. HIGH paket onayları bekleniyor; DL-5 ve operasyonel kullanım kapalı kalır. Önceki deneme/bekleyen satırları tarihlidir.


- **Belge:** PR611 incelemesi beklenirken iki ayrı teknik yazarla DL5 supplier-delta ve yedi sözleşmeli operasyonel kanıt toplama taslağı hazırlandı; geçmişsiz bağımsız inceleme UYGUN/açık0. Root 72 Git kaynak pini kaydı ve27 gelecek bağlantıyı doğrulayıp sonucu benimsedi. Kod0/iki ana belge; yalnız yerel CT kaydı, PR611 içeriği değildir. Kaynak `docs/records/audits/2026-12/pvg-ci-and-operational-evidence-preparation-31/ROOT-DISPOSITION.json`. DL3/4 kaynak varlığı PVG kabulü değildir; DL5, HIGH ve operasyon kapıları korunur.

- **Test:** PR611 uzak başı23268afc7 korunuyor. Koşu52286374821 ilk deneme38success/iki kırmızı: Auth hosted runner_id0/steps0, macOS ARM64 kapasite edinim hatası; test çalışmadı. Ayrı ajan kanıtını Root workflow ve annotation/job verisiyle doğruladı; aggregate Linuxsuccess/macOSabandoned nedeniyle1. Yalnız başarısız işler bir kez tekrar istendi; deneme2 Auth runner aldı, sonuç kayıt hazırlığında bekleniyor. Başarılı Auth iddiası yok; bu tur push/yeniPR/merge yok. Yeni hazırlıklar yerelde tutulur. Beste'nin23Aralık HIGH ataması onay cümlesi değildir (28Aralık itibarıyla5gün).


- **Belge:** 28 Aralık hazırlık dalgası: mevcut RBAC/Workflow/Field/Evidence kaynak haritalarına TraceBundle ve retention sınır taslakları eklendi; ayrı teknik yazarlar ve bağımsız incelemeler UYGUN/açık0. Bu tur kod0/iki yeni ana belge; altı sözleşme kaynak taslağı imzalı adapter veya operasyonel kabul değildir. Güncel indeks `docs/records/audits/2026-12/pvg-trace-retention-preparation-30/M103-PREPARATION-INDEX.json`; source consumer6ff/provider202dde ayrı snapshot'lardır. AuditEvent/DL5 tüketimi ayrı donuktur; yeni READY/WP/kod GO yoktur.

- **Karar:** GitHub salt-okunur ölçümünde PR568 state MERGED, 24 Aralık12:51:17UTC, merge745a0c861a41bed7cca4755973bd530911150626 doğrulandı. Bu PR'a bağlı eski push beklemesi bitmiştir; önceki open/unmerged/CI-retry/CLI-yok satırları tarihli gözlemlerdir. Root güncel main202dde'yi yalnız kendi CT dalına yerelde aldı. Birleşik hazırlık farkı doğrulanıp tek sonraki PR açılacaktır; yeni PR merge'ü Root tarafından yapılmaz. Kanıt `docs/records/audits/2026-12/pvg-trace-retention-preparation-30/ROOT-PR568-OBSERVATION.json`.

- **Karar:** Beste 23 Aralıkta iki exact paket için HIGH onaylayıcı olarak belirlenmiştir; 28 Aralık main202dde exact hedef onay satırı0. İstek taslağı gönderim veya alınmış onay kanıtı değildir; normal check/registered WP/prompt/worker/Root kod GO ayrı kalır. AT kişi değil roldür. Operasyonel runtime ve DL5'in FU03 DL3…6 + Ali kod izni koşulu korunur. M'de yeni supplier DL3/4 kabul kayıtları queue veya PVG E5 ile eşitlenmez; QPPV audit yılı TBD, archive/void özel imzası slice1 intake kritik yoluna topluca eklenmez.

- **Karar:** MOD0286-FU02 yalnız belirtilen createList arama/kayıtlı-görünüm değişikliği için PVG tüketici izni verildi; kullanıcı Ali/CT·Destek'e ilettiğini bildirdi. Mobil MOD0230 canlı kullanımı ve 30Aralık canlı tarihi onaylanmadı; source-owner imzaları, uygulanabilir doğrulama/eğitim ve isimle vaka takip sorumlusu/yedeği ayrı açık. Bunlar ürün değişikliği, rol grant'ı veya deploy değildir. Yönetim kaydı `docs/records/audits/2026-12/pvg-field-evidence-preparation-29/CT-DECISIONS-2026-12-28.json`.

Önceki odak maddeleri aşağıda kendi tarihli kaynaklarıyla korunur; bugünkü durum için üstteki 28 Aralık ölçümleri esas alınır.

- **Karar:** Ali 2026-12-23 MOD-0231 koşullu DL3 producer-only tek yeni test dosyası/sıfır ürün tipi kapsamını seçti. AT rol etiketi korunur, kişi eşlemesi aranmaz. İki exact paket için HIGH onaylayıcı Beste olarak belirlendi; bu belirleme henüz onay cümlesi değildir. Tam yol/SHA256 içeren istek hazır, bağımsız belge kontrolü UYGUN; approvals.tsv değişmedi. Kayıt: docs/records/decisions/2026-12/pvg-mod0231-narrow-scope-and-high-approver-2026-12-23.md. Kod0/ana onay isteği1; yeni kod GO/operasyon/merge yok. Küçük kayıtlar yerel CT commit'inde birikir.

- **Belge:** Exact3667f7989 uzak CT dalı/PR568 başında doğrulandı; PR Ready/open/unmerged, merge yok. Tekrar push olmadan recovery ref ölçümü korundu. İlk366CI39check:7başarılı/17çalışıyor/15kuyrukta; eski05740/40 bu başa taşınmadı. Ayrı yazar+geçmişsiz reviewer ile tek uygulama giriş karar özeti UYGUN/açık0; Root19kaynakpini uyuşmazlık0. Kod0/ana belge1; yeni kapsam/kimlik/onay veya runtime yok. KişiHIGH/exactscope/normalaraç ve uygulamaistem bağları ayrı açık. Kaynak docs/records/audits/2026-12/pvg-ct-publish-and-entry-20/REPORT.md; kalıcı CT push izni alındı, main/force/merge yok.

- **Belge:** Exact0572bf5f5 yalnız CT dalına normal push edildi; PR568 Ready/open/unmerged korundu, force/main yazımı/merge yok.23Aralık09:05:45UTC gözleminde057CI40/40success; beşPVG+Authacceptancebaşarılı, pending0/retry0. İki dar readiness notu ayrı teknik yazar/bağımsız reviewer ile UYGUN/açık0; tekORTA yerel6link relative düzeltmesiyle kapandı. Root32pin+20rawhash doğruladı. NormalUTF8card0/check1×2; gh/historylookup teknik engeli, kesin defter bozukluğu değil. Require04 Rootstopped/targetexitUNKNOWN, require05NOTRUN; parentINSPECTION_REQUIREDsourcefactayrı. Canlımain86 ilerledi/PRmergeabletrue; ölçümler Sa556/localmain9b historicalonly, currentdispatchPASSdeğil. Yeniürünkodu0/iki ana belge; kayıtlar yalnız yerel CT commit. İnsanHIGHonayı/gerçekuygulamasatırı/workerbindings/kodGO hâlâ yok. Kapanış docs/records/audits/2026-12/pvg-ct-publish-and-readiness-19/REPORT.md; yeniworktree/ürünekran davranışı yok.

- **Belge:** Exact c67e2236c yalnız CT dalına normal push edildi; uzak eşlik/main değişmezliği/PR568 Ready-open-unmerged doğrulandı, merge yok. Sonraki MOD0231 gerçek EvidenceLink retrieval vs completeness/provenance ve MOD0232 acceptedD3 vs actual version-binding kanıtı ayrı yazarlarla tamamlandı; ayrı son kontroller UYGUN/açık0. MOD0231 bulk dedup LOW ifadesi tek satırlık ardılla kapandı, ilk KOŞULLU ve girdiler korundu; Root44pin uyuşmazlık0. Kod0/iki yeni ana hazırlık belgesi; bu yeni kayıtlar yerel CT commit, ikinci push yok. Son c67 CI görüntüsü18:09:48UTC35success/4in_progress; beş PVG ve Auth acceptance-host başarılı, retry/CI bekleme yok. Kaynak docs/records/audits/2026-12/pvg-ct-publish-and-next-18/REPORT.md. Yeni işçi worktree veya ekrandaki ürün davranışı yok; normal sahip/kanıt/kodGO/operasyon kapıları değişmedi.

- **Belge:** Auth beklenmeden MOD-0231 koşullu DL3 üretici output/property/sentinel briefi ve MOD-0232 ilk19 context/T2 tekdosya briefi ayrı yazarlarla tamamlandı; ayrı geçmişsiz kontroller UYGUN/açık0. Root65source pininde uyuşmazlık0. Kod0/iki güncel ana hazırlık belgesi; mevcut roadmap istem yolları korundu. Diğer62 MedDRA hücresi ertelenmiş açık kapsam; consumer/normal approval/WP/dispatch/kodGO/operasyon koşulları kapanmadı. Kapanış docs/records/audits/2026-12/pvg-next-preparation-17/REPORT.md. Bu dalga yerel CT commit; push/merge yok, yeni worktree yok. PR568 son gözlemde Ready/open/unmerged; önceki Auth retry test başlamadan kapasite nedeniyle iptal oldu, yeni retry/poll yapılmadı. Önceki satırlardaki draft/aktif zamanlayıcı ifadeleri tarihseldir; tek takip tüketildi ve zamanlayıcı duraklatıldı. Ekranda yeni davranış yok.

- **Belge:** Kullanıcının istediği bc265624e CT dalına exact SHA ile push edildi; kullanıcı aynı CT dalına sonraki normal push yetkisini verdi. Main yalnız yerel CT dalına alındı; iki parent inceleme satırları ve PVG kaynakları korundu. Gerçek tüketici reuse ve81 hücrenin test imzası yerleşimi iki ayrı yazarla tamamlandı; iki düşük atıf bulgusu dar ardıllarda düzeldi, ayrı son belge kontrolleri UYGUN/açık0. Root45 pin girdisi ve minimal revision farkını doğruladı. Bu tur kod0/iki yeni ana hazırlık belgesi; ürün/test/checker/normalgate/kodGO yok. Ali’nin yeni talimatıyla hazırlık sonrasında main uyumu yayımlanıp PR568 incelemeye hazır yapılacak; bu kayıt anında PR taslak, PR merge yok. Kayıt `docs/records/audits/2026-12/pvg-next-preparation-15/REPORT.md`. Önceki EA40/40 yeni başın sonucu değildir; Auth beklenmedi. Ekranda yeni davranış yok.

- **Belge:** ea1518362 yalnız CT dalına normal push edildi; PR568 aynı başta taslak/mergeyok. Sonraki MOD0231 source/composition baseline ve residual soru notu ile MOD0232 81 plan hücresi/DoR ayrı yazarlarla tamamlandı; bağımsız kontroller UYGUN/açık0. MedDRA caller/target/U2 orta bulgusu revision-01 ile kapandı, orijinal KOŞULLU/girdiler korundu. Root196tracked pin doğruladı; inventory-only ve15eski generated gözlem build/coverage kanıtı değil. Mevcut BE-01 composition-only istisna yeni endpoint/operasyon izni vermiyor. Sonraki hazırlıklar yalnız yerel; ürün/test/pack/domain/queue/ledger/normalgate/kodGO yok. Kayıt `docs/records/audits/2026-12/pvg-next-preparation-14/REPORT.md`; plan dizini README güncel. Auth beklenmedi;20:00 yerel tek takip sürer, ekran davranışı değişmedi.

- **Belge:** MOD-0231 alan eşlemesi ve MOD-0232 sözlük gerektirmeyen yedi test ailesi hazırlığı iki ayrı yazarla tamamlandı; ayrı belge kontrolleri UYGUN/açık0. MedDRA köken atfı revision-01 ile kapandı, ilk KOŞULLU ve orijinal girdiler korundu. Root68 kaynak pininde uyuşmazlık0; mevcut pack/formal/HIGH baytları değişmedi. Yeni kod/test/READY/WP/normal gate/approval/Root kod GO yok. Hazırlıklar `docs/roadmap/plans/pvg-next-preparation-2026-12-22/`, kapanış `docs/records/audits/2026-12/pvg-next-preparation-13/REPORT.md`. Bu tur yalnız yerel CT commit; push/PR/merge yok. Ekranda yeni davranış yok. Auth bağımlılık değil; 22 Aralık20:00 Asia/Baku tek seferlik yerel takip ACTIVE.

- **Kural:** PR568 ortak docs-path bakım kaynağı e247, işçi b8fb3a959/CT merge ce690e3a4. H1 acee50ebb bağlı Ubuntu PR CI40/40 ve7/7workflow; gerçek test-merge fa1a0575d ağacında mimari261/261/0skip doğrulandı, bağımsız CR-01 kapandı. Windows yerel10ortam hatası ve engellemeyen IPv6/URI sınırı ayrı kayıtta korunur. Kuyruk VERIFIED; otomatik ACCEPTED/ModuleDone/operasyon kabulü yok. Biten işçi worktree temiz ve entegre doğrulanıp normal Git kaldırmasıyla silindi. Kapanış kayıtları kaynak kodunu değiştirmez; güncel PR kontrol durumu GitHub üzerinde canlı doğrulanır. Kaynak `docs/records/audits/2026-12/pvg-docspath-uri-fix-12/CI-VERIFIED.md`. DL-5/operasyon donuk, PR taslak ve CT merge yapmaz.

- **Karar:** Ali'nin 14 öneri kabulü kayda geçti; AT paket rolü işlendi, QPPV/QA ve diğer kişiler TBD kaldı. Kullanıcının ayrı izniyle main yerelde CT dalına alındı (7f49bafa6); MOD-0231 ve MOD-0232 için iki ayrı resmî inceleme ve iki geçmişsiz HIGH son bakışın tamamı UYGUN, gerçek dört review satırı CT dalında yerel commitlidir. Son pack SHA'ları b5a0eec6… ve 63a574a4…; ayrıntı `docs/records/audits/2026-12/pvg-governance-formal-10/REPORT.md`. İstemler yalnız NONDISPATCH hazırlığıdır; sürüme bağlı insan paket onayı, kayıtlı WP/normal istem ve kod GO verilmedi. Operasyonel runtime ve DL-5'in FU03 DL-3…DL-6 koşulu korunur. Bu paket hazırlığında yeni ürün kodu0; kayıtlar daha sonra PR568 içinde yayımlandı. Aşağıdaki eski Ali yanıtını bekleme satırı tarihsel hazırlık kaydıdır.

- **Belge:** PVG-M1-05 MedDRA D1–D4, PVG-M1-04 Case Processing/Signal Minimum Scope ve PVG-M1-03 tam7 operasyonel onay taslağı hazır; her biri ayrı bağımsız son kontrol UYGUN. Geçmiş AT paket rolü/OD-5 kararları korundu; yeni teknik roller, import/QA-QPPV aktivasyon ve sözleşme/issuer soruları Ali’nin yanıtını bekliyor (0 gün). Taslaklar `docs/roadmap/plans/pvg-owner-decisions-2026-12-21/`; kayıt `docs/records/audits/2026-12/pvg-owner-drafts-07/REPORT.md`. Hiçbir öneri uygulanmış onay değil; yeni READY/kod/gate yok. Bu tur yeni kod0/repo belge7; push/PR/ZIP yok.

- **Karar:** Güncel main `25dc6b7e5` üzerinde FU03 DL-1 ve DL-2 kabul kayıtları var; DL-2 accepted/WP Done/E4. Ali’nin 21 Aralık yönlendirmesiyle bu bağımlılıkların tamamını bekleyerek durulmadı: CT/main PVG READY0 ölçülünce MOD-0230 DL-5 istem taslağı hazırlandı, dağıtılmadı. Kod için exact scope/normal kapılar ve Ali açık PVG izni ayrıca gerekir; FU03 DL-3/4/5/6, imza, korelasyon/değer/QPPV koşulları açık. Kayıt: `docs/records/audits/2026-12/pvg-dl5-worker-prompt-draft-06/REPORT.md`. Taslak işi tamamlandı; yeni ürün kodu yok.

- **Belge:** Ali’nin kullanıcı tarafından iletilen dar izniyle iki UTC alanı için bir sayfalık iç kaynak notu hazırlandı ve CT kaynaklardan doğruladı. Not: `docs/reference/modules/tenant/pharmacovigilance/iki-utc-alani.md`. Kapsam/teslim: `docs/records/decisions/2026-12/pvg-utc-source-note-scope-2026-12-08.md`. Bu tur ürün kodu0/belge3; yeni test veya canlı ölçüm yok. Ekranda yeni davranış yok; push/PR yapılmadı.

- **Belge:** MOD-0230 DL-5 istem taslağı, main DL-1 public sözleşmesi ve güncel DL-2 farkıyla hazırlandı; 50 kaynak pini doğrulandı. Ayrı belge kontrolündeki eksik FU03 DL-5 kimlik eşleme bağımlılığı ardılda kapandı; REVIEW-02 UYGUN yalnız taslak içindir. Tam istem ve manifest tarihli kayıtta korunur: `docs/records/audits/2026-12/pvg-dl5-worker-prompt-draft-06/REPORT.md`. Yeni READY/WP/GO/normal prompt gate/kod dağıtımı yok; ürün/test/ZIP/harici gönderim/push/PR yok. CT yönetim dalı chore/ct/pvg-ct-01; işçi dalı atanmadı. Bu tur CT yeni kod0/repo belge3.

- **Test:** SDK ZIP/Source22 CANCELLED — durduruldu, gerekçe: kendi koyduğumuz kural. Normal Windows PowerShellde global SDK yokluğu doğrulandı; resmî Microsoft8.0.428 kurucusu SHA512/Authenticode doğrulanıp exit0 ile kuruldu. PVG restore0/Release build0(0hata/0uyarı); kök restore1 yalnız sln/csproj yokluğu. Ortam temizlenmiyor. Kayıt: `docs/records/audits/2026-12/pvg-normal-sdk-reset-2026-12-07-01/RECORD.md`.

- **Belge:** S-86 üreticisinin gerçek require kapısı 0; normal v1.1 prompt kapısı keşif aracının CRLF/Git-LF kaynak hash farkını reddetti. Orijinal Git baytlarıyla dış kopyadan yeni keşif ve üretim araç-sürüm denetimi yapıldı, yöntem bağımsız UYGUN. v1.2 normal kapısı 0; ilk üretici teslimi statik incelemede reddedildi; R1 yalnız aynı PS1 düzeltmesidir. Kayıt: `docs/records/audits/2026-11/pvg-s86-dispatch-01/DOR-UPDATE-02.md`.

- **Karar:** Kullanıcı 25 Kasım’da bağımsız incelenmiş S-86 v3 planını «onaylıyorum devam et» ile onayladı. Yeni `WP-0230-S86-PRODUCER-01` yalnız tek audit betiği teslimidir; REWORK. P=f916846f tek dosya/temiz/hash eşliği doğrulandı; bağımsız inceleme 4 HIGH/3 MEDIUM, CT ve yazar tümünü kabul etti. R1 gerçek normal HIGH kapısı 0; yazar P=b0d409fa tek dosya/temiz/hash eşliğinde teslim etti. R1 REWORK; bağımsız tam kaynak incelemesi 2 HIGH/2 MEDIUM grupta beş eksik buldu. Kaynakta 1/5/7 kapalı, 2/3/4/6 kısmi; erken bağımsız yöntem değerlendirmesi tamamlandı: aynı v3/tek PS1 yeterli; R2 REWORK. R2 v1.0 gerçek normal HIGH kapısı 26 Kasım 08:59 UTC’de 0; sekiz dosya ve üç ref sabit, rapor bütünlüğü 0. Yazar PREFLIGHT_OK sonrası 09:02 UTC’de BAŞLADI bildirdi. Yazar/bağımsız ölçücü ayrılır; gerçek require/HIGH PQG geçti; aynı kesin P=c77ddc0b tam statik UYGUN ve altı gerçek hedef RED09:22UTC bağımsız anlam incelemesi UYGUN; ilk ortam19 ayrı korundu. İlk gerçek runtime09:30UTC SDK restore16 ile başarısız, runner2/outside-out migration nedeniyle completed record yok. R3 normalv1.1 kapı0/P=f3e5422b/altıRED uygundu; actualnative+7SDK0 sonrası2b common code-set casecollision15 ile durdu. R3 REWORK. R4 P=edb7fc2 tam statik/input ve altı gerçek RED incelemesi UYGUN; actual Collect native+7 SDK+2b/6b sonrasında 209 testten 208 Passed/1 Failed ile durdu. Windows ACL restore SDDL postcondition hatası nedeniyle R4 BLOCKED; yeni dar kaynak geçişi kullanıcı tarafından onaylandı; rev23/v4 metadata C=5fdf7e446 olarak commit edildi;198girdili normal ZIP doğrulandı, S-94 istek35 iki orta bulgusu ayrı yazarla düzeltildi; d25026522/0fe3... son sürüm istek36 ile resmî UYGUN aldı, aynı199girdili ZIP üzerinde geçmişsiz HIGH son bakış37 de UYGUN aldı. Gerçek iki inceleme/HIGH deferred onay kaydı ile normal paket check1d4/deferred0 geçti. Windows R1 actual require0 ve normal HIGH registered0 geçti; ayrı Root CODE GO11:45:59UTC sonrası author PREFLIGHT_OK11:50:16UTC; ilk adayda normal SDK0/source-only UYGUN sonrası passive observer02 ile gerçek hedef1FAIL/known1 ölçüldü; currentframe source-info hatası için aynı Windows gövdesinde ITERATION-02/PDB bağlama code-build GO verildi; ikinci kaynak8d6/raw için source02 ve normal ham kanıt UYGUN. AuthorF=c97efc9b3683f90dfa09650f9be875deb9b26cfc clean/tekdosya localcommit; hedef1/full456/exact35 Passed, test0/known0/zeroSkip. İlk NEG01 observer98/driver98/test1 ile STOP/0çift ve SUPERSEDED; ayrı R1v1.3/44source tamHIGH02/normalCHECK02actual0/integrity0 doğrulandı. R1 SOURCE04 statikUYGUN sonrası ayrıölçüm NEG01nativecapture98 ile durdu/0geçerliçift; REWORK. R2v1.0HIGH3engel tarihsel kalır; ardılv1.1 tamHIGH/registered0 ve kaynak kapanışı sonrası1/8ileREWORK;listenerPathnullilkSTOP. Onay: `docs/records/decisions/2026-11/pvg-mod0230-s86-verification-approval-01.md`.

- **Karar:** PR #460, 25 Kasım 11:25:42 Asia/Baku'da GMG-ERP (K3, HIGH) tarafından merge commit ile main'e alındı. Yazar ElikPenco (K5) ile farklı kişi şartı doğrulandı. Katı main paket onay kapısı 0; insan adımı tamamlandı.
- **Test:** PR başı b563 üzerinde beş zorunlu kontrol dahil 40 kontrol ve yedi workflow ilk denemede başarılı; bağımsız nihai teknik hazırlık UYGUN. Main'in kendi dört push workflow'u ayrıca geçti: API456/Reg211, aynı API TRX'te üç AC45 hedefi; JS5577, Web4585, mimari231, kiracı3. Adı verilen bu süitlerde hata/atlama yok.
- **Ekran:** Main'e arada giren Procurement değişiklikleri nedeniyle yedi SharedResource blobu PR başından farklı; yalnız Perm.Entity.MASTER eklendi, PVG metinleri korundu. Rev22'nin diğer20 ürün blobu aynı. Eski birleşik35GET ve negatif kontroller kendi kaynaklarına bağlıdır, main sonrasında yeniden yapılmış sayılmaz.
- **Arka uç:** Altı alt işin ürünleri main’dedir. Parent için teknik E2 uygunluk görüşü yerel CT kaydındadır; genel kuyruk kapısı altı eski kabulün paket sürüm bağını reddettiğinden parent IN_PROGRESS ve önceki bağlantısı korunur. Yeni ACCEPTED/DONE veya E4/E5 kararı yok.
- **Karar:** Beş bitmiş işçi çalışma klasörü kaldırıldı: registry/shared/views uygulama arşivi, win-r2/web normal Git kaldırma. Eski Windows worktree'sindeki iki unstaged .cs dosyası değişmeden korunuyor; CT ve diğer domain worktree'leri korunur.
- **Belge:** Main ve temizlik kaydı `docs/records/audits/2026-11/pvg-pr460-post-merge-01/REPORT.md`; parent E2 kaydı `docs/records/audits/2026-11/pvg-dl12-parent-e2-integration-01/REPORT.md`. Eski H51/H82/d6 başarısızlıkları tarihli ham kayıtlarıyla korunur.
- **Kural:** Operational runtime kapısı kapalı. E4/E5, G-23/KK-8 ve maskeleme/izin/denetim sahiplik önkoşulları için gerçek işletim kanıtı ve ayrı yetki gerekir; bu kayıt ekranı gerçek hasta verisine açmaz.

## Teslim dilimleri

| Dilim | Konu | Kaynak kuyruk görünümü |
| --- | --- | --- |
| DL-1 | Ortak çerçeve | Ayrı WP satırı yok; paket/backlog üzerinden izlenir |
| DL-2 | Alım sözleşmesi ve alanlar | 2 INTEGRATED |
| DL-3 | Host ve yapılandırma | 4 ACCEPTED, 1 SUPERSEDED |
| DL-4 | API ve kimlik/kiracı | 1 ACCEPTED, 3 INTEGRATED |
| DL-5 | Denetim kaydı | Ayrı WP satırı yok; paket/backlog üzerinden izlenir |
| DL-6 | İzin anahtarları | 1 INTEGRATED |
| DL-7 | Kiracı ekranı | 3 INTEGRATED, 1 REWORK, rev22 shared INTEGRATED, views INTEGRATED (ortak iş DL-6/DL-11 eki de taşır) |
| DL-8 | Gateway rotaları | 1 ACCEPTED |
| DL-9 | Operasyonel çalışma | Ayrı WP satırı yok; paket/backlog üzerinden izlenir |
| DL-10 | Mongo kalıcılık | 1 INTEGRATED, 1 REWORK |
| DL-11 | Kapalı katalog kaydı | 1 INTEGRATED |
| DL-12 | Düzenlemede veriyi koruma | 6 INTEGRATED,3 IN_PROGRESS (parent,Windows R1,R5), SDK destek1 REWORK,4 REWORK (NEG R1/0çift,R2/1çift,R3/0çift,R4/0çift),1 SUPERSEDED (ilk NEG STOP); E2 bekliyor |

Bu özet alt işlerin durumunu sayar; tüm dilimlerin kabul edildiği veya operasyonun açıldığı sonucu çıkarılmaz.

## Kuyruk özeti

**Güncel doğrulama engeli:** Altı eski ACCEPTED satırı silinmedi; güncel paket-onay zinciriyle denetimleri altı hata veriyor. Yeni kabul veya kuyruk PASS iddiası yok.

`ACCEPTED`:6, `BLOCKED`:1, `CANCELLED`:1, `DISCOVERED`:10, `INSPECTED`:1, `INSPECTION_REQUIRED`:4, `INTEGRATED`:19, `IN_PROGRESS`:3, `REWORK`:11, `SUPERSEDED`:2. Toplam **58**; SDK01 REWORK ve SDK02 CANCELLED; normal SDK kuruldu, bu bir WP kabulü değil. Altı eski kabul sürüm bağı kusuru korunur; kuyruk PASS veya yeni ACCEPTED yok.

## Şimdi ve sırada

- [ ] **Test: AC45 R5 kaynak hazırlığı** — IN_PROGRESS; Source05 exact9 hazırlanmış ve donmuştur. V/F2 proof OPEN ve üç ret guardı sürer; Özel SDK ZIP/Source22 CANCELLED; normal SDK kuruldu ve PVG build geçti. R5/AC45 ölçümü yeniden başlatılmadı; sekiz negatif/restore çift tamamlanmadı.

- [ ] **Test: AC45 R4 ilk durma** — REWORK/0 çift; edinilemeyen testhost kimliği kabul engeli, mevcut GO tüketildi. Yeni yöntem yalnız tasarım ve bağımsız belge incelemesi hazırlığında. Kaynak: `docs/records/audits/2026-12/pvg-acl-neg-r4-01/G4-FIRST-STOP-CT-DISPOSITION-01.md`.

- [x] **Belge: AC45 R4 kaynak hazırlığı** — Source02b FULL UYGUN ve Root benimsemesi, ayrı ölçüm GO kaydedildi; tek girişim bağımsız E2/Root hükmüyle REWORK/0çift. Kaynak: `docs/records/audits/2026-12/pvg-acl-neg-r4-01/G4-FIRST-STOP-REPORTED-01.md`.

- [ ] **Test: AC-45 R3 ilk STOP** — REWORK/0 çift, bağımsız E2/Root benimsedi. Tek restore testPassed fakat CIM0/observer98; kalan7çalışmadı. R4 ardılı ölçüm REWORK/0çift; R3 tekrar açılmaz. Kaynak: `docs/records/audits/2026-12/pvg-acl-neg-r3-01/G3-FIRST-STOP-CT-DISPOSITION-01.md`.

- [ ] **Test: Windows ACL iki PID araması R2** — `WP-0230-DL12-ACL-NEG-01-R2` · `REWORK`;NEG011/8,NEG02observer98/driver98,mutantkorunur; R3 ardılı da REWORK0/8, R4 ardılı ölçüm REWORK/0çift. Kaynak: `docs/records/audits/2026-11/pvg-acl-neg-r2-01/G2-FIRST-STOP-CT-DISPOSITION-01.md`.

- [ ] **Test: Windows ACL sekiz bağımsız negatif R1** — `WP-0230-DL12-ACL-NEG-01-R1` · `REWORK`;ilkSTOP0/8 doğrulandı,failedWT/outkorunur. Çevrimdışı kapsam incelemesi UYGUN; R2v1.0HIGH3engel tarihsel; ardılv1.1 R2 ölçümünde1/8ileREWORK;listenerPathnullilkSTOP. Kaynak: `docs/records/audits/2026-11/pvg-acl-neg-r1-01/FIRST-STOP-CT-DISPOSITION-01.md`.

- [ ] **Test: Windows ACL kaynak düzeltmesi R1** — `WP-0230-DL12-PREP-WIN-R1` · `IN_PROGRESS`; frozen author `c97efc9b3683f90dfa09650f9be875deb9b26cfc`, tekdosya localcommit/clean; final source02 ve normal ham kanıt bağımsız UYGUN. Hedef1/full456/exact35 Passed, zeroSkip/test0/known0; sekiz bağımsız negatif/restoreGREEN bekliyor, F henüz delivery dalında değil.

- [ ] **Test: S-86 dependency-code R4** — `WP-0230-S86-PRODUCER-01-R4` · `BLOCKED`; P=edb7fc2 iki satırlık düzeltme, tam statik/input ve altı gerçek RED bağımsız UYGUN. Tek gerçek Collect 12:36–12:37 UTC: native ve yedi SDK adımı 0, ortak 2b/6b geçti; filtreli testlerde 208 Passed/1 Failed/0 atlama, child16. Sabit M Windows ACL restore metin eşliği hatası; yeni kaynak yetkisi olmadan test değiştirilmez. Gerçek verify0 child16'yı korudu; 32 PID yok ve 5000/5011 boş. Kayıt: `docs/records/audits/2026-11/pvg-s86-producer-r4-dispatch-01/RUNTIME-CT-DISPOSITION.md`. Yeni kabul/Module Done yok; governance ACCEPTED temsili de açık. Dar kaynak geçişi ve resmî Codex seçimi onaylandı; kayıtlar `pvg-mod0230-acl-source-transition-owner-approval-01.md` ve `pvg-mod0230-rev23-codex-review-selection-01.md`. Rev23 son exact0fe3... sürümü istek36 ile UYGUN; gerçek üretim inceleme satırı oluşturuldu. Geçmişsiz Codex37 HIGH son bakış da UYGUN; üretim review-row ve HIGH deferred row gerçek0. Normal paket check1d4/deferred0 geçti; Windows R1 actual require0/normal HIGH registered0 ve ayrı Root CODE GO sonrası IN_PROGRESS; eski R4 BLOCKED korunur. Paketleme: `docs/records/audits/2026-11/pvg-acl-source-transition-01/REV23-REVIEW-PACKAGING-01.md`.

- [ ] **Test: S-86 Windows araç ortamı R3** — `WP-0230-S86-PRODUCER-01-R3` · `REWORK`; yöntem CT decided, kesin67dosya kaynaklı v1.1 prompt bağımsız HIGH UYGUN/review-check0 ve gerçek normal HIGH kapısı0; kaynak/ref tanıkları sabit, rapor bütünlüğü0, yazar PREFLIGHT_OK; yazar kesin P=f3e5422b tek dosya/temiz ve Git/raw/FINAL/WIP02 byte-eşliğinde teslim etti. Kesin P’nin bağımsız tam kaynak ve input/operator incelemesi UYGUN, CT benimsedi; aynı SHA’da11:05UTC altı gerçek hedef RED ve bağımsız anlam incelemesi UYGUN; actualnative+7SDK0 sonrası2b bağımlılık-code karşılaştırması HIGH isim gölgelemesiyle15 durdu. R3failedM2/raw korunuyor; R4 dar yöntem hazırlığı, henüz yeni kod GO yok.

- [ ] **Test: S-86 üretici R2 beş dar bağ** — `WP-0230-S86-PRODUCER-01-R2` · `REWORK`; aynı v3/tek PS1, gerçek normal HIGH kapısı0, bağımsız inceleme ve yazar PREFLIGHT_OK; yazar kesin P=c77ddc0b tek dosya/temiz ve Git/raw byte-eşliğinde teslim etti. Kesin P’nin tam kaynak bağımsız incelemesi UYGUN, CT benimsedi; aynı SHA’da gerçek altı RED ve bağımsız anlam incelemesi UYGUN; ilk bounded runtime SDK ortam kusurunda durdu, runner2 ve failed M korunuyor; R3 yöntem kararı çözümlendi; yeni normal kapı/GO bekleniyor. Yetki: docs/records/decisions/2026-11/pvg-mod0230-s86-producer-r2-method-scope-01.md.

- [ ] **Test: S-86 üretici R1 düzeltmesi** — `WP-0230-S86-PRODUCER-01-R1` · `REWORK`; gerçek normal HIGH kapı0 sonrasında teslim edilen P′ statik incelemede reddedildi; erken yöntem kararı tamamlandı; R2 beş bağ kaynakta/RED’de kapanmış, ilk SDK koşusu yeni ortam kusurunda durmuştur; ayrı R3 hazırlığı yürür. İlk P çalıştırılmadı.

- [x] **Karar: PR #460 main birleşmesi ve beş işçi temizliği** — `22d30cc7`; kayıt: `docs/records/audits/2026-11/pvg-pr460-post-merge-01/REPORT.md`.
- [ ] **Belge: DL-12 E2 teknik entegrasyon kapanış taslağı** — teknik görüş UYGUN; S-86 nedeniyle altı tarihsel kabul için onaylanan v3 yeniden kanıt/ardıl kayıt planı yürütme hazırlığında. Parent kuyruk durumu IN_PROGRESS.

- [ ] **Ekran: yedi dil yardım/başlık/izin etiketleri ve Frenchnav** — `WP-0230-DL7-CI-SHARED-01` · `INTEGRATED`; rev22 tam23sharedyol, tekwriter. Kaynak: pvg-rev22-dispatch-02/STATE-JOURNAL.md.
- [ ] **Ekran: dört PVG sayfasının gerçek PageCode kimliği** — `WP-0230-DL7-CI-VIEWS-01` · `INTEGRATED`; yalnız4atama. Kaynak: aynıgünlük.

Aşağıdaki eski H51/önceki prompt ölçümleri tarihî E2 kayıtlarıdır; bugünün CI/PR durumu üstteki Güncelodak satırlarıdır. Yeni sonuçlar geçmişhamkanıtın üzerine yazılmaz.

- [ ] **Arka uç: Edit sırasında kayıt verisini eksiksiz koruma** — `WP-0230-DL12` · `IN_PROGRESS`
  - Kapsam/kuyruk kaydı: BE/L10N/FE ve üç hazırlığın ürünleri main'de. Parent E2 teknik uygunluğu yerel CT taslağıdır; genel kuyruk kapısında eski altı kabul için S-86 yeniden bağlama gerekiyor. E4 gerçek işletim kabulü erteli, operasyon kapısı kapalı. Yeni E2 entegrasyon taslağı: `docs/records/audits/2026-11/pvg-dl12-parent-e2-integration-01/REPORT.md`.
  - Kanıt/karar: `docs/records/audits/2026-11/pvg-dl12-feature-dor-01/READY-v1.1.md`.
- [ ] **Test: Windows Mongo ve tek erişim güvenliği testi hazırlığı** — `WP-0230-DL12-PREP-WIN` · `INTEGRATED`
  - Kapsam/kuyruk kaydı: MOD-0230 DL-12 — Windows test hazırlığı: donmuş iki harness/guard dosyası ve üçüncü dosyada yalnız onaylı ACL test gövdesi; toplam üç test yolu, gerçek395/35Mongo/sabotaj; parent feature değişmez
  - Kanıt/karar: `docs/records/audits/2026-11/pvg-dl12-prep-win-r2-01/DOR.md`.
- [ ] **Test: Gerçek tarayıcı–MVC–servis–depo test bağlantısı** — `WP-0230-DL12-PREP-WEB` · `INTEGRATED`
  - Kapsam/kuyruk kaydı: MOD-0230 DL-12 — sınırlı Web alias/Node-jsdom gerçek MVC-PVG-store test bağlantısı ve iki CI hazırlık adımı, yalnız üç onaylı yol; feasibility kendi çıktısı, parent veri-koruma feature değişmez
  - Kanıt/karar: `docs/records/audits/2026-11/pvg-dl12-prep-web-integration-01/VERIFY-WEB-INTEGRATION.txt`.
- [ ] **Kural: Ortak regresyon kaydındaki beş eski XML tetikleyicisi** — `WP-0230-DL12-REGISTRY-01` · `INTEGRATED`
  - Kapsam/kuyruk kaydı: MOD-0230 DL-12 — insan XMC onaylı ortak regresyon kaydında yalnız beş fixed rerun_trigger hücresinden ölü ,*.xml öğesini kaldırma; ürün/guard değişmez
  - Kanıt/karar: `docs/records/decisions/2026-11/pvg-mod0230-extra-scope-approval-01.md`.

- [ ] **Arka uç: düzenlenebilirlik, sürüm ve eksiksiz detay yanıtı** — `WP-0230-DL12-BE` · `INTEGRATED`
  - Kesin aday67005d85137f61ffe8c24eabb46bcd2cf15b9d87,11metot/N60. İşçiAPI456 veReg211,21negatif kontrol raporladı; bağımsız freshAPI456/Reg211 ve4checker/capture0, üçkritik compiled RED→restored GREEN tekrar; finalE2 UYGUN0. CT noff0f9bedbbe entegre; sonraki birleşik runtime baseline.
  - Kanıt/karar: `docs/records/audits/2026-11/pvg-dl12-be-independent-01/REVIEW.md`.
- [ ] **Ekran: düzenlenemez kayıt mesajının yedi dil çevirisi** — `WP-0230-DL12-L10N` · `INTEGRATED`
  - 43f856f22f0549be1d61fab09d40086b755661ba bağımsızUYGUN0 sonrası CTnoff77ecab323fc731d157cedeae63d653bb604517db ile entegre.7XML112/parity/old111korunur, yalnız7satır. FEbridge/runtime ayrı.
  - Kanıt/karar: `docs/records/audits/2026-11/pvg-dl12-l10n-01/CT-INTEGRATION.json`.
- [ ] **Ekran: gerçek düzenleme kaydında veriyi koruma** — `WP-0230-DL12-FE` · `INTEGRATED`
  - Kesin aday fbcb33533daacb9ae5b3b215736ad14d2b466c11, altı onaylı yol. Bağımsız teknik E2 UYGUN/açık0; kendi taze Web78/JS39/API456/Reg211, sıfır hata/skip, capture6CLI0 ve 11 ayrı mutant RED→GREEN. 47 corpus+112shape gerçek tarayıcı/MVC/API/depo zincirinde ölçüldü; raw zaman/null/boş/dizi düzeni korunur. CT noff3881b13b4a7238326d41e1b777916c248a34cdaf, altı blob adayla birebir; BE/L10N ve donmuş kaynaklar değişmedi. Birleşik CT filtresiz Web4584/1 ve mimari230/1,0skip; tüm78PVG testi geçti. Genel iki FAIL açık; yeni ACCEPTED/E4/canlı kullanım onayı yok.
  - Kanıt/karar: `docs/records/audits/2026-11/pvg-dl12-fe-independent-02/CT-INTEGRATION.json`, `docs/records/audits/2026-11/pvg-final-integration-01/CT-DISPOSITION.md`.

## Karar bekleyenler

- [x] **Karar: SDK için ikinci tek deneme kapsamı** — sahibi2026-12-04 bu sohbette onayladı. Ayrı WP02 PLANNED; full exact kaynak/inceleme/normal gate/Root GO ve actual tool acceptance beklenir. Kayıt: `docs/records/audits/2026-12/pvg-acl-neg-r5-01/SDK-RETRY-OWNER-APPROVAL-02.md`.

- [ ] **Karar: operasyonel runtime için açık sahip onayları listesi (RBAC, FieldSecurity, AuditEvent, WorkflowTransitionGate, EvidenceLin…** — `PVG-M1-03` · `INSPECTION_REQUIRED`
  - Kapsam/kuyruk kaydı: MOD-0230 Case Intake & Triage — operasyonel runtime için açık sahip onayları listesi (RBAC, FieldSecurity, AuditEvent, WorkflowTransitionGate, EvidenceLink, TraceBundle, Retention/LegalHold); onay değildir
  - Kanıt/karar: `docs/records/audits/2026-10/pvg-m1-01-discovery-01/RECORD.md`.
  - Tarihsel kuyruk envanteri; başka modülün güncel kod/runtime durumu bu oturumda yeniden ölçülmedi.
- [ ] **Karar: başlanmış (yalnız domain/uygulama sözleşme sınıfları ve testler; API, kalıcılık, UI yok): paket sahibi ataması (künyede TB…** — `PVG-M1-04` · `INSPECTION_REQUIRED`
  - Kapsam/kuyruk kaydı: MOD-0231 Case Processing — başlanmış (yalnız domain/uygulama sözleşme sınıfları ve testler; API, kalıcılık, UI yok): paket sahibi ataması (künyede TBD) ve Signal Minimum Scope sonraki iş paketi taslağı
  - Kanıt/karar: `docs/records/audits/2026-10/pvg-m1-01-discovery-01/RECORD.md`.
  - Tarihsel kuyruk envanteri; başka modülün güncel kod/runtime durumu bu oturumda yeniden ölçülmedi.
- [ ] **Karar: başlanmış (yalnız sözleşme sınıfları ve testler): MedDRA sözlük/sürüm kaynak sözleşmesi (lisans, içe aktarma sahipliği) ka…** — `PVG-M1-05` · `INSPECTION_REQUIRED`
  - Kapsam/kuyruk kaydı: MOD-0232 MedDRA Coding — başlanmış (yalnız sözleşme sınıfları ve testler): MedDRA sözlük/sürüm kaynak sözleşmesi (lisans, içe aktarma sahipliği) kararı ve paket sahibi ataması
  - Kanıt/karar: `docs/records/audits/2026-10/pvg-m1-01-discovery-01/RECORD.md`.
  - Tarihsel kuyruk envanteri; başka modülün güncel kod/runtime durumu bu oturumda yeniden ölçülmedi.

- **Kural:** Ortak resx-check gerçekFAIL: CT/main aynasında11[X],175eksik mainileaynı; PVGikiNavanahtarı7/7dilmevcut. TekyeniFrench literalaynılık için ANSMkelimekullanımı ayrıca değerlendirildi; araçFAILkorunur, sayfaçevirisi/E2/runtimeyerinegeçmez. Kanıt: docs/records/audits/2026-11/pvg-shared-resx-audit-01/CT-REVIEW.md.

## Sonraki fazlar

- **Test:** Mevcut PVG JS süiti ilk ölçümde34/34PASS,0skip;33kaynak f3f718b7 ile aynı. L10N öncesi başlangıçtır, son FE-ready baseline veya no-loss kabulü değildir; `docs/records/audits/2026-11/pvg-dl12-js-initial-baseline-01/README.md`.

- **Test:** Değişmemiş arka uç başlangıcı fbfcf0a4 yeni snapshotında211/211PASS,0skip ve gerçek known-failures0; [başlangıç raporu](../../../../docs/records/audits/2026-11/pvg-dl12-be-baseline-01/VERIFY-BE-BASELINE.txt). Yeni feature veya no-loss kabulü değildir.

- **Belge:** Onaylı DL12 için [paralel teslim planı](../../../../docs/roadmap/plans/pvg-mod0230-dl12-parallel-delivery-plan-2026-11-20.md): hazırlık, arka uç, yedi dil ve ekran/MVC teslimleri CT dalına entegre. Sonraki adım, genel test kırmızıları açık tek taslak PR; kesin PR kaynağında CI ve bağımsız insan birleştirmesi bekleniyor.

Bu bölümde ayrı kuyruk satırı yok.

## Bizim takipler

- [ ] **Belge: Keşif kararları: MOD-0230 Case Intake & Triage, MOD-0231 Case Processing, MOD-0232 MedDRA Coding için verify_module_id.py …** — `PVG-M1-01` · `INSPECTION_REQUIRED`
  - Kapsam/kuyruk kaydı: Keşif kararları: MOD-0230 Case Intake & Triage, MOD-0231 Case Processing, MOD-0232 MedDRA Coding için verify_module_id.py --discover (2026-10-19, üçü de çıkış 3 — mevcut modül); raporların commit'i ve her bulgunun kararı
  - Kanıt/karar: `docs/records/audits/2026-10/pvg-m1-01-discovery-01/RECORD.md`.
  - Tarihsel kuyruk envanteri; başka modülün güncel kod/runtime durumu bu oturumda yeniden ölçülmedi.
- [ ] **Belge: yapılmış ama bitmemiş (API, bellek içi depo, Gateway route, tenant UI var; operasyonel runtime kapalı): kanıt envanteri, E…** — `PVG-M1-02` · `INSPECTED`
  - Kapsam/kuyruk kaydı: MOD-0230 Case Intake & Triage — yapılmış ama bitmemiş (API, bellek içi depo, Gateway route, tenant UI var; operasyonel runtime kapalı): kanıt envanteri, E3/E4 eksikleri, kabul kaydı olmayan işler; kod yok
  - Kanıt/karar: `docs/records/audits/2026-10/pvg-m1-02-inspection-01/INSPECTION-NOTE.md`.
  - Tarihsel kuyruk envanteri; başka modülün güncel kod/runtime durumu bu oturumda yeniden ölçülmedi.
- [ ] **Arka uç: kayıt sürümü ve eşzamanlılık: IPvgIntakeDraftStore.ReplaceAsync beklenen sürümü alır, bulunamadı ile sürüm çakışmasını ayı…** — `WP-0230-DL2A` · `INTEGRATED`
  - Kapsam/kuyruk kaydı: MOD-0230 DL-2 (kısım A) — kayıt sürümü ve eşzamanlılık: IPvgIntakeDraftStore.ReplaceAsync beklenen sürümü alır, bulunamadı ile sürüm çakışmasını ayırır; uygulama servisindeki üç ReplaceAsync çağrısı; bellek içi depo; kabul BG-12, BG-13; pvg-regpv-base 0 kırmızı; Mongo / migration / API / MVC kapsam dışı
  - Kanıt/karar: `docs/records/audits/2026-10/pvg-wave1-integration-01/INTEGRATION.md`.
  - Yalnız entegre; ayrı CT kabulü veya operasyon başarısı sayılmaz.
- [ ] **Arka uç: alım alanlarının ölçülebilir kısmı (AL-1…AL-7, EK-1…EK-5, KR-1…KR-5): alan tanımları, doğrulama ve neden kodları, Create /…** — `WP-0230-DL2B` · `INTEGRATED`
  - Kapsam/kuyruk kaydı: MOD-0230 DL-2 (kısım B) — alım alanlarının ölçülebilir kısmı (AL-1…AL-7, EK-1…EK-5, KR-1…KR-5): alan tanımları, doğrulama ve neden kodları, Create / Update / Triage eşlemesi; kabul AC-21, AC-23, AC-25, AC-27, AC-29; sözleşme bekleyen AC-22, AC-24, AC-26, AC-28, AC-30 kapsam dışı; MDM / CRM / kişi dizinine yazma yok (XMC-001)
  - Kanıt/karar: `docs/records/audits/2026-10/pvg-wave2-integration-01/INTEGRATION.md`.
  - Yalnız entegre; ayrı CT kabulü veya operasyon başarısı sayılmaz.
- [x] **Geçit: Gateway: ocelot.json içindeki dört MOD-0230 route girdisi (yalnız integration-agent); kabul BG-16, Gateway üzerinden smoke…** — `WP-0230-DL8` · `ACCEPTED`
  - Kapsam/kuyruk kaydı: MOD-0230 DL-8 — Gateway: ocelot.json içindeki dört MOD-0230 route girdisi (yalnız integration-agent); kabul BG-16, Gateway üzerinden smoke çağrısı servisin sonucunu döndürür; canlı deneme öncesi tek-CT kuralı (kart §7a/5); Gateway ara katmanı ve diğer route'lar kapsam dışı
  - Kanıt/karar: `docs/records/audits/2026-11/pvg-dl8-acceptance-06/RECORD.md@3ed5cb00a5cbdbb595f8a349cc67e3f9b3048053`.
- [x] **Arka uç: host açılışı: üretim benzeri açılışta beş zorunlu bağımlılıktan biri eksikse ret, sağlık hazırlığı, Program.cs'in yeni kur…** — `WP-0230-DL3A` · `ACCEPTED`
  - Kapsam/kuyruk kaydı: MOD-0230 DL-3 (kısım A) — host açılışı: üretim benzeri açılışta beş zorunlu bağımlılıktan biri eksikse ret, sağlık hazırlığı, Program.cs'in yeni kurulum yöntemini gerçekten çağırması; kabul BG-8; BG-9 (DL3B) ve BG-10 (OD-PVG-6) kapsam dışı; WP-0230-DL3'ün yerine
  - Kanıt/karar: `docs/records/audits/2026-11/pvg-dl3a-acceptance-02/RECORD.md@3ed5cb00a5cbdbb595f8a349cc67e3f9b3048053`.
- [x] **Arka uç: yapılandırma taraması: commit edilmiş yapılandırma, başlatma profili, iş akışı ve dağıtım dosyalarında operasyonel bayrakl…** — `WP-0230-DL3B` · `ACCEPTED`
  - Kapsam/kuyruk kaydı: MOD-0230 DL-3 (kısım B) — yapılandırma taraması: commit edilmiş yapılandırma, başlatma profili, iş akışı ve dağıtım dosyalarında operasyonel bayrakların ve üretim benzeri ortamda test adaptörünün yakalanması; kabul AC-9; DL3A'dan sonra, aynı test dosyası; WP-0230-DL3'ün yerine
  - Kanıt/karar: `docs/records/audits/2026-11/pvg-dl3b-acceptance-04/RECORD.md@f048aa327e4c5fb57aea69c40f2560794d961827`.
- [ ] **API: API: AC-7 yetkisiz çağıran doğrulama kodu almaz (doğrulama izin kapısından sonra), AC-19 sürüm taşıması (PUT / triage / ro…** — `WP-0230-DL4A` · `INTEGRATED`
  - Kapsam/kuyruk kaydı: MOD-0230 DL-4 (kısım A) — API: AC-7 yetkisiz çağıran doğrulama kodu almaz (doğrulama izin kapısından sonra), AC-19 sürüm taşıması (PUT / triage / route beklenen sürüm, GET ve liste sürüm döndürür, çakışma 409), AC-31 istek ve yanıt kayıtları revizyon 04 alanları ve seçim çifti; AC-5 (OD-PVG-2) ve AC-6 (OD-PVG-3) kapsam dışı (WP-0230-DL4B)
  - Kanıt/karar: `docs/records/audits/2026-10/pvg-wave3-integration-01/INTEGRATION.md`.
  - Yalnız entegre; ayrı CT kabulü veya operasyon başarısı sayılmaz.
- [x] **Arka uç: host: boş ASPNETCORE_ENVIRONMENT = Production (K3, DALGA2-01) ve Program'ın ASPNETCORE_URLS okumasının korunması; AC-10 (O…** — `WP-0230-DL3C` · `ACCEPTED`
  - Kapsam/kuyruk kaydı: MOD-0230 DL-3 (kısım C) — host: boş ASPNETCORE_ENVIRONMENT = Production (K3, DALGA2-01) ve Program'ın ASPNETCORE_URLS okumasının korunması; AC-10 (OD-PVG-6) kapsam dışı
  - Kanıt/karar: `docs/records/audits/2026-11/pvg-dl3c-acceptance-02/RECORD.md@3ed5cb00a5cbdbb595f8a349cc67e3f9b3048053`.
- [ ] **Arka uç: izin anahtarı ailesi: PvgIntakeDraftApplicationService.cs satır 7–11'deki beş sabit pvg.case-intake-triage.{create,update,…** — `WP-0230-DL6` · `INTEGRATED`
  - Kapsam/kuyruk kaydı: MOD-0230 DL-6 — izin anahtarı ailesi: PvgIntakeDraftApplicationService.cs satır 7–11'deki beş sabit pvg.case-intake-triage.{create,update,read,triage,route} ve PvgApplicationContractShapeTests; kabul AC-4 (MOD-0230 yüzeyine daraltılmış tarama); katalog/seed/grant ve denetleyici öznitelikleri kapsam dışı (DL-7)
  - Kanıt/karar: `docs/records/audits/2026-10/pvg-wave4-integration-01/INTEGRATION.md`.
  - Yalnız entegre; ayrı CT kabulü veya operasyon başarısı sayılmaz.
- [x] **Arka uç: host: Pvg:Runtime:OperationalRuntimeAuthorized=true iken Pvg:Runtime:ApprovalReference zorunlu, yoksa üretim benzeri açılı…** — `WP-0230-DL3D` · `ACCEPTED`
  - Kapsam/kuyruk kaydı: MOD-0230 DL-3 (kısım D) — host: Pvg:Runtime:OperationalRuntimeAuthorized=true iken Pvg:Runtime:ApprovalReference zorunlu, yoksa üretim benzeri açılış reddi; commit edilmiş her ApprovalReference değerinin onay kayıtlarında bulunduğunu ölçen CI denetimi; kabul AC-10 (ODPVG6-01)
  - Kanıt/karar: `docs/records/audits/2026-11/pvg-dl3d-acceptance-02/RECORD.md@3ed5cb00a5cbdbb595f8a349cc67e3f9b3048053`.
- [ ] **API: API: servis JWT doğrular, kiracı X-Tenant-Id = token TenantId, aktör konu claim'i, X-Diten-* yok sayılır; kabul AC-5 (ODPV…** — `WP-0230-DL4B` · `INTEGRATED`
  - Kapsam/kuyruk kaydı: MOD-0230 DL-4 (kısım B) — API: servis JWT doğrular, kiracı X-Tenant-Id = token TenantId, aktör konu claim'i, X-Diten-* yok sayılır; kabul AC-5 (ODPVG2-01); AC-6 (OD-PVG-3) kapsam dışı (WP-0230-DL4C)
  - Kanıt/karar: `docs/records/audits/2026-10/pvg-wave4-integration-01/INTEGRATION.md`.
  - Yalnız entegre; ayrı CT kabulü veya operasyon başarısı sayılmaz.
- [ ] **Ekran: ekran temeli: AC-1 _LayoutTenantShell, AC-2 [HasPermission] pvg.case-intake-triage.* (10/10 eylem), AC-3 UAS-001 yetkisiz …** — `WP-0230-DL7A` · `INTEGRATED`
  - Kapsam/kuyruk kaydı: MOD-0230 DL-7 (kısım A) — ekran temeli: AC-1 _LayoutTenantShell, AC-2 [HasPermission] pvg.case-intake-triage.* (10/10 eylem), AC-3 UAS-001 yetkisiz yanıt, AC-14 liste doğrulayıcısı (OD-PVG-10 bilinen sapma), AC-15 yedi dil resx, AC-20 sayfalama + toplam/süzülmüş sayı + sürüm taşıması ve 409 kontrollü hata
  - Kanıt/karar: `docs/records/audits/2026-11/pvg-wave7-integration-01/INTEGRATION.md`.
  - Yalnız entegre; ayrı CT kabulü veya operasyon başarısı sayılmaz.
- [x] **API: API: salt okunur GET /api/v1/pv-case-intake-triage/options; tek kaynak PvgIntakeOptionSets (rapor türü, ürün rolü, ülke 'u…** — `WP-0230-DL4D` · `ACCEPTED`
  - Kapsam/kuyruk kaydı: MOD-0230 DL-4 (kısım D) — API: salt okunur GET /api/v1/pv-case-intake-triage/options; tek kaynak PvgIntakeOptionSets (rapor türü, ürün rolü, ülke 'unknown'); JWT 401 + kiracı bağlamı (DL4B ile aynı); kiracı verisi ve izin anahtarı yok; 'options' ayrılmış yol parçası; kabul AC-34 (rev 13, SECENEK-01); ocelot.json değişmez (mevcut kayıt route'u)
  - Kanıt/karar: `docs/records/audits/2026-11/pvg-dl4d-acceptance-04/RECORD.md@3ed5cb00a5cbdbb595f8a349cc67e3f9b3048053`.
- [ ] **Ekran: kök neden: köprü camelCase üretiyor, index.l10n.js anahtarları çevirmeden yazıyor, ekran PascalCase okuyor; seçenek adları…** — `WP-0230-DL7B-R1` · `INTEGRATED`
  - Kapsam/kuyruk kaydı: MOD-0230 DL-7 (kısım B, düzeltme 1) — kök neden: köprü camelCase üretiyor, index.l10n.js anahtarları çevirmeden yazıyor, ekran PascalCase okuyor; seçenek adları ve iletiler ham kod görünüyor (AC-32). Yükleyici düzeltmesi, gerçek yükleyiciden geçen test, Options ve Detail yolunda kimlik başlığı testi; servis, Gateway, ortak dosya ve resx değişmez
  - Kanıt/karar: `docs/records/audits/2026-11/pvg-wave7-integration-01/INTEGRATION.md`.
  - Yalnız entegre; ayrı CT kabulü veya operasyon başarısı sayılmaz.
- [ ] **Ekran: form ekranı doğrulamasının açık kalan bulguları: sayfa bağlantısı testi (köprü, yükleyici, sayfa betiği sırası), RecordSav…** — `WP-0230-DL7C` · `INTEGRATED`
  - Kapsam/kuyruk kaydı: MOD-0230 DL-7 — form ekranı doğrulamasının açık kalan bulguları: sayfa bağlantısı testi (köprü, yükleyici, sayfa betiği sırası), RecordSaved köprü anahtarı, ReceivedAtUtc saniye adımı, liste ve yükleyici testleri; Edit sessiz silme servis değişikliği ister, kapsam dışı
  - Kanıt/karar: `docs/records/audits/2026-11/pvg-wave7-integration-01/INTEGRATION.md`.
  - Yalnız entegre; ayrı CT kabulü veya operasyon başarısı sayılmaz.
- [ ] **Arka uç: reddedilen kalıcı depo tesliminin dar düzeltmesi: bozuk bağlantı metninde parola sızıntısı, AC-35 (b) test adı ve ölçümü (…** — `WP-0230-DL10-R1` · `INTEGRATED`
  - Kapsam/kuyruk kaydı: MOD-0230 DL-10 (düzeltme 1) — reddedilen kalıcı depo tesliminin dar düzeltmesi: bozuk bağlantı metninde parola sızıntısı, AC-35 (b) test adı ve ölçümü (revizyon 15), doğrulamanın ucuz test boşlukları; WP-0230-DL10 commit'i üzerine; revizyon 15 onayı main'e girmeden dağıtılmaz; API sözleşmesi, 404 (AC-6) ve canlı yol kapsam dışı
  - Kanıt/karar: `docs/records/audits/2026-11/pvg-wave8-verify-02/VERIFY-DL10-R1.md`.
  - Yalnız entegre; ayrı CT kabulü veya operasyon başarısı sayılmaz.
- [ ] **Arka uç: kapalı katalog kaydı (AC-36, AC-37): PvgService açılışta gizli ve aboneliğe kapalı bildirimi (4 sayfa, 8 eylem, 5 anahtar)…** — `WP-0230-DL11` · `INTEGRATED`
  - Kapsam/kuyruk kaydı: MOD-0230 DL-11 — kapalı katalog kaydı (AC-36, AC-37): PvgService açılışta gizli ve aboneliğe kapalı bildirimi (4 sayfa, 8 eylem, 5 anahtar) Platform'un iç ucuna bir kez gönderir; değerler yalnız ortam değişkeninden, sınırlı deneme, yönlendirme izlenmez, üretim benzeri hostta çağrı yok; iki Nav çeviri anahtarı 7 dilde; AC-38 canlı ölçümü (E5) kabulde CT'nin; Platform ve Auth kodu, Gateway, seed, grant, menü, izin veren adaptör ve operasyonel kullanım kapsam dışı
  - Kanıt/karar: `docs/records/audits/2026-11/pvg-wave9-verify-01/VERIFY-DL11.md`.
  - Yalnız entegre; ayrı CT kabulü veya operasyon başarısı sayılmaz.
- [ ] **API: AC-39 (G-24): triyaj sonucu formun gönderdiği metinle (Triaged, Rejected, Duplicate; yalnız tam ad) bağlanır ve izin kapıs…** — `WP-0230-DL4E` · `INTEGRATED`
  - Kapsam/kuyruk kaydı: MOD-0230 DL-4 (kısım E) — AC-39 (G-24): triyaj sonucu formun gönderdiği metinle (Triaged, Rejected, Duplicate; yalnız tam ad) bağlanır ve izin kapısına ulaşır; enum dışı metin kapıdan önce 400, depo yazımı yok; JSON null ve sayı bugünkü gibi; değişiklik yalnız PvgCaseIntakeTriageEndpoints.cs içinde istek alanına bağlı dönüştürücü, host genelinde dönüştürücü yok; 404 ve hata zarfı (AC-6, WP-0230-DL4C), denetim (DL-5), izin kapısı adaptörleri (OD-PVG-14), G-25 ve frontend kapsam dışı
  - Kanıt/karar: `docs/records/audits/2026-11/pvg-wave10-verify-01/VERIFY-DL4E.md`.
  - Yalnız entegre; ayrı CT kabulü veya operasyon başarısı sayılmaz.

## Başka sahiplerin işi

- [ ] **Belge: Bağımlılık takibi — MOD-0019 Data Masking & Row/Field Security: kod yok (PVG'de yalnız hepsini reddeden yer tutucu); P0, k…** — `PVG-M1-06` · `DISCOVERED`
  - Kapsam/kuyruk kaydı: Bağımlılık takibi — MOD-0019 Data Masking & Row/Field Security: kod yok (PVG'de yalnız hepsini reddeden yer tutucu); P0, kişisel veri içeren PV akışları için durdurucu; PVG yazmaz (XMC-001)
  - Kanıt/karar: `-`.
  - Tarihsel kuyruk envanteri; başka modülün güncel kod/runtime durumu bu oturumda yeniden ölçülmedi.
- [ ] **Belge: Bağımlılık takibi — MOD-0018 RBAC / ABAC Authorization: büyük ölçüde yapılmış (rol/izin API ve ekranları); eksik: pv.* izi…** — `PVG-M1-07` · `DISCOVERED`
  - Kapsam/kuyruk kaydı: Bağımlılık takibi — MOD-0018 RBAC / ABAC Authorization: büyük ölçüde yapılmış (rol/izin API ve ekranları); eksik: pv.* izin kataloğu ve veri kapsamı (ABAC); PVG yazmaz (XMC-001)
  - Kanıt/karar: `-`.
  - Tarihsel kuyruk envanteri; başka modülün güncel kod/runtime durumu bu oturumda yeniden ölçülmedi.
- [ ] **Belge: Bağımlılık takibi — MOD-0021 Audit Trail Service: büyük ölçüde yapılmış (API, dışa aktarım, ekranlar); eksik: değiştirilem…** — `PVG-M1-08` · `DISCOVERED`
  - Kapsam/kuyruk kaydı: Bağımlılık takibi — MOD-0021 Audit Trail Service: büyük ölçüde yapılmış (API, dışa aktarım, ekranlar); eksik: değiştirilemezlik kanıtı, denetim kesintisinde fail-closed, kimlikli runtime testi; PVG yazmaz (XMC-001)
  - Kanıt/karar: `-`.
  - Tarihsel kuyruk envanteri; başka modülün güncel kod/runtime durumu bu oturumda yeniden ölçülmedi.
- [ ] **Belge: Bağımlılık takibi — MOD-0023 Workflow Designer (Approvals/SLAs/Escalations): büyük ölçüde yapılmış (API, tasarımcı ekranla…** — `PVG-M1-09` · `DISCOVERED`
  - Kapsam/kuyruk kaydı: Bağımlılık takibi — MOD-0023 Workflow Designer (Approvals/SLAs/Escalations): büyük ölçüde yapılmış (API, tasarımcı ekranları); eksik: PV iş akışı uçtan uca testi; PVG yazmaz (XMC-001)
  - Kanıt/karar: `-`.
  - Tarihsel kuyruk envanteri; başka modülün güncel kod/runtime durumu bu oturumda yeniden ölçülmedi.
- [ ] **Belge: Bağımlılık takibi — MOD-0028 Documentation & Evidence Management: büyük ölçüde yapılmış; FU06 başlangıç hatası kodda düzel…** — `PVG-M1-10` · `DISCOVERED`
  - Kapsam/kuyruk kaydı: Bağımlılık takibi — MOD-0028 Documentation & Evidence Management: büyük ölçüde yapılmış; FU06 başlangıç hatası kodda düzeltilmiş görünüyor ama runtime'da doğrulanmadı, paket hâlâ BLOCKED diyor; PVG yazmaz (XMC-001)
  - Kanıt/karar: `-`.
  - Tarihsel kuyruk envanteri; başka modülün güncel kod/runtime durumu bu oturumda yeniden ölçülmedi.
- [ ] **Belge: Bağımlılık takibi — MOD-0031 Evidence Linking Service: kısmi (backend dilim 1 ve Gateway route var, ekran yok); MOD-0231 ö…** — `PVG-M1-11` · `DISCOVERED`
  - Kapsam/kuyruk kaydı: Bağımlılık takibi — MOD-0031 Evidence Linking Service: kısmi (backend dilim 1 ve Gateway route var, ekran yok); MOD-0231 önkoşulu; PVG yazmaz (XMC-001)
  - Kanıt/karar: `-`.
  - Tarihsel kuyruk envanteri; başka modülün güncel kod/runtime durumu bu oturumda yeniden ölçülmedi.
- [ ] **Belge: Bağımlılık takibi — MOD-0030 Records Management (Retention/Legal Hold): kod yok; MOD-0031 önkoşulu; PVG yazmaz (XMC-001)** — `PVG-M1-12` · `DISCOVERED`
  - Kapsam/kuyruk kaydı: Bağımlılık takibi — MOD-0030 Records Management (Retention/Legal Hold): kod yok; MOD-0031 önkoşulu; PVG yazmaz (XMC-001)
  - Kanıt/karar: `-`.
  - Tarihsel kuyruk envanteri; başka modülün güncel kod/runtime durumu bu oturumda yeniden ölçülmedi.
- [ ] **Belge: Bağımlılık takibi — MOD-0041 Logging & Monitoring: kısmi (OpenTelemetry/Serilog altyapısı bazı servislerde); MOD-0230/0231…** — `PVG-M1-13` · `DISCOVERED`
  - Kapsam/kuyruk kaydı: Bağımlılık takibi — MOD-0041 Logging & Monitoring: kısmi (OpenTelemetry/Serilog altyapısı bazı servislerde); MOD-0230/0231/0232 önkoşulu; PVG yazmaz (XMC-001)
  - Kanıt/karar: `-`.
  - Tarihsel kuyruk envanteri; başka modülün güncel kod/runtime durumu bu oturumda yeniden ölçülmedi.
- [ ] **Belge: Bağımlılık takibi — MOD-0007 Decision & Rationale Log: kod yok, modül kayıt dosyasında satırı da yok; MOD-0031 önkoşulu; P…** — `PVG-M1-14` · `DISCOVERED`
  - Kapsam/kuyruk kaydı: Bağımlılık takibi — MOD-0007 Decision & Rationale Log: kod yok, modül kayıt dosyasında satırı da yok; MOD-0031 önkoşulu; PVG yazmaz (XMC-001)
  - Kanıt/karar: `-`.
  - Tarihsel kuyruk envanteri; başka modülün güncel kod/runtime durumu bu oturumda yeniden ölçülmedi.
- [ ] **Belge: Bağımlılık takibi — MOD-0262 Internal Document Repository Service: kısmi (FU01 binary store backend var; ana modülün paket…** — `PVG-M1-15` · `DISCOVERED`
  - Kapsam/kuyruk kaydı: Bağımlılık takibi — MOD-0262 Internal Document Repository Service: kısmi (FU01 binary store backend var; ana modülün paketi yok); MOD-0028 önkoşulu; PVG yazmaz (XMC-001)
  - Kanıt/karar: `-`.
  - Tarihsel kuyruk envanteri; başka modülün güncel kod/runtime durumu bu oturumda yeniden ölçülmedi.

## Ortak bileşenler

Bu bölümde ayrı kuyruk satırı yok.

## Duraklatılanlar

- [ ] **Arka uç: host açılışı ve yapılandırma: Program.cs, PvgServiceApiHost.cs, açılış testleri; kabul BG-8, BG-9 (BG-10 OD-PVG-6 Kurumsal…** — `WP-0230-DL3` · `SUPERSEDED`
  - Kapsam/kuyruk kaydı: MOD-0230 DL-3 — host açılışı ve yapılandırma: Program.cs, PvgServiceApiHost.cs, açılış testleri; kabul BG-8, BG-9 (BG-10 OD-PVG-6 Kurumsal Mimari onayından sonra); bir kayıt silinince adı belli test kırmızı (sabotaj); port tahsisi ve üretim açılışı kapsam dışı
  - Kanıt/karar: `docs/records/decisions/2026-10/pvg-mod0230-dl3-bolme-01.md`.
- [ ] **Ekran: AC-32 alan girdileri: ürün listesi (elle), farkına varma anı, olay ülkesi (yalnız 'unknown', ülke listesi yokken), rapor t…** — `WP-0230-DL7B` · `REWORK`
  - Kapsam/kuyruk kaydı: MOD-0230 DL-7 (kısım B) — AC-32 alan girdileri: ürün listesi (elle), farkına varma anı, olay ülkesi (yalnız 'unknown', ülke listesi yokken), rapor türü ve ürün rolü seçenekleri AC-34 ucundan MVC vekiliyle (11. eylem, AC-2), bildiren elle giriş, bağı kaldır; mevcut ekran metinlerinin altı dile çevirisi (CEVIRI-01, AC-15); triyaj dört ölçütü AC-28 işinde (SECENEK-01 S-5); seçiciler ve şirket alıcısı ön doldurma kapsam dışı (MOD-0290/0150/0288 sözleşmeleri)
  - Kanıt/karar: `docs/records/audits/2026-10/pvg-wave7-verify-01/VERIFY-DL7B.md@df44f6213c62aea002cd6cf330ee2c3a694b9cd8`.
- [ ] **Arka uç: yapı/test kalıcı deposu (AC-13, AC-35): ayrı Persistence projesinde Mongo deposu, tenant-first index, işlem, açılış retler…** — `WP-0230-DL10` · `REWORK`
  - Kapsam/kuyruk kaydı: MOD-0230 DL-10 — yapı/test kalıcı deposu (AC-13, AC-35): ayrı Persistence projesinde Mongo deposu, tenant-first index, işlem, açılış retleri, hazırlık, CreatedBy/UpdatedBy; revizyon 14 onayı main'e girmeden dağıtılmaz; denetim yazımı (DL-5), seed, grant ve operasyonel kullanım kapsam dışı
  - Kanıt/karar: `docs/records/audits/2026-10/pvg-wave8-verify-01/VERIFY-DL10.md@e9b8187ef93b374f7f61ca2e09ed84ed8074e709`.

## Kesin kaynaklar

- Görev kaynağı: `execution/domains/pharmacovigilance/work-packs/CT-QUEUE.tsv`.
- İnsan onayı: rev22 exact27/XMC/content/singlewriter `docs/records/decisions/2026-11/pvg-mod0230-rev22-owner-approval-01.md`; önceki ek kapsam kaydı `docs/records/decisions/2026-11/pvg-mod0230-extra-scope-approval-01.md@a2586b89` tarihîdir.
- Son rev22 pack: `d20813b2a4290bc299d29c4c72fbb7c64c095908294213b820533e6fafeafd0b`; domain: `0aa1706ebd4fd1d434b7b9fec78e8c8043c7340076f3d935544dd4853d5f2298`. Önceki rev21 kaynakları tarihîdir.
- Son resmî paket incelemeleri: rev22 formal-dialogue-02/formal-blind-02, kesin d208; prompt/GO: `docs/records/audits/2026-11/pvg-rev22-dispatch-02/`; views bağımsız E2: `docs/records/audits/2026-11/pvg-rev22-views-e2-01/REVIEW.md`. Rev21 raporu tarihîdir.
- Dağıtım, kabul ve main merge birbirinden ayrı kapılardır; READY veya UYGUN tek başına tamamlanma değildir.
