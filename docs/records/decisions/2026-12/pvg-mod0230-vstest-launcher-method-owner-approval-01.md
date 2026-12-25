---
module: MOD-0230
work_packages: WP-0230-DL12-ACL-NEG-01-R5
status: decided
decision_date: 2026-12-02
decision_owner: PVG paket sahibi — bu CT sohbetindeki kullanıcı
decision_kind: owner-approved-vstest-launcher-method-scope
authorization_source: current-user-message
source_preparation_GO: false
runtime_authorized: false
publication_authorized: false
---

# PVG VSTest başlatıcı — doğrudan yöntem kapsamı onayı

2 Aralık 2026, Asia/Baku. Kullanıcı, CT'nin somut yöntem paketi için sorduğu “Bu kapsamı kaynak hazırlığı için onaylıyor musun?” sorusuna doğrudan **“onaylıyorum”** yanıtını verdi. Bu kayıt mesajın alınan kapsamını saklar; mesajın ayrı bir kesin saat veya hesap kimliği doğrulaması ölçülmedi. Ali'nin önceki teknik yanıtı bu kararın kaynağı değildir.

## Onaylanan somut paket

CT dalındaki `docs/roadmap/plans/pvg-vstest-launcher-source-preparation-2026-12-02/README.md` @ddb6cb389e1922a3344b1883499b35b70d5fd2f0 ve aynı ref'teki CONTRACT-02.md, METHOD-SCOPE-03.md, GATE-ADDENDUM-01.md birlikte esas alınır. GATE eki 03'ün döngülü kapı cümlesini düzeltir; 03'ün özel Job yolu 02'de açık kalan driver-kaybı sınırını ele alan seçili öneridir. 02'de düşünülmüş ayrı creator pre-CIM Kill izni seçilmemiştir. Asıl yazar gövdeleri ve hash/proof kayıtları aynı ref'teki `docs/records/audits/2026-12/pvg-ali-references-01/RAW-01.zip` içinde byte-exact korunur.

İlk bağımsız yöntem incelemesi KOŞULLU/1 B1 idi; ayrı kapanış incelemesi 03+kapı ekine **UYGUN, açık bulgu 0, kritik teknik bulgu 0** verdi. Root tam raporları, seçili sözleşmeyi ve mevcut tüketici sınırlarını karşılaştırarak bu dar öneriyi benimsedi. İlgili iki rapor aynı ref'te `docs/records/reviews/MOD-0230/2026-12-02-pvg-vstest-launcher-scope-03-review-01.md` ve `2026-12-02-pvg-vstest-launcher-scope-03-review-addendum-01.md` olarak kayıtlıdır. Bu henüz yazılmamış uygulamanın tam kaynak/HIGH incelemesi veya runtime başarısı değildir.

## Üç açık yöntem farkı

1. Testhost'u IsDebug=false özel VSTest driver başlatır. Driver'ın gerçek komut/ortam/çalışma yolu ve gerçek OS çıkışı, gerçek VSTest outcome ile aynı fresh TRX/FQN/count/assertion/source/PE-PDB bağı üzerinden denetlenir. Beklenen aşamadan 1/0 sonucu üretilmez; eksik/çelişik/altyapı sonucu 98'dir. Üretim classifier'ın aynı TRX için gerçek 1/0 çıkışı ayrıca gerekir.
2. Driver ile dış gözlemci arasında aşamaya özel bounded IPC/bootstrap/acceptance ACK ve watchdog kullanılır. Tam dış full-CIM/native/live-parent kabulü olmadan testhost PID başarı ACK'si yoktur. Yeni Process nesnesi veya HANDLE IPC üzerinden taşınmaz. PRIMARY aynı creator nesnesinden ödünç alınır; child dış gözlemcinin ilk ediniminden itibaren aynı retained receiver'a bağlıdır.
3. Yalnız bu test driver'ı ve onun test çocukları için unnamed/noninherit özel Windows Job acil sonlandırma sınırı kullanılır. Tek handle sahibi dış gözlemcidir; global/üst Job veya başka süreç hedeflenmez. Normal Stop-Owned full kimlik/receiver koşulları sürer. Job üyeliği tam kimlik, Job-empty ise cleanup PASS değildir. O/driver kaybı, assign öncesi aralık ve son yokluk ayrı gerçek kanıt ister.

## Kaynak hazırlığının kesin sınırı ve kapıları

Gelecek yazım alanı yalnız `C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/vt-launcher-source-preparation-03/` altındaki Driver.csproj/Driver.cs, TLAdapter.csproj/TLAdapter.cs, JobInterop.csproj/JobInterop.cs, observe-case.ps1, run-matrix.py ve kaynak manifestidir. Önceki O4 asılları değiştirilmez; ürün/test/harness, SDK/cache, CI/ledger, global ACL/port/veri kapsam dışıdır. Kaynak dosyalarını ayrı işçi yazar; bağımsız başka ajan inceler. Root CT paketler, doğrular ve fazları yönetir.

Bu onay yöntem kapsamını açar; kendi başına CODE_GO/PREPARATION_GO, build, SDK/native probe, test, ölçüm, scratch mutasyonu veya test worktree yeniden kullanım izni değildir. Normal kayıtlı görev, exact hazırlık promptu/DoR, geçmişsiz HIGH ve normal registered gate gerçek 0 sonrasında Root ayrı source-preparation-only GO verebilir. Ondan sonra yazılmış bütün yeni kaynak/bağımlılık/load-order/manifest ve sekiz tüketici farkı bağımsız tam inceleme ve Root benimsemesinden geçer. Sonraki build/runtime/ölçüm fazları somut komut/ortam/kaynak/süre sınırı ve ayrı Root kapıları ister. Aynı onaylı yöntemin sonraki Root kapıları için insan kapsam onayı tekrar istenmez.

Sekiz ayrı mutant/16 aşama, gerçek assertion ve fresh PE-PDB/TRX bağı, exact RAW restore, özel süreç/port/veri izolasyonu, fixture/stream/disposal/final yokluk ve mevcut 300/420s, 5000ms gap, 3000ms kill, 10000ms stream, 10s cleanup bütçeleri azaltılmaz. Yeni privilege/kurulum/indirme veya acceptance waiver yoktur. Gerçek yeni kapsam/kaynak/erişim/bütçe/kabul değişimi olursa yalnız o fark ayrı karar gerektirir.

## Yöntem yeniden değerlendirmesi ve korunmuş durum

R4'te tam CIM testhost satırından sonraki Process edinimi “not running” hatası verdi; kesin testhost çıkış anı ve CLR nedeni ölçülmedi. R4 0/8 REWORK ve tüketilmiş GO korunur. Yeni yol, testhost'u başlatan driver callback'ini dış kabul ACK'sine kadar tutarak edinim penceresini test isteğinden önceye taşımayı ve özel Job ile dar acil containment sağlamayı seçer. Erken host/CLR çıkışı, assign öncesi çocuk, nested Job/rights/ABI ve crash cleanup yerelde henüz kanıtlanmadı; kaynak ya da runtime engeli çıktığında faz durur. Onay teknik başarısızlığı başarıya çevirmez.

Normal successor kimliği **WP-0230-DL12-ACL-NEG-01-R5** olacaktır; ilk etkin faz yalnız kaynak hazırlığıdır. Bu mevcut WP tekrar zinciridir, yeni MOD/FU/pack revizyonu değildir. Kayıt henüz kuyruk satırı/READY/dispatch veya GO oluşturmaz. R4 tekrar kullanılmaz; başarısız alanlar silinmez. Parent DL-12 ve WindowsR1 IN_PROGRESS, ayrı S86 producer-R4 BLOCKED ve altı eski ACCEPTED sürüm bağı sorunu korunur. Sekiz geçerli çift+bağımsız E2/Root hükmünden önce F/G4 ürün entegrasyonu yoktur.

Yetki dayanağı CT işletim kartı §7'deki kapsam değişikliği onayı ve S-117'dir. Mevcut MOD-0230 rev23 pack ve domain bu kayıtla değiştirilmez. Bu karar PR açma, push, main'e yazma veya operasyon/yayın izni vermez; kalıcı CT dalı yerel metadata commit ve main'i yerel alma yetkileri sürer.
