---
id: MOD-0290-FU09
name: Workflow Gateway Client Consumer Compatibility Tests
parent: MOD-0290
parent_name: Product / Item / SKU Master
domain: master-data-management
service: Diten.MdmService
shell: none
golden_reference: none
entity_base: EntityBase
status: ready-for-dev
runtime_code_allowed: false
runtime_code_scope: "Üretim kodu yok. Onaydan sonra yalnız services/Diten.MdmService/tests/** altında test kodu (§5) ve sahip kaydı (§0.4). Kırmızı test üretim düzeltmesine izin vermez: işçi durur, sahibe sorar."
owner: mdm-domain-owner
branch: feature/mdm/mod-0290-fu09-workflow-gateway-client-consumer-compatibility-tests
started: 2026-12-17
target: TBD
form_field_count: 0
risk: "LOW — yalnız test kodu; üretim kodu, şema, izin, kiracı, gateway, korunan yol ve entegrasyon değişmez; Platform'a dokunulmaz. Not: ilk onay olduğu için `scripts/pack_approval.py` riski HIGH hesaplar (CT-APR-01) — onay satırı bu yüzden HIGH olur (AK-9)."
data_classification: "Kişisel veri yok. Test gövdeleri sentetik kimlik ve metin taşır."
audit_class: "Yazma komutu yok (yalnız test). AUD-001 tablosu satırsız (§15)."
dependencies:
  - MOD-0290 (ebeveyn; rakip ürün önerisi onayı bu modülde, `CompetitorProductService.cs:482-514`)
  - MOD-0023 §17 S17 (üretici; DL-1 ve DL-2 main'de — §0.2 G-12; sözleşme borcu AC-W3, AC-W17, AC-W18 uzantısı, D32/5)
---

# MOD-0290-FU09 — Workflow Gateway Client Consumer Compatibility Tests

> MDM'nin MOD-0023 istemcisi `GatewayWorkflowClient` için tüketici uyum testi: S17'nin yeni alanlarını taşıyan gövdeler ve yeni 409 / 403 cevapları, gerçek Platform DTO'larından serileştirilerek istemciye verilir; istemcinin eşlemesi ve onay çekirdeğinin cevabı ölçülür. **Yalnız test.** Üretim kodu değişmez. Onay satırı ve prompt kapısı olmadan kod yazılmaz.
>
> **Künye notları:** `target`, onaylayan ve ikinci kişi **TBD** (AK-7). `owner` rol adıdır; paketi `module-pack-author` yazdı. `branch` kod dalı önerisidir; paket belgesi `chore/ct/mdm-ct-02` dalında tutulur. `golden_reference: none` gerekçesi §10 ve AK-1.
>
> **DCP-002 kimlik kapısı — PASS (2026-12-17, HEAD `de83a9a2d`):**
> `python3 .antigravity/scripts/verify_module_id.py . --check-id MOD-0290-FU09 --name "Workflow Gateway Client Consumer Compatibility Tests" --parent MOD-0290`
> → `OK  MOD-0290-FU09: proven against Blueprint/registry.` (çıkış 0). `git log --all -S "MOD-0290-FU09"`: boş (CT · Destek ölçümü, aynı gün). Kayıt defteri satırı bu paketle birlikte yazıldı.
>
> **Keşif:** ayrı `--discover` koşusu yok (kısmi inceleme). Gerekçe: iş yeni yetenek değil, MOD-0023 paketinin MDM'ye yüklediği adlı bir test borcudur (D32/5: "no exception. The MDM domain owner writes a consumer test for `Diten.MdmService` `GatewayWorkflowClient`"). Mükerrer arama: `GatewayWorkflowClient` MDM testlerinde 0 eşleşme (§0.2 G-10).
>
> Otorite sırası: **Blueprint Excel** > Module Pack > [Domain Config](../domain-config.md) > `AGENTS.md` > `.antigravity/rules/`.

## 0. Kararlar

### 0.1 Sahip kararları

| # | Tarih | Karar |
|---|---|---|
| S-1 | 2026-12-17 — kayıt [`ct-owner-decisions-2026-12-17-01.md`](../../../../docs/records/decisions/2026-12/ct-owner-decisions-2026-12-17-01.md) satır 15 (karar veren: Ali — MDM ve MOD-0023 sahibi) | "WF-S17 için MDM tüketici testi (AC-W3, AC-W17)" — "Küçük iş olarak açılır"; sonraki adım "Paket/prompt hazırlığı" |
| S-2 | 2026-12-17 — CT · Destek teknik kararı (aktarılmış) | Araç MOD-0290-FU09 |
| S-3 | 2026-10 — [`treasury-intake-owner-decisions-02.md`](../../../../docs/records/decisions/2026-10/treasury-intake-owner-decisions-02.md):325 (D32/5) | "MDM sahibi test yazsın" — istisna yok; AC-W3 ve AC-W17 MDM testi olmadan geçmez |

### 0.2 Bugünkü durum (kod okuması, HEAD `de83a9a2d`; derlenmedi, koşulmadı)

| # | Gerçek | Yol:satır |
|---|---|---|
| G-1 | Kaynak borç AC-W3: var olan JSON alanları aynı, yeni alanlar eklemeli; her tüketicinin kendi testi yeni alanlı gövdeye karşı geçmeli. MDM satırı: `GatewayWorkflowClient.cs:110, 237` — "**none found** (no test references it) — owner follow-up". Platform derlemesi tek başına kanıt değildir | `execution/domains/platform-shared-services/module-packs/MOD-0023-workflow-config-approval-templates.md:578-590` (MDM satırı `:585`, derleme `:590`) |
| G-2 | Kaynak borç AC-W17: her tüketici yeni 409 cevaplarına ve `idempotentReplay` bayrağına karşı ya kendi geçen testiyle ya da "bu durumu hiç göndermez" diyen, kod satırlı sahip kaydıyla bağlanır | aynı paket `:763-765`; D32/4 `:726-728`, D32/5 `:729-730` |
| G-3 | AC-W18 uzantısı: başka aktörün aynı iptal anahtarıyla tekrarı artık 403 `WORKFLOW_ACTOR_DENIED` (önce 200). MDM dahil her iptal çağıranının sahibi, kendi kanıtıyla (adlı test ya da "test edilmedi") çağıranının bu durumu gönderip gönderemeyeceğini ve ne yaptığını kaydeder | aynı paket `:1328-1333` |
| G-4 | Denetim kayıtları: AC-W3 "Kısmi … tüketici kanıtı sahiplerde (MDM dahil, D32/5)"; AC-W17 "Kısmi … servis dışı tüketici ve sahip kaydı bekliyor (MDM dahil, D32/5)"; tüketici tablosu MDM satırları 10a (start, S409), 10b (withdraw, CW), 10c (decision, T403 / T409 / TW) | `docs/records/audits/2026-10/mod0023-s17-inspection-01/DL1-DOGRULAMA-01.md:37`, `DL2-DOGRULAMA-01.md:37`, `DL2-TUKETICI-TABLOSU-01.md:48-50` (gösterge `:25`) |
| G-5 | Etkilenen tek MDM sınıfı `GatewayWorkflowClient` (`IMdmWorkflowClient`, DI `DependencyInjection.cs:176-177`). Üretimdeki tek kullanıcısı rakip ürün önerisi onayı: gönder `:495`, geri çek `:504`, karar `:512`, okuma `:363` (geçmiş) ve `:670` (uzlaştırma) | `services/Diten.MdmService/src/Diten.MdmService.Infrastructure/Workflow/GatewayWorkflowClient.cs`; `services/Diten.MdmService/src/Diten.MdmService.Application/Features/CompetitorProducts/CompetitorProductService.cs:482-514` |
| G-6 | DL-1 yeni alanları istemcide okunmaz: `by-objects` yalnız `objectId`, `instances[].workflowInstanceId/status/outcome/completedAt` okur (`:119-136`); `history` yalnız eski dokuz alanı okur (`:244-256`). İstemci `includeDeleted` göndermez (`:110-111`). Üretici alanları: `WorkflowInstanceStatusDto.IdempotencyKey/IsDeleted`, `WorkflowInstanceHistoryEntryDto.SignatureId/ApprovalTaskId/IdempotencyKey/IsDeleted` | MDM `GatewayWorkflowClient.cs`; Platform `services/Diten.Platform/src/Diten.Platform.Application/Features/Workflow/WorkflowModels.cs:214-215, 476-481` |
| G-7 | Start: 2xx + `data.workflowInstanceId` → `Ok` (`:86-92`); yalnız `workflowInstanceId` okunur, `idempotentReplay` okunmaz (`:88-89`). DL-2 start 409 `WORKFLOW_INSTANCE_START_CONFLICT` hiçbir özel kola düşmez → `_ => Rejected` (`:102`) → çekirdek 400 `workflow_request_rejected` (`WorkflowApprovalCore.cs:109-110`) | MDM istemci; üretici `StartWorkflowInstanceHandler.cs:759-760`, `WorkflowModels.cs:41`, `:322-324` (`IdempotentReplay`) |
| G-8 | Karar: 401/403 → `Forbidden` (`:227`), 409 → `_ => Rejected` (`:230`). Çekirdek: `Forbidden` → 403 `approval_forbidden` Platform metniyle (`WorkflowApprovalCore.cs:397-398`), `Rejected` → 400 `workflow_request_rejected` (`:401-403`). Üretici: 403 `WORKFLOW_ACTOR_DENIED` (`WorkflowTaskTransitionSupport.cs:1041-1046`), 409 `WORKFLOW_TRANSITION_IDEMPOTENCY_CONFLICT` (`:1096-1100`), geç ikiz 200 `isIdempotent = true` (`WorkflowModels.cs:509`) | MDM istemci `:214-233` |
| G-9 | İptal: 401/403 → `Forbidden` (`:181`), diğer 4xx → `Rejected` (`:184`). Çekirdek: `Forbidden` → 403 `approval_forbidden` (`WorkflowApprovalCore.cs:308-309`), diğerleri → 409 `withdraw_not_possible` (`:312-314`). Geri çekmeyi yalnız turu gönderen yapar (`:281-286`); aktör jetonun `sub`'ı (`MdmActorContext.cs:21`) | MDM istemci `:171-186` |
| G-10 | **Test yok:** `GatewayWorkflowClient` için HTTP gövde / durum eşleme testi yok (`grep GatewayWorkflowClient services/Diten.MdmService/tests` → 0). `WorkflowApprovalCoreTests` sahte istemci kullanır (`WorkflowApprovalTestDoubles.cs:84`); start tablosunda `Rejected` satırı yok (`WorkflowApprovalCoreTests.cs:107-111`: yalnız Unavailable, TemplateMissing, Forbidden); sahte iptal ve karar her zaman `Ok` döner (`WorkflowApprovalTestDoubles.cs:117, 127`) | `services/Diten.MdmService/tests/Diten.MdmService.Application.Tests/Approvals/` |
| G-11 | Test projesi Platform'u `PlatformProducer` takma adıyla zaten bağlar; Infrastructure ve Api'yi de bağlar | `services/Diten.MdmService/tests/Diten.MdmService.Application.Tests/Diten.MdmService.Application.Tests.csproj:23-26`; takma ad kullanım örneği `ModuleRegistration/ProductMasterReadKeyPlatformPathTests.cs:1` |
| G-12 | S17 DL-2 main'de: #340 birleştirmesi `bbd232fde` (2026-11-02) ve DL-2 commit'i `07caa63c1` `origin/main`'in atası (`git merge-base --is-ancestor` → doğru, 2026-12-17) | git |
| G-13 | Platform zarfı `Response<T>`: `data`, `statusCode`, `isSuccessful`, `errors`, `reason_code`, `correlation_id`; Platform API JSON ayarı çerçeve varsayılanı (`AddControllers()`, ek seçenek yok → `JsonSerializerDefaults.Web`); MDM istemci `data`, `reason_code`/`reasonCode`, `errors[]` okur (`GatewayWorkflowClient.cs:280-294`) | `services/Diten.Platform/src/Diten.Platform.Application/Common/Response.cs:5-16, 34-62`; `services/Diten.Platform/src/Diten.Platform.API/Program.cs:187` |

### 0.3 Kararlar (kule önerisi, tek öneri)

- **K-1 Yalnız test.** Bu paket MDM'nin bugünkü davranışını **sabitler**, değiştirmez. Beklenen değerler §0.2'deki bugünkü eşlemedir. Bir test bugünkü üretim koduna karşı kırmızıysa işçi durur, üretimi düzeltmez, bulguyu test adıyla yazar ve sahibe sorar (XMC-001 / sahip kararı). Gerekebilecek üretim değişiklikleri §2'de adıyla kapsam dışıdır.
- **K-2 Gövdeler üreticinin tipinden.** Her cevap gövdesi `PlatformProducer::Diten.Platform.Application.Common.Response<T>`'nin `Success` / `Fail` fabrikalarıyla, `T` gerçek Platform DTO'su (`WorkflowObjectInstancesDto`, `WorkflowInstanceStatusDto`, `WorkflowInstanceHistoryEntryDto`, `StartWorkflowInstanceResponse`, `WorkflowTaskTransitionResponse`) ve reason code `WorkflowReasonCodes` sabitleri olarak kurulur; `JsonSerializer.Serialize(..., new JsonSerializerOptions(JsonSerializerDefaults.Web))` ile (G-13). El yazısı JSON gövde yok — Platform bir alanı yeniden adlandırırsa test derlemede ya da çalışmada kırmızı olur.
- **K-3 İki katman.** (a) İstemci katmanı: gerçek `GatewayWorkflowClient`, sahte `HttpMessageHandler` — gövde → `WorkflowCallOutcome` / okunan değerler. (b) Çekirdek katmanı: `WorkflowApprovalFlow`, ayarlanabilir sahte istemci — `WorkflowCallOutcome` → kullanıcıya dönen durum + kod + kayıt durumu. İkisi birlikte Platform cevabından MDM kullanıcı cevabına zinciri kapatır; canlı çağrı yok (AK-2).
- **K-4 Sahip kaydı.** AC-W17 / AC-W18 uzantısı "sahip kaydı" ister; işçi taslağı yazar, sahip imzalar (§0.4, AK-3).
- **K-5 S17 denetim satırı 11.** `mod0023-s17-architecture-audit-01.md:127` "DL-2'nin main'e girişi — Henüz hiçbir uzak dalda değil" artık eskidir (G-12). Kayıt değiştirilmez (kayıtlar değişmez); ayrı bir düzeltme notuyla düzeltilir (AK-4). Bu paketin işi değildir; işçi o kayda dokunmaz.

### 0.4 Sahip kaydı — içerik sözleşmesi

**Yol:** `docs/records/decisions/2026-12/mdm-fu09-wf-s17-consumer-owner-record-01.md`. **Yazan:** işçi (taslak). **İmzalayan:** MDM sahibi (Ali). İmzasız kayıt AC-7'yi geçirmez.

Kayıt en az şunları taşır:

1. Başlık, tarih, karar veren, taban commit (testlerin koştuğu 40 haneli commit) ve kaynak bağlantıları (G-1…G-4).
2. Satır tablosu — sütunlar: `satır` · `çağrı (kod satırı)` · `yeni cevap` · `MDM bu durumu gönderebilir mi (kod satırıyla)` · `MDM ne yapar (durum + kod)` · `kanıt (adlı test ya da "test edilmedi")`. Beklenen içerik (işçi koşudan sonra kod satırlarını yeniden ölçer):

| satır | çağrı | yeni cevap | gönderebilir mi | MDM ne yapar | kanıt |
|---|---|---|---|---|---|
| 10a | start `GatewayWorkflowClient.cs:53-105`; `WorkflowApprovalCore.cs:231-270` | S409: 409 `WORKFLOW_INSTANCE_START_CONFLICT` | **Yalnız eğer** ilk start Platform'da yazıldı, kayıt yazımı iki CAS denemesinde kayboldu (`:252-269`) ve aynı tur numarasını (`:240`, anahtar `:46`) **başka bir kişi** gönderdi; olgular tür başına sabittir, yalnız başlatan farklı olabilir | 400 `workflow_request_rejected`, Platform iletisiyle; kayıt değişmez | `GatewayWorkflowClientConsumerTests.Start_409_start_conflict_maps_to_rejected_with_the_platform_message`; `WorkflowApprovalCoreTests.A_refused_start_changes_nothing` (Rejected satırı) |
| 10a′ | aynı | `idempotentReplay` | Aynı kişinin tekrarı 200 `idempotentReplay = true` alır; MDM bayrağı okumaz | `Ok`, aynı örnek kimliği turla kaydedilir | `GatewayWorkflowClientConsumerTests.Start_200_maps_to_ok_with_the_instance_id_whatever_idempotent_replay_says` |
| 10b | iptal `GatewayWorkflowClient.cs:171-186`; `WorkflowApprovalCore.cs:273-320` | CW: başka aktörün tekrarı 403 `WORKFLOW_ACTOR_DENIED` | **Hayır** (beklenen): yalnız turu gönderen geri çeker (`:281-286`, aktör jetonun `sub`'ı `MdmActorContext.cs:21`); anahtar `{startKey}:withdraw` (`:303`), gövde sabit (`comment = null`, istemci `:175`) | 403 `approval_forbidden`; tur açık, kayıt incelemede kalır | `GatewayWorkflowClientConsumerTests.Cancel_403_actor_denied_maps_to_forbidden`; `WorkflowApprovalCoreTests.A_refused_withdraw_keeps_the_round_open` |
| 10c | karar `GatewayWorkflowClient.cs:214-233`; `WorkflowApprovalCore.cs:327-438` | T403 (önceden de 403), T409: 409 `WORKFLOW_TRANSITION_IDEMPOTENCY_CONFLICT`, TW: geç ikiz 200 | T409 **yalnız eğer** aynı karar için iki eşzamanlı istek farklı yorumla gelir (anahtar `:392` yorum ve aktör içermez); TW: aynı kararın geç tekrarı | T409 → 400 `workflow_request_rejected`, karar kaydedilmez; T403 → 403 `approval_forbidden` Platform metniyle; TW → `Ok` | `GatewayWorkflowClientConsumerTests.Decision_*`; `WorkflowApprovalCoreTests.A_decision_refused_by_the_workflow_records_nothing` |
| W3 | `by-objects` `:107-140`, `history` `:235-257` | DL-1 yeni alanlar | Yeni alanlar okunmaz; MDM `includeDeleted` göndermez (`:110-111`), bu yüzden MDM'nin aldığı satırlarda `isDeleted` hep `false` | Eski alanlar aynı okunur | `GatewayWorkflowClientConsumerTests.By_objects_*`, `.History_*` |

3. Sonuç cümlesi: AC-W3 ve AC-W17 (AC-W18 uzantısı dahil) MDM satırının kanıtı bu testlerdir; kırmızı ya da "test edilmedi" kalan satır varsa adıyla yazılır.
4. İmza satırı: sahip adı, tarih, "okudum, kabul" ya da itiraz.

## 1. Module Summary

MOD-0023 S17, iş akışı cevaplarına yeni alanlar (DL-1) ve yeni 409 / 403 cevapları ile `idempotentReplay` bayrağı (DL-2) ekledi. MDM bu cevapları rakip ürün önerisi onayında `GatewayWorkflowClient` üzerinden okur. S17'nin kapanışı her tüketicinin kendi kanıtını ister; MDM'nin kanıtı yoktur (G-1, G-4, G-10). Bu paket o kanıtı test olarak yazar ve sahip kaydını hazırlar. Hedef kullanıcı yok (ekran yok); yararlanan MOD-0023 kapanışı (TRM-15) ve MDM sahibidir.

## 2. Ownership and Boundaries

**Kapsamda:** `GatewayWorkflowClient` için yeni tüketici test dosyası; `FakeWorkflowClient`'in iptal ve karar sonucunu ayarlanabilir yapması; `WorkflowApprovalCoreTests`'e `Rejected` start satırı, iptal 403 / 409 ve karar 409 / 403 satırları; sahip kaydı taslağı; koşu kanıtı.

**Kapsam dışı:**
- MDM üretim kodu — hiçbir satır (K-1). Gerekebilecek değişiklikler adıyla, ayrı paket ve sahip kararı ister:
  - P-1: start 409 için ayrı MDM kodu (ör. 409 "tur çakışması") — bugün 400 `workflow_request_rejected`.
  - P-2: karar 409 (T409) için 400 yerine 409 — bugün 400 `workflow_request_rejected`.
  - P-3: `idempotentReplay`'in okunması ya da günlüğe yazılması.
  - P-4: `by-objects` cevabında `isDeleted` süzgeci ya da `includeDeleted` kullanımı.
  - P-5: Platform'un İngilizce hata iletisinin kullanıcıya iletilmesi (`WorkflowApprovalCore.cs:110, 398, 403`) — yerelleştirme konusu.
- Platform (üretici) — hiçbir dosya; üretici tarafı S17 kayıtlarında kabul edildi.
- Diğer tüketiciler (Inventory, CRM, Diten.Web, Treasury, Tasks, Timesheet) — kendi sahipleri.
- `tasks` ve `tasks/mine` okumaları — S17 bunları değiştirmedi; kaynak borçta yok.
- Güvenilir (servis) start yolu ve `WORKFLOW_START_IDEMPOTENCY_CONFLICT` / `WORKFLOW_START_RECOVERY_CONFLICT` — yalnız `WorkflowInstanceStartCoordinator` (güvenilir yol) üretir; MDM kullanıcı yolunu çağırır.
- S17 denetim satırı 11 düzeltmesi (K-5, AK-4).
- Canlı Gateway + Platform turu (AK-2).

## 3. Owned Objects

| Tür | Ad | |
|---|---|---|
| Test sınıfı | `GatewayWorkflowClientConsumerTests` (Application.Tests/Approvals) | yeni |
| Test çifti | `FakeWorkflowClient.CancelOutcome`, `.DecisionOutcome`, `.DecisionDetail` (varsayılan `Ok` / `null` — mevcut testler değişmeden geçer) | değişen |
| Test satırları | `WorkflowApprovalCoreTests`: `A_refused_start_changes_nothing` + `Rejected` satırı; yeni `A_refused_withdraw_keeps_the_round_open`, `A_decision_refused_by_the_workflow_records_nothing` | değişen |
| Kayıt | `docs/records/decisions/2026-12/mdm-fu09-wf-s17-consumer-owner-record-01.md` | yeni (imzadan sonra) |
| Komut / sorgu / varlık / uç / izin / ekran | — | — |

RCS-001: kayıt kodu yok.

## 4. Entity Fields

Yeni varlık, alan, koleksiyon ya da dizin yok; kalıcı veri yazılmaz. Testler Mongo kullanmaz. `entity_base: EntityBase` servis varsayılanıdır.

## 5. Repo Scope

Yeni:
- `services/Diten.MdmService/tests/Diten.MdmService.Application.Tests/Approvals/GatewayWorkflowClientConsumerTests.cs`
- `docs/records/decisions/2026-12/mdm-fu09-wf-s17-consumer-owner-record-01.md` (sahip imzaladıktan sonra, tek commit — AK-3)
- Koşu kanıtı: `docs/records/audits/2026-12/mdm-fu09-dl1/` altında koşu kaydı (TRX özeti, sabotaj tablosu sonucu); yer `docs-organization` kuralına göre prompt'ta kesinleşir.

Değişen (yalnız test):
- `services/Diten.MdmService/tests/Diten.MdmService.Application.Tests/Approvals/WorkflowApprovalTestDoubles.cs` — yalnız `FakeWorkflowClient` (`:84-136`)
- `services/Diten.MdmService/tests/Diten.MdmService.Application.Tests/Approvals/WorkflowApprovalCoreTests.cs` — yalnız eklenen `InlineData` ve testler; mevcut doğrulamalar değişmez

`.csproj` değişmez: Platform başvurusu `PlatformProducer` takma adıyla zaten var (G-11). Değişiklik gerekirse işçi durur ve sorar.

## 6. Protected Paths

`services/Diten.MdmService/src/**` (bütün MDM üretim kodu — sabotajlar geçicidir, commit'lenmez, §18) · `services/Diten.MdmService/tests/**/*.csproj` · `services/Diten.Platform/**` (bütün Platform dosyaları) · diğer servisler `services/**` · `gateway/**` (`ocelot.json` yalnız integration-agent) · `frontend/**` · `.antigravity/**` · `execution/domains/platform-shared-services/module-packs/MOD-0023-*.md` · `docs/records/audits/2026-10/mod0023-s17-inspection-01/**` ve `docs/records/audits/2026-11/mod0023-s17-architecture-audit-01.md` (değişmez kayıtlar) · `execution/approvals/**`.

## 7. Dependencies

| # | Bağımlılık | Sahip | Durum |
|---|---|---|---|
| D-1 | MOD-0023 S17 DL-1 ve DL-2 main'de | MOD-0023 sahibi | Var (G-12) |
| D-2 | Test projesinin Platform başvurusu (`PlatformProducer`) | MDM | Var (G-11) |
| D-3 | Sahip imzası (§0.4) | MDM sahibi | AC-7 önkoşulu |
| D-4 | Denetim altyapısı | — | Gerekmez: yazma komutu yok (§15) |

## 8. Runtime Constraints

Çalışma zamanı değişmez. Testler süreç içidir: ağ, Gateway (5000), MDM (5059), Platform (5057), Mongo ya da RabbitMQ gerekmez. Sahte `HttpMessageHandler` istek yolunu, yöntemini ve gövdesini kaydeder; `HttpClient.BaseAddress` testte verilir. `IConfiguration` boş, `IHttpContextAccessor` `HttpContextAccessor` (bağlam null — başlık iletimi bu paketin konusu değil), `ILogger` `NullLogger`.

## 9. Layout & Shell Contract

`shell: none` — ekran ve Razor görünümü yok; `Layout` satırı yazılmaz (`module-pack-standard.md` §2: `none` → backend-only). Kabul: AC-8 (`.cshtml` değişikliği yok).

## 10. Backend File Convention

Golden Reference (`GoldenReferenceSlim` / `GoldenReferenceCompact`) klasör düzeni uygulanmaz: yeni Command, Query, Handler, Validator ya da `{Module}Models.cs` yok; paket DataTable ya da form taşımaz (`form_field_count: 0`), bu yüzden `golden_reference: none` (standart §2; AK-1). Test dosyası mevcut onay testlerinin yanında durur:

```text
services/Diten.MdmService/tests/Diten.MdmService.Application.Tests/Approvals/
├── GatewayWorkflowClientConsumerTests.cs   (yeni; extern alias PlatformProducer)
├── WorkflowApprovalCoreTests.cs            (satır eklenir)
├── WorkflowApprovalInfrastructureTests.cs  (değişmez)
└── WorkflowApprovalTestDoubles.cs          (FakeWorkflowClient genişler)
```

Test adları mevcut biçimdedir (İngilizce, alt çizgili cümle; `WorkflowApprovalCoreTests.cs:81, 111`).

## 11. Frontend File Contract

Yok. Görünüm, JS, resx yok; `verify_datatable_page.py` uygulanmaz.

## 12. Validation Rules

Paket kullanıcı girdisi almaz; doğrulama kuralı yok. Testlerin kurduğu gövdeler için kurallar:

| Gövde | Kural | Kaynak |
|---|---|---|
| `by-objects` | `Response<IReadOnlyList<WorkflowObjectInstancesDto>>.Success`; en az bir örnekte `IdempotencyKey` dolu ve `IsDeleted = false`, bir örnekte `IdempotencyKey = null`; `Outcome` ve `CompletedAt` dolu bir satır | K-2, G-6 |
| `history` | `Response<IReadOnlyList<WorkflowInstanceHistoryEntryDto>>.Success`; bir satırda `ApprovalTaskId`, `IdempotencyKey`, `SignatureId` dolu, bir satırda `null`; `FromStepCode` boş, `ToStepCode` dolu bir satır (`??` dalı) | K-2, G-6 |
| start 200 | `Response<StartWorkflowInstanceResponse>.Success`, `IdempotentReplay` `true` ve `false` | G-7 |
| start 409 | `Response<StartWorkflowInstanceResponse>.Fail(ileti, 409, WorkflowReasonCodes.WorkflowInstanceStartConflict)` | G-7 |
| karar 409 / 403 / 200 | `Response<WorkflowTaskTransitionResponse>.Fail(ileti, 409, WorkflowTransitionIdempotencyConflict)` · `.Fail(ileti, 403, WorkflowActorDenied)` · `.Success(…, IsIdempotent = true)` | G-8 |
| iptal 403 / 409 | `Response<WorkflowTaskTransitionResponse>.Fail(ileti, 403, WorkflowActorDenied)` · `.Fail(ileti, 409, WorkflowTransitionIdempotencyConflict)` | G-9 |
| Yokluk denetimi | Serileştirilmiş gövde metni yeni alan adlarını içerir (`idempotencyKey`, `isDeleted`, `approvalTaskId`, `idempotentReplay`) — test, yeni alanlar gerçekten gövdedeyken geçer | K-2 |

## 13. Failure Path to Verify

- **Mükerrer (aynı anahtar, farklı başlatan)** — start 409 `WORKFLOW_INSTANCE_START_CONFLICT`
  - Beklenen: istemci `Rejected` + Platform iletisi; çekirdek 400 `workflow_request_rejected`; kayıt değişmez (`Replaces = 0`, durum taslak). AC-3.
- **Eksik (2xx, örnek kimliği yok)** — bugünkü davranış `Unavailable` (`GatewayWorkflowClient.cs:101`); bu paket değiştirmez, AC-4 ters yönü (alan adı değişince) sabotaj S4 ile ölçer.
- **Yetkisiz aktör** — iptal 403 `WORKFLOW_ACTOR_DENIED`; karar 403 `WORKFLOW_ACTOR_DENIED`
  - Beklenen: istemci `Forbidden`; çekirdek 403 `approval_forbidden`; iptalde tur açık ve kayıt incelemede kalır; kararda karar kaydedilmez. AC-5, AC-6.
- **Eşzamanlılık** — karar 409 `WORKFLOW_TRANSITION_IDEMPOTENCY_CONFLICT`; iptal 409
  - Beklenen: karar → istemci `Rejected`, çekirdek 400 `workflow_request_rejected`, karar kaydedilmez; iptal → istemci `Rejected`, çekirdek 409 `withdraw_not_possible`, tur açık. AC-5, AC-6.
- **Geç ikiz** — karar 200 `isIdempotent = true` → `Ok`. AC-5.

## 14. Authorization Convention

Yeni izin anahtarı, ilke ya da aktör türü yok; testler yetkilendirmeye dokunmaz. Üretimde MDM çağrıyı kullanıcının jetonuyla yapar (`GatewayWorkflowClient.cs:304-321`); Platform izinleri (`WorkflowPermissions.InstancesStart`, `.InstancesView`, `.TasksCancel`; `WorkflowDefinitionsController.cs:87-133, 278-279`) değişmez. PKS-001: yeni anahtar yok.

## 15. Audited Events

Paketin yazma komutu **yok** (yalnız test). AUD-001 tablosu satırsızdır.

| Komut | Olay | Nesne | Yol | Önce / sonra | İstisna |
|---|---|---|---|---|---|
| — (yazma komutu yok) | — | — | — | — | — |

## 16. Gateway / API Routing Decision

Karar: Gateway değişikliği **gereksiz**. Testler ağa çıkmaz; MDM → Gateway (5000) → Platform yolu değişmez. `ocelot.json` korumalı; integration-agent görevi yok.

## 17. Acceptance Criteria

Kaynak eşlemesi her maddenin sonunda köşeli parantezdedir; gövdeler §12 ve K-2'ye göre kurulur.

- [ ] AC-1 (zorunlu) — DL-1: `GatewayWorkflowClient.GetInstancesByObjectsAsync`, gerçek Platform `WorkflowObjectInstancesDto` / `WorkflowInstanceStatusDto` gövdesini (yeni `idempotencyKey` ve `isDeleted` alanları gövde metninde var) okuyunca her nesne için aynı `workflowInstanceId`, `status`, `outcome`, `completedAt` değerlerini döndürür; giden istek yolunda `includeDeleted` yoktur (`GatewayWorkflowClientConsumerTests.By_objects_body_with_the_new_fields_reads_the_old_fields`, `.By_objects_request_does_not_ask_for_deleted_rows`). [AC-W3, `by-objects`]
- [ ] AC-2 (zorunlu) — DL-1: `GetInstanceHistoryAsync`, gerçek `WorkflowInstanceHistoryEntryDto` gövdesini (yeni `approvalTaskId`, `idempotencyKey`, `signatureId` alanları dolu ve boş satırlarla gövdede) okuyunca her satırda `sequenceNo`, `action`, `actorId`, `actorDisplay`, adım kodu (`fromStepCode ?? toStepCode`), `stepName`, `comment`, `reasonCode`, `occurredAt` değerlerini DTO ile aynı döndürür (`GatewayWorkflowClientConsumerTests.History_body_with_the_new_fields_reads_the_old_fields`). [AC-W3, `history`]
- [ ] AC-3 (zorunlu) — DL-1: start cevabı 409 `WORKFLOW_INSTANCE_START_CONFLICT` istemcide `WorkflowCallOutcome.Rejected`, örnek kimliği `null` ve `Detail` Platform iletisini taşır (`Start_409_start_conflict_maps_to_rejected_with_the_platform_message`); çekirdekte `Rejected` start 400 `workflow_request_rejected` döner, kayıt yazılmaz (`Replaces = 0`) ve taslakta kalır (`WorkflowApprovalCoreTests.A_refused_start_changes_nothing`, yeni `Rejected` satırı). [AC-W17, S409, satır 10a]
- [ ] AC-4 (zorunlu) — DL-1: start 200 cevabı `idempotentReplay` `true` da `false` da olsa istemcide `Ok` ve gövdedeki `workflowInstanceId` ile aynı kimliği döndürür; bayrak okunmaz ve sonucu değiştirmez (`Start_200_maps_to_ok_with_the_instance_id_whatever_idempotent_replay_says`, iki satır). [AC-W17, `idempotentReplay`]
- [ ] AC-5 (zorunlu) — DL-1: karar cevabı 409 `WORKFLOW_TRANSITION_IDEMPOTENCY_CONFLICT` istemcide `Rejected`, 403 `WORKFLOW_ACTOR_DENIED` `Forbidden` ve `Detail` Platform iletisi, geç ikiz 200 (`isIdempotent = true`) `Ok` olur (`Decision_409_idempotency_conflict_maps_to_rejected`, `Decision_403_actor_denied_maps_to_forbidden_with_the_platform_message`, `Decision_late_twin_200_is_ok`); çekirdekte `Rejected` karar 400 `workflow_request_rejected`, `Forbidden` karar 403 `approval_forbidden` ve sahte istemcinin `Detail`'i döner, iki durumda da kayıtta karar yoktur (`A_decision_refused_by_the_workflow_records_nothing`, iki satır). [AC-W17, T409 / T403 / TW, satır 10c]
- [ ] AC-6 (zorunlu) — DL-1: iptal cevabı 403 `WORKFLOW_ACTOR_DENIED` istemcide `Forbidden`, 409 `Rejected` olur (`Cancel_403_actor_denied_maps_to_forbidden`, `Cancel_409_maps_to_rejected`); çekirdekte `Forbidden` iptal 403 `approval_forbidden`, `Rejected` iptal 409 `withdraw_not_possible` döner; iki durumda da kayıt `in_review` kalır, tur açıktır (`Outcome = null`) ve uygulayıcı çağrılmaz (`A_refused_withdraw_keeps_the_round_open`, iki satır). [AC-W18 uzantısı, CW, satır 10b]
- [ ] AC-7 (zorunlu) — DL-1: `docs/records/decisions/2026-12/mdm-fu09-wf-s17-consumer-owner-record-01.md` var, §0.4'teki 10a, 10a′, 10b, 10c ve W3 satırlarını kod satırı, davranış ve kanıt (adlı test ya da "test edilmedi") sütunlarıyla taşır, testlerin koştuğu 40 haneli commit'i adlandırır ve MDM sahibinin imzasını taşır. [AC-W17 sahip kaydı, AC-W18 uzantısı, D32/5]
- [ ] AC-8 (zorunlu) — DL-1: `git diff <taban>..HEAD --name-only` yalnız §5 yollarını gösterir; `services/Diten.MdmService/src/**`, `services/Diten.Platform/**`, `*.csproj`, `.cshtml`, JS, resx için boştur; yeni üretim tipi, izin anahtarı ya da MediatR tipi yok. Bir test bugünkü üretim koduna karşı kırmızıysa üretim düzeltilmez: bulgu test adıyla yazılır ve sahibe sorulur (K-1). [paket sınırı]
- [ ] AC-9 (zorunlu) — DL-1: §18 sabotajlarının her biri adlı testte kırmızı, geri alınınca yeşil; sabotaj sonrası `git status --porcelain` boş ve üretim yolları için `git diff` boş. [sabotaj kanıtı]
- [ ] AC-10 (zorunlu) — DL-1: değişmeyen `WorkflowApprovalCoreTests` testleri (`Submit_starts_…`, `The_owner_cannot_decide_…`, `Only_the_submitter_withdraws_…` dahil) ve `GatewayWorkflowClientConsumerTests` ile birlikte `Diten.MdmService.Application.Tests` takımı yeşil; koşu kaydı (TRX özeti: toplam, geçen, kalan, atlanan) §5 kanıt yolunda. [AC-W3 / AC-W17 tüketici koşusu; "Platform derlemesi tek başına kanıt değildir"]

## 18. Test Expectations

Üretim koduyla: gerçek `GatewayWorkflowClient` ve gerçek `WorkflowApprovalFlow`; sahte olan yalnız HTTP taşıyıcısı (istemci katmanı) ve `IMdmWorkflowClient` (çekirdek katmanı). Mongo, ağ, tarayıcı yok.

| Test | Ölçer |
|---|---|
| `GatewayWorkflowClientConsumerTests` (yeni) | AC-1…AC-6 istemci katmanı |
| `WorkflowApprovalCoreTests` (eklenen satırlar) | AC-3, AC-5, AC-6 çekirdek katmanı |
| `WorkflowApprovalCoreTests` (mevcut testler, değişmeden) | AC-10 |

**Koşu:** önce sabotajsız taban: yeni testlerin hepsi bugünkü üretim koduna karşı yeşil olmalı (K-1 — kırmızıysa dur, sor). Sonra her sabotaj tek tek; sonra takım. Filtre önerisi: `--filter "FullyQualifiedName~Diten.MdmService.Application.Tests.Approvals.GatewayWorkflowClientConsumerTests|FullyQualifiedName~Diten.MdmService.Application.Tests.Approvals.WorkflowApprovalCoreTests"`; takımın Mongo testleri CI'da (`.github/workflows/service-tests.yml`). Derleme: MDM çözümü.

**Sabotajlar** (geçici; S1–S13 ve S16 üretim dosyasında, S14–S15 test çiftinde; hiçbiri commit'lenmez; her biri adlı testte kırmızı, geri alınca yeşil):

| # | Sabotaj | Kırmızı olan test | AC |
|---|---|---|---|
| S1 | `GatewayWorkflowClient.cs:102` `_ => Rejected` yerine `_ => Unavailable` (Rejected eşlemesini düşür) | `GatewayWorkflowClientConsumerTests.Start_409_start_conflict_maps_to_rejected_with_the_platform_message` | AC-3 |
| S2 | `WorkflowApprovalCore.cs:109-110` `FromStart`'tan `Rejected` kolunu sil (503'e düşer) | `WorkflowApprovalCoreTests.A_refused_start_changes_nothing` (Rejected satırı) | AC-3 |
| S3 | `GatewayWorkflowClient.cs:28-36` `TemplateMissingReasons`'a `WORKFLOW_INSTANCE_START_CONFLICT` ekle | `GatewayWorkflowClientConsumerTests.Start_409_start_conflict_maps_to_rejected_with_the_platform_message` | AC-3 |
| S4 | `GatewayWorkflowClient.cs:88` `workflowInstanceId` yerine `instanceId` oku (yeniden adlandırılmış alan) | `GatewayWorkflowClientConsumerTests.Start_200_maps_to_ok_with_the_instance_id_whatever_idempotent_replay_says` (iki satır) | AC-4 |
| S5 | `GatewayWorkflowClient.cs:86-89` koşula "`idempotentReplay` true değilse" ekle | `GatewayWorkflowClientConsumerTests.Start_200_maps_to_ok_with_the_instance_id_whatever_idempotent_replay_says` (`true` satırı) | AC-4 |
| S6 | `GatewayWorkflowClient.cs:133` `status` yerine `state` oku | `GatewayWorkflowClientConsumerTests.By_objects_body_with_the_new_fields_reads_the_old_fields` | AC-1 |
| S7 | `GatewayWorkflowClient.cs:111` yola `&includeDeleted=true` ekle | `GatewayWorkflowClientConsumerTests.By_objects_request_does_not_ask_for_deleted_rows` | AC-1 |
| S8 | `GatewayWorkflowClient.cs:253` `comment` yerine `note` oku | `GatewayWorkflowClientConsumerTests.History_body_with_the_new_fields_reads_the_old_fields` | AC-2 |
| S9 | `GatewayWorkflowClient.cs:227` karar `401 or 403 => Forbidden` yerine `=> Rejected` | `GatewayWorkflowClientConsumerTests.Decision_403_actor_denied_maps_to_forbidden_with_the_platform_message` | AC-5 |
| S10 | `GatewayWorkflowClient.cs:224-231` karar eşlemesine `409 => Ok` ekle | `GatewayWorkflowClientConsumerTests.Decision_409_idempotency_conflict_maps_to_rejected` | AC-5 |
| S11 | `WorkflowApprovalCore.cs:401-403` `Rejected` kararını `break` yap (başarı gibi) | `WorkflowApprovalCoreTests.A_decision_refused_by_the_workflow_records_nothing` (Rejected satırı) | AC-5 |
| S12 | `GatewayWorkflowClient.cs:181` iptal `401 or 403 => Forbidden` yerine `=> Ok` (iptal 403 → Ok) | `GatewayWorkflowClientConsumerTests.Cancel_403_actor_denied_maps_to_forbidden` | AC-6 |
| S13 | `WorkflowApprovalCore.cs:308-309` `Forbidden` iptalini `break` yap | `WorkflowApprovalCoreTests.A_refused_withdraw_keeps_the_round_open` (Forbidden satırı) | AC-6 |
| S14 | Test çifti: `FakeWorkflowClient.CancelTaskAsync` `CancelOutcome`'u yok sayıp `Ok` dönsün | `WorkflowApprovalCoreTests.A_refused_withdraw_keeps_the_round_open` (iki satır) | AC-6 |
| S15 | Test çifti: `FakeWorkflowClient.DecideTaskAsync` `DecisionOutcome`'u yok sayıp `Ok` dönsün | `WorkflowApprovalCoreTests.A_decision_refused_by_the_workflow_records_nothing` (iki satır) | AC-5 |
| S16 | `GatewayWorkflowClient.cs:224-226` 2xx'i yalnız `data.isIdempotent` false iken `Ok` say | `GatewayWorkflowClientConsumerTests.Decision_late_twin_200_is_ok` | AC-5 |

Tarayıcı, RESX, DataTable doğrulayıcısı ve kiracı izolasyonu testi uygulanmaz (ekran yok, kalıcı veri yok, kiracı yolu değişmez); soft delete davranışı değişmez.

## 19. Page Help (UXH-001)

Sayfa yok; yardım metni ve tur yok ("tur yok").

## 20. Ready-for-dev Checklist

- [x] DCP-002 kimlik kapısı (2026-12-17); kayıt defteri satırı
- [x] Künye zorunlu alanları dolu (`service`, `shell`, `golden_reference`, `entity_base`); `golden_reference: none` gerekçeli (§10, AK-1)
- [x] Layout & Shell Contract: `shell: none` (§9)
- [x] Backend File Convention: yeni üretim tipi yok; test dosya yeri (§10)
- [x] Frontend File Contract: yok
- [x] Validation Rules: gövde kuralları (§12)
- [x] Failure Path: mükerrer, eksik, yetkisiz, eşzamanlılık, geç ikiz (§13)
- [x] Authorization Convention: değişiklik yok (§14)
- [x] Gateway kararı: gereksiz (§16)
- [x] Audited Events: yazma komutu yok (§15)
- [x] Teslim dilimleri, kanıt seviyesi, plan sütunları (§24)
- [x] Sahip kaydı içeriği ve yolu (§0.4)
- [ ] Bağımsız inceleme (CT-APR-02) ve onay satırı (CT-APR-01; ilk onay → hesaplanan risk HIGH, AK-9)
- [ ] AK-1…AK-9 sahip cevapları; `target`, onaylayan, ikinci kişi — TBD (AK-7)

## 21. Implementation Notes

- **N-1 İstemci kurulumu.** `new GatewayWorkflowClient(new HttpClient(handler) { BaseAddress = new Uri("http://gateway.test") }, new ConfigurationBuilder().Build(), new HttpContextAccessor(), NullLogger<GatewayWorkflowClient>.Instance)`. Sahte işleyici her çağrıda tek cevap verir ve `RequestUri`, `Method`, gövdeyi kaydeder (örnek desen: `Audit/PlatformTrustedSourceAuditIntentClientTests.cs:190`).
- **N-2 Takma ad.** Dosya `extern alias PlatformProducer;` ile başlar; Platform tipleri `PlatformProducer::Diten.Platform.Application.Common.Response<T>` ve `PlatformProducer::Diten.Platform.Application.Features.Workflow.*` olarak yazılır (`ProductMasterReadKeyPlatformPathTests.cs:1` deseni). MDM'nin `Diten.Shared.Core.Response<T>`'si ile çakışma böylece olmaz.
- **N-3 Durum kodu.** HTTP durumu, Platform `CustomBaseController.CreateActionResultInstance`'ın `Response.StatusCode`'dan seçtiği durumdur (`services/Diten.Platform/src/Diten.Platform.API/Controllers/Common/CustomBaseController.cs:9-21`): 200 / 403 / 409. Test durumu gövdedeki `StatusCode` ile aynı verir.
- **N-4 Çekirdek satırları.** Yeni çekirdek testleri mevcut `Harness` ile (`WorkflowApprovalCoreTests.cs:28-77`) önce `SubmitAsync`, sonra açık görevi `Tasks` / `MyTasks`'e ekleyip geri çekme / karar çağırır; `CancelOutcome` / `DecisionOutcome` yalnız o testte ayarlanır.
- **N-5 Kırmızı taban.** Yeni bir test sabotajsız tabanda kırmızıysa bu bir MDM bulgusudur (ör. P-1…P-5 dışında bilinmeyen bir eşleme). İşçi testi değiştirip yeşile çevirmez; bulguyu test adı, beklenen ve gelen değerle yazar ve durur (K-1).
- **N-6 Ölçüm tabanı.** §0.2 HEAD `de83a9a2d` üzerinde salt okuma; derleme ve koşu yok. Prompt satırları yeniden ölçer.
- **N-7 SAP / Oracle karşılaştırması.** SAP ve Oracle Fusion iş akışı API'lerinde tüketici uyumu sürüm sözleşmesi (eklemeli alanlar, bilinmeyen alanın yok sayılması) ile korunur; tüketici tarafı sözleşme testi kurumun kendi sorumluluğudur. Burada aynı ilke: üretici eklemeli alan verir (AC-W3), tüketici kendi testini yazar (D32/5).
- **N-8 Plan.** Plan satırı verilmedi; dilim sütunlarında `plan kimliği yok` / `plan satırı yok`. Kaynaklar: S-1, D32/5, G-1…G-4.
- Dilim tablosu `## 24. Teslim dilimleri` altında (`scripts/pack_approval.py` `SLICE_HEADING`).
- Kurallar: `module-pack-standard.md`, `erp-architecture.md`, `response-envelope.md`, `git-safety` (GIT-002), XMC-001.

## 22. Follow-up Items

| # | Konu | Sahip | Regresyon riski |
|---|---|---|---|
| F-1 | P-1…P-5 üretim değişikliklerinden biri istenirse ayrı FU paketi (testler bu paketle sabitlenmiş olur; değişiklik testleri bilerek değiştirir) | MDM sahibi | 🟢 yapılmazsa bugünkü davranış sürer |
| F-2 | S17 denetim satırı 11 düzeltme notu (AK-4) | CT | 🟢 |
| F-3 | MOD-0023 S17 kapanışına (TRM-15) MDM kanıt bağlantısı: yeni not, eski kayıt değişmez | MOD-0023 sahibi | 🟡 yapılmazsa AC-W3 / AC-W17 "kısmi" görünür |
| F-4 | Canlı Gateway + Platform turu (AK-2) | MDM sahibi | 🟡 istenirse ayrı dilim |
| F-5 | `module-implementation-status.md` MDM satırına test notu, kod gelince | Kule | 🟢 |

## 23. Canlı sıra ve geri dönüş

Canlıya giden bir şey yok: yalnız test kodu ve kayıt. Dağıtım, yapılandırma, veri göçü yok. Geri dönüş: test commit'inin geri alınması; çalışma zamanı etkisi yok.

**Kanıt seviyesi gerekçesi (SOP §23.1):** iş sınıfı "Profile C inspection: E1; gerekiyorsa E2" ile "Backend contract: E2 + E3" arasındadır. Üretici sözleşmesi bu pakette değişmez ve çalışma zamanı davranışı değişmez, bu yüzden E3 (çalışma zamanı) ve E4 (durum değiştiren kabul) uygulanmaz; tüketici tarafı sözleşme testi E2'dir ("Build/unit/contract test"). E5 "cross-module capability seam" yeni ya da değişen bir dikiş içindir; S17 üretici dikişi kendi kayıtlarında kabul edildi, bu paket yalnız tüketici okumasını kanıtlar. Sahip canlı tur isterse ayrı dilim açılır (AK-2).

## 24. Teslim dilimleri

| dilim | ad | kapsadığı bölümler | gerekli kanıt seviyesi | plan yetenek kimliği | plan MVP |
|---|---|---|---|---|---|
| DL-1 | MDM tüketici testi: GatewayWorkflowClient gövde ve durum eşlemesi, çekirdek tablo satırları, sahip kaydı (yalnız test) | Owned Objects, Repo Scope, Validation Rules, Failure Path to Verify, Acceptance Criteria, Test Expectations, Implementation Notes | E2 | plan kimliği yok | plan satırı yok |

DL-1 çekirdek ve tek dilimdir.

## 25. Açık kararlar

| # | Karar | Öneri | Kim | Durum |
|---|---|---|---|---|
| AK-1 | `golden_reference` değeri. İstekte "SLIM" geçti | `none`: paket DataTable ve form taşımaz; standart §2 `slim`'i ≤ 8 alanlı DataTable modülü için tanımlar, `slim` yazmak doğrulayıcıyı yanlış yönlendirir. "Slim" sözü "küçük iş" (S-1) olarak okundu | MDM sahibi | **Açık** |
| AK-2 | Kanıt seviyesi: E2 yeter mi, canlı tur gerekir mi | E2 (§23 gerekçesi). Canlı tur (MDM → Gateway → Platform, rakip önerisi gönder / geri çek / karar) ayrı dilim olarak ancak sahip isterse | MDM sahibi | **Açık** |
| AK-3 | Sahip kaydının yazılış sırası (kayıtlar commit'ten sonra değişmez) | İşçi taslağı WP raporunda verir (`docs/records/` altına commit'lemez); CT sahibe sunar; sahip imzalar; dosya **imzalı haliyle tek commit**'te girer. İmzasız taslak commit'lenmez | MDM sahibi + CT | **Açık** |
| AK-4 | S17 denetim satırı 11 ("DL-2 not on main") eskidi (G-12) | CT ayrı bir düzeltme notu yazar: `docs/records/audits/2026-12/` altında, `mod0023-s17-architecture-audit-01.md:127`'yi adlandırır, ölçümü (`git merge-base --is-ancestor 07caa63c1 origin/main` → doğru; #340 `bbd232fde`) ve tarihini verir. Eski kayıt değişmez. Bu WP'nin kapsamı dışında, dağıtımdan önce ya da paralel | CT | **Açık** |
| AK-5 | Kırmızı test çıkarsa (K-1) üretim değişikliği | Bu pakette yok. Sahip P-1…P-5'ten birini isterse ayrı FU paketi, DCP-002 ön kontrolü ve onay | MDM sahibi | **Öneri** |
| AK-6 | Test yeri | Mevcut `Diten.MdmService.Application.Tests/Approvals` (Infrastructure ve `PlatformProducer` başvuruları hazır, G-11); yeni test projesi açılmaz | MDM sahibi | **Öneri** |
| AK-7 | `target` tarihi, onaylayan, ikinci kişi | TBD; tarih uydurulmaz | MDM sahibi | **Açık: TBD** |
| AK-8 | MOD-0023 kapanışına bağlama (F-3) | Kabulden sonra MOD-0023 sahibi (aynı kişi) S17 klasörüne yeni bir not ekler: sahip kaydı ve koşu kaydının yolu@commit | MOD-0023 sahibi | **Açık** |
| AK-9 | Onay riski | Paket beyanı LOW (iş riski); araç ilk onayı HIGH hesaplar (CT-APR-01) → onay satırı HIGH ve onaylayan listede `high: evet` olan, paketi yazmamış biri | Kule | **Bilgi** |
