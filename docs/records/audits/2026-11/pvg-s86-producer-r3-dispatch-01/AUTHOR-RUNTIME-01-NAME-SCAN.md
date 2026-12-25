# AUTHOR RUNTIME-01 — salt metinsel isim taraması eki

Frozen P3 f3e5422b1e7741bc0d61329c6eed108b7ba2a737/rawSHA `9c4b54bace0d0f1ac18c73d53ed24ebbbe0519560bf52378ee265536ce421965` üzerinde kaynak okumasıdır. İlk actual teşhis `C:\Users\epenc\.codex\visualizations\2026\11\20\01a1f7d8-bf54-7703-ae91-a8ba29312b0d\verification-raw\pvg-pr460-main-merge-01\GOVERNANCE-REVALIDATION-EXECUTION-01\WORKER-PRODUCER-R3-01\AUTHOR-RUNTIME-01-DIAGNOSIS.md` SHA256 fcb2499f60a7b3a165be747d21c46a82670a4098964a83438c821b874e9309f9 olarak değişmeden korunur.

Yöntem: bu PS1 top-level script atamaları/parametreleri ile explicit script/global atama isimleri toplandı; function parametresi, çıplak yerel atama ve foreach hedefleri case-insensitive karşılaştırıldı. 73 beyan edilmiş script/shared ad, 26 aday eşleşme ve 8 farklı ad bulundu. Parametre default ifadesindeki SourceRoot/Gateway gibi okumalar binding değildir ve listeden ayrıldı. Nested Base64Url yalnız kendi b parametresini taşır; bu script global adaylarıyla eşleşmez. PowerShell Parser veya script/probe yürütülmedi.

Bu salt metin aday listesidir; tek başına bug/PASS hükmü değildir. PowerShell otomatik değişkenlerinin bütün runtime kapsamlarını veya dinamik üretilen isimleri ölçen analiz değildir. Her adayın mevcut kaynak çağrı yolu aşağıda ayrı değerlendirildi.

| Script/global ad | Function-local adaylar (function:line) | Kaynak değerlendirmesi |
|---|---|---|
| `audience` | Token:871 (parameter) | Token açık parametresidir; Collect-Pair1162 caller içindeki audience değerini argüman verir, Token874 claims içinde bu parametreyi kullanır. Kasıtlı bağ. |
| `codes` | Check-Refusal:963 (assignment) | Somut yanlış binding: Check-Refusal963 gözlenen liste, 964 canonical bekleneni gölgeler; actual2b failure nedeni. Aynı 2b/6b ortak dalı. Başka Codes local ataması/paramı bulunmadı. |
| `issuer` | Token:871 (parameter) | Token açık parametresidir; Collect-Pair1162 caller içindeki mevcut issuer değerini argüman verir, Token874 claims içinde bu parametreyi kullanır. Kasıtlı bağ. |
| `path` | Full:117 (parameter); Below:125 (parameter); PlainPath:128 (parameter); New-PathGuard:140 (parameter); Outside:145 (parameter); Check-Inputs:159 (foreach-variable); Digest:176 (parameter); JsonFile:179 (parameter); PutJson:183 (parameter); FileStamp:248 (parameter); Initialize-ChildEnvironment:326 (assignment); Fetch:713 (parameter); Gateway-Source:811 (assignment); Check-BadReference:1004 (assignment); Read-Trx:1182 (parameter); Check-Routes:1311 (assignment); Inspect-Record:1543 (parameter); Run-Negative:1585 (parameter) | CLI RED ana blok1778 path değeri ile yardımcıların açık Path parametresi/role-local path adları eşleşir. Okumalar kendi parametre veya atanmış yerel rolle bağlıdır; CLI path değerini yanlışlıkla sabit beklenen sanan ortak karar yolu bulunmadı. |
| `record` | Remember-Error:744 (parameter) | Remember-Error parametresi bilinçli ErrorRecord/null girdisidir; kendi exception.Data alanını okur. CLI Record path çözümünü çağırmaz; yanlış global path binding saptanmadı. |
| `samples` | Check-Observation:1445 (assignment) | Check-Observation1445 doc.samples alır; mevcut offline HTTP/stop kontrollerine açık all/sample argümanlarıyla verilir. Canlı global Samples mapine yanlış bağ saptanmadı. |
| `sentinels` | Check-Observation:1444 (assignment) | Check-Observation1444 doc.authSentinels alır. Offline Check-Refusal/Check-AcSurface939 bu mevcut document bağlamındaki marker listesini kullanır; gerçek global oturum markerı yerine offline document değerinin kullanılması burada amaçlanan bağıdır. |
| `wanted` | Check-Observation:1497 (assignment); Confirm-PhaseZero:1636 (assignment) | Check-Observation1497 kendi HTTP request-role tablosundan; Confirm-PhaseZero1636 her receipt için Red-Expectation değerinden atar ve kendi lokal kontrolünde kullanır. CLI RED wanted1778/1781 bağını dolaylı varsayan bir caller yolu saptanmadı. |

Codes sabitinin bütün metinsel referansları:

- `73` `$Codes = @('PVG_DEPENDENCY_EVIDENCE_LINK','PVG_DEPENDENCY_FIELD_SECURITY','PVG_DEPENDENCY_INTAKE_STORE','PVG_DEPENDENCY_PERMISSION_GATE','PVG_DEPENDENCY_WORKFLOW_GATE')`
- `963` `        $codes=$body.Substring($prefix.Length).TrimEnd('.').Split(',') | ForEach-Object {$_.Trim()}`
- `964` `        Need ((Same-Strings @($codes|Sort-Object) $Codes) -and $body -cnotmatch 'IPvg|Diten\.|System\.') 15 'DEPENDENCY_CODE_SET'`
- `1032` `            (Same-Strings @($j.missingDependencyCodes|Sort-Object) $Codes)) 15 'READINESS_503'`

Ayrıntılı Codes çağrı yolu: live Collect → Collect-Hosts → Check-Refusal(case2b/6b) içinde 963/964 aynı local binding hatasıdır. Offline Check-Observation → Check-Refusal da aynı shared assertion dalını kullanır. Buna karşılık readiness yolu Collect-Hosts/Fetch → Check-Sample → Check-Health veya offline Check-Observation → Check-Sample → Check-Health1032, Codes local değişkeni atamaz ve Check-Refusal onun callerı değildir. Dolayısıyla 1032 doğru script-scope canonical listeye ulaşır. Check-Refusal local ataması script sabitini kalıcı değiştirmez; yalnız o function çağrısında bekleneni gölgeler.

Ek somut yanlış binding saptanmadı. Bu sonuç aday regex eşleşmelerinin otomatik kusur sayılmamasıyla elde edildi; keyfi her olası dinamik scope davranışı için güvence değildir. En dar yeni scope adayı aynı dependency-code shared kararındaki observed/expected isim ve scope ayrımıdır; readonly readiness referansı da kaynak haritasında görünmelidir. Öteki yerel adları topluca yeniden adlandırmak, host sırasını değiştirmek, helper/ürün/OS/environment kapsamını büyütmek için gerekçe çıkmadı. 6b bu failed run içinde çalışmadığından actual6b sonucu iddia edilmez.

Bu tarama R4 yöntem/scope/normal kapı veya kod GO değildir. Frozen P3, failed M2/private/out ve önceki tüm kanıtlar korundu; yalnız bu ek MD ve kaynak-only JSON raporu yazıldı.
