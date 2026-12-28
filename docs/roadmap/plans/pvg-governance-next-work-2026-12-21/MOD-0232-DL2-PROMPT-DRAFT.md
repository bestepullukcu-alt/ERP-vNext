# MOD-0232 DL-2 — ilk 19 context hücresi için gelecek test-only brief

**GÜNCELLENMİŞ ÖNERİ / NONDISPATCH / 2026-12-24.** Bu belge mevcut `docs/roadmap/plans/pvg-governance-next-work-2026-12-21/MOD-0232-DL2-PROMPT-DRAFT.md` için tam replacement önerisidir. Bugünkü yetki yalnız dış belgeleri hazırlamaktır; yürütülebilir işçi istemi, READY, kayıtlı WP veya kod GO değildir. Kapsanan öneri: mevcut CASE-CATALOG **1–19** context hücresi, **tek mevcut T2 dosyasında** future test-only batch. DL-2, DL-1 kalıcı kayıt tesliminden bağımsızdır; bütün pakete izin vermez. Katalog 20–81'deki diğer **62 hücre ertelenmiş açık kapsamdır**; tamamlanmış, iptal edilmiş veya yetkilendirilmiş sayılmaz.

Kaynak S=`6ff4349ca8d53f790b705c466da31b6621047316`; kaynak pinidir, gelecekteki Expected HEAD değildir. Tam path/blob/Git ham SHA-256/bayt/satır SOURCE-PINS.json'dadır. Mevcut [CASE-CATALOG](../pvg-next-preparation-2026-12-22/MOD-0232-CASE-CATALOG.md), [TEST-SHAPE](../pvg-next-preparation-2026-12-22/MOD-0232-TEST-SHAPE.md), [TEST-MATRIX](../pvg-next-preparation-2026-12-22/MOD-0232-TEST-MATRIX.md) ve [hazırlık DoR](../pvg-next-preparation-2026-12-22/MOD-0232-PREPARATION-DOR.md) korunur; bağlar önerilen repo replacement konumuna göredir. İstenen yazar profili Codex inherited, override yok; fiilî model/effort unknown/unmeasured.

| Gelecek yürütme kapısı | Bugünkü durum |
|---|---|
| Normal WP/kuyruk kimliği, gerçek DL-2 subset kaydı/yürürlük | TBD; yeni WP/Prompt/AC/FU/MOD kimliği veya kuyruk satırı oluşturulmadı |
| Code worktree / branch / temiz tek yazıcı / Expected HEAD | TBD; kaynak S bunların yerine geçmez |
| Exact pack sürümüne bağlı insan onayı ve yetkili account/HIGH onayı | Beste belirlenmiştir; gerçek onay cümlesi ve sürüm-bağlı satır henüz yoktur. Belirlenme, verilmiş onay değildir |
| Model/effort/mode kilidi, normal prompt gate/READY/registered dispatch | TBD; bu doküman teknik NONDISPATCH önerisidir |
| Ayrı Root kod GO ve test çalıştırma yetkisi | Yok; bugün kod/test/build/restore/install/scratch/checker/runtime çalıştırılmadı |
| Üretim mutation ve kontrollü ortam izni | Ayrı açık izin gerekir; future test-only tavanı bunu kapsamaz |

P status=`ready-for-dev`, build_gate=`open`, operational_runtime_gate=`closed`, owner=`AT`; `approval_status` alanı yoktur. Exact pack SHA-256 `63a574a4cdd8e37dfabff26ad5faccc48efecc144d511e6289d40af60c3d10f3` için mevcut formal/HIGH UYGUN, governance incelemesidir; bu yeni brief'in incelemesi, sürüme bağlı insan uygulama onayı veya dispatch değildir. Ali'nin M1-05 D1–D4 kabulü planlama politikasıdır; bu 19 hücreye kod izni olarak aktarılmaz.

## Güncel karar ve yerel teslim sınırı

[Ali'nin 2026-12-23 kararı](../../../records/decisions/2026-12/pvg-mod0231-narrow-scope-and-high-approver-2026-12-23.md) AT'nin kişiye bağlı olmayan rol etiketi olduğunu ve iki paketin HIGH onayını Beste'nin vereceğini belirler. AT için kişi ataması bu hazırlığın önkoşulu değildir. Aynı kayıttaki MOD-0231 tek-dosya seçimi MOD-0232 kod iznine dönüştürülmez. [Beste'ye hazırlanan tam yol/özetli istek](../pvg-next-preparation-2026-12-22/BESTE-HIGH-APPROVAL-REQUEST.md) beklemededir; bu tur onay cümlesi veya satır üretilmedi.

Ali'nin kabul ettiği D1–D4 politikaları, özellikle D3 kontrollü sürüm geçişi, yeniden onaya çıkarılmaz. Operasyonel lisans/QA/QPPV/CODESET/klinik kişi TBD'leri kendi kapsamlarında açık kalır; bu dar sentetik ilk19/T2 test önerisinin toplu önkoşulu yapılmaz. Gerçek worker, normal WP/istem, ExpectedHEAD, model/effort/mode, normal kapılar ve Root kod GO ayrı bağlanır. PR #568 birleşene kadar push/merge yok; hazırlıklar yerelde birikir ve işler tamamlandıktan sonra tek birleşik PR akışı CT tarafından yönetilir. Bu bölüm yeni PR açmaz veya uygulama başlatmaz.

## Koşullu tek dosya tavanı

Normal kapılar ve ayrı Root kod GO gelecekte tamamlanırsa önerilen tek yazım yolu:

`services/Diten.PvgService/tests/Diten.PvgService.MeddraCoding.Tests/MeddraCodingInMemoryServiceTests.cs` (**T2**).

T1 `MeddraCodingContractTests.cs`, TP `Diten.PvgService.MeddraCoding.Tests.csproj`, A/S/D üretim dosyaları ve bütün shared helper/proje/bağımlılık dosyaları salt okunurdur. Yeni dosya gerekmez. T2 içindeki test metodu/provider/test-içi operand enum'u ve yerel snapshot assertion düzeni yalnız future öneridir; bugün yazılmış C# yoktur. Başka test dosyası, proje veya ortak fixture/helper değişikliği gerekirse **DUR ve ayrı kapsam önerisi ver**; bu tavanı genişletme, izin varmış gibi ana brief'e ekleme. Ürün düzeltmesi gerekiyorsa testi zayıflatma ve CT'ye bildir.

## Korunacak baseline ve minimum test şekli

T2 `Missing_or_invalid_correlation_blocks_mutation()` Fact'i **aynen korunur**: aynı fresh service üzerinde iki Create çağrısı, correlation `""` → MissingCorrelationContext; 129 adet sentetik `c` → InvalidCorrelationContext; StoredItemCount=0 assertion'ı. Bu iki mevcut örnek ilk19'un yeni hücresi veya yeni19'a dahil runner vakası değildir. Diğer mevcut testler/provider'lar silinmez veya seyreltilmez.

En küçük ayrı taşıyıcı önerisi: T2 içinde `Context_validation_precedes_service_operation` adlı yeni theory ve context provider'ı. Bu yalnız teknik metot adı önerisidir; kayıtlı Prompt/WP kimliği değildir. Her satırın tipli verisi: `MeddraCodingOperation operation`, test-içi `ContextOperand operand` (TenantReference/ActorReference/ActorTypeReference/CorrelationReference), `string value`, `bool expectedAllowed`, `MeddraCodingReasonCode expectedReason`. xUnit provider'ının `IEnumerable<object[]>` dış kabı bu beş tipli alanı taşır; `object` komut torbası, reflection, dynamic veya ortak base command varsayımı kurulmaz. İmza öneridir, C# gövdesi değildir. Provider'ın 19 satırı bağımsız fresh service düzenler; aynı instance satırlar arasında taşınmaz.

Her operation dalı mevcut somut factory'den kendi command/query tipini kurar. Tek context operandı değişir; diğer alanlar valid kalır. Tenant için yalnız `ServerTenantContext.TenantContextReference`; actor için yalnız `ActorContext.ActorReference`; type için yalnız `ActorContext.ActorTypeReference`; correlation için yalnız `CorrelationContext.CorrelationReference`. Actor'ın diğer üyesi değiştirilmez. Null context/command davranışı bu subset değildir. Gerçek çağrı eşlemesi:

| operation / sabit metadata değeri | Somut girdi ve gerçek service çağrısı |
|---|---|
| CreateWorkItem | `CreateMeddraCodingWorkItemCommand`, `ValidCreateCommand()` → `service.CreateCodingWorkItem(command)` |
| ProposeCodedTerm | `ProposeMeddraCodedTermCommand`, `ValidProposeCommand(w)` → `service.ProposeCodedTerm(command)` |
| MarkReviewed | `MarkMeddraCodingReviewedCommand`, `ValidReviewedCommand(w)` → `service.MarkCodingReviewed(command)`; requested status Reviewed valid |
| GetById | `GetMeddraCodingMetadataByIdQuery`, `ValidGetByIdQuery(w)` → `service.GetByIdMetadata(query)` |
| List | `GetMeddraCodingMetadataListQuery`, `ValidListQuery()` → `service.ListMetadata(query)` |

`w` yalnız gerçek başarılı Create dönüşünden alınır; sabit beklenen generated ID veya provider'da önceden uydurulmuş hedef yoktur. S'nin Evaluate bağlantısı gerçekten çağrılır; expected döndüren mock veya kopya guard kullanılmaz.

## İlk19'un kapalı veri ve literal beklenti seçimi

Numaralar mevcut katalog sıra hücresidir; yeni test/AC/WP kimliği değildir. Whitespace değeri tam `" \t"` (bir boşluk ve tab); sınır değerleri 128/129 sentetik `c` harfidir. Empty-string eşdeğer matris eklenmez. Her satır Proposed/true, count=1 ve tek gerçek owner ID=w üzerinde başlar.

CASE-CATALOG'un mevcut 1–19 satırları exact satır kaynağıdır; 81 satırlı tablo yeniden üretilmez. Provider seçimi: 1–3 CreateWorkItem;4–6 ProposeCodedTerm;7–9 MarkReviewed;10–12 GetById;13–15 List. Her üçlü sırasıyla TenantReference/ActorReference/ActorTypeReference=`" \t"`; expectedAllowed=false; neden tenant için MissingServerTenantContext, actor/type için MissingActorContext. 16 GetById/correlation128=true/None;17 GetById/correlation129=false/InvalidCorrelationContext;18 List/correlation128=true/None;19 List/correlation129=false/InvalidCorrelationContext. Bu sabit beklentiler test verisidir, guarddan hesaplanmaz.

Bu **19 plan hücresi: 17 deny +2 allow**; koşmuş/discovered vaka sayısı, PASS veya coverage değildir. Provider'ın geçersiz operation/operand birleşimini sessizce default dalına düşürmesi önerilmez; beş açık somut dal ve kapalı veri kümesi bağımsız incelemede kontrol edilir.

## Dolu Proposed fixture ve U'nun ilk19'a uygulanması

Her satırda fresh `InMemoryMeddraCodingApplicationService` oluşturulur. ValidCreateCommand ile gerçek Create sonucu önce allowed/None ve tek record olarak assert edilir: Draft/false, count=1; çıkan CodingWorkItemReference w yakalanır. ValidProposeCommand(w) ile gerçek Propose allowed/None/tek w/Proposed/true olarak assert edilir. Fixture yalnız mevcut sentetik harf/token/opaque dictionary-version/CODESET referanslarıdır; gerçek MedDRA terimi/kodu/hiyerarşisi, örnek sözlük değeri veya lisanslı dosya içermez. Buradaki governance=true fixture değeri gerçek lisans/klinik onay kanıtı değildir.

Hedef çağrıdan **önce** valid owner context ile gerçek GetByIdMetadata(ValidGetByIdQuery(w)) ve ListMetadata(ValidListQuery()) yapılır. İkisi allowed/None, dolu ve tek w/Proposed/true olmalıdır; StoredItemCount literal1 alınır. Snapshot primitive count/ID/status/bool değerlerini tutar; mutable sonuç nesnesine alias verilerek eşitlik kurulmaz. Hedefe verilen bozuk context snapshot okumalarına taşınmaz.

Hedef çağrı yukarıdaki beş somut daldan birinde yalnız seçilen operandı değiştirir. Propose hedefinde arrange proposal'dan farklı sentetik opaque version/code/hierarchy canary'leri önerilir; yalnız context operandı geçersizdir, tokenlar valid kalır. Bu farklılık görünmeyen private bytes karşılaştırması değildir.

Sonuç assertion'ları tablo expectedAllowed/reason değerlerini **literal test verisi** olarak kullanır; üretim guardını tekrar çağırıp expected hesaplamaz. Deny17'de IsAllowed=false, tam reason, boş Records; allow16/18'de IsAllowed=true/None ve tam tek w/Proposed/true gerekir. Her sonuç metadata key kümesi tam `{module,operation,result}`; module=`MOD-0232`, operation yukarıdaki sabit ad, result deny için `Blocked`, allow için `Allowed`. Beklenen operation değeri actual sonuçtan türetilmez; beş sabit dal eşlemesinden gelir.

Hedef çağrıdan **sonra** aynı valid owner Get/List tekrar allowed/dolu olarak assert edilir; count=1, tek ID kümesi={w}, status=Proposed, HasProposedTerm=true önceki primitive snapshot ve literal değerlerle aynı kalır. Bu U tüm19'a uygundur: denied Create yeni kayıt yaratmamalı; denied Review Reviewed'a geçmemeli; denied Propose/read ve allowed read'lerde public owner görünümü değişmemeli. Boş/boş eşitliği veya yalnız count aynı kalması yeterli değildir. Liste sırası assert edilmez; tek ID kümesi esas alınır.

U, aynı private ProposedTerm/version/code/hierarchy bytes kaldığını, özel ID sayacının değişmediğini veya tam iç state/atomiklik/audit teslimini kanıtlamaz. Özellikle Proposed→Proposed/true proposal overwrite'ı public U'da görünmeyebilir; bu nedenle gerçek hedefin ret/metadata assertion'ı zorunludur. Yeni API, reflection, hook veya observability alanı eklenmez. HTTP404, JWT/RBAC, log/audit/trace redaction, persistence ve klinik doğruluk bu subset'te ölçülmez.

## Gelecek doğrulama komut planı — bugün çalıştırılmadı

Yalnız normal onaylı code worktree kökünde; SDK/offline cache/izinli output ortamı mevcut değilse DUR, install/indirme yapma. Aşağıdaki filtre ve logger adları teknik plan olup normal prompt'ta gerçek çalışma dizini/commit/çıktı yeriyle bağlanır. Bilinmeyen sonuç/TRX üretilmiş sayılmaz. `--no-restore` mevcut uygun restore varlığını varsayar; yoksa ayrı yetkili normal sürece dönülür.

Baseline (değişiklikten önce mevcut correlation Fact):

```powershell
dotnet test services/Diten.PvgService/tests/Diten.PvgService.MeddraCoding.Tests/Diten.PvgService.MeddraCoding.Tests.csproj -c Debug --no-restore --filter "FullyQualifiedName=Diten.PvgService.MeddraCoding.Tests.MeddraCodingInMemoryServiceTests.Missing_or_invalid_correlation_blocks_mutation" --logger "trx;LogFileName=mod0232-context-baseline.trx"
```

Final filtered (korunan Fact ve önerilen context theory; theory adı normal onaylı işte aynı kalırsa):

```powershell
dotnet test services/Diten.PvgService/tests/Diten.PvgService.MeddraCoding.Tests/Diten.PvgService.MeddraCoding.Tests.csproj -c Debug --no-restore --filter "FullyQualifiedName=Diten.PvgService.MeddraCoding.Tests.MeddraCodingInMemoryServiceTests.Missing_or_invalid_correlation_blocks_mutation|FullyQualifiedName=Diten.PvgService.MeddraCoding.Tests.MeddraCodingInMemoryServiceTests.Context_validation_precedes_service_operation" --logger "trx;LogFileName=mod0232-context-final-filtered.trx"
```

Final full TP (aynı final source'ta):

```powershell
dotnet test services/Diten.PvgService/tests/Diten.PvgService.MeddraCoding.Tests/Diten.PvgService.MeddraCoding.Tests.csproj -c Debug --no-restore --logger "trx;LogFileName=mod0232-context-final-full.trx"
```

Gerçek komut/cwd/source commit/exit/stdout/stderr/TRX; runner'ın gerçek örnek adları ve sayıları, failed/skipped/koşmayanlar ayrı kaydedilir. 81 veya19 sayısından suite sayısı türetilmez. Filtreli sonuç full TP kanıtı değildir. Normal repo required checks gerçek onaylı prompt'ta belirlenir; burada çalıştırılmadı. Kaynak pini farkı, fixture/helper genişleme gereği, baseline hatası veya unexpected skip/exception varsa CT'ye DUR; assertion düşürme yok.

## Ayrı izin gerektiren üretim olumsuz kanıt planı

Bugün A/S/D salt okunur; mutant/scratch/test/restore yapılmaz. Gelecekte ayrıca açık yetki ve kontrollü ortam verilirse yalnız bu19'un exact dalları adaydır: A.EvaluateReadGuards tenant predicate bypass; actor-reference veya actor-type predicate'ini ayrı kaldırma; correlation length `>`→`>=` (128 pozitif tanık) veya length kontrolünü bypass (129 ret tanık); S'de ilgili operation'ın Evaluate bağlantısını/ret kontrolünü ayrı bypass etme. Her tek derlenebilir mutantta yalnız ilgili plan hücresinin expectedAllowed/reason/metadata assertion'ı hedeflenir; arbitrary exception/build/setup hatası hedef RED sayılmaz. Baseline hedef GREEN → tek mutant hedef assertion RED → original source hash eksiksiz restore → aynı hedef restore GREEN zinciri ve exact kaynak/komut/çıktı korunur. Aynı public metadata bırakan private-byte mutantını U yakalar iddiası yoktur. Bu negatif kanıt yetkisi test-only onaydan çıkmaz; izin yoksa kanıt eksik raporlanır.

## Kaynak, keşif ve açık sahiplik kararları

Önceki brief'in aktardığı discovery-17 raporu/disposition/INTEGRITY (producer exit3, check-report exit0,696 ref) tarihî keşif bağlamıdır; bu güncellemede keşif yeniden çalıştırılmadı ve fresh sayılmadı. Mevcut parent MedDRA Coding / Coded terms on Safety Case, registry ve pack, PVG-M1-01/PVG-M1-05 hazırlık devamı olarak korunur. Yeni MOD/FU veya mükerrer uygulama önerisi yoktur. Tek ilk öneri bu19/T2 subset'idir. Tarihsel ref'lerdeki draft/TBD başlıkları bugünkü ownerAT/ready-for-dev sınırıyla karıştırılmaz. Discovery bütünlüğü dispatch güncelliği veya kapsam onayı değildir.

Kısmi inceleme: Blueprint XLSX doğrudan açılmadı; önceki brief'in aktardığı discovery-17 ve696 ref bu tur bağımsız semantik denetlenmedi. Başka makine/dirty/kayıt dışı/sonraki push görünmezliği ve keşfin scope okumaması sürer. Yazar discover/preflight/check-report yeniden çalıştırmadı. A/S/D/T1/T2/TP mevcut kaynakları bu S'de statik okundu; teknik metot/factory/reason/metadata/context sınırları kaynakla karşılaştırıldı, çalışma testi veya evaluated compile closure ölçülmedi.

AT rol etiketi kişi/account değildir; AT adına kişi eşlemesi aranmaz. Gerçek worker yürütme bağı henüz kurulmamıştır. QA, QPPV/klinik delege ve yedek/delegasyonları; MSSO/Hukuk lisans kanıtı; hedef sürüm/dil/tarih/kapsam/eşik/rollback kişileri operasyonel kapsamlarında TBD kalır ve dar sentetik test önerisine toplu engel sayılmaz. Source registry, lisans, CODESET, MOD-0231/MOD-0234, gerçek audit/evidence/workflow/masking/authorization/trace ve klinik/operasyon kapıları kapanmaz. Auth bu belge hazırlığının önkoşulu değildir. Import/aktivasyon/rollback/runtime/API/host/DI/persistence/Mongo/UI/Gateway/export/AI/partner seçimi kapsam dışıdır. Git commit/push/PR/merge ve approval/queue yazımı bu brief'le yetkilendirilmez.
