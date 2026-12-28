# MOD-0230 TraceBundle tüketim hazırlığı

**TASLAK / NON-DISPATCH · 2026-12-28 · M103-TRACE.** Gelecek yer `docs/roadmap/plans/pvg-mod0230-operational-contract-preparation-2026-12-24/TRACE-BUNDLE-CONSUMPTION-DRAFT.md`. Ali’nin 21 Aralık kabulü imza/rol/bağımlılık yaklaşımını kabul eder; kaynak sahibi imzası, adapter, E5 veya kod GO üretmez. Kişiler/delegeler TBD kalır; yeni onay sorusu yok. MOD-0230 revision 23 `approved` dar ACL insan kapsamıdır; operational runtime kapalıdır. [KABUL:14,26–38; P230:1–38]

S = `6ff4349ca8d53f790b705c466da31b6621047316` PVG consumer; M = `202dde1d25d780e048ba95cc58358e9917341587` güncel ana dal/provider okumalarıdır. Birleşik koşu veya ExpectedHEAD değildir. Tam kaynak kimlikleri ve okunan aralıklar [kaynak sidecar önerisi](../../../records/audits/2026-12/pvg-trace-retention-preparation-30/trace-author/SOURCE-PINS.json) içindedir; bu sidecar S/M’de bulunmayan **yeni önerilen yayın hedefidir**. Aşağıdaki kaynak bağları mevcut S/M yollarıdır; sürümü sidecar belirler.

## Ölçülen yerel akış ve sınırı

| Aşama | Mevcut kaynak olgusu | Kanıtlamadığı otorite |
|---|---|---|
| API giriş | [API S](../../../../services/Diten.PvgService/src/Diten.PvgService.Api/PvgCaseIntakeTriageEndpoints.cs):27–33,614–694: authorization isteyen uçlarda tenant header GUID’i principal `tenant_id` ile eşleşir; actor `NameIdentifier`/`sub` ve `actor_type` claim’lerinden gelir. İlk header değeri trim edilir. `X-Correlation-Id` zorunlu, en çok 128 karakter ve iç boşluksuzdur. Options actor/correlation istemeyen istisnadır (:149–163). HOST:138–164 JWT doğrulama yapılandırmasıdır. | Header şekli, client değerini güvenilir trace issuer’ı veya stitching kökü yapmaz. Tenant/actor denetimi business correlation/klinik kaynak doğrulaması değildir. |
| Application/port | `PvgCorrelationContext` tek string’dir. APP:62–68,666–711 context/permission kontrolünde tenant, actor ve correlation’ı `PvgPermissionRequest`’e verir. Field/workflow/evidence request türlerinde correlation alanı yoktur; çağrılarda ayrı tenant/actor taşınır (:560–622). | Bütün portlara propagation gerçekleşmiş değildir; izin isteği iş korelasyonu veya yetkili operasyonel adapter değildir. |
| Audit/result | APP:108–123 create store yazımından sonra intent kurar. INTENT:5–12 tenant/actor ID veya correlation değeri içermez; `HasCorrelation` bir bool’dur, builder bunu `true` verir (APP:714–720). API:571–606 intent’i response’a taşımaz; correlation/trace alanı da yoktur. HOST:68–77,110–135 içinde shared correlation middleware/audit kaydı görülmez; non-production seçenekte dört DenyAll vardır. | Intent, durable audit append, fail-closed atomiklik, trace bundle, no-PHI veya E5 değildir. Bu sınırlı host okuması bütün sistem için middleware yokluğu iddiası değildir. |
| Kimlik/referans | Mongo store :26–53 draft kimliğini sunucuda üretir. `SourceReference` create/update girdisidir; draft response’ta da bulunur (API:243–277,319–354,507–568). P230:1359 external reference’ın otorite olmadığını şart koşar. | Draft ID, kaynak issuer/reference, görünen kayıt kodu, evidence issuer ve business correlation birbirinin yerine geçmez. Mevcut ID üretimi TraceBundle standardı kabulü değildir. |

## Provider sınırı ve açık aktarım boşluğu

M COMMON:19–44 middleware’in kendi correlation’ını client değerinden ayırır; PVG’nin bunu tükettiği gösterilmedi. FORWARDER:88–117 correlation’ı audit payload’ına koyar, request’e yalnız internal-key başlığı ekler. SCOPE:31 GUID ister; PVG string’inin bu sınıra kabul edilmiş eşlemesi gösterilmedi. RECORDER:125–147 scope correlation’ı boşsa event ID kullanır. AUDITSERVICE:70–101 ambient request correlation’ını seçer; body `ClientCorrelation` metadata’sını kaldırır ve yalnız context değerini alır. Bu kaynak farkları eşit correlation/iz zinciri kanıtı değildir.

[DL-2 tarihsel kabul-01 M](../../../records/audits/2026-12/mod-0021-fu03-dl2/kabul-01/KABUL.md):62–65 gönderici ve Platform correlation farkını bilinen boşluk kaydeder; kaydı `Metadata.eventId` ile bağlamak business trace-stitching kabulü değildir. Yeni kabul-02:24–31 önceki açık kalemleri korur. Bunlar tarihsel kabul kayıtlarıdır; bu hazırlıkta yeniden koşulmadı. Korelasyon takibi ayrı FU/kullanıcı kararında kalır; burada çözüm, yeni ID, format, adapter veya protokol üretilmez.

## İmza ve eksik negatif kanıt eşlemesi

| Beklenen imza | Kalan tüketim kanıtı; bugün eksik |
|---|---|
| EA/platform trace authority — `PVG-MOD0230-TraceBundle-v1`; kişi/delege TBD | Canonical/external ID ve trusted issuer sınırı; duplicate/mismatch/non-authority; eksik/geçersiz correlation; tenant/actor bağının intake→audit/workflow/evidence/error/outbox boyunca korunması ve izlenemeyen mutation’ın reddi. |
| MOD-0041/Ops — `PVG-MOD0230-ObservabilityErrorModel-v1`; kişi/delege TBD | Regulated güvenli zarf, no-PHI/PII/free-text, redaction, güvenli metric labels ve telemetry outage/izinli degraded-path kanıtı. OD-PVG-3 status kararı yeniden açılmaz. |
| MOD-0021 audit-owner incelemesi + PVG sözleşme yazarı | EventId/CorrelationId/client correlation/business correlation ayrımı ve FU03 takip bağı; durable/outbox, outage, deny/failure ve tekil read kanıtı. FU03 kod değerli önce/sonra ayrı FU’su aynen korunur. |

Bu tablo P230:1359–1360,2751–2758 ve HIST:24’ün hazırlık eşlemesidir; yeni normatif sözleşme değildir. MOD-0040 canonical ID/correlation anlamı, MOD-0040-FU02 Record Code Service ownership’iyle birleştirilmez; Beste’nin FU02 sahipliği bütün TRACE-BUNDLE imzası değildir.

**Sonraki tek kapsam:** mevcut owner imza paketini bu boşluklarla incelemeye hazırlamak. DL-5 ancak FU03 DL-3…DL-6 kapanışlarının kaynakla doğrulanması, AuditEvent imzası, DL-10 ve Ali’nin gerekli izniyle kendi normal kapılarından ilerler. DenyAll ve mobil/canlı NO-GO korunur. Kısmi inceleme: canlı Blueprint/discovery, tüm refler/Platform, runtime, build/test ve leak/propagation ölçümü yapılmadı. Full-file hash semantik denetim değildir. Root #568 durumunu ayrı ölçtü; yayın/push/PR/merge yetkisi bu hazırlıktan doğmaz.

Kaynak anahtarları: [KABUL M](../../../records/decisions/2026-12/pvg-owner-decisions-approval-2026-12-21.md); [P230 M](../../../../execution/domains/pharmacovigilance/module-packs/MOD-0230-case-intake-triage.md); [APP S](../../../../services/Diten.PvgService/src/Diten.PvgService.Application/RegPvBase/PvgIntakeDraftApplicationService.cs); [HOST S](../../../../services/Diten.PvgService/src/Diten.PvgService.Api/PvgServiceApiHost.cs); [INTENT S](../../../../services/Diten.PvgService/src/Diten.PvgService.Application/RegPvBase/PvgAuditIntent.cs); [HIST M](../pvg-owner-decisions-2026-12-21/M1-03-OPERATIONAL-APPROVALS.md). Diğer anahtarların tam yolları sidecar’dadır.
