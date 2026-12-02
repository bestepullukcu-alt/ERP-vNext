---
id: MOD-0023-FU05
name: "Workflow routing: role approver, requester's manager, conditional branch, parallel and quorum"
scope_title: "İş akışı motoru yönlendirme — rol onaycısı, talep edenin yöneticisi, koşullu dal / tutar eşiği, paralel ve n'de m"
parent: MOD-0023
parent_name: Workflow Designer (Approvals/SLAs/Escalations)
domain: platform-shared-services
service: Diten.Platform
port: 5057
shell: none
golden_reference: none
entity_base: TenantScopedEntity
form_field_count: 0
status: draft
approval_status: none
revision: "r2 (2026-12-02) — bağımsız inceleme docs/records/reviews/MOD-0023/2026-12-02-2a305583.md (F-1…F-16, UYGUN DEĞİL) ve sahip kararları docs/records/decisions/2026-12/ct-owner-decisions-2026-12-02-04.md AA-14…AA-16 işlendi; kapanış tablosu 'Revizyon 2' bölümünde; r2 için CT-APR-02 ve CT-APR-01 yok. r1 (2026-12-02) — ilk taslak. Girdi: sahip kararları 2026-12-02 (3) U-1…U-6 (docs/records/decisions/2026-12/ct-owner-decisions-2026-12-02-03.md), düzeltme planı D-27 (docs/records/audits/2026-12/surec-fark-duzeltme-plani-2026-12-01.md:87), ana paket MOD-0023 (§17 ve Teslim dilimleri), iş kuyruğu work-packs/workflow/CT-QUEUE.tsv, motor kodu origin/main 7eb4c8354. r1 bağımsız incelemesi (CT-APR-02, 2026-12-02): UYGUN DEĞİL."
risk: HIGH
risk_reason: "Onay yetkisi (kim karar verebilir: rol üyeliği Auth'tan canlı, yönetici zinciri), durum geçişi (paralel sayım, imkânsızlık reddi, kardeş iptali, koşulla atlama), kalıcı şema eki (örnek bağlamı, sürüm şema işareti, adım karar alanları), dış servis çağrısı (Auth iç uçları), güvenilir tüketici sözleşmesine eklemeli alan (Treasury / MDM / TimeEntry başlatmaları). CONTRACT §3.2 tetikleyicileri: yetki, şema değişikliği, entegrasyon; ayrıca ilk onay. Belirsizlikte HIGH."
owner: "platform-shared-services — MOD-0023 sahibi (CT · İş akışı); kodu sahip yazar, başka kişi merge eder (ana paket D32/1 emsali)"
approver: TBD
branch: TBD
started: 2026-12-02
target: TBD
evidence_level: E4
mockup: "DL-1…DL-5 ekran değiştirmez (shell: none). DL-6 isteğe bağlı ve ayrı onaylıdır; brief + mockup DL-6 açılırken."
dependencies: [MOD-0023 (ebeveyn; §17 DL-1 ve DL-2 — kuyrukta VERIFYING), MOD-0288 (pozisyon, ReportsToPositionId, ILineManagerResolver), MOD-0018 / Diten.AuthService (rol çözümü ve üyelik iç uçları — tüketilir, değişmez; AA-16: yeni uç yok), MOD-0021 (merkezi denetim), Görev Merkezi (WorkAggregation, WorkflowApprovalWorkItemProvider)]
---

# MOD-0023-FU05 — İş akışı motoru yönlendirme: rol onaycısı, talep edenin yöneticisi, koşullu dal / tutar eşiği, paralel ve n'de m

> **Taslak (r2, 2026-12-02; r1 aynı gün).** `status: draft`. Bu paket kod izni vermez. Kod ancak (1) künye `approved` / `ready-for-dev`, (2) bağımsız
> inceleme kaydı (CT-APR-02), (3) onay satırı (CT-APR-01; HIGH: yazan ≠ onaylayan, `approvers.tsv` `high: evet`) ve (4) §24 dilim
> kapıları kapandıktan sonra yazılır. Ana paketin onayı yalnız §17'yi kapsar (`execution/approvals/approvals.tsv:31`, "yalnız §17");
> bu FU o onaya dayanmaz (U-1). Açık PR #49 (MOD-0023-FU01) olduğu gibi kalır; FU05 onun üstüne kurulmaz (U-6).
>
> **İşaretler.** "**CT önerisi**" yazan her seçim sahip kararı değildir; §25'teki açık kararlarla birlikte onaya gider. "**ölçülmedi**"
> yazan her şey bu oturumda ölçülmemiştir ve iddia değildir.

## Revizyon 2 (2026-12-02) — karar notu

- **Girdiler.** Bağımsız inceleme `docs/records/reviews/MOD-0023/2026-12-02-2a305583.md` (r1, sha `2a305583…`; F-1…F-16; sonuç
  UYGUN DEĞİL; iki ENGEL: F-1, F-2). Sahip kararları `docs/records/decisions/2026-12/ct-owner-decisions-2026-12-02-04.md` AA-14, AA-15,
  AA-16 (Beste, sohbette: "İş akışı motoru (MOD-0023-FU05) da dediklerin gibi"). Önceki kararlar U-1…U-6
  (`ct-owner-decisions-2026-12-02-03.md:9-14`) değişmedi; U-5 AA-15 ile netleşti.
- **Sahip kararlarının pakete etkisi.**
  - **AA-14 → T-15 kapandı (F-2).** `when` koşulunun okuduğu bağlam alanları yalnız güvenilir tüketici başlatmasından kabul edilir.
    Genel (kişi) başlatmada `when` içeren v2 tanım 400 `WORKFLOW_CONDITION_REQUIRES_TRUSTED_START` alır, hiçbir şey yazılmaz (§8.5,
    AC-43, S-43).
  - **AA-15 → T-13 kapandı (F-9).** Çoğunluk okuması geçerli: ret, kalan adaylarla kotaya ulaşmak imkânsızlaşınca adımı reddeder.
    `all` modunda tek ret yeter; `any` modunda bütün adaylar reddedince ret. Veto yok. Tek kural: `onay + açık < kota` → ret
    (§8.6.2). AC-30 / AC-31 buna göre yeniden yazıldı.
  - **AA-16 → T-1 kapandı.** Auth'a yeni uç eklenmez. T-2 (rol dizininde "ulaşılamadı ≠ üye değil" ayrımı) ve T-3 (`:n` için koltuktan
    başlayan yöntem) Ali'ye XMC-001 sorusu olarak **açık** kalır. T-2 DL-3'ün kapısıdır; T-3 yalnız DL-2'nin `:n > 1` kısmının kapısıdır.
- **Kod ölçümü.** Bütün atıflar origin/main `7eb4c8354` üzerinde `git show origin/main:<yol>` ile yeniden okundu (§19.1). Build ve
  test koşulmadı.
- **Onaylayanın dikkatine: r1'den r2'ye anlam değişiklikleri.**
  1. `decision` yazılmamış adım artık **tek görev** adını taşıyor (bugünkü davranış). Açık `decision.mode: any` ise aday başına görev
     açar. AA-15'in `any` kuralı ("bütün adaylar reddedince ret") tek ortak görevde uygulanamaz, çünkü görev ilk retle kapanır. Bu bir CT
     okumasıdır; teyidi T-16'dır.
  2. Rol adımı yalnız `decision` yazılmamış adımda kullanılabilir (T-16).
  3. Bağlam değerleri hiçbir API yanıtında dönmez (F-16; T-5 daraltıldı).
  4. Paralel adımda ret tek "imkânsızlık" kuralıyla çözülür. Zaman aşımı, T-14 önerisine göre örneği `TimedOut` yapar ve kardeş
     görevleri kapatır.
  5. Aynı işlemde yazılan günlük satırlarının sırası sabittir (§8.6.7).
- **Bu revizyon kod izni vermez.** Durum `draft`, onay `none`. r2 için yeni bir bağımsız inceleme (CT-APR-02) gerekir.

### Bulgu → kapanış tablosu

| Bulgu | Önem | Kapanış (r2) | Yer | Durum |
|---|---|---|---|---|
| F-1 | ENGEL | Güvenilir terminal kanıtı kuralları paralel adım için K-1…K-6 olarak açıkça yeniden yazıldı (`GetTrustedWorkflowTerminalDecisionEvidenceHandler.cs:133-140`, `:271-284`, `:311-347`, `:350-364`). Aynı işlemdeki satır sırası sabitlendi: kardeş kapanış → atlama → karar → sonraki görev. Örneği bitiren işlemde karar satırı son satırdır; böylece `:135` "terminal satır son" kuralı değişmeden tutar. `StepRunId` taşımayan (v1) yol aynen kalır. AC-37: Completed / Rejected / Cancelled (genel ve güvenilir) / TimedOut × paralel adım ve açık paralel örnek; sabotajlar S-37a/b/c. | §8.6.6, §8.6.7, AC-37 | kapandı (pakette) |
| F-2 | ENGEL | AA-14: genel başlatmada `when` içeren tanım 400 alır, yazma olmaz; güvenilir başlatmada kabul edilir. Denetim aday çözümünden önce yapılır. | §8.5, §12, §13, AC-43, S-43 | kapandı (AA-14) |
| F-3 | ORTA | Zaman aşımında kardeş kapanışı tanımlandı: örnek `TimedOut` olur, açık kardeşler aynı işlemde `Cancelled` / `WORKFLOW_STEP_CLOSED` olur, `Timeout` satırı son yazılır. İmkânsızlık kuralını yalnız ret tetikler. Uygunluk yitirmeyi algılayan bir mekanizma yok; bu kapsam dışı yazıldı (§2.2). AC-31 somut sayılarla yazıldı; AC-44 eklendi. T-14'ün anlamı açık kalır, varsayılan öneri yazılı. | §8.6.2, §8.6.4, §2.2, AC-31, AC-44 | kapandı (T-14 açık; DL-5 kapısı) |
| F-4 | ORTA | Yeniden deneme döngüsü `WorkflowTaskTransitionSupport` karar yolunda, yazıcının dışında çalışır ve yalnız `StepRunId` taşıyan görevde devreye girer. Her denemede görev, örnek, kardeş görevler ve sıra numarası yeniden okunur; sıra numarası işlem içinde, oturumlu `GetLatestSequenceNoAsync` ile okunur. Paralel görevde `AfterUnavailableAsync` örnek sürümüne de bakar. Sıra benzersiz indeksindeki çakışma yeni deneme sayılır. AC-29 ekleri: 503 yok, 500 yok, üç denemeden sonra 409. | §8.6.3, AC-29 | kapandı |
| F-5 | ORTA | Önek yorumu yalnız v2 tanım adaylarına uygulanır; çözücüye dil parametresi eklenir. İstek adayları v2'de hiç kullanılmaz (yayın, adayı boş adımı reddeder); v1'de bugünkü gibi kalır. Eskalasyon adayları her zaman v1 diliyle okunur; v2 yayınında `sla.escalationPrincipalIds` yalnız `user:` / `position:` kabul eder. AC-1 ekleri ve S-1b. | §8.1, §8.1.1, AC-1, AC-2 | kapandı |
| F-6 | ORTA | İlk görev, kanonik sıradaki ilk adayın görevidir (`InitialApprovalTaskId`); yanıt biçimi değişmez. Güvenilir iptal ve preflight paralel adım için tanımlandı; komut / sorgu listesine eklendi. Sınırlama açıkça yazıldı. AC-8b. | §3, §8.6.5, AC-8b | kapandı (sınırlama yazılı) |
| F-7 | ORTA | Yalnız rolden oluşan adımın anlık görüntü / görev alanları ve aday sayısı korumalarının bu adımdaki davranışı yazıldı. Listeleme senkron kalır ve aktörün rol kimlikleriyle yapılır; görev başına Auth çağrısı yasak. Ölçüm: `WorkItemActor` rol kimliği taşımıyor → T-12 DL-3 kapısı. AC-22, AC-46. | §4.3, §8.4, AC-22, AC-46 | kapandı (T-12 DL-3 kapısı) |
| F-8 | ORTA | Eskalasyon adayı, aynı `StepRunId` içinde başka bir görevin adayı ya da karar vereni olamaz; kimse kalmazsa bugünkü "park" yolu işler. Paralel görevlerle `Escalated` örnek durumu tanımlandı. AC-45, S-45. | §8.6.4, AC-45 | kapandı |
| F-9 | ORTA | AA-15 ile kapandı; AC-30 / AC-31 yeniden yazıldı, veto okuması kaldırıldı. | §8.6.2, AC-30, AC-31 | kapandı (AA-15) |
| F-10 | ORTA | Başlatma sırası yazıldı: koşul değerlendirmesi ve 409 `WORKFLOW_NO_APPLICABLE_STEP` rezervasyondan ve her yazmadan önce yapılır. `Start` satırı sıra 1'dir; atlama satırları 2'den başlar; kardeş `Start` satırları onlardan sonra gelir. Bu satırlar genel başlatmada claim işlemine, güvenilir başlatmada `StartLogPersisted` adımına sabit kimlikle girer. Kurtarma yolları yazıldı. AC-27 ve AC-12 ekleri. | §8.5.1, AC-12, AC-27 | kapandı |
| F-11 | ORTA | Her zorunlu AC'ye bir sabotaj ya da açık ölçüm satırı eklendi; §17 listesi ve §18 iddiası düzeltildi. AC-19 / AC-20 için sabotaj eklendi: S-19 ve S-20 (Auth hatasında `false` → `true`). | §16, §17, §18 | kapandı |
| F-12 | DÜŞÜK | `GetWorkflowInstanceHistoryHandler.cs` Repo Scope'a eklendi; `StepSkipped` → `"step-skipped"` eşlemesi yazıldı. | §5, AC-41 | kapandı |
| F-13 | DÜŞÜK | AC-13 "ilk 32 üst koltuk boş, 33. dolu → 409" biçimine getirildi (sınır: 32. dolu → aday). AC-14 T-3'e bağlandı. | AC-13, AC-14 | kapandı |
| F-14 | DÜŞÜK | Guid olmayan aktör ve silinip aynı adla yeniden oluşturulan rol §8.4 ve §13'e eklendi; davranışları yazıldı. | §8.4, §13, AC-46 | kapandı |
| F-15 | DÜŞÜK | Yayında statik denetim eklendi: yalnız `user:` belirteçli adımda n, aday sayısından büyükse 400. Öteki durumlar açıkça kabul edildi: çalışma zamanında 409 döner ve bu güvenilir tüketicide kalıcıdır. | §8.6.1, §12, §13 | kapandı (açık kabul) |
| F-16 | DÜŞÜK | Bağlam değerleri hiçbir API yanıtında dönmez; `GET instances/{id}` yalnız özeti ve anahtar adlarını döner. T-5 daraltıldı. | §4.2, §8.2, T-5 | kapandı |

## 0. Kimlik ön kontrolü ve keşif

- Ön kontrol bu oturumda yeniden koşuldu (DCP-002, fail-closed):
  `python .antigravity/scripts/verify_module_id.py . --check-id MOD-0023-FU05 --parent MOD-0023 --name "Workflow routing: role approver, requester's manager, conditional branch, parallel and quorum"`
  → `OK  MOD-0023-FU05: proven against Blueprint/registry.` (çıkış 0). Sahip kararı kaydı da aynı sonucu yazar
  (`docs/records/decisions/2026-12/ct-owner-decisions-2026-12-02-03.md:4`).
- Parent / FU kararı: yeni modül değil, MOD-0023'ün takip işi (U-1). FU01…FU04 başka dallarda kullanıldı (U-1); bu dosya FU05'tir.
- Registry: `execution/registries/module-id-registry.md:108` MOD-0023'ü `review / planned` gösterir; FU satırını CT yazar (bu paket
  registry'ye dokunmaz).
- Keşif sınırı (kısmi inceleme): Blueprint dosyası (xlsx) bu oturumda açılmadı; kimlik kanıtı yalnız ön kontrol betiğinin çıktısıdır.
  Plan satırı verilmedi (plan dosyası depoda değil) → §23'te "plan satırı yok".

## 1. Module Summary

MOD-0023 iş akışı motoru bugün **doğrusal ve tek görevli** çalışır: tanımın `stages[].steps[]` listesi sırayla yürür, her adımda tek
bir `ApprovalTask` açılır, adımın aday listesinden herhangi biri karar verir, tek ret örneği bitirir, başlatan onaylayamaz. Adım
`type` alanı okunur ama hiçbir yerde kullanılmaz; aday listesi yalnız `user:`, `position:` ve çıplak kimlik tanır; başlatma isteğinde
tutar ya da iş bağlamı yoktur; yayın, tanınmayan alanları sessizce yok sayar (ölçüm: §19.2).

D-27 (sahip, 2026-12-01: "workflow kısmını bunları da destekleyecek şekilde düzeltmemiz gerek") dört yönlendirme yeteneği ister:
(a) rol bazlı onaycı, (b) talep edenin yöneticisi, (c) tutar eşiği / koşullu dal ("5.000 € üstüyse Finans"), (d) paralel onay ve
n'de m. Bu FU bunları **sürümlü bir tanım şeması (v2)** ile ekler; v1 tanımlar bugünkü gibi çalışır.

Hedef kullanıcı: iş akışı tanımı yayımlayan kiracı yöneticisi (`platform.workflow.definitions.publish`), iş akışı başlatan modüller
(genel başlatma ve güvenilir tüketiciler: Treasury, MDM, TimeEntry, Tasks), Görev Merkezi'nde karar veren onaycılar.

## 2. Ownership and Boundaries

### 2.1 Kapsam

- Tanım şeması v2: katı yayın doğrulaması (tanınmayan tür / alan / önek → 400), v1 aynen (DL-1).
- Başlatma bağlamı (`context`): genel başlatma ve güvenilir başlatmada; değişmez saklanır; idempotency parmak izine girer (DL-1, U-4).
- Aday belirteçleri: `manager:requester[:n]` (DL-2, U-3) ve `role:{kod}` (DL-3, U-2).
- Adım koşulu `when` (sınırlı karşılaştırma; yalnız güvenilir başlatmada, AA-14) ve atlama kaydı `step_skipped:condition` (DL-4, U-4).
- Adım karar biçimi (`decision` yazılmamış = tek görev; `all | any | quorum(n)` = aday başına görev), sürümlü sayım ve yeniden deneme,
  imkânsızlık reddi (AA-15), kardeş iptali,
  Görev Merkezi projeksiyonu, görev başına SLA (DL-5, U-5).
- İsteğe bağlı, ayrı onaylı: tasarım ekranında yeni alanlar ve etiketler (DL-6).

### 2.2 Kapsam dışı

- İfade motoru, OR / iç içe koşul, döviz çevirisi (U-4); BPMN / görsel akış motoru (ana paket §1).
- Auth'ta rol üyelerini listeleyen yeni uç (AA-16: yok; T-1 kapandı). Rol üyelerine bildirim: kapsam dışı (üye listelenemez).
- Kaynak modüllerin (Treasury, MDM, Procurement, TimeEntry…) kendi tanımlarını v2'ye taşıması — her biri kendi paketiyle.
- PR #49'un nesne geçiş kapısı (MOD-0023-FU01) — dokunulmaz (U-6).
- `ApprovalTask` / `WorkflowInstance` silme ya da saklama politikası — ana paket §17 sahibidir.
- Delegasyonun genel yeniden tasarımı (yalnız paralel adımdaki "bir kişi bir oy" kuralı eklenir, §8.6).
- Görev açıkken adayın uygunluğunu yitirmesinin algılanması (koltuktan ayrılma, kullanıcı pasifleşmesi): algılayan mekanizma yok;
  görev SLA / zaman aşımıyla çözülür (§8.6.2, F-3).
- Genel (kişi) başlatmada koşullu yönlendirme: `when` yalnız güvenilir tüketici başlatmasında değerlendirilir (AA-14, §8.5).

### 2.3 Sınır kuralları

1. **v1 dokunulmazlığı.** Şema işareti taşımayan her yayımlanmış sürüm v1'dir ve bugünkü okuyucuyla (`WorkflowDefinitionRuntimePlan`)
   aynen yürür. v2 davranışı yalnız v2 doğrulayıcısından geçmiş sürüme uygulanır. `role:` / `manager:` önek yorumu da yalnız v2 tanım
   adaylarına uygulanır; istek ve eskalasyon adayları bugünkü dille okunur (§8.1.1, F-5).
2. **Karar anı canlı, atama anı anlık.** Rol üyeliği karar anında Auth'a sorulur (U-2). Yönetici ve pozisyon adayları adım açılırken
   çözülür ve anlık görüntüye yazılır (bugünkü pozisyon kuralı, `WorkflowCandidateResolver.cs:66-81`).
3. **Başlatan hiçbir zaman onaycı değildir.** Yönetici zinciri başlatanı atlar; rol adımında başlatan rol üyesi olsa da onaylayamaz
   (bugünkü SoD, `WorkflowTaskTransitionSupport.cs:150-157`).
4. **Bağlam değişmez.** Başlatmada verilir, örnekle birlikte bir kez yazılır, hiçbir uç güncellemez (U-4).
5. **Ortak dosyalar.** FU05, §17 DL-2'nin değiştirdiği dosyaları (`StartWorkflowInstanceHandler.cs`, `WorkflowTaskTransitionSupport.cs`,
   `WorkflowTerminalTransitionWriter.cs`, `WorkflowModels.cs`) değiştirir; kod WF-S17-DL2 kabulünden sonra başlar (U-1; kapı §24).

## 3. Owned Objects

FU05 yeni koleksiyon eklemez; ebeveynin dört varlığına eklemeli alan ve tanım şemasına yeni sözleşme ekler.

| Nesne | Değişiklik | Dilim |
|---|---|---|
| `WorkflowTemplateVersion` | eklemeli `DefinitionSchemaLevel` (yalnız v2 doğrulayıcısı `2` yazar) | DL-1 |
| `WorkflowInstance` | eklemeli `RoutingContext` (değişmez bağlam) + `RoutingContextHash` | DL-1 |
| `RuntimeAssignmentSnapshot` | eklemeli `RoleTokens` (rol kodu + çözülen rol kimliği), `ManagerResolution` (seviye, çözüm türü, koltuk), `StepRunCandidatePrincipalIds` (paralel koşunun ilk görevinde; kurtarma girdisi) | DL-2, DL-3, DL-5 |
| `ApprovalTask` | eklemeli `StepDecisionMode`, `StepQuorum`, `StepRunId` (aynı adım koşusunun kardeş görevlerini bağlar) | DL-5 |
| `WorkflowTransitionLog` | yeni eylem değeri `StepSkipped` (CT önerisi; karar T-7) ve kardeş iptali gerekçe kodu; aynı işlemde satır sırası §8.6.7 | DL-4, DL-5 |
| Tanım şeması v2 | `when`, `decision`, yeni aday önekleri, katı alan kümesi | DL-1…DL-5 |
| Başlatma sözleşmesi | `StartWorkflowInstanceRequest`, `TrustedWorkflowStartRequest`, `TrustedWorkflowStartTransportRequest` sona isteğe bağlı `Context` | DL-1 |

- **Komutlar** (yeni yok; davranışı değişenler): `PublishWorkflowDefinitionCommand` (DL-1), `StartWorkflowInstanceCommand` ve
  `StartTrustedWorkflowInstanceCommand` (DL-1…DL-5), `ApproveWorkflowTaskCommand`, `RejectWorkflowTaskCommand`,
  `DelegateWorkflowTaskCommand`, `RequestInfoWorkflowTaskCommand`, `CancelWorkflowTaskCommand` (DL-3, DL-5),
  `RunWorkflowEscalationsCommand` (DL-5), `CancelTrustedWorkflowInstanceCommand` (DL-5; paralel adımda kardeş kapanışı, §8.6.5 —
  r2, F-6).
- **Sorgular** (davranışı değişenler): `GetMyWorkflowTasksQuery` (rol ve paralel görevler), `GetWorkflowInstanceByIdQuery` (bağlam
  yalnız özet ve anahtar adı — T-5, F-16), `GetWorkflowInstanceHistoryQuery` (`step-skipped`, F-12), Görev Merkezi
  `WorkflowApprovalWorkItemProvider`, güvenilir terminal karar kanıtı (`GetTrustedWorkflowTerminalDecisionEvidenceHandler`, kurallar
  §8.6.6), `GetTrustedWorkflowCancellationPreflightQuery` (paralel adım koşulları, §8.6.5). Ölçülen ve değişmeyen:
  `GetTrustedWorkflowStartResultQuery` (`InitialApprovalTaskId` ile okur, `GetTrustedWorkflowStartResultHandler.cs:67-91`).
- **API uçları:** yeni uç yok. Değişen gövdeler: `POST api/v1/workflow/definitions/{id}/publish`, `POST api/v1/workflow/instances`,
  güvenilir başlatma (`api/internal/v1/workflow/trusted-consumer`, `InternalTrustedWorkflowConsumerController.cs:16`). Davranışı
  değişen: `POST api/v1/workflow/tasks/{taskId}/{approve|reject|delegate|request-info|cancel}`, `GET api/v1/workflow/tasks/mine`,
  `GET api/v1/workflow/instances/{id}`, `GET api/v1/workflow/instances/{id}/history`.
- **İzinler:** yeni izin anahtarı yok (§14).
- **Hata kodları** (yeni; adlar CT önerisi): `WORKFLOW_DEFINITION_SCHEMA_INVALID` (400), `WORKFLOW_DEFINITION_ROLE_UNKNOWN` (400),
  `WORKFLOW_ROLE_DIRECTORY_UNAVAILABLE` (503, yalnız yayında), `WORKFLOW_CONTEXT_INVALID` (400),
  `WORKFLOW_CONTEXT_CURRENCY_MISMATCH` (400), `WORKFLOW_NO_APPLICABLE_STEP` (409), `WORKFLOW_STEP_CLOSED` (kardeş görev iptal
  gerekçesi), `WORKFLOW_CONDITION_REQUIRES_TRUSTED_START` (400, AA-14), `WORKFLOW_STEP_DUPLICATE_APPROVER` (409, paralel delege).
  Mevcut ve kullanılan: `WORKFLOW_NO_ELIGIBLE_APPROVER` (`WorkflowModels.cs:94`; U-3'te 409), `WORKFLOW_ACTOR_DENIED`
  (403), `SOD_VIOLATION` (409), `WORKFLOW_TRANSITION_CONFLICT` (409), `WORKFLOW_INSTANCE_START_CONFLICT` (409).

## 4. Entity Fields

Tüm alanlar eklemelidir; eski belgelerde alan yoktur (`null`) ve okuyucu bunu "v1" / "bağlamsız" / "tek görev" diye yorumlar. Veri
göçü yok. Teknik `Version` alanı yalnız eşzamanlılık içindir; iş sürümü adı olarak kullanılmaz (`entity-base-template.md`).

### 4.1 `WorkflowTemplateVersion`

| Alan | Tip | Zorunluluk | Kural |
|---|---|---|---|
| `DefinitionSchemaLevel` | int? | v2'de dolu | Yalnız v2 doğrulayıcısını geçen yayında `2`; `null` = v1. Çalışma zamanı v1 / v2 kararını **yalnız bu alandan** verir, `SchemaVersion` metninden vermez (gerekçe §8.1). Sürüm değişmez (`IsImmutable`). |

### 4.2 `WorkflowInstance`

| Alan | Tip | Zorunluluk | Kural |
|---|---|---|---|
| `RoutingContext` | kanonik JSON metni (CT önerisi; BSON belge seçeneği karar T-4) | isteğe bağlı | Başlatmada bir kez yazılır; hiçbir yazma yolu değiştirmez. Biçim ve sınırlar §8.2. Değeri hiçbir API yanıtında dönmez (F-16). |
| `RoutingContextHash` | string (sha256, küçük harf hex) | bağlam varsa | Kanonik bağlamın özeti; parmak izi ve denetim kaydı özeti taşır, değeri taşımaz. |

### 4.3 `RuntimeAssignmentSnapshot`

| Alan | Tip | Kural |
|---|---|---|
| `RoleTokens` | liste `{ Code, RoleId }` | `role:{kod}` adayları; `RoleId` adım açılırken `IApprovalRoleDirectory.ResolveAsync` ile çözülür. Karar anında üyelik `UserHasRoleAsync(user, RoleId)` ile canlı sorulur. |
| `ManagerResolution` | `{ Level, Resolution, PositionId }` | `manager:requester[:n]` çözümünün izi (LineManager / ManagerChain, hangi koltuk). Açıklama içindir; karar `CandidatePrincipalIds` üzerinden verilir. |
| `StepRunCandidatePrincipalIds` | liste string | Yalnız aday başına görevli adım koşusunun **ilk** görevinin anlık görüntüsünde: koşunun bütün kanonik aday listesi. Başlatma kurtarmasının girdisidir (§8.5.1); karar yetkisi vermez (`DecidingPrincipals` bu alanı okumaz). |

Rol adımında `CandidatePrincipalIds`, `ResolvedPrincipalId` ve `AssigneeRef` değerleri §8.4'te yazılıdır (F-7).

### 4.4 `ApprovalTask`

| Alan | Tip | Kural |
|---|---|---|
| `StepDecisionMode` | enum? `All`, `Any`, `Quorum` | `null` = tek görev (v1 ya da `decision` yazılmamış v2 adımı; bugünkü davranış). `Any` = aday başına görev, kota 1 (T-16). |
| `StepQuorum` | int? | `Quorum` için n; `All` için adım açılırken çözülen uygun aday sayısı; `Any` için 1. |
| `StepRunId` | Guid? | Aynı adım koşusunun kardeş görevlerini bağlar; sayım yalnız bu kimlikle yapılır. |

### 4.5 İndeksler

- CT önerisi: `approval_tasks` için `{TenantId, WorkflowInstanceId, StepRunId, Status}`. Mevcut `ix_approval_tasks_tenant_instance_status`
  yeterli mi — **ölçülmedi**; DL-5 işçisi sorgu planıyla ölçer, yeterliyse indeks eklenmez.
- Yeni benzersiz indeks yok. Örnek düzeyindeki sıra benzersizliği (`ux_workflow_transition_logs_tenant_instance_sequence_active`,
  `PlatformSchemaManifest.WorkflowWorkCenter.cs:207-208`) eşzamanlı paralel kararlarda ikinci bir sıraya sokma katmanıdır; asıl
  koruma örnek sürüm kontrolüdür (§8.5).

## 5. Repo Scope

Tümü `services/Diten.Platform/**` (bizim alanımız). Dosya, ilk dokunan dilimle yazılır.

| Yol | Dilim | Değişiklik |
|---|---|---|
| `src/Diten.Platform.Application/Features/Workflow/Handlers/CommandHandlers/WorkflowDefinitionRuntimePlan.cs` | DL-1…DL-5 | v1 okuyucu aynen; v2 okuyucu ayrı giriş (aynı dosya ya da kardeş `WorkflowDefinitionRuntimePlanV2.cs`, CT önerisi: kardeş dosya) |
| `src/Diten.Platform.Application/Features/Workflow/Services/WorkflowDefinitionSchemaV2.cs` (yeni) | DL-1 | katı doğrulayıcı: izinli alan kümesi, tür, önek, `decision`, `when` |
| `src/Diten.Platform.Application/Features/Workflow/Handlers/CommandHandlers/PublishWorkflowDefinitionHandler.cs`, `Commands/PublishWorkflowDefinitionCommand.cs`, `Validators/PublishWorkflowDefinitionValidator.cs` | DL-1 (DL-3 rol çözümü) | v2 yolu, `DefinitionSchemaLevel`, denetim işareti (§21) |
| `src/Diten.Platform.Application/Features/Workflow/WorkflowModels.cs` | DL-1…DL-5 | istek sonuna isteğe bağlı `Context`; yeni hata kodu sabitleri |
| `src/Diten.Platform.Application/Features/Workflow/Handlers/CommandHandlers/StartWorkflowInstanceHandler.cs`, `Validators/StartWorkflowInstanceValidator.cs` | DL-1…DL-5 | bağlam doğrulama ve saklama, parmak izi, ilk adım seçimi (koşul, mod); AA-14 reddi; paralel ilk adım claim işleminde; v2 tekrarında `InitialApprovalTaskId` (§8.5.1, §8.6.5) |
| `src/Diten.Platform.Application/Features/Workflow/Services/WorkflowInstanceStartCoordinator.cs`, `Handlers/CommandHandlers/StartTrustedWorkflowInstanceHandler.cs` | DL-1…DL-5 | güvenilir başlatmada aynı kurallar; parmak izi; koşul değerlendirmesi rezervasyondan önce; `StartLogPersisted` adımında sabit kimlikli kardeş / atlama satırları; geri çekme bütün görevler (§8.5.1) |
| `src/Diten.Platform.API/Models/Workflow/TrustedWorkflowConsumerRequestModels.cs`, `src/Diten.Platform.API/Controllers/Internal/InternalTrustedWorkflowConsumerController.cs` | DL-1 | taşıma isteğine sona isteğe bağlı `Context`, eşleme |
| `src/Diten.Platform.Application/Features/Workflow/Handlers/CommandHandlers/WorkflowCandidateResolver.cs` | DL-1…DL-3 | eklemeli dil parametresi (v1 / v2 tanım, §8.1.1); `manager:` ve `role:` önekleri yalnız v2 tanım dilinde |
| `src/Diten.Platform.Application/Features/Workflow/Handlers/CommandHandlers/WorkflowTaskTransitionSupport.cs` | DL-3, DL-4, DL-5 | canlı rol kontrolü, sonraki adım seçimi (koşul), paralel karar ve yeniden deneme döngüsü (§8.6.3), imkânsızlık reddi (§8.6.2), kardeş iptali, delege kısıtı |
| `src/Diten.Platform.Application/Features/Workflow/Handlers/CommandHandlers/WorkflowTerminalTransitionWriter.cs` | DL-4, DL-5 | atlama satırı, "onayla ama ilerleme", "ilerle + kardeşleri kapat" yazımları (tek Platform işlemi); satır sırası §8.6.7; `AfterUnavailableAsync` paralel görevde örnek sürümünü de okur (§8.6.3) |
| `src/Diten.Platform.Application/Features/Workflow/Handlers/CommandHandlers/RunWorkflowEscalationsHandler.cs` | DL-5 | görev başına SLA; kapalı kardeş taranmaz; eskalasyon adayı kısıtı (F-8); zaman aşımında kardeş kapanışı (F-3) |
| `src/Diten.Platform.Application/Features/Workflow/Handlers/QueryHandlers/GetMyWorkflowTasksHandler.cs` | DL-3, DL-5 | rol ve paralel görev listesi; senkron rol eşleşmesi, görev başına Auth çağrısı yok (§8.4) |
| `src/Diten.Platform.Application/Features/Workflow/Handlers/QueryHandlers/GetTrustedWorkflowTerminalDecisionEvidenceHandler.cs` | DL-5 | kanıt kuralları K-1…K-6 (§8.6.6); `StepRunId`'siz yol aynen |
| `src/Diten.Platform.Application/Features/Workflow/Services/TrustedWorkflowCancellationCoordinator.cs` | DL-5 | paralel adımda preflight / iptal koşulları ve kardeş kapanışı (§8.6.5) |
| `src/Diten.Platform.Application/Features/Workflow/Handlers/QueryHandlers/GetWorkflowInstanceHistoryHandler.cs` | DL-4 | `ActionName`: `StepSkipped → "step-skipped"`; bugün varsayılan dal `stepskipped` döner (`:129-141`; F-12) |
| `src/Diten.Platform.Application/Features/Workflow/Handlers/QueryHandlers/GetWorkflowInstanceByIdHandler.cs` | DL-1 | bağlam yalnız özet + anahtar adı (F-16) |
| `src/Diten.Platform.Application/Features/WorkAggregation/Providers/WorkflowApprovalWorkItemProvider.cs` | DL-3, DL-5 | Görev Merkezi projeksiyonu |
| `src/Diten.Platform.Application/Features/WorkAggregation/WorkAggregationModels.cs` | DL-3 | yalnız T-12 kararıyla: `WorkItemActor` eklemeli `RoleIds` (varsayılan boş) |
| `src/Diten.Platform.Domain/Entities/Workflow/{WorkflowTemplateVersion,WorkflowInstance,RuntimeAssignmentSnapshot,ApprovalTask}.cs` | DL-1…DL-5 | §4 eklemeli alanlar |
| `src/Diten.Platform.Domain/Enums/Workflow/WorkflowTransitionAction.cs` (+ yeni `StepDecisionMode.cs`) | DL-4, DL-5 | sona yeni değer (mevcut sayısal değerler değişmez) |
| `src/Diten.Platform.Infrastructure/Persistence/Schema/PlatformSchemaManifest.WorkflowWorkCenter.cs` | DL-5 | yalnız §4.5 ölçümü indeks gerektirirse |
| `tests/Diten.Platform.Application.Tests/Workflow/**` | DL-1…DL-5 | birim + gerçek Mongo replika kümesi testleri |
| `tests/architecture/audit-ledger/Diten.Platform.md` | DL-1 | `PublishWorkflowDefinitionCommand` "Bilinen borç" satırının çıkarılması (karar T-9 evetse) |

DL-6 (isteğe bağlı, ayrı onay): `frontend/Diten.Web/Views/Platform/Workflow/Designer.cshtml`,
`frontend/Diten.Web/wwwroot/assets/js/Platform/Workflow/designer-page.js`,
`frontend/Diten.Web/Resources/Views/Platform/Workflow/WorkflowIndex.{en,tr}.resx` (dil kapsamı karar T-11).

**Tüketilir, değiştirilmez** (değişiklik gerekirse XMC-001 sorusu): `src/Diten.Platform.Application/Contracts/ILineManagerResolver.cs`,
`src/Diten.Platform.Application/Features/OrganizationSeats/LineManagerResolver.cs` (`:n` için karar T-3),
`src/Diten.Platform.Application/Features/DocumentManagementApproval/Services/IApprovalRoleDirectory.cs`,
`src/Diten.Platform.Infrastructure/Services/Auth/AuthServiceApprovalRoleDirectory.cs` (503 ayrımı için karar T-2).

## 6. Protected Paths

- `.antigravity/**` (kullanıcı onayı).
- `gateway/Diten.ApiGateway/**/ocelot.json` (yalnız integration-agent; bu FU rota eklemez, §15).
- `services/Diten.AuthService/**` (Auth sahibi Ali; yeni uç yok — AA-16).
- `services/Diten.Platform.Common/**` (tüketilir: `TenantScopedEntity`, `ITenantContext`, `ITenantAuthorizationContext`).
- `services/Diten.Platform/src/Diten.Platform.Application/Contracts/IWorkflowTransitionGate.cs`,
  `.../Features/Workflow/Handlers/QueryHandlers/EvaluateWorkflowTransitionGateHandler.cs`,
  `.../Features/Workflow/Validators/EvaluateWorkflowTransitionGateValidator.cs`, `.../Services/WorkflowTransitionGate.cs` ve
  `.../Features/ModuleCatalog/**` — PR #49'un dosyaları (U-6). Kapı paralel adımda da "Active → blocked" verir (§8.6), dokunma gerekmez.
- `services/Diten.Platform/src/Diten.Platform.Application/Features/TimeEntry/**`, `.../Features/Tasks/**`,
  `.../Features/DocumentManagementApproval/**` — başka modüllerin kodu (yalnız tüketilir).
- `frontend/Diten.Web/Views/Shared/_Layout.cshtml`, `Controllers/Archive/**`, `Views/Archive/**` (donuk).
- Başka domain servisleri (`services/Diten.MdmService/**`, `services/Diten.FinanceTreasuryService/**` vb.).
- `execution/approvals/**` (onay satırını bu paket yazmaz).

## 7. Dependencies

| Bağımlılık | Durum (ölçüm) | Kullanım |
|---|---|---|
| WF-S17-DL1 / WF-S17-DL2 (ana paket §17) | Kuyrukta ikisi de `VERIFYING` (`work-packs/workflow/CT-QUEUE.tsv`). DL-2 kod commit'i `1e5615697` **origin/main'in atası** (`git merge-base --is-ancestor` evet; CT dalı `3ddf6d8eb` üzerinden girdi). Kabul kaydı kapanmadı. | Aynı dosyalar; FU05 kodu DL-2 kabulünden sonra (karar T-10) |
| `ILineManagerResolver` / `LineManagerResolver` | origin/main'de var; en fazla 32 koltuk (`LineManagerResolver.cs:21`), döngüde durur (`:68-71`), kişi kendini bulmaz (`:73-76`), boş koltukta yukarı çıkar (`:85-86`), başka kiracıda kimse dönmez (`:42-49`). | DL-2 `manager:requester` |
| TimeEntry `ApproverResolver` | aynı çözücüyü çağırır (`ApproverResolver.cs:65`) ve üstüne kendi havuzunu ekler (`:77-85`). FU05 havuzu **almaz**. | DL-2 emsal |
| `IApprovalRoleDirectory` + `AuthServiceApprovalRoleDirectory` | `ResolveAsync` → Auth `internal/roles/resolve` (`AuthServiceApprovalRoleDirectory.cs:40`), `UserHasRoleAsync` → `internal/roles/authorize` (`:81`); her hata `false` / boş (`:89-105`). Emsal: doküman onayı 403 (`DocumentApprovalService.cs:239-247`). | DL-3 |
| Auth rol üyesi listeleme ucu | **Yok** (ölçüm: Platform'da yalnız resolve / authorize çağrısı var). | Gerekmez (AA-16; T-1 kapandı) |
| `ITenantAuthorizationContext.RoleIds` / `RoleNames` | arayüzde var (`ITenantAuthorizationContext.cs:17-19`); Görev Merkezi aktörüne taşınıp taşınmadığı **ölçülmedi**. | DL-3 projeksiyon (yalnız gösterim) |
| Merkezi denetim | `tests/architecture/audit-ledger/Diten.Platform.md` izler: `platform-merkezi` (a), `is-akisi-gecis-gunlugu` (c) kabul edilmiş. | §21 |
| Gerçek Mongo replika kümesi | Platform testlerinde var (`WorkflowCandidateDecisionMongoTests*`, ana paket §17.2). | DL-5 yarış testleri |

## 8. Runtime Constraints

### 8.1 Şema sürümü (DL-1)

- v1 / v2 ayrımı yayın isteğindeki `SchemaVersion` ile istenir, çalışma zamanında `DefinitionSchemaLevel` ile okunur. Gerekçe (ölçüm):
  `SchemaVersion` serbest metindir (`PublishWorkflowDefinitionValidator.cs:17-19`, en fazla 32) ve olduğu gibi saklanır
  (`PublishWorkflowDefinitionHandler.cs:150`); kullanılan değerler `"1.0"` (tohum `product-identity-templates.json:9`; Platform içi Tasks / TimeEntry başlatmaları, ör. `TaskApprovalService.cs:536`, `TimesheetApprovalService.cs:366`
  ) ve tasarım ekranında `workflow_schema_v1` (`designer-page.js:268`). Üretim verisinde hangi metinlerin olduğu **ölçülmedi**;
  metne göre karar vermek eski bir satırı v2 yapabilir.
- CT önerisi (T-6): v2 isteği `SchemaVersion = "workflow_schema_v2"` (tasarım ekranının adlandırması). Başka her değer bugünkü gibi v1.
- v2 izinli alan kümesi (her düzeyde kapalı; başka alan → 400 `WORKFLOW_DEFINITION_SCHEMA_INVALID`, yanıtta JSON yolu):
  - kök: `schemaVersion`, `expressionVersion`, `description`, `requestedObjectType`, `options` (`rejectCommentRequired`), `stages`;
  - aşama: `code`, `name`, `steps`;
  - adım: `code`, `name`, `type`, `assignment` (`mode`, `candidatePrincipalIds`), `requirements` (`commentRequired`, `evidenceRequired`,
    `signatureRequired`, `signatureMeaning`), `sla` (`dueInMinutes`, `escalateAfterMinutes`, `timeoutAfterMinutes`,
    `escalationPrincipalIds`), `decision` (`mode`, `quorum`), `when`.
  - `type`: yalnız `approval` (bugünkü varsayılan, `WorkflowDefinitionRuntimePlan.cs:63`). Başka tür → 400.
  - `assignment.mode`: yalnız `candidate_principals` (tasarım ekranının yazdığı değer, `designer-page.js:242`). Paralel biçim bu alana
    **konmaz**; ayrı `decision.mode` alanıdır (ad çakışmasını önler).
  - Aday öneki: `user:`, `position:`, `role:`, `manager:requester`, `manager:requester:{n}`. v2'de çıplak kimlik ve bilinmeyen önek → 400
    (CT önerisi; v1 çıplak kimliği kabul etmeye devam eder, `WorkflowCandidateResolver.cs:63`).
  - Her adımda en az bir aday belirteci (r2, F-5): adayı boş adım → 400; v2'de istek adayı geri düşüşü oluşmaz (§8.1.1).
  - `sla.escalationPrincipalIds`: yalnız `user:` ve `position:` (r2, F-5); `role:`, `manager:` ve çıplak kimlik → 400.
  - `decision` ile `role:` aynı adımda → 400 (T-16); `quorum` için statik üst sınır denetimi §8.6.1 (F-15).
  - Kod tekilliği: aşama içinde adım kodu, tanımda aşama kodu tekil (v1'de denetlenmiyor; v2'de 400).
- v1 okuyucu değişmez: geçersiz JSON boş plan, tanınmayan alan yok sayılır (`WorkflowDefinitionRuntimePlan.cs:93-96`, `:154-170`).

#### 8.1.1 Aday dili (F-5)

- `WorkflowCandidateResolver.ResolveAsync` eklemeli bir dil parametresi alır (CT önerisi: `V1` varsayılan, `V2Definition`). `role:` ve
  `manager:` önekleri **yalnız** `V2Definition` ile yorumlanır.
- `V2Definition` yalnız `DefinitionSchemaLevel = 2` olan sürümün **adım adayları** için verilir: başlatmada
  (`StartWorkflowInstanceHandler.cs:139`, `WorkflowInstanceStartCoordinator.cs:145`) ve sonraki adımda
  (`WorkflowTaskTransitionSupport.cs:202`).
- Şu adaylar her zaman `V1` diliyle çözülür:
  - istekle gelen adaylar (adımda aday yokken geri düşüş, `StartWorkflowInstanceHandler.cs:136-138`);
  - eskalasyon adayları (`RunWorkflowEscalationsHandler.cs:305`);
  - eski parmak izi hesabı (`WorkflowInstanceStartCoordinator.cs:749`).
  `V1`'de `role:x` / `manager:requester` bugünkü gibi çıplak kimliktir (`WorkflowCandidateResolver.cs:63`); anlamı değişmez.
- v2 tanımda istek adayları görev adaylarını hiçbir zaman belirlemez. v2 yayını adayı boş adımı reddettiği için geri düşüş yolu oluşmaz.
  İstekteki `candidatePrincipalIds` bugünkü kuralla yok sayılır; parmak izi kuralı değişmez.
- Eskalasyon kurallarının (`SlaEscalationRule`) tanımın `sla` alanından mı yoksa başka bir kaynaktan mı üretildiği **ölçülmedi**. Kaynak
  ne olursa olsun eskalasyon adayları `V1` diliyle çözülür.

### 8.2 Başlatma bağlamı (DL-1)

- İstek alanı `context` (CT önerisi ad; mevcut `displayContext` ile karışmasın diye `routingContext` seçeneği karar T-5). Biçim:
  `{ "amount": { "value": "5000.00", "currency": "EUR" }, "attributes": { "<anahtar>": <metin | sayı-metni | bool> } }`.
- Sınırlar (CT önerisi): tutar ondalık metin (`decimal`, değişmez kültür, en fazla 18 basamak / 4 ondalık; kayan nokta yok); para birimi
  ISO 4217 üç büyük harf; en fazla 32 öznitelik; anahtar `^[a-z][a-zA-Z0-9_]{0,63}$`; metin en fazla 256; tüm bağlam en fazla 8 KB.
  İhlal → 400 `WORKFLOW_CONTEXT_INVALID`, hiçbir şey yazılmaz.
- Kanonik biçim: anahtarlar sıralı, tutar normalize (sondaki sıfırlar atılmış), UTF-8. `RoutingContextHash` = sha256(kanonik).
- Değişmezlik: örneği güncelleyen hiçbir yol `RoutingContext`'i yazmaz (mimari testi, AC-7).
- Parmak izi (U-4): bağlam **verilmezse** iki parmak izi de bugünkü baytlarla aynı kalır (`StartWorkflowInstanceHandler.cs:767-789`
  "generic-start-v1"; `WorkflowInstanceStartCoordinator.cs:697-715` "fingerprint:v2:declared"); bağlam verilirse olgu listesine
  `RoutingContextHash` eklenir ve yeni etiket yazılır (CT önerisi: `generic-start-v2-context`, `fingerprint:v3:context`). Böylece §17
  DL-2'nin tekrar sözleşmesi ve eski anahtarların tekrarı değişmez.
- Kişisel veri: bağlam iş verisidir; denetim kaydına ve geçiş günlüğüne **değer yazılmaz**, yalnız özet ve anahtar adları (§21).
- Okuma (F-16, T-5): bağlam değerleri hiçbir API yanıtında dönmez; `GET instances/{id}` yalnız `routingContextHash` ve anahtar adlarını
  döner. Değerler yalnız koşul değerlendirmesi için saklanır; `instances.view` sahibi iş verisini (tutar, öznitelik) bu yoldan okuyamaz.

### 8.3 Talep edenin yöneticisi `manager:requester[:n]` (DL-2, U-3)

- "Talep eden" = başlatan: genel başlatmada `StartedByUserId` (JWT `sub`), güvenilir başlatmada `DelegatedMakerUserId`
  (`WorkflowInstanceStartCoordinator.cs:202-210`).
- `n` yoksa 1. Çözüm `ILineManagerResolver.ResolveAsync(tenant, requester)`: birincil koltuğun `ReportsToPositionId` sahipleri; boşsa
  yukarı; en fazla 32 koltuk; döngüde durur; kişi atlanır.
- `n > 1` (CT önerisi: 1…3, yayında aralık dışı → 400): bir önceki seviyede bulunan **koltuktan** yukarı aynı kuralla yürünür. Bugünkü
  arayüz kullanıcıdan başlar, koltuktan değil (`ILineManagerResolver.cs:41`) → eklemeli bir yöntem gerekir: karar T-3 (AA-16: Ali'ye XMC-001 sorusu; açık; yalnız `:n > 1` kapısı).
- Kökte kimse yoksa (ya da birincil koltuk yoksa): başlatmada 409 `WORKFLOW_NO_ELIGIBLE_APPROVER`, hiçbir şey yazılmaz, güvenilir başlatmada rezervasyondan önce (U-3, §8.5.1); sonraki adım
  açılırken aynı kod, onay alınmaz ve adım ilerlemez (bugünkü D2 davranışı, `WorkflowTaskTransitionSupport.cs:216-227`).
- Not (ölçüm): bugün "bütün adaylar başlatan" başlatmada **400** döner (`StartWorkflowInstanceHandler.cs:171-179`), boş koltuk **503**
  (`:154-164`; güvenilir başlatmada da 503, `WorkflowInstanceStartCoordinator.cs:145-160` — MDM 400'ü karantinaya alır). U-3 yönetici
  zinciri için 409 ister; bu FU yalnız `manager:` adımında 409 verir, mevcut kodları değiştirmez. Güvenilir tüketiciler 409'u nasıl
  işler (MDM 409'u da karantinaya alır, koordinatör yorumu `:739-741`) — karar T-8.

### 8.4 Rol onaycısı `role:{kod}` (DL-3, U-2)

- `kod` = Auth rol adı (`ResolveAsync` adla çözer). Yayında: rol çözülmezse 400 `WORKFLOW_DEFINITION_ROLE_UNKNOWN`; Auth'a
  ulaşılamazsa 503 `WORKFLOW_ROLE_DIRECTORY_UNAVAILABLE` (CT önerisi; bugünkü istemci ikisini de boş sözlük döndürür, `:49-52`, `:65-68`
  — ayrım için istemcide eklemeli yöntem gerekir, karar T-2: AA-16 gereği Ali'ye XMC-001 sorusu, açık; DL-3 kapısı).
- Adım açılırken: rol yeniden çözülür, `RoleTokens`'a `{Code, RoleId}` yazılır; çözülmezse 409 `WORKFLOW_NO_ELIGIBLE_APPROVER`.
- Karar anında (onay, ret, delege, bilgi iste, iptal — bugün `IsCandidate` ile korunan her eylem): aktör kullanıcı listesinde değilse
  `UserHasRoleAsync(actor, RoleId)` canlı sorulur. `false` ya da Auth hatası → 403 `WORKFLOW_ACTOR_DENIED`, hiçbir şey yazılmaz (U-2;
  emsal `DocumentApprovalService.cs:239-247`). Başlatan rol üyesiyse 409 `SOD_VIOLATION` (bugünkü sıra korunur: 403 → 409).
- Rol üyeleri listelenemez (AA-16: Auth'a yeni uç yok). Bu kabul edilmiş bir sınırdır: boş rolde başlatma reddedilmez, görev SLA /
  eskalasyona kadar bekler; rol adımında "en az bir uygun onaycı var mı" başlatmada denetlenemez. `role:` belirteci yalnız `decision`
  yazılmamış (tek görevli) adımda kullanılabilir. `decision` yazılmış (aday başına görevli) adımda `role:` yayında 400 alır, çünkü üyeler
  sayılamaz (CT okuması, T-16). Rol adımı "rolündeki herkes, ilk yanıtlayan" anlamındadır (D-27 a): ilk onay da ilk ret de adımı belirler
  (bugünkü tek görev davranışı).
- **Rol adımının alanları (F-7).**
  - Anlık görüntü: `CandidatePrincipalIds` adımın kullanıcı adaylarıdır (`user:`, `position:`, `manager:` çözümü); yalnız rolden oluşan
    adımda boş listedir. `RoleTokens` = `{Code, RoleId}`.
  - `ResolvedPrincipalId` ve görevin `AssigneeRef` alanı ilk kullanıcı adaydır; kullanıcı aday yoksa `role:{RoleId}` olur. Bu değer
    yalnız gösterim içindir.
  - `DecidingPrincipals` (`WorkflowTaskTransitionSupport.cs:908-909`), `RoleTokens` doluyken `ResolvedPrincipalId`'ye geri düşmez.
    Böylece `role:` metni hiçbir aktörle eşleşmez.
  - Karar kuralı: aktör kullanıcı listesindeyse bugünkü gibi karar verir. Listede değilse ve `RoleTokens` doluysa canlı rol sorgusu
    yapılır.
- **Korumalar (F-7).** Başlatmada ve sonraki adımda "aday yok" korumaları (`StartWorkflowInstanceHandler.cs:144-179`,
  `WorkflowTaskTransitionSupport.cs:207-227`) kullanıcı adayı sayısına rol belirteci sayısını da ekler. Bu yüzden yalnız rolden oluşan
  adım reddedilmez.
  - `WithoutStarter` yalnız kullanıcı listesine uygulanır. Başlatan rol üyesiyse karar anında 409 `SOD_VIOLATION` alır.
  - Kullanıcı adayı ve rol belirteci birlikte sıfırsa bugünkü kodlar döner (boş koltuk 503, yalnız başlatan 400).
  - Rol adım açılırken çözülmezse (`ResolveAsync` boş döner) 409 `WORKFLOW_NO_ELIGIBLE_APPROVER`.
- **Aktör biçimi (F-14).** `UserHasRoleAsync` Guid ister (`AuthServiceApprovalRoleDirectory.cs:71-77`). Aktör kimliği Guid değilse
  (opak metin, `WorkflowTaskTransitionSupport.cs:925-951`) rol sorgusu yapılmaz ve 403 `WORKFLOW_ACTOR_DENIED` döner.
- **Silinip yeniden oluşturulan rol (F-14).** Rol silinip aynı adla yeniden oluşturulursa anlık görüntüdeki `RoleId` eskir. Canlı sorgu
  eski kimlikle `false` döner ve herkes 403 alır. Görev SLA / zaman aşımıyla ya da iptal + yeniden başlatmayla çözülür; bu açıkça kabul
  edildi. Karar anında rolü adla yeniden çözmek yetkiyi bir ada bağlar; bu seçenek kabul edilmedi.
- **Listeleme (F-7).** `tasks/mine` (`GetMyWorkflowTasksHandler.cs:43-48`) ve Görev Merkezi senkron eşleşmeyle listeler: aktörün rol
  kimlikleri `RoleTokens.RoleId` ile kesişiyorsa rol görevi listelenir.
  - Listelemede görev başına Auth çağrısı **yasaktır** (N+1).
  - Ölçüm (bu oturum): `ICurrentUserContext` ve `WorkItemActor` (`WorkAggregationModels.cs:1448-1451`) rol kimliği taşımıyor;
    `ITenantAuthorizationContext.RoleIds` var (`ITenantAuthorizationContext.cs:17-19`).
  - Rol kimliklerinin aktöre nasıl taşınacağı T-12'dir ve DL-3'ün kapısıdır. Gösterim belirteçteki rollerle yapılır (belirteç
    eskiyebilir); karar her zaman canlıdır.

### 8.5 Koşul `when` (DL-4, U-4, AA-14)

- Biçim: `{ "field": "amount" | "attributes.<anahtar>", "op": "gt|gte|lt|lte|eq|in", "value": <metin | sayı-metni | dizi>, "currency": "EUR" }`.
  Birden çok koşul `{ "all": [ ... ] }` ile yazılır (yalnız VE; CT önerisi, karar T-6). VEYA, iç içe koşul, işlev ve ifade yok.
- **Güven sınırı (AA-14, F-2).** `when` yalnız güvenilir tüketici başlatmasında değerlendirilir.
  - Genel başlatmada (`POST api/v1/workflow/instances`) etkin sürüm v2 ise ve herhangi bir adımında `when` varsa istek 400
    `WORKFLOW_CONDITION_REQUIRES_TRUSTED_START` alır (ad CT önerisi). Bağlam verilmiş olsun ya da olmasın, hiçbir şey yazılmaz.
  - Denetimin yeri: şablon ve sürüm okunduktan hemen sonra (`StartWorkflowInstanceHandler.cs:120-128`), aday çözümünden (`:139`) ve
    her yazmadan önce.
  - Gerekçe: genel başlatmada bağlam, talep edenin kendi isteğidir. Düşük tutar yazarak eşik adımını atlatabilir; SoD bunu kapatmaz.
    Güvenilir başlatmada bağlamı tüketici servis kendi kaydından üretir.
  - Yayında `when` serbesttir. Tanım yalnız güvenilir tüketiciyle kullanılabilir hale gelir.
- `amount` karşılaştırması `decimal` ile yapılır; koşulda `currency` zorunludur. Bağlamın para birimi farklıysa başlatma 400
  `WORKFLOW_CONTEXT_CURRENCY_MISMATCH` alır, hiçbir şey yazılmaz. Çeviri yapılmaz (U-4).
- Koşulun okuduğu alan bağlamda yoksa başlatma 400 `WORKFLOW_CONTEXT_INVALID` alır (CT önerisi: sessiz atlama yok; karar T-6).
- Değerlendirme adım açılırken yapılır. Bağlam değişmediği için sonuç deterministiktir. Tutmayan adım açılmaz; yerine `StepSkipped`
  satırı yazılır (Comment `step_skipped:condition:{stage}/{step}`) ve sıradaki adıma geçilir. Hepsi aynı Platform işleminde olur; satır
  sırası §8.6.7'dedir.
- Hiçbir adım tutmazsa başlatma 409 `WORKFLOW_NO_APPLICABLE_STEP` alır (CT önerisi: otomatik onay yok; TimeEntry "never automatic"
  emsali). Ara adımdan sonra kalan adımların hepsi atlanırsa örnek bugünkü son onay gibi `Completed` olur; karar satırı son satırdır
  (K-1).

#### 8.5.1 Başlatmada değerlendirme sırası ve satırlar (F-10)

Güvenilir başlatma (`WorkflowInstanceStartCoordinator`) şu sırayla çalışır:

1. Şablon ve etkin sürüm okunur (bugünkü `:100-109`).
2. Bağlam doğrulanır (§8.2). İhlal 400 alır, yazma olmaz.
3. Koşullar değerlendirilir ve ilk uygulanabilir adım bulunur. Bulunamazsa 409 `WORKFLOW_NO_APPLICABLE_STEP` döner.
   - Bu değerlendirme **rezervasyondan önce** yapılır; hiçbir belge yazılmaz.
   - Bağlam ve sürüm değişmediği için aynı anahtarın her tekrarı aynı 409'u alır.
   - MDM'nin 409'u karantinaya alması (koordinatör yorumu `:739-741`) bu durumda doğru sonuçtur: istek bu tanımla hiçbir zaman yürümez.
4. İlk uygulanabilir adımın adayları çözülür (bugünkü `:111-165`; ilk adımın yerine bu adım). Yönetici kökü boşsa 409 burada döner
   (AC-12).
5. Rezervasyon yapılır (`:216`). `CurrentStage` / `CurrentStep` ilk uygulanabilir adımdır (`:196-197`).

**Satırlar.**

- `Start` satırı sıra 1'dir ve ilk görevi taşır. Kanıtın `HasCoherentTrustedStartProof` kuralı
  (`GetTrustedWorkflowTerminalDecisionEvidenceHandler.cs:242-263`) ve sonuç sorgusunun "sıra 1" kuralı
  (`GetTrustedWorkflowStartResultHandler.cs:90-91`) değişmez.
- Atlanan adımların `StepSkipped` satırları tanım sırasıyla sıra 2…k+1'i alır.
- Paralel ilk adımın öteki görevlerinin `Start` satırları (`Comment` = `parallel_task:{stage}/{step}`) sıra k+2'den başlar, görev
  sırasıyla.

**Güvenilir başlatmada yazım ve kurtarma.**

- Kardeş görevler, anlık görüntüleri ve yukarıdaki satırlar `StartLogPersisted` adımında (`:414-430`), `Completed`'dan önce, **sabit
  kimlikle** yazılır. Kimlik `InitialApprovalTaskId` + amaç + aday / adım üzerinden deterministik türetilir (CT önerisi). Her tekrar aynı
  kimliklerle "ensure" eder; çift satır oluşmaz.
- Örnek `Completed` olana kadar `Pending` kalır ve görevler karar almaz (`StartIsIncomplete`, `WorkflowTaskTransitionSupport.cs:145`).
- Tekrarda kardeş listesi yeniden çözülmez. İlk görevin anlık görüntüsüne yazılan `StepRunCandidatePrincipalIds`'ten okunur (§4.3; D2
  "tekrar saklanana güvenir" kuralı, `WorkflowInstanceStartCoordinator.cs:126-142`).
- Terk edilmiş ya da kapatılmış başlatmayı geri çeken yol (`WithdrawStrayStartTaskAsync`, `:272`, `:841`, `:857`) ilk görevle birlikte
  aynı örneğin bütün açık görevlerini geri çeker.

**Genel başlatma.** AA-14 gereği genel başlatmada atlama satırı oluşmaz.

- Paralel ilk adımda bütün görevler, anlık görüntüler ve `Start` satırları claim işlemine girer (FIX3 K8,
  `StartWorkflowInstanceHandler.cs:312`). Başlatma ya bütündür ya hiç yoktur.
- Kurtarma (`CompleteStartAsync`) v2 örneğinde ilk görevi `InitialApprovalTaskId` ile okur (§8.6.5) ve eksik satırların hepsini aynı
  sabit kimliklerle yeniden kurar. v1 yolu aynen kalır.

**Ara adımdan sonra atlama.** Satır sırası §8.6.7'dedir. Onay, atlama satırları ve sonraki görev tek işlemde yazılır.

### 8.6 Paralel ve n'de m (DL-5, U-5, AA-15)

#### 8.6.1 Karar biçimleri ve görev açma

- **Varsayılan: `decision` yazılmamış adım (tek görev).** Bugünkü davranıştır.
  - Adım için tek `ApprovalTask` açılır; anlık görüntüde bütün adaylar bulunur. İlk karar (onay ya da ret) adımı belirler
    (`WorkflowTaskTransitionSupport.cs:230-233`, `:903-909`).
  - `StepRunId`, `StepDecisionMode` ve `StepQuorum` boş kalır. Yol v1 ile aynıdır (AC-32).
- **Aday başına görevli biçimler.**
  - `decision.mode: any`: kota 1.
  - `decision.mode: all`: kota, adım açılırken çözülen uygun aday sayısı m'dir (`StepQuorum = m`).
  - `decision.mode: quorum` + `decision.quorum: n` (2 ≤ n ≤ 32): kota n.
  - CT okuması (T-16): AA-15, `any` için "bütün adaylar reddedince ret" der. Bu kural tek ortak görevde ölçülemez, çünkü görev ilk retle
    kapanır. Bu yüzden açık `any` aday başına görev açar; `decision` yazılmamış adım ise bugünkü tek görevdir.
- **Aday başına görev nasıl açılır.** Her uygun aday için bir `ApprovalTask` ve tek adaylı bir `RuntimeAssignmentSnapshot` açılır;
  hepsi aynı yeni `StepRunId`'yi taşır.
  - Tekilleştirme bugünkü `CanonicalPrincipal` + `Distinct` kuralıyla yapılır (`WorkflowCandidateResolver.cs:85-90`); başlatan
    çıkarılır (`WithoutStarter`).
  - Görevler kanonik (ordinal) aday sırasıyla oluşturulur. Adım koşusunun ilk görevinin anlık görüntüsüne bütün liste
    `StepRunCandidatePrincipalIds` olarak yazılır (kurtarma girdisidir, karar yetkisi vermez; §4.3).
- **`role:` belirteci** aday başına görevli adımda kullanılamaz, çünkü üyeler sayılamaz (AA-16). Yayında 400 alır (§8.4).
- **Uygun aday kotadan azsa** (`any` için 0, `quorum` için n'den az): 409 `WORKFLOW_NO_ELIGIBLE_APPROVER`, hiçbir şey yazılmaz.
  Başlatmada bu yanıt rezervasyondan önce verilir. Ara adımda onay alınmaz (bugünkü D2 yolu, `:216-227`).
- **Yayında statik denetim (F-15).** Adımın bütün belirteçleri `user:` ise ve tekil kullanıcı sayısı n'den azsa (`quorum`) yayın 400
  `WORKFLOW_DEFINITION_SCHEMA_INVALID` alır.
  - `position:` / `manager:` belirteçli adımda kişi sayısı yayında bilinemez. Bu **açıkça kabul edildi**: çalışma zamanında 409 döner.
  - Güvenilir tüketicide bu kalıcı bir red demektir (MDM 409'u karantinaya alır, `WorkflowInstanceStartCoordinator.cs:739-741`).
    Çare yeni tanım sürümüdür.
  - Yayın yanıtı uyarı taşımaz; yanıt sözleşmesi değişmez.

#### 8.6.2 Sayım ve sonuç kuralı (AA-15)

- **Tanımlar.** Aşağıdaki değerler aynı `StepRunId` içinde ve işlem içinde okunur.
  - q = `StepQuorum` (`any` için 1).
  - A = `Approved` görev sayısı.
  - O = açık görev sayısı (`IsDecidable`, `WorkflowTaskTransitionSupport.cs:894`).
- **Her karardan sonra.**
  - A ≥ q ise adım **tamamlanır**. Kalan açık kardeşler `Cancelled` / `WORKFLOW_STEP_CLOSED` olur. Sonraki adım seçilir (koşul
    §8.5); sonraki adım yoksa örnek `Completed` olur.
  - A + O < q ise adım **reddedilir** (imkânsızlık). Kalan açık kardeşler `Cancelled` / `WORKFLOW_STEP_CLOSED` olur; örnek
    `Rejected` olur. Adım reddi örneği bitirir; bugünkü tek ret davranışıyla aynıdır.
  - Öteki durumlarda adım açık kalır. Karar satırı yazılır; örnek durumu yalnız §8.6.4'teki `Escalated` kuralına göre değişir.
- **Sonuçlar.**
  - `all`: ilk ret imkânsızlık doğurur (A + O ≤ m − 1 < m).
  - `any`: adım ancak son açık görev de reddedilince reddedilir (A = 0, O = 0).
  - `quorum(n)`: kalan açık görevlerle n'e ulaşılamadığı anda adım reddedilir.
  - Veto yoktur (AA-15; U-5 bu okumayla netleşir).
- **Adımı bitirmeyen ret.** Görev `Rejected` olur; `CompletedAt`, `ActionedBy` ve `ActionReasonCode` yazılır. Günlüğe `Reject` satırı
  yazılır; `ToStatus` örneğin değişmeyen durumudur. Tüketici kanıtı bunu "adımı bitirmeyen ret" olarak tanır (§8.6.6 K-2 b).
- **İmkânsızlığı yalnız ret tetikler.**
  - Zaman aşımı ayrı bir kuraldır (§8.6.4); iptal örneği bitirir (§8.6.5); delege görevi kapatmaz.
  - Görev açıkken adayın uygunluğunu yitirmesi (koltuktan çıkma, kullanıcının pasifleşmesi) algılanmaz; bu **kapsam dışıdır** (§2.2).
    Görev açık kalır. Aday karar denerse bugünkü kurallarla 403 alır. Adım SLA / zaman aşımıyla çözülür.

#### 8.6.3 Eşzamanlılık ve yeniden deneme (F-4)

- **Tek işlem.** Her paralel karar (onay ya da ret; adımı bitirsin ya da bitirmesin) görevi, **örneği**, günlüğü ve varsa kardeş /
  sonraki görev yazımlarını tek Platform işleminde yazar. İşlem görev sürümünü **ve** örnek sürümünü denetler.
  - Adımı bitirmeyen karar da örneğin `LastTransitionAt` alanını yazar; böylece örnek sürümü ilerler.
  - Aynı örnekteki iki eşzamanlı karar bu sayede sıraya girer. Bugünkü ara onay da aynı biçimde çalışır
    (`WorkflowTerminalTransitionWriter.cs:241-247`, `CommitStepAsync`).
- **Yeniden deneme döngüsünün yeri.** Döngü `WorkflowTaskTransitionSupport` karar yolundadır (onay / ret), yazıcının **dışında**. Yalnız
  `StepRunId` taşıyan görevde çalışır ve en fazla 3 deneme yapar (CT önerisi). Her deneme baştan şu adımları izler:
  1. İdempotency tekrarı aranır (`GetByTaskActionIdempotencyKeyAsync`). Kendi satırım varsa tekrar yanıtı döner.
  2. Görev, örnek ve `StepRunId` kardeşleri yeniden okunur. Görev artık açık değilse 409 `WORKFLOW_TASK_INVALID_STATE` döner;
     yeniden deneme yapılmaz.
  3. A, O ve q yeniden hesaplanır.
  4. Sıra numarası **işlem içinde**, oturumlu `GetLatestSequenceNoAsync(session, …)` ile okunur (`IWorkflowRepositories.cs:410`; emsal
     `TrustedWorkflowCancellationCoordinator.cs:147`). Bugünkü işlem dışı okuma (`WorkflowTaskTransitionSupport.cs:285`, `:300`)
     paralel yolda kullanılmaz.
- **Denemeyi tekrarlatan sonuçlar.**
  - Sürüm çakışması (`Conflict`).
  - `ux_workflow_transition_logs_tenant_instance_sequence_active` çift anahtar hatası. Bu 500 döndürmez.
  - "İşlem kullanılamıyor" sonrasında yapılan okumada örnek sürümünün benim satırım olmadan ilerlemiş olması.
- **`AfterUnavailableAsync`.** Bu yardımcı (`WorkflowTerminalTransitionWriter.cs:366-399`) bugün yalnız görev sürümüne bakar (`:379-380`).
  Kaybeden taraf farklı bir görevi yazdığı için görev sürümü hiç ilerlemez ve altı okuma sonunda 503 döner
  (`LostRaceReadAttempts = 6`, `:489`). Paralel görevde yardımcı örnek sürümünü de okur: örnek ilerlemişse ve benim satırım yoksa
  `Conflict` döner, yeni deneme başlar. Gerçekten okunamıyorsa 503 kalır.
- **Üç deneme sonunda** hâlâ çakışma varsa 409 `WORKFLOW_TRANSITION_CONFLICT` döner; hiçbir şey yazılmamıştır. Sessiz üzerine yazma
  yoktur.
- **`StepRunId`'siz görev** (v1 ve tek görevli adım): bugünkü yol aynen kalır (kaybeden 409 alır, yeniden deneme yok).

#### 8.6.4 SLA, eskalasyon ve zaman aşımı (F-3, F-8)

- **SLA.** Her görevin kendi `DueAt` alanı vardır; adım açılırken hepsine aynı değer yazılır. Kural adım başınadır
  (`RunWorkflowEscalationsHandler.cs`, `FindForStepAsync`). Eskalasyon taraması kapalı kardeşi taramaz (bugünkü durum filtresi).
- **Eskalasyon adayı kısıtı (F-8, "bir kişi bir oy").** Paralel görevin eskalasyon adayları başlatan çıkarıldıktan sonra (`:320`) bir
  kez daha süzülür: aynı `StepRunId`'deki **başka** bir görevin anlık görüntüsünde aday olan ya da o görevi karara bağlamış
  (`ActionedBy`) kişiler çıkarılır.
  - Kimse kalmazsa bugünkü "park" yolu işler: eskalasyon yazılmaz, görev yerinde kalır ve `WORKFLOW_NO_ELIGIBLE_APPROVER` ile
    işaretlenir (`:320-341`).
  - Aynı kural delegede de geçerlidir (§8.6.5).
- **`Escalated` durumu.** Bir kardeş eskale olunca örnek `Escalated` olur (bugünkü `:378`).
  - Adımı bitirmeyen bir karardan sonra açık kardeşlerden biri `Escalated` ise örnek `Escalated` kalır; değilse `Active` olur. Karar
    satırının `ToStatus` alanı bu değerdir.
  - Adım bitince sonraki adım için örnek `Active` olur (bugünkü davranış).
- **Zaman aşımı (T-14 CT önerisi, fail-closed).** Bu, bugünkü anlamın paralel karşılığıdır.
  - Bir paralel görev zaman aşımına uğrayınca görev `TimedOut`, örnek `TimedOut` olur (bugünkü `:288-293`).
  - Açık kardeşler aynı işlemde `Cancelled` / `WORKFLOW_STEP_CLOSED` olur. Satır sırası §8.6.7'dedir: kardeş satırları önce,
    `Timeout` satırı en son.
  - Aynı `DueAt`'i taşıyan kardeşler aynı taramaya düşer. İlki örneği kapatır; sonrakiler kapalı örnek nedeniyle atlanır (bugünkü
    "stray" yolu).
  - Sahip alternatifi seçerse (görev kapanır ve imkânsızlık kuralı uygulanır) §8.6.2 ve AC-44 değişir. T-14 DL-5'in kapısıdır.

#### 8.6.5 İptal, delege ve güvenilir tüketici sözleşmesi (F-6)

- **Genel iptal** (`CancelWorkflowTaskCommand`, `CancelAsync`, `WorkflowTaskTransitionSupport.cs:629-697`): paralel adımda örnek
  `Cancelled` olur, verilen görev `Cancelled` olur, öteki açık kardeşler aynı işlemde `Cancelled` / `WORKFLOW_STEP_CLOSED` olur. Satır
  sırası §8.6.7'dedir.
- **Delege.** Paralel görev, aynı `StepRunId`'de görevi olan kişiye (aday ya da karar veren) devredilemez. Yanıt 409
  `WORKFLOW_STEP_DUPLICATE_APPROVER` (ad CT önerisi); hiçbir şey yazılmaz.
- **Başlatma yanıtı ve ilk görev.** Paralel ilk adımda `InitialApprovalTaskId` kanonik sıradaki ilk adayın görevidir;
  `InitialAssignmentSnapshotId` onun anlık görüntüsüdür; `StartTransitionLogId` sıra 1'deki `Start` satırıdır.
  - Genel başlatma yanıtı (`ToStartResponse`, `StartWorkflowInstanceHandler.cs:791-810`), güvenilir başlatma yanıtı ve sonuç sorgusu
    (`GetTrustedWorkflowStartResultHandler.cs:67-91`) biçim değiştirmez; bu görevi döner.
  - Tekrar ve kurtarma, v2 örneğinde ilk görevi `GetFirstByInstanceIdAsync` ile değil `InitialApprovalTaskId` ile okur
    (`StartWorkflowInstanceHandler.cs:386`, `:572`, `:739`); "ilk" sırası paralel adımda belirsizdir. v1 yolu aynen kalır.
- **Güvenilir iptal ve preflight** (`TrustedWorkflowCancellationCoordinator.cs:31-200`, `GetTrustedWorkflowCancellationPreflightHandler`).
  İstek bugünkü gibi tek `ApprovalTaskId`, `ExpectedApprovalTaskVersion` ve `ExpectedWorkflowInstanceVersion` taşır; sözleşme
  değişmez.
  - Paralel adımda kabul koşulları: verilen görev açıktır (`WaitingApproval` / `WaitingEvidence`); hiç eskale olmamıştır; örneğin
    **geçerli** `StepRunId`'sine aittir; adım koşusunun hiçbir açık kardeşi eskale olmamıştır. Son koşul, bugünkü "eskale olmuş görev
    iptal edilmez" kuralının (`:52-54`) adım geneline taşınmasıdır.
  - İptal: verilen görev, bütün açık kardeşler ve örnek tek işlemde kapanır. Kardeş satırları önce, istek sahibinin `Cancel` satırı en
    son yazılır.
  - Koşullar karşılanmazsa bugünkü yanıtlar döner: preflight 404, iptal 409.
- **Sınırlama (açıkça kabul edildi).** Tüketicinin bildiği görev (genellikle ilk görev) karara bağlanmışsa, örneğin ilk aday onaylamış
  ve ötekiler açıksa, bu kimlikle preflight 404 ve iptal 409 alır. Tüketici başka bir görev kimliği bilmez.
  - Bugün Treasury / MDM / TimeEntry / Tasks tanımları v1'dir ve paralel adım kullanmaz; etkisi yoktur.
  - v2 paralel tanıma geçen tüketici bunu kendi paketinde ele alır (§20).

#### 8.6.6 Güvenilir terminal kanıtı: kurallar (F-1)

`GetTrustedWorkflowTerminalDecisionEvidenceHandler` bugün tek görevli bir zincir varsayar. Dosyanın kendi yorumu (`:108-116`), bazı
tüketicilerin "inconsistent" yanıtında kaydı serbest bıraktığını söyler. Paralel bir örneğe haksız yere "inconsistent" denirse onaylanmamış
bir iş serbest kalabilir. Paralel yazımlar bu yüzden aşağıdaki kurallarla okunur.

**`StepRunId` taşımayan görevler için bütün kurallar bugünkü haliyle kalır** (v1 ve tek görevli adım; mevcut kanıt testleri değişmeden
yeşil kalır).

- **K-1 — terminal satır son (`:133-135`): değişmez.** Yazıcı bunu garanti eder: örneği bitiren her işlemde karar satırı günlüğün son
  satırıdır (§8.6.7).
- **K-2 — önceki karar satırları (`:136-137`).** Bugünkü kural: terminal satırdan önceki her karar satırı `Approve`'dur ve
  `IsCoherentPriorApproval` koşulunu sağlar. Yeni kural: önceki karar satırı şu ikisinden biridir.
  - (a) **Tutarlı önceki onay.** `IsCoherentPriorApproval` (`:350-364`) koşulunu sağlar. `ToStatus` bugün yalnız `Active` olabilir
    (`:364`); `StepRunId`'li görevde `Active` ya da `Escalated` olabilir. Eskale bir kardeş açıkken adımı bitirmeyen onay `Escalated`
    yazar (§8.6.4).
  - (b) **Adımı bitirmeyen ret.** Bu bir `Reject` satırıdır ve şunları sağlar: görevi `StepRunId` taşır; görev `Rejected`'dir;
    `CompletedAt` doludur; `ActionedBy` = `ActorId`; `ActionReasonCode` = `ReasonCode`; `ToState` = `Rejected`; `ToStatus` `Active` ya
    da `Escalated`'dir.
- **K-3 — terminal görev ve örnek (`:139-158`): değişmez.** Approve için kotayı dolduran onayın görevi `Approved`'dir. Reject için
  imkânsızlığı doğuran retin görevi `Rejected`'dir.
- **K-4 — yeni kural.** Terminal örnekte, terminal satırın görevi `StepRunId` taşıyorsa uygulanır:
  - Açık görev yoktur.
  - Terminal adım koşusunun her görevi `Approved`, `Rejected` ya da `Cancelled`'dır (`ActionReasonCode` = `WORKFLOW_STEP_CLOSED`).
  - Her `Cancelled` kardeşin `Cancel` satırı vardır ve terminal satırdan önce gelir.
  - Bu kuralın ihlali "inconsistent" yanıtını verir.
- **K-5 — açık örnek (`:271-284`).**
  - `StepRunId`'siz görevde bugünkü kural geçerlidir: `tasks.Count(IsOpenTask) == 1`.
  - `StepRunId`'li görevde: en az bir açık görev vardır; bütün açık görevler aynı `StepRunId`'yi taşır; bu koşunun görevleri örneğin
    `CurrentStage` / `CurrentStep` değeriyle aynı adımdadır.
  - `decisionLogs` K-2'deki (a) ya da (b) türündendir. Bugünkü "yalnız `Approve`" kuralı (`:271-272`) (b) türüyle genişler.
  - Bir kez yeniden okuma kuralı (`:117-122`) değişmez.
- **K-6 — `Cancelled` / `TimedOut` örnek (`:311-347`).**
  - Kapatan satır kuralı (`:341-347`) **değişmez**: `MaxBy(SequenceNo)` satırı `Cancel` / `Timeout`'tur, görevi `Cancelled` /
    `TimedOut`'tur, `ToStatus` örnek durumudur. Kardeş satırları önce yazıldığı için bu kural tutar.
  - Görev durum kümesi (`:335-337`) `StepRunId`'li görevlerde `Rejected` durumunu da kabul eder (adımı bitirmeyen ret, K-2 b).
  - `Approved` sayısı Approve satırı sayısına eşittir (bugünkü `:334`). `StepRunId`'li `Rejected` sayısı K-2 (b) satırı sayısına
    eşittir.
  - `decisionLogs` K-2'deki (a) ya da (b) türündendir. Açık görev yoktur (bugünkü kural).

#### 8.6.7 Aynı işlemde satır sırası (F-1, F-10)

Bir Platform işleminde birden çok günlük satırı yazılıyorsa sıra numaraları ardışıktır ve satırlar şu sırayla yazılır:

1. **Kardeş kapanış satırları.** Eylem `Cancel`, `ReasonCode` = `WORKFLOW_STEP_CLOSED`. Görev başına bir satır yazılır; sıra, görev
   kimliğinin ordinal sırasıdır. Aktör kararı veren kişidir; zaman aşımında `SystemActor`'dır. `IdempotencyKey` =
   `{anahtar}:closed:{görevId}`.
2. **Atlama satırları.** Eylem `StepSkipped`, tanım sırasıyla. `ApprovalTaskId` kararı tetikleyen görevdir. `IdempotencyKey` =
   `{anahtar}:skip:{aşama}/{adım}`. Bu biçim `ux_workflow_transition_logs_task_action_idempotency_active` ile çakışmaz.
3. **Karar satırı.** `Approve`, `Reject`, `Cancel` ya da `Timeout`.
4. **Sonraki adımın görev satırları.** Bugünkü `Start` + `next_step:` satırıdır (`WorkflowTaskTransitionSupport.cs:305-321`). Sonraki
   adım paralelse görev başına bir satır, görev sırasıyla yazılır.

Örneği bitiren işlemde 4. grup yoktur ve karar satırı son satırdır (K-1). Başlatmadaki sıra §8.5.1'dedir. Sıra numarası işlem içinde
okunur (§8.6.3). Bugünkü tek görevli yolda 1. ve 2. grup boştur; yol aynı satırları aynı sırayla yazmaya devam eder.

#### 8.6.8 Görev Merkezi ve geçiş kapısı

- **Görev Merkezi.** Her aday yalnız kendi görevini görür. Kapanan kardeş listeden düşer. Sayaç ve liste aynı kuraldan beslenir; D-29
  benzeri bir tutarsızlık olmamalıdır.
- **Geçiş kapısı.** Kapı (`EvaluateWorkflowTransitionGateHandler.cs:40-42`) PR #49'un dosyasıdır ve dokunulmaz. Örnek `Active` /
  `Escalated` olduğu sürece sonuç "blocked"dur; gerekçe kodu ilk açık görevden gelir.

### 8.7 Kiracı, port, rota

- Her okuma / yazma `TenantScopedEntity` depoları üzerinden `ITenantContext` ile sınırlıdır; başka kiracının görev / örnek kimliği 404
  (`NotFoundNonLeakage`), kiracı istekten alınmaz. `LineManagerResolver` başka kiracıda kimse döndürmez (`:42-49`); Auth çağrıları
  ortam kiracısıyla yapılır (`AuthServiceApprovalRoleDirectory.cs:33`, `:73`).
- Platform 5057; Web Gateway 5000 üzerinden. Soft delete: bu FU silme yolu eklemez.

## 9. Layout & Shell Contract

- `shell: none` — DL-1…DL-5 arka uçtur; Razor dosyası yoktur.
- DL-6 (isteğe bağlı, ayrı onay): mevcut tasarım ekranı `frontend/Diten.Web/Views/Platform/Workflow/Designer.cshtml`; ölçüm:
  `Layout = "_LayoutTenantShell"` (`Designer.cshtml:7`; `VisualDesigner.cshtml:7`, `Index.cshtml:8` de aynı). DL-6'da dokunulan her
  `Views/Platform/Workflow/*.cshtml` dosyasında `Layout = "_LayoutTenantShell"` AÇIKÇA yazılı kalır (AC-38). `_ViewStart.cshtml`
  değişmez.

## 10. Backend File Convention

Ebeveyn §6 aynen (Golden Reference eylem tabanlı biçim; `Handlers/CommandHandlers/` ve `Handlers/QueryHandlers/` ayrı; handler ve
validator adlarında `Command` / `Query` eki yok; tek dosyada tek public tür; `Response<T>`). Yeni komut / sorgu / handler yok. Yeni
yardımcılar `Features/Workflow/Services/` altında, `internal sealed`. Yeni enum `Domain/Enums/Workflow/` altında tek dosya.

## 11. Frontend File Contract

DL-1…DL-5: frontend dosyası yok. DL-6 (isteğe bağlı): yalnız mevcut dosyalar (`Designer.cshtml`, `designer-page.js`, `WorkflowIndex`
resx); yeni sayfa, DataTable ya da partial yok → `golden_reference: none`, `data_mode` uygulanmaz.

## 12. Validation Rules

| Alan | Zorunlu | Kural | Hata |
|---|---|---|---|
| `SchemaVersion` (yayın) | Evet | bugünkü kural (boş değil, ≤ 32); v2 için tam metin (§8.1) | 400 |
| Tanım v2 alanları | — | §8.1 kapalı küme; tür `approval`; `assignment.mode` `candidate_principals`; önekler | 400 `WORKFLOW_DEFINITION_SCHEMA_INVALID` + JSON yolu |
| `manager:requester:{n}` | — | n tam sayı, 1…3 (CT önerisi) | 400 |
| `role:{kod}` | — | boş değil, Auth'ta çözülür; `all/quorum` ile aynı adımda değil | 400 / 503 |
| `decision.mode` / `decision.quorum` | — | `all`, `any` ya da `quorum`; `quorum` için 2 ≤ n ≤ 32 (CT önerisi üst sınır) | 400 |
| `when` | — | §8.5 biçimi; `op` listesi; `in` için 1…32 değer; `amount` için `currency` zorunlu | 400 |
| `context.amount.value` | koşul okuyorsa | ondalık metin, ≤ 18 basamak / 4 ondalık | 400 `WORKFLOW_CONTEXT_INVALID` |
| `context.amount.currency` | tutar varsa | ISO 4217, 3 büyük harf; koşulla aynı | 400 `WORKFLOW_CONTEXT_CURRENCY_MISMATCH` |
| `context.attributes` | Hayır | ≤ 32 anahtar, anahtar deseni, metin ≤ 256 | 400 |
| `context` (tamamı) | Hayır | ≤ 8 KB kanonik | 400 |
| v2 adım aday listesi | Evet (v2) | en az bir belirteç; `decision` ile `role:` birlikte değil (T-16) | 400 `WORKFLOW_DEFINITION_SCHEMA_INVALID` |
| `sla.escalationPrincipalIds` (v2) | — | yalnız `user:` / `position:` (F-5) | 400 `WORKFLOW_DEFINITION_SCHEMA_INVALID` |
| `decision.quorum` (statik) | — | adımın bütün belirteçleri `user:` ise n ≤ tekil kullanıcı sayısı (F-15); öteki belirteçlerde çalışma zamanında 409 | 400 / 409 |
| `when` + genel başlatma | — | etkin v2 sürümünde `when` varsa genel başlatma reddedilir (AA-14) | 400 `WORKFLOW_CONDITION_REQUIRES_TRUSTED_START` |

İlişkili kontroller: koşulun okuduğu her alan güvenilir başlatmada bağlamda olmalı (T-6, AA-14); v1 tanımla gelen `context` kabul edilir, saklanır ve
parmak izine girer ama yönlendirmeyi etkilemez (CT önerisi; reddetme seçeneği T-6).

## 13. Failure Path to Verify

- **Tanınmayan alan / tür / önek (v2 yayını):** 400 `WORKFLOW_DEFINITION_SCHEMA_INVALID`, yanıtta JSON yolu; sürüm satırı yok.
- **v1 yayını tanınmayan alanla:** 200, bugünkü gibi (geri uyum).
- **Yöneticisi olmayan başlatan (kök boş):** 409 `WORKFLOW_NO_ELIGIBLE_APPROVER`; örnek, görev, günlük yok.
- **Org şemasında döngü:** döngüde ya da ilk 32 üst koltuk boşsa durur, 409; sonsuz döngü yok.
- **Rolden çıkarılan onaycı:** 403 `WORKFLOW_ACTOR_DENIED`; görev açık kalır.
- **Auth erişilemez (karar anı):** 403, hiçbir şey yazılmaz. (Yayında: 503, sürüm yok.)
- **Başlatan rol üyesi onaylıyor:** 409 `SOD_VIOLATION`.
- **Para birimi uyuşmazlığı:** 400 `WORKFLOW_CONTEXT_CURRENCY_MISMATCH`; hiçbir şey yazılmaz.
- **Hiçbir adım uygulanmıyor:** 409 `WORKFLOW_NO_APPLICABLE_STEP`.
- **Aynı anahtar, farklı bağlam:** 409 `WORKFLOW_INSTANCE_START_CONFLICT`; ikinci örnek yok.
- **Eşzamanlılık (quorum):** iki eşzamanlı onay → ikisi sayılır, adım bir kez ilerler; yeniden deneme bitince 409
  `WORKFLOW_TRANSITION_CONFLICT`, sessiz üzerine yazma yok.
- **Kapanmış kardeş görevde karar:** 409 `WORKFLOW_TASK_INVALID_STATE` (bugünkü kapalı görev kuralı).
- **Başka kiracının görev / örnek kimliği:** 404, üst veri sızmaz.
- **Yetkisiz aktör (izin yok):** 403 (`[HasPermission]`, değişmez).
- **Genel başlatma + `when` içeren tanım (AA-14):** 400 `WORKFLOW_CONDITION_REQUIRES_TRUSTED_START`; örnek, görev, günlük yok.
- **Hiçbir adım uygulanmıyor (güvenilir başlatma):** 409 rezervasyondan önce; tekrar aynı 409 (§8.5.1).
- **Paralel yarışı kaybeden:** yeniden deneme; 503 ya da 500 yok; 3 denemeden sonra 409 `WORKFLOW_TRANSITION_CONFLICT` (§8.6.3).
- **Guid olmayan aktör rol adımında (F-14):** Auth'a sorulmadan 403.
- **Rol silinip aynı adla yeniden oluşturuldu (F-14):** anlık görüntüdeki `RoleId` eskir, herkes 403 alır; SLA / zaman aşımı ya da
  iptal + yeniden başlatma (açık kabul).
- **Quorum için yeterli kişi yok (F-15):** yalnız `user:` belirteçli adımda yayında 400; öteki adımlarda her başlatmada 409, güvenilir
  tüketicide kalıcı (açık kabul; çare yeni sürüm).
- **Paralel adımda zaman aşımı:** örnek `TimedOut` olur, açık kardeşler kapanır (T-14 önerisi, §8.6.4).
- **Eskalasyon adayı kardeş görevin sahibi (F-8):** o kişi çıkarılır; kimse kalmazsa görev park edilir, eskalasyon yazılmaz.
- **Paralel görev aynı adımdaki görev sahibine delege ediliyor:** 409 `WORKFLOW_STEP_DUPLICATE_APPROVER`.
- **Güvenilir iptal, bilinen görev karara bağlanmış (paralel):** preflight 404, iptal 409 (sınırlama, §8.6.5).

## 14. Authorization Convention

- Policy: mevcut `WorkflowDefinitionsController` `[Authorize]` + eylem başına `[HasPermission]` (ebeveyn §8). Güvenilir başlatma mevcut
  iç politika (`TrustedWorkflowStartAuthorizationOptions`).
- Yeni izin anahtarı **yok**. Kullanılanlar (PKS-001, değişmez): `platform.workflow.definitions.publish`,
  `platform.workflow.instances.start`, `platform.workflow.instances.view`, `platform.workflow.tasks.approve`, `.reject`, `.delegate`,
  `.request-info`, `.cancel`, `platform.workflow.escalations.run`.
- Aktör: `tenant_user` (çalışma anahtarları kiracı API izinleri, ebeveyn WP-0023-FX notu), güvenilir servis istemcisi (iç uç).
- İzin karar yetkisi vermez: izin "bu eylemi deneyebilir" der; "bu görevde karar verebilir" anlık görüntü (kullanıcı / koltuk /
  yönetici) ya da canlı rol üyeliğiyle verilir (§8.4).

## 15. Gateway / API Routing Decision

Karar: Gateway değişikliği **gereksiz**. Yeni uç yok; değişen yalnız mevcut uçların gövdesi (eklemeli alan) ve davranışı. Güvenilir
başlatma iç ucu Gateway'den geçmez (ölçüm: `api/internal/v1/...` rotası; Gateway kaydı ölçülmedi, değişmediği için gerekmez). DL-6 yeni
bir arama ucu isterse (ör. rol listesi) ayrı integration-agent görevi olur; CT önerisi: istemez (rol kodu serbest metin, yayında
doğrulanır).

## 16. Acceptance Criteria

Ortak kurallar:

- Her AC gerçek handler ve gerçek depo yoluyla ölçülür. Sahte depo kanıt değildir. Eşzamanlılık ve işlem AC'leri gerçek Mongo replika
  kümesinde koşar.
- Her zorunlu AC'de bir **Sabotaj** ya da **Ölçüm** satırı vardır (r2, F-11).
  - Sabotaj, kuralı bozan tek bir geçici değişikliktir. Test kırmızıya dönmezse AC geçmemiştir.
  - Ölçüm, sabotajın anlamsız olduğu yerde ölçülen değeri ve yöntemi yazar.
- Sabotajlar üretim kodunda yapılır ve geri alınır. Tüketilen dosyalara (`LineManagerResolver.cs`,
  `AuthServiceApprovalRoleDirectory.cs`) yapılan sabotaj da geçicidir; kalıcı değişiklik değildir.

**DL-1 — şema v2 + bağlam**

- [ ] AC-1 (zorunlu) — v1 değişmeden çalışır.
  - Mevcut Workflow testleri değiştirilmeden yeşil kalır.
  - `SchemaVersion = "1.0"` ve `workflow_schema_v1` ile yayımlanan tanım (tanınmayan alan dahil) 200 alır. Başlatma, onay, ret ve
    sonraki adım bugünkü sonucu verir.
  - Ekler (F-5):
    - (a) v1 tanım, adımda aday yok, istekte aday `role:ops` → anlık görüntü bugünkü gibi çıplak `role:ops` metnini taşır ve hiçbir rol
      sorgusu yapılmaz (sahte Auth işleyicisi çağrı sayısı 0).
    - (b) v1 tanımın eskalasyon kuralında aday `manager:requester` → bugünkü gibi metin olarak kalır, yönetici zinciri çözülmez.
    - (c) v2 tanımla başlatmada istekteki `candidatePrincipalIds` görev adaylarını değiştirmez.
  - Sabotaj **S-1:** v2 katı doğrulayıcıyı v1 yayınına da uygula → v1 tanınmayan alan testi kırmızı.
  - Sabotaj **S-1b:** çözücüde önek yorumunu dil parametresinden bağımsız yap → (a) ve (b) kırmızı.
- [ ] AC-2 (zorunlu) — v2 tanımda aşağıdakilerin her biri 400 `WORKFLOW_DEFINITION_SCHEMA_INVALID` alır; yanıtta JSON yolu bulunur ve
  sürüm satırı yazılmaz:
  - kökte, aşamada, adımda, `assignment`, `requirements`, `sla`, `decision` ve `when` içinde tanınmayan alan;
  - `approval` dışında bir `type`; bilinmeyen önek; çıplak kimlik;
  - adayı boş adım;
  - `sla.escalationPrincipalIds` içinde `role:` / `manager:` (F-5);
  - yalnız `user:` belirteçli adımda n'nin tekil kullanıcı sayısından büyük olması (F-15).
  - Sabotaj **S-2:** yayın doğrulamasını kapat → şema testi kırmızı.
- [ ] AC-3 (zorunlu) — Çalışma zamanı v2'yi yalnız `DefinitionSchemaLevel = 2`'den tanır. `SchemaVersion` metni v2 metnine eşit ama
  işaretsiz (eski) bir sürüm v1 gibi yürür.
  - Sabotaj **S-3:** çalışma zamanında metne göre karar ver → test kırmızı.
- [ ] AC-4 (zorunlu) — `POST api/v1/workflow/instances` ve güvenilir başlatma `context` alanını kabul eder.
  - §12 ihlalleri 400 `WORKFLOW_CONTEXT_INVALID` alır ve hiçbir şey yazılmaz (örnek / görev / günlük sayısı değişmez).
  - Geçerli bağlam örnekte kanonik biçimde ve özetiyle saklanır.
  - `GET instances/{id}` bağlam değerini döndürmez; yalnız özet ve anahtar adlarını döndürür (F-16).
  - Sabotaj **S-4:** kanonikleştirmede anahtar sıralamasını kaldır → aynı bağlamın farklı anahtar sırasıyla gelen iki isteği farklı
    özet üretir; test kırmızı.
- [ ] AC-5 (zorunlu) — Bağlamsız başlatmanın iki parmak izi bugünkü değerlerle bayt bayt aynıdır. Sabit beklenen değerli test, genel ve
  güvenilir yol için ayrı ayrı.
  - Sabotaj **S-5:** bağlamsız istekte de yeni etiketi kullan → sabit değer testi kırmızı.
- [ ] AC-6 (zorunlu) — Genel ve güvenilir yolda ayrı ayrı:
  - aynı anahtar + aynı bağlam → 200 tekrar (`idempotentReplay = true`), ikinci örnek yok;
  - aynı anahtar + farklı bağlam (tutar, para birimi ya da öznitelik) → 409 `WORKFLOW_INSTANCE_START_CONFLICT`, ikinci örnek yok.
  - Sabotaj **S-6:** bağlamı parmak izinden çıkar → tekrar testi kırmızı.
- [ ] AC-7 (zorunlu) — Bağlam değişmez.
  - Başlatma dışındaki hiçbir yazma yolu `RoutingContext` / `RoutingContextHash` yazmaz. Mimari testi: alanın atandığı tek yer
    başlatmadır.
  - Onay, ret ve eskalasyon sonrasında değer aynı kalır.
  - Sabotaj **S-7:** onay yolunda bağlama yaz → test kırmızı.
- [ ] AC-8 (zorunlu) — Güvenilir tüketici sözleşmesi eklemelidir: `context` göndermeyen mevcut taşıma isteği aynen bağlanır ve aynı yanıtı
  alır (sözleşme testi). Paralel adım ekleri AC-8b'dedir (DL-5).
  - Sabotaj **S-8:** taşıma modelinde `Context`'i zorunlu yap → eski istek testi kırmızı.
- [ ] AC-9 (zorunlu; T-9 kararı "evet" ise) — Yayın merkezi denetime yazar.
  - `workflow.definition.published` olayı `audit_events`'e düşer: TemplateId, VersionNumber, SchemaVersion, tanım özeti; tanım JSON'u
    yok.
  - `PublishWorkflowDefinitionCommand` "Bilinen borç" listesinden çıkar ve defter testi yeşil kalır.
  - T-9 "hayır" ise AC-9 düşmez; bunun yerine "Bilinen borç" satırının kaldığı kanıtlanır.
  - Sabotaj **S-9:** olay yazımını kaldır → denetim testi kırmızı.

**DL-2 — `manager:requester[:n]`**

- [ ] AC-10 (zorunlu) — `manager:requester` adımı, başlatanın birincil koltuğunun `ReportsToPositionId` sahiplerine görev açar.
  - Koltuk boşsa bir üst dolu koltuğa gider (`ManagerResolution = ManagerChain`).
  - Başlatan aday listesinde yer almaz.
  - Sabotaj **S-10:** çözümde `ReportsToPositionId` yerine kişinin kendi koltuğunu kullan → test kırmızı.
- [ ] AC-11 (zorunlu) — Doğrudan üst koltuk boş, iki üstteki dolu → onaycı iki üstteki koltuğun sahibidir.
  - Sabotaj **S-11:** boş koltukta yukarı çıkmayı kaldır (ilk seviyede dur) → test kırmızı.
- [ ] AC-12 (zorunlu) — Kökte kimse yoksa (ya da birincil koltuk yoksa) başlatma 409 `WORKFLOW_NO_ELIGIBLE_APPROVER` alır; örnek, görev ve
  günlük yazılmaz.
  - Güvenilir başlatmada 409 **rezervasyondan önce** döner: idempotency anahtarıyla örnek okunduğunda sonuç yoktur (F-10).
  - Aynı durum ara adımda: onay 409 alır, adım ilerlemez.
  - Sabotaj **S-12:** kök-boş denetimini rezervasyondan sonraya taşı → "örnek yok" testi kırmızı.
- [ ] AC-13 (zorunlu) — Org şemasında döngü (A → B → A) varsa çözüm sonlanır ve 409 döner.
  - "İlk 32 üst koltuk boş, 33. dolu" → 409 (döngü yalnız 32 üst koltuğa bakar, `LineManagerResolver.cs:21`, `:66`).
  - Sınır: "31 boş, 32. dolu" → 32. koltuğun sahibi adaydır.
  - Sabotaj **S-13:** ziyaret kontrolünü kaldır → test zaman aşımıyla kırmızı.
  - Sabotaj **S-13b:** `MaxChainDepth`'i 33 yap → "33. dolu" testi kırmızı.
- [ ] AC-14 (zorunlu; T-3'e bağlı, F-13)
  - T-3 "evet" ise: `manager:requester:2` ikinci dolu seviyeyi verir; `:0`, `:4` ve `:x` yayında 400 alır.
  - T-3 "hayır" ise: `:2` ve `:3` yayında 400 alır; yalnız n = 1 ölçülür.
  - Sabotaj **S-14:** seviye sayacını bir azalt → test kırmızı.
- [ ] AC-15 (zorunlu) — Başlatan kendi zincirinde (kendini raporlayan koltuk) atlanır.
  - Sabotaj **S-15:** başlatan dışlamasını kaldır → SoD testi kırmızı.
- [ ] AC-16 (zorunlu) — Başka kiracının koltuğu ya da kullanıcısı hiçbir zaman aday olmaz (iki kiracılı Mongo testi).
  - Sabotaj **S-16:** `LineManagerResolver`'daki kiracı korumasını (`:42-49`) kaldır → test kırmızı.

**DL-3 — `role:{kod}`**

- [ ] AC-17 (zorunlu) — Yayında:
  - bilinmeyen rol 400 `WORKFLOW_DEFINITION_ROLE_UNKNOWN` alır;
  - Auth erişilemezse 503 (T-2 "evet" ise) ya da 400 (T-2 "hayır" ise) döner;
  - `role:` ile `decision` aynı adımda yazılırsa 400 alır (T-16).
  - Sabotaj **S-17:** yayında rol çözümünü atla → bilinmeyen rol testi kırmızı.
- [ ] AC-18 (zorunlu) — Rol üyesi (başlatan değil) onaylar → 200, adım ilerler. Üye olmayan → 403 `WORKFLOW_ACTOR_DENIED`, görev açık
  kalır.
  - Sabotaj **S-18:** rol kontrolünü her zaman `true` döndür → üyelik testi kırmızı.
- [ ] AC-19 (zorunlu) — Görev açıldıktan sonra rolden çıkarılan kişi onay, ret, delege ya da bilgi iste denediğinde 403 alır; hiçbir şey
  yazılmaz (karar anında canlı denetim, U-2).
  - Sabotaj **S-19:** rol denetimini yalnız onayda çağır (ret / delege / bilgi iste yolunda atla) → üç eylemin testi kırmızı.
- [ ] AC-20 (zorunlu) — Auth karar anında erişilemezse 403 döner, hiçbir şey yazılmaz (sahte HTTP işleyicisiyle hata).
  - Sabotaj **S-20:** `UserHasRoleAsync` hata dalında (`AuthServiceApprovalRoleDirectory.cs:89-105`) `false` yerine `true` döndür →
    test kırmızı.
- [ ] AC-21 (zorunlu) — Başlatan rol üyesiyse onay 409 `SOD_VIOLATION` alır.
  - Sabotaj **S-21:** rol yolunda SoD kontrolünü atla → test kırmızı.
- [ ] AC-22 (zorunlu) — `tasks/mine` ve Görev Merkezi rol görevini rol sahibine listeler, olmayana listelemez. Listedeki görevin düğmeleri
  karar kuralıyla aynı kaynaktan gelir.
  - Ölçüm: listeleme sırasında sahte Auth işleyicisine çağrı sayısı 0'dır (görev başına çağrı yok, F-7).
  - Sabotaj **S-22:** rol kimliği eşleşmesini kaldır → rol sahibi testi kırmızı.
- [ ] AC-46 (zorunlu, F-7 / F-14) — Yalnız rolden oluşan adım:
  - görev açılır; aday sayısı korumaları reddetmez;
  - anlık görüntüde `CandidatePrincipalIds` boştur, `RoleTokens` doludur, `ResolvedPrincipalId` = `AssigneeRef` = `role:{RoleId}`;
  - aktör kimliği tam olarak `role:{RoleId}` metni olsa bile 403 alır;
  - Guid olmayan aktör Auth'a sorulmadan 403 alır.
  - Karışık adım (kullanıcı + rol): kullanıcı aday listeden karar verir, öteki aktör için rol canlı sorulur.
  - Rol adım açılırken çözülmezse 409 `WORKFLOW_NO_ELIGIBLE_APPROVER`.
  - Sabotaj **S-46:** `DecidingPrincipals` rol görevinde `ResolvedPrincipalId`'ye geri düşsün → `role:` metinli aktör testi kırmızı.

**DL-4 — `when` koşulu**

- [ ] AC-23 (zorunlu) — `when: amount gte 5000 EUR` koşullu Finans adımı, güvenilir başlatmada:
  - 4.999,99 € → adım atlanır; geçmişte `StepSkipped` satırı (`step_skipped:condition:{stage}/{step}`) görünür;
  - 5.000,00 € → Finans adımı açılır.
  - Sabotaj **S-23:** koşulu ters çevir → eşik testi kırmızı.
- [ ] AC-24 (zorunlu) — `gt`, `gte`, `lt`, `lte`, `eq` ve `in` her biri sınırın iki yanında ölçülür. Ondalık karşılaştırma tamdır
  (4999.9999 < 5000); kayan nokta yok.
  - Sabotaj **S-24:** `gte`'yi `gt` olarak uygula → sınır testi kırmızı.
- [ ] AC-25 (zorunlu) — USD bağlamı + EUR koşulu → 400 `WORKFLOW_CONTEXT_CURRENCY_MISMATCH`, hiçbir şey yazılmaz; çeviri yapılmaz.
  - Sabotaj **S-25:** para birimi denetimini kaldır → test kırmızı (örnek yazılır).
- [ ] AC-26 (zorunlu) — Koşulun okuduğu alan bağlamda yoksa 400 (T-6 kararına göre). Hiçbir adım uygulanmıyorsa 409
  `WORKFLOW_NO_APPLICABLE_STEP`.
  - Sabotaj **S-26:** alan yokken adımı atla (400 yerine) → test kırmızı.
- [ ] AC-27 (zorunlu) — Atlama ve başlatma (F-10):
  - (a) **Ara adımda tek işlem.** Onay, atlama satırları ve sonraki görev tek işlemde yazılır. İşlem ortasında kesinti enjekte edilir:
    ya hepsi yazılır ya hiçbiri. Satır sırası §8.6.7'ye uyar.
  - (b) **Güvenilir başlatmada ilk adım atlanır.** `Start` sıra 1'dir; `StepSkipped` satırları 2'den başlar. İlk görev ilk uygulanabilir
    adımın görevidir; `CurrentStep` o adımdır. Kanıt sorgusu "henüz terminal değil" (tutarlı) döner; sonuç sorgusu ilk görevi döner.
  - (c) **Hiçbir adım uygulanmıyor.** 409 rezervasyondan önce döner; örnek belgesi yoktur; aynı anahtarın tekrarı aynı 409'u alır.
  - (d) **Kurtarma.** `StartLogPersisted` sonrasında kesilen başlatmanın tekrarı aynı kimliklerle tamamlanır; çift satır oluşmaz.
    Kapatılan başlatmanın geri çekme yolu bütün görevleri geri çeker.
  - Sabotaj **S-27a:** atlama satırını işlem dışında ayrı yaz → (a) kesinti testi kırmızı.
  - Sabotaj **S-27b:** koşul değerlendirmesini rezervasyondan sonraya taşı → (c) "örnek yok" testi kırmızı.
- [ ] AC-43 (zorunlu, AA-14 / F-2) — Genel başlatma + `when` içeren v2 tanım → 400 `WORKFLOW_CONDITION_REQUIRES_TRUSTED_START`; örnek,
  görev ve günlük yazılmaz.
  - Bağlamda tutar düşük, yüksek ya da hiç yok: üç durumda da aynı sonuç.
  - Aynı tanım güvenilir başlatmada değerlendirilir.
  - `when` içermeyen v2 tanım genel başlatmada çalışır.
  - Sabotaj **S-43:** genel başlatmadaki reddi kaldır → düşük tutarlı genel başlatma eşik adımını atlar; test kırmızı.

**DL-5 — paralel ve n'de m**

- [ ] AC-28 (zorunlu) — `decision.mode: all`, 3 aday → 3 görev açılır (aday başına, ayrı anlık görüntü, aynı `StepRunId`). 3 onaydan önce
  adım ilerlemez; 3. onayla tam bir sonraki görev açılır.
  - Sabotaj **S-28:** kota hesabında `StepQuorum` yerine 1 kullan → ilk onayda ilerler; test kırmızı.
- [ ] AC-29 (zorunlu, F-4) — `quorum: 2`, 3 aday. Gerçek Mongo replika kümesinde eşzamanlılık zorlanır.
  - İki eşzamanlı onay → ikisi de kayıtlı ve ikisi de 200 alır; adım tam bir kez ilerler (tek sonraki görev, tek atama satırı); 3. görev
    `Cancelled` / `WORKFLOW_STEP_CLOSED` olur.
  - Ekler:
    - (a) Kaybeden taraf 503 almaz.
    - (b) Zorlanan sıra numarası çakışması 500 vermez; yeniden denemeyle 200 döner.
    - (c) Üç denemenin üçünde de çakışma enjekte edilirse 409 `WORKFLOW_TRANSITION_CONFLICT` döner ve hiçbir şey yazılmaz.
    - (d) "İşlem kullanılamıyor" + ilerlemiş örnek sürümü yeni denemeye yol açar, 503'e değil.
  - Sabotaj **S-29:** örnek sürüm kontrolünü kaldır → yarış testi kırmızı.
  - Sabotaj **S-29b:** `AfterUnavailableAsync`'in örnek sürümü okumasını kaldır → (d) 503 ile kırmızı.
  - Sabotaj **S-29c:** sıra çift anahtar hatasını yeniden denemek yerine yukarı fırlat → (b) 500 ile kırmızı.
- [ ] AC-30 (zorunlu, AA-15) — `all` ve açık `any`:
  - `all`, 3 aday: tek ret → adım ve örnek `Rejected`; açık iki kardeş `Cancelled` / `WORKFLOW_STEP_CLOSED`; her biri için `Cancel`
    satırı ret satırından önce yazılır.
  - Açık `any`, 3 aday: 1. ret → örnek `Active`, iki görev açık; 2. ret → `Active`; 3. ret → `Rejected`.
  - `any`: ret ardından onay → adım ilerler; kalan kardeş kapanır.
  - `decision` yazılmamış adımda tek ret → `Rejected` (bugünkü davranış).
  - Sabotaj **S-30:** kardeş iptalini kaldır → test kırmızı.
  - Sabotaj **S-30b:** `any`'de ilk reti adım reddi say (veto) → test kırmızı.
- [ ] AC-31 (zorunlu, AA-15) — `quorum: 2`, 3 aday:
  - ret → `Active` (0 + 2 ≥ 2);
  - ikinci ret → `Rejected`, son açık kardeş `Cancelled`;
  - onay–ret–onay → adım ilerler;
  - onay–ret–ret → `Rejected` (1 + 0 < 2).
  - Sabotaj **S-31:** imkânsızlık koşulunu `A + O <= q` yap → onay–ret–onay testi kırmızı.
- [ ] AC-32 (zorunlu) — `decision` yazılmamış adım ve v1 adımı bugünkü gibi tek görev açar (v1 ile aynı sonuç).
  - Sabotaj **S-32:** `decision` yazılmamış adımda da aday başına görev aç → test kırmızı.
- [ ] AC-33 (zorunlu) — Görev Merkezi'nde her aday yalnız kendi paralel görevini görür; kapanan kardeş listeden düşer; sayaç = liste.
  - Sabotaj **S-33:** projeksiyonda kapalı kardeş filtresini kaldır → test kırmızı.
- [ ] AC-34 (zorunlu) — Görev başına SLA:
  - her paralel görev kendi `DueAt`'iyle bir kez eskale olur;
  - kapanmış kardeş hiç eskale olmaz;
  - tarama tekrarında çift eskalasyon olmaz.
  - Sabotaj **S-34:** taramanın durum filtresine `Cancelled`'ı ekle (kapalı kardeşi de tara) → test kırmızı.
- [ ] AC-35 (zorunlu) — Uygun aday < kota → 409 `WORKFLOW_NO_ELIGIBLE_APPROVER`. Aynı kişi iki belirteçten gelirse tek görev açılır.
  - Sabotaj **S-35:** tekilleştirmeyi kaldır → test kırmızı.
- [ ] AC-36 (zorunlu) — Paralel görev, aynı adım koşusunda görevi olan kişiye (aday ya da karar veren) devredilemez: 409
  `WORKFLOW_STEP_DUPLICATE_APPROVER`, hiçbir şey yazılmaz.
  - Sabotaj **S-36:** delege kısıtını kaldır → test kırmızı.
- [ ] AC-37 (zorunlu, F-1) — Güvenilir terminal karar kanıtı, paralel adımlı örnekte tutarlı yanıt verir. Hiçbir senaryo
  `WORKFLOW_TERMINAL_EVIDENCE_INCONSISTENT` almaz:
  - **Completed:** `quorum: 2` ile onay–ret–onay → onay kanıtı; terminal satır son.
  - **Rejected:** `all` ile tek ret; `quorum: 2` ile iki ret → ret kanıtı.
  - **Cancelled:** genel iptal ve güvenilir iptal → "karar olmadan kapandı".
  - **TimedOut** → "karar olmadan kapandı".
  - **Açık paralel örnek** (kısmi onay, adımı bitirmeyen ret, eskale kardeş) → "henüz terminal değil".
  - v1 kanıt testleri değişmeden yeşil kalır. Platform tarafındaki Treasury / MDM sözleşme testleri yeşil kalır.
  - Sabotaj **S-37a:** kardeş satırlarını karar satırından sonra yaz → Completed / Rejected / Cancelled / TimedOut kanıt testleri
    inconsistent ile kırmızı.
  - Sabotaj **S-37b:** K-2 (b)'yi kaldır → onay–ret–onay testi kırmızı.
  - Sabotaj **S-37c:** K-5'i `== 1` bırak → açık paralel test kırmızı.
- [ ] AC-8b (zorunlu, F-6) — Paralel ilk adımlı güvenilir başlatma:
  - Yanıt biçimi aynıdır. `ApprovalTaskId` = `InitialApprovalTaskId` = ordinal sıradaki ilk adayın görevi. Sonuç sorgusu aynı görevi
    döner. Tekrar aynı yanıtı alır.
  - İlk görev açıkken güvenilir iptal: bütün açık kardeşler ve örnek tek işlemde kapanır; satır sırası §8.6.7'ye uyar; kanıt "karar
    olmadan kapandı" döner.
  - İlk görev karara bağlanmışken preflight 404, iptal 409 alır (sınırlama, §8.6.5).
  - Bir kardeş eskale olmuşsa preflight 404 alır.
  - Sabotaj **S-8b:** güvenilir iptalde kardeş kapanışını kaldır → kanıt testi inconsistent ile kırmızı.
- [ ] AC-44 (zorunlu, F-3; T-14 önerisi) — Paralel adımda bir görev zaman aşımına uğrar:
  - örnek `TimedOut` olur;
  - açık kardeşler aynı işlemde `Cancelled` / `WORKFLOW_STEP_CLOSED` olur; satırları `Timeout` satırından önce yazılır;
  - sonraki tarama açık kardeş bulmaz;
  - kanıt "karar olmadan kapandı" döner.
  - Sabotaj **S-44:** zaman aşımında kardeş kapanışını kaldır → kanıt ve "açık kardeş yok" testleri kırmızı.
- [ ] AC-45 (zorunlu, F-8) — `quorum: 2`, görevler T1 / T2 / T3; T1 eskale olur:
  - eskalasyon adayları {X (T2'nin adayı), Y} → yeni aday yalnız Y olur;
  - adaylar yalnız {X} → eskalasyon yazılmaz, görev park edilir (`WORKFLOW_NO_ELIGIBLE_APPROVER`);
  - T3'ü onaylamış Z de çıkarılır;
  - örnek durumu §8.6.4 kuralına uyar.
  - Sabotaj **S-45:** kısıtı kaldır → X aynı adımda iki görevin sahibi olur; test kırmızı.

**DL-6 — tasarım ekranı (isteğe bağlı)**

- [ ] AC-38 (isteğe bağlı) — Dokunulan `Views/Platform/Workflow/*.cshtml` dosyalarında `Layout = "_LayoutTenantShell"` açıkça yazılıdır.
  Tasarım ekranı `decision`, `when`, `role:` ve `manager:` alanlarını yazar ve v2 yayınında 400 alan yolu gösterir.
  - Ölçüm: dosya taraması ve ekran testi.
- [ ] AC-39 (isteğe bağlı) — Kullanıcıya görünen her yeni metin resx'ten gelir (en ve tr zorunlu; T-11); hardcoded metin yok.
  - Ölçüm: RESX parite testi.

**Ortak**

- [ ] AC-40 (zorunlu) — Kiracılar arası: başka kiracının görev / örnek kimliğiyle yapılan her eylem ve okuma 404 alır; üst veri sızmaz.
  Her dilim bunu kendi testinde ölçer.
  - Sabotaj **S-40:** kardeş görev okumasını kiracısız sorguyla yap → başka kiracı testi kırmızı.
- [ ] AC-41 (zorunlu) — Denetim:
  - §21 tablosundaki her komut kendi izinde satır üretir;
  - atlama ve kardeş iptali geçiş günlüğünde (`GET instances/{id}/history`) görünür; `StepSkipped` → `"step-skipped"` (F-12);
  - denetim ve günlük satırlarında bağlam değeri yoktur.
  - Sabotaj **S-41:** günlüğe bağlam değeri yaz → "bağlam değeri yok" testi kırmızı.
- [ ] AC-42 (zorunlu) — Yeni izin anahtarı yok; `[HasPermission]` öznitelikleri değişmez.
  - Ölçüm: mimari / izin testi yeşil; izin anahtarı listesinin farkı boş.

## 17. Test Expectations

- **Birim.** v2 doğrulayıcı (alan başına olumsuz durum), koşul değerlendirici (op × sınır), bağlam kanonikleştirme ve özet, sabit parmak
  izi, sayım kuralı (A / O / q tablosu), kanıt kuralları K-1…K-6.
- **Gerçek Mongo replika kümesi (işlem ve yarış).** AC-6, AC-8b, AC-12, AC-27, AC-29, AC-30, AC-31, AC-34, AC-37, AC-40, AC-44, AC-45.
  Platform'da makine çapında Mongo kilidi vardır; iki Platform koşusu aynı anda yapılmaz (bilinen ortam kuralı).
- **HTTP düzeyi.** AC-2, AC-4, AC-17…AC-20, AC-43, AC-46 (gerçek `Program` sunucusu, sahte Auth HTTP işleyicisi).
- **Mimari.** AC-7 (bağlam tek yazıcı), AC-42 (izin), denetim defteri testi (AC-9).
- **Sabotaj kanıtı.** Her biri ayrı koşu, kırmızı TRX ve geri alma ile: S-1, S-1b, S-2…S-9, S-8b, S-10…S-16, S-13b, S-17…S-22, S-23…S-26,
  S-27a, S-27b, S-28, S-29, S-29b, S-29c, S-30, S-30b, S-31…S-36, S-37a, S-37b, S-37c, S-40, S-41, S-43, S-44, S-45, S-46. Yalnız
  ölçümle kapanan AC'ler: AC-38, AC-39, AC-42.
- **Tam Platform paketi** (filtre yok): taban koşusu ve son koşu. Parmak izi `check` sonucu BİLİNEN=0 YENİ=0 (§17 DL-2 işçi raporu
  biçimi).
- **Build.** `Diten.Platform` çözümü. DL-6'da `frontend/Diten.Web` + vitest ve RESX paritesi.
- **Kanıt seviyesi E4:** kalıcılık, RBAC, kiracı, denetim, hata yolları (`docs/guides/operations/control-tower-operating-card.md:691`).
- Bu oturumda **hiçbir test ve build koşulmadı** (görev kuralı).

## 18. Ready-for-dev Checklist

- [ ] Golden Reference uygulanmaz (`shell: none`, DataTable yok); ebeveyn §6 dosya biçimi okundu.
- [ ] Frontmatter zorunlu alanları dolu (service, shell, golden_reference, entity_base, risk, risk_reason).
- [ ] Layout & Shell Contract: DL-6 için `_LayoutTenantShell` açıkça yazılı.
- [ ] Backend File Convention ebeveynle aynı.
- [ ] Validation Rules her alan için yazılı.
- [ ] Failure Path ≥ 4 senaryo (duplicate = aynı anahtar farklı bağlam, missing, unauthorized, concurrency).
- [ ] Authorization: izin listesi + policy + aktör; yeni anahtar yok.
- [ ] Gateway kararı açık (gereksiz).
- [ ] Lookup kararı: yeni Platform lookup anahtarı yok; DL-6'da rol listesi araması yok (AA-16).
- [ ] AC'ler test edilebilir. r2 durumu: AC-1…AC-46 ve AC-8b'den zorunlu olan 45 AC'nin her birinde **Sabotaj** ya da **Ölçüm** satırı
      var (§16). Sabotajsız, yalnız ölçümle kapanan zorunlu AC: AC-42. r1'deki "her zorunlu AC'nin sabotajı ya da ölçümü yazılı" iddiası
      yanlıştı (F-11) ve düzeltildi.
- [ ] Audited Events her yazma komutunu tam bir kez içeriyor.
- [ ] §25 açık kararları: T-1, T-13 ve T-15 kapandı (AA-16, AA-15, AA-14). Kalanlar §24'teki dilim kapısında kapanır.
- [ ] WF-S17-DL2 kabul kaydı kapandı (T-10).
- [ ] r2 için CT-APR-02 bağımsız inceleme + CT-APR-01 onay satırı (HIGH, yazan ≠ onaylayan).
- [ ] Sayfa yardımı ve tur: §26.

## 19. Implementation Notes

### 19.1 Okunan kaynaklar (bu oturum; kod origin/main `7eb4c8354`, çalışma ağacı `c667a9e51`)

`AGENTS.md` çekirdeği (`.claude/rules/agents-core.md`), `.antigravity/rules/module-pack-standard.md`, sahip kararları
`ct-owner-decisions-2026-12-02-03.md`, düzeltme planı D-27, ana paket MOD-0023 (§1–§12, §16, §17 başı, Teslim dilimleri), iş kuyruğu
`CT-QUEUE.tsv`, `approvals.tsv` (MOD-0023 satırları), `approvers.tsv`, `audit-ledger/Diten.Platform.md`, CONTRACT §3.2, işletme kartı E4
satırı, `MOD-0181-FU01` (biçim emsali), WF-S17-DL2 işçi raporu başı. Kod: §19.2'deki dosyalar `git show origin/main:<yol>` ile.

**r2 (2026-12-02) için ek okunanlar.**

- Belgeler: bağımsız inceleme `docs/records/reviews/MOD-0023/2026-12-02-2a305583.md`; sahip kararları
  `ct-owner-decisions-2026-12-02-04.md` (AA-14…AA-16) ve `ct-owner-decisions-2026-12-02-03.md:9-14` (U-1…U-6).
- Kod (origin/main `7eb4c8354`, `git show` ile):
  - `GetTrustedWorkflowTerminalDecisionEvidenceHandler.cs` (tamamı);
  - `WorkflowTerminalTransitionWriter.cs` (`:1-60`, `:200-420`, `:489-490`);
  - `WorkflowTaskTransitionSupport.cs` (`:120-420`, `:629-700`, `:894-955`);
  - `StartWorkflowInstanceHandler.cs` (`:120-520`, `:730-811`);
  - `WorkflowInstanceStartCoordinator.cs` (`:100-440`, `:730-760`, `:853-864`);
  - `RunWorkflowEscalationsHandler.cs` (`:150-470`);
  - `TrustedWorkflowCancellationCoordinator.cs` (`:1-200`, `:319-345`) ve `GetTrustedWorkflowCancellationPreflightHandler.cs`;
  - `GetTrustedWorkflowStartResultHandler.cs` (`:60-95`);
  - `WorkflowCandidateResolver.cs`, `GetMyWorkflowTasksHandler.cs`, `GetWorkflowInstanceHistoryHandler.cs` (`:125-145`);
  - `LineManagerResolver.cs` (`:60-91`), `AuthServiceApprovalRoleDirectory.cs` (`:60-110`);
  - `ICurrentUserContext.cs`, `WorkAggregationModels.cs` (`:1440-1465`), `WorkflowTransitionAction.cs`;
  - `IWorkflowRepositories.cs` (imza satırları), `PlatformSchemaManifest.WorkflowWorkCenter.cs` (`:200-228`);
  - `tests/architecture/audit-ledger/Diten.Platform.md` (iz satırları).

### 19.2 Ölçülen gerçekler (origin/main `7eb4c8354`)

- `WorkflowDefinitionRuntimePlan.cs`: `stages[].steps[]` düz listeye açılır (`:43-89`); `type` okunur (`:63`), `StepType` yalnız kayıtta
  bildirilir (`:10`), depoda başka kullanımı yok (`git grep StepType` → tek satır); aday yalnız `assignment.candidatePrincipalIds`
  (`:154-170`); geçersiz JSON → boş plan (`:93-96`).
- `WorkflowCandidateResolver.cs`: önekler `user:`, `position:` (`:26-27`), diğer her şey çıplak kimlik (`:63`); `role:` / `manager:` yok.
- `WorkflowTaskTransitionSupport.cs`: aday değilse 403 (`:136-143`), başlatan onaylayamaz 409 (`:150-157`), sonraki adımın adayları
  başlatansız boşsa 409 `WORKFLOW_NO_ELIGIBLE_APPROVER` (`:216-227`), tek sonraki görev = ilk aday (`:246`), sonraki adım = sıradaki indeks
  (`:349-376`), ret örneği bitirir (`:230-233`), ara onay tek işlem (`:293-324`), iptal örneği `Cancelled` yapar (`:687-693`),
  "karar verebilen" listesi anlık görüntüden (`:903-908`).
- `WorkflowModels.cs:294-307` (`StartWorkflowInstanceRequest`) ve `:326-337` (`TrustedWorkflowStartRequest`): tutar / bağlam alanı yok;
  `StartWorkflowInstanceHandler.cs:129-138` ilk adımı plandan ya da istek adaylarından alır.
- Parmak izleri: genel `StartWorkflowInstanceHandler.cs:767-789`, güvenilir `WorkflowInstanceStartCoordinator.cs:697-791`.
- `PublishWorkflowDefinitionHandler.cs:61-72`: yalnız JSON ayrıştırması denetlenir; imza adımı dışında alan denetimi yok (`:76-101`);
  `SchemaVersion` olduğu gibi saklanır (`:150`).
- Tasarım ekranı `assignment.mode: 'candidate_principals'` ve `schemaVersion: 'workflow_schema_v1'` yazar (`designer-page.js:242`, `:268`).
- Yapı taşları: `Position.ReportsToPositionId` (`Position.cs:10`); `LineManagerResolver` (`:21`, `:63-89`); `ApproverResolver.cs:58-88`;
  `IApprovalRoleDirectory.cs:3-12`; `AuthServiceApprovalRoleDirectory.cs:29-106`.
- Tek açık görev varsayımı: `GetTrustedWorkflowTerminalDecisionEvidenceHandler.cs:284`; `IApprovalTaskRepository.GetActiveByInstanceIdAsync`
  (`IWorkflowRepositories.cs:205`) geçiş kapısında (`EvaluateWorkflowTransitionGateHandler.cs:40-42`).
- Denetim: onay / ret / delege / bilgi iste / iptal komutları yol `a` (`ApproveWorkflowTaskCommand.cs:11-24` örneği); genel başlatma
  günlüğe `CreateAsync` ile yazar (`StartWorkflowInstanceHandler.cs:701`, iz `is-akisi-gecis-gunlugu`, yol c); güvenilir başlatma, güvenilir
  iptal ve eskalasyon "Dolaylı" (origin/main `audit-ledger/Diten.Platform.md:47-49`); `PublishWorkflowDefinitionCommand` "Bilinen borç"ta
  (origin/main `audit-ledger/Diten.Platform.md:130`).
- PR #49 açık (`gh pr view 49`: OPEN, `feature/pss/mod-0023-fu01-global-object-transition-gate-support`); dosyaları arasında
  `EvaluateWorkflowTransitionGateHandler.cs` ve `WorkflowModels.cs` var. FU05 `WorkflowModels.cs`'i değiştirir → PR #49 ileride
  birleşirse çatışma onun tarafında çözülür (U-6: FU05 onu beklemez).
- Tasarım ekranları `_LayoutTenantShell` kullanır (`Designer.cshtml:7`) ve `WorkflowIndex` resx'i 7 dildedir (`Resources/Views/Platform/Workflow/WorkflowIndex.{ar,en,es,fr,ru,tr,zh}.resx`).

- r2 ölçümleri (F-1…F-16 için):
  - Kanıt handler'ı:
    - terminal satır son kuralı `:135`;
    - önceki karar satırları yalnız Approve `:136-137`;
    - açık örnekte yalnız Approve `:271-272`, tam bir açık görev `:284`;
    - önceki onay `ToStatus = Active` `:364`;
    - kapalı örnek: görev kümesi `:335-337`, Approve sayısı `:334`, kapatan satır `MaxBy(SequenceNo)` `:341-347`;
    - "inconsistent" cevabının tüketici etkisi yorumu `:108-116`; bir kez yeniden okuma `:117-122`.
  - Ara onay: karar satırı + `Start` / `next_step:` satırı (`WorkflowTaskTransitionSupport.cs:300-322`). Sıra numarası işlem dışında
    okunuyor (`:285`, `:300`). Oturumlu sıra okuması var (`IWorkflowRepositories.cs:410`); güvenilir iptal onu kullanıyor
    (`TrustedWorkflowCancellationCoordinator.cs:147`).
  - `AfterUnavailableAsync` yalnız görev sürümüne bakıyor (`WorkflowTerminalTransitionWriter.cs:379-380`); 6 okuma × 100 ms
    (`:489-490`).
  - Günlük benzersiz indeksleri: sıra (`PlatformSchemaManifest.WorkflowWorkCenter.cs:208`) ve görev + eylem + anahtar (`:220`; yalnız
    `ApprovalTaskId` ve `IdempotencyKey` doluyken).
  - Eskalasyon: başlatan çıkarımı ve park yolu `RunWorkflowEscalationsHandler.cs:320-341`; zaman aşımında görev + örnek `TimedOut`
    `:288-293`; eskalasyon örneği `Escalated` yapıyor `:378`.
  - Güvenilir iptal / preflight tek görev ve iki sürüm istiyor, eskale görevi reddediyor (`TrustedWorkflowCancellationCoordinator.cs:52-54`,
    `:115-121`). Sonuç sorgusu `InitialApprovalTaskId` ve sıra 1'de `Start` satırı istiyor (`GetTrustedWorkflowStartResultHandler.cs:67-91`).
  - Genel başlatmanın tekrarı / kurtarması `GetFirstByInstanceIdAsync` kullanıyor (`StartWorkflowInstanceHandler.cs:386`, `:572`, `:739`).
    Güvenilir başlatma kontrol noktaları: `Reserved → … → StartLogPersisted → Completed` (`WorkflowInstanceStartCoordinator.cs:204`,
    `:347-443`).
  - Geçmiş eylem adı: `StepSkipped` için varsayılan dal `stepskipped` dönüyor (`GetWorkflowInstanceHistoryHandler.cs:129-141`).
  - `LineManagerResolver`: `MaxChainDepth = 32` (`:21`), döngü `depth = 1 … 32` (`:66`).
  - `UserHasRoleAsync` Guid istiyor, boş Guid'de `false` dönüyor (`AuthServiceApprovalRoleDirectory.cs:71-77`).
  - `WorkItemActor` (`WorkAggregationModels.cs:1448-1451`) ve `ICurrentUserContext` rol kimliği taşımıyor.
  - `WorkflowTransitionAction` son değeri `Cancel = 7`; `StepSkipped = 8` sona eklenebilir.

### 19.3 Ölçülmeyenler

- Üretim / dev veride `SchemaVersion` metinleri ve v2 metnine eşit eski satır olup olmadığı.
- (r2'de ölçüldü: `WorkItemActor` rol kimliği taşımıyor.) Rol kimliklerini aktöre taşımanın yükü ve sahipliği (T-12).
- Tüketicilerin (MDM, Treasury) "inconsistent" yanıtında kaydı gerçekten serbest bırakıp bırakmadığı. Bu yalnız kanıt handler'ının
  yorumundan biliniyor (`:108-116`); tüketici kodu okunmadı.
- `SlaEscalationRule` kaynağı (tanımın `sla` alanından mı üretiliyor).
- `ix_approval_tasks_tenant_instance_status`'un sayım okumasına yetip yetmediği.
- Güvenilir tüketicilerin (Treasury, MDM, TimeEntry, Tasks) 409 `WORKFLOW_NO_ELIGIBLE_APPROVER`'ı ve yeni 400 kodlarını nasıl işlediği
  (MDM'nin 409'u karantinaya aldığı yalnız koordinatör yorumundan, `WorkflowInstanceStartCoordinator.cs:739-741`).
- `GET instances/{id}/history` okuyan tüketicilerin yeni `StepSkipped` eylem değerine toleransı.
- Gateway'de `api/v1/workflow/**` kapsamı (değişiklik olmadığı için gerekmedi).
- RESX parite testinin Workflow resx'inde 7 dili zorunlu kılıp kılmadığı.
- Hiçbir build ve test koşulmadı.

### 19.4 Çıkarımlar

- Bugünkü çok adaylı adım zaten "any / ilk yanıtlayan" davranışıdır (`DecidingPrincipals`, `:903-908`); `any` modu yeni kod değil, ad
  verilmiş bugünkü davranıştır.
- Paralel sayımın doğal sıraya sokma noktası örnek belgesidir: her karar örneği günceller; sürüm kontrolü kaybedeni yeniden okumaya zorlar.

## 20. Follow-up Items

- Kaynak modüllerin tanımlarını v2'ye taşıması (D-27'yi doğuran süreçler: Procurement / Finans eşikleri) — her biri kendi paketiyle.
- Rol üyelerine bildirim (Auth üye listesi ucu gerekir — Auth sahibi Ali; bugün gerekmez).
- WF-TPL-01 (Treasury şablonları) v2 özelliklerini kullanacaksa paket eki.
- PR #49 (MOD-0023-FU01) birleşirse `WorkflowModels.cs` çatışması — onun sahibinde.
- v2 paralel tanıma geçen güvenilir tüketicinin iptal sınırlaması (§8.6.5) — tüketicinin kendi paketi.
- Görev açıkken adayın uygunluğunu yitirmesini algılama (§2.2) — gerekirse ayrı takip işi.
- Rol silinip yeniden oluşturulunca açık görevlerin yeniden bağlanması (§8.4) — gerekirse ayrı takip işi.

## 21. Audited Events

Servisin denetim altyapısı **bugün var**: `platform-merkezi` (yol a) ve `is-akisi-gecis-gunlugu` (yol c), ikisi de kabul edilmiş
(`tests/architecture/audit-ledger/Diten.Platform.md:12`, `:15`). Workflow K2 sınıfında sayılmadı (origin/main aynı dosya `:201`, "K2 borcu" notu); kayıt
yazılamazsa işlemin durması bu FU'da K2 gereği değil, bugünkü işlem içi günlük yazımı korunur. Bu FU yeni yazma komutu eklemez; aşağıdaki
mevcut komutların davranışı değişir (AUD-001 geçiş kuralı gereği hepsi tabloda).

| Komut | Olay adı | Nesne (tür) | Yol | Önceki/sonraki ya da değişen alanlar | İstisna sınıfı + gerekçe |
|---|---|---|---|---|---|
| PublishWorkflowDefinitionCommand | `workflow.definition.published` (yeni, CT önerisi) | WorkflowTemplateVersion | a (T-9 evetse; hayırsa "Bilinen borç"ta kalır) | AfterState: TemplateId, VersionNumber, SchemaVersion, DefinitionSchemaLevel, tanım özeti (JSON değil) | — |
| StartWorkflowInstanceCommand | geçiş günlüğü `Start` (+ kardeş `Start`; AA-14 gereği `StepSkipped` yok) | WorkflowInstance, ApprovalTask | c (`is-akisi-gecis-gunlugu`) | aktör, durum, adım; `RoutingContextHash` (değer değil) | — |
| StartTrustedWorkflowInstanceCommand | geçiş günlüğü `Start` (+ `StepSkipped`, kardeş `Start`) | WorkflowInstance, ApprovalTask | c (Dolaylı, `IWorkflowInstanceStartCoordinator`) | aynı; satır sırası §8.5.1 | — |
| ApproveWorkflowTaskCommand | `workflow.task.approve` + günlük `Approve` (+ `StepSkipped`, kardeş `Cancel`) | ApprovalTask | a + c | görev / örnek önceki → sonraki durum, sayım, kardeş iptalleri | — |
| RejectWorkflowTaskCommand | `workflow.task.reject` + günlük `Reject` (+ kardeş `Cancel`) | ApprovalTask | a + c | aynı; adımı bitirmeyen ret (AA-15) de satır yazar | — |
| DelegateWorkflowTaskCommand | mevcut olay + günlük `Delegate` | ApprovalTask | a + c | yeni ret yolu (403 rol, 409 bir kişi bir oy) yazmaz | — |
| RequestInfoWorkflowTaskCommand | mevcut olay + günlük `RequestInfo` | ApprovalTask | a + c | rol kontrolü eklenir | — |
| CancelWorkflowTaskCommand | mevcut olay + günlük `Cancel` (+ kardeş `Cancel`) | ApprovalTask, WorkflowInstance | a + c | kardeş iptalleri | — |
| RunWorkflowEscalationsCommand | günlük `Escalate` / `Timeout` (+ kardeş `Cancel`) | ApprovalTask, WorkflowInstance | c (Dolaylı, `WorkflowTerminalTransitionWriter`) | görev başına; zaman aşımında kardeş kapanışı (§8.6.4) | — |
| CancelTrustedWorkflowInstanceCommand | geçiş günlüğü `Cancel` (+ kardeş `Cancel`) | ApprovalTask, WorkflowInstance | c (Dolaylı, `ITrustedWorkflowCancellationCoordinator`; origin/main `audit-ledger/Diten.Platform.md:48`) | kardeş iptalleri; satır sırası §8.6.7 | — |

Kayda yazılmayacak: bağlam değerleri (tutar, öznitelik metinleri) — yalnız `RoutingContextHash` ve anahtar adları; tanım JSON'u — yalnız
özeti. Parola / token / özel nitelikli veri yok. Reddedilen kararlar (403 / 409) bugünkü gibi `AuditBehavior` ile "denendi" olarak
(yol a) kayda girer; geçiş günlüğüne satır yazılmaz (ölçüm: ret yolları `Response.Fail` döner, günlük yazmadan).

## 22. Record Codes

Yeni kayıt türü yok; görünen kod üretilmez (RCS-001 kapsamı dışında).

## 23. Teslim dilimleri

| dilim | ad | kapsadığı bölümler | gerekli kanıt seviyesi | plan yetenek kimliği | plan MVP |
|---|---|---|---|---|---|
| DL-1 | çekirdek: tanım şeması v2 (katı yayın, v1 aynen) + başlatma bağlamı (genel ve güvenilir; değişmez; parmak izi) + yayın denetimi | Owned Objects, Entity Fields, Şema sürümü (DL-1), Başlatma bağlamı (DL-1), Validation Rules, Failure Path to Verify, Authorization Convention, Audited Events | E4 | plan kimliği yok | plan satırı yok |
| DL-2 | `manager:requester[:n]` (döngü güvenli, en fazla 32 koltuk, başlatan atlanır, kökte 409) | Talep edenin yöneticisi `manager:requester[:n]` (DL-2, U-3), Validation Rules, Failure Path to Verify | E4 | plan kimliği yok | plan satırı yok |
| DL-3 | `role:{kod}` (karar anında canlı üyelik, 403, Görev Merkezi gösterimi) | Rol onaycısı `role:{kod}` (DL-3, U-2), Validation Rules, Failure Path to Verify, Authorization Convention | E4 | plan kimliği yok | plan satırı yok |
| DL-4 | `when` koşulu (yalnız güvenilir başlatma, AA-14) + `step_skipped:condition` kaydı | Koşul `when` (DL-4, U-4), Validation Rules, Failure Path to Verify, Audited Events | E4 | plan kimliği yok | plan satırı yok |
| DL-5 | `decision.mode` (all / any / quorum(n)), aday başına görev, sürümlü sayım ve yeniden deneme, imkânsızlık reddi (AA-15), kardeş iptali, güvenilir kanıt / iptal uyarlaması, Görev Merkezi projeksiyonu, görev başına SLA | Paralel ve n'de m (DL-5, U-5), Entity Fields, Failure Path to Verify, Audited Events | E4 | plan kimliği yok | plan satırı yok |
| DL-6 | isteğe bağlı, ayrı onay: tasarım ekranı alanları ve etiketleri | Layout & Shell Contract, Frontend File Contract | E4 | plan kimliği yok | plan satırı yok |

DL-2…DL-6 DL-1'e dayanır (v2 şeması ve bağlam). DL-2, DL-3, DL-4 birbirinden bağımsızdır; DL-5 DL-3'ün "rol yalnız `decision` yazılmamış adımda" kuralını
(T-16) kullanır (DL-3'ten önce gelirse `role:` yayında henüz tanınmaz, kural kendiliğinden tutar). Plan hizalaması: plan satırı bu oturuma
verilmedi; plan dosyası depoda değil → "plan satırı yok" (`module-pack-standard.md` §16). Teslim: MOD-0023 sahibinin WP'si; her dilim
ayrı WP, paketin tamamı tek WP'ye verilmez.

## 24. Dilim kapıları ve bağlı kararlar

Paket onaylanmadan (künye `approved` / `ready-for-dev` + r2 için CT-APR-02 + CT-APR-01) hiçbir dilim başlamaz.

| Dilim | Başlamadan kapanması gereken | XMC-001 | AC | Sabotajlar |
|---|---|---|---|---|
| DL-1 | WF-S17-DL2 kabulü (T-10); T-4, T-5, T-6 (v2 metni), T-9 | yok | AC-1…AC-9, AC-40…AC-42 | S-1, S-1b, S-2…S-9, S-40, S-41 |
| DL-2 | DL-1; T-8. `:n > 1` için ayrıca T-3 (Ali'ye XMC-001 sorusu, AA-16; **açık**). n = 1 kapsamı T-3'ü beklemez. | T-3 "evet" ise `LineManagerResolver` / `ILineManagerResolver` eklemeli yöntem (MOD-0288 / PLT-NOTIFY kökenli kod) | AC-10…AC-16, AC-40 | S-10…S-16, S-13b |
| DL-3 | DL-1; T-2 (Ali'ye XMC-001 sorusu, AA-16; **açık**); T-12 (ölçüm: aktör rol kimliği taşımıyor, §8.4); T-16 (rol yalnız `decision` yazılmamış adımda) | T-2 "evet" ise `AuthServiceApprovalRoleDirectory` / `IApprovalRoleDirectory` eklemeli yöntem (DocumentManagementApproval kodu); T-12'de `WorkItemActor` eklemeli `RoleIds` gerekirse Görev Merkezi sahibine (sahiplik ölçülmedi) | AC-17…AC-22, AC-46, AC-40 | S-17…S-22, S-46 |
| DL-4 | DL-1; T-6, T-7 (T-15, AA-14 ile kapandı) | yok | AC-23…AC-27, AC-43, AC-40, AC-41 | S-23…S-26, S-27a, S-27b, S-43 |
| DL-5 | DL-1; T-14, T-16 (T-13, AA-15 ile kapandı) | yok (PR #49 dosyalarına dokunmaz) | AC-8b, AC-28…AC-37, AC-44, AC-45, AC-40, AC-41 | S-8b, S-28…S-36, S-29b, S-29c, S-30b, S-37a/b/c, S-44, S-45 |
| DL-6 | DL-1…DL-5'ten ilgili olanlar; ayrı onay; brief + mockup; T-11 | yok | AC-38, AC-39 | — (ölçüm) |

## 25. Açık kararlar (TBD)

| # | Soru | CT önerisi / durum | Kim |
|---|---|---|---|
| T-1 | Auth'a rol üyesi listeleme ucu eklensin mi? | **Kapandı (AA-16, 2026-12-02): hayır.** Sonuç: rol adımında başlatma anında "uygun onaycı var mı" denetlenemez; rol üyelerine bildirim gitmez; rol aday başına görevli adımda kullanılamaz. | — |
| T-2 | Auth erişilemezken yayında 503 / kararda 403 ayrımı için `IApprovalRoleDirectory`'ye eklemeli yöntem ("ulaşılamadı ≠ üye değil") eklensin mi? | **Açık.** AA-16 gereği Ali'ye XMC-001 sorusu (DocumentManagementApproval kodu). Öneri: yayında evet (503); kararda gerek yok (403, U-2 "reddedilir"). DL-3'ün kapısıdır. | Ali (XMC-001) |
| T-3 | `manager:requester:n` (n > 1) nasıl çalışsın? | **Açık.** AA-16 gereği Ali'ye XMC-001 sorusu. Öneri: n ∈ 1…3; `ILineManagerResolver`'a koltuktan başlayan eklemeli yöntem (mevcut yöntem değişmez). Cevap "hayır" ise DL-2 yalnız n = 1 ile yapılır (`:2` / `:3` yayında 400). Yalnız `:n > 1` kapısıdır. | Ali (XMC-001) |
| T-4 | `RoutingContext` hangi biçimde saklansın? | Kanonik JSON metni + özet (sorgulanmaz; özet sabit). | CT |
| T-5 | Alan adı `context` mi `routingContext` mi olsun? | `routingContext` (mevcut `displayContext` ile karışmasın). **r2'de daraltıldı (F-16):** bağlam değerleri hiçbir API yanıtında dönmez; `GET instances/{id}` yalnız `routingContextHash` ve anahtar adlarını döner. Değerler yalnız koşul değerlendirmesi için saklanır. | sahip (ad) |
| T-6 | v2 metni ne olsun; `when` yalnız VE mi; koşulun okuduğu alan yoksa başlatma 400 mü alsın yoksa adım mı atlansın; v1 tanımla gelen bağlam ne olsun? | `workflow_schema_v2`; yalnız VE; **400** (sessiz atlama yok); v1 tanımla gelen bağlam kabul edilir ve saklanır, yönlendirmeyi etkilemez. Koşullar yalnız güvenilir başlatmada değerlendirilir (AA-14). | sahip |
| T-7 | Atlama satırı için yeni eylem değeri `StepSkipped` mı, mevcut değer + yorum mu? | Yeni değer (`StepSkipped = 8`, sona eklenir); geçmiş adı `step-skipped`. Geçmiş okuyan tüketicilerin toleransı DL-4'te ölçülür. | CT + tüketici sahipleri |
| T-8 | Güvenilir başlatmada `manager:` kökü boşsa 409 (U-3) dönsün mü, 503 mü kalsın? MDM 409'u karantinaya alır. | U-3 gereği 409, rezervasyondan önce (AC-12). Güvenilir tüketicilerin v1 tanımları `manager:` kullanmadığı için bugün etkisi yok; v2'ye geçen tüketici 409'u kalıcı ret olarak işler. | sahip |
| T-9 | `PublishWorkflowDefinitionCommand` yol `a` ile denetlenip "Bilinen borç"tan çıksın mı? | **Evet**, DL-1'de (AUD-001 geçiş kuralı: yazma komutunu değiştiren ilk iş). | CT |
| T-10 | "WF-S17-DL2 main'e girdikten sonra" (U-1) koşulu nasıl okunmalı? Kod commit'i `1e5615697` zaten origin/main'in atası; kuyruk `VERIFYING`. | Kapı, kuyrukta WF-S17-DL2'nin kabul kaydıdır (`DONE`); yalnız main'de olması yetmez. | sahip |
| T-11 | DL-6 dil kapsamı ne olsun? Görev "Platform modülü 2 dil" diyor; ölçüm: ekran `_LayoutTenantShell`, resx 7 dilde. | en + tr zorunlu; öteki beş dil için RESX parite testi ölçülür; test istiyorsa 7 dil. | sahip |
| T-12 | Rol görevi Görev Merkezi'nde ve `tasks/mine`'da nasıl gösterilsin? | Ölçüm: `ICurrentUserContext` ve `WorkItemActor` (`WorkAggregationModels.cs:1448-1451`) rol kimliği taşımıyor; `ITenantAuthorizationContext.RoleIds` var. Öneri: eşleşme `ITenantAuthorizationContext.RoleIds` ile yapılır; `WorkItemActor`'a eklemeli `RoleIds` eklenir (varsayılan boş). Görev başına Auth çağrısı yasak. DL-3'ün kapısıdır. | CT + Görev Merkezi sahibi (XMC-001 gerekirse) |
| T-13 | U-5'in n'de m yorumu: ilk ret veto mu? | **Kapandı (AA-15, 2026-12-02): çoğunluk.** Ret, kotaya ulaşmak imkânsızlaşınca adımı reddeder; `all`'da tek ret, `any`'de bütün adayların reddi. | — |
| T-14 | Paralel adımda bir görevin zaman aşımı ne anlama gelsin? | **Açık.** Öneri (§8.6.4, AC-44): bugünkü gibi örnek `TimedOut` olur (fail-closed); açık kardeşler aynı işlemde kapanır, `Timeout` satırı son yazılır. Alternatif: görev kapanır ve imkânsızlık kuralı uygulanır (§8.6.2 ve AC-44 değişir). DL-5'in kapısıdır. | sahip |
| T-15 | Tutar eşiği güveni (F-2): `when` bağlamı genel başlatmadan kabul edilsin mi? | **Kapandı (AA-14, 2026-12-02): hayır.** Yalnız güvenilir tüketici başlatması; genel başlatmada `when` içeren tanım 400 (§8.5, AC-43). | — |
| T-16 | `decision` yazılmamış adım ile açık `any` farkı. | **Yeni (r2), CT okuması.** `decision` yazılmamış adım tek görevdir (bugünkü davranış, ilk ret reddeder). Açık `decision.mode: any` aday başına görev açar; bütün adaylar reddedince ret (AA-15). `role:` yalnız `decision` yazılmamış adımda kullanılır. DL-3 ve DL-5'in kapısıdır. | sahip (teyit) |

## 26. Page Help (UXH-001)

DL-1…DL-5: sayfa yok; yardım anahtarı eklenmez. DL-6: mevcut tasarım sayfasının yardım metnine yeni alanların adımı eklenir (anahtarlar
DL-6 brief'inde). **Tur yok** (beş akıştan biri değil).
