# PVG-MOD0230-FieldSecurity-Contract v1 — tüketim hazırlığı

**TASLAK / NON-DISPATCH · 2026-12-24.** Mevcut M103-FIELD devamıdır; imza, kod GO, READY veya operasyonel kabul değildir. Kaynak `S=6ff4349ca8d53f790b705c466da31b6621047316`.

[21 Aralık kabulü](../../../records/decisions/2026-12/pvg-owner-decisions-approval-2026-12-21.md):14,33,38, [M103-FIELD önerisinin](../pvg-owner-decisions-2026-12-21/M1-03-OPERATIONAL-APPROVALS.md):20 imza/rol/bağımlılık yaklaşımını kabul eder; MOD-0019 kaynak sahibi imzası, çalışan adapter ve E5 üretmez. Teknik sahibi/imzalayan kişi ve QPPV kişi adı TBD kalır. Sağlık verisinin PHI/PII sınıflandırması QPPV yetkisidir; teknik kapı bu yetkiyi vermez.

[Pack](../../../../execution/domains/pharmacovigilance/module-packs/MOD-0230-case-intake-triage.md):11–16,28–35 ve [domain](../../../../execution/domains/pharmacovigilance/domain-config.md):7–11 revision 23 `ready-for-dev` / `approved` / build-open durumunu dar ACL test kaynağına verilmiş insan kapsam onayıyla sınırlar; `operational_runtime_gate: closed` sürer. Bu belge mevcut formal/dispatch kapılarını geçmiş saymaz.

## Gerçek çağrı haritası

`APP` = [PvgIntakeDraftApplicationService.cs](../../../../services/Diten.PvgService/src/Diten.PvgService.Application/RegPvBase/PvgIntakeDraftApplicationService.cs). Altı helper çağrı noktası, tek ortak `EvaluateAsync` gövdesi vardır. Tablodaki adetler **potansiyel farklı alan envanteridir**; çalışma çağrı sayısı ölçülmedi. Önceki guardrail/validation dönüşü sıfır çağrıya, ilk alan reddi erken çıkışa yol açabilir.

| İşlem / literal Surface | Alan kümesi / üst sınır | Ret ve devam sınırı (APP) |
|---|---|---|
| Create / `create` | C / 27 | 82–92: ret null id/intent; devamda evidence kontrolü, AddAsync, metadata sonuç |
| Update / `update` | C / 27 | 162–172: ret store read öncesi; devamda snapshot/editability/link/evidence/version kontrolleri, ReplaceAsync |
| Triage / `triage` | `TriageOutcome`, `TriageReason` / 2 | 294–309: store read sonrasında ret; devamda workflow/evidence, MarkTriaged/ReplaceAsync |
| Route / `route` | `RouteTargetQueue` / 1 | 390–405: store read sonrasında ret; devamda workflow/evidence, MarkRoutePending/ReplaceAsync |
| GetById / `detail` | C / 27 | 480–504: ret boş Items; devamda store read, summary ve stored Intake |
| GetList / `list` | C / 27 | 529–557: ret boş Items; devamda store list/count, id/status/version summaries |

**C**, APP:13–17’nin [ApprovedFields](../../../../services/Diten.PvgService/src/Diten.PvgService.Domain/RegPvBase/PvgIntakeFieldDefinition.cs):11–44 içinden `Sensitivity != PublicMetadata` filtresiyle kaynakta türettiği sıradır:

`SourceReference`, `ReceivedAtUtc`, `ReporterContactSummary`, `PatientSubjectCode`, `EventOnsetDate`, `AdverseEventNarrative`, `Seriousness`, `IntakePriority`, `TriageOutcome`, `TriageReason`, `RouteTargetQueue`, `EvidenceLinkReferences`, `ProductLines`, `ProductRole`, `GlobalProductId`, `ProductNameAsReported`, `PresentationGskuId`, `LotNumber`, `AwarenessAtUtc`, `CompanyRecipientPersonId`, `EventCountry`, `ReportType`, `ReporterSelectionId`, `ReporterSourceId`, `ReporterNameOrInitials`, `ReporterProfession`, `ReporterCountry`.

Bu kaynak filtresidir; yeni hassasiyet sınıflandırması değildir. 25 create/edit form alanıyla eşitlenmez. APP:18–22 ayrı triage dizisidir; route literal dizisi APP:401’dedir. Alan adı enum’un `ToString()` sonucudur.

## Request, karar ve çıktı sınırı

APP:568–579, `Distinct()` alanları için [IPvgFieldSecurityPolicy](../../../../services/Diten.PvgService/src/Diten.PvgService.Application/RegPvBase/IPvgFieldSecurityPolicy.cs):5–7 çağırır. [PvgFieldSecurityRequest](../../../../services/Diten.PvgService/src/Diten.PvgService.Application/RegPvBase/PvgFieldSecurityRequest.cs):5–12, Operation/Surface/FieldName/TenantId/ActorId/RawFieldValue/FreeText taşır. **Altı yüzeyin ortak çağrısında `RawFieldValue=null`, `FreeText=null`**; request veya stored alan değerleri gönderilmez (APP:571).

[PvgPortDecision](../../../../services/Diten.PvgService/src/Diten.PvgService.Application/RegPvBase/PvgPortDecision.cs):5–13 yalnız `IsAllowed`, `IsSatisfied`, `ReasonCode` taşır. İki boolean’dan biri false ise bütün işlem `Blocked(ReasonCode)` döner; hepsi geçerse helper null ile devam eder. Okunan şemada allow/mask/omit/deny aksiyon enum’u, maskelenmiş değer veya alan bazlı çıktı projeksiyonu yoktur. [DenyAll](../../../../services/Diten.PvgService/src/Diten.PvgService.Infrastructure/RegPvBase/DenyAllFieldSecurityPolicy.cs):7–10, `FieldSecurityDenied()` döndürür; güvenli sabit kod `PVG_FIELD_SECURITY_POLICY_UNAVAILABLE`dır. [Host](../../../../services/Diten.PvgService/src/Diten.PvgService.Api/PvgServiceApiHost.cs):115–120 bunu yalnız `UseNonProductionAdapters` koşulunda kaydeder; bu koşul operasyonel adapter değildir.

[API](../../../../services/Diten.PvgService/src/Diten.PvgService.Api/PvgCaseIntakeTriageEndpoints.cs):507–606, tekil sonucu doğrudan stored Intake’den Draft’a eşler; mutation sonucu id/version ve neden kodlarını, list sonucu summaries/counts taşır. ValidationFailure yalnız Field/ReasonCode taşır; API validation nedenlerini seçer. Bu şekiller otomatik no-echo veya uçtan uca güvenlik PASS kanıtı değildir; adapter ReasonCode’unun güvenli sözlüğe bağlı tüketimi de ölçüm ister.

OD-PVG-16’nın **15 ek stored alanı**: `IntakeChannel`, `SourceType`, `SourceReference`, `ReceivedAtUtc`, `ReporterType`, `ReporterContactSummary`, `PatientSubjectCode`, `EventOnsetDate`, `AdverseEventNarrative`, `Seriousness`, `IntakePriority`, `TriageOutcome`, `TriageReason`, `RouteTargetQueue`, `EvidenceLinkReferences`. Bunlar bütün DTO’nun alan sayısı değildir (pack:1785–1791; API:507–568).

## İmza ve ölçüm boşluğu

[OD-PVG-16 kararı](../../../records/decisions/2026-11/pvg-mod0230-g25-karar-01.md):9 ve pack:823–825,2065–2077,2822–2826: whole-read arkasındaki 15 alan istisnası yalnız build/test içindir. Çalışan canlı ekran OD-PVG-14 ve operasyonel DL-9 için alan maskelemesi zorunludur; whole-read ret operasyonel masking teslimi değildir.

Tek öneri — **onay değil**: bu kaynak haritasını MOD-0019/PVG sürüm bağlı imza matrisinin girdisi olarak koru. İmza, her alan/yüzeyin izin-mask-omit-ret davranışı, missing/unavailable-policy, cross-tenant ve UI/API/log/trace/metric/audit/validation/error sızıntı ölçümlerini bağlamalıdır (pack:1355,2886–2889). Adapter/kural/kod/rol/katalog seçimi yapılmadı; QPPV sınıflandırması üretilmedi. Kişi sorusu veya yeni onay talebi oluşturulmadı.

**Kısmi inceleme:** hedefli PVG kaynak okumasıdır; tam Blueprint/ref/runtime incelemesi ve discovery, build/test/E5 yapılmadı. Repo genelinde yokluk, no-echo veya atomicity sonucu çıkarılmaz. [Kaynak pinlerinin planlanan yeni hedefi](../../../records/audits/2026-12/pvg-field-evidence-preparation-29/field-author/SOURCE-PINS.json) S’de mevcut değildir; Root yayın eşlemesine aittir.
