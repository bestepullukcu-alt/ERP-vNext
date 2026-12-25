---
id: MOD-0023-FU06
name: Workflow restricted content and trusted service path for HR
parent: MOD-0023
parent_name: Workflow Designer (Approvals/SLAs/Escalations)
domain: platform-shared-services
service: Diten.Platform
shell: platform
golden_reference: n/a
status: ready-for-dev
entity_base: TenantScopedEntity
form_field_count: 0
owner: platform-shared-services (MOD-0023 sahibi rolü)
risk: HIGH
risk_reason: Onay akışı ve güvenlik — servis kimliği kabulü, motorun bütün yazım noktalarında içerik kuralı, merkezi iz
branch: lane/mod-0023-restricted-content
started: 2026-12-09
target: TBD
pack_standard: short-v1
plan_row: hr-mvp-1/plan · sürüm 1 · MUST
business_process: hr-mvp-1/process-hire-to-exit · sürüm 1 · adım CK-05, CK-06, CK-25
conditional: [hassas-veri, sozlesme-degisikligi, gozlem, durum-akisi, veri-degisikligi, ekran]
---

## 1. Ne ve neden
Onay motoru (MOD-0023), kısıtlı işaretli bir onay türünün kayıtlarına kullanıcıdan ya da çağırandan serbest metin almaz. Güvenilir servis yolu da tek bir servis adına bağlı kalmaz, İK servisine açılır. Böylece işe giriş onayında kişisel veri motora girmez (süreç K8, K19). Roller: İK uzmanı, İK onaylayıcısı (kararı motora MOD-0251 ekranı ya da ortak ekran iletir).
Karşıladığı adımlar:
- CK-05: İK servisi işe giriş onay işini güvenilir yoldan başlatır. Motor yalnız biçimi denetlenmiş değer kabul eder, genel uçtan başlatmayı reddeder.
- CK-06: Onaylama, geri çevirme ve devir hangi ekrandan ya da çağrıdan gelirse gelsin metinsiz işlenir. "Bilgi iste" kapalıdır.
- CK-25: Geri çekmede İK servisi onay işini güvenilir iptalle, yorumsuz ve sabit listeden bir neden koduyla kapatır.

## 2. Kapsam
- Kapsam: Motorda iki iş yapılır.
  - Güvenilir iş akışı belirtecinde sabit servis adı yerine yapılandırmadaki izin listesi kullanılır.
  - Şablon düzeyinde "kısıtlı içerik" kuralı gelir. Bu kural yalnız ürün kataloğundan kurulur. Kayıtları yazan katmanda, altı yazım noktasının hepsinde ve süreç içi çağıranlarda uygulanır: genel başlatma, güvenilir başlatma, görev eylemleri, güvenilir iptal, yükseltme, kurtarma. Merkezi ize yazılanlar da kurala uyar. Okuma modelleri bayrağı ve neden listesini bildirir.

  Son dilim, motorun kendi görev ekranlarıdır.
- Kapsam dışı:
  - Görev Merkezi ekranı ve dağıtıcısı → MOD-0024 sahibine ayrı istek.
  - Zaman çizelgesi onay ekranı → o modülün sahibine ayrı istek.
  - Kimlik servisinin İK servis kimliği için belirteç vermesi (kitle politikası, geliştirme ortamı kurulumu) → MOD-0018 sahibine ayrı istek.
  - İşe giriş şablonunun kataloğa eklenmesi, İK'nın izin listesi girdisi ve servis kimliği → plan Ek-6 (MOD-0251, sıra 2).
  - Gerekçenin alınması ve K26 denetimi → MOD-0251.
  - Ek-7'nin isteğe bağlı kısmı (devri kapatma, ortak ekranda yönlendirme) → ileride ayrı bir ek paket.
  - Kimlik biçimli değerin içine bilerek veri kodlanması (gizli kanal) bu paketin konusu değildir.
- Kısıtlı olmayan şablonların davranışı değişmez.

## 3. Bağlar
| Kaynak | Atıf | Giren | Girmeyen |
|---|---|---|---|
| Süreç | `hr-mvp-1/process-hire-to-exit` (sürüm künyede) · sınıf Internal | adımlar CK-05, CK-06, CK-25; senaryolar 8 ve 21 (motor kısmı); kuralların motordaki kısmı: K8, K19; kaydın sahibi modül: MOD-0251 (onay işi MOD-0023) | adımlar CK-01, CK-02, CK-03, CK-04, CK-07, CK-08, CK-10, CK-19 → MOD-0251 (CK-07'de kişi kaydı MOD-0288); CK-05, CK-06, CK-25'in motor dışı kısmı (gerekçe, K26, "gerekçe girilmedi" kaydı, bildirim) → MOD-0251; senaryolar 1–7, 9–20 → MOD-0251; Görev Merkezi'nde başlık ve neden kutusu → MOD-0024; sürüm 1'de ayrılmış anahtarlar (CK-09, CK-11–CK-18, CK-20–CK-24, CK-26, CK-27) bu sürümde adım değildir |
| Plan | `hr-mvp-1/plan` · sürüm 1 · "Ek-7 zorunlu kısım: kısıtlı içerik ve güvenilir yolun İK servisine açılması" | Ek-7 zorunlu kısmının alan kuralı ve kanal listesi | Ek-7 isteğe bağlı kısmı; Ek-6 yapılandırması |
| Üst paket / var olan kod | MOD-0023 (§17 DL-1, DL-2); MOD-0023-FU05 | güvenilir tüketici yolu, yineleme sözleşmesi, `--ensure-workflow-templates` katalog komutu | FU05 paketi değişmez; kısıtlı tanım FU05 öğelerini yayımlamaz (AC-10, AC-17) |

## 4. Sözleşme
Nesneler ve uç noktalar

| Nesne | Tür | Açıklama | Dilim |
|---|---|---|---|
| `TrustedWorkflowStartAuthorization` izin listesi | sağlayıcı | iş akışı kitlesinde servis adı kaynağı; öteki üç kitle "Diten.MDM" kilidinde kalır | DL-1 |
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
| `RuntimeAssignmentSnapshot.ResolvedPrincipalId`, `CandidatePrincipalIds[]` | metin | evet | yalnız KK (`position:` yok) | DL-5 |
| `RuntimeAssignmentSnapshot.ResolverSource`, `TieBreakExplanation` | metin | evet | motorun sabit metni; çağıran değeri içermez | DL-5 |

İşlemler

| Adım | İşlem (iş diliyle) | Kim (rol) | Uç nokta | İzin anahtarı | Dilim |
|---|---|---|---|---|---|
| teknik | Güvenilir iş akışı belirtecini izin listesindeki servis adıyla kabul etme | sistem (güvenilir servis) | `POST /api/internal/v1/workflow/trusted-consumer/{start, start-result, cancel-preflight, cancel, terminal-decision-evidence}` | `TRUSTED_WORKFLOW_CONSUMER` servis belirteci + izin listesi (var olan yol; kullanıcı izni yok) | DL-1 |
| teknik | Katalogdan kısıtlı şablonu kurma ve yayımlama | sistem (işletim komutu) | `--ensure-workflow-templates` | işletim komutu (kullanıcı ucu yok) | DL-2 |
| teknik | Kiracı API'siyle şablon oluşturma (kısıtlı işaret alınmaz) | tanım yöneticisi | `POST /api/v1/workflow/definitions` | `platform.workflow.definitions.manage` | DL-2 |
| teknik | Kısıtlı şablonun yeni sürümünü kiracı API'siyle yayımlama (ret) | tanım yöneticisi | `POST /api/v1/workflow/definitions/{id}/publish` | `platform.workflow.definitions.publish` | DL-2 |
| teknik | Kısıtlı şablon için süre ve yükseltme kuralı yazma (ret) | yükseltme yöneticisi | `POST /api/v1/workflow/sla-rules` | `platform.workflow.escalations.manage` | DL-2 |
| teknik | Örnek, görev ve geçmiş okumasında kısıtlı bayrağı | izleyen kullanıcı | `GET /api/v1/workflow/instances`, `instances/{id}`, `instances/{id}/history`, `instances/by-objects`, `tasks`, `tasks/mine` | `platform.workflow.instances.view` | DL-3 |
| CK-05 | İşe giriş onay işini güvenilir yoldan başlatma | İK uzmanı (İK servisi aracılığıyla) | `POST /api/internal/v1/workflow/trusted-consumer/start` | servis belirteci + izin listesi girdisi (Ek-6) | DL-4 |
| CK-05 | Kısıtlı tanımı genel uçtan başlatma (ret) | başlatma izni olan kullanıcı | `POST /api/v1/workflow/instances` | `platform.workflow.instances.start` | DL-4 |
| CK-25 | Geri çekmede onay işini güvenilir yoldan kapatma | İK uzmanı, taslağın sahibi (İK servisi aracılığıyla) | `POST /api/internal/v1/workflow/trusted-consumer/cancel` | servis belirteci + `X-Delegated-Authorization` | DL-4 |
| CK-06 | Onaylama | İK onaylayıcısı | `POST /api/v1/workflow/tasks/{taskId}/approve` | `platform.workflow.tasks.approve` | DL-5 |
| CK-06 | Geri çevirme | İK onaylayıcısı | `POST /api/v1/workflow/tasks/{taskId}/reject` | `platform.workflow.tasks.reject` | DL-5 |
| CK-06 | Devir | İK onaylayıcısı | `POST /api/v1/workflow/tasks/{taskId}/delegate` | `platform.workflow.tasks.delegate` | DL-5 |
| CK-06 | Bilgi isteme (bu türde ret) | İK onaylayıcısı | `POST /api/v1/workflow/tasks/{taskId}/request-info` | `platform.workflow.tasks.request-info` | DL-5 |
| teknik | Kısıtlı görevde genel iptal (ret; görev yalnız güvenilir iptalle kapanır, bölüm 7 karar 1) | genel iptal izni olan kullanıcı (süreçte rolü yok) | `POST /api/v1/workflow/tasks/{taskId}/cancel` | `platform.workflow.tasks.cancel` | DL-5 |
| CK-06 | Motorun görev ekranından karar | İK onaylayıcısı | Web `Platform/Workflow` (Tasks, Index) → aynı uçlar | `platform.workflow.tasks.approve`, `platform.workflow.tasks.reject`, `platform.workflow.tasks.delegate` | DL-6 |

Denetlenen olaylar

| Komut | İşlem adı | Yol ya da istisna sınıfı + gerekçe | Dilim |
|---|---|---|---|
| Onayla, geri çevir, devret, bilgi iste, iptal (görev) | var olan olay adları | a (`AuditBehavior`); kısıtlı türde istemci ilişki değeri ve reddedilen çağrının ham değeri yazılmaz, yalnız alan adı ve ret nedeni | DL-5 |
| Genel başlatma, güvenilir başlatma, güvenilir iptal | yok | değişmez: bugün denetimsiz; bu paket denetim eklemez, kısıtlı türde yazılan da kurala uyar | DL-4 |
| Yükseltme, kurtarma, yetim kapatma (sistem) | var olan | değişmez; kısıtlı türde yalnız motor değerleri | DL-5 |

## 5. Acceptance Criteria

- [ ] AC-1 (zorunlu) — Güvenilir iş akışı belirtecinin servis adı izin listesindeki bir girdinin servis adına eşit olduğunda sistem belirteci kabul eder, listede olmayan adı reddeder (401); kodda "Diten.MDM" sabiti iş akışı kitlesi için kalmaz · adım: teknik · dilim: DL-1 · test: entegrasyon
- [ ] AC-2 (zorunlu) — İzin listesinde İK servisinin adıyla bir girdi olduğunda sistem o servisin belirteciyle girdideki şablon ve nesne türü için güvenilir başlatmayı kabul eder; MDM'nin bugünkü girdileri aynen çalışır · adım: teknik · dilim: DL-1 · test: entegrasyon
- [ ] AC-3 (zorunlu) — Denetim alımı, referans veri ve belge deposu kitlelerine "Diten.MDM" dışında bir servis adıyla belirteç geldiğinde sistem bugünkü gibi reddeder · adım: teknik · dilim: DL-1 · test: entegrasyon
- [ ] AC-4 (zorunlu) — İzin listesi girdisinin servis adı boş, joker ya da kontrol karakteri taşıdığında ya da girdi yinelendiğinde sistem açılışta `WORKFLOW_TRUSTED_START_AUTHORIZATION_CONFIGURATION_INVALID` ile başlamaz · adım: teknik · dilim: DL-1 · test: birim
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
- [ ] AC-26 (zorunlu) — Kısıtlı görevde geçerli karar işlendiğinde sistem geçiş kaydına kendi ürettiği ilişki kimliğini yazar ve yanıtta döndürür; çağıranın ilişki üstbilgisi ne kayda ne merkezi ize yazılır · adım: CK-06 · dilim: DL-5 · test: entegrasyon
- [ ] AC-27 (zorunlu) — Kısıtlı görevde karar başarılı olduğunda da reddedildiğinde de merkezi iz kaydının Metadata, BeforeState ve AfterState alanlarında yorum, kanıt, imza kimliği, reddedilen ham değer ve çağıranın ilişki değeri (`ClientCorrelation`) bulunmaz; ret kaydı yalnız alan adını ve ret nedenini taşır; yapan kullanıcı platformun ortak kuralıyla maskeli yazılır; bu alanlardan birine değer yazılırsa test kırmızı olur (sabotaj, başarı ve ret yolu ayrı) · adım: CK-06 · dilim: DL-5 · test: entegrasyon
- [ ] AC-28 (zorunlu) — Kısıtlı örneğe yükseltme kuralı doğrudan veri olarak eklendiğinde yükseltme taraması bu örnekte görev aktarmaz, atama ve geçiş kaydı yazmaz · adım: CK-06 · dilim: DL-5 · test: entegrasyon
- [ ] AC-29 (zorunlu) — Senaryo 21 (motor kısmı): kısıtlı görevde yorumlu karar 400 alır; yorumsuz geri çevirme çağıranın seçtiği ilişki kimliğiyle işlenir ama o değer kayda yazılmaz; genel uçtan başlatma 400 alır; sonunda dört kayıt türünde serbest metin ve görünen bağlam yoktur · adım: CK-05, CK-06 · dilim: DL-5 · test: uçtan uca
- [ ] AC-30 (zorunlu) — Kısıtlı olmayan şablonlarda (MDM, TimeEntry, Tasks, CRM, Inventory) eylemler bugünkü gibi çalıştığında var olan motor testleri değişmeden yeşildir · adım: teknik · dilim: DL-5 · test: entegrasyon
- [ ] AC-31 (zorunlu) — Kısıtlı görev motorun görev ekranında açıldığında ekran yorum kutusunu ve "bilgi iste"yi göstermez; neden kodunu yalnız görevin listesinden seçtirir; yineleme anahtarını kendisi üretir · adım: CK-06 · dilim: DL-6 · test: görünüm
- [ ] AC-32 (zorunlu) — Kısıtlı görevde ekrandan karar verildiğinde istek gövdesinde yorum alanı olmaz; motor reddederse hata mesajı kaynak dosyasından 2 dilde görünür · adım: CK-06 · dilim: DL-6 · test: uçtan uca
- [ ] AC-33 (zorunlu) — Kısıtlı olmayan görev açıldığında ekran yorum kutusunu ve bütün eylemleri bugünkü gibi gösterir · adım: CK-06 · dilim: DL-6 · test: görünüm
- [ ] AC-34 (zorunlu) — Kısıtlı görevde genel iptal istendiğinde (gövde metinli ya da metinsiz) sistem 409 ile reddeder; görev ve örnek değişmez, geçiş kaydı yazılmaz; görev yalnız güvenilir iptalle (geri çekme) kapanır · adım: CK-25 · dilim: DL-5 · test: entegrasyon

## 6. Teslim dilimleri

| dilim | ad | kapsadığı bölümler | süreç adımı | plan | ölçütler | neden çok ajan | bağımlı | kanıt |
|---|---|---|---|---|---|---|---|---|
| DL-1 | Güvenilir yol izin listesi | Sözleşme, Acceptance Criteria, K-sozlesme-degisikligi. Sözleşme değişikliği | teknik | hr-mvp-1 Ek-7 | 1–6 | tek işçi | bağımsız | otomatik test |
| DL-2 | Kısıtlı şablon ve alan kuralı | Sözleşme, Acceptance Criteria, K-veri-degisikligi. Veri değişikliği, K-hassas-veri. Hassas veri | teknik | hr-mvp-1 Ek-7 | 7–12 | tek işçi | bağımsız | otomatik test |
| DL-3 | Okuma modelinde bayrak | Sözleşme, Acceptance Criteria, K-sozlesme-degisikligi. Sözleşme değişikliği | teknik | hr-mvp-1 Ek-7 | 13 | tek işçi | DL-2 | otomatik test |
| DL-4 | Başlatma, güvenilir iptal, kurtarma | Sözleşme, Acceptance Criteria, K-gozlem. Gözlemlenebilirlik, K-durum-akisi. Durum değiştiren akış | CK-05, CK-25 | hr-mvp-1 Ek-7 | 14–20, 35 | tek işçi | DL-1, DL-2 | otomatik test |
| DL-5 | Görev eylemleri, yükseltme, merkezi iz | Sözleşme, Acceptance Criteria, K-hassas-veri. Hassas veri, K-gozlem. Gözlemlenebilirlik | CK-05, CK-06, CK-25 | hr-mvp-1 Ek-7 | 21–30, 34 | tek işçi | DL-4 | otomatik test |
| DL-6 | Motorun görev ekranları | Acceptance Criteria, K-ekran. Ekran | CK-06 | hr-mvp-1 Ek-7 | 31–33 | tek işçi | DL-3, DL-5 | otomatik test ve görünüm |

Karşı taraf beklenirken başlayabilecek dilimler: DL-1, DL-2, DL-3.

## 7. Açık kararlar
| # | Karar | Kim | Hangi dilimi bekletir |
|---|---|---|---|
| 1 | Kapandı — kısıtlı görevde genel iptal (metinli ya da metinsiz) 409 ile reddedilir; görev yalnız güvenilir iptalle (geri çekme, CK-25) kapanır (seçenek a; AC-34) | sahip (G-01), kutudaki cevap | bekletmiyor |

Kodlamada doğabilecekler öneri olarak koşullu bölümlerdedir; karar değildir.

## K-hassas-veri. Hassas veri
| Soru | Cevap | AC | Dilim |
|---|---|---|---|
| Veri sınıfı | işe giriş kişisel verisi ve gerekçe (K8); motor hiçbirini tutmaz | 21 | DL-5 |
| Maskeleme | iki ayrı şey: yapan kullanıcının kimliği merkezi izde platformun bütün denetimlerdeki ortak kuralıyla maskeli yazılır (bu paket değiştirmez); işe giren kişinin verisi, yorum, kanıt ve çağıranın ilişki değeri hiçbir kayda yazılmaz, maskeli olarak da yazılmaz | 27 | DL-5 |
| Sunucu tarafı denetim | kayıtları yazan katmanda; uç doğrulayıcısı tek başına yetmez; süreç içi çağıranlar da kapsanır | 18 | DL-4 |
| Kiracı ayrımı | değişmez; bayrak kiracı kaydındadır, kiracı API'si yazamaz | 8 | DL-2 |
| Sır yönetimi | izin listesi yapılandırmadadır, sır değildir; servis anahtarı bugünkü sır yolundadır, depoya sır girmez | 4 | DL-1 |

## K-sozlesme-degisikligi. Sözleşme değişikliği
| Soru | Cevap | AC | Dilim |
|---|---|---|---|
| Tüketiciler | MDM güvenilir istemcisi; Görev Merkezi sağlayıcısı ve dağıtıcısı; TimeEntry, Tasks (süreç içi); CRM, Inventory (genel uç) | 30 | DL-5 |
| Geriye uyum | yalnız eklenen alanlar (`restrictedContent`, `reasonCodes`, ilişki kimliği); kısıtlı olmayan şablonda yanıt aynı | 13 | DL-3 |
| İki sürümün birlikte çalışması | gerekmez: izin listesinde MDM girdileri aynen kalır | 2 | DL-1 |
| İki yerde yazılan bilgiyi bağlayan test | servis adı ile izin listesi girdisi aynı testte sınanır | 1 | DL-1 |
| Öneri (karar değil) | ret kodu ve yanıt alanı adları ad önerisidir. MDM istemcisi 2000/256 sınırlarıyla, Platform 1000/128 ile çalışıyor; bu fark bu paketin işi değil | 17 | DL-4 |

## K-gozlem. Gözlemlenebilirlik
| Soru | Cevap | AC | Dilim |
|---|---|---|---|
| İlişki kimliği | kısıtlı türde motor üretir ve yanıtta döner; gelen değer yazılmaz | 17 | DL-4 |
| Denetim olayı | merkezi izde alan adı ve ret nedeni; istemci ilişki değeri yazılmaz | 27 | DL-5 |
| Öneri (karar değil) | Metadata, BeforeState ve AfterState iş akışı komutlarının kendi denetim üst verisinden gelir; ortak koda dokunmadan yazılır. `ClientCorrelation` anahtarını ise ortak denetim kapısı (MOD-0021 `AuditService`) ekliyor: bu parça ortak koda dokunmadan kapanmazsa işçi durur, önce XMC-001 sorulur | 27 | DL-5 |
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
| Tohum veri | katalog girdisi; işe giriş girdisi Ek-6'nın işi | 7 | DL-2 |
| Geri alma ve silme | bayrak kapatılamaz; denetim ve geçiş kayıtları değişmez | 9 | DL-2 |

## K-ekran. Ekran
| Soru | Cevap | AC | Dilim |
|---|---|---|---|
| Ekran kalıbı | var olan motor görev ekranları (Tasks, Index) değişir; yeni ekran yok | 31 | DL-6 |
| Durumlar ve klavye | var olanlar değişmez; ret hatası bugünkü hata alanında | 32 | DL-6 |
| Metin | yeni etiket ve hata metni kaynak dosyasında, en ve tr | 32 | DL-6 |
| Seçim listesi kaynağı | görev okumasındaki `reasonCodes` | 31 | DL-6 |
