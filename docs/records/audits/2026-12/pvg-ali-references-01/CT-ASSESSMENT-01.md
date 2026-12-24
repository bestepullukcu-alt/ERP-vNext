---
status: recorded
phase: read-only-source-assessment
work_package: WP-0230-DL12-ACL-NEG-01-R4
execution_authority: none
---

# Ali yanıtı ve VSTest başlatma noktası — CT değerlendirmesi

2 Aralık 2026 Asia/Baku; UTC 2026-12-02T09:04:26.976778+00:00. CT dalı `chore/ct/pvg-ct-01`, kaynak HEAD `33c8bd0b3fe0d572c194af9440cc43ef995731d1`. Kullanıcının Ali'den aktardığı teknik yanıt `docs/vendor/pvg-ali-process-observation-2026-12-02/USER-RELAY.txt` içinde, Markdown vurguları ve içerik korunarak LF metin aktarımı olarak saklandı. Bu doğrudan kimliği doğrulanmış Ali mesajı, paket/uygulama onayı veya ZIP incelemesi değildir. Yanıt, ZIP'e erişilmediğini açıkça söylüyor.

## Kaynak doğrulaması ve Root hükmü

GitHub main salt okunur sorguyla ve fetch ile `8dd65d74eb5e505dd2d6109acc17183c2dfd5d69` olarak ölçüldü. Önceki yerel origin/main `85e3b1eec...` idi. İki referans güncel main'de de aynı Git gövdeleridir:

| Kaynak | Git blob | Git-LF bayt / SHA256 | Desteklediği sınır |
|---|---|---|---|
| PVG `PvgMongoTestHarness.cs` | `8a8c69ab0086dd5c0bb893422c5224d99fc7148c` | 14878 / `6981496b72735be360ed41e45771faae9a3c99f41ba10c49bcfe37a499d6eea7` | 168–172 kendi Process.Start receiver'ı ve StartTime/Id;296–315 aynı receiver ile sonlandırma/disposal. Dışarıdan testhost ilk edinimi değildir. |
| Inventory `run-runtime-probe.ps1` | `7b2e149a8f8789f3a7bfcf9c2fc8a48caffdf64f` | 9687 / `5ea734690e61547a28b84ab6a632a3396c9ccf0e43e5abb39ac9efe78c90ce3a` | 59–80 kendi uzun süreli servisini başlatır; sağlık yanıtından sonra PID ile tekrar Get-Process yapar.139–156 binary/PID/zaman kaydıdır. |

Root numaralı kaynak okumasını ve bağımsız Ali referans incelemesini karşılaştırıp benimsedi; itiraz yok. Sunulan iki örnek R4'ün sonradan testhost edinimi yerine geçmiyor. İki gövdeden, deponun bütün tarihinde hiçbir uygun örnek bulunmadığı sonucu çıkarılmadı. Inventory yalnız okundu, çalıştırılmadı veya uyarlanmadı. Kernel handle sürekliliği, başarılı tek kernel close veya CLR davranışı kod okumasından runtime PASS diye sunulmaz. Ali'ye aynı dış örnek sorusu tekrar gönderilmiyor; bu araştırma kolu kapandı.

R4'ün tüketilmiş GO'su ve 0/8 REWORK sonucu değişmez. Eski debug-birth tasarımının adapter kimliği, debugger davranışı ve süreli crash cleanup engellerine yeni kapatıcı kanıt gelmedi. Bu tasarım uygulama adayı olarak yeniden açılmadı.

## Ayrı somut API keşfi ve sınırlı öneri

Ali'nin başlatan tarafta kimlik bağlama örneğinden hareketle ayrı bir salt okunur VSTest keşfi yaptırıldı. Kurulu SDK8.0.428'de TranslationLayer DLL bulunuyor:268072 bayt/SHA256`d758dee18209f7c1fbd5b3b34108431956e9e2aecef68ff552c3c96b0f5798c0`,17.11.2-hotfix-26528-32. Proje ve cache Test.Sdk/TestHost17.11.1 ayrı tutuldu. DLL varlığı yüklenebilirlik veya driver bağımlılık kapanışı değildir.

Resmî 17.11.1/17.11.2 kaynaklarında IsDebug=false özel host launcher, callback→PID ACK→channel kurulumu→gerçek StartTestRun sırası gösterildi. Callback kendi Process.Start nesnesini saklayabilir; runner ACK sonrasında ayrıca PID'den Process açar. Bunlar aynı nesne değildir. Bu kaynak sırası kurulu hotfix için bire bir kaynak/byte bağı diye sunulmaz. Çocuk startup/connect/parent-exit hatasıyla callback içinde de sonlanabilir; canlılık veya full-CIM/native/live-parent edinimi garanti edilmedi. Root keşif raporunu, ayrı incelemeyi ve resmî iki kaynak gövdesinin ilgili yollarını karşılaştırdı; sınırlı API bulgusunu benimsedi. SDK çalıştırılmadı.

Ek dar incelemede hotfix baseline kimliği kapandı: dört yerel DLL'nin Type17 gömülü MPDB SourceLink JSON'u `af6d91883e4bd2435e368b92a34fee14f404a2d1` gösterdi. Resmî SDK8.0.428 Version.Details.xml189–200 aynı sürümü/SHA'yı ve internal Azure repository URI'sini veriyor. Root dört PE debug tablosunu, MPDB deflate gövdelerini ve SourceLink hash'lerini bağımsız yeniden hesapladı; ayrı inceleyen de aynı sonucu doğruladı. İki exact-commit kaynak URL'si ve GitHub commit sayfası bu araçlarda erişilemedi. PDB Document/source-byte veya exact IL/source sıra eşdeğerliği henüz gösterilmedi; commit kökeni ile çalışma davranışı aynı kanıt değildir. Bu yüzden önceki keşfin commit bilinmiyor ifadesi kendi tarihli sürümünde kalır; yeni provenance kaydı onu bu dar olgu için tamamlar. Vendor kaynağının tamamına erişim yeni bir insan onayı kapısı yapılmadı.

Seçilen tek öneri **03 özel VSTest başlatıcı + dış gözlemci + özel Job kaynak hazırlığıdır**. İlk sözleşmedeki child/creator nesnesinin aynı heap içinde bulunması şartı fazla güçlüydü; 02 bunu düzeltti. PRIMARY aynı creator Process nesnesinden ödünç alınır; çocuk için dış gözlemcinin bir kez edindiği receiver üzerindeki full kimlik ve ömür bağı korunur. 01 tarihli taslak arşivde korunur, seçili sözleşme değildir.

03 üç yeni yöntem farkını birlikte açıklar: gerçek driver argv ve VSTest outcome/aynı fresh TRX ile actual driver OS-exit bağı; özel IPC/bootstrap/acceptance ACK ve watchdog; yalnız test süreçlerine atanan özel, unnamed/noninherit Windows Job için acil sonlandırma yetkisi. Job üyeliği kimlik, job-empty cleanup PASS değildir. Process.Start ile Job assignment atomik değildir; ön-GO bootstrap/bağımlılık yük sırası, erken çocuk, nested-job/rights/ABI ve kayıp durumları ileride kaynak ve ayrı bounded runtime kapılarında reddedilebilir. Yerel çalışma başarısı vaat edilmedi. Normal full-CIM/native/live-parent, sekiz mutant/16 stage, gerçek assertion/TRX/PE-PDB, exact RAW restore ve mevcut süre bütçeleri azaltılmaz.

Bağımsız 03 incelemesi ilk sürümde bir B1 kapı sırası buldu. 03-GATE-ADDENDUM-01, kaynak yazımından önceki hazırlık denetimini, sonradan yazılmış tam kaynağın incelemesini ve runtime iznini ayırır. Ayrı kapanış incelemesi ve Root tam okuması bu düzeltmeyi benimser. Bu yalnız yöntem kapsamı/kaynak hazırlığı önerisine UYGUN sonucudur; henüz kaynak uygulaması veya çalışma ölçümü değildir. Sonuç ve karar için `docs/roadmap/plans/pvg-vstest-launcher-source-preparation-2026-12-02/README.md` okunur. Önceki R4 GO tüketilmiş kalır; yeni GO/R5/pack revizyonu üretilmedi.

## Ana dalın alınması ve kayıt kontrolleri

CT'nin kendi dalı güncel main ile normal merge commit olarak birleştirildi: ebeveynler `937926c7b...` ve `8dd65d74e...`, sonuç `33c8bd0b3fe0d572c194af9440cc43ef995731d1`, tree `24374b798d3f741dcb914f9c54052fff35f0f9c2`. Append-only çözücüsünün mevcut üretim işlevi ve merge-tree ön izlemesiyle main satırları önek, CT'nin yeni satırları sonda korundu.138 approval,491 review,3 exception satırı; gerçek merge tree ön izlemeyle aynı, durum temiz. Hook/imza atlanmadı; main'e yazılmadı, push/PR yok. PVG pack/domain ve iki referansın bu merge ile gövdeleri değişmedi; main/CT paket farkı önceden mevcut dal revizyonudur.

Üretim `pack_approval.py history` actual çıkış0; `ct_queue.py validate --queue pvg` actual çıkış1. İlk kuyruk çağrısı 61 hata verdi: CT çocuğuna eski ZIP PYTHONPATH aktarılmadığı için 55 Blueprint okuma hatası ve altı mevcut kabul/trust hatası. İlk ham sonuç korunur. Aynı önceden hash-pinned iki mevcut ZIP yalnız kontrol çocuğunun PYTHONPATH'ine eklenince Blueprint ön kontrolü 0, ikinci gerçek kuyruk çağrısı 6 hata/0 uyarı verdi. Kurulum, global ortam değişikliği veya R4 tekrarı yapılmadı. Ayrı gerçek PID/UTC/argv/stdout/stderr/hash makbuzları arşivdedir. Kuyruk sonucu olduğu gibi korunur; eski altı ACCEPTED sürüm bağına genel PASS veya yeni kabul türetilmez. Bu değerlendirme kuyruk satırı veya statü değiştirmedi.

## Koruma ve test sınırı

Ali referans incelemesi `docs/records/reviews/MOD-0230/2026-12-02-pvg-ali-reference-01.md` ve VSTest keşif incelemesi `docs/records/reviews/MOD-0230/2026-12-02-pvg-vstest-launcher-discovery-01.md` bağımsız kaynaklardır; seçili keşif `docs/records/audits/2026-12/pvg-ali-references-01/VSTEST-LAUNCHER-DISCOVERY-01.md`. İstenen model/efor inherited; fiilî ölçülmedi. Root bütün raporları tam okudu; proof kapsamları ve18 yerel dosya pini tekrar karşılaştırıldı. Bu bütün deponun, önbelleğin veya SDK'nın tamamının yeniden denetlendiği iddiası değildir. Resmî web kaynakları URL/sürüm sınırıyla aktarılır, yerel hash'li runtime kanıtı sayılmaz.

`docs/records/audits/2026-12/pvg-ali-references-01/RAW-01.zip`:98534bayt/SHA256`bca4037f8382ca0c1d4d6d851133e992f86b1bf853fbae85c7690c71958c1150`,50üye; tüm CRC ve kaynak baytları eşlendi. Runtime DLL/cache kopyası yapılmadı; proof pinleri korunur. Bu aşamada ürün/test/observer/runner kodu, SDK çalıştırması veya R4 native query/test/probe, mutant, R5/GO veya yeni çalışma ağacı üretilmedi. Önceki failed alanlar ve kaynaklar değişmedi. Yapılanlar kaynak okuma, ayrı inceleme, yetkili CT-main birleştirmesi ve kayıt kontrolüdür. CT kuyruk kontrolü sürerken yalnız Python kontrol sürecine yönelik bir CIM durum sorgusu erişim reddi döndürdü; satır alınmadı ve tekrarlanmadı. Bu R4 subject gözlemi veya yeni native ölçüm değildir.
