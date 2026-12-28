# MOD-0232 DL-2 — test ve olumsuz kanıt hazırlık matrisi

2026-12-22 · ÖNERİ / NONDISPATCH. Yalnız statik kaynak/assert karşılaştırması. Fiilî model/effort unknown/unmeasured; istenen profil inherited. Bu belge yeni WP/AC/FU kimliği, READY, onay veya kod GO oluşturmaz.

Bütün atıflar `2aa0168a2cf0cf49820f58d85aba442e4d5f749b` commit nesnelerinedir. `A:293` biçimi kaynak anahtarındaki tam yolun 293. satırı@bu commit anlamındadır; her adayda sembol ayrıca belirtilir. SOURCE-PINS.json tam blob/bayt/hash kimliklerini taşır.

## Ortak ölçüm ve tekrar sınırı

T1:11 Fact+2 Theory/36 Assert çağrı yeri; T2:12 Fact+2 Theory/78 Assert. Toplam27 metot/114 çağrı yeri yeniden metin sayımıdır; PASS, koşmuş vaka veya coverage değildir. TP:1–19 net8.0/xUnit ve gerçek Application proje referansını gösterir; çalıştırılabilirlik ölçülmedi.

Gerçek public service veya gerçek MeddraCodingContractGuard.Evaluate çağrılır. Beklenen reason/status/literal değer guarddan yeniden hesaplanmaz; üretim guardının kopyası veya expected döndüren mock yoktur. Wiring T2, token şekli T1'de ölçülür; aynı hücre iki dosyaya tekrar yazılmaz. Mevcut theory/flow genişletilir. Fixture/snapshot helper gerekirse yalnız T1/T2 içinde kalır; shared code/proje değişmez.

**Ortak ret kabulü:** IsAllowed=false, tam ReasonCode, Records boş; metadata tam module/operation/result anahtar kümesi ve ilgili operation/Blocked değerleri. Mutasyonlarda aynı service instance'da önce/sonra StoredItemCount ve izinli owner GetByIdMetadata/ListMetadata üzerinden ID/ReviewStatus/HasProposedTerm karşılaştırılır. Primitive snapshot alınır; owner okumaları allowed ve dolu assert edilir, boş/boş eşitliği kanıt sayılmaz. Read retlerinde de kayıt önceden doludur. Public snapshot yalnız bu gözlenebilir değerlerin korunduğunu ölçer.

**İç state sınırı:** S.ToMetadataRecord:147–151 ve StoredCodingWorkItem:153–155 raw source/proposal/version/code/hierarchy bytes göstermez. Başlangıç Proposed iken true→true HasProposedTerm, aynı term bytes'ının kaldığına kanıt değildir. Yeni API/reflection/private erişim/observability hook yoktur. Tam iç state, özel sıra sayacı, kalıcılık veya audit atomikliği sonucu çıkarılmaz. Injected guard kararı gerçek RBAC/audit/lisans/workflow ölçümü değildir.

## P0 — context/actor

**Üretim:** MeddraCodingContractGuard.EvaluateReadGuards A:285–323; tenant:293, actor/type:298, correlation length:313; beş Evaluate overload A:152–248. S.CreateCodingWorkItem:14, ProposeCodedTerm:38, MarkCodingReviewed:64, GetByIdMetadata:94, ListMetadata:112 gerçek bağlantılardır.

**Mevcut:** T1.Missing_or_invalid_correlation_blocks:42–51 ve T2:62–74 yalnız create; T2:200–227 get missing-correlation içerir. Tenant/actor/type boş dalları assert edilmez.

**En küçük delta / T2:** beş public operasyonun her birinde yalnız tenant reference, actor reference veya actor type reference sırayla `" \t"` olsun; diğer tüm alanlar valid. Empty ve whitespace aynı HasValue dalını sınadığından eşdeğer ikinci empty-string matrisi eklenmez. Get/List için ayrıca 129-character correlation ret ve 128-character allowed pozitif sınır hücresi. Propose/review hedefi Proposed, read hedefi dolu kayıt; her hücre fresh service.

**Yeni assertion/fixture:** MissingServerTenantContext / MissingActorContext / InvalidCorrelationContext ve ortak ret/public snapshot. 128 read hücresinde gerçek owner record döner. Sadece sentetik harf kimlikleri. Null command/context nesne davranışı bu önerinin konusu değildir. Private bytes korunması kanıtlanmaz.

**Exact olumsuz plan:** A:293 bypass; A:298 actor-reference veya actor-type predicate'ini ayrı kaldır; A:313 `>`→`>=` veya max kontrolünü bypass. İlgili tek hücrenin false/reason veya 128 allowed assertion'ı kırılmalıdır. Service'de ilgili Evaluate çağrısını atlama mutantı ilgili operasyon hücresini kırmalıdır. Uygulanmadı.

## P0 — guard bağlantısı

**Üretim:** MeddraCodingContractGuard.EvaluateMutationGuards A:250–282: read:261, handoff:267, audit:272, dictionary:277; EvaluateReadGuards permission:303/field:318. S.ProposeCodedTerm:38–55, MarkCodingReviewed:64–85 ret-before-write.

**Mevcut:** T2.Denied_create_guards_block_mutation:51–59 beş create kararı; T2:94–110 propose token invalid; T2:200–227 get permission/list field deny. Propose/review bağlantıları bunlarla tam ölçülmez.

**En küçük delta / T2:** propose ve review'de yalnız permission/field/handoff/audit/dictionary deny tek tek. Beklenen nedenler sırasıyla PermissionDenied/FieldPolicyDenied/SourceTermHandoffDenied/AuditIntentDenied/DictionaryGovernanceDenied. Propose için Draft ve Proposed başlangıçları, review için Proposed başlangıcı. Read'de yalnız eksik iki çapraz hücre: get field-deny, list permission-deny. Create'in mevcut beş hücresi tekrar edilmez.

**Yeni assertion/fixture:** ortak ret/snapshot; denied propose Draft/false kalır, Proposed propose/review Proposed/true kalır; count/owner ID kümesi aynı. Proposed başlangıçta yeni öneri farklı sentetik opaque version/code/hierarchy canary taşır; aynı private bytes kaldı denmez. Denied Draft hücresi proposal varlığı yaratılmadığını public boolean ile ayırır.

**Exact olumsuz plan:** ilgili A deny dalını ayrı kaldır; S:38/64 Evaluate bağlantısını veya :39/65 ret kontrolünü ayrı bypass et. False/reason ve Draft/review state assertion'ı kırılmalı. Read çapraz hücreleri A:303/318'i hedefler. Aynı public metadata bırakan iç bytes mutantını yakalama iddiası yoktur.

## P0 — review önkoşulu

**Üretim:** A.Evaluate(MarkMeddraCodingReviewedCommand):216–218 yalnız Reviewed kabulü; S.MarkCodingReviewed:75–77 proposal-null koşulu.

**Mevcut:** T2.Full_in_memory_flow_returns_metadata_only:146–165 proposal sonrası review; Non_reviewed_review_status_blocks_before_state_change:254–276 Draft/ReviewRequired/Blocked reddi.

**En küçük delta / T2:** Draft/no-proposal + valid Reviewed tek hücre. Mevcut statü theory'sine Proposed ve `(MeddraCodingReviewStatus)(-1)` ekle; üç eski satırı kopyalama. Geçersiz enum sentetik sınır değeridir, yeni domain state değildir.

**Yeni assertion:** InvalidRequest/empty ve ortak snapshot; ilk hücre Draft/false/count aynı, theory hücreleri Proposed/true kalır. Mevcut izinli normal review korunur. Klinik kabul/workflow veya private bytes ölçülmez.

**Exact olumsuz plan:** S:75 null guardını kaldırmak Draft ret/state assertion'ını; A:216 status koşulunu gevşetmek ek theory ret assertion'ını kırmalıdır.

## P0 — yabancı/bilinmeyen hedef

**Üretim:** S.TryGetSameTenantItem:130–142 (tenant equality:136); ProposeCodedTerm:44–46, MarkCodingReviewed:70–72, GetByIdMetadata:100–102.

**Mevcut:** T2.Cross_tenant_read_and_write_do_not_leak_existence:168–197 foreign get/propose ve missing get için false/NotFound/empty; owner after-state yok.

**En küçük delta / T2:** mevcut testi owner Proposed kayıtla genişlet; foreign review/missing review/missing propose ekle. Mevcut foreign propose sonucu yeniden kullanılır, kopya test yok. Aynı operasyon için foreign/missing bool/reason/metadata/empty records aynı olmalıdır; get karşılaştırması mevcut hücrede korunur.

**Yeni assertion/fixture:** NotFound/empty ve owner snapshot; serialize edilmiş denied sonuçlarda hedef/tenant/actor/correlation canary yok, generated hedef ID de yok. Missing ID sentetik harf etiketidir. HTTP endpoint olmadığından HTTP404 kanıtı değildir; private term bytes korunması kanıtlanmaz.

**Exact olumsuz plan:** S:136 tenant predicate'ini true yapınca foreign assertion; S:70 missing-target retini bypass edince missing-review assertion'ı veya unexpected exception testini kırmalı. Unexpected exception success sayılmaz; exception dökümü güvenli çıktı kanıtı değildir.

## P0 — dolu karışık tenant/Ordinal

**Üretim:** S.ListMetadata:118–125 tenant StringComparison.Ordinal:123; S.TryGetSameTenantItem:135–136 Ordinal tenant equality. S:7 dictionary-key comparer başka bir work-item-ID konusudur; tenant testi onun kanıtı diye sunulmaz.

**Mevcut:** T2.Cross_tenant_list_returns_empty_metadata_without_existence_leak:235–252 yalnız A kayıtlı/B boş. Tüm sonuçları boşaltan filtre burada geçebilir.

**En küçük delta / T2:** aynı service'de iki tenant için birer kayıt; case-çifti `tenant-opaque-a` / `TENANT-OPAQUE-A`. Owner listeleri tam kendi tek generated ID'sini döndürür, foreign ID içermez; owner get allowed/dolu, foreign get NotFound/empty. Liste sırası assert edilmez. Yeni pozitif owner kontrolü eski B-boş hücresinin kopyası değildir.

**Kültür ve fixture sınırı:** CurrentCulture/CurrentUICulture değerleri kaydedilir; try/finally içinde tr-TR atanır, ikisi finally geri konur. Case-çifti Ordinal→OrdinalIgnoreCase mutantını ayırır; yalnız tr-TR ayarlamak case-sensitive CurrentCulture mutantını ayırmayı kanıtlamaz. İkinci sentetik çift adayı `tenant-opaque-\u00E9` / `tenant-opaque-e\u0301` (bileşik/ayrışık harf). Gelecek koşuda gerçek platformda Ordinal farklılık ve tr-TR CurrentCulture eşdeğerliği açık fixture önkoşulu olarak ölçülmelidir. Eşdeğerlik yoksa kültür mutant duyarlılığı **ölçülemedi** raporlanır; skip/PASS ile kanıt uydurulmaz. Bu tur bu platform önkoşulu koşulmadı. Önkoşul ölçümü üretim guardının kopyası değildir; farklı comparatorları ayırabilecek fixture uygunluğunu sınırlar.

**Exact olumsuz plan:** S:123 Ordinal→OrdinalIgnoreCase mutantını case-çiftinin tam ID kümesi; ayrı S:136 aynı mutantı foreign get kırmalıdır. S:123 ve :136 Ordinal→CurrentCulture mutantlarını ancak ikinci çiftin önkoşulu doğrulanırsa ikinci çift assertion'ları kırmalıdır. S liste filtresi false mutantını owner-positive, true mutantını tam ID kümesi kırar. Bu yalnız tenant reference string sözleşmesidir; JWT/header veya tüm platform locale garantisi değildir. Public metadata ötesi iç state claim yoktur.

## P1 — operand/token sınırları

**Üretim:** A.Evaluate(Create):170 ve IsValid(Mod0231SourceTermReference):326–330; Evaluate(Propose):193, Evaluate(Review):216, Evaluate(Get):236; IsValid(MeddraCodedTermReference):332–340. D.MeddraDictionaryVersionReference.UsesOpaqueReferences:14–21 ve D.MeddraCodedTermReference.UsesOpaqueReferences:29–37.

**Mevcut:** T2:11–23 source-ref empty; :129–142 lifecycle false; :26–46 governance false; :94–110 code internal-space. T1.InvalidOpaqueDictionaryReferenceCases:301–331 dictionary internal-space/dictionary129, code internal-space/hierarchy129.

**En küçük delta / T2:** create caseProcessing/lifecycle ref tek tek whitespace; propose/review/get target ref whitespace → InvalidRequest/empty, ortak snapshot. Source-empty/lifecycle-false/governance-false tekrar edilmez.

**En küçük delta / T1:** dictionaryVersion/codesetVersion/code/hierarchy dört alanının her birinde empty, whitespace-only, internal-tab, length128 allowed, length129 blocked. Mevcut dictionary129/hierarchy129 hücreleri kapatır ve yeniden eklenmez. Eski internal-space örnekleri korunur; tab farklı whitespace karakteridir. Diğer alanlar valid, bütün tokenlar farklı sentetik harflerden oluşur; uzunluk salt tekrarlanan harftir, gerçek dictionary örneği yoktur.

**Yeni assertion:** gerçek Evaluate(Propose) false/InvalidRequest veya true/None, tam safe metadata. 128 ve129 literal test beklentisidir, üretim predicate'inin yeniden hesaplanması değildir. T1 yalnız guard çağrısı state değişimini gözlemlemez; state koruması sadece T2 public snapshot için ileri sürülür. Dictionary varlığı/sürüm uyumluluğu/lisans/hiyerarşi doğruluğu kanıtlanmaz.

**Exact olumsuz plan:** A:328/329 source predicate'i, A:193/216/236 target HasValue; D:15/16/31/32 token operandını ayrı kaldır. D:20/36 `<=128`→`<128` veya `<=129` değişikliği 128/129 hücresini; D:21/37 whitespace kontrolü kaldırılması internal-tab hücresini kırmalı. Her değişiklik ayrı deneydir.

## P1 — gerçek dolu allowed çıktı

**Üretim:** A.MeddraCodingSafeResult.Allowed:75–84; MeddraCodingOperationResult.Allowed:102–105; MeddraCodingMetadataRecord:116–119; S.ToMetadataRecord:147–151 ve beş dönüş S:31/57/87/105/127.

**Mevcut:** T1.Valid_contract_shape_allows_safe_metadata_only:246–255 üç metadata value'ya bakar, exact key seti yok. T2 full-flow:146–165 allowed/final-state/count; blocked serialization:279–313 bazı girdide bulunmayan canary'leri sayar.

**En küçük delta / T2:** mevcut full-flow'u farklı source/case/lifecycle, tenant/actor/type/correlation, opaque dictionary/codeset/code/hierarchy canary'leriyle güçlendir. Beş gerçek operasyonun **her biri allowed ve dolu** önce assert edilir; factory-result uydurulmaz. Create Draft/false, propose Proposed/true, review/get/list Reviewed/true ve aynı generated ID kontrol edilir.

**Yeni assertion:** tüm response serialize edilip JSON üye kümeleri mevcut serializer'a göre parse edilir: root tam Result/Records; Result tam IsAllowed/ReasonCode/Metadata; Metadata tam module/operation/result; her record tam CodingWorkItemReference/ReviewStatus/HasProposedTerm. Her operasyonun sabit operation adı/Allowed/None beklenir. Casing bu serializer'ın public member biçimidir, genel wire casing garantisi değildir. Girişte gerçekten bulunan farklı canary'lerin tamamı çıktıdan yok, expected generated ID kalabilir. Girdide olmayan patient/reporter kelimeleriyle kanıt büyütülmez.

**Exact olumsuz plan:** A:79–84 ek metadata key mutantı exact-key assertion'ını; S dönüş modeline input canary sızdıran veya yeni public member ekleyen ayrı mutant absent-canary/member assertion'ını kırmalıdır. Yeni public field mutasyonu üretim değişikliği gerektirir, iki test dosyası yetkisine dahil değildir. Logs/audit/trace bu yüzeyde bulunmaz; onların redaction'ı veya private proposal bytes'ı kanıtlanmaz.

## Gelecek kabul/olumsuz kanıt sınırı

Yedi aile tek ilk kapsam önerisidir; yeni AC numarası yok. Pack Test Expectations:588–611 ve Failure Path:439–473'ün yalnız mevcut no-dictionary sözleşme alt kümesine bağlıdır; runtime/lisans/klinik kutucukları kapatmaz. Gelecek reviewer her delta'nın gereğini ve existing-assert farkını doğrular.

Gelecekteki test-only allowlist sadece T1/T2'dir. Üretim mutantı için **ayrı açık yetki ve kontrollü ortam** gerekir; bu tur veya test-only izin mutation yetkisi değildir. O yetki yoksa mutant uygulanmaz, olumsuz kanıt eksik diye raporlanır. Yetki sonrası bir seferde tek exact değişiklik, baseline hedef test çıktısı, hedef assertion fail çıktısı, üretim dosyası hash ile eksiksiz restore ve aynı hedefin restore sonrası pass çıktısı gerekir. Mutant ürün değişikliği olarak teslim edilmez. Önkoşul tutmaması veya hedef assertion'ın kırılmaması başarı değildir. Bu tur test/build/restore/mutation/scratch hiç koşulmadı.

## Kaynak anahtarı

- **A** = `services/Diten.PvgService/src/Diten.PvgService.Application/MeddraCoding/MeddraCodingApplicationContracts.cs@2aa0168a2cf0cf49820f58d85aba442e4d5f749b`
- **S** = `services/Diten.PvgService/src/Diten.PvgService.Application/MeddraCoding/InMemoryMeddraCodingApplicationService.cs@2aa0168a2cf0cf49820f58d85aba442e4d5f749b`
- **D** = `services/Diten.PvgService/src/Diten.PvgService.Domain/MeddraCoding/MeddraCodingDomainContracts.cs@2aa0168a2cf0cf49820f58d85aba442e4d5f749b`
- **T1** = `services/Diten.PvgService/tests/Diten.PvgService.MeddraCoding.Tests/MeddraCodingContractTests.cs@2aa0168a2cf0cf49820f58d85aba442e4d5f749b`
- **T2** = `services/Diten.PvgService/tests/Diten.PvgService.MeddraCoding.Tests/MeddraCodingInMemoryServiceTests.cs@2aa0168a2cf0cf49820f58d85aba442e4d5f749b`
- **TP** = `services/Diten.PvgService/tests/Diten.PvgService.MeddraCoding.Tests/Diten.PvgService.MeddraCoding.Tests.csproj@2aa0168a2cf0cf49820f58d85aba442e4d5f749b`
- **P** = `execution/domains/pharmacovigilance/module-packs/MOD-0232-meddra-coding.md@2aa0168a2cf0cf49820f58d85aba442e4d5f749b`
- **DC** = `execution/domains/pharmacovigilance/domain-config.md@2aa0168a2cf0cf49820f58d85aba442e4d5f749b`
- **CP** = `execution/portfolio/delivery-capability-packs/DCP-004-pvg-urgent-w3-development-block.md@2aa0168a2cf0cf49820f58d85aba442e4d5f749b`
- **M** = `docs/roadmap/plans/pvg-owner-decisions-2026-12-21/M1-05-MEDDRA-DECISIONS.md@2aa0168a2cf0cf49820f58d85aba442e4d5f749b`
- **ACCEPT** = `docs/records/decisions/2026-12/pvg-owner-decisions-approval-2026-12-21.md@2aa0168a2cf0cf49820f58d85aba442e4d5f749b`
- **DISC** = `docs/records/audits/2026-12/pvg-next-preparation-13/discovery/MOD-0232.txt@2aa0168a2cf0cf49820f58d85aba442e4d5f749b`
- **DISPOSITION** = `docs/records/audits/2026-12/pvg-next-preparation-13/discovery/DISPOSITION.md@2aa0168a2cf0cf49820f58d85aba442e4d5f749b`
