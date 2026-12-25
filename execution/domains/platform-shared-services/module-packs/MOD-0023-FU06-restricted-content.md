---
id: MOD-0023-FU06
name: Workflow restricted content and trusted service path for HR
parent: MOD-0023
parent_name: Workflow Designer (Approvals/SLAs/Escalations)
domain: platform-shared-services
service: Diten.Platform
shell: tenant
golden_reference: n/a
status: ready-for-dev
entity_base: TenantScopedEntity
form_field_count: 0
owner: platform-shared-services (MOD-0023 sahibi rolü)
risk: HIGH
risk_reason: Onay akışı ve güvenlik — servis kimliği kabulü, motorun bütün yazım noktalarında içerik kuralı, merkezi iz
branch: feature/pss/mod-0023-fu06-restricted-content
started: 2026-12-09
target: 2026-12-30
pack_standard: short-v1
plan_row: hr-mvp-1/plan · sürüm 1 · MUST
business_process: hr-mvp-1/process-hire-to-exit · sürüm 1 · adım CK-05, CK-06, CK-25
conditional: [hassas-veri, sozlesme-degisikligi, gozlem, durum-akisi, veri-degisikligi, ekran]
---

> **Sürüm 3 (2026-12-25).** Sürüm 2 (`53d64dcd1799…`) bağımsız incelemede UYGUN DEĞİL çıktı (`docs/records/reviews/MOD-0023-FU06/2026-12-25-53d64dcd.md`); bu sürüm F-01…F-10'u işler.
> Değişenler: merkezi ize ham değer girmemesi (bölüm 4, AC-26, AC-27), karar 4 ve 5, AC-32, AC-47, AC-48, DL-8, saatler, dosya kapsamı. Sürüm 1 (`697a2af03b19…`) deneme deposunda yazıldı; bu depoda onay satırı bulunmadı.
> `ready-for-dev` incelemeye hazır demektir, **onay değildir**. Bu sürümün sha256'sını taşıyan onay satırı olmadan DL-1…DL-3 kodu taşınmaz; öteki dilimler yazılmaz.
> **Numara.** Sahip, FU06 numarasının bu işte kalmasını 2026-12-25'te kabul etti (Ö-1c; iş yeri defteri, "Sahip kararları" 57). Kayıt defterinde FU06 satırı henüz yoktur; o satır ayrı değişikliktir.
> `pack_standard: short-v1` ana dalın kural dosyasında tanımlı değildir; "Bölüm eşlemesi" bu farkı kapatır.

## 1. Ne ve neden
Onay motoru (MOD-0023), kısıtlı işaretli bir onay türünün kayıtlarına kullanıcıdan ya da çağırandan serbest metin almaz. Güvenilir servis yolu da tek bir servis adına bağlı kalmaz, İK servisine açılır. Böylece işe giriş onayında kişisel veri motora girmez (süreç K8, K19). Roller: İK uzmanı, İK onaylayıcısı (kararı motora MOD-0251 ekranı ya da ortak ekran iletir). Kurallar MOD-0251 sürüm 8 (`200ee8f0…`) ve MOD-0280-FU02 sürüm 16 (`3f9a2275…`) ile karşılaştırıldı ("Tüketicinin beklediği").
Karşıladığı adımlar:
- CK-05: İK servisi işe giriş onay işini güvenilir yoldan başlatır. Motor yalnız biçimi denetlenmiş değer kabul eder, genel uçtan başlatmayı reddeder.
- CK-06: Onaylama, geri çevirme ve devir hangi ekrandan ya da çağrıdan gelirse gelsin metinsiz işlenir. "Bilgi iste" kapalıdır.
- CK-25: Geri çekmede İK servisi onay işini güvenilir iptalle, yorumsuz ve sabit listeden bir neden koduyla kapatır.

## 2. Kapsam
- Kapsam: Motorda üç iş yapılır.
  - Güvenilir iş akışı belirtecinde sabit servis adı yerine yapılandırmadaki izin listesi kullanılır.
  - İzin listesi girdisi, gönderen kullanıcıda aranacak izni de söyleyebilir (`RequiredPermission`; bölüm 4, "Güvenilir başlatmada istenen izin").
  - Şablon düzeyinde "kısıtlı içerik" kuralı gelir. Bu kural yalnız ürün kataloğundan kurulur. Kayıtları yazan katmanda, altı yazım noktasının hepsinde ve süreç içi çağıranlarda uygulanır: genel başlatma, güvenilir başlatma, görev eylemleri, güvenilir iptal, yükseltme, kurtarma. Merkezi ize yazılanlar da kurala uyar. Okuma modelleri bayrağı ve neden listesini bildirir.

  Son dilim, motorun kendi görev ekranlarıdır.
- Kapsam dışı:
  - Görev Merkezi ekranı ve dağıtıcısı → MOD-0024 sahibine ayrı istek.
  - Zaman çizelgesi onay ekranı → o modülün sahibine ayrı istek.
  - Kimlik servisinin İK servis kimliği için belirteç vermesi (kitle politikası, geliştirme ortamı kurulumu) → MOD-0033 sahibine ayrı istek (servis–alıcı çiftleri). Onaylayıcı soruları MOD-0018'dedir.
  - İşe giriş şablonunun kataloğa eklenmesi, İK'nın izin listesi girdisi (`RequiredPermission` değeri dahil) ve servis kimliği → MOD-0251 DL-4, ayrı izinle. Bu paket yalnız alanı ve kuralı getirir.
  - Gerekçenin alınması ve K26 denetimi → MOD-0251.
  - Ek-7'nin isteğe bağlı kısmı (devri kapatma, ortak ekranda yönlendirme) → ileride ayrı bir ek paket.
  - Kimlik biçimli değerin içine bilerek veri kodlanması (gizli kanal) bu paketin konusu değildir.
- Kısıtlı olmayan şablonların davranışı değişmez.

## 3. Bağlar
| Kaynak | Atıf | Giren | Girmeyen |
|---|---|---|---|
| Süreç | `hr-mvp-1/process-hire-to-exit` (sürüm künyede) · sınıf Internal | adımlar CK-05, CK-06, CK-25; senaryolar 8 ve 21 (motor kısmı); kuralların motordaki kısmı: K8, K19; kaydın sahibi modül: MOD-0251 (onay işi MOD-0023) | adımlar CK-01, CK-02, CK-03, CK-04, CK-07, CK-08, CK-10, CK-19 → MOD-0251 (CK-07'de kişi kaydı MOD-0288); CK-05, CK-06, CK-25'in motor dışı kısmı (gerekçe, K26, "gerekçe girilmedi" kaydı, bildirim) → MOD-0251; senaryolar 1–7, 9–20 → MOD-0251; Görev Merkezi'nde başlık ve neden kutusu → MOD-0024; sürüm 1'de ayrılmış anahtarlar (CK-09, CK-11–CK-18, CK-20–CK-24, CK-26, CK-27) bu sürümde adım değildir |
| Plan | `hr-mvp-1/plan` · sürüm 1 · "Ek-7 zorunlu kısım: kısıtlı içerik ve güvenilir yolun İK servisine açılması" | Ek-7 zorunlu kısmının alan kuralı ve kanal listesi | Ek-7 isteğe bağlı kısmı; Ek-6 yapılandırması (şablon ve İK girdisi: MOD-0251 DL-4) |
| Üst paket / var olan kod | MOD-0023 (§17 DL-1, DL-2); MOD-0023-FU05 | güvenilir tüketici yolu, yineleme sözleşmesi, `--ensure-workflow-templates` katalog komutu | FU05 paketi değişmez; kısıtlı tanım FU05 öğelerini yayımlamaz (AC-10, AC-17) |

## 4. Sözleşme
Nesneler ve uç noktalar

| Nesne | Tür | Açıklama | Dilim |
|---|---|---|---|
| `TrustedWorkflowStartAuthorization` izin listesi | sağlayıcı | iş akışı kitlesinde servis adı kaynağı; öteki üç kitle "Diten.MDM" kilidinde kalır | DL-1 |
| `TrustedWorkflowStartAuthorization` girdisinde `RequiredPermission` | sağlayıcı | isteğe bağlı; başlatmada kullanıcıda aranacak izin | DL-7 |
| `WorkflowTemplate.RestrictedContent` | varlık | şablon düzeyi bayrak; yalnız katalog komutu kurarken yazar, sonra değişmez | DL-2 |
| Sürüm tanımında `reasonCodes` | varlık | kısıtlı şablonun sabit neden kodu listesi; yalnız yeni katalog sürümüyle değişir | DL-2 |
| Kısıtlı içerik alan kuralı | sağlayıcı | Alanlar tablosundaki kaynağa göre yazım katmanında denetler | DL-2 |
| Okuma modelinde `restrictedContent`, `reasonCodes` | sorgu | örnek, görev ve geçmiş yanıtlarına eklenen alanlar | DL-3 |
| Yanıtta `workflowCorrelationId` (ad önerisi) | uç nokta | kısıtlı türde motorun ürettiği ilişki kimliği | DL-4 |
| `WORKFLOW_RESTRICTED_CONTENT` (400; ad önerisi) | uç nokta | ret kodu; gövdede yalnız alan adı | DL-4 |

Alanlar (kısıtlı türdeki kaynak; "boş" = çağırandan dolu gelirse ret, motor yazmaz; KK = kullanıcı kimliği, benzersiz kimlik biçimi)

| Nesne.alan | Tip | Zorunlu | Kural | Dilim |
|---|---|---|---|---|
| `WorkflowInstance.ObjectType` | metin | evet | izin listesi girdisindeki sabit değer | DL-4 |
| `WorkflowInstance.ObjectId` | metin | evet | çağıran; yalnız benzersiz kimlik biçimi | DL-4 |
| `WorkflowInstance.ObjectRef` | metin | evet | motor türetir (tür + kimlik); çağırandan gelmez | DL-4 |
| `WorkflowInstance.CurrentStage/CurrentStep`, `TemplateCode` | metin | evet | tanımdan | DL-4 |
| `WorkflowInstance.CorrelationId` | metin | hayır | motorun ürettiği benzersiz kimlik | DL-4 |
| `WorkflowInstance.IdempotencyKey` | metin | evet | çağıran; yalnız benzersiz kimlik biçimi | DL-4 |
| `WorkflowInstance.StartRequestFingerprint`, `StartClosedReasonCode` | metin | hayır | motor (parmak izi, motor sabit kodları) | DL-4 |
| `WorkflowInstance.StartedBy`, taban `CreatedBy/UpdatedBy` | metin | hayır | sunucu: KK, güvenilir istemci kimliği ya da sistem aktör kodu | DL-4 |
| `WorkflowInstance.DisplayContext.*` | nesne | hayır | boş | DL-4 |
| `ApprovalTask.StageCode/StepCode` | metin | evet | tanımdan | DL-5 |
| `ApprovalTask.AssigneeRef`, `ActionedBy` | metin | hayır | KK ya da sistem aktör kodu | DL-5 |
| `ApprovalTask.ReasonCode`, `ActionReasonCode` | metin | hayır | sabit liste ya da motor sabit kodu | DL-5 |
| `ApprovalTask.IdempotencyKey` | metin | hayır | benzersiz kimlik, `wcn-action-v1:` + 32 onaltılık hane ya da motorun türettiği anahtar | DL-5 |
| `ApprovalTask.SignatureMeaning`, `LastEscalationReasonCode` | metin | hayır | boş | DL-5 |
| `WorkflowTransitionLog.From/ToState`, `From/ToStatus` | metin | hayır | motor | DL-5 |
| `WorkflowTransitionLog.ActorId`, `ActorRef` | metin | hayır | KK ya da sistem aktör kodu | DL-5 |
| `WorkflowTransitionLog.ReasonCode`, `IdempotencyKey`, `CorrelationId` | metin | hayır | görevdeki kural; ilişki kimliğini motor üretir | DL-5 |
| `WorkflowTransitionLog.Comment`, `SignatureId` | metin | hayır | boş | DL-5 |
| `WorkflowTransitionLog.EvidenceRef` | metin | hayır | güvenilir iptalin geçiş kaydında yalnız motorun türettiği tekrar parmak izi (girdisinde serbest metin yok, çünkü yorum reddedilir); öteki eylemlerde boş; çağırandan gelen kanıt başvurusu reddedilir | DL-4 |
| `WorkflowTransitionLog.TargetPrincipalId` | metin | hayır | yalnız devirde KK; öteki eylemlerde boş | DL-5 |
| `RuntimeAssignmentSnapshot.ResolvedPrincipalId`, `CandidatePrincipalIds[]` | metin | evet | yalnız KK (`position:` yok); güvenilir başlatmada 1–100 benzersiz aday | DL-5 |
| `RuntimeAssignmentSnapshot.ResolverSource`, `TieBreakExplanation` | metin | evet | motorun sabit metni; çağıran değeri içermez | DL-5 |

İşlemler

| Adım | İşlem (iş diliyle) | Kim (rol) | Uç nokta | İzin anahtarı | Dilim |
|---|---|---|---|---|---|
| teknik | Güvenilir iş akışı belirtecini izin listesindeki servis adıyla kabul etme | sistem (güvenilir servis) | `POST /api/internal/v1/workflow/trusted-consumer/{start, start-result, cancel-preflight, cancel, terminal-decision-evidence}` | `TRUSTED_WORKFLOW_CONSUMER` servis belirteci + izin listesi (var olan yol). `start` ucunda ayrıca gönderen kullanıcının izni aranır: bugün `platform.workflow.instances.start`; öteki dört uçta kullanıcı izni aranmaz | DL-1 |
| teknik | Katalogdan kısıtlı şablonu kurma ve yayımlama | sistem (işletim komutu) | `--ensure-workflow-templates` | işletim komutu (kullanıcı ucu yok) | DL-2 |
| teknik | Kiracı API'siyle şablon oluşturma (kısıtlı işaret alınmaz) | tanım yöneticisi | `POST /api/v1/workflow/definitions` | `platform.workflow.definitions.manage` | DL-2 |
| teknik | Kısıtlı şablonun yeni sürümünü kiracı API'siyle yayımlama (ret) | tanım yöneticisi | `POST /api/v1/workflow/definitions/{id}/publish` | `platform.workflow.definitions.publish` | DL-2 |
| teknik | Kısıtlı şablon için süre ve yükseltme kuralı yazma (ret) | yükseltme yöneticisi | `POST /api/v1/workflow/sla-rules` | `platform.workflow.escalations.manage` | DL-2 |
| teknik | Örnek, görev ve geçmiş okumasında kısıtlı bayrağı | izleyen kullanıcı | `GET /api/v1/workflow/instances`, `instances/{id}`, `instances/{id}/history`, `instances/by-objects`, `tasks`, `tasks/mine` | `platform.workflow.instances.view` | DL-3 |
| CK-05 | İşe giriş onay işini güvenilir yoldan başlatma | İK uzmanı (İK servisi aracılığıyla) | `POST /api/internal/v1/workflow/trusted-consumer/start` | servis belirteci + `X-Delegated-Authorization` + izin listesi girdisi; kullanıcıda girdinin `RequiredPermission` izni, girdi boşsa `platform.workflow.instances.start` | DL-4 |
| CK-05 | Kısıtlı tanımı genel uçtan başlatma (ret) | başlatma izni olan kullanıcı | `POST /api/v1/workflow/instances` | `platform.workflow.instances.start` | DL-4 |
| CK-25 | Geri çekmede onay işini güvenilir yoldan kapatma | İK uzmanı, taslağın sahibi (İK servisi aracılığıyla) | `POST /api/internal/v1/workflow/trusted-consumer/cancel` | servis belirteci + `X-Delegated-Authorization` | DL-4 |
| CK-06 | Onaylama | İK onaylayıcısı | `POST /api/v1/workflow/tasks/{taskId}/approve` | `platform.workflow.tasks.approve` | DL-5 |
| CK-06 | Geri çevirme | İK onaylayıcısı | `POST /api/v1/workflow/tasks/{taskId}/reject` | `platform.workflow.tasks.reject` | DL-5 |
| CK-06 | Devir | devir iznini taşıyan aday (MOD-0251 sürüm 8 bu izni İK onaylayıcısı rolüne vermez; kiracı ayrıca verirse olur) | `POST /api/v1/workflow/tasks/{taskId}/delegate` | `platform.workflow.tasks.delegate` | DL-5 |
| CK-06 | Bilgi isteme (bu türde ret) | bilgi isteme iznini taşıyan aday | `POST /api/v1/workflow/tasks/{taskId}/request-info` | `platform.workflow.tasks.request-info` | DL-5 |
| teknik | Kısıtlı görevde genel iptal (ret; görev yalnız güvenilir iptalle kapanır, bölüm 7 karar 1) | genel iptal izni olan kullanıcı (süreçte rolü yok) | `POST /api/v1/workflow/tasks/{taskId}/cancel` | `platform.workflow.tasks.cancel` | DL-5 |
| CK-06 | Motorun görev ekranından karar | İK onaylayıcısı | Web `Platform/Workflow` (Tasks, Index) → aynı uçlar | `platform.workflow.tasks.approve`, `platform.workflow.tasks.reject`, `platform.workflow.tasks.delegate` | DL-6 |

Denetlenen olaylar (motorun bütün yazma komutları; yollar `tests/architecture/audit-ledger/Diten.Platform.md`'den ve koddan okundu)

| Komut | Olay adı | Nesne (tür) | Yol | Kısıtlı türde fark | İstisna ya da borç |
|---|---|---|---|---|---|
| ApproveWorkflowTaskCommand | workflow.task.approve | ApprovalTask | a | istemci ilişki değeri ve doğrulanmamış ham değer yazılmaz; yalnız alan adı ve ret nedeni ("Merkezi izde ham değer", DL-5) | — |
| RejectWorkflowTaskCommand | workflow.task.reject | ApprovalTask | a | aynı (DL-5) | — |
| DelegateWorkflowTaskCommand | workflow.task.delegate | ApprovalTask | a | aynı (DL-5) | — |
| RequestInfoWorkflowTaskCommand | workflow.task.request-info | ApprovalTask | a | aynı; bu türde hep ret (DL-5) | — |
| CancelWorkflowTaskCommand | workflow.task.cancel | ApprovalTask | a | aynı; bu türde hep ret (DL-5) | — |
| CloseAbandonedWorkflowStartCommand | workflow.instance.close-abandoned-start | WorkflowInstance | a | yalnız motor değerleri (DL-4) | — |
| SupersedeWorkflowHalfStartCommand | workflow.instance.supersede-half-start | WorkflowInstance | a | değişmez; güvenilir başlatmayı zaten reddeder | — |
| StartWorkflowInstanceCommand | geçiş günlüğü, `Start` | WorkflowInstance | c (`is-akisi-gecis-gunlugu`) | bu türde hep ret, satır yazılmaz (DL-4) | — |
| StartTrustedWorkflowInstanceCommand | geçiş günlüğü, `Start` | WorkflowInstance | c (`is-akisi-gecis-gunlugu`, dolaylı) | yalnız motor değerleri (DL-4) | — |
| CancelTrustedWorkflowInstanceCommand | geçiş günlüğü, `Cancel` | WorkflowInstance | c (`is-akisi-gecis-gunlugu`, dolaylı) | yalnız motor değerleri (DL-4) | — |
| RunWorkflowEscalationsCommand | geçiş günlüğü | ApprovalTask | c (`is-akisi-gecis-gunlugu`, dolaylı) | kısıtlı işte satır yazmaz (AC-28, DL-5) | — |
| CreateWorkflowDefinitionCommand | iz yok | WorkflowTemplate | bugün denetimsiz | işareti yalnız katalog yazar (DL-2) | defterde `Bilinen borç`; bölüm 7, karar 6 |
| PublishWorkflowDefinitionCommand | iz yok | WorkflowTemplateVersion | bugün denetimsiz | neden listesini yalnız katalog yazar (DL-2) | aynı borç |
| CreateSlaEscalationRuleCommand | iz yok | SlaEscalationRule | bugün denetimsiz | kısıtlı şablonda hep ret (DL-2) | aynı borç |

Kayda yazılmayacaklar: yorum, kanıt başvurusu, imza kimliği, reddedilen ham değer, çağıranın ilişki değeri, işe giren kişinin verisi. Yeni komut ve yeni borç satırı yoktur.

**Merkezi izde ham değer (AC-26, AC-27; DL-5)**

Bugünkü açık: beş görev komutu çağıranın `ReasonCode` değerini, devirde `DelegatePrincipalId`, bilgi istemede `TargetPrincipalId` değerini kendi denetim üst verisine koyar. Komut o anda işin kısıtlı olduğunu bilmez; bu yüzden reddedilen serbest metin (128 karaktere kadar) merkezi ize aynen girer.

Kural, "önce tut, sonra bırak":

1. Beş komut bu üç değeri üst veriye **kendiliğinden koymaz**. Üst veri `EventName` ve `ActorId` ile başlar. Komut örneği tek bir üst veri sözlüğü tutar ve her çağrıda **aynı nesneyi** verir; sözlük komutun değer eşitliğini etkilemez.
2. İşleyicinin ilk işi görevi, işi ve kısıtı okumaktır; tekrar aramasından ve her retten önce. Kısıt, okuma modeliyle aynı kuralla bulunur (`WorkflowRestrictedContentReads`: okunamayan şablon "kısıtlı"ya eğilir).
3. İş **kısıtlı değilse** değerler hemen sözlüğe konur. Başarı ve ret kaydı bugünkü anahtar ve değerlerin aynısıdır.
4. İş **kısıtlıysa** yalnız denetlenen değer konur: listedeki neden kodu, geçerli devir hedefi. Reddedilen değerin yerine alan adı konur (`RestrictedField`, ad önerisi). Ret iletileri sabit metindir; ham değer içermez, çünkü `AuditBehavior` onları da yazar (`ResponseErrors`).
5. Görev ya da işi bulunamazsa (yanıt bugünkü 404 kalır) ya da okuma hata verirse değer konmaz. **Tek bilinçli fark budur:** bugün bulunamayan görevin ret kaydı ham neden kodunu taşır, artık taşımaz. Ortada bir iş yoktur; kısıtlı olup olmadığı bilinemez.
6. Kısıtlı işte işleyici, istek kapsamındaki istemci ilişki değerini boşaltır (`ICorrelationContext.SetClientCorrelationId`); boş değer ize yazılmaz (`AuditCorrelation.ClientValue`). İsteğin kendi ilişki kimliğine dokunulmaz (bölüm 7, karar 5).

Neden ortak kod değişmez: `AuditBehavior` üst veriyi işleyiciden önce alır (`:47`) ama sözlüğü işleyici bittikten **sonra** kopyalar (`:225`, `MergeMetadata`); başarı, ret ve hata yolunun üçü de oradan geçer. `AuditService` ilişki değerini de o anda okur (`:87`). Bu iki sıraya dayanıldığı için AC-27 komutları **gerçek** `AuditBehavior` ve `AuditService` ile koşar; ortak kod sırayı değiştirirse test kırmızı olur.

**Güvenilir başlatmada istenen izin (A-17)**

`TrustedWorkflowStartAuthorization` girdisi isteğe bağlı `RequiredPermission` taşır. Boşsa gönderen kullanıcıda bugünkü gibi `platform.workflow.instances.start` aranır. Doluysa **onun yerine** yalnız yazılan izin aranır.

1. İstemcinin hiçbir girdisinde alan dolu değilse bugünkü denetim bugünkü yerinde, istek gövdesi okunmadan yapılır. MDM için sıra ve yanıtlar değişmez.
2. İstemcinin dolu girdisi varsa denetim, gövde okunup **tam eşleşen** girdi bulunduktan sonra yapılır. Eşleşme bugünkü alanlara bakar: istemci, servis adı, kitle, nesne türü, şablon. O istemcinin alanı boş girdisi eşleşirse yine `platform.workflow.instances.start` aranır.
3. Eşleşen girdi yoksa 403 `WORKFLOW_TRUSTED_START_FORBIDDEN`; izin yoksa 403 `WORKFLOW_DELEGATED_USER_FORBIDDEN`. İkisinde de kayıt oluşmaz.
4. Alan yalnız kısıtlı şablonda geçerlidir. Şablon okununca, kayıt oluşmadan önce denetlenir; dolu girdi kısıtlı olmayan şablona giderse 403 `WORKFLOW_TRUSTED_START_FORBIDDEN`.
5. İzin adının **herhangi bir yerinde** boşluk, joker ya da kontrol karakteri varsa ya da ad 200 karakteri aşarsa servis açılmaz (`WORKFLOW_TRUSTED_START_AUTHORIZATION_CONFIGURATION_INVALID`). Var olan `IsExact` yalnız baştaki ve sondaki boşluğu yakalar; içteki boşluk için **ayrı denetim** yazılır, `IsExact` öteki alanlar için değişmez. Adın katalogda bulunup bulunmadığı açılışta denetlenmez; yanlış ad herkese 403 verir.
6. Bu izin genel başlatma ucunda hiçbir şey açmaz. `start-result`, `cancel-preflight` ve `terminal-decision-evidence` kullanıcı izni aramaz. `cancel` izni değil, kişinin **başlatan** olmasını arar.
7. İzin belirteçten okunur: izni alınan kullanıcının eski belirteci süresi dolana dek geçer.

**Aday sınırı**

Güvenilir başlatma 1–100 benzersiz aday kabul eder. 101. aday, yinelenen aday ya da boş liste 400 `WORKFLOW_TRUSTED_START_INVALID` alır; yanıt alan adı taşımaz; liste **kesilmez**, hiçbir şey yazılmaz. Sınırı aşan isteği başlatmamak ve kullanıcıya söylemek çağıran modülün işidir. Şablonun adımında aday yazılıysa istekteki liste **kullanılmaz**; bu yüzden adayı çağıranın verdiği kısıtlı şablonda (İK) aday listesi boş kalır.

**Başlatma sonucu ve belirsiz yanıt (H-2)**

1. Başlatmanın 400, 401 ya da 403 yanıtı yalnız "bu çağrı bir şey başlatmadı" demektir. Aynı anahtarla önceki bir çağrının iş açıp açmadığını söylemez. Bunu yalnız `start-result` söyler.
   **Yinelemede gelen 409 da "iş açılmadı" demek değildir;** `start-result` sorulur. İş açılmış, sonra devredilmiş, karara bağlanmış ya da kapanmışsa ya da şablonun yeni sürümü yayımlanmışsa aynı anahtarla `start` 409 döner. Bu yanıt değişmez.
2. `start-result` yanıtları:

   | Hâl | Yanıt |
   |---|---|
   | Başlamış iş; sonradan onaylanmış, geri çevrilmiş ya da iptal edilmiş olsa da | 200 ve işin durumu |
   | Hiç başlamamış | 404 |
   | Yarım kalmış başlatma | 409 `WORKFLOW_START_NOT_COMPLETED`; kurtarma işi kapatınca 404. O iş **varsayılan kapalıdır** (bölüm 7, karar 4); kapalıyken yanıt 409 kalır |
   | Yarım kalmış, yinelemede **"onaylayacak kimse yok" diye kapatılmış** başlatma | 409 `WORKFLOW_START_NOT_COMPLETED`, **kalıcı**; 404'e dönmez, beklemek sonuç vermez |

   Son hâlde aynı anahtarla `start`, şablon sürümü ve izin değişmedikçe 400 `WORKFLOW_NO_ELIGIBLE_APPROVER` verir (yeni şablon sürümünde 409, izin alınmışsa 403); çağıran süresiz beklemez, bu retle ya da kendi süresiyle çıkar. Aynı ret **ilk** çağrıda gelirse hiçbir kayıt yazılmamıştır ve `start-result` 404 verir.
3. Kısıtlı işin görevi **devredilmişse** de yanıt 200'dür. Yalnız "görevin bugünkü atama kaydı ilk atama kaydıdır" eşitliği gevşer. İlk kayıt, başlatma günlüğü, gönderen, istemci ve nesne denetimlerinin hepsi kalır. Bugünkü kayıt ilk kayıt değilse şunların **hepsi** aranır:
   - kayıt vardır ve aynı kiracının, işin ve görevindir;
   - `ResolverSource` değeri tam olarak `delegate_request`'tir;
   - aynı iş ve görevde, bu kaydın kimliğini üreten `Delegate` günlük satırı vardır (kimlik; kiracı, görev, eylem ve o satırın yineleme anahtarından türer).

   Biri eksikse 409 `WORKFLOW_START_RECOVERY_CONFLICT`.
4. Yanıttaki atama kaydı kimliği **her zaman ilk kaydın** kimliğidir; iş, görev ve günlük kimlikleri de ilk yanıttakilerdir. Devralan kişi yanıtta görünmez.
5. Kısıtlı olmayan şablonda 3. madde uygulanmaz; bugünkü yanıt değişmez. Şablon **yalnız** görevin bugünkü atama kaydı ilk kayıttan farklıysa okunur; öteki işlerde yeni okuma ve yeni ret yoktur. Okunması gereken şablonun kısıtlı olup olmadığı bilinemiyorsa 200 **verilmez**: şablon kaydı yoksa 409 `WORKFLOW_START_RECOVERY_CONFLICT`, okuma hatasında 5xx.
6. Gönderme izni sonradan alınmış kullanıcı, başlattığı açık işi güvenilir iptalle kapatabilir.
7. `start-result`, `cancel-preflight` ve `terminal-decision-evidence` yalnız servis belirteciyle çalışır; kullanıcı belirteci istemez. Böylece çağıranın arka plan işi kullanıcı yokken de kesinleştirir. Açık işi kapatmak (`cancel`) ise başlatanın belirtecini ister; servis kimliğiyle iptal **yoktur** ve eklenmez.

## 5. Acceptance Criteria

- [ ] AC-1 (zorunlu) — Güvenilir iş akışı belirtecinin servis adı izin listesindeki bir girdinin servis adına eşit olduğunda sistem belirteci kabul eder, listede olmayan adı reddeder (401); kodda "Diten.MDM" sabiti iş akışı kitlesi için kalmaz · adım: teknik · dilim: DL-1 · test: entegrasyon
- [ ] AC-2 (zorunlu) — İzin listesinde İK servisinin adıyla bir girdi olduğunda sistem o servisin belirteciyle girdideki şablon ve nesne türü için güvenilir başlatmayı kabul eder; MDM'nin bugünkü girdileri aynen çalışır · adım: teknik · dilim: DL-1 · test: entegrasyon
- [ ] AC-3 (zorunlu) — Denetim alımı, referans veri ve belge deposu kitlelerine "Diten.MDM" dışında bir servis adıyla belirteç geldiğinde sistem bugünkü gibi reddeder · adım: teknik · dilim: DL-1 · test: entegrasyon
- [ ] AC-4 (zorunlu) — İzin listesi girdisinin servis adı boş, joker ya da kontrol karakteri taşıdığında, girdi yinelendiğinde ya da aynı eşleşme iki ayrı `RequiredPermission` ile yazıldığında sistem açılışta `WORKFLOW_TRUSTED_START_AUTHORIZATION_CONFIGURATION_INVALID` ile başlamaz (iki ayrı `RequiredPermission` hâli, alan DL-7'de geldiği için DL-7'de ölçülür) · adım: teknik · dilim: DL-1 · test: birim
- [ ] AC-5 (zorunlu) — Bir servisin başlattığı örnek için başka istemcinin start-result, cancel-preflight, cancel ya da terminal-decision-evidence çağrısı geldiğinde sistem bugünkü gibi bulunamadı döndürür, hiçbir kayıt değişmez · adım: teknik · dilim: DL-1 · test: entegrasyon
- [ ] AC-6 (zorunlu) — İzin listesi denetimi kodda kaldırıldığında (sabotaj) servis adı kilidini sabitleyen iki test dosyasındaki yeniden yazılmış testler kırmızı olur · adım: teknik · dilim: DL-1 · test: birim
- [ ] AC-7 (zorunlu) — Katalog girdisi kısıtlı işaret ve sabit neden kodu listesi taşıdığında katalog komutu şablonu kısıtlı olarak kurar ve yayımlar; bayrak şablonda, liste sürüm tanımında saklanır · adım: teknik · dilim: DL-2 · test: entegrasyon
- [ ] AC-8 (zorunlu) — Kiracı API'siyle şablon oluşturma isteği kısıtlı işareti ya da neden listesi taşıdığında sistem 400 ile reddeder; kiracı API'sinin hiçbir yolu bayrağı açamaz ya da kapatamaz · adım: teknik · dilim: DL-2 · test: entegrasyon
- [ ] AC-9 (zorunlu) — Kısıtlı şablon için kiracı API'siyle yeni sürüm yayımlama istendiğinde sistem 409 ile reddeder ve etkin sürüm değişmez; katalog komutunun yeni katalog sürümüyle yayımladığı sürüm bayrağı korur · adım: teknik · dilim: DL-2 · test: entegrasyon
- [ ] AC-10 (zorunlu) — Kısıtlı tanım süre ya da yükseltme bölümü, FU05 yönlendirme öğeleri (`role:`, `manager:`, `when`, paralel), imza, yorum ya da kanıt zorunluluğu taşıdığında sistem yayımlamayı reddeder ve sürüm yazmaz · adım: teknik · dilim: DL-2 · test: birim
- [ ] AC-11 (zorunlu) — Kısıtlı şablon için süre ve yükseltme kuralı yazma istendiğinde sistem 409 ile reddeder ve kural tablosuna satır yazmaz · adım: teknik · dilim: DL-2 · test: entegrasyon
- [ ] AC-12 (zorunlu) — Dört kayıt türüne Alanlar tablosunda olmayan bir metin alanı eklendiğinde mimari test kırmızı olur · adım: teknik · dilim: DL-2 · test: birim
- [ ] AC-13 (zorunlu) — Kısıtlı şablonun örneği, görevi, geçmişi ya da görev listesi okunduğunda sistem `restrictedContent: true` ve görevin sabit neden kodu listesini döndürür; kısıtlı olmayanda `false` döner, öteki alanlar değişmez · adım: teknik · dilim: DL-3 · test: sözleşme
- [ ] AC-14 (zorunlu) — Kısıtlı tanım genel başlatma ucundan başlatılmak istendiğinde sistem 400 ile reddeder; örnek, görev, atama ve geçiş kaydı yazılmaz · adım: CK-05 · dilim: DL-4 · test: entegrasyon
- [ ] AC-15 (zorunlu) — Kısıtlı tanımın güvenilir başlatmasında aşağıdakilerden biri olduğunda sistem 400 ile alan adını döndürür ve hiçbir şey yazmaz; her alan için ayrı ret testi vardır: nesne türü girdiden farklı; nesne kimliği benzersiz kimlik değil; nesne başvurusu ya da süre gönderilmiş; neden kodu listede değil; yorum ya da kanıt zorunluluğu `true`; bir aday kullanıcı kimliği değil; yineleme anahtarı yok ya da benzersiz kimlik değil · adım: CK-05 · dilim: DL-4 · test: entegrasyon
- [ ] AC-16 (zorunlu) — Kısıtlı tanımın güvenilir başlatma gövdesinde kısıtlı izin kümesi dışında bir anahtar (sonradan eklenen, FU05 `context` dahil) olduğunda sistem reddeder · adım: CK-05 · dilim: DL-4 · test: birim
- [ ] AC-17 (zorunlu) — Kısıtlı tanım geçerli girdiyle güvenilir yoldan başlatıldığında sistem nesne başvurusunu türetir; kendi ürettiği ilişki kimliğini örneğe ve geçiş kaydına yazıp yanıtta döndürür; çağıranın ilişki üstbilgisi hiçbir kayda yazılmaz · adım: CK-05 · dilim: DL-4 · test: entegrasyon
- [ ] AC-18 (zorunlu) — Kısıtlı örnekte kurtarma, yarım başlatmanın kapatılması ya da yetim temizliği çalıştığında sistem yalnız motor sabit kodlarını, sistem aktör kodlarını ve türettiği anahtarları yazar; her yazım noktasının ayrı testi vardır · adım: CK-05 · dilim: DL-4 · test: entegrasyon
- [ ] AC-19 (zorunlu) — Kısıtlı örnekte güvenilir iptal şunlardan birini taşıdığında sistem 400 ile reddeder ve örnek ile görev değişmez: yorum (boş metin dahil), listede olmayan neden kodu, benzersiz kimlik olmayan yineleme anahtarı · adım: CK-25 · dilim: DL-4 · test: entegrasyon
- [ ] AC-20 (zorunlu) — Senaryo 8 (motor kısmı): kısıtlı örnek geçerli güvenilir iptalle kapatıldığında sistem örneği ve görevi kapatır; sonra o göreve gelen onay ya da geri çevirme 409 ile reddedilir · adım: CK-25 · dilim: DL-4 · test: uçtan uca
- [ ] AC-35 (zorunlu) — Kısıtlı örnekte güvenilir iptal aynı yineleme anahtarı ve aynı gövdeyle tekrarlandığında sistem ilk başarılı yanıtın aynısını döndürür (409 değil); ikinci geçiş kaydı yazılmaz; geçiş kaydının kanıt alanında yalnız motorun parmak izi bulunur; parmak izi karşılaştırması kaldırılırsa test kırmızı olur (sabotaj) · adım: CK-25 · dilim: DL-4 · test: entegrasyon
- [ ] AC-21 (zorunlu) — Kısıtlı görevde onay, geri çevirme ya da devir yorum, kanıt başvurusu ya da imza kimliği taşıdığında (boş metin dahil) sistem 400 ile alan adını döndürür; görev değişmez, geçiş kaydı yazılmaz; her alan ve eylem için ayrı test vardır · adım: CK-06 · dilim: DL-5 · test: entegrasyon
- [ ] AC-22 (zorunlu) — Kısıtlı görevde neden kodu sabit listede olmadığında sistem 400 ile reddeder; listedeki kod kabul edilir · adım: CK-06 · dilim: DL-5 · test: entegrasyon
- [ ] AC-23 (zorunlu) — Kısıtlı görevde yineleme anahtarı yoksa ya da benzersiz kimlik veya `wcn-action-v1:` + 32 onaltılık hane biçiminde değilse sistem 400 ile reddeder · adım: CK-06 · dilim: DL-5 · test: entegrasyon
- [ ] AC-24 (zorunlu) — Kısıtlı görevde "bilgi iste" istendiğinde sistem 400 ile reddeder ve görev değişmez · adım: CK-06 · dilim: DL-5 · test: entegrasyon
- [ ] AC-25 (zorunlu) — Kısıtlı görev devredildiğinde sistem hedefi yalnız kullanıcı kimliği biçiminde, kendisi ve başlatan dışında kabul eder; atama kaydının atananı ve adayları yalnız kullanıcı kimliğidir · adım: CK-06 · dilim: DL-5 · test: entegrasyon
- [ ] AC-26 (zorunlu) — Kısıtlı görevde geçerli karar işlendiğinde sistem geçiş kaydına kendi ürettiği ilişki kimliğini yazar ve yanıtta döndürür; son onay ya da geri çevirmede aynı işlemde yazılan `WorkflowInstanceCompletedV1` olayı da **o** kimliği ve yalnız listedeki neden kodunu taşır. Çağıranın ilişki üstbilgisi geçiş kaydına ve olaya, istemci ilişki değeri merkezi ize yazılmaz. Merkezi iz kaydının kendi ilişki alanı isteğin kimliğidir (benzersiz kimlik ya da özet; okunur metin taşıyamaz) ve değişmez. Sabotaj: motorun kimliği yalnız geçiş satırına konur, olaya isteğin kimliği verilir · adım: CK-06 · dilim: DL-5 · test: entegrasyon
- [ ] AC-27 (zorunlu) — Kısıtlı görevde karar başarılı olduğunda da reddedildiğinde de merkezi iz kaydının Metadata, BeforeState ve AfterState alanlarında yorum, kanıt, imza kimliği, reddedilen ham değer ve çağıranın ilişki değeri (`ClientCorrelation`) bulunmaz; ret kaydı yalnız alan adını ve ret nedenini taşır; yapan kullanıcı platformun ortak kuralıyla maskeli yazılır. Gerçek `AuditBehavior` ve `AuditService` ile, kaydın bütün metninde işaret metni aranarak **ayrı ayrı** ölçülür: beş komutun her birinde listede olmayan neden kodu; geçersiz devir hedefi; bilgi istemede dolu hedef; bulunamayan görev; işleyicide okuma hatası. Kısıtlı **olmayan** görevde beş komutun başarı ve ret kaydı bugünkü anahtar ve değerlerin aynısıdır, `ClientCorrelation` dahil. Sabotaj, ayrı ayrı: bir komut ham `ReasonCode`'u ya da hedefi üst veriye yeniden kendisi koyar; değer kısıt okunmadan bırakılır; istemci ilişki değeri boşaltılmaz; değer kısıtlı olmayan işte de tutulur; başarı ve ret yolunda yorum yazılır · adım: CK-06 · dilim: DL-5 · test: entegrasyon
- [ ] AC-28 (zorunlu) — Kısıtlı örneğe yükseltme kuralı doğrudan veri olarak eklendiğinde yükseltme taraması bu örnekte görev aktarmaz, atama ve geçiş kaydı yazmaz · adım: CK-06 · dilim: DL-5 · test: entegrasyon
- [ ] AC-29 (zorunlu) — Senaryo 21 (motor kısmı): kısıtlı görevde yorumlu karar 400 alır; yorumsuz geri çevirme çağıranın seçtiği ilişki kimliğiyle işlenir ama o değer kayda yazılmaz; genel uçtan başlatma 400 alır; sonunda dört kayıt türünde serbest metin ve görünen bağlam yoktur · adım: CK-05, CK-06 · dilim: DL-5 · test: uçtan uca
- [ ] AC-30 (zorunlu) — Kısıtlı olmayan şablonlarda (MDM, TimeEntry, Tasks, CRM, Inventory) eylemler bugünkü gibi çalıştığında var olan motor testleri değişmeden yeşildir · adım: teknik · dilim: DL-5 · test: entegrasyon
- [ ] AC-31 (zorunlu) — Kısıtlı görev motorun görev ekranında açıldığında ekran yorum kutusunu ve "bilgi iste"yi göstermez; neden kodunu yalnız görevin listesinden seçtirir; yineleme anahtarını kendisi üretir · adım: CK-06 · dilim: DL-6 · test: görünüm
- [ ] AC-32 (zorunlu) — Kısıtlı görevde ekrandan karar verildiğinde istek gövdesinde yorum alanı olmaz; motor reddederse hata mesajı kaynak dosyasından, bölüm 7 karar 7'de verilen dillerin hepsinde görünür · adım: CK-06 · dilim: DL-6 · test: uçtan uca
- [ ] AC-33 (zorunlu) — Kısıtlı olmayan görev açıldığında ekran yorum kutusunu ve bütün eylemleri bugünkü gibi gösterir · adım: CK-06 · dilim: DL-6 · test: görünüm
- [ ] AC-34 (zorunlu) — Kısıtlı görevde genel iptal istendiğinde (gövde metinli ya da metinsiz) sistem 409 ile reddeder; görev ve örnek değişmez, geçiş kaydı yazılmaz; görev yalnız güvenilir iptalle (geri çekme) kapanır · adım: CK-25 · dilim: DL-5 · test: entegrasyon
- [ ] AC-36 (zorunlu) — Kullanıcı yalnız girdideki izni taşıdığında (İK için `mod0251.employee.submit`) kısıtlı iş güvenilir yoldan başlar; o izin yeni belirteçte yoksa 403 `WORKFLOW_DELEGATED_USER_FORBIDDEN` döner ve örnek, görev, atama, geçiş kaydı yazılmaz. Sabotaj: dolu alan yok sayılır · adım: CK-05 · dilim: DL-7 · test: entegrasyon
- [ ] AC-37 (zorunlu) — Aynı kullanıcı genel başlatma ucunda 403 alır. Sabotaj: genel ucun izin denetimi kaldırılır · adım: CK-05 · dilim: DL-7 · test: entegrasyon
- [ ] AC-38 (zorunlu) — Yalnız `platform.workflow.instances.start` taşıyan kullanıcı dolu girdili işi başlatamaz (403). Sabotaj: iki izinden biri yeterli sayılır · adım: CK-05 · dilim: DL-7 · test: entegrasyon
- [ ] AC-39 (zorunlu) — Alanı boş girdilerde var olan MDM testleri değişmeden yeşildir; izinsiz kullanıcı bozuk gövdeyle de 403 alır, 400 değil. Sabotaj: denetim bütün istemciler için gövdeden sonraya alınır · adım: teknik · dilim: DL-7 · test: entegrasyon
- [ ] AC-40 (zorunlu) — Dolu girdinin izni yalnız o girdiye geçerlidir: istemcinin başka nesne türü ya da şablonla isteği `WORKFLOW_TRUSTED_START_FORBIDDEN` alır. Sabotaj: istemcinin herhangi bir girdisine bakılır · adım: teknik · dilim: DL-7 · test: entegrasyon
- [ ] AC-41 (zorunlu) — Dolu girdi kısıtlı olmayan şablona giderse 403 döner ve kayıt oluşmaz. Sabotaj: şablon denetimi kaldırılır · adım: teknik · dilim: DL-7 · test: entegrasyon
- [ ] AC-42 (zorunlu) — Boş metin, başta, sonda ya da **içte** boşluk (`mod0251.employee submit`), joker, kontrol karakteri ya da 200 karakterden uzun izin adıyla servis açılmaz. Sabotaj: denetim atlanır; ayrıca içteki boşluk denetimi tek başına silinip yalnız `IsExact` bırakılır · adım: teknik · dilim: DL-7 · test: birim
- [ ] AC-43 (zorunlu) — 100 adaylı kısıtlı başlatma geçer ve 100'ü de atama kaydındadır; 101 aday 400 alır ve kayıt yazılmaz. Sabotaj: liste 100'de kesilir · adım: CK-05 · dilim: DL-4 · test: entegrasyon
- [ ] AC-44 (zorunlu) — Kısıtlı görev devredildiğinde; devredilip onaylandığında; devredilip güvenilir iptalle kapatıldığında `start-result` 200 döner, iş, görev ve **ilk atama kaydı** kimliği ilk yanıttakiyle aynıdır, durum günceldir. Devirden sonra yinelenen `start` 409 verir, `start-result` 200 döner. Atama kaydı bulunmayan, başka işe ait olan, `ResolverSource` değeri `delegate_request` olmayan ya da devir günlüğü bulunmayan görev 409 alır; şablon kaydı okunamazsa da 200 dönmez. Kısıtlı olmayan şablonda yanıt değişmez. Sabotaj, ayrı ayrı: eski eşitlik geri konur; denetim tümden kaldırılır; `ResolverSource` denetimi silinir; günlük denetimi silinir; yanıta bugünkü kaydın kimliği yazılır · adım: CK-05, CK-06 · dilim: DL-5 · test: entegrasyon
- [ ] AC-45 (zorunlu) — İş açıkken kullanıcının izni alınır: aynı anahtarla başlatma 403, `start-result` 200, ardından aynı kullanıcının güvenilir iptali 200 döner ve iş kapanır. Sabotaj: iptalde `RequiredPermission` aranır · adım: CK-25 · dilim: DL-7 · test: entegrasyon
- [ ] AC-46 (zorunlu) — Kısıtlı işte yarım kalmış başlatma `start-result`'ta 409 `WORKFLOW_START_NOT_COMPLETED` döner; kurtarma kapattıktan sonra hiç görülmemiş anahtarla aynı 404'ü verir. Yinelemede "onaylayacak kimse yok" diye kapatılan başlatma, kurtarma taramasından sonra da 409 `WORKFLOW_START_NOT_COMPLETED` kalır; aynı ret ilk çağrıda gelirse `start-result` 404'tür. Sabotaj: kapatılmış kayıt 200 döner; ayrıca kapatma nedeni ayrımı kaldırılır · adım: CK-05 · dilim: DL-4 · test: entegrasyon
- [ ] AC-47 (zorunlu) — Kısıtlı işte `terminal-decision-evidence`: iş açıkken, devredilmiş olsa da, 409 `WORKFLOW_DECISION_NOT_TERMINAL`; onay ya da geri çevirmeden sonra 200 ve karar, kararı verenin kullanıcı kimliği (devirden sonra devralanın) ve sabit listedeki neden kodu; güvenilir iptalden sonra 409 `WORKFLOW_INSTANCE_CLOSED_WITHOUT_DECISION` döner. Yarım kalmış kısıtlı başlatmada görev **ve atama kaydı** yazılmışsa adayın onayı 409 `WORKFLOW_START_NOT_COMPLETED`, atama kaydı henüz yazılmamışsa 404 `WORKFLOW_ASSIGNMENT_SNAPSHOT_NOT_FOUND` alır; iki hâlde de karar yazılmaz. Sabotaj, ayrı ayrı: iptal edilmiş iş "tutarsız" sayılır; tamamlanmamış başlatma denetimi (`StartIsIncomplete`) silinir · adım: CK-06, CK-25 · dilim: DL-5 · test: entegrasyon
- [ ] AC-48 (zorunlu) — Kısıtlı **olmayan** süreç içi akışta (MOD-0280-FU02'nin dayandığı) şunlar değişmez: aynı anahtar ve aynı olgularla yinelenen başlatma aynı işi döndürür, şablonun yeni sürümü yayımlanmış olsa da; başlatan olmayan aktörün süreç içi iptali, yükseltilmiş görevde `AllowEscalated: true` ile de, geçer; aynı iptal anahtarını **başka kişi** yinelerse 403 `WORKFLOW_ACTOR_DENIED`; görevi yazılmamış yarım başlatmayı `SupersedeWorkflowHalfStartCommand` kapatır, **görevi olan işi kapatmaz** (409 `WORKFLOW_START_NOT_ABANDONED`); "bilgi iste"den sonra görev onaylanabilir ve geri çevrilebilir; yorum istemeyen tanımda yorumsuz geri çevirme geçer. Genel başlatmanın parmak izi (`generic-start-v1`) testte **elle dondurulmuş formülle** bayt bayt karşılaştırılır; eski biçimde saklanmış kaydın yinelenmesi aynı işi döndürür. Var olan testler sayılır, eksik olan yazılır. Sabotaj, ayrı ayrı: genel parmak izine kısıt işareti (hep `false` olsa da) eklenir → donmuş formül; süreç içi iptale başlatan koşulu konur; yineleme etkin sürümü karşılaştırır · adım: teknik · dilim: DL-8 · test: entegrasyon

## 6. Teslim dilimleri

| dilim | ad | kapsadığı bölümler | süreç adımı | ölçütler | bağımlı | gerekli kanıt seviyesi | plan yetenek kimliği | plan MVP |
|---|---|---|---|---|---|---|---|---|
| DL-1 | Güvenilir yol izin listesi (taşınır) | Sözleşme, Acceptance Criteria, K-sozlesme-degisikligi. Sözleşme değişikliği | teknik | 1–6 | bağımsız | otomatik test | plan kimliği yok | hr-mvp-1 Ek-7 |
| DL-2 | Kısıtlı şablon ve alan kuralı (taşınır; DL-1'den bağımsız) | Sözleşme, Acceptance Criteria, K-veri-degisikligi. Veri değişikliği, K-hassas-veri. Hassas veri | teknik | 7–12 | bağımsız | otomatik test | plan kimliği yok | hr-mvp-1 Ek-7 |
| DL-3 | Okuma modelinde bayrak (taşınır) | Sözleşme, Acceptance Criteria, K-sozlesme-degisikligi. Sözleşme değişikliği | teknik | 13 | DL-2 | otomatik test | plan kimliği yok | hr-mvp-1 Ek-7 |
| DL-7 | Başlatmada istenen izin (A-17) | Sözleşme, Acceptance Criteria | CK-05, CK-25 | 4, 36–42, 45 | DL-1, DL-2 | otomatik test | plan kimliği yok | hr-mvp-1 Ek-7 |
| DL-4 | Başlatma, güvenilir iptal, kurtarma | Sözleşme, Acceptance Criteria, K-gozlem. Gözlemlenebilirlik, K-durum-akisi. Durum değiştiren akış | CK-05, CK-25 | 14–20, 35, 43, 46 | DL-1, DL-2 | otomatik test | plan kimliği yok | hr-mvp-1 Ek-7 |
| DL-5 | Görev eylemleri, yükseltme, merkezi iz, devredilmiş işte başlatma sonucu | Sözleşme, Acceptance Criteria, K-hassas-veri. Hassas veri, K-gozlem. Gözlemlenebilirlik | CK-05, CK-06, CK-25 | 21–30, 34, 44, 47 | DL-4 | otomatik test | plan kimliği yok | hr-mvp-1 Ek-7 |
| DL-8 | Süreç içi akışın korunması (İzin için testler) | Sözleşme, Acceptance Criteria | teknik | 48 | DL-5 | otomatik test | plan kimliği yok | hr-mvp-1 Ek-7 |
| DL-6 | Motorun görev ekranları | Acceptance Criteria, K-ekran. Ekran | CK-06 | 31–33 | DL-3, DL-5 | otomatik test ve görünüm | plan kimliği yok | hr-mvp-1 Ek-7 |

Kısıtlı bir şablon DL-4, DL-5 ve DL-7 kabul edilmeden hiçbir ortamda kullanıma açılmaz: işaret görünür ama motor metni hâlâ kabul eder.
DL-1…DL-3 taşınır, yeniden yazılmaz. Karşı taraf beklenirken DL-7, DL-4 ve DL-5 başlayabilir. Sıra: taşıma, DL-7, DL-4, DL-5, DL-8. DL-8 yalnız testtir ve İzin onayı kullanıma açılmadan önce biter; o güne dek var olan testler (AC-30) korur. DL-6 bu sıranın dışındadır (bölüm 7, karar 7).
Plan depoda olmadığı için `hr-mvp-1 Ek-7` değeri sürüm 1'den taşındı ve doğrulanmadı.

**Saat (ajan süresi, tahmin; hiçbiri koşularak ölçülmedi)**
Taşıma ve yeşil koşu 2–4 · DL-7 2–3 · DL-4 ve DL-5'in asıl işi 8–12 · AC-44 0,5–1 · merkezi izde ham değer, beş komut (F-01) 1,5–2,5 · karar 5'in (a) yolu 0,5–1 · AC-47 1–1,5 → işe giriş onayı için gereken **15,5–25**. DL-8 (AC-48) 1–2 → bu paketin toplamı, DL-6 hariç, **16,5–27**.
Karar 5'te (b) seçilirse (a)'nın 0,5–1 saati yerine 3–5 saat gelir.

**10 Ocak 2027 için gerekmeyenler:** DL-6 (tahmin yok; 7 dil) · DL-8, 1–2 saat (İzin 10 Ocak hesabının dışındadır) · karar 5'in (b) yolu, 3–5 saat · karar 6'daki eski denetim borcu. AC-44 de ertelenebilir (0,5–1 saat), ama ancak kiracıda devir izni kimseye verilmezse; öneri ertelememektir.

## 7. Açık kararlar
| # | Karar | Kim | Hangi dilimi bekletir |
|---|---|---|---|
| 1 | Kapandı — kısıtlı görevde genel iptal (metinli ya da metinsiz) 409 ile reddedilir; görev yalnız güvenilir iptalle (geri çekme, CK-25) kapanır (seçenek a; AC-34) | sahip (G-01), kutudaki cevap | bekletmiyor |
| 2 | Kapandı — FU06 numarası gizli içerikte kalır (Ö-1c). 9 Aralık 2026 kararının aynı numarayla andığı "görevi yalnız başlatan iptal eder" kuralının yeni numarasını ön sipariş ekibi ayırır; belgeleri bu paketin kapsamında değildir | sahip, 2026-12-25 (iş yeri defteri, "Sahip kararları" 57; kararı sunulan öneriye bıraktı) | bekletmiyor |
| 3 | Devredilmiş işte başlatma sonucu düzeltmesi (H-2) bu sürüme girsin mi? Bugün devirden sonra `start-result` hep 409 verir, İK isteği kilitlenir. Öneri: evet. Hayır denirse AC-44 ve "Başlatma sonucu" madde 3–5 çıkar; o zaman İK işinde devir de kapatılmalıdır | sahip | DL-5 (AC-44) |
| 4 | Yarım kalmış başlatmayı kapatan zamanlı iş (`WorkflowStartRecoverySweepJob`) **varsayılan kapalı** (`PlatformRecurringJobRegistrar.cs:214-229`); MOD-0251 sürüm 8 ise motorun kapattığını varsayar. İşe giriş şablonu bir ortamda kullanıma açılmadan önce o ortamda açılsın mı? **Etkisi yalnız İK değildir** ("Karar 4'ün etkisi"). Öneri: evet, ayrı işletim izniyle, süre varsayılan **30 dakika** kalarak ve önce sayım kipindeki sonuca bakılarak | sahip ve işletim | hiçbir kod dilimini; işe giriş şablonunun kullanıma açılmasını |
| 5 | Kısıtlı işte çağıranın okunur ilişki değeri (`ClientCorrelation`, 128 karaktere kadar) merkezi ize nasıl girmesin? Değeri ortak denetim kapısı ekler (`AuditService.cs:82-90`). Öneri: **(a)**, motorun kendi işleyicisi istek kapsamındaki değeri boşaltır; **başka modülün dosyası değişmez, izin gerekmez**. Paket (a) ile yazıldı; seçenekler aşağıda | sahip (bu sürümün «onayla»sı (a)'yı da kabul eder) | (a)'da hiçbiri; (b) seçilirse DL-5 (AC-27) MOD-0021 iznini bekler |
| 6 | Şablon oluşturma, yayımlama ve süre kuralı yazma komutları bugün denetimsiz (`Bilinen borç`); DL-2 bu üç dosyaya dokunur. Borç bu pakette mi kapansın? Öneri: hayır, ayrı küçük iş; kısıt işaretini yalnız katalog yazar, borç büyümez | sahip | bekletmiyor |
| 7 | DL-6 ne zaman ve kaç dilde? Ekranlar kiracı kabuğundadır ve kaynakları 7 dildedir; sürüm 1 "2 dil" yazıyor. Öneri: 11 Ocak 2027'den sonra, 7 dilde; o güne dek motor ekranında metin kutusu görünür, motor metni reddeder | sahip | DL-6 |

### Karar 4'ün etkisi

Zamanlı iş şablona ya da modüle göre **süzmez**; açıldığı ortamda bütün etkin kiracılarda çalışır:

- görevi hiç yazılmamış genel başlatmalar: Görevler onay, inceleme ve üst talepleri, Zaman Çizelgesi, CRM, Inventory, ileride İzin. İptal edilir; geçiş satırı, `WorkflowInstanceCompletedV1` olayı ve denetim kaydı yazılır;
- tamamlanmamış güvenilir başlatmalar: MDM ve İK. Yazılmış başlatma görevi geri çekilir; sonra `start-result` 404 verir. MDM bunu "başlamadı" okur;
- görevi olan işe dokunmaz. Bir kiracıda bir turda en çok 100 kapatma yapar.

Açmak için üç ayar birden gerekir: `BackgroundJobs:Enabled`, `BackgroundJobs:RegisterStandardJobs` ve `BackgroundJobs:EnabledJobs` altında işin adı.

Süre sınırı (`Workflow:StartRecovery:AbandonAfterMinutes`): en az 15 dakika (kod zorlar); **her tüketicinin bekleyişinden uzun** (MDM `StartSettleSeconds` varsayılan 2 dakika, kodu 60 dakikaya kadar izin verir; 25 dakikayı aşan bekleyişte süre en az "bekleyiş + 5"); **HCM'in süresinden kısa** (MOD-0251 önerisi 45 dakika). İş 10 dakikada bir koştuğu için kapanış "süre + 10" dakikayı bulur; HCM 45 dakikada kalırsa süre 34'ü geçmemelidir. İşletim kılavuzu: `docs/guides/operations/workflow-engine-recovery-runbook.md`.

### Karar 5'in seçenekleri

| Yol | Ne yapılır | Dokunulan yer ve izin | Bedeli | Saat |
|---|---|---|---|---|
| **(a) öneri** | İşleyici, iş kısıtlıysa istek kapsamındaki istemci ilişki değerini boşaltır | yalnız `Features/Workflow`; izin gerekmez | Aynı istekte **sonra** yazılan öteki denetim kayıtları da istemci değerini taşımaz. Görev kararı isteğinde bugün başka denetlenen komut görülmedi. İsteğin kendi ilişki kimliği, günlükler ve kısıtlı olmayan işler etkilenmez. Ortak kapının okuma sırasına dayanır; AC-27 bu sırayı ölçer | 0,5–1 |
| (b) | Ortak kapıya "bu kayda istemci ilişki değeri yazma" seçeneği eklenir | MOD-0021 (XMC-001 izni): `AuditRequestMetadata.cs`, `AuditBehavior.cs`, `AuditAppendRequest.cs`, `AuditService.cs` ve testleri. `CanonicalTransactionalAuditOutboxWriter.cs` **gerekmez**: beş komut o yoldan yazmaz | En açık sözleşme; ama üst veri işleyiciden önce alındığı için seçeneğin sonradan okunması da gerekir. Bütün denetlenen komutların geçtiği kod değişir, geniş test ister | 3–5 |
| (c) | AC-27'den istemci ilişki değeri çıkarılır | yok | Çağıran 128 karaktere kadar okunur metni merkezi ize yazabilir; K8 korunmaz. **Önerilmez** | 0 |
| (d) | Beş komut kendi denetim kaydını kendi yazar (`ITransactionOwnedAuditCommand`) | MOD-0021'in izinli komut listesi, denetim defteri | Kısıtlı olmayan işlerin izi de yeniden yazılır; en büyük değişiklik. **Önerilmez** | 6–10 |

(a) yolunda kaydın kendi ilişki alanı değişmez: benzersiz kimlik ya da SHA-256 özetidir (`AuditCorrelation.Resolve`), okunur metin taşıyamaz; AC-26 bunu açıkça yazar. Ham neden kodunu bu yolların **hiçbiri** çözmez; onu "Merkezi izde ham değer" kuralı çözer.

Verilmiş kararlar (iş yeri defteri, 24–25 Aralık 2026): Ö-1c, numara; A-17, "yalnız İK izni"; A-2, işe giriş onayı DL-4 ve DL-5 bitmeden açılmaz; Ö-1b, iki belge bu dala alındı. Bunlar bu sürümün «onayla»sı değildir.

Kodlamada doğabilecekler öneri olarak koşullu bölümlerdedir; karar değildir.

## K-hassas-veri. Hassas veri
| Soru | Cevap | AC | Dilim |
|---|---|---|---|
| Veri sınıfı | işe giriş kişisel verisi ve gerekçe (K8); motor hiçbirini tutmaz | 21 | DL-5 |
| Maskeleme | iki ayrı şey: yapan kullanıcının kimliği merkezi izde platformun bütün denetimlerdeki ortak kuralıyla maskeli yazılır (bu paket değiştirmez); işe giren kişinin verisi, yorum, kanıt, reddedilen ham değer ve çağıranın okunur ilişki değeri hiçbir kayda yazılmaz, maskeli olarak da yazılmaz (bölüm 4, "Merkezi izde ham değer") | 27 | DL-5 |
| Sunucu tarafı denetim | kayıtları yazan katmanda; uç doğrulayıcısı tek başına yetmez; süreç içi çağıranlar da kapsanır | 18 | DL-4 |
| Kiracı ayrımı | değişmez; bayrak kiracı kaydındadır, kiracı API'si yazamaz | 8 | DL-2 |
| Sır yönetimi | izin listesi yapılandırmadadır, sır değildir; servis anahtarı bugünkü sır yolundadır, depoya sır girmez | 4 | DL-1 |

## K-sozlesme-degisikligi. Sözleşme değişikliği
| Soru | Cevap | AC | Dilim |
|---|---|---|---|
| Tüketiciler | MDM güvenilir istemcisi; Görev Merkezi sağlayıcısı ve dağıtıcısı; TimeEntry, Tasks (süreç içi); MOD-0280-FU02 İzin (süreç içi, kısıtlı değil; henüz kodu yok); MOD-0251 (güvenilir yol, kısıtlı; henüz kodu yok); CRM, Inventory (genel uç) | 30 | DL-5 |
| Geriye uyum | yalnız eklenen alanlar (`restrictedContent`, `reasonCodes`, ilişki kimliği); kısıtlı olmayan şablonda yanıt aynı | 13 | DL-3 |
| İki sürümün birlikte çalışması | gerekmez: izin listesinde MDM girdileri aynen kalır; `RequiredPermission` yazılmayan girdi bugünkü gibi çalışır | 2 | DL-1 |
| İki yerde yazılan bilgiyi bağlayan test | servis adı ile izin listesi girdisi aynı testte sınanır | 1 | DL-1 |
| Öneri (karar değil) | ret kodu ve yanıt alanı adları ad önerisidir. MDM istemcisi 2000/256 sınırlarıyla, Platform 1000/128 ile çalışıyor; bu fark bu paketin işi değil | 17 | DL-4 |

## K-gozlem. Gözlemlenebilirlik
| Soru | Cevap | AC | Dilim |
|---|---|---|---|
| İlişki kimliği | kısıtlı türde motor üretir ve yanıtta döner; geçiş kaydına ve tamamlanma olayına o yazılır, gelen değer yazılmaz | 17 | DL-4 |
| Denetim olayı | merkezi izde alan adı ve ret nedeni; istemci ilişki değeri yazılmaz | 27 | DL-5 |
| Nasıl yazılmaz | beş komutun üst verisi "önce tut, sonra bırak" kuralına uyar; istemci ilişki değeri istek kapsamında boşaltılır (bölüm 4; bölüm 7, karar 5). İkisi de ortak kod değişmeden yapılır. `LoggingBehavior` yalnız komut adını yazar | 26, 27 | DL-5 |
| Log | ret logunda değer yok, yalnız alan adı | 21 | DL-5 |

## K-durum-akisi. Durum değiştiren akış
| Soru | Cevap | AC | Dilim |
|---|---|---|---|
| Tekrar güvenliği | yineleme anahtarı kısıtlı türde zorunlu ve biçimi denetlenir; §17 DL-2 tekrar sözleşmesi değişmez | 15 | DL-4 |
| Yarıda kalan iş | kurtarma yalnız motor değerleriyle yazar; motorun kendi kodları ve sistem aktörü listesi koddan alınır (öneri) | 18 | DL-4 |
| Eşzamanlılık | değişmez; ret her yazmadan önce olur | 14 | DL-4 |

## K-veri-degisikligi. Veri değişikliği
| Soru | Cevap | AC | Dilim |
|---|---|---|---|
| Şema | şablona bayrak (varsayılan `false`), sürüm tanımına neden listesi | 7 | DL-2 |
| Göç ve geri doldurma | yok: var olan şablonlar kısıtlı değildir; kayıtlar değişmez | 9 | DL-2 |
| Tohum veri | katalog girdisi; işe giriş girdisi MOD-0251 DL-4'ün işi (ayrı izinle) | 7 | DL-2 |
| Geri alma ve silme | bayrak kapatılamaz; denetim ve geçiş kayıtları değişmez; kısıtlı şablon kurulduktan sonra kod geri alınmaz (bölüm "Geri alma") | 9 | DL-2 |

## K-ekran. Ekran
| Soru | Cevap | AC | Dilim |
|---|---|---|---|
| Yerleşim | `Views/Platform/Workflow/Tasks.cshtml` ve `Index.cshtml`; ikisinde de `Layout = "_LayoutTenantShell"` açıkça yazılıdır ve değişmez (ikisi de satır 8) | 31 | DL-6 |
| Ekran kalıbı | var olan motor görev ekranları (Tasks, Index) değişir; yeni ekran yok | 31 | DL-6 |
| Durumlar ve klavye | var olanlar değişmez; ret hatası bugünkü hata alanında | 32 | DL-6 |
| Metin | yeni etiket ve hata metni kaynak dosyasında; diller bölüm 7 karar 7'de verilir (öneri 7 dil) | 32 | DL-6 |
| Seçim listesi kaynağı | görev okumasındaki `reasonCodes` | 31 | DL-6 |

## Dependencies

| Ne | Nerede | Bu pakette hangi işi bekletir |
|---|---|---|
| İK'nın iş akışı belirteci alabilmesi (`Diten.HCM` → `TRUSTED_WORKFLOW_CONSUMER`) | MOD-0033 ailesi, ayrı paket ve izin (MOD-0251 Ö-3) | Kodu bekletmez; İK ile uçtan uca kabul onu bekler |
| Kısıtlı işe giriş şablonu ve İK girdisi | MOD-0251 DL-4; `Seed/workflow-templates/product-identity-templates.json` ve geliştirme ayarı için **ayrı söz ister, verilmedi** | Hiçbirini; testler kendi şablonunu ve girdisini kurar |
| Ortak denetim kapısı | MOD-0021; dosyası **değişmez** (bölüm 7, karar 5, yol (a)). Yalnız (b) seçilirse izin gerekir | Hiçbirini |
| Görev Merkezi kartı (kısıtlı işte geri çevirme ve "bilgi iste" yok, devirde not yok) | MOD-0024 (MOD-0251 Ö-8, **izin verilmedi**) | Hiçbirini; motor bu çağrıları zaten reddeder |
| MOD-0023-FU05 (onaylı, kodu yok) | aynı motor dosyaları | Aynı anda yazılmaz |
| `TrustedServiceTokenValidationExtensions.cs` | Ana dala girmemiş beş dalda aynı değişiklik var (`origin/chore/ct/wms-ct-01`, dört `origin/feature/sce/…`) | Sonra giren elle birleştirir; AC-1 ve AC-3 yeniden koşar |

Bu paketi bekleyenler: MOD-0251 DL-4 (bütünü); MOD-0288 Ö-4a ve Ö-4b (yalnız taşıma). MOD-0280-FU02 beklemez; onun Repo Scope'u motor dosyası saymaz, ortak dosya bulunmadı.

### Tüketicinin beklediği

| Paket | Beklenti | Karşılığı |
|---|---|---|
| MOD-0251 sürüm 8 | Gönderende yalnız `mod0251.employee.submit` aranır; genel başlatma izni verilmez | DL-7; AC-36…AC-38 |
| | Geri çekmede ayrı izin yok, başlatan olmak yeter; servis kimliğiyle iptal istenmez | "Başlatma sonucu" madde 6 ve 7; AC-45 |
| | `start-result`: 200, 404, 409 "tamamlanmadı", 409 "tutarsız" ayrı ayrı okunur | madde 2–4; AC-44, AC-46 |
| | Karar arka planda okunur; "kararsız kapandı" ayrı koddur; tamamlanmamış başlatmada karar alınmaz | AC-47 |
| | Yinelenen iptal ikinci geçiş satırı yazmaz | AC-35 |
| | Devredilen izinsiz kişinin onayını **HCM** işletmez; motor onu kabul eder, kararı verenin kimliğini bildirir | AC-25, AC-47 |
| | Motora kişisel veri gitmez; nesne kimliği ve yineleme anahtarı benzersiz kimliktir, neden kodları sabittir | Alanlar; AC-15, AC-22 |
| | Ö-3'ün (İK belirteci) sahibini "MOD-0018" diye yazar; servis–alıcı çift tablosunun sahibi MOD-0033'tür | bölüm 2; o paketin sıradaki sürümüne not |
| MOD-0280-FU02 sürüm 16 | Kısıtlı şablon **kullanmaz**; motoru süreç içinden, başlatma, iptal ve yarım başlatma kapatma komutlarıyla çağırır | AC-30, AC-48 (DL-8) |
| | İzin kartının kapatılması MOD-0024'ün işidir; motordan değişiklik istemez | kapsam dışı |

**Kural.** Başlatmanın yinelenmesinde gelen 403 de "iş yok" demek değildir ("Başlatma sonucu" madde 1). MOD-0251 DL-4 iş metni taslağa dönmeden önce `start-result` sorar.

## Repo Scope

DL-1…DL-3, taşınan 39 dosya (`ce376a66f..e604ddb08` farkı, tek commit, başka değişiklik yok):

- Platform üretim, 24: `services/Diten.Platform/src/` altında
  - `Diten.Platform.API/Security/`: `ConfiguredTrustedWorkflowStartAuthorizationPolicy.cs`, `TrustedServiceTokenValidationExtensions.cs`, `TrustedWorkflowConsumerRequestExecutor.cs`
  - `Diten.Platform.Application/Features/Workflow/`: `WorkflowModels.cs`, `WorkflowRestrictedContentReads.cs`
  - aynı klasörde `Commands/`: `CreateWorkflowDefinitionCommand.cs`, `PublishWorkflowDefinitionCommand.cs`, `WorkflowCatalogWrite.cs`
  - `Handlers/CommandHandlers/`: `CreateSlaEscalationRuleHandler.cs`, `CreateWorkflowDefinitionHandler.cs`, `PublishWorkflowDefinitionHandler.cs`
  - `Handlers/QueryHandlers/`: `GetMyWorkflowTasksHandler.cs`, `GetWorkflowInstanceByIdHandler.cs`, `GetWorkflowInstanceHistoryHandler.cs`, `GetWorkflowInstanceListHandler.cs`, `GetWorkflowInstancesByObjectsHandler.cs`, `GetWorkflowTaskListHandler.cs`
  - `Operations/`: `EnsureWorkflowTemplatesCommandLine.cs`, `WorkflowTemplateCatalog.cs`; `Validators/`: `RestrictedWorkflowDefinitionRules.cs`
  - `Diten.Platform.Domain/`: `Entities/Workflow/WorkflowTemplate.cs`, `Entities/Workflow/WorkflowTemplateVersion.cs`, `Repositories/IWorkflowRepositories.cs`; `Diten.Platform.Infrastructure/Persistence/Repositories/WorkflowRepositories.cs`
- Platform test, 14: `services/Diten.Platform/tests/Diten.Platform.Application.Tests/` altında
  - `Security/`: `TrustedServiceTokenValidationTests.cs`, `TrustedWorkflowConsumerSecurityTests.cs`, `TrustedWorkflowStartAuthorizationPolicyTests.cs`
  - `Workflow/`: `GetMyWorkflowTasksHandlerTests.cs`, `RestrictedContentDefinitionRulesTests.cs`, `RestrictedContentFieldsArchitectureTests.cs`, `RestrictedContentReadModelHttpMongoTests.cs`, `RestrictedContentTemplateMongoTests.cs`,
    `TrustedWorkflowCancellationMongoTests.cs`, `WorkflowCandidateDecisionMongoTests.cs`, `WorkflowCrossServiceTests.cs`, `WorkflowInstanceStartTests.cs`, `WorkflowRetentionReadMongoTests.cs`, `WorkflowStartRecoveryMongoTests.cs`
- MDM test, 1: `services/Diten.MdmService/tests/Diten.MdmService.Application.Tests/Workflow/PlatformProductIdentityWorkflowClientTests.cs`

DL-7: `Diten.Platform.API/Configuration/TrustedWorkflowStartAuthorizationOptions.cs`, `Security/ConfiguredTrustedWorkflowStartAuthorizationPolicy.cs`, `Security/TrustedWorkflowConsumerRequestExecutor.cs`, `Controllers/Internal/InternalTrustedWorkflowConsumerController.cs`;
`Features/Workflow/` altında `Services/ITrustedWorkflowStartAuthorizationPolicy.cs`, `Services/IWorkflowInstanceStartCoordinator.cs`, `Services/WorkflowInstanceStartCoordinator.cs`, `Commands/StartTrustedWorkflowInstanceCommand.cs`, `Handlers/CommandHandlers/StartTrustedWorkflowInstanceHandler.cs`;
testler: `Security/` altındaki üç dosya, `Workflow/TrustedWorkflowStartAuthorizationTests.cs`, `Workflow/ItemActivationTrustedStartAuthorizationTests.cs`. `IsAuthorized` imzası ve `TrustedWorkflowStartAuthorizationRequest` kaydı değişmez: kimlik servisinin testleri de onları kullanır.

`Security/ITrustedWorkflowConsumerRequestExecutor.cs` yalnız yürütücünün dağıtım imzası değişirse.

DL-4 ve DL-5: `Features/Workflow/` altında `Services/WorkflowInstanceStartCoordinator.cs`, `Services/TrustedWorkflowCancellationCoordinator.cs`, `Handlers/CommandHandlers/` içinde:

- DL-4: `StartTrustedWorkflowInstanceHandler.cs`, `StartWorkflowInstanceHandler.cs`, `CancelTrustedWorkflowInstanceHandler.cs`, `CloseAbandonedWorkflowStartHandler.cs`, `SupersedeWorkflowHalfStartHandler.cs`
- DL-5, `Commands/` içinde: `ApproveWorkflowTaskCommand.cs`, `RejectWorkflowTaskCommand.cs`, `DelegateWorkflowTaskCommand.cs`, `RequestInfoWorkflowTaskCommand.cs`, `CancelWorkflowTaskCommand.cs` ve ortak üst veri sözlüğü için yeni `WorkflowTaskAuditMetadata.cs` (ad önerisi)
- DL-5, `Handlers/CommandHandlers/` içinde: `ApproveWorkflowTaskHandler.cs`, `RejectWorkflowTaskHandler.cs`, `DelegateWorkflowTaskHandler.cs`, `RequestInfoWorkflowTaskHandler.cs`, `CancelWorkflowTaskHandler.cs`, `RunWorkflowEscalationsHandler.cs`, `WorkflowTaskTransitionSupport.cs`, `WorkflowTerminalTransitionWriter.cs` (yalnız `WorkflowTransitionSeams` kaydı: şablon, sürüm ve ilişki bağlamı işleyicilere buradan gelir)
- DL-8: yalnız `Workflow/` testleri

Ayrıca `Handlers/QueryHandlers/GetTrustedWorkflowStartResultHandler.cs` (yalnız AC-44), `WorkflowModels.cs`; `Diten.Platform.API` altında `Models/Workflow/` içindeki üç dosya (`TrustedWorkflowConsumerRequestParser.cs`, `TrustedWorkflowConsumerRequestModels.cs`, `WorkflowTaskTransitionTransportModels.cs`), `Controllers/Internal/InternalTrustedWorkflowConsumerController.cs`, `Controllers/WorkflowDefinitionsController.cs`; `Workflow/` ve `Security/` testleri (`TrustedWorkflowStartRecoveryMongoTests.cs`, `WorkflowCandidateDecisionMongoTests.TerminalEvidence.cs` dahil).
DL-6: `frontend/Diten.Web/Views/Platform/Workflow/` ve `wwwroot/assets/js/Platform/Workflow/` içinde görev ekranının (`Tasks`, `Index`) dosyaları ile `Resources/Views/Platform/Workflow/WorkflowIndex.*.resx`; bölüm 7 karar 7 verilmeden başlamaz.
Belgeler: bu paket, karar kaydı ve `execution/registries/module-implementation-status.md` içindeki MOD-0023 notu (satır 105, bugün "not built" der). Modül kayıt defterindeki FU06 satırı kapsamda **değildir**; ayrı bir değişiklikle yazılır.
Bunların dışında bir dosya gerekirse işçi durur ve sorar.

## Protected Paths

Şablon kataloğu (`Seed/workflow-templates/**`) ve her `appsettings*.json` (İK şablonu ve girdisi ayrı izindir); `services/Diten.AuthService/**`, `services/Diten.HcmService/**`, `services/Diten.MdmService/src/**`; ortak denetim kodu (MOD-0021: `Contracts/Audit/**`, `Contracts/Behaviors/AuditBehavior.cs`, `Features/Audit/**`) ve `services/Diten.Platform.Common/**`;
Görev Merkezi, Görevler ve Zaman Çizelgesi dosyaları; `gateway/**`; `frontend/**` (DL-6 dışında); `.antigravity/**`; `execution/approvals/**`; `execution/registries/**` (gerçekleşme durumu satırı dışında). Bu paketin onayı başka modüle yazma izni **vermez**.

## Geri alma

1. DL-1…DL-3 tek commit'tir. Hiçbir ortamda kısıtlı şablon **kurulmadıysa** geri alınabilir; şema göçü yoktur, eklenen alanlar okunmaz.
2. DL-7 ayrı commit'tir; İK girdisi ayardan çıkarıldıktan sonra geri alınır. Girdi dururken geri alınırsa alan yok sayılır ve İK uzmanı 403 alır; yetki **artmaz**.
3. Kısıtlı şablon **kurulduktan sonra** eski koda dönülmez: eski kod işareti tanımaz ve metni kabul eder. Önce İK girdisi çıkarılır, açık kısıtlı işler sonuçlandırılır ya da güvenilir iptalle kapatılır; sonra ileri yönde düzeltme yapılır.
4. Geri alma denetim ve geçiş kayıtlarını silmez.

## Bölüm eşlemesi (`module-pack-standard`)

| Standart bölüm | Bu pakette |
|---|---|
| Module Summary; Ownership | 1; 2 ve 3 |
| Owned Objects; Entity Fields; Validation Rules | 4 (Nesneler, Alanlar) |
| Repo Scope; Protected Paths | aynı adla |
| Dependencies | aynı adla; ayrıca 3 |
| Runtime Constraints; Failure Path to Verify | 4, K-hassas-veri, K-durum-akisi; 5 |
| Layout & Shell; Frontend File Contract | K-ekran; yeni ekran yok, DL-6 var olan iki ekranı değiştirir |
| Backend File Convention | Repo Scope; klasör ve adlar bugünkü `Features/Workflow` düzenidir |
| Authorization Convention | 4 (İşlemler, "Güvenilir başlatmada istenen izin") |
| Gateway / API Routing | Gerekmez; yeni uç yok, güvenilir uçlar dışarı açılmaz |
| Acceptance Criteria; Test Expectations | 5; her ölçütte test türü. Eşzamanlılık ve kayıt ölçütleri gerçek Mongo ister |
| Ready-for-dev Checklist | aynı adla |
| Implementation Notes; Follow-up Items | aynı adla |
| Audited Events | 4 (Denetlenen olaylar) |
| Teslim dilimleri | 6 |

## Ready-for-dev Checklist

- [x] Kimlik ön kontrolü: `verify_module_id.py . --check-id MOD-0023-FU06 --parent MOD-0023 --name "Workflow restricted content and trusted service path for HR"`, 2026-12-25, çıkış 0
- [x] 41 dosya ölçüldü: 32'si ana dalda (`b321fb4b6`) kaynağın tabanıyla (`ce376a66f`) birebir aynı, 9'u yeni
- [x] Ö-1c: numara sözü, 2026-12-25
- [ ] Kayıt defterine FU06 satırı (ayrı değişiklik)
- [ ] Bu sürümün bağımsız incelemesi ve ikinci araç denetimi (risk YÜKSEK)
- [ ] Bu sürümün sha256'sıyla «onayla»: sahip ve, risk YÜKSEK olduğu için, paketi yazmamış yetkili ikinci kişi; sonra onay satırı
- [ ] Bölüm 7, karar 3 (DL-5'ten önce); karar 5 bu sürümün «onayla»sıyla kapanır
- [ ] Taşınacak kodda sır, e-posta ve kişi adı taraması; 2026-12-25 ön taramasında kişi adı **taranmadı**

## Implementation Notes

- **Taşıma yolu.** Dal birleştirilmez (116 ilgisiz commit gelir). 39 dosya `ce376a66f..e604ddb08` farkından tek commit'le alınır, mesajda kaynak yazar; 39/39 dosya kimliği kaynakla karşılaştırılır. Sonra Platform, MDM ve kimlik servisi testleri, ardından AC-1…AC-13 ana dal tabanında yeniden koşar.
- **DL-7 neden yalnız alan eklemek değil.** Bugün izin, gövde okunmadan önce aranır (`TrustedWorkflowConsumerRequestExecutor.cs:294-299`, gövde `:301`); o anda hangi onay türü istendiği bilinmez.
- **AC-44.** Eşitlik `GetTrustedWorkflowStartResultHandler.cs:85`'tedir; devir görevin atama kaydını `WorkflowTaskTransitionSupport.cs:515`'te değiştirir, yeni kaydın kimliğini `DeriveDelegateSnapshotId` (`:1106-1112`) türetir. O işlev paylaşılır, kopyalanmaz. Kısıt burada şablon kaydından okunur; `WorkflowRestrictedContentReads` **yalnız burada** kullanılmaz: okunamayan şablonu "kısıtlı" sayabilir, bu da 200 verdirir. Görev kararlarında aynı eğilim güvenli yöndür ve kullanılır.
- **Ham değer kuralı.** Devir ve bilgi isteme işleyicileri bugün şablon deposunu almaz; bağımlılık kaydından eklenir. Depo verilmeden kurulan işleyici (eski test ikizleri) bugünkü gibi çalışır; üretim kaydının depoyu verdiğini var olan bağımlılık testleri ölçer. Kısıtlı olmayan onay ve devirde iş ile şablon için ek okuma gelir; davranış değişmez.
- **Çok adımlı onay.** Motor ara onayda ikinci geçiş satırına kendi yorumunu yazar (`next_step:…`, `WorkflowTaskTransitionSupport.cs:319`). Kısıtlı türde bu alan da boş kalır (Alanlar, `Comment`); AC-29 iki adımlı bir kısıtlı tanımla da koşar.
- **100 aday.** Sınır kodda vardır (`TrustedWorkflowConsumerRequestParser.cs:68`), testi görülmedi; kod değişmez, test eklenir.
- **Süre.** Motor bir güvenilir çağrıya en çok 2 saniye verir (`TrustedWorkflowConsumerRequestExecutor.cs:230`); 504 "iş açılmadı" demek değildir.
- **Ek sabotaj.** Taşınan bir dosya eski hâline döner → kimlik karşılaştırması; koordinatördeki şablon denetimi silinir → AC-41; `start-result` düzeltmesi bütün şablonlara açılır ya da okunamayan şablon "kısıtlı" sayılır → AC-44.
- **Doğrulanmadı.** Hiçbir şey derlenmedi, test koşulmadı; devir sonrası 409 kod okumasıdır. AC-36, DL-1…DL-3 tabanında kısıtlı başlatmanın çalıştığını varsayar; çalışmazsa DL-4'ten sonra ölçülür. Süreç belgesi ve plan depoda yoktur.

## Follow-up Items

- Ek-7'nin isteğe bağlı kısmı (devri kapatma, ortak ekranda yönlendirme): ayrı ek paket.
- Ortak denetim kapısına açık "istemci ilişki değeri yazma" seçeneği (karar 5, (b)): ikinci bir modül aynı ihtiyacı duyarsa MOD-0021'e önerilir.
- MDM'de devredilmiş işte `start-result` de 409 verir; kısıtlı olmayan davranış değişmesin diye burada düzeltilmez.
- "Görevi yalnız başlatan iptal eder" kuralı yazılınca: kısıtlı görevde genel iptal yönetici için de 409 kalır (AC-34); süreç içi iptal bugünkü gibi çalışır (AC-48).
- FU05 kodlanırsa "kısıtlı ve v2 tanım reddi" ölçütü ona eklenir.
