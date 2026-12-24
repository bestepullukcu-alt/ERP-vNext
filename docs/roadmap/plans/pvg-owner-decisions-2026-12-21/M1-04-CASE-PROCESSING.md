# PVG-M1-04 · MOD-0231 Case Processing — Signal Minimum Scope iş paketi taslağı

**TASLAK / NON-DISPATCH · 2026-12-21.** Ali’nin değerlendirmesine sunulur; hiçbir öneri uygulanmış veya onaylanmış sayılmaz. Ürün kodu, test çalıştırma, kurulum, runtime, Git yazımı ve başka domain değişikliği içermez. Önerilen ilerideki belge yeri: `docs/roadmap/plans/pvg-owner-decisions-2026-12-21/`; henüz olmamış işi anlattığı için docs-organization soru 3. Model/effort devralındı; fiilî değer unknown/unmeasured.

## 1. Sabit kaynak ve mevcut yetki

Üretim/paket okuması yalnız `5e0fa0f0af764cd2d38f29028dc91d3b3e48d2e9` Git nesnelerinden yapıldı. CT HEAD `7b53574c449e0b8c031df1e0d4749b1b0e9f18cd` bağlam pinidir; bu belgedeki ürün gerçeğinin kaynağı değildir. Kaynak kısa adları ve tam path/blob/SHA-256/bayt/UTF-8 satırları `M1-04-03-SOURCES.json` içinde yer alır. `[P231:21–40]` biçimi o kaynağın sabit commit satırlarıdır; çalışma ağacı gerçeği iddiası değildir.

Kanonik kimlik **MOD-0231 Case Processing**. Signal Minimum Scope yalnız DCP-004 teslim dilimidir; MOD-0234 Signal Management değildir. Paket `ready-for-dev`, build gate `open`, operational runtime gate `closed`; ayrı iş paketiyle yalnız PvgService içindeki operasyonel olmayan class-library sözleşme/testleri mümkündür. `shell: tenant`, `golden_reference: compact`, `entity_base: EntityBase`, 16 alan metadata’sı ekran yapma izni vermez. [P231:1–40,81–108,133–152; DCP:21–53]

**Sahiplik sıfırdan açık değildir.** 20 Ekim kayıt satır 59, MOD-0231 ve MOD-0232 için paket sahibi **AT** rol etiketini zaten kararlaştırmıştır. Kişi veya e-posta türetilmez. P231 frontmatter `owner: TBD`, kayıt gereği ayrı onay satırlı künye düzeltmesi borcudur; bu taslak değiştirmez. Mevcut karar AT’nin paket sahibi rolüdür; teknik/teslim hesap verebilirliğinin bu role ayrıca bağlanması aşağıdaki M104-OWN önerisidir, önceden atanmış sayılmaz. QPPV iş/klinik politika onayı ayrıdır. [DISC:56–64; P231:12]

## 2. Mükerrer üretim yerine ölçülen boşluk

Sabit ağaçta CaseProcessing altında **5 Domain dosyası, 12 Application dosyası**, CaseProcessing.Tests içinde **iki C# test dosyası ve bir csproj** vardır. Bu yüzden “Case Processing scaffold’ını baştan yarat” istemi önerilmez. Envanter manifestte tek tek pinlidir.

| Var olan sözleşme / davranış | Ölçüm ve sınır |
|---|---|
| SafetyCaseMaster, SafetyCaseMasterStatus, SignalMinimumLifecycleState | Master aynı tenant bağlamıyla handoff kabul eder; assessment ve ready geçişleri vardır. Kalıcı iş servisi değildir. [MASTER:3–44; APP:12–79] |
| Mod0230HandoffReference | v0.1: IntakeDraftId, IntakeNumber, ReceivedAtUtc, TriageOutcomeCode, RouteTargetQueueCode, EvidenceLinkReferenceIds; tenant istemci alanı değildir. Bu şekil onaylı operasyonel v1 değildir. [HAND:3–9; P231:207–257] |
| SignalMinimumAssessment | 16 planlı alan zaten record’da vardır; öncelik/geçerlilik/queue/exposure/seriousness/event/expectedness/evidence/relevance/readiness/notes kapsamı. Kontrollü değer ve klinik doğruluk onayı yoktur. [ASSESS:3–19; P231:110–131] |
| GuardContext ve Validator | İzin, field policy, workflow, evidence kararları eksik/deny ise başarısız; correlation biçimi kontrol edilir. Çağıranın verdiği Allowed kararları gerçek adapter/owner imzası yerine geçmez. [GUARD:3–22; VALID:65–128] |
| Bellek içi ApplicationService | Accept, Update, MarkReady, GetByIdMetadata, ListMetadata; tenant filtreli bellek sözlüğü ve metadata cevapları. [APP:12–160] |
| Test kaynakları | Client TenantId yokluğu, v0.1 şekli, eksik/deny guard, PHI echo yokluğu, cross-tenant, altyapı yokluğu senaryoları zaten yazılıdır. Çalıştırılmadı; yeşil/test sayısı iddiası yok. [CTEST:24–246; ATEST:24–228] |

**Çıkarım / önerilen tek ilk kapsam:** mevcut sınırları koruyarak, P231 Owned Objects tablosundaki *Case Processing Trace*, *Evidence Pack Requirement* ve *Signal Handoff Summary* için operasyonel olmayan metadata sözleşmelerinin açıkça adlandırılması ve mevcut modelle uyumluluk test planının tamamlanması. Kaynakta aynı adlı bağımsız tipler mevcut envanterde görülmedi; bu, tüm repo davranış eksikliği veya gelecekte yeni tip zorunluluğu kanıtı değildir. AT önce mevcut metadata sonuçlarının bu gereksinimleri karşılayıp karşılamadığını alan eşlemesiyle inceler; karşılıyorsa yeni tip eklemez. [P231:81–97,194–205,553–564]

## 3. İlerideki sınırlandırılmış istemin somut kapsamı

Aşağıdaki path/symbol’ler **öneridir**, açılmış WP veya düzenleme izni değildir. Mevcut 17 ürün dosyası yeniden scaffold edilmez. Yeni WP numarası, Module ID veya READY satırı üretilmez.

| İleride önerilen tam göreli path | Önerilen sembol / içerik |
|---|---|
| `services/Diten.PvgService/src/Diten.PvgService.Application/CaseProcessing/PvgCaseProcessingTraceMetadata.cs` | `PvgCaseProcessingTraceMetadata`: güvenli operation/reason/UTC/reference metadata; gerçek AuditEvent append veya trace issuer değildir. |
| `services/Diten.PvgService/src/Diten.PvgService.Application/CaseProcessing/PvgCaseProcessingEvidenceRequirement.cs` | `PvgCaseProcessingEvidenceRequirement`: gerekli evidence türü ve eksik/pending/denied anlamı; link deposu veya completeness motoru değildir. |
| `services/Diten.PvgService/src/Diten.PvgService.Application/CaseProcessing/PvgSignalMinimumHandoffSummary.cs` | `PvgSignalMinimumHandoffSummary`: MOD-0234 için case reference/lifecycle/readiness metadata’sı; signal hipotezi, değerlendirmesi, gerçek hasta anlatısı veya veri ürünü içermez. |
| `services/Diten.PvgService/tests/Diten.PvgService.CaseProcessing.Tests/PvgCaseProcessingHandoffBoundaryTests.cs` | `PvgCaseProcessingHandoffBoundaryTests`: mevcut domain/application üretim tiplerini tüketen sözleşme ve olumsuz kontroller. |

Gerekçe: owned-object boşluklarını kanıtlanabilir dar sözleşmeye indirir; mevcut bellek uygulamasını kalıcı runtime’a dönüştürmez. Önkoşul: AT ve tüketici sahipleri alan eşlemesini onaylar, bağımsız inceleme ve normal pack/prompt/dispatch kapıları geçilir. Mevcut APP/Domain veya shared csproj değişikliği gerektiği anlaşılırsa durulur ve tam path/body kapsamı ayrıca önerilir; bu tablonun gizli genişlemesi sayılmaz.

MOD-0230 source SoR ve v0.1 reference kalır; gerçek handoff üretimi iddia edilmez. MOD-0232 coded-term/dictionary-version sahibi kalır; kodlama yapılmaz. MOD-0234 consumer lifecycle kabulü üç ayrı planlı durumu ayırır: SignalMinimumReady, HandoffToSignalQueued, HandoffToSignalAccepted. Bugünkü modelde ready bulunması queued/accepted teslim kanıtı değildir; bu taslak onların geçişini uygulamayı önermez. Evidence-link otoritesi MOD-0031, audit MOD-0021, workflow MOD-0023 ve field policy MOD-0019’dur. [P231:74–75,171–205,207–276]

## 4. Kabul planı, STOP ve Ali’nin cevapları

Gelecekteki kabul kanıtı: 16 alanı pack ile tek tek eşleyen tablo; v0.1 ile önerilen summary arasında metadata-only eşleme; client TenantId/correlation otoritesi eklenmediğini gösteren shape kontrolü; eksik/deny upstream, field, permission, workflow ve evidence durumlarında güvenli engelleme; raw PHI/PII/free text içermeyen metadata; cross-tenant görünmezlik; MOD-0232 ve MOD-0234 sahipliğine taşma yokluğu; yasak altyapı taraması. Mevcut iki test dosyası regresyon planına dahil edilir. Test/guard üretim tiplerini ölçmeli; bir kontrol kaldırıldığında ilgili negatif kontrolün başarısız olacağı bağımsız red/green planı hazırlanmalıdır. Bu turda build, test veya sabotaj çalıştırılmadı. [P231:553–577; CT/ATEST; AGENTS §6.1]

**STOP:** API/host/Program/controller, Gateway, frontend, settings, Mongo/persistence/repository, seeds/grants/catalog, jobs, integration, AI, export/archive/void/delete/bulk-delete, gerçek audit yazımı veya permissive adapter gerekirse dur. Başka pack/domain, kanonik frontmatter ve korunan yollar değiştirilmez. Operasyonel kullanım, E5 veya onaylı handoff iddia edilmez. [P231:21–26,133–167; DCP build/runtime ayrımı]

| Belge içi karar ID | Tek öneri, karar sahibi ve Ali’ye net soru |
|---|---|
| M104-OWN | Kaynak DISC:59; mevcut karar yalnız AT paket sahipliğidir. Gerekçe bu kararı koruyarak teknik/teslim hesap verebilirliğini ayrı öneri olarak somutlaştırmak. Önkoşul künye için ayrı version-bound onay. **Ali:** “Mevcut AT paket sahibi rolüne MOD-0231 teknik/teslim hesap verebilirliğini ayrıca bağlama önerisini kabul ediyor musun; owner:TBD düzeltmesini ayrı onaylı künye işi olarak tutalım mı?” QPPV klinik politika sahibi rolüdür; kişisi TBD. |
| M104-GAP | Kaynak P231 Owned Objects ve ölçülen envanter. Karar AT + PVG paket sahibi, MOD-0234 tüketici sahibi (kişi TBD); QPPV klinik anlamlar için. **Ali:** “Baştan scaffold yerine §3’teki dört path ile sınırlı, mevcut tipe eşleme önce koşullu sözleşme boşluğu hazırlığını ilk kapsam olarak seçiyor musun?” Cevap yalnız hazırlık kapsamını seçer; dispatch değildir. |
| M104-GATE | Kaynak P231:539–564 ve DCP. Karar PVG paket sahibi + ilgili enabler sahipleri; owner mapping eksikleri TBD. **Ali:** “Bu kapsamın yalnız ayrı inceleme/pack/prompt/dispatch kapılarından sonra class-library sözleşme/test işine dönüşmesini ve runtime kapısının kapalı kalmasını teyit ediyor musun?” Eksik klinik/politika kararları QPPV’ye ayrı gider. |

**Kısmi inceleme:** Blueprint canlı keşif komutları bu alt görevde tekrar edilmedi; root keşfi ayrı yürütür. Repo Git nesnesi envanteri ölçüldü; runtime, E5, lisans/kişi kimliği, test başarıları ve operasyonel enabler kabulü ölçülmedi. Bu belge bağımsız denetime gönderilmek üzere dondurulur; onay yerine geçmez.
