---
module: MOD-0230
work_packages: WP-0230-S86-PRODUCER-01-R4
status: decided
decision_date: 2026-11-26
decision_owner: PVG Control Tower
decision_kind: resolved-r4-dependency-code-binding-method-reassessment
authorization_reference: docs/records/decisions/2026-11/pvg-mod0230-s86-verification-approval-01.md
authorization_scope: same-approved-v3-single-producer-exact-dependency-code-set
new_human_approval_claimed: false
operational_runtime_authorized: false
publication_authorized: false
---

# S-86 R4 — bağımlılık kod kümesi bağının dar yöntem kararı

CT, bağımsız R4-METHOD-REASSESSMENT.md ve tam proof'u okudu, gerçek R3 failure/author teşhisiyle karşılaştırdı ve tek öneriyi benimsedi. Yerel rapor METHOD-REASSESSMENT.md; dış özgün SHA4bef81792a829844e00d69d080e3ae595493c78f5d6728abd432d9bb5e7cc019, proofSHAa5f552a0402485fa615bd1292b6662a0c839b836ba3ed7f95476802ea4c146a5. Yazar/inceleyen/Root operatör ayrıdır; istenen inherited/high, fiilî unknown. İtiraz yoktur. Bu çözümlenmiş exact R4 kararı yöntem ve kapsamı belirler; tek başına dağıtım veya kod GO değildir. Mevcut kullanıcı onaylı v3 yeterlidir; yeni insan onayı uydurulmaz.

## Gerçek hata ve neden ayrımı

P3 f3e5422b1e7741bc0d61329c6eed108b7ba2a737, raw9c4b54bace0d0f1ac18c73d53ed24ebbbe0519560bf52378ee265536ce421965, 104692B/1804LF/CR0/noBOM. Gerçek Collect11:15:35–11:16:35UTC record604d6bc329357822617677836eda05fd646f3a4c00ad92003e1e5db232798399 child15/DEPENDENCY_CODE_SET/refusal:2b; outer0 ve verify0 GREEN değildir. R3 terminal REWORK, ilk kaynak/rapor/out/private korunur. Önceki statik inceleme bu eski shared fonksiyon kusurunu kaçırdı; tarihsel UYGUN raporu değiştirilmez ve kapanış delili sayılmaz.

P3 Check-Refusal963 yerel codes ile script Codes73, PowerShell case-insensitive kapsam çözümünde çakışır.964 sortedobserved ile rawobserved karşılaştırır. Actual2b doğru beşliyi hostun kayıt sırasında döndürdü; sortedactual bağımsız canonical beşliye eşittir. Log sırası ürün sözleşmesinde sorted olmak zorunda değildir. Sıralı yanlış/eksik actual'ın kendisiyle karşılaştırılabileceği risk kaynak çıkarımıdır; çalıştırılmış sabotaj diye sunulmaz. Native ve yedi SDK adımı aynı koşuda0: önceki R2 Windows SDK nedeni farklıdır. Aynı kök nedenin iki ardışık rework turunda kapanmaması eşiği kanıtlanmadı; bununla beraber n>=3 mekanik kapısı için bu exact R4 decided karar gerekir ve burada somut olarak çözülür.

## Tek izinli düzeltme

Yalnız docs/records/audits/2026-11/pvg-s86-rev22-verification-01/scripts/measure-native.ps1 içindeki Check-Refusal ortak2b/6b dalının iki mevcut satırı963–964: parsed observed liste için Codes ve diğer shared adlarla casefold eşleşmeyen ayrı ad; karşılaştırmanın expected argümanı mevcut Codes beşlisini açık script kapsamından okur. Yalnız harf büyüklüğünü değiştirmek yeterli değildir. Global73 değerleri, Check-Health1032 ve diğer bütün fonksiyonlar değişmez. Yeni sabit/şema/helper/refactor veya toplu rename yoktur.

Mevcut Same-Strings count ve case-sensitive her öğe eşliği korunur: sortedactual, bağımsız mevcut exact beşliyle eş olmalı; eksik/fazla/duplicate/yanlış üye reddedilir. Exactprefix/reason, type-name ve sızıntı kontrolleri, live edinim→raw/index→ortak offline karar, firstError/cleanup/attempt bağı değişmez. Gerçek log sırasını veya ham çıktıyı değiştirmek, assertion atlamak/gevşetmek, yalnız count kullanmak yasaktır. Ürün host/log/dependencyorder, environment/SDK/native yöntemi veya başka kaynak değişmez.

Yazar73sharedad/26aday/8grup taramasını sundu; bağımsız inceleyen26yerin tamamını ve4Codes referansını eşledi. Diğer7grup kasıtlı param/doc-local; başka somut bug bulunmadı. Bu dinamik PowerShell scope garantisi veya kapsam genişletme gerekçesi değildir. Özgün7, R2beş, R3dört, W1/W2 ve onaylı v3 bütünü korunur: SDK öncesi native private probe, tam process/time/argv/env/DLL bağları; ilk hatada stop, ham kanıt/gizlilik ve sahipli temizlik;209 kimlik/gerçek TRX/iki ledger; yalnız atanmış loopback5000/5011 ve read-only OptionsE4.

## Ayrı roller, kapılar ve yeniden ölçüm

CT yalnız metadata/paketleme ve ayrı operatör ölçümlerini yönetir; PS1 yazmaz. Ayrı yazar mevcut temiz managed checkout'ta yeni R4 dalıyla yalnız izinli PS1, Parser.ParseFile ve kapsam/byte/diff kontrolleri yapar. Yeni DoR/keşif, tam bulgu kararları, exact kaynaklı HIGH bağımsız prompt incelemesi ve gerçek registered normal kapı0+CT GO öncesi kod yoktur. Yazar immutable WIP/tam staged inceleme bulgularını kapattıktan sonra tek açık PS1 yoluyla stage/tam staged denetim ve bir normal yerel kod commit'i yapıp durur; eski ilk/R1/R2/R3 ref'leri korunur. Producer/SDK/native/RED/Collect/Evaluate/HTTP/host/kurulum/indirme çalıştırmaz; push/PR/mainmerge/force/reset/clean/amend/hook atlama yoktur.

Yeni exact P'nin tamamına bağımsız statik inceleme; özellikle canonical expected bağının top73/readiness1032 korunumu ve ortak2b/6b live/offline yolları doğrulanır. Sonra aynı yeni P/H ile altı gerçek hedef RED ve bağımsız anlam incelemesi. Eski P3 RED'leri yeni P'ye taşınmaz; bu altı RED dependencyset'in bütün pozitif yollarını ölçmez. Gerçek2b/6b ölçümü sonraki boundedCollect'te ayrıca okunur; yedinci uydurma RED/ürün AC'si eklenmez.

Yeni M3 managed checkout C:/Users/epenc/.codex/worktrees/pvg-s86-verify-r4/ERP-vNext-git aynı M22d30cc75b75215c6efc3094cebe0ef9c0c470b6/tree4065b3e81dc01e8db8c4be608ad0c9fd5888aeb5. İlk runner CRLF raw54c3b647... (20528B) özgün Git-LF37bd43bae3296df1a569f73aa29d1bc15732ab703177321989aa171354ef09cf (20173B) materyalizasyonuyla eşlendi; semantik/guard değişmedi, clean ölçüldü. Ayrıntı M3-RUNNER-CANONICAL-BYTES.json. Yeni input manifest/receipt/observations/private/out kullanılır; PID fixture yalnız6M2→M3 fiziksel DLL/CIM/identity yolunu rebound eder, baseline-candidate yalnızowner15000→15001 farkını korur. Diğer3fixture ve2historical raw değişmez. Henüz yeni RED/runtime başlamadı.

Altı actualRED sonrası exact runtime talimatı ve bağımsız kaynak/izolasyon incelemesi; fresh M3 kaynak/tool/cache/binobj/out/private/ACL/CIM/TCP preflight; ilk SDK yalnız yeni P'nin native önkoşulu sonrası actualCollect içinde. Standalone SDK/version/locals eklenmez. Tek bounded koşuda ilk hatada durulur ve ilk ham kanıt korunur. Child0, verify0, same-P offlineEvaluate0, tüm209 gerçek Passed/noskip kimlik veiki ledger/HTTP/cleanup/gizlilik/AC bağı tam incelenmeden altı ardıl kabul yoktur.

Eski6ACCEPTED ve parentDL12 IN_PROGRESS korunur. Ürün/test/guard/ledger/pack/domain/CI/ocelot/kural/eski kanıt değişikliği, operasyon/yayın/yeni push/PR/mainmerge yetkisi yoktur. Başarılı doğrulanmış teslim ve metadata kullanıcı isteğiyle tek CT dalında birleştirilir; başarısız M1/M2/raw/private inceleme için korunur.
