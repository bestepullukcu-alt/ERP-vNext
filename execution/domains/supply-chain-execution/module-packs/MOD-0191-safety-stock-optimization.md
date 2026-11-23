---
id: MOD-0191
name: Safety Stock Optimization
domain: supply-chain-execution
service: Diten.SafetyStockService
service_port: 5069
service_status: temporary
shell: tenant
golden_reference: slim
data_mode: server
screens:
  - module: SafetyStockQuantities
    data_mode: server
  - module: SafetyStockPolicies
    data_mode: server
form_field_count: 5
entity_base: EntityBase
status: ready-for-dev
approval_status: pending
revision: "r2 (2026-11-23) — sahip kararları K1 / K2 (Beste, 2026-11-19; docs/records/decisions/2026-11/mod-0191-owner-decisions-01.md, commit c26108068) pakete işlendi: Approved → Active etkinleştirme, çakışmada ret (seçenek A), eski Approved kayıtların geçişi; gerekçeli değişiklik (override) yeni taslak olarak, kaynak değişmez; etkinleştiren ≠ onaylayan. Yeni: §22 Teslim dilimleri (DL-1 = r1'in main'deki çekirdeği; DL-2…DL-8 r2), §23 normatif bölüm (durum modeli, etkinleştirme, geçiş, override, görev ayrılığı, geri alma ve geçmişe dönük okuma, okuma sözleşmesi v1.2, ekran okuma uçları, iki ekran, BL-501, X maddeleri), §24 Açık sorular (Beste), §25 Değişiklik günlüğü; AC-S12…AC-S33; izin önerisi safety-stock.quantities.activate ve safety-stock.quantities.override; Gateway rotası integration-agent X maddesi. r1 davranışı, AC-S01…AC-S11 ve r1 onayları değişmedi; r1 metnine yalnız r2 göstergeleri eklendi (§3 dört satır, §11 ve §12 birer işaret, §21 son cümle). r1 (2026-10-20, commit 189128a67, sha256 5337c4ac…) — Ali onaylı izole dilimler (§18 A)."
status_note: "ready-for-dev yalnız r1 kapsamıdır (DL-1; Ali/CT onayları §18 A). r2 dilimleri (DL-2…DL-8) taslaktır: bağımsız inceleme (CT-APR-02) ve sürüme bağlı onay satırı (CT-APR-01, onaylayıcı Beste) yok; r2 için kod izni yok. Onay öncesi §24 açık soruları (Beste) cevaplanır."
owner: "supply-chain-execution / MVP-4 (sahip Beste; devir 2026-11-17, commit 1832d9df1)"
approver: "Beste (MVP-4 sahibi; r2 onaylayıcısı — paketi yazmamış olmalı)"
branch: feature/sce/mod-0191-safety-stock-optimization
started: 2026-10-09
target: TBD
---

# MOD-0191 — Safety Stock Optimization

> **Revizyon r2 (2026-11-23) — taslak, onay bekliyor.** Sahip kararları K1 ve K2 (Beste, 2026-11-19;
> `docs/records/decisions/2026-11/mod-0191-owner-decisions-01.md`) bu revizyonda pakete işlendi. K1: manuel miktara
> `Approved → Active` geçişi eklenir, MRP etkin miktarı yalnız `Active` kayıttan okur, aynı seride tarih aralığı çakışırsa
> etkinleştirme reddedilir (seçenek A), mevcut `Approved` kayıtlar geçişte `Active` sayılır, miktar hiçbir koşulda sessizce
> sıfıra düşmez. K2: onaylı miktar yerinde değişmez; gerekçeli değişiklik kaynak kimliği, eski / yeni miktar ve zorunlu
> gerekçeyle yeni bir taslak açar; yeni izin yalnız `activate` ve `override` eylemleri için açılır; inceleme mevcut
> `safety-stock.policies.submit` / `.review` ile yapılır; etkinleştiren onaylayandan farklıdır. Karar kaydının açık bıraktığı
> noktalar (izin adı, görev ayrılığının tam kapsamı, geri alma, geçmişe dönük okuma, Gateway, ekran, BL-501) §23'te öneri olarak
> yazıldı; sahibin cevabını isteyenler §24'te. r2 dilimleri §22'de (DL-2…DL-8); bağımsız inceleme (CT-APR-02) ve onay satırı
> (CT-APR-01) olmadan bu dilimlerde kod yazılmaz. Aşağıdaki r1 metni (bu paragraftan sonraki giriş notu dahil) r1 kapsamını anlatır;
> r1 ile r2 çeliştiğinde r2 dilimleri için §23 geçerlidir.

> `ready-for-dev` izni iki izole çekirdeği, dört salt okunur ucu, aşağıdaki beş dar kalıcı policy/revision komutunu ve Ali'nin onayladığı gerekçeli manuel miktar dilimini kapsar. Tenant ve seçili aktif LegalEntity her yazmada MDM lookup-validation ile doğrulanır; MDM yoksa 503. Kullanıcının o şirkete ve SKU × Warehouse serisine yetkisi henüz doğrulanmaz; "yetkili şirketlerim" açık güvenlik borcudur. Gateway, otomatik etkinleştirme, override, hesaplanmış evaluation yazımı ve MOD-0141 aktarımı kapsam dışıdır. MOD-0189 tüketimi için yayımlanmış modüller arası sözleşme ve iki taraflı test ayrıca gerekir; iç okuma ucu tek başına bu kapıyı açmaz. BL-501 gelene kadar yalnız işlem-içi geçici `c` yolu audit kabul edilir; merkezi audit tamamlanmış sayılmaz.

## 1. Module Summary

MOD-0191, yetkili planlayıcının Tenant × LegalEntity × SKU × Warehouse kapsamındaki güvenlik stoğu politikasını tanımlaması, girdileri ve sürümüyle açıklanabilir bir aday sonucu incelemesi, gerekçeli manuel değişikliği kaydetmesi ve yetkili onaydan sonra politikanın MRP tarafından tüketilmesi için sözleşme hazırlar. MVP-4 iş sonucu, güvenlik stoğu kararı ile stok gerçeği, brüt talep ve ikmal önerisi arasındaki sahiplik çizgisini korumaktır. Hedef aktörler planlayıcı, onaylayıcı ve yetkili denetçidir. **Onaylanan ilk izole dilim** yalnız tamlığı doğrulanmış, gün bazlı, sürümlü fixture üzerinden takvim günü başına ortalama talep × açıkça verilen pozitif kapsama günü ile salt okunur ham decimal aday önizlemesidir; kalıcı kayıt veya canlı çağrı yoktur. Diğer yöntemler, hedef hizmet seviyesi, sayısal üst eşik, nihai stok/sipariş birimi yuvarlaması ve otomatik çalışma kararı TBD'dir.

## 2. Ownership and Boundaries

- **Sahip:** SafetyStockPolicy ve onun onaylı politika sürümü, aday hesap sonucu, kullanılan girdi kaynağı/snapshot kimliği, gerekçeli manuel değişiklik ve karar izi. Policy, stok bakiyesi değildir.
- **Tüketir:** MOD-0173 availability; MOD-0290 ürün/SKU/UoM kimliği; MOD-0193 BOM yalnız üretim senaryosu kararlaştırılırsa; MOD-0188 yetkili Demand v2 snapshot'ı ancak tüketici kuralı ve sözleşme onaylanırsa; MOD-0189 ile güvenlik stoğu girdisi/çıktısı için ayrı entegrasyon kararı.
- **Sahiplenmez:** MOD-0173 stok hareketi/balance, MOD-0188 forecast veya yayın, MOD-0189 MRPRun/NetRequirement/ReplenishmentProposal, MOD-0141 PO, MOD-0193 BOM, MOD-0290 master, LegalEntity yetki kaynağı. Otomatik PO, stok rezervasyonu, stok değişikliği, v1 Demand'i v2 yerine kullanma ve MVP-6 servis scaffold'u bu pack'in dışındadır.
- Blueprint bağımlılık sırası 0188 → 0189 → 0191; Scenario Modeling ayrıca backbone kapısıdır. WP-MVP4 yalnız 0191 için SafetyStockPolicy SoR yazar; ayrıntılı algoritma tanımlamaz.

## 3. Owned Objects

| Nesne / yüzey | Taslak sözleşme ve karar kapısı |
|---|---|
| SafetyStockPolicy | Tenant ve sunucuda doğrulanan LegalEntity kapsamında SKU × Warehouse için sürümlü politika. Çakışma/etkinlik kuralı TBD; ikinci etkin politika otomatik seçilemez. |
| SafetyStockPolicyRevision | Önceki politikanın üzerine sessiz yazmadan, girdiler/yöntem/parametre kararı ve aktör-zaman-gerekçe içeren iş sürümü. Teknik EntityBase.Version ile karıştırılmaz. |
| SafetyStockEvaluation | İleride seçilmiş policy revision ve yetkili kaynak sürümlerine bağlı kalıcı aday sonucu için taslak nesne; ilk dilimde kayıt oluşturulmaz. İlk dilimin geçici çıktısı Yöntem A'nın temel UoM cinsinden ham decimal miktarını, Tenant × LegalEntity × SKU × Warehouse kapsamını, takvim günü penceresini, fixture sürümünü, girdilerini, hesap adımlarını ve varsa neden aday üretilmediğini açıklar. |
| SafetyStockOverride / ApprovalDecision | Aday ile manuel sonucun ayrı tutulması; önceki/yeni değer, neden, aktör, zaman, onay/ret ve görev ayrılığı. Beş onaylı policy komutunun onay/ret kararı kalıcıdır; evaluation onayı kapsam dışıdır. **r2 (K2):** ayrı bir `SafetyStockOverride` koleksiyonu açılmaz; gerekçeli değişiklik, `Kind = Override` ve `SourceQuantityId` taşıyan yeni bir manuel miktar kaydıdır (§23.4). `ApprovalDecision` ayrı nesne değildir; karar alanları ve değişmez yerel iz miktar kaydının kendisindedir. |
| Komut niyetleri | Ali'nin beş onaylı komutu: taslak oluştur, yeni revision oluştur, incelemeye gönder, bağımsız onayla, gerekçeyle reddet. **r2 ekleri (onay bekliyor):** manuel miktarı etkinleştir (§23.2), eski Approved kayıtların tek seferlik geçişi (§23.3), gerekçeli değişiklik taslağı (§23.4); manuel miktarı gerekçeyle reddet yalnız §24 S-4 kabul edilirse. Evaluation yazımı ve MRP aktarımı açılmaz. |
| Sorgu/DTO niyetleri | Yetkili politikaları, revision ve aday ayrıntısını, girdi-lineage'ını ve karar geçmişini görüntüle. Tenant/LE/kapsam süzgeci sunucudadır. **r2 ekleri:** manuel miktar listesi, tekil miktar, miktar ve politika geçmişi (§23.8). |
| API/route/permission | §3'teki dört GET ve iki ayrı okuma izni onaylıdır; servis doğrudan 5069'da test edilir. `/api/v1/safety-stock` önekinin merkezî kaydı ve Gateway eşlemesi ayrı sahiplikte, onay bekler. **r2:** iki yeni izin önerisi `safety-stock.quantities.activate` ve `safety-stock.quantities.override` (§14); Gateway rotası integration-agent'ın X maddesidir (§15, §23.11). |

**Onaylı dar okuma API dilimi:** Aşağıdaki yollar yalnız kalıcı ve bütünlüğü doğrulanmış MOD-0191 kayıtlarını okuyabilir; fixture sonucu veya bellek içi revision üretim verisi olarak sunulmaz. Doğrudan servis testi 5069'da yapılır; önekin merkezî kaydı ve Gateway rotası ayrı iştir.

| Uç | Ne gösterir | Kim görebilir (izin) | Hangi şirketin verisi | "Yetkili şirketlerim" ucu gelene kadar nasıl çalışır |
|---|---|---|---|---|
| `GET /api/v1/safety-stock/policies` | Policy özetleri; filtre ve sayfalama kapsamı genişletmez. | `safety-stock.policies.read` sahibi. | Token Tenant'ındaki, MDM-geçerli seçilmiş tek LegalEntity'nin tüm serileri (geçici istisna). | Platform kullanıcı/şirket ve seri kapsamı açık borçtur; Mongo policy kayıtları okunur. |
| `GET /api/v1/safety-stock/policies/{policyId}` | Kimlikle policy özeti; başka Tenant/LegalEntity 404. | `safety-stock.policies.read` sahibi. | Kayıt Tenant/LegalEntity'si seçilmiş şirketle eşleşmeli; seri kapsamı geçici olarak tüm şirkettir. | MDM kontrolü zorunlu; Mongo policy kaydı okunur. |
| `GET /api/v1/safety-stock/policies/{policyId}/revisions/{revisionId}` | Bütünlüğü doğrulanmış iş revision'ı; teknik sürüm yetki kanıtı değildir. | `safety-stock.policies.read` sahibi. | Revision aynı Tenant/LegalEntity ve policy'ye bağlı olmalı; seri kapsamı geçici olarak tüm şirkettir. | MDM kontrolü zorunlu; Mongo revision ve audit kaydı doğrulanır. |
| `GET /api/v1/safety-stock/policies/{policyId}/evaluations/{evaluationId}` | Kalıcı aday, yöntem ve girdi-lineage özeti; tam dış kaynak payload'ı değil. | `safety-stock.evaluations.read` sahibi. | Evaluation aynı Tenant/LegalEntity ve policy'ye bağlı olmalı; seri kapsamı geçici olarak tüm şirkettir. | MDM kontrolü zorunlu; kalıcı okuma kaynağı bağlanana kadar 503. |
| `GET /api/v1/safety-stock/policies/manual-quantities/effective?skuId=...&warehouseId=...&asOf=...` | Tarihte yürürlükteki tek onaylı manuel miktar, temel birim, kaynak, policy revision, geçerlilik aralığı ve kayıt sürümü; kayıt yoksa 404. | `safety-stock.policies.read` sahibi. | JWT Tenant'ı ve MDM'de aktif seçili LegalEntity; SKU × Warehouse sorgusu aynı kapsamda. | MDM/yetki/bütünlük arızası 503; kullanıcı-şirket yetkisi merkezi uç gelene kadar açık borç. |

Owned okuma sözleşmesi taslakları: `services/Diten.SafetyStockService/contracts/drafts/safety-stock-read-v1.0.openapi.yaml` mevcut dört GET'in DRAFT tabanıdır; `safety-stock-read-v1.1.openapi.yaml` yalnız yürürlükteki miktar GET'ini ekler (Ali onayı). İkisi de FROZEN değildir. MOD-0189'un servisler arası tüketimi için üretici/tüketici sözleşme kabulü ve iki taraflı test ayrıca gerekir.

Tenant kimliği sunucu tarafından doğrulanmış oturumdan gelir. Sayfada tekli şirket seçimi hedeflenir; Gateway ve gerçek seçenek kaynağı gelmeden çalışan sayfa yoktur. `X-Legal-Entity-Id` yalnız seçim ipucudur, iş payload'ından şirket alınmaz. Servis bu kimliği her istekte MDM `lookup-validation` ile doğrular; MDM erişilemiyorsa 503 ve sıfır veri. **Geçici SEC-002 kapsam istisnası (Ali kararı):** ayrı kullanıcı/şirket veya SKU × Warehouse veri kapsamı uygulanmaz; `safety-stock.*.read` izni olan kişi kendi Tenant'ındaki herhangi bir MDM-geçerli seçilmiş şirketin tüm serilerini okuyabilir. JWT claim'i veya MDM sonucu kullanıcıya şirket yetkisi kanıtı sayılmaz; bu risk görünür kalır. Platform'un dışlamaları ve iptalleri kapsayan "yetkili şirketlerim" sözleşmesi ile yetkili SKU × Warehouse kümesinin üreticisi/sözleşmesi **açık maddedir**; Inventory availability veya Product Master lookup otomatik veri kapsamı sayılmaz. Kalıcı policy/revision kaydı için Mongo okuyucu vardır; evaluation kaydı henüz yoktur ve o uç 503 döner. İşlem izni yoksa 403; başka Tenant/LegalEntity kaydı 404/boş; MDM veya kayıt bütünlüğü doğrulanamıyorsa kapalı hata verilir. Frontend Gateway üzerinden çalışmalıdır; merkezî route gelmeden tarayıcıdan 5069'a doğrudan çağrı yapılmaz.

**Ali onaylı dar yazma dilimi:** Dört çoğul izin anahtarı manifest ve Platform self-registration içinde API-only olarak kayıtlı olmalıdır; Admin rol şablonuna eklenmez. Kimlik ve kapsam JWT'den/sunucudan çözülür, payload'dan Tenant/LegalEntity alınmaz. Aynı Tenant × LegalEntity × SKU × Warehouse için tek policy kimliği, revision için ayrı iş kimliği, beklenen teknik sürüm, tekrar istek ve yarış koruması zorunludur. Onaylı revision etkin policy değildir.

| Komut | İzin | Şirket kapsamı | Geçiş |
|---|---|---|---|
| Taslak oluştur | `safety-stock.policies.create` | Token Tenant'ı + MDM'de aktif seçili LegalEntity | Yok → Draft |
| Yeni revision oluştur | `safety-stock.policies.update` | Aynı policy, Tenant ve LegalEntity | Önceki revision değişmez; yeni Draft |
| İncelemeye gönder | `safety-stock.policies.submit` | Aynı policy, Tenant ve LegalEntity | Draft → InReview |
| Onayla | `safety-stock.policies.review` | Aynı policy, Tenant ve LegalEntity | InReview → Approved; hazırlayan ve önemli editör kendi revision'ını onaylayamaz |
| Gerekçeyle reddet | `safety-stock.policies.review` | Aynı policy, Tenant ve LegalEntity | InReview → Rejected |

Yazma da MDM `lookup-validation` başarısızsa 503 ile kapanır. MDM'nin aktif şirket doğrulaması kullanıcıya şirket yetkisi sağlamaz; bu geçici risk açık kalır. Her başarılı komut ile değişmez yerel audit **aynı Mongo transaction'ında** yazılır; audit yazısı hata verirse komutun hiçbir iş etkisi kalmaz. `c` yolu yalnız geçici izdir ve BL-501 merkezi kaydının yerine geçmez.

**Ali onaylı manuel miktar dilimi:** Onaylı policy revision yalnız yöntem ve kapsama gününü taşır; kendiliğinden yürürlükte miktar değildir. Planlamacı ayrı, gerekçeli ve temel birim cinsinden negatif olmayan miktar kaydı oluşturur. Kayıt policy revision kimliği, Tenant × LegalEntity × SKU × Warehouse, açık başlangıç/bitiş tarihi, ürün birimi kaynağı/sürümü ve hazırlayanı taşır. Draft → InReview → Approved geçişinde hazırlayan veya önemli editör onaylayamaz. Onaylı kayıt değişmez; düzeltme yeni kimlikli kayıt ve bağımsız inceleme gerektirir. Aynı seride örtüşen onaylı aralıklar reddedilir; onay ve audit aynı Mongo işlemindedir. MRP yalnız ISO haftasının başlangıcında yürürlükteki tek doğrulanmış miktarı okur. Kayıt yoksa güvenlik stoğu DEGRADED kalır; yetki, kaynak veya bütünlük bozuksa sıfır varsayılmadan kapalı hata verilir. Fixture Yöntem A çıktısı otomatik onaylı miktar değildir. İlk üretim miktarı manuel karardır; canlı günlük hesap girdisi ve otomatik etkinleştirme bu dilimde yoktur. `safety-stock.policies.create/submit/review/read` mevcut izinleri kullanılır; yeni izin modeli açılmaz. Servisler arası MOD-0189 tüketimi yayımlanmış sözleşme ve tüketici kabulü olmadan açılmaz.

**r2 notu (K1 / K2, onay bekliyor):** Yukarıdaki paragraf r1'in manuel miktar dilimidir. r2 onaylanınca şu cümleler r2 dilimleri için §23 ile yer değiştirir: "MRP ... onaylı miktarı okur" → MRP yalnız `Active` miktarı okur (§23.7); "Aynı seride örtüşen onaylı aralıklar reddedilir" → çakışma denetimi etkinleştirmeye taşınır, örtüşen `Active` aralık reddedilir (§23.2, §24 S-3); "yeni izin modeli açılmaz" → yalnız `activate` ve `override` için iki yeni anahtar (K2, §14). Otomatik etkinleştirme r2'de de yoktur; etkinleştirme her zaman ayrı bir kişinin açık komutudur.

## 4. Entity Fields

Aşağıdakiler iş sözleşmesi için önerilen asgari veri kategorileridir; tip/uzunluk/index ve hesap semantiği onay gerektirir. Tenant-owned policy ve revision kayıtları Id, TenantId, IsDeleted, DeletedAt, CreatedAt, UpdatedAt ve teknik Version alanlarını taşır. TenantId ve aktör istemciden alınmaz; aktör sunucuda çözülür. RevisionId iş sürümünün ayrı kimliğidir; Version ise yarış denetimi için teknik sürümdür. Audit kaydı append-only olup silme yolu açılmaz.

| Alan / kategori | Tip | Kural / açık karar |
|---|---|---|
| LegalEntityId | canonical ID (tip TBD) | Sunucuda yetkili kümeden doğrulanır; MDM referans doğrulaması tek başına yetki değildir. |
| ItemId, SkuId, SkuLevel, WarehouseId | canonical ID / enum | PRODUCT-MASTER ve Location/Inventory kimlikleriyle eşleştirme ve SKU×Warehouse uygunluğu TBD; kopya master yok. |
| PolicyRevision, state, effective interval | sürüm/durum/tarih | İkinci dilimde bellek içi Draft/InReview/Approved/Rejected, beklenen sürüm ve değişmez terminal revision onaylıdır; teknik Version'dan ayrı iş revision kimliği taşınır. Geçerlilik ve tek etkin policy çakışması TBD. |
| MethodId, ParameterSet, ServiceObjective | sürümlü referans / değer | İlk salt okunur fixture diliminde yalnız Yöntem A ve istekle açıkça verilen, sıfırdan büyük kapsama günü onaylıdır; kalıcı policy parametresi, diğer yöntemler, hizmet hedefi, üst eşik ve nihai stok/sipariş birimi yuvarlaması TBD. Örtük kapsama günü yok. |
| DemandRevisionId, demand state/integrity | kaynak kimliği/kanıtı | Demand v2 tüketici kararı gelmeden üretimde boş/kapalı; v1 otomatik ikame edilmez. |
| Availability snapshot/asOf, product/UoM, BOM version, lead-time source | kaynak kimliği, tarih, ölçü | Hangi kaynakların hesap için zorunlu olduğu ve snapshot tutarlılığı TBD; eksik/eski kaynakla sessiz öneri yok. |
| CandidateQuantity, FinalQuantity, BaseUomId | decimal / unit | İlk dilimin geçici ham decimal aday miktarı yalnız fixture içinde tutarlı temel UoM ile döner; canlı MDM doğrulaması, nihai stok/sipariş birimi yuvarlaması, FinalQuantity, override ve onaylı değer üretilmez. Kalıcı aday ve manuel/onaylı değerler ileride ayrı tutulur. |
| Explanation, warnings, override reason, approval record | yapılandırılmış kanıt | Etken girdiler ve kaynak sürümleri, veri yeterliliği, önceki/yeni değer, aktör/zaman/gerekçe; birleşik belirsiz güven puanı yok. |

**r2 — manuel miktar kaydına eklenen alanlar (onay bekliyor; mevcut `ManualQuantityDocument` üzerine eklemeli):**

| Alan | Tip | Kural |
|---|---|---|
| State | enum (string) | `Draft`, `InReview`, `Approved`, `Active`, `Superseded`; `Rejected` yalnız §24 S-4 kabul edilirse. Geçiş tablosu §23.1. İstemci yazamaz. |
| Kind | enum (string) | `Manual` (r1 kayıtları ve yeni normal kayıt) ya da `Override` (§23.4). Yok sayılan eski kayıt `Manual` okunur. |
| SourceQuantityId | GUID? | Yalnız `Override`'da zorunlu; aynı Tenant × LegalEntity × SKU × Warehouse'taki `Active` kaynak kayıt. Sunucu doğrular; başka seri ya da şirket 404. |
| PreviousQuantity | decimal? | Yalnız `Override`'da; sunucu kaynak kayıttan okur, istemciden alınmaz. Temel birim kaynakla aynı olmalı. |
| ActivatedBy, ActivatedAtUtc | aktör kimliği, UTC | `Active` geçişinde yazılır; geçişte (§23.3) aktör sistem işaretidir, kişi değildir. |
| ActivationSource | enum (string) | `Command` ya da `MigrationK1`; yalnız `Active` kayıtta dolu. |
| SupersededBy, SupersededAtUtc | GUID?, UTC? | Yalnız §24 S-1'de seçenek A kabul edilirse: kaynağın yerine geçen override kimliği ve zamanı. |
| RejectedBy, RejectionReason | aktör kimliği, metin | Yalnız §24 S-4 kabul edilirse. |

Miktar, birim, geçerlilik aralığı, gerekçe ve hazırlayan alanları oluşturulduktan sonra hiçbir komutla değişmez (K2). `Version` teknik sürümdür; her geçiş bir artırır (r1'de onaylı kayıt `Version = 3`; r2'de `Active` kayıt `Version = 4`). Yeni indeks önerisi: `TenantId + LegalEntityId + SkuId + WarehouseId + State + EffectiveFromUtc` (etkin okuma ve çakışma denetimi); `SourceQuantityId` için seyrek indeks.

Tenant-first indeksler ve IsDeleted filtresi gerekir. Olası sorgu anahtarları TenantId + LegalEntityId + SkuId + WarehouseId + state; unique/partial index, revizyon geçerlilik çakışması ve retention politikası TBD. Hesap kaynağı snapshot'ları ikinci stok/talep SoR'u oluşturmaz.

## 5. Repo Scope

- **Bu onay kaydı:** yalnız execution/domains/supply-chain-execution/module-packs/MOD-0191-safety-stock-optimization.md.
- **İzinli ilk geliştirme dilimi:** services/Diten.SafetyStockService/** altında yalnız kalıcı kayıt yapmayan Yöntem A hesaplama çekirdeği, sözleşmeli gün bazlı fixture doğrulaması, derleme için gereken en küçük proje yapısı ve odaklı testler. API/host, Persistence, canlı servis çağrısı, endpoint, Gateway ve UI bu izin kapsamında değildir.
- **Ali onaylı ikinci izole geliştirme dilimi:** Aynı servis klasöründe, ilk hesaplayıcıdan ayrı saf bellek içi policy revision durum çekirdeği ve odaklı testleri. Draft → InReview → Approved veya gerekçeli Rejected; önemli değişiklik ve reddedilenden tekrar deneme aynı policy kapsamına bağlı yeni kimlikli Draft revision üretir. Beklenen sürüm, geçersiz geçiş, hazırlayan/önemli editörün kendi revision'ını onaylamaması, terminal revision değişmezliği ve bellek içi karar izi doğrulanır. Bu, runtime policy yazma veya gerçek izin/audit yolu değildir.
- **Ali onaylı okuma dilimi:** services/Diten.SafetyStockService/** altında dört GET için API/host, CQRS okuma sözleşmeleri, MDM şirket referansı adaptörü ve odaklı testler. Geçici kapsam §3'teki izin + Tenant + MDM-geçerli LegalEntity düzeyindedir; gerçek kullanıcı/şirket ve SKU × Warehouse kapsamı açık risk olarak kaydedilir. Kalıcı policy/evaluation kaynağı bağlanmadığından fixture üretim kaydı sunulmaz ve mevcut host 503 ile kapalıdır. Frontend'deki tekli şirket seçimi yalnız Gateway bağlandıktan sonra işlevsel olabilir; Gateway route ve merkezî önek kaydı bu kapsamın dışındadır.
- **Ali onaylı kalıcı yazma dilimi:** services/Diten.SafetyStockService/** içinde beş §3 komutu için API, uygulama, Mongo policy/revision ve işlem-içi audit, gerçek okuma kaynağı, manifest/self-registration ve testler. Etkinleştirme, override, evaluation yazımı ve MRP aktarımı kapsam dışıdır. Gelecekteki ekran ayrı onay gerektirir.
- **Ali onaylı manuel miktar dilimi:** services/Diten.SafetyStockService/** içinde onaylı policy revision'a bağlı gerekçeli miktar Draft'ı, incelemeye gönderme, bağımsız onay, tek yürürlükte dönem, temel birim, geçici işlem-içi audit, etkin hafta okuması ve gerçek Mongo testleri. Miktar ve policy revision sürümleri birlikte taşınır; canlı günlük talep kaynağı varmış gibi davranılmaz. Merkezî sözleşme yayımlanmadan MOD-0189 istemcisi ve safety-stock DEGRADED gerekçesinin kaldırılması bu izin kapsamında değildir.
- Gateway, ortak izin kaydı, merkezî kontrat ve DCP uzlaştırması bu pack'in yazma kapsamı değildir; sahipleriyle ayrı görev gerektirir.
- **r2 dilimleri (onaydan sonra; dilim başına §22):**
  - DL-2 / DL-3: `services/Diten.SafetyStockService/**` içinde manuel miktar durum modeli, etkinleştirme, tek seferlik geçiş, override taslağı, ret (S-4'e bağlı), manifest izinleri (`SafetyStockManifestProvider.cs`), işlem-içi `c` audit, servis testleri ve kendi audit defteri `tests/architecture/audit-ledger/Diten.SafetyStockService.md`.
  - DL-4: `services/Diten.SafetyStockService/contracts/drafts/safety-stock-read-v1.2.openapi.yaml` (yeni dosya; v1.0 ve v1.1 dosyaları değişmez) ve üretici sözleşme testleri. MOD-0189 tüketici testi MOD-0189'un kendi revizyonunda yazılır (§20).
  - DL-5: aynı servis içinde ekran okuma uçları (§23.8) ve testleri.
  - DL-6 / DL-7: `frontend/Diten.Web/Views/SupplyChain/SafetyStockQuantities/**`, `frontend/Diten.Web/Views/SupplyChain/SafetyStockPolicies/**`, `frontend/Diten.Web/Controllers/SupplyChainSafetyStockQuantitiesController.cs`, `frontend/Diten.Web/Controllers/SupplyChainSafetyStockPoliciesController.cs`, `frontend/Diten.Web/wwwroot/assets/js/SupplyChain/SafetyStockQuantities/**`, `frontend/Diten.Web/wwwroot/assets/js/SupplyChain/SafetyStockPolicies/**`, `frontend/Diten.Web/Resources/Views/SupplyChain/SafetyStockQuantities/*.resx`, `frontend/Diten.Web/Resources/Views/SupplyChain/SafetyStockPolicies/*.resx` (7 dil), manifest sayfa tanımları ve bu ekranların web testleri.
  - DL-8: `services/Diten.SafetyStockService/**` içinde `Diten.BuildingBlocks.CentralAudit` bağlantısı (kütüphane kodu değişmez) ve audit defteri satırları.
  - Rol izin köprüsü (`Views/Governance/RoleAssignments/**`, `perm-label.js`), Gateway `ocelot.json`, AGENTS.md §3 ve `.antigravity/rules/ports.md` port kaydı, PKS-001 §4 ad alanı satırı bu pack'in kapsamı **değildir**; §23.11 X maddeleri olarak sahiplerine gider.

## 6. Protected Paths

Bu pack onayı yalnız §5'teki MOD-0191 servis ve pack kapsamını açar. AGENTS.md, .antigravity/**, domain-config.md, DCP-009, registry, merkezî contracts, gateway route, frontend, MOD-0188 ve diğer servislerin kodu korunur. MOD-0191'in kendi audit defteri, onaylanan geçici yolun kaydı için dar istisnadır.

**r2:** §5'teki r2 dilim yolları yalnız ilgili dilimin onayı ve WP'siyle açılır. Bunların dışında korunanlar: `gateway/Diten.ApiGateway/**/ocelot.json` (yalnız integration-agent), `AGENTS.md`, `.antigravity/**` (PKS-001 ve `ports.md` dahil; kullanıcı onayı), `frontend/Diten.Web/Views/Shared/_Layout.cshtml`, `frontend/Diten.Web/Views/Governance/**` ve `perm-label.js` (rol köprüsü; XMC-001), `services/Diten.Building.Blocks/**` (BL-501 kütüphanesi), `services/Diten.Platform/**`, `services/Diten.PlanningService/**` (MOD-0188 / MOD-0189), MDM ve Auth servisleri. MOD-0189 paketi bu revizyonda değişmez.

## 7. Dependencies

| Kaynak | Belgelenen durum | Taslakta izinli kullanım | Üretim kapısı |
|---|---|---|---|
| INVENTORY availability, MOD-0173 | inventory-bundle.openapi.yaml v1 **FROZEN**; dosya açıkça Prism mock kaynağıdır. GET /availability Item/SKU/Warehouse, LegalEntity, baseUom, asOf döndürür. | Sonraki dilimde sözleşmeye karşı fixture/mock ve salt okuma; ilk çekirdek çağırmaz. | Gerçek MOD-0173 producer ve yetki/snapshot tutarlılığı doğrulanmadan canlı hesap/etkin policy tüketimi kapalı. Stok hareketi veya balance yazımı yok. |
| PRODUCT-MASTER, MOD-0290 | product-master-bundle.openapi.yaml v1 **FROZEN**, mock örneği var; kimlik/UoM MDM SoR'dur. | Sonraki dilimde fixture/mock ile SKU, item, UoM doğrulaması; ilk çekirdek yalnız fixture içindeki temel UoM beyanı ve tutarlılığını doğrular, producer çağırmaz. | Gerçek producer, SKU/LegalEntity uygunluğu ve tarihsel UoM doğrulanmadan canlı tüketim kapalı. |
| BOM, MOD-0193 | bom.openapi.yaml v1 **FROZEN** contract; WP-MVP4 BOM'u **mock** diye niteler. | Sonraki üretim senaryosu onaylanırsa fixture/mock; ilk çekirdek kullanmaz. Olmayan BOM'u sıfır bileşen sayma. | Gerçek effective BOM producer/versiyon/LE sözleşmesi ve ürün kararı olmadan canlı manufacturing etkisi kapalı. |
| Demand, MOD-0188 | demand.openapi.yaml **v1 FROZEN**. Açık MOD-0188 pack'i v2 producer semantiğini tarif eder; v2 merkezi freeze/yayın **DRAFT/açık kapı**, origin/main'de v2 contract yoktur. | V2 için yalnız ayrı etiketli taslak fixture; v1 ikame değil. | MOD-0191'in v2 tüketici kuralı, revision/status/integrity/asOf/invalidated davranışı ve ortak testleri CT/Ali tarafından onaylanmadan canlı tüketim kapalı; v2'yi bu pack dondurmaz. |
| İlk dilim hesap fixture'ı | Fixture sürümü, Tenant × LegalEntity × SKU × Warehouse kapsamı, temel UoM, başlangıç ve bitiş tarihini açıkça taşır. Boş olmayan aralıktaki her takvim günü için tam bir kayıt gerekir; canlı Demand v2 sözleşmesi veya üreticisi değildir. | Yalnız salt okunur Yöntem A çekirdeğine girdi; yinelenen gün ve kapsam/birim uyuşmazlığı reddedilir. Fixture içi UoM tutarlılığı canlı MDM doğrulaması değildir. | Fixture başarısı canlı Demand v2, Inventory, Product veya BOM kabulü değildir. |
| MOD-0189 ve Scenario Modeling | Blueprint 0191 için 0189 + Scenario Modeling bağımlılığı yazar; main'de 0189 pack/üretim entegrasyonu ve Scenario Modeling tüketici kontratı bu incelemede kanıtlanmadı. | Bağımsız sözleşme taslağı ve mock sınırı. | MRP politika tüketim noktası, idempotency ve senaryo sahipliği onayı olmadan otomatik netting/proposal etkisi kapalı. |
| Platform LegalEntity kapsamı | Tam yetkili şirket kümesi + dışlamalar ve atama iptali açık canlı kapıdır. MDM `lookup-validation` yalnız seçilen şirket referansını doğrular. | Ali'nin geçici okuma/yazma istisnasıyla izin + Tenant + MDM-geçerli seçilmiş LE; bu, kullanıcı/şirket yetkisi değildir. | Platform kullanıcı/şirket ve SKU × Warehouse kapsam kaynağı kabul edilmeden kapsamlı AC kapanmaz. |
| Audit altyapısı | Ali'nin yeni kararı: beş onaylı komut için AUD-001 geçici `c` yolu; iş kaydı ve değişmez yerel audit aynı Mongo işleminde. | Audit yazılamazsa komut da yazılmaz; her komut için sabotaj kanıtı ve servis audit defterinde geçici iz ile "BL-501 bekliyor" kaydı gerekir. | Yerel iz merkezi denetim günlüğü değildir. BL-501 gelince merkezi kayıt yanına eklenir; yerel iz kaldırılmaz. |
| r2 — BL-501 ortak iletici | `services/Diten.Building.Blocks/src/Diten.BuildingBlocks.CentralAudit` main'de (ölçüldü 2026-11-23; Inventory, SupplyChain ve CRM servisleri bağlı). SafetyStockService'e bağlı değil. | DL-8: `ICentralAuditDeclaration` + `CentralAuditBehavior`, olay komutun Mongo işlemine katılır (§23.10). | Platform `POST /api/internal/audit/append` ucunun `Diten.SafetyStockService` kaynağını kabul ettiği ve kaydın Platform denetim listesinde göründüğü canlı ölçülmeden DL-8 kapanmaz. |
| r2 — Gateway ve port kaydı | 5069 AGENTS.md §3 tablosunda ve `ports.md`'de yok; `ocelot.json`'da `/api/v1/safety-stock` rotası yok (ölçüldü 2026-11-23). | X-1 / X-2 (§23.11). | DL-6 / DL-7 ekranları Gateway rotası olmadan canlı kabul alamaz; tarayıcı 5069'a gitmez. |
| r2 — PKS-001 §4 | `safety-stock.*` ad alanı §4 tablosunda ayrı satır olarak yok; altı anahtar r1'de yayımlandı (manifest). | X-3 (§23.11): `safety-stock.*` → Diten.SafetyStockService / MOD-0191 satırı. | DL-2 / DL-3 kabulünden önce satır eklenir; `.antigravity` değişikliği kullanıcı onayı ister. |
| r2 — Rol izin köprüsü | `perm-label.js` ve RoleAssignments `_IndexL10n` `activate` fiilini tanıyor; `override` fiili köprüde yok (ölçüldü 2026-11-23). | X-4 (§23.11), XMC-001. | `override` fiili köprüye 7 dilde eklenmeden `role-assignments-label-ledger` testi kırmızıdır; DL-3 kabul kapısı. |
| r2 — MOD-0189 tüketicisi | `services/Diten.PlanningService/src/Diten.PlanningService.Api/Features/Mrp/SafetyStockQuantityReader.cs` v1.1 effective ucunu okuyor; `source` yalnız `Manual` / `Calculated` kabul ediliyor, başka değer `Unavailable`. | DL-4: v1.2 yalnız eklemeli alan; `source` değeri değişmez (§23.7). | Bugünkü tüketici kodu v1.2 ile değişmeden çalışır (eklemeli alan, aynı `source`); ancak MOD-0189 paket metni `Active` semantiğine hizalanmadan DL-2 kabul edilmez, iki taraflı test DL-4'tedir (§20). |

## 8. Runtime Constraints

İkinci saf çekirdekte `ContentKey` yalnız sentetik önemli içerik sürümü belirtecidir; yöntem/parametre/policy veri modeli veya canlı kaynak kimliği değildir. Successor, aynı lineage içindeki revision kimliğini yeniden kullanamaz; küresel benzersizlik ve eşzamanlı çoklu politika bütünlüğü kalıcı depolama kapısına aittir. İçerik önceki revision'dan türediği için hazırlayan ve önceki önemli editörler yeni revision'ın öz onay engelinde korunur.

**İkinci izole dilim (Ali onayı):** Policy kapsamı Tenant × LegalEntity × SKU × Warehouse olarak yalnız sentetik bellek içi veriyle taşınır; gerçek yetki doğrulaması değildir. Revision Draft → InReview → Approved veya gerekçeli Rejected olur. Önemli değişiklik ve reddedilenden tekrar deneme, önceki revision'ı değiştirmeden aynı policy/kapsam için yeni kimlikli Draft revision üretir. Her geçiş beklenen sürümü kontrol eder; eski sürüm ve geçersiz durum açık çatışmadır. Hazırlayan veya önemli editör kendi revision'ını onaylayamaz; onaylanmış/reddedilmiş revision değişmez kalır. Ret gerekçesi ve karar izi yalnız sonuç nesnesindedir, kalıcı AUD-001 kaydı değildir. Active/tek etkin policy, geçerlilik tarihleri, override, Mongo, audit/outbox, Gateway, UI, canlı kaynaklar ve MOD-0189 aktarımı bu izne dahil değildir. Ayrı onaylı okuma API dilimi §3 ve §5 ile sınırlıdır.

Sonraki kalıcı policy/evaluation ve kullanıcı yüzeyi için MongoDB tek DB/tenant izolasyonu; her kayıtta TenantId, soft delete ve LegalEntity/data-scope sunucu doğrulaması gerekir. Başka tenant kaydı 404, kimlikle istenen kapsam dışı kayıt 404/boş; izin yoksa 403. Kaynak yok/bozuk, eşleşmeyen birim, geçersiz veya invalidated Demand revision, aynı politika için sürüm çatışması ve audit yazma hatası güvenli şekilde durur. Yanlış/yetersiz veriden sessiz sayısal politika üretilmez. Beş katman, CQRS/MediatR, Response<T>, CustomBaseController, Validation/Logging/Exception/Performance ve denetim davranışı seçilen serviste doğrulanır. Gateway 5000, frontend 5001; browser mikroservis portuna doğrudan gitmez. İlk saf fixture çekirdeği Mongo veya kullanıcı isteği açmaz.

**İlk izole dilimin hesap kuralı (Ali onayı; yalnız §5'teki çekirdek için uygulama izni):** `ortalama günlük talep = tamlığı doğrulanmış penceredeki günlük talep toplamı / penceredeki takvim günü sayısı`; `ham aday = ortalama günlük talep × istekle açıkça verilen kapsama günü`. Fixture sürümü, Tenant × LegalEntity × SKU × Warehouse kapsamı, temel UoM, başlangıç ve bitiş tarihlerini taşır. Başlangıç ve bitiş dahil tarih aralığı boş olamaz; her takvim günü için tam bir kayıt bulunur. Yinelenen gün, günlük kaydın fixture kapsamı/temel UoM'siyle uyuşmaması, eksik/bilinmeyen gün, negatif talep veya boş/bozuk dönem sayısal aday üretmez. Doğrulanmış günlük `0` geçerlidir; eksik gün sıfıra dönüştürülmez. Kapsama günü istekle açıkça verilir ve sıfırdan büyüktür; sabit/örtük varsayılan yoktur. Günlük talep ve ham aday fixture içinde tutarlı temel UoM miktarıdır; bu kontrol canlı MDM doğrulaması değildir. Çekirdek ham decimal hesap sonucunu ve kapsamı, pencereyi, fixture sürümünü, günlük girdileri, toplamı, böleni, kapsama gününü ve hesap adımlarını içeren izi döndürür; nihai stok/sipariş birimine yuvarlamaz. Decimal toplam/bölme/çarpma taşması veya temsil edilemeyen sonuçta aday üretmez, hata nedenini açıklar; sessiz clamp/truncation yoktur. Haftalık Demand v2'nin günlere dağıtımı TBD'dir ve ilk dilimde kullanılmaz. Çekirdek yalnız bellek içi salt okunur hesap yapar; değerlendirme/policy veya audit kaydı oluşturmaz.

**Kapı ayrımı:** İlk çekirdek için Yöntem A, takvim günü, fixture tamlığı, pozitif kapsama günü ve ham decimal çıktı; ikinci çekirdek için yalnız bellek içi revision durumları kararlaştırıldı. Bunlar §18 A'da dar karar kaydıdır, canlı uygulama/AC kanıtı değildir. Çekirdeklerin kullanıcıya veya canlı kaynağa açılması ayrı izin/veri kapsamı kapısıdır; sonraki kalıcı yazma/gerçek onay dilimi için audit ve gerçek görev ayrılığı ayrıca zorunludur. Kararsız hesaplama veya etkinleştirme davranışı kodlanmaz. Fixture veya sentetik aktör sonucu canlı producer, yetkili LegalEntity kaynağı, Demand v2, Gateway veya audit kabulünün kanıtı değildir; bu yüzeyler §18 B'ye kadar kapalı kalır. Gerçek secret kaynak dosyası, fixture, log veya pack içine konmaz.

### Geçici servis kararı ve port sınırı

Ali'nin kararı: MOD-0191 ayrı geçici Diten.SafetyStockService içinde, güncel main tabanından bağımsız geliştirme adayıdır. Bugün MOD-0188 dalına veya Diten.PlanningService koduna bağlanmaz; MOD-0188'in dalı/kodu değişmez. 5069 Ali tarafından onaylandı. Bu oturumdaki ölçümde 5069 için dinleyici yoktu ve loopback bind testi başarılıydı. Bu, yalnız ölçüm anındaki kullanılabilirliktir; kalıcı port tahsisi, servis scaffold'u veya üretim izni değildir. AGENTS.md ile .antigravity/rules/ports.md kayıtları merkezî sahiplerin **bekleyen ayrı işi**; Gateway rotası integration-agent'ın **bekleyen ayrı işi**dir. Hiçbiri bu pack ile yapılmış sayılmaz.

Birleşme **bugün yapılmaz ve hedefi bugün seçilmez**. Geçici servis sınırı korunur; aşağıdaki göreli maliyetler gün/para tahmini değil, henüz uygulanmamış taşıma etkisidir.

| Taşınacak etki | PlanningService — ancak uygun kod main'e geldikten ve sahipleri onayladıktan sonra | Nihai SupplyChainService — DCP-009 hedefi |
|---|---|---|
| MOD-0191 feature | **Orta:** aynı planlama bağlamı olası uyum sağlar; ayrı servis namespace ve bağımlılıkları yeniden bağlanır. | **Orta:** feature tek sahibinde kalır; 5061 hedefinin servis yapısına taşınır. |
| DI/config ve servis sınırı | **Orta:** PlanningService'in main'deki gerçek DI/config'iyle uyuşma ve geçici servisi kapatma gerekir. Bugünkü açık dal kanıt sayılmaz. | **Yüksek:** origin/main'de SupplyChainService scaffold'u yok; MVP-6 sırası, DI/config ve geçici servisi kaldırma ayrıca yönetilir. |
| İzin/entitlement | **Orta:** permission anahtarları ve tenant/LE/data-scope bağları yeni hostta yeniden doğrulanır. | **Orta:** aynı güvenlik sınırı 5061 hostuna taşınır; scope ve rol testleri yeniden çalışır. |
| Mongo koleksiyonları | **Yüksek:** tenant-first index, collection sahipliği, veri taşıma/geri dönüş ve audit lineage bütünlüğü ayrı migration ister. | **Yüksek:** aynı fiziksel veri ve audit lineage taşıma/uzlaştırma yükü vardır; ikinci stok SoR'u açılamaz. |
| Gateway route | **Orta:** geçici 5069 downstream'i yeni hosta yönlendirme, OPTIONS/auth/header ve eski rota kapatma gerekir; integration-agent işi. | **Orta:** 5061 downstream ve geçici rota kapatma aynı ayrı integration-agent kontrolünü ister. |
| Test/kanıt | **Yüksek:** fixture, tenant/LE, audit, Demand/stock ve handoff regresyonu yeni hostta tekrarlanır. | **Yüksek:** aynı testlere MVP-6/SupplyChainService regresyonu ve birleşme kabulü eklenir. |

PlanningService seçeneği MOD-0188 dalından kod kopyalama veya ona bugünkü bağımlılık kurma izni değildir. SupplyChainService seçeneği MVP-6 scaffold sırasını öne çekmez. Taşıma ve hedef kararı Ali/Control Tower ile servis sahiplerinin sonraki ayrı kapısıdır.

## 9. Layout & Shell Contract

**r2 (DL-6 / DL-7, onay bekliyor):** İki tenant ekranı vardır ve her `.cshtml` sayfası `Layout = "_LayoutTenantShell";` satırını **açıkça** yazar; `_ViewStart.cshtml` varsayılanına güvenilmez, partial'larda `Layout` yazılmaz (partial kabuğu yeniden çizer). Klasörler `Views/SupplyChain/SafetyStockQuantities/` (manuel miktarlar: liste, oluştur / gerekçeli değişiklik offcanvas'ı, ayrıntı ve geçmiş QuickView'i) ve `Views/SupplyChain/SafetyStockPolicies/` (politikalar: liste, oluştur / yeni revision offcanvas'ı, ayrıntı ve karar geçmişi QuickView'i); rotalar `/SupplyChain/SafetyStockQuantities` ve `/SupplyChain/SafetyStockPolicies`. Okuma izni (`safety-stock.policies.read`) yoksa UAS-001: kabuk içinde tek açıklama, başlık / kart / boş tablo / eylem butonu çizilmez, yönlendirme yapılmaz. Eylem butonları yalnız ilgili izin varsa çizilir (§14). Tenant dilleri en, tr, fr, es, zh, ar, ru; `ar` sağdan sola. Aşağıdaki r1 paragrafı ekran kararından önceki taslaktır.

shell: tenant. Önerilen ana yüzey politika, girdi kaynakları, aday açıklaması, manuel değişiklik ve karar geçmişini birlikte gösteren özel çalışma alanıdır; salt CRUD/DataTable varsayılmaz. Her Razor sayfası açıkça Layout = "_LayoutTenantShell" seçer; Views/SupplyChain/SafetyStockOptimization/ önerilen klasördür. Tenant dilleri en, tr, fr, es, zh, ar, ru; .resx ve window.L10n bridge gerekir. İzinsiz kullanıcıya başlık/kart/boş tablo çizilmez, tek açıklama gösterilir. Canlı LegalEntity seçici Platform'un yetkili tam kümesi/dışlamalar sözleşmesine bağlıdır; boş/doğrulanamayan kapsamda iş yüzeyi açılmaz.

## 10. Backend File Convention

İlk izinli dilim geçici Diten.SafetyStockService altında saf Yöntem A hesaplama/fixture doğrulama çekirdeği ve odaklı testlerdir. İkinci izinli dilim bunun dışında saf bellek içi policy revision durum çekirdeği ve odaklı testlerdir; ikisi de command, handler, API, Mongo veya dış kontrat istemcisi açmaz. Sonraki ayrı onayla MOD-0191 feature'ı Commands/, Queries/, Handlers/CommandHandlers/, Handlers/QueryHandlers/, Validators/ ve SafetyStockOptimizationModels.cs düzeninde tasarlanır. Her command/query/handler/validator ayrı dosya; handler adında Command/Query/Request suffix yok. Dış kontrat istemcileri Application arayüzü, Infrastructure uygulaması üzerinden çalışır; handler doğrudan HTTP/DB kodu taşımaz. GoldenReferenceSlim/Compact gerçek kodu ve pack'leri okundu; bunların DataTable CRUD yüzeyi bu özel çalışma alanına otomatik kopyalanmaz. Geçici servisteki gerçek base/repository/audit altyapısı ayrıca doğrulanmadan sonraki uygulama dosya listesi tamamlanmış sayılamaz.

**r2 — ölçülen taban ve dosya düzeni (onay bekliyor).** Ölçüldü (2026-11-23): r1 manuel miktar ve politika komutları Golden Reference klasör düzeninde değildir; `Diten.SafetyStockService.Application/ManualQuantityContracts.cs` tek `ManualQuantityCommand` kaydı ve `ManualQuantityOperation` (`Create`, `Submit`, `Approve`) enum'u, `ManualQuantityHandler.cs` tek handler, `Persistence/ManualQuantityMongoStore.cs` tek `ExecuteAsync` taşır. r2 için önerilen düzen (Golden Reference Slim backend klasörleri, `Features/ManualQuantities/` altında):

```text
services/Diten.SafetyStockService/src/Diten.SafetyStockService.Application/Features/ManualQuantities/
├── Commands/      ActivateManualQuantityCommand.cs, CreateManualQuantityOverrideCommand.cs,
│                  RejectManualQuantityCommand.cs (yalnız S-4), MigrateApprovedQuantitiesCommand.cs
├── Queries/       GetManualQuantityListQuery.cs, GetManualQuantityByIdQuery.cs, GetManualQuantityHistoryQuery.cs
├── Handlers/CommandHandlers/  ActivateManualQuantityHandler.cs, CreateManualQuantityOverrideHandler.cs, …
├── Handlers/QueryHandlers/    GetManualQuantityListHandler.cs, GetManualQuantityByIdHandler.cs, GetManualQuantityHistoryHandler.cs
├── Validators/    ActivateManualQuantityValidator.cs, CreateManualQuantityOverrideValidator.cs, …
└── ManualQuantitiesModels.cs
```

Politika ekranı okuma uçları aynı düzende `Features/Policies/Queries` + `Handlers/QueryHandlers` altına girer. Handler adında `Command` / `Query` soneki yoktur; handler HTTP veya Mongo kodu taşımaz, depo arayüzü (`IManualQuantityStore`) üzerinden çalışır.

**Bilinen sapmalar (sahip kabulü gerekir, §24 S-8):** G-0191-01 — r1'in düz `ManualQuantityCommand` / `PolicyMutationCommand` yapısı r2'de taşınmaz; yeni komutlar yukarıdaki düzende yazılır, eski yapının taşınması ayrı takip işidir (FU-0191-GR). G-0191-02 — Golden Reference Slim'in `Update`, `Delete` ve `BulkDelete` komutları yoktur: manuel miktar ve politika kayıtları oluşturulduktan sonra değişmez (K2) ve değişmez yerel iz silinemez; düzeltme gerekçeli değişiklik ya da yeni revision ile yapılır. Soft delete yolu açılmaz.

## 11. Frontend File Contract

**r1 taslağı (r2 ekran kararından önce; künyedeki `golden_reference` / `data_mode` / `form_field_count` artık r2'nindir):** Özel tenant çalışma alanı için beklenen yüzeyler: kapsamlı policy seçimi; revision/girdi kaynağı/uyarı ayrıntısı; aday ile manuel değerin yan yana açıklaması; gerekçe ve onay geçmişi. Ekran listesi, create/edit form alan sayısı ve etkileşim tasarımı ürün sahibiyle TBD. Bu nedenle golden_reference: none ve data_mode/form_field_count yoktur. DataTable liste ekranı sonradan onaylanırsa kullanıcı form alanları sayılır; ≤8 Slim, >8 Compact, veri modu ve gerçek Golden Reference dosya seti ekran bazında pack'e eklenir. Yüklenen her veri yüzeyinde içeriğin biçimine uygun skeleton; yükleme, boş, hata ve yetkisiz durumlar ayrıdır. Browser yalnız Gateway 5000 veya yetkili aynı-origin MVC proxy kullanır.

**r2 — ekran kararı (onay bekliyor).** Alan sayımı (module-pack-standard §3): manuel miktar oluşturma formu politika (SKU × Warehouse) seçimi, miktar, başlangıç, bitiş, gerekçe = **5**; gerekçeli değişiklik formu yeni miktar ve gerekçe = 2 (kaynak bilgisi salt okunur); politika formu SKU, Warehouse, kapsama günü = 3. Hepsi ≤ 8 → `golden_reference: slim`. İki ekranın kümesi de kiracının sınırsız ekleyebildiği kayıttır → `data_mode: server` (frontmatter `screens`). Dosya seti Golden Reference Slim ile birebir (`frontend/Diten.Web/Views/DevEnablement/GoldenReferenceSlim/`):

```text
Views/SupplyChain/SafetyStockQuantities/
├── Index.cshtml                  (Layout = "_LayoutTenantShell" AÇIKÇA; UAS-001 dalı)
├── _Filter.cshtml                (şirket, SKU, depo, tarih [asOf], durum, tür)
├── _DataTable.cshtml             (data-dt-standard="v2", data-dt-data-mode="server", skeleton)
├── _IndexL10n.cshtml
├── _CreateEditOffcanvas.cshtml   (yalnız oluştur ve gerekçeli değişiklik; düzenleme yok — G-0191-02)
├── _DetailsQuickView.cshtml      (ayrıntı, kaynak / override zinciri, değişmez geçmiş, durum eylemleri)
└── SafetyStockQuantitiesIndex.cs
Views/SupplyChain/SafetyStockPolicies/       (aynı yedi dosya; SafetyStockPoliciesIndex.cs)
wwwroot/assets/js/SupplyChain/SafetyStockQuantities/index.js, index.l10n.js
wwwroot/assets/js/SupplyChain/SafetyStockPolicies/index.js, index.l10n.js
Controllers/SupplyChainSafetyStockQuantitiesController.cs, SupplyChainSafetyStockPoliciesController.cs  (aynı-origin proxy → Gateway)
Resources/Views/SupplyChain/SafetyStockQuantities/SafetyStockQuantitiesIndex.{en,tr,fr,es,zh,ar,ru}.resx
Resources/Views/SupplyChain/SafetyStockPolicies/SafetyStockPoliciesIndex.{en,tr,fr,es,zh,ar,ru}.resx
```

- Liste kolonları (miktarlar): SKU, depo, miktar + temel birim, geçerlilik başlangıç / bitiş, durum, tür (Manuel / Gerekçeli değişiklik), kaynak kayıt bağlantısı, politika revision'ı, son değişiklik zamanı. Hazırlayan / onaylayan / etkinleştiren adları yalnız QuickView'de, kullanıcı adı çözümlemesiyle (kişisel veri listede ve dışa aktarımda yer almaz).
- Durum eylemleri QuickView'de ve satır eylem menüsündedir: incelemeye gönder, onayla, reddet (S-4), etkinleştir, gerekçeli değişiklik aç. Her biri sunucudaki izin ve görev ayrılığıyla ayrıca denetlenir; ekrandaki gizleme yetki değildir. Onay / ret / etkinleştirme birincil butonu `data-dt-primary="chord"` (sonuç doğuran eylem), diğer offcanvas birincilleri `data-dt-primary="enter"`; onaylar ortak diyalogla, `window.confirm` yok.
- Sunucu modunda istemci `pageSize=` sabiti yok; servis `total` döndürür. Dışa aktarım sunucu tarafında (`export: { mode: 'server', url }`, BL-452); toplu seçim (`HasSelection`) ve `/bulk` ucu yoktur (G-0191-02).
- Şirket seçimi: tekli; proxy seçili şirketi `X-Legal-Entity-Id` başlığıyla iletir. Seçenekler merkezi "yetkili şirketlerim" ucu gelene kadar kiracının aktif şirketleridir ve servis her istekte MDM `lookup-validation` ile doğrular; bu kullanıcı-şirket yetkisi değildir (r1 geçici istisnası sürer).
- SKU ve depo görünen adının kaynağı §24 S-9'dur; uydurma ya da sabit liste yok, çözülemeyen ad "bilinmiyor" etiketiyle gösterilir ve kimlik kısaltması ipucu olarak verilir.
- Sayfa yardımı (UXH-001): sayfa kodları `SAFETYSTOCKQUANTITIES` ve `SAFETYSTOCKPOLICIES`; her biri `Help.{KOD}.Purpose`, `Help.{KOD}.Audience`, `Help.{KOD}.Step1…Step4` + `Step{n}Title` (7 dil); `PageHelpCatalog` iki sayfayı birbirine `Help.{KOD}.Related.{KOD}` ile bağlar. Tur yok (beş tur akışından biri değil). Menü anahtarları `Nav.Page.SAFETYSTOCKQUANTITIES`, `Nav.Page.SAFETYSTOCKPOLICIES`.
- Mockup turu gerekip gerekmediği §24 S-10'dur.

## 12. Validation Rules

| Alan / işlem | Zorunlu ön koşul | Hata / açık karar |
|---|---|---|
| Tenant/LegalEntity (sonraki kullanıcı yüzeyi) | Tenant sunucuda çözümlenir; seçilen tek LE Platform tam yetkili küme ve dışlamalar içinde her istekte yeniden doğrulanır. İlk saf fixture çekirdeğinde kullanıcı seçimi/Platform çağrısı yoktur. MDM lookup yalnız kimlik doğrular. | Kapsam belirsizse kapalı; başka tenant 404; aynı tenant yetkisiz LE create 403 / sıfır kayıt ancak yetkili sonuç sözleşmesi bu ayrımı doğrulayınca. |
| SKU/Warehouse/UoM | Canonical kimlikler ve birim eşleşir; payload master veya stok yetkisi sağlamaz. | Geçersiz/eksik kaynakla etkin sonuç yok. |
| İkinci dilim bellek içi revision | Draft → InReview → Approved veya gerekçeli Rejected; önemli edit/retry yeni kimlikli Draft revision; her geçişte beklenen sürüm; hazırlayan/önemli editör onaylayamaz; terminal revision değişmez. | Eski sürüm, yinelenen kimlik, geçersiz geçiş, öz onay veya gerekçesiz ret açık hata/çatışma döndürür; HTTP kodu uygulanmaz. |
| Gelecekteki kalıcı policy revision | Zorunlu alanlar, sürüm token'ı ve geçerlilik çakışması onaylı iş kuralına uyar. | Eksik 400, duplicate/çakışma 409; etkinlik ve kalıcı çakışma ayrıntısı TBD. |
| İlk dilim günlük fixture | Sürüm, Tenant × LegalEntity × SKU × Warehouse, temel UoM, başlangıç ve bitiş tarihi zorunlu; başlangıç ≤ bitiş, sınırlar dahil her takvim gününde tam bir kayıt gerekir. Günlük kayıt kapsamı/birimi fixture başlığıyla eşleşir; gerçek sıfır talep geçerlidir. | Eksik/bilinmeyen veya yinelenen gün, kapsam/birim uyuşmazlığı, negatif talep ve boş/bozuk dönem aday üretmez. Fixture içi tutarlılık canlı MDM yetkisi/doğrulaması değildir. |
| İlk dilim Yöntem A / kapsama günü | Ortalama günlük talep × istekle açıkça verilen sıfırdan büyük takvim günü kapsaması; ham decimal sonuç ve hesap izi döner. | Eksik, sıfır veya negatif kapsama günü aday üretmez; örtük/sabit varsayılan yok. Decimal taşması/temsil hatası aday üretmez. Nihai stok/sipariş birimi yuvarlaması yapılmaz; Yöntem B onaylı değil. |
| Canlı hesap girdisi | Kaynak asOf/sürüm/bütünlük, onaylı Demand v2 durumu, availability, ürün ve gerekiyorsa BOM ayrı canlı dilimde bağlanır. | Kaynak eksik/stale/invalidated ise açıklamalı kapalı sonuç; v1 fallback yok. İlk fixture çekirdeği bu çağrıları yapmaz. |
| Manuel değişiklik/onay | Gerekçe, önceki/yeni değer, aktör, zaman ve bağımsız karar izi; onay yetkisi ve görev ayrılığı r2'de §23.5. | Eksik gerekçe/izin, eski sürüm veya audit başarısızlığında etki yok. |

**r2 — alan ve işlem kuralları (onay bekliyor).** HTTP kodları r1 manuel miktar ucunun bugünkü eşlemesini izler (`ManualQuantityController`): geçersiz istek 422, kapsam dışı / bulunamadı 404, durum / sürüm / çakışma / görev ayrılığı 409, yetki kaynağı erişilemez 503, izin yok 403.

| Alan / işlem | Zorunlu | Kural | DB / işlem | Ön kontrol |
|---|---|---|---|---|
| Idempotency-Key (her yazma) | Evet | Tek başlık, boş değil, ≤ 128 karakter | `TenantId + ActorId + IdempotencyKey` benzersiz alındı | Aynı anahtar + aynı içerik → aynı sonuç; farklı içerik → 409 |
| ExpectedVersion (etkinleştir, ret, override kaynağı) | Evet | > 0; kaydın güncel `Version`'ına eşit | Güncelleme filtresinde `Version` | Eşit değilse 409, sessiz üzerine yazma yok |
| Etkinleştir: durum | Evet | Kayıt `Approved` olmalı | Durum filtresi | Başka durum 409 |
| Etkinleştir: çakışma (K1, seçenek A) | Evet | Aynı Tenant × LegalEntity × SKU × Warehouse'ta aralığı örtüşen `Active` kayıt yok | Politika sürüm kilidi seriyi sıralar | Örtüşme 409; eski kayıt kapatılmaz, kısaltılmaz |
| Etkinleştir: bütünlük | Evet | Oluştur / gönder / onayla izlerinin üçü değişmez yerel izde, aktörleri kayıttakiyle aynı; politika revision'ı onaylı ve onay izi var | Aynı işlem | Eksik ya da çelişkili iz 503, etkinleştirme yok |
| Etkinleştir: görev ayrılığı | Evet | §23.5 | — | İhlal 409 |
| Etkinleştir: temel birim | Evet | Kaydın `BaseUomId`'si ürünün güncel temel birimiyle aynı | — | Farklıysa 409; dönüşüm yapılmaz |
| Override: kaynak | Evet | `SourceQuantityId` aynı serideki `Active` kayıt; kaynak `ExpectedVersion` eşit | Kaynak okunur, yazılmaz | Kaynak yok / başka seri 404; `Active` değil ya da sürüm farklı 409 |
| Override: yeni miktar | Evet | decimal, ≥ 0, kaynak miktardan farklı | — | Negatif ya da aynı miktar 422 |
| Override: gerekçe | Evet | Trim sonrası boş değil, ≤ 1000 karakter | — | Eksik 422 |
| Override: geçerlilik aralığı | Evet | Kaynağın aralığıyla aynı (sunucu kopyalar, istemci gönderemez) — §24 S-1 cevabına bağlı | — | İstemci aralık gönderirse 422 |
| Override: temel birim | Evet | Kaynakla ve ürünün güncel temel birimiyle aynı | — | Farklıysa 409 |
| Reddet (yalnız S-4) | Evet | Kayıt `InReview`; gerekçe zorunlu; reddeden hazırlayan / gönderen değil | Durum + sürüm filtresi | Gerekçesiz 422, öz ret 409 |
| Liste / geçmiş sorgusu | — | `page ≥ 1`, `pageSize` 1…100, sıralama alanı beyaz listeden | Tenant-first indeks | Aralık dışı 422; şirket filtresi payload'dan değil başlıktan |

## 13. Failure Path to Verify

- **Aynı kapsam/etkin dönem için çakışan policy:** İkinci kayıt/etkinleştirme 409; tek geçerli sürüm kuralı CT tarafından tanımlanana dek etkinleştirme kapalı.
- **Eksik yöntem veya kaynak:** 400 ya da kaynağa uygun kapalı hata; sayısal aday üretilmez, stok hareketi ve MRP etkisi oluşmaz. Doğrulanmış sıfır talebin sıfır adayı bu hata durumundan ayrıdır.
- **İlk dilim geçersiz girdi/taşma:** Eksik/bilinmeyen veya yinelenen takvim günü, negatif günlük talep, boş/bozuk pencere, fixture sürümü/kapsamı/temel UoM'si eksikliği veya günlük kayıt uyuşmazlığı, eksik/sıfır/negatif kapsama günü ve decimal taşması/temsil hatası sayısal aday üretmez; neden açıklanır. Gerçek sıfır gün geçerlidir; hiçbir sonuç clamp edilmez veya nihai stok/sipariş birimine yuvarlanmaz.
- **Yetkisiz kullanıcı/LE:** İzin yok 403; başka tenant veya kapsam dışı mevcut policy ID 404/boş; kapsam kaynağı arızası erişim açmaz.
- **Eşzamanlı revizyon/onay:** Eski teknik Version/state token 409; onay veya override sessiz overwrite yapmaz.
- **Demand v2 invalidated/eksik parça:** Aday ve henüz uygulanmamış tüketim bloke; v1'e veya eski revision'a sessiz dönüş yok; kesin yeniden değerlendirme protokolü TBD.
- **Audit yazma hatası:** GxP/K2 sınıfıysa politika değişikliği/onay durur; seçilen serviste doğrulanmış fail-closed yol yoksa komut uygulanmaz.

**r2 — doğrulanacak hata yolları (onay bekliyor; her biri §17 r2 testinde ve AC'de):**

- **Çakışan etkinleştirme (K1, seçenek A):** Aynı seride aralığı örtüşen `Active` kayıt varken etkinleştirme → 409; iki kayıt da değişmez, audit satırı yazılmaz, MRP okuması eskisi gibi kalır. Aynı anda iki örtüşen kaydın etkinleştirilmesi → tam biri 200, diğeri 409.
- **Görev ayrılığı ihlali:** Onaylayan, hazırlayan ya da gönderen etkinleştirmeye çalışırsa → 409 ve sıfır etki (§23.5). Override taslağını hazırlayan kendi taslağını onaylarsa → 409.
- **Durum dışı geçiş:** `Draft` / `InReview` / `Active` / `Superseded` kaydı etkinleştirme → 409; `Active` olmayan kaynaktan override → 409.
- **Eski sürüm:** Etkinleştirme ya da override'da `ExpectedVersion` güncel değil → 409; sessiz üzerine yazma yok.
- **Tekrar istek:** Aynı `Idempotency-Key` + aynı içerik → ilk sonucun aynısı, ikinci geçiş ya da ikinci iz yok; aynı anahtar + farklı içerik → 409.
- **Eksik gerekçe / izin:** Override'da gerekçe yok → 422; `safety-stock.quantities.activate` ya da `.override` izni yok → 403; başka kiracı veya şirketin kaydı → 404.
- **Bütünlüğü bozuk kayıt:** Oluştur / gönder / onayla izlerinden biri eksik ya da aktör uyuşmuyorsa etkinleştirme 503; okuma ucu da 503 (r1 davranışı), sıfır ya da 404 dönmez.
- **Geçiş (K1) hatası:** Tek seferlik geçiş bir kaydı `Active` yapamazsa (bütünlük ya da beklenmeyen çakışma) o seri `Approved` kalır, okuma o seride 503 döner, servis sağlık ucu geçişi "tamamlanmadı" gösterir; hiçbir seri sessizce 404'e (MRP'de DEGRADED) ya da sıfıra düşmez.
- **MDM / kapsam:** Seçili şirket MDM'de doğrulanamazsa → 503 ve sıfır etki (r1 kuralı r2 komutlarına da uygulanır).
- **Audit hatası (yerel iz ya da BL-501 giden kutusu):** Etkinleştirme, override ya da geçiş işleminde iz yazılamazsa işlem tamamen geri alınır; sabotaj testi her komut için ayrı.
- **Yetkisiz ekran:** Okuma izni yoksa sayfa iskeleti çizilmez (UAS-001); okuma var, eylem izni yoksa eylem butonu çizilmez ve doğrudan API çağrısı 403 döner.

## 14. Authorization Convention

[Authorize] ve action bazlı [HasPermission] gerekir. Öneri namespace'i safety-stock.policy.read/create/update/submit/approve/activate ve safety-stock.evaluation.read/run, safety-stock.override.create; kesin anahtarlar, ModuleCode/entitlement ve rol matrisi CT/EA onayına bağlı TBD'dir. Policy yazma, değerlendirme, onay, Demand okuma ve inventory availability okuma izinleri birbirinin yerine geçmez. Actor type tenant_user; servis hesabı için ayrı teknik kimlik ve aynı Tenant/LE/data-scope sınırı gerekir. Veri kapsamı hangi alanlara çevrilecek (en az LegalEntity; SKU/Warehouse alt kapsamı TBD), dışlamalar ve tenant-wide izni/anahtarı Platform sözleşmesiyle kararlaştırılır. JWT claim'i ya da MDM lookup-validation kullanıcının şirket yetkisi değildir. Politika onaylayanı kendi değişikliğini onaylayabilir mi: TBD, onaylanmadan izin açılmaz.

**r2 — izin anahtarları (öneri; r2 onay satırıyla kesinleşir).** Yukarıdaki r1 aday listesindeki tekil `safety-stock.policy.*` / `safety-stock.override.create` adayları kullanılmaz: r1'de yayımlanan altı anahtar çoğul kaynak adı taşır (`policies`, `evaluations`) ve PKS-001 §2 gereği anlamları donmuştur; `safety-stock.policy.activate` ayrıca yanlış nesneyi (politikayı) adlandırır ve ileride politika etkinleştirmesi gerekirse o anahtarın anlamını kilitlerdi. Önerilen tablo:

| Eylem | Anahtar | PKS-001 katmanı | Durum |
|---|---|---|---|
| Manuel miktar ve politika okuma, ekranlar, geçmiş | `safety-stock.policies.read` | Tier 1 | r1'de yayımlı; değişmez |
| Manuel miktar oluştur | `safety-stock.policies.create` | Tier 1 | r1'de yayımlı; değişmez |
| İncelemeye gönder (normal ve override taslağı) | `safety-stock.policies.submit` | Tier 3 (`submit`) | r1'de yayımlı; K2 gereği override incelemesi de bununla |
| Onayla (normal ve override taslağı); reddet yalnız §24 S-4 kabul edilirse | `safety-stock.policies.review` | Tier 3 (`review`) | r1'de yayımlı; ret eklenirse anlam genişlemesi S-4'te sahibe sorulur |
| **Etkinleştir** (`Approved → Active`) | **`safety-stock.quantities.activate`** | Tier 2 (`activate`) | **yeni (K2)** |
| **Gerekçeli değişiklik taslağı aç** | **`safety-stock.quantities.override`** | Tier 3 (`override`) | **yeni (K2)** |

- **Tier-3 eylem kaydı (PKS-001 §5):** `override` — "onaylı ve etkin bir kaydı yerinde değiştirmeden, kaynak kimliği, eski / yeni değer ve zorunlu gerekçeyle yeni bir taslak açar". Bu pack, `safety-stock.*` ad alanında bu fiilin sahibidir.
- **Seçenek dışı bırakılan alternatif (sahip isterse):** `safety-stock.quantity-overrides.create` (Tier 1 `create`, yeni fiil yok, rol köprüsü işi yok). Karar kaydındaki iki seçenekten biri olmadığı için öneri olarak değil, §24 S-6'da alternatif olarak yazıldı.
- **Kayıt yeri:** iki anahtar `SafetyStockManifestProvider` içinde `ApiPermissions` olarak, kapsam `Tenant`; r1 kuralı gibi Admin rol şablonuna eklenmez, rol ataması kiracı yöneticisinindir. Ekranlar için manifest `Pages` alanına iki sayfa tanımı eklenir (okuma izni `safety-stock.policies.read`).
- **Uygulama:** her uçta `[Authorize]` + ilgili anahtar (r1'deki `[Authorize(Policy = "…")]` deseni korunur); izin kontrolü kapsam ve görev ayrılığı kontrolünün yerine geçmez. Actor type `tenant_user`; tek seferlik geçiş (§23.3) kullanıcı isteği değildir, sistem aktörüyle servis başlangıcında çalışır ve izin anahtarı taşımaz.
- **Ad alanı:** `safety-stock.*` PKS-001 §4 tablosunda ayrı satır değildir; X-3 (§23.11). **Rol köprüsü:** `override` yeni fiildir; X-4.

## 15. Gateway / API Routing Decision

Karar TBD. MOD-0191 API resource adı, endpoint/method matrisi, mevcut catch-all ve Gateway güvenlik profili CT/integration-agent tarafından doğrulanmadan rota eklenmez. Geçici servis 5069 kararı Gateway route'unun eklenmiş veya merkezî port kaydının yapılmış olduğu anlamına gelmez. Gerekirse integration-agent explicit base ve /{everything} rotalarını PATCH/OPTIONS dahil ayrı görevle ekler. Frontend Gateway 5000'den geçer; ocelot.json protected path'tir. Demand/Inventory/Product/BOM tüketimi published contract üzerinden olur; başka modülün DB koleksiyonunu veya iç tipini paylaşmaz.

**r2 kararı (öneri): Gateway değişikliği gerekli.** Ölçüldü (2026-11-23): `gateway/Diten.ApiGateway/ocelot.json`'da `/api/v1/safety-stock` rotası ve 5069 downstream'i yok; catch-all yok. Ekranlar (DL-6 / DL-7) aynı-origin MVC proxy'den Gateway'e gider; tarayıcı 5000'e de 5069'a da doğrudan gitmez.

- **X-1 (integration-agent):** iki rota — upstream `/api/v1/safety-stock` ve `/api/v1/safety-stock/{everything}` → downstream `localhost:5069` aynı yollar; yöntemler `GET`, `POST`, `OPTIONS` (r1 ve r2 uçlarında `PUT` / `PATCH` / `DELETE` yok); kimlik doğrulama diğer kiracı rotalarıyla aynı Bearer profili; `X-Legal-Entity-Id`, `Idempotency-Key` ve korelasyon başlıkları geçirilir. Kabul: kimliksiz istek 401 (404 değil), izinsiz 403, izinli 200; OPTIONS ön uçuşu geçer.
- **X-2 (merkezi sahip, kullanıcı onayı):** 5069'un AGENTS.md §3 tablosuna ve `.antigravity/rules/ports.md`'ye kaydı. X-1'in ön koşuludur (port uydurulmaz; §3 tek kaynaktır).
- MOD-0189'un servisten servise okuması bugün olduğu gibi doğrudan 5069'dur (PlanningService `SafetyStockService` HTTP istemcisi); bu, tarayıcı kuralının istisnası değil, sunucu içi çağrıdır ve Gateway rotasına bağlı değildir.
- Bu pack `ocelot.json`'a, AGENTS.md'ye ve `ports.md`'ye yazmaz.

## 16. Acceptance Criteria

- [ ] AC-S01: SafetyStockPolicy dışındaki stok balance, forecast, MRP proposal ve PO kayıtlarında MOD-0191 yazıcısı yok; contract testinde inventory erişimi yalnız availability read'dir.
- [ ] AC-S02: Her policy/revision/aday/manuel karar Tenant ve sunucuda doğrulanmış LE ile sorgulanır; iki tenant ve iki LE verisi birbirine görünmez; kapsam daralınca eski UI seçimi doğrudan API'de erişim sağlamaz.
- [ ] AC-S03: İlk dilim yalnız Yöntem A'yı sürüm/kapsam/temel UoM/tarihleri açık fixture ile değerlendirir; başlangıç ve bitiş dahil her takvim gününde tam bir kayıt bulunur. Eksik/bilinmeyen veya yinelenen gün, kapsam/birim uyuşmazlığı, negatif talep, boş/bozuk dönem ve eksik/sıfır/negatif kapsama günü sayısal aday vermez. Doğrulanmış sıfır gün geçerlidir. Canlı run/activate ve aşağı akış etkisi kapalıdır.
- [ ] AC-S04: Aynı tam fixture sürümü, Tenant × LegalEntity × SKU × Warehouse kapsamı, pencere, temel UoM ve pozitif kapsama günü aynı ham decimal aday miktarını ve hesap izini verir; testler günlük toplam / takvim günü sayısı × kapsama gününü sabit örneklerle ölçer. İz kapsamı, pencereyi, sürümü, girdileri, toplamı, böleni, kapsama gününü ve hata nedenini taşır. Decimal taşmasında aday yoktur; clamp/truncation, nihai stok/sipariş birimi yuvarlaması veya kalıcı evaluation/policy kaydı yoktur. Fixture kanıtı canlı kaynak veya AC kapanışı sayılmaz.
- [ ] AC-S05: Aday, manuel değişiklik ve onaylı son değer ayrıdır; her manuel değişiklikte eski/yeni değer, gerekçe, aktör, zaman ve revision görünür; eksik gerekçede kayıt yoktur.
- [ ] AC-S06: Revizyon/onay/eşzamanlılık çatışmasında 409 ve sıfır kısmi değişiklik; policy iş sürümü teknik Version'dan ayrı kalır.
- [ ] AC-S07: Demand v1 hiç çağrılmaz; v2 tüketici onayı gelince Published, Superseded, Invalidated, eksik sayfa/checksum, gecikmiş olay ve servis arızası için kapalı davranış ortak testle kanıtlanır.
- [ ] AC-S08: BOM gereken onaylı üretim senaryosunda yalnız effective BOM/version tüketilir; senaryo kararı yoksa BOM etkisi üretim kapalıdır.
- [ ] AC-S09: Tenant ekranları açıkça _LayoutTenantShell seçer; yedi dil RESX paritesi, yükleme/boş/hata/izinsiz yüzeyleri ve yalnız Gateway akışı browser smoke ile doğrulanır.
- [ ] AC-S10: Beş onaylı komut ve değişmez geçici `c` audit'i aynı Mongo işlemindedir; audit arızasında sıfır iş etkisi gerçek replica set ve sabotaj testleriyle gösterilir. BL-501 merkezi bağlantısı ayrıca açık kalır; geçici iz merkezi audit sayılmaz.
- [ ] AC-S11: MOD-0189'a güvenlik stoğu aktarımı yalnız onaylı, geçerli policy revision'ı ve kaynak bütünlük bilgisini kullanır; idempotency ve invalidation etkisi iki taraflı sözleşme ile test edilir. Sözleşme onaylanana kadar aktarım kapalıdır.

**r2 kabul ölçütleri (onay bekliyor; dilim eşlemesi §22 altında):**

- [ ] AC-S12: `POST /api/v1/safety-stock/policies/{policyId}/manual-quantities/{quantityId}/activate` (`safety-stock.quantities.activate`, `Idempotency-Key`, gövde `PolicyRevisionId`, `SkuId`, `WarehouseId`, `ExpectedVersion`) `Approved` kaydı `Active` yapar: 200, `State = Active`, `ActivatedBy` = çağıran, `ActivationSource = Command`, `Version` bir artar; miktar, birim, aralık, gerekçe, hazırlayan alanları bayt bayt aynı kalır.
- [ ] AC-S13: Aynı Tenant × LegalEntity × SKU × Warehouse'ta aralığı örtüşen `Active` kayıt varken etkinleştirme 409 döner; iki kayıt ve yerel iz değişmez. Uç uca değen (bitiş + 1 gün = başlangıç) aralıklar örtüşme sayılmaz; aynı gün paylaşan aralıklar sayılır. Gerçek replica set'te iki örtüşen kaydın eşzamanlı etkinleştirilmesinde tam biri 200, diğeri 409.
- [ ] AC-S14: Kaydı onaylayan kişi etkinleştiremez (K2): 409, sıfır etki. §24 S-2 kabul edilirse hazırlayan ve gönderen de etkinleştiremez; testler üç ayrı aktörle (hazırlayan, onaylayan, etkinleştiren) başarı ve her yasak eşleşme için 409 gösterir.
- [ ] AC-S15: `GET …/manual-quantities/effective?skuId&warehouseId&asOf` yalnız `Active` kaydı döner. `Approved` ama `Active` olmayan kayıt 404 döner (MRP'de o hafta DEGRADED, sıfır değil); bütünlüğü bozuk `Active` kayıt 503 döner. Yanıt v1.1 alanlarını aynı adlarla taşır, `source` değeri `Manual` kalır; v1.2 eklemeli alanları `state`, `kind`, `activatedAt`, `sourceQuantityId` döner.
- [ ] AC-S16: Tek seferlik geçiş (K1), r2 kodunun ilk açılışında bütünlüğü doğrulanmış her `Approved` kaydı `Active` yapar (`ActivationSource = MigrationK1`, aktör sistem işareti) ve her kayıt için aynı Mongo işleminde bir yerel iz satırı yazar. Geçişten önce ve sonra aynı (SKU, depo, `asOf`) üçlüleri için effective ucu aynı miktar, birim, aralık ve politika revision'ını döner; ölçüm r1 tohum verisiyle gerçek Mongo'da yapılır.
- [ ] AC-S17: Geçiş idempotenttir: ikinci açılış hiçbir kaydı değiştirmez ve iz yazmaz. Geçiş tamamlanmadan effective ucu 503 döner (404 ya da sıfır değil); geçişin bir kaydı dönüştüremediği seride uç 503 döner ve sağlık ucu geçişi "tamamlanmadı" gösterir.
- [ ] AC-S18: `POST /api/v1/safety-stock/policies/{policyId}/manual-quantities/{sourceQuantityId}/overrides` (`safety-stock.quantities.override`) gövdedeki yeni miktar ve zorunlu gerekçeyle `Kind = Override`, `State = Draft` yeni kayıt açar: 201; `SourceQuantityId`, `PreviousQuantity` (sunucunun kaynaktan okuduğu), `BaseUomId` ve aralık kaynaktan; kaynak kaydın bütün alanları ve `Version`'ı değişmez (K2). Gerekçesiz 422, `Active` olmayan kaynak 409, başka seri / şirket / kiracı kaynak 404.
- [ ] AC-S19: Override taslağı mevcut uçlarla incelenir: `…/submit` (`safety-stock.policies.submit`) ve `…/approve` (`safety-stock.policies.review`); taslağı hazırlayan ya da gönderen onaylayamaz (409). Onaylanan override `Approved` olur, kendiliğinden `Active` olmaz.
- [ ] AC-S20: Onaylı override'ın etkinleştirilmesi §24 S-1 cevabına göre ölçülür. Cevap gelene kadar K1 lafzı geçerlidir: kaynak `Active` iken örtüşen override etkinleştirmesi 409 döner. S-1 seçenek A kabul edilirse: tek işlemde override `Active`, kaynak `Superseded` (`SupersededBy` = override), kaynağın miktarı ve aralığı değişmez; effective ucu aynı aralıkta override'ı döner; işlem yarıda kesilirse ikisi de eski durumunda kalır.
- [ ] AC-S21: (Yalnız §24 S-4 kabul edilirse) `POST …/manual-quantities/{quantityId}/reject` (`safety-stock.policies.review`) `InReview` kaydı gerekçeyle `Rejected` yapar; gerekçesiz 422, hazırlayan / gönderen 409; `Rejected` kayıt etkinleştirilemez.
- [ ] AC-S22: Her r2 yazma komutu (etkinleştir, geçiş, override, ret) iş kaydı ve değişmez yerel izi aynı Mongo işleminde yazar; iz ekleme kasıtla bozulduğunda her komutta sıfır iş etkisi gerçek replica set ve sabotaj testiyle gösterilir. Aynı `Idempotency-Key` + aynı içerik ikinci iz yazmaz; farklı içerik 409.
- [ ] AC-S23: `SafetyStockManifestProvider` iki yeni anahtarı (`safety-stock.quantities.activate`, `safety-stock.quantities.override`) `Tenant` kapsamıyla kaydeder; Admin rol şablonuna eklenmez; altı r1 anahtarının metni ve anlamı değişmez. Anahtarsız çağrı 403.
- [ ] AC-S24: Yeni okuma uçları (§23.8) yalnız JWT kiracısı ve MDM'de doğrulanmış seçili şirket kapsamında veri döner; iki kiracı ve iki şirketle çapraz istek 404 / boş; sunucu modunda `total` döner, `pageSize > 100` 422.
- [ ] AC-S25: Miktar ve politika QuickView'leri kaydın değişmez yerel izini (kim, ne, ne zaman, önceki / sonraki durum, gerekçe) `safety-stock.policies.read` ile kaydın kendi ekranında gösterir; böylece AUD-001 §5 `c` yolu koşul 3 iki iz için de sağlanır ve audit defterindeki "iz görünürlüğü bekliyor" notu kapanır.
- [ ] AC-S26: Tüm `Views/SupplyChain/SafetyStockQuantities/*.cshtml` ve `Views/SupplyChain/SafetyStockPolicies/*.cshtml` sayfa dosyalarında `Layout = "_LayoutTenantShell"` açıkça yazılı; partial'larda `Layout` yok.
- [ ] AC-S27: `python3 .antigravity/scripts/verify_datatable_page.py . --area SupplyChain --module SafetyStockQuantities --reference slim --api-profile proxy --data-mode server` ve aynı komut `SafetyStockPolicies` için PASS; `quality-gate-datatable` ve vitest `diten-enter-primary` (BL-586) yeşil.
- [ ] AC-S28: İki ekranın `.resx` dosyaları 7 dilde aynı anahtar kümesini taşır (en, tr, fr, es, zh, ar, ru; İngilizce dışı değerler İngilizceden farklı); `ar` sayfası RTL çizilir; ekranda hardcoded kullanıcı metni yok; sayfa yardımı anahtarları (§11) 7 dilde var.
- [ ] AC-S29: Okuma izni olmayan kullanıcı iki sayfada da kabuk içinde tek açıklama görür; başlık, kart, boş tablo, eylem butonu ve yönlendirme yok (UAS-001). Okuma izni olup `activate` / `override` / `review` / `submit` / `create` izni olmayan kullanıcı ilgili butonu görmez ve aynı çağrıyı doğrudan yaptığında 403 alır.
- [ ] AC-S30: Tarayıcı smoke'u: ekranlar yalnız `/SupplyChain/SafetyStockQuantities/api…` ve `/SupplyChain/SafetyStockPolicies/api…` aynı-origin proxy'sini çağırır; render edilen HTML ve JS'de `5069` ve doğrudan servis adresi yok; proxy Gateway 5000 `/api/v1/safety-stock…` rotasından geçer (X-1 sonrası) ve kimliksiz Gateway çağrısı 401 döner.
- [ ] AC-S31: BL-501 (DL-8): her başarılı r2 ve r1 yazma komutu yerel izin yanında Platform merkezi günlüğüne bir kayıt bırakır (kaynak modül `safety-stock-optimization`, varlık türü ve kimliği, aktör, kiracı); olay komutun Mongo işlemine katılır, başarısız komut kayıt bırakmaz; giden kutusu yazımı bozulduğunda komut geri alınır. Kayıt Platform denetim listesinde canlı görülür; yerel iz silinmez.
- [ ] AC-S32: Ölçülen r1 davranışının r2 kararı (§24 S-7) testle sabitlenir: politikaya yeni revision taslağı açıldığında o serinin `Active` miktarı için effective ucu S-7 cevabının söylediğini döner (bugün 503; ölçüldü 2026-11-23, `ManualQuantityMongoStore.ReadEffectiveAsync` `policy.CurrentRevisionId` eşitliği).
- [ ] AC-S33: Üretici sözleşmesi `safety-stock-read-v1.2.openapi.yaml` DRAFT olarak yalnız eklemeli alanlar içerir; v1.1'e karşı geriye uyumluluk testi (aynı istek, v1.1 alanlarının adı / tipi / anlamı aynı) yeşil; MOD-0189 tüketici testi `Active` kayıtta `Found`, `Approved`-yalnız kayıtta `NotFound` (DEGRADED), bozuk kayıtta `Unavailable` sonucunu iki taraflı gösterir.

## 17. Test Expectations

**İlk salt okunur çekirdeğin izole test beklentisi:** fixture sürümü, Tenant × LegalEntity × SKU × Warehouse, temel UoM ve başlangıç/bitiş tarihleri zorunluluğu; sınırlar dahil gün sayısı ile kayıt sayısı/eşsiz tarihlerin eşleşmesi; tek günlük ve çok günlük geçerli pencere; doğrulanmış `0`; eksik/bilinmeyen veya yinelenen gün; günlük kapsam/birim uyuşmazlığı; negatif talep; ters/boş dönem; eksik/sıfır/negatif kapsama günü. Sabit örnekler ham decimal formülü ve açıklama izini ölçer; aynı girdi aynı çıktıyı verir. Decimal toplam, bölme ve çarpma sınırı/taşması, büyük fakat temsil edilebilir değer ve temsil edilemeyen sonuçta aday üretmeme sınanır; sessiz clamp/truncation ve nihai stok/sipariş birimi yuvarlaması yoktur. Fixture içi UoM doğrulaması canlı MDM testi değildir. Kalıcı kayıt ile canlı Demand v2/Inventory/Product/BOM/Platform çağrısının yokluğu kanıtlanır. Haftalık Demand v2 dağıtımı ve ürün adına yeni hizmet hedefi/üst eşik seçilmez. Gerçek secret fixture, kaynak dosyası veya logda kullanılmaz.

**İkinci izole dilimin testleri:** Draft → InReview → Approved ve gerekçeli Rejected; yeni kimlikli, aynı policy/kapsamlı Draft successor ve reddedilenden tekrar deneme; önceki nesnenin değişmemesi; her geçişte eski sürüm ve geçersiz durum çatışması; hazırlayan veya önemli editörün öz onayının reddi; terminal revision değişmezliği; gerekçenin ve karar izinin yalnız bellek içi sonuçta görünmesi. Sentetik aktör ve kapsam testleri gerçek RBAC/LegalEntity yetkisi, kalıcı audit veya AC kabulü değildir. İlk Yöntem A çekirdeğinin mevcut testleri ayrıca korunur.

**Onaylı beş yazma komutunun izole kanıtı:** tenant-first Mongo filtre/indeks/eşzamanlılığı; iki tenant ve iki LE ayrımı; dört onaylı izin, bağımsız inceleme, MDM aktif şirket kontrolü ve fail-closed testleri gerekir. Audit yazısı kasıtlı bozulduğunda her komutta sıfır iş etkisi gösterilir. Merkezi BL-501 ve gerçek kullanıcı/şirket yetkisi ayrı açık kapılardır. Override ve etkinleştirme bu dilimin dışındadır.

**Canlı kabul/AC kapanışı kanıtı** ayrıca gerçek Platform yetkili şirket tam kümesi/dışlama ve iptal sonrası erişim kesilmesini; onaylı Demand v2 producer ve MOD-0191 tüketici davranışını; gerçek Inventory/Product ve kapsamdaysa BOM üreticilerini; MOD-0189 handoff/fencing/idempotency'yi; Gateway'den geçen API'yi; yedi dil RESX, kullanıcı ekranı ve browser smoke'u; seçilen servisin gerçek audit pipeline'ında başarılı/reddedilmiş yazıların aktör/tenant/nesne/sonuç kaydını ve GxP/K2 audit arızasında işlemin durduğunu ölçer. Servis, frontend, gateway build ve architecture testleri bu aşamada raporlanır. Mock/fixture sonuçları bu canlı kanıtların hiçbirini tamamlamaz. DataTable verifier yalnız onaylı DataTable ekranı eklenirse çalışır.

**r2 test beklentisi (onay bekliyor; dilim başına):**

- **DL-2 (E4):** gerçek loopback Mongo replica set'te (27017–27021 kullanılmaz) etkinleştirme başarı yolu; durum dışı geçişler; örtüşen `Active` aralığa 409 ve uç uca değen aralığın kabulü; iki örtüşen kaydın eşzamanlı etkinleştirilmesinde tek kazanan; görev ayrılığı matrisi (hazırlayan / gönderen / onaylayan / etkinleştiren, S-2 cevabına göre); eski sürüm; tekrar istek (aynı ve farklı içerik); MDM kesintisinde 503 ve sıfır etki; iki kiracı ve iki şirket çapraz isteği; geçişin r1 tohum verisinde öncesi / sonrası eşit effective okuması, idempotent ikinci açılış, bir kaydın bozuk izle geçişi durdurması ve o seride 503; effective ucunun `Approved`-yalnız kayıtta 404 vermesi. Sabotaj: (1) çakışma filtresi kaldırılınca AC-S13 testi kırmızı, (2) görev ayrılığı kontrolü kaldırılınca AC-S14 testi kırmızı, (3) iz ekleme bozulunca etkinleştirme ve geçiş testleri kırmızı (sıfır iş etkisi), (4) okuma `State == Approved`'a geri çevrilince AC-S15 testi kırmızı; geri alınınca yeşil.
- **DL-3 (E4):** override taslağı başarı yolu; kaynak kaydın tüm alanlarının ve `Version`'ının değişmediği (önce / sonra karşılaştırma); `PreviousQuantity`'nin istemci gövdesinden değil kaynaktan geldiği (gövdeye sahte değer konunca yok sayılır ya da 422); gerekçesiz 422; `Active` olmayan kaynak 409; başka seri 404; submit / approve ile inceleme ve öz onay reddi; S-1 cevabına göre override etkinleştirmesi. Sabotaj: kaynak kaydı güncelleyen bir satır eklenince "kaynak değişmez" testi kırmızı; gerekçe doğrulaması kaldırılınca 422 testi kırmızı.
- **DL-4 (E2 + E5):** v1.1 ↔ v1.2 geriye uyumluluk sözleşme testi; MOD-0189 tüketici testiyle iki taraflı test (tüketici tarafı MOD-0189 revizyonunda). Sabotaj: v1.2'de `source` değeri değiştirilince tüketici testi kırmızı.
- **DL-5 (E4):** liste / tekil / geçmiş uçlarında kiracı ve şirket izolasyonu, sayfalama sınırları, `total`, sıralama beyaz listesi, soft delete filtresi.
- **DL-6 / DL-7 (E3 + E4):** `verify_datatable_page.py` (AC-S27), RESX parite, vitest (`diten-enter-primary`, `role-assignments-label-ledger` — X-4 sonrası), Web build, tarayıcı smoke'u (yükleme / boş / hata / yetkisiz durumları, `ar` RTL, mobil genişlik), yalnız proxy → Gateway yolu (AC-S30). Yetkisiz kullanıcı için ekran görüntüsü kanıtı.
- **DL-8 (E5):** canlı Platform ile merkezi kayıt; giden kutusu sabotajında komutun geri alınması; yerel izin korunduğu.
- Her dilimde ilgili servisin **tam** test takımı koşulur (süzgeçsiz); main'de aynı gün kırmızı olan testler ayrıca karşılaştırılır.

**r2 AC ↔ test ve sabotaj eşlemesi** (sabotaj: korumayı kasıtla bozunca test kırmızı, geri alınca yeşil; üretim koduyla ölçülür):

| AC | Test (olumlu + olumsuz) | Sabotaj |
|---|---|---|
| AC-S12 | etkinleştirme 200; alanların bayt bayt aynı kaldığı önce / sonra karşılaştırması; izinsiz 403 | sabotaj: etkinleştirme miktarı ya da aralığı değiştirecek bir atama eklenir → karşılaştırma testi kırmızı |
| AC-S13 | örtüşen `Active` → 409; uç uca değen aralık → 200; eşzamanlı iki etkinleştirme → tek kazanan | sabotaj: çakışma filtresi kaldırılır → 409 testi kırmızı; politika sürüm kilidi kaldırılır → eşzamanlılık testi kırmızı |
| AC-S14 | onaylayan / (S-2) hazırlayan / gönderen → 409; üç ayrı kişi → 200 | sabotaj: görev ayrılığı koşulu kaldırılır → 409 testleri kırmızı |
| AC-S15 | `Active` → 200; `Approved`-yalnız → 404; bozuk iz → 503; v1.1 alanları aynı | sabotaj: okuma `State == Approved`'a çevrilir → 404 testi kırmızı |
| AC-S16 | r1 tohum verisinde geçiş öncesi / sonrası effective okuma eşit; kayıt başına iz satırı | sabotaj: geçiş iz satırı yazmayı atlar → iz sayısı testi kırmızı |
| AC-S17 | ikinci açılış değişiklik yapmaz; geçiş bitmeden 503; bozuk seri 503 + sağlık ucu | sabotaj: tamamlanma işareti okunmaz → ikinci açılış testi kırmızı (r2 sonrası onaylı kayıt yanlışlıkla `Active` olur) |
| AC-S18 | override 201; kaynak alanları ve `Version` aynı; gerekçesiz 422; `Active` olmayan kaynak 409; başka seri 404; gövdedeki sahte eski miktar yok sayılır | sabotaj: kaynağı güncelleyen satır eklenir → "kaynak değişmez" testi kırmızı; gerekçe doğrulaması kaldırılır → 422 testi kırmızı |
| AC-S19 | override submit / approve; öz onay 409; onay sonrası `Approved`, `Active` değil | sabotaj: onayın yan etkisi olarak `Active` yazılır → testi kırmızı |
| AC-S20 | S-1 cevabına göre: 409 (cevap öncesi) ya da tek işlemde `Active` + `Superseded` ve yarıda kesilmede geri dönüş | sabotaj: (seçenek A) işlem dışı ikinci yazma → kesinti testi kırmızı |
| AC-S21 | (S-4) ret 200; gerekçesiz 422; öz ret 409; `Rejected` etkinleştirilemez | sabotaj: gerekçe doğrulaması kaldırılır → 422 testi kırmızı |
| AC-S22 | her r2 komutunda iz + iş aynı işlemde; aynı anahtar aynı içerik → aynı sonuç, farklı içerik → 409 | sabotaj: iz ekleyici hata atar → her komutta sıfır iş etkisi testi; alındı denetimi kaldırılır → tekrar testi kırmızı |
| AC-S23 | manifest iki yeni anahtarı taşır; altı r1 anahtarı değişmez; anahtarsız 403 | sabotaj: manifest satırı silinir → manifest testi kırmızı |
| AC-S24 | iki kiracı / iki şirket çapraz liste ve tekil istek 404 / boş; `pageSize > 100` 422; `total` | sabotaj: kiracı süzgeci kaldırılır → izolasyon testi kırmızı |
| AC-S25 | QuickView geçmişi izle aynı satırları gösterir; okuma izni yoksa geçmiş ucu 403 | sabotaj: geçmiş ucu izni kaldırılır → 403 testi kırmızı |
| AC-S26 | sayfa dosyalarında `Layout = "_LayoutTenantShell"`, partial'larda yok (dosya taraması) | sabotaj: bir sayfadan satır silinir → tarama kırmızı |
| AC-S27 | `verify_datatable_page.py` iki ekran PASS; vitest yeşil | sabotaj: `data-dt-data-mode` değeri değiştirilir → verifier FAIL |
| AC-S28 | RESX 7 dil parite; `ar` RTL tarayıcıda; hardcoded metin taraması | sabotaj: bir dilden anahtar silinir → parite kırmızı |
| AC-S29 | okuma izinsiz kullanıcı tek açıklama görür; eylem izinsiz kullanıcı butonu görmez, doğrudan çağrı 403 | sabotaj: izin dalı kaldırılır → yetkisiz ekran testi kırmızı |
| AC-S30 | render edilen HTML / JS'de `5069` yok; proxy → Gateway; kimliksiz Gateway 401 | sabotaj: JS'e doğrudan servis adresi yazılır → tarama kırmızı |
| AC-S31 | merkezi kayıt canlı görülür; başarısız komut kayıt bırakmaz; giden kutusu bozulunca komut geri alınır | sabotaj: katılım (enlist) atlanır → geri alma testi kırmızı |
| AC-S32 | S-7 cevabını sabitleyen test (bugün 503) | sabotaj: `CurrentRevisionId` koşulu cevaba aykırı değiştirilir → test kırmızı |
| AC-S33 | v1.1 ↔ v1.2 uyumluluk; MOD-0189 tüketici `Found` / `NotFound` / `Unavailable` | sabotaj: `source` değeri `Override` yapılır → tüketici testi kırmızı |

## 18. Ready-for-dev Checklist

Bu iki grup farklı kapılardır. Ali/Control Tower A grubunda iki saf çekirdeği, dört salt okunur ucu ve §3'teki beş yazma komutunu onayladı. Okuma ve yazma için geçici kapsam işlem izni + Tenant + MDM-geçerli seçili LegalEntity'dir; kullanıcı/şirket ve seri yetkisi açık güvenlik borcudur. `c` yolu işlem-içi audit yalnız geçici kanıttır; BL-501 ve canlı kabul kapanmaz. **B grubu** gerçek entegrasyon ve ilgili AC kapanışı içindir. `target: TBD` idari kararı açık kalır; tarih uydurulmaz.

### A — İzole geliştirmeye başlama kapısı

- [x] DCP-002 MOD-0191 / Safety Stock Optimization preflight exit 0; MOD-0188'den ayrı Blueprint modülü.
- [x] MVP-4 SafetyStockPolicy SoR ve dar ready-for-dev sınırı kaydedildi.
- [x] Ali ayrı geçici Diten.SafetyStockService:5069 ve güncel main'den bağımsız MOD-0191 yerleşimini kararlaştırdı; frontmatter service/service_port/service_status güncellendi. MOD-0188 dalı/PlanningService kodu bugünkü bağımlılık değildir.
- [x] Ali ilk izole dilimi kalıcı kayıt yapmayan, salt okunur Yöntem A çekirdeğiyle sınırladı: tamlığı doğrulanmış gün bazlı sürümlü fixture, takvim günü, açık kapsama günü; canlı çağrı, Gateway, UI, MOD-0189 handoff ve yazma dışarıda. Yöntem B onaylı değil. 5069'un AGENTS.md/ports.md kaydı ve Gateway route'u bekleyen ayrı işlerdir.
- [x] Ali ikinci izole dilimi yalnız bellek içi Draft → InReview → Approved/gerekçeli Rejected revision kuralları, yeni kimlikli successor/retry, beklenen sürüm, değişmez terminal revision ve sentetik aktörlerle öz onay yasağına açtı. Kalıcı yazma, gerçek yetki/audit, Active, override ve entegrasyon kapalıdır; bu karar test/AC kabulü değildir.
- [x] Ekip sahipliği frontmatter'da kayıtlıdır. Ali/Control Tower zorunlu `target` tarihi için yalnız ilk Yöntem A ve ikinci bellek içi revision çekirdeklerine dar istisna verdi; `target: TBD` korunur. Sonraki dilimlerin tarih ve birleşme kararları ayrıdır.
- [x] Ali ilk dilimin fixture şemasını ve sınırlarını kararlaştırdı: sürüm, Tenant × LegalEntity × SKU × Warehouse, temel UoM, başlangıç/bitiş; boş olmayan aralıkta başlangıç ve bitiş dahil her gün tek tam kayıt; sıfır geçerli, eksik/bilinmeyen/yinelenen gün, kapsam/birim uyuşmazlığı ve negatif talep kapalı. Açık pozitif kapsama günü zorunlu; ham decimal sonuç/iz döner, nihai stok/sipariş birimi yuvarlanmaz. Bu karar kaydı test veya AC kabulü değildir.
- [x] Ali/Control Tower salt okunur çekirdeğin sınırlı giriş/çıkış sözleşmesini ve §17 doğrulama beklentisini inceledi; veri veya kapsam belirsizse aday üretilmez. Haftalık Demand v2'yi günlere dağıtma kuralı bu dilimin dışındadır.
- [ ] **Sonraki canlı kaynak/kullanıcı yüzeyi için:** INVENTORY, PRODUCT-MASTER, koşullu BOM ve Demand v2 tüketici sözleşmeleri; Platform yetkili kümesine bağlı Tenant/LegalEntity veri kapsamı ve ayrı policy/Demand/stock işlem izinleri tasarlandı. JWT claim'i veya MDM lookup kullanıcıya şirket yetkisi vermez. Bu madde saf hesap çekirdeğinin ön koşulu değildir.
- [x] §3'teki dört salt okunur uç ve `safety-stock.policies.read` / `safety-stock.evaluations.read` izinleri Ali/CT tarafından 5069'da doğrudan test için onaylandı; API/host geliştirme izni açıldı. MDM `lookup-validation` seçilen şirket referansını fail-closed doğrular. Geçici okuma kapsamı yalnız izin + Tenant + MDM-geçerli LE'dir; kullanıcı/şirket ve SKU × Warehouse yetkisi açık güvenlik borcudur. Policy/revision Mongo kaynağı bu dilimde bağlanır; evaluation kaynağı, merkezî önek/Gateway ve okuma diliminin tarih kararı açıktır.
- [x] **Beş kalıcı yazma komutu kararı:** §3 ve §21'deki izinler, geçici MDM kapsamı, işlem-içi `c` audit ve BL-501 borcu Ali tarafından onaylandı. Bu kutu yalnız karar kaydıdır; kod/test/AC kanıtı değildir. Override, etkinleştirme, evaluation yazımı ve MRP aktarımı ayrıca kapalıdır. Gerçek secret hiçbir kaynak, fixture, log veya pack'e konmaz.
- [x] Scenario Modeling, endpoint, Gateway ve UI iki izole çekirdeğin kapsamı dışındadır; sonraki dilimde sözleşme/ekran kararı gerekir. DataTable çıkarsa Slim/Compact ve data_mode ayrıca seçilir.
- [x] Ali/Control Tower pack'i yalnız bu izole başlangıç kapsamında inceledi ve `ready-for-dev` kararını verdi. Bu karar AC kabulü değildir.

### B — Canlı kabul ve AC kapanışı kapısı

- [ ] Platform'un gerçek yetkili LegalEntity tam kümesi/dışlamaları ve pozisyon ataması iptalinden sonra erişimin kesilmesi testle kanıtlandı; MDM referans güven modeli ve SKU/Warehouse veri kapsamı kabul edildi.
- [ ] Demand v2 producer sözleşmesi merkezce onaylanıp yayımlandı; MOD-0191 dönem/revision/status/bütünlük/invalidation tüketici kuralı ve ortak testleri kabul edildi. Demand v1 fallback yok.
- [ ] Gerçek MOD-0173 INVENTORY availability ve MOD-0290 PRODUCT-MASTER üreticileri; üretim senaryosu kapsamdaysa gerçek MOD-0193 BOM üreticisi, birim/snapshot ve hata yollarıyla doğrulandı. Fixture bu maddeyi kapatmaz.
- [ ] MOD-0189'a yalnız onaylı/geçerli policy revision'ı devreden handoff, idempotency ve invalidation davranışı iki taraflı sözleşme ve gerçek entegrasyonla kanıtlandı.
- [ ] Gateway rota/izin davranışı, tenant kullanıcı ekranı, yedi dil RESX, yetkisiz yüzey, doğrudan API/data-scope ve browser smoke gerçek yol üzerinden doğrulandı.
- [ ] Seçilen servisin canlı audit pipeline'ı başarılı ve reddedilmiş yazıları kalıcı kaydetti; görev ayrılığı ve GxP/K2 audit arızasında işlemin durması ölçüldü. Mock audit veya yalnız işaret testi kabul değildir.
- [ ] İlgili servis/frontend/gateway build, architecture ve sözleşme testleri geçti; AC-S01–S11 gerçek kaynak gerektiren maddeleriyle kapandı. Ali/CT canlı kabulü ayrıca kaydetti.

### C — r2 (K1 / K2) onay kapısı

Bu grup r2 dilimlerinin (DL-2…DL-8) başlama kapısıdır; A grubundaki r1 onaylarını değiştirmez.

- [x] DCP-002 ön kontrolü yeniden koşuldu: `verify_module_id.py . --check-id MOD-0191 --name "Safety Stock Optimization"` → `OK MOD-0191: proven against Blueprint/registry.` (2026-11-23). Yeni MOD / FU kimliği açılmadı: K1 / K2 aynı plan yeteneğinin içindedir (§22 plan sütunları).
- [x] Golden Reference Slim (DEV-0000 ve gerçek kod: `Features/GoldenReferenceSlim/`, `Views/DevEnablement/GoldenReferenceSlim/`) okundu; alan sayımı 5 → `slim`; `data_mode: server` (§11).
- [x] Frontmatter zorunlu alanları dolu (service, shell, golden_reference, data_mode, screens, entity_base, form_field_count); Layout & Shell Contract'ta `_LayoutTenantShell` açıkça yazılı (§9).
- [x] Validation Rules, Failure Path, Authorization (izin tablosu + actor type), Gateway kararı ve Audited Events r2 satırları yazıldı.
- [ ] §24 açık soruları (S-1…S-10) Beste tarafından cevaplandı ve cevaplar yeni bir karar kaydına (`docs/records/decisions/2026-11/` altında, yeni numara) yazıldı; pakete işlendi.
- [ ] Bağımsız inceleme (CT-APR-02; yazandan ayrı oturum) bu sürüm için kaydedildi; açık ENGEL yok.
- [ ] Sürüme bağlı onay satırı (CT-APR-01) yazıldı; risk HIGH (izin, kiracı, şema / geçiş, gateway, entegrasyon); onaylayıcı Beste, paketi yazmamış ve PR'ı açmamış olmalı.
- [ ] DL-1 (r1 çekirdeği) için REP-001 kabul kaydı var ya da CT, r2 dilimlerinin DL-1 kabul kaydı olmadan başlayabileceğini açıkça kaydetti (orchestrator dilim kapısı).
- [ ] X-1…X-4 (§23.11) sahiplerine iletildi; DL-6 / DL-7 kabulü X-1 ve X-2'ye, DL-2 / DL-3 kabulü X-3'e, DL-3 kabulü X-4'e bağlı.
- [ ] MOD-0189 paket revizyonu (§20 "MOD-0189'a düşen maddeler") planlandı; DL-2 kabulünden önce MOD-0189 metni `Active` semantiğine hizalı.
- [ ] Mockup kararı (§24 S-10) verildi; gerekiyorsa brief DL-6 başlamadan hazır.
- [ ] Sayfa yardım metni anahtarları ve tur kararı (tur yok) yazılı (§11, UXH-001).

## 19. Implementation Notes

Kaynaklar: WP-MVP4-planning; DCP-009; supply-chain domain-config; inventory capability report §14.8/15/21; dört OpenAPI sözleşmesi; açık MOD-0188 dalındaki pack (salt okunur). Ali MOD-0191 için ayrı geçici Diten.SafetyStockService:5069'u onayladı; DCP-009 SupplyChainService/5061'i nihai servis olarak kaydeder, MOD-0188 pack'i geçici PlanningService/5068 anlatır. MOD-0191 bugün bu iki servisten birine bağlanmaz; sonraki birleşme hedefi ayrı karardır. Main senkronuyla SupplyChainService kaynakları repoya geldi; bu, MOD-0191'in servis yerleşimini veya birleşme kararını kendiliğinden değiştirmez. PlanningService'in MOD-0188 dalındaki koduna bu çalışma bağlanmaz.

Üretici kalite karşılaştırması, tasarım ilkesi düzeyindedir: [SAP IBP Inventory Optimization](https://help.sap.com/docs/SAP_INTEGRATED_BUSINESS_PLANNING/252c83bbf8184915a56d4cdd0917ef06/cdbbdf46dc8d4212b97d0255f0af93a9.html) demand/supply değişkenliği, lead time ve hizmet hedefini ayrı sürücüler olarak ele alır; [Oracle Safety Stock Planning Methods](https://docs.oracle.com/en/cloud/saas/supply-chain-and-manufacturing/25d/faspf/safety-stock-planning-methods.html) yöntem seçimi ile kullanıcı override'ını ayırır. [Oracle'ın gün kapsamı açıklaması](https://docs.oracle.com/en/cloud/saas/readiness/scm/25c/scp25c/25C-sc-planning-wn-f38227.htm) günlük ortalama × açık kapsamayı doğrular; MOD-0191'de ilk fixture dilimi için yöntem ve takvim günü seçimi Ali'nindir, Oracle'ın ürün davranışı veya varsayılanları devralınmaz. Çok kademeli optimizasyon, istatistiksel Yöntem B, hizmet seviyesi, varsayılan eşik, yuvarlama veya otomatik override kararlaştırılmış değildir.

**r2 kaynakları (okunan, 2026-11-23):** sahip kararları kaydı `docs/records/decisions/2026-11/mod-0191-owner-decisions-01.md` (K1, K2; commit `c26108068`); kapsam önerisi `execution/domains/supply-chain-execution/work-packs/WP-MOD0191-ACTIVATION-OVERRIDE-UI-SCOPE.md` (origin/main, `f38bc3784`, merge `bd2fe7bd9`; bu çalışma ağacında yok, origin/main'den okundu); MVP-4 devir notu `docs/records/audits/2026-11/mvp4-developer-handoff-01/README.md` (ana çalışma kopyasında; bu çalışma ağacında yok); MOD-0189 ve MOD-0188 paketleri; PKS-001; AUD-001 §5; UAS-001; module-pack-standard §3, §6, §16.

**r2 ölçümleri (kaynak koddan, 2026-11-23, HEAD `7b6af44dc`):**

- `ManualQuantityMongoStore.ExecuteAsync`: onay anında aynı seride örtüşen `Approved` kayıt aranıyor ve 409 dönülüyor (K1'in andığı bugünkü davranış); onaylayan hazırlayan ya da gönderen olamıyor; politika belgesinin `Version`'ı her komutta artırılıyor — aynı serideki komutları sıralayan kilit budur ve r2 etkinleştirmesi de onu kullanır.
- `ManualQuantityMongoStore.ReadEffectiveAsync`: `State == "Approved"` okuyor; bütünlük için `Version == 3` ve tam üç `safety-stock.manual-quantity-*` iz satırı arıyor; ayrıca `policy.CurrentRevisionId == quantity.PolicyRevisionId` ve revision `Approved` şartı var. `MongoPolicyMutationStore` yeni revision açınca `CurrentRevisionId`'yi yeni taslağa çeviriyor → o serinin onaylı miktarı için effective ucu 503 dönüyor (§24 S-7). r2 etkinleştirmesi sürümü 4'e, iz sayısını 4'e çıkarır; okuma bütünlük kuralı buna göre yeniden yazılır (geçiş kayıtları dahil).
- `ManualQuantityOperation` yalnız `Create`, `Submit`, `Approve` taşıyor; manuel miktar için ret yok (§24 S-4).
- `SafetyStockManifestProvider`: altı API izni, `Pages: []`.
- MOD-0189 tüketicisi `SafetyStockQuantityReader`: 404 → `NotFound` (DEGRADED), 200 dışı → `Unavailable`; `source` yalnız `Manual` / `Calculated`; `recordVersion > 0` yeterli (sabit 3 aranmıyor).
- Gateway, AGENTS.md §3, `ports.md`: 5069 ve `/api/v1/safety-stock` kaydı yok. `perm-label.js`: `activate` var, `override` yok.

**Plan hizalaması:** plan satırı bu çalışmaya verilmedi (plan dosyası depoda değil); §22'de plan sütunları `plan satırı yok` yazıldı, değer uydurulmadı.

## 20. Follow-up Items

**İzole geliştirme başlangıcı için:**

1. Ali'nin ayrı geçici Diten.SafetyStockService:5069, MOD-0188'den bağımsız main tabanı, ilk Yöntem A fixture çekirdeği ve ikinci bellek içi revision durum çekirdeği için dar `ready-for-dev` kararları kaydedildi. Ekip sahipliği yeterlidir; Ali/Control Tower `target: TBD` istisnasını yalnız bu iki izole çekirdek için onayladı, tarih uydurulmaz. Sonraki dilimlerin tarih kararı ve birleşme hedefi açık kalır. 5069'un AGENTS.md/ports.md kalıcı kaydı merkezî sahiplerin; Gateway route'u integration-agent'ın bekleyen ayrı işidir.
2. İlk dilimde fixture sürümü/kapsam/temel UoM/tarih ve gün bütünlüğü, pozitif açık kapsama günü, ham decimal sonuç ve hesap izi kararlaştırıldı. Fixture içi UoM tutarlılığı canlı MDM doğrulaması değildir; nihai stok/sipariş birimi yuvarlaması, hizmet hedefi, üst eşik ve haftalık Demand v2 dağıtımı sonraki ürün/entegrasyon kararlarıdır. İkinci dilimin bellek içi sürüm ve öz onay koruması, kalıcı politika yazma/override/gerçek onay için audit yolu, yetki, etkinlik/retention ve veri bütünlüğü kararlarını kapatmaz.

**Canlı kabul ve AC kapanışı için:**

3. Demand sahibi ve MOD-0189 tüketicisi: MOD-0191 v2'de hangi dönem/revision'ı seçecek; Published/Superseded/Invalidated geçişi, tam snapshot/checksum, olay gecikmesi ve yeniden hesaplama nasıl işleyecek?
4. Platform/MDM sahipleri: yetkili şirket tam kümesi/dışlama/iptal, referans doğrulama güven sınırı, Warehouse–LE ve SKU kapsamı.
5. Inventory/Product/BOM sahipleri: gerçek producer ve birim/snapshot doğrulaması; Scenario Modeling sahibi: bağımlılık sözleşmesi.
6. Security/audit sahibi: izole başlangıç için permission/veri kapsamı ve audit tasarımını; canlı kabul için gerçek audit iletici, görev ayrılığı ve GxP/K2 arıza kanıtını tamamlasın. UI sahibi: ekran alanları ve Golden Reference kararını verip canlı kullanıcı ekranını doğrulasın. Gerçek secret hiçbir aşamada kaynak/fixture/log içine girmez.

**r2 takip maddeleri:**

7. **MOD-0189'a düşen maddeler** (MOD-0189 paketi bu revizyonda değişmez; MOD-0189 sahibinin ayrı revizyonu, CT-APR-01/02):
   - (a) §7 Safety stock satırı ve §12 "Ali'nin haftalık safety-stock kararı" paragrafı: "yürürlükteki onaylı miktar" → "yürürlükteki `Active` miktar" (K1); `Approved` ama `Active` olmayan kayıt 404 = o hafta DEGRADED, sıfır değil.
   - (b) §18 sonundaki "Ali karari: MOD-0191'in bugunku okuma sozlesmesi onayli safety-stock miktari sunmadigindan bu etki hesapta kullanilmaz" paragrafı, §7 / §12'deki v1.1 tüketimiyle çelişiyor; r2 ile birlikte tek metne indirilmeli (hangi dilimde neyin geçerli olduğu yazılarak).
   - (c) Tüketici sözleşmesi v1.1 → v1.2 (DRAFT): yalnız eklemeli alanlar; `source` değer kümesi değişmez (bugünkü okuyucu başka değeri `Unavailable` sayar); tüketici bilinmeyen alanı yok sayar. İki taraflı test MOD-0189 tarafında (AC-S33).
   - (d) Run kanıtı her hafta için miktar kaydının kimliğini ve `recordVersion`'ını saklar; etkinleştirme ve geçiş sürümü 3 → 4 yapar, bu yüzden eski run'lar yeniden okumayla doğrulanmaz (§23.6 geçmişe dönük okuma).
   - (e) S-1 seçenek A kabul edilirse aynı aralıkta override `Active` olunca sonraki run farklı miktar okur; MOD-0189 bunu yeni girdi olarak işler, olay ya da bildirim beklemez (r2'de olay yok).
   - (f) S-7 (politika revision değişince `Active` miktarın okunması) bugün 503 → MOD-0189 "servis/yetki hatası tüm hesabı kapatır" kuralıyla tüm planı durduruyor; MOD-0189 tek serideki 503'ün tüm planı mı yoksa yalnız o seriyi mi kapatacağını S-7 cevabıyla birlikte yazmalı.
   - (g) Geri alma kuralı (S-5) seçilirse MRP'de etkisi: geri alınan kaydın haftaları DEGRADED olur; MOD-0189 metni bunu sıfır saymaz.
8. **X maddeleri** (§23.11): X-1 Gateway rotası (integration-agent), X-2 port kaydı (merkezi sahip, kullanıcı onayı), X-3 PKS-001 §4 satırı (kullanıcı onayı), X-4 rol köprüsü `override` fiili (Governance sahibi, XMC-001).
9. **FU-0191-GR:** r1'in düz komut yapısının Golden Reference klasör düzenine taşınması (G-0191-01); ayrı WP, davranış değişmez.
10. **Mockup brief** (S-10 "evet" ise): `execution/domains/supply-chain-execution/work-packs/mockups/safety-stock/BRIEF-MOD-0191-safety-stock.md` — bu pack'in yazma kapsamı dışında, CT hattında yazılır.
11. **REP-001 DL-1 kabul kaydı:** r1 çekirdeği main'de; dilim kapısı için kabul kaydı ya da CT istisnası (§18 C).

## 21. Audited Events

Bütün onaylı komutlarda kim, neyi, ne zaman, hangi Tenant/LegalEntity kapsamında değiştirdiği değişmez yerel audit'e eklenir. Audit ve iş yazısı tek Mongo transaction'ındadır; audit hata verirse iş yazısı geri alınır ve kullanıcı kontrollü hata görür. Her komutun sabotaj testi gerekir. Bu AUD-001 `c` yolu **geçici**dir; Platform merkezi denetim günlüğü değildir. BL-501 merkezi ekipçe teslim edildiğinde merkezi kayıt yerel izin yanına eklenir; yerel iz silinmez. Her komut servis audit defterinde hem "c yolu — geçici" hem "BL-501 bekliyor" olarak görünür.

| Planlanan komut niyeti | Olay | Nesne | Yol | Kaydedilecek değişim | Açık kapı |
|---|---|---|---|---|---|
| CreatePolicyDraft | safety-stock.policy-draft-created | SafetyStockPolicy | geçici `c`; BL-501 bekliyor | kapsam, aktör, zaman | aynı işlem, audit sabotajı |
| RevisePolicyDraft | safety-stock.policy-revised | SafetyStockPolicyRevision | geçici `c`; BL-501 bekliyor | önceki/yeni revision, aktör, gerekçe | aynı işlem, audit sabotajı |
| SubmitPolicy | safety-stock.policy-submitted | SafetyStockPolicyRevision | geçici `c`; BL-501 bekliyor | Draft → InReview, aktör | aynı işlem, audit sabotajı |
| ApprovePolicy | safety-stock.policy-approved | SafetyStockPolicyRevision | geçici `c`; BL-501 bekliyor | InReview → Approved, bağımsız inceleyici | aynı işlem, audit sabotajı |
| RejectPolicy | safety-stock.policy-rejected | SafetyStockPolicyRevision | geçici `c`; BL-501 bekliyor | InReview → Rejected, aktör, gerekçe | aynı işlem, audit sabotajı |
| CreateManualQuantity | safety-stock.manual-quantity-created | PolicyRevision'a bağlı manuel miktar | geçici `c`; BL-501 bekliyor | miktar, temel birim, dönem, gerekçe, hazırlayan | aynı işlem, audit sabotajı |
| SubmitManualQuantity | safety-stock.manual-quantity-submitted | PolicyRevision'a bağlı manuel miktar | geçici `c`; BL-501 bekliyor | Draft → InReview, aktör | aynı işlem, audit sabotajı |
| ApproveManualQuantity | safety-stock.manual-quantity-approved | PolicyRevision'a bağlı manuel miktar | geçici `c`; BL-501 bekliyor | InReview → Approved, bağımsız inceleyici | aynı işlem, audit sabotajı |

Parola, token, gereksiz kişisel veri veya tam kaynak payload'ı audit metadata'sına yazılmaz. Etkinleştirme, override, evaluation yazımı ve MRP aktarımı r1 dilimlerinde yoktur; r2 satırları aşağıdadır.

**r2 — yeni yazma komutları (onay bekliyor).** Yol: geçici `c` (aynı Mongo işleminde değişmez yerel iz, `PolicyAuditAppender`); DL-8 ile **ek olarak** `b` (BL-501 ortak iletici, olay aynı işleme katılır). İstisna yok: hiçbir r2 komutu İ1…İ5 sınıfına girmez (her biri bir iş kaydının durumunu ya da MRP'nin okuduğu miktarı değiştirir).

| Komut | Olay adı | Nesne | Yol | Kaydedilecek değişim | İstisna |
|---|---|---|---|---|---|
| ActivateManualQuantityCommand | safety-stock.manual-quantity-activated | ManualQuantity | c (geçici) + b (DL-8) | `Approved → Active`, aktör, `ActivationSource = Command`, miktar, birim, aralık, önceki / sonraki `Version` | — |
| MigrateApprovedQuantitiesCommand (tek seferlik, sistem) | safety-stock.manual-quantity-activated-by-migration | ManualQuantity | c (geçici) + b (DL-8; aktör türü System) | kayıt başına `Approved → Active`, `ActivationSource = MigrationK1`, geçiş zamanı | — (İ2 değil: kaydın durumunu kendisi değiştirir) |
| CreateManualQuantityOverrideCommand | safety-stock.manual-quantity-override-created | ManualQuantity (`Kind = Override`) | c (geçici) + b (DL-8) | yeni kayıt `Draft`, `SourceQuantityId`, eski / yeni miktar, temel birim, aralık, gerekçe, hazırlayan | — |
| (S-1 seçenek A ise) etkinleştirme içinde kaynağın yerine geçme | safety-stock.manual-quantity-superseded | ManualQuantity (kaynak) | c (geçici) + b (DL-8) | kaynak `Active → Superseded`, `SupersededBy`; aynı işlemde etkinleştirme satırıyla birlikte | — |
| (S-4 kabul edilirse) RejectManualQuantityCommand | safety-stock.manual-quantity-rejected | ManualQuantity | c (geçici) + b (DL-8) | `InReview → Rejected`, aktör, gerekçe | — |

Override taslağının incelemesi r1 komutlarıyla yapılır (`safety-stock.manual-quantity-submitted` / `-approved` satırları aynen geçerli; yeni komut değil). Okuma uçları (liste, tekil, geçmiş) AUD-001 §7'nin üç okuma denetimi sınıfına girmez; okuma satırı yok. Dışa aktarım kişisel veri taşımaz (§11), dışa aktarım denetimi gerekmez; kişisel veri eklenirse bu karar yeniden açılır.

**BL-501 eşlemesi (DL-8, öneri):** kategori `MasterData` (Inventory ve MVP-3 emsali; Platform `AuditCategory`'de planlama değeri yok — ayrı kategori CT kararıdır), kaynak modül `safety-stock-optimization` (manifest `ModuleCode`), işlem: oluştur / override → `Create`, revise → `Update`, gönder / onayla / reddet / yerine geçme → `LifecycleTransition`, etkinleştir / geçiş → `Activate`. Durum anahtarlarında `secret`, `token`, `password` geçmez (merkezi maskeleyici). r1'in sekiz komutu da DL-8'de aynı bağlantıyı alır. Servis audit defteri DL-8'de `b` izini ekler; `c` izi kalır, yalnız "BL-501 bekliyor" notu "BL-501 bağlı" olur; yerel iz silinmez.

## 22. Teslim dilimleri

| dilim | ad | kapsadığı bölümler | gerekli kanıt seviyesi | plan yetenek kimliği | plan MVP |
|---|---|---|---|---|---|
| DL-1 | çekirdek kayıt (r1, main'de): politika ve revision, manuel miktar Draft → InReview → Approved, okuma uçları, işlem-içi c izi | Owned Objects, Entity Fields, Validation Rules, Audited Events | E4 | plan satırı yok | plan satırı yok |
| DL-2 | etkinleştirme ve eski Approved kayıtların geçişi (K1) | Durum modeli ve geçiş tablosu, Etkinleştirme (K1), Eski Approved kayıtların geçişi (K1), Görev ayrılığı, Yürürlükteki miktar okuması ve sözleşme v1.2, Validation Rules, Failure Path to Verify, Authorization Convention, Audited Events | E4 | plan satırı yok | plan satırı yok |
| DL-3 | gerekçeli değişiklik taslağı ve incelemesi (K2) | Gerekçeli değişiklik (K2), Görev ayrılığı, Geri alma ve geçmişe dönük okuma, Validation Rules, Failure Path to Verify, Authorization Convention, Audited Events | E4 | plan satırı yok | plan satırı yok |
| DL-4 | okuma sözleşmesi v1.2 ve MOD-0189 iki taraflı testi | Yürürlükteki miktar okuması ve sözleşme v1.2, Dependencies, Test Expectations | E5 | plan satırı yok | plan satırı yok |
| DL-5 | ekran okuma uçları (liste, tekil, geçmiş, dışa aktarım) | Ekran okuma uçları, Owned Objects, Validation Rules | E4 | plan satırı yok | plan satırı yok |
| DL-6 | manuel miktar ekranı (SafetyStockQuantities) | Ekranlar, Layout & Shell Contract, Frontend File Contract, Gateway / API Routing Decision | E4 | plan satırı yok | plan satırı yok |
| DL-7 | politika ekranı (SafetyStockPolicies) | Ekranlar, Layout & Shell Contract, Frontend File Contract, Gateway / API Routing Decision | E4 | plan satırı yok | plan satırı yok |
| DL-8 | merkezi denetim bağlantısı (BL-501) | Merkezi denetim bağlantısı (BL-501), Audited Events | E5 | plan satırı yok | plan satırı yok |

Kabul ölçütleri: DL-1 → AC-S01…AC-S11 (r1); DL-2 → AC-S12…AC-S17, AC-S22, AC-S23, AC-S32; DL-3 → AC-S18…AC-S21, AC-S22, AC-S23; DL-4 → AC-S33; DL-5 → AC-S24; DL-6 → AC-S25 (miktar izi), AC-S26…AC-S30; DL-7 → AC-S25 (politika izi), AC-S26…AC-S30; DL-8 → AC-S31.
Sıra: DL-2 → DL-3 (override kaynağı `Active` olmalı) ve DL-4; DL-5 → DL-6 / DL-7; DL-6 ayrıca DL-2 ve DL-3'e, DL-6 / DL-7 kabulü X-1 ve X-2'ye bağlı. DL-8 yalnız DL-1'e dayanır ve diğer r2 dilimlerinden önce ya da sonra yapılabilir; r2 komutları DL-8'den önce gelirse DL-8 onları da bağlar. DL-1 r1'in main'deki teslimidir; r2 kodu bu dilime yazılmaz. Geri alma için ayrı komut (§24 S-5 seçenek B) seçilirse yeni dilim ve yeni onay gerekir.

## 23. Etkinleştirme, gerekçeli değişiklik ve ekran kapsamı (K1 ve K2)

Bu bölüm r2'nin normatif metnidir; onay satırı (CT-APR-01) yazılana kadar kod izni vermez. "Karar" yazan cümleler K1 / K2'den gelir; "öneri" yazanlar bu revizyonun önerisidir ve onay satırıyla, §24'e bağlı olanlar sahibin cevabıyla kesinleşir.

### 23.1 Durum modeli ve geçiş tablosu

| Önceki | Komut | Sonraki | İzin | Aktör kuralı | Kaynak |
|---|---|---|---|---|---|
| (yok) | manuel miktar oluştur (r1) | `Draft`, `Kind = Manual` | `safety-stock.policies.create` | — | r1 |
| (yok) | gerekçeli değişiklik taslağı aç | `Draft`, `Kind = Override` | `safety-stock.quantities.override` | kaynak `Active` | K2 + öneri |
| `Draft` | incelemeye gönder (r1) | `InReview` | `safety-stock.policies.submit` | — | r1, K2 |
| `InReview` | onayla (r1) | `Approved` | `safety-stock.policies.review` | hazırlayan ve gönderen değil | r1, K2 |
| `InReview` | reddet (yalnız S-4) | `Rejected` | `safety-stock.policies.review` | hazırlayan ve gönderen değil | öneri |
| `Approved` | etkinleştir | `Active` | `safety-stock.quantities.activate` | §23.5 | K1, K2 |
| `Approved` (r2 öncesi) | tek seferlik geçiş | `Active` | — (sistem) | sistem aktörü | K1 |
| `Active` | (S-1 seçenek A) override'ın etkinleştirilmesi | `Superseded` | — (aynı işlem) | — | §24 S-1 |

Başka geçiş yoktur: kayıt `Draft`'a dönmez, `Active` kayıt düzenlenmez (K2), `Superseded` ve `Rejected` son durumdur. `Approved` kayıt etkinleştirilene kadar süresiz bekler ve MRP onu okumaz (K1). Geri alma §23.6 ve §24 S-5'e bağlıdır.

### 23.2 Etkinleştirme (K1)

- **Uç:** `POST /api/v1/safety-stock/policies/{policyId}/manual-quantities/{quantityId}/activate`; gövde `PolicyRevisionId`, `SkuId`, `WarehouseId`, `ExpectedVersion`; başlık `Idempotency-Key` ve `X-Legal-Entity-Id`; izin `safety-stock.quantities.activate`. Yanıt 200 + r1 alındı biçimi (`ManualQuantityReceipt`, `State = Active`).
- **Ön koşullar (tek Mongo işleminde, sırayla):** MDM şirket doğrulaması; politika ve revision kapsam eşleşmesi (r1 kuralı); kayıt `Approved`; `ExpectedVersion` eşit; oluştur / gönder / onayla izlerinin bütünlüğü ve politika revision onay izi; temel birim güncel; görev ayrılığı (§23.5); **çakışma (K1, seçenek A — karar):** aynı Tenant × LegalEntity × SKU × Warehouse'ta aralığı `[EffectiveFrom, EffectiveUntil]` ile örtüşen `Active` kayıt varsa 409. Eski `Active` kaydın aralığı kapatılmaz, kısaltılmaz, sürümlenmez (seçenek B seçilmedi).
- **Etki:** `State = Active`, `ActivatedBy`, `ActivatedAtUtc`, `ActivationSource = Command`, `Version + 1`; politika belgesinin `Version`'ı artırılarak aynı serideki eşzamanlı komutlar sıralanır (r1 kilidi); değişmez yerel iz `safety-stock.manual-quantity-activated`; idempotency alındısı. Biri başarısızsa hiçbiri kalmaz.
- **Çakışma denetiminin yeri (öneri, §24 S-3):** r1'deki onay anı çakışma denetimi (`Approved` kayıtlara karşı) r2'de etkinleştirmeye taşınır ve yalnız `Active` kayıtlara bakar. Gerekçe: override taslağı tanımı gereği kaynağıyla aynı aralıktadır; onay anı denetimi kalırsa override hiç onaylanamaz. MRP yalnız `Active` okuduğu için onaylı ama bekleyen kayıtların örtüşmesi okumayı etkilemez.
- Otomatik etkinleştirme yoktur; zamanlayıcı ya da onayın yan etkisiyle `Active` olunmaz.
- Aralığı tamamen geçmişte kalan kaydın etkinleştirilmesi: §24 S-13.

### 23.3 Eski Approved kayıtların geçişi (K1)

- **Karar (K1):** r2'den önce onaylanmış kayıtlar geçişte `Active` sayılır; miktar hiçbir koşulda sessizce sıfıra düşmez.
- **Öneri — nasıl:** tek seferlik, sistem aktörlü geçiş komutu servis başlangıcında, okuma ve yazma uçları açılmadan çalışır. Kapsam: bütünlüğü r1 okuma kuralıyla doğrulanan (`Version = 3`, üç iz satırı, politika revision onay izi) ve onay izi geçişin başlama anından önce yazılmış her `Approved` kayıt. Her seri ayrı Mongo işleminde dönüştürülür: kayıt başına `State = Active`, `ActivatedBy` = sistem işareti, `ActivatedAtUtc` = geçiş anı, `ActivationSource = MigrationK1`, `Version = 4` ve aynı işlemde `safety-stock.manual-quantity-activated-by-migration` iz satırı.
- **Bir kez çalışır:** tamamlanınca servis kendi veritabanına geçiş işaretini (ad `K1-approved-to-active`, tamamlanma zamanı, dönüştürülen / atlanan sayılar) yazar; işaret varsa geçiş bir daha çalışmaz. Böylece r2'den sonra onaylanıp etkinleştirme bekleyen kayıtlar sonraki yeniden başlatmalarda yanlışlıkla `Active` yapılmaz.
- **Hata:** bir seri dönüştürülemezse (bozuk iz, r1 kuralına aykırı örtüşme) o seri `Approved` kalır, okuma o seride 503 döner, sağlık ucu geçişi "tamamlanmadı" gösterir ve sayılar loglanır (kişisel veri ve miktar olmadan). Geçiş bitmeden effective ucu 503 döner; 404 (MRP'de DEGRADED) ya da sıfır dönmez.
- **Görev ayrılığı:** geçiş bir kişi değil sistem aktörüdür; K2'nin "etkinleştiren ≠ onaylayan" kuralı bu tek seferlik dönüşüme uygulanmaz ve iz satırı bunu `ActivationSource = MigrationK1` ile açıkça gösterir. Bu, K1'in "Approved kayıtlar Active sayılır" kararının uygulamasıdır.

### 23.4 Gerekçeli değişiklik (K2)

- **Karar (K2):** onaylı miktar yerinde değişmez; kaynak miktar kimliği, eski / yeni miktar (temel birim) ve zorunlu gerekçeyle yeni bir taslak açılır; kaynak kayıt değişmez; yeni izin bu eylem için açılır; inceleme mevcut `safety-stock.policies.submit` / `.review` ile yapılır.
- **Öneri — uç:** `POST /api/v1/safety-stock/policies/{policyId}/manual-quantities/{sourceQuantityId}/overrides`; gövde `PolicyRevisionId`, `SkuId`, `WarehouseId`, `SourceExpectedVersion`, `NewQuantity`, `Reason`; başlık `Idempotency-Key`; izin `safety-stock.quantities.override`; yanıt 201 + yeni kaydın alındısı.
- **Öneri — nesne:** ayrı koleksiyon yok; yeni kayıt aynı manuel miktar koleksiyonunda `Kind = Override`, `SourceQuantityId`, `PreviousQuantity` (sunucu kaynaktan okur), `Quantity = NewQuantity`, kaynağın `BaseUomId`'si, kaynağın aralığı, `Reason`, `PreparedBy` = çağıran, `State = Draft`. Kaynak yalnız okunur; politika sürüm kilidi artırılır (seri sıralaması için), kaynağın alanları ve `Version`'ı değişmez.
- **Kaynak durumu (öneri):** yalnız `Active`. `Approved` ama etkinleştirilmemiş kaydın düzeltilmesi yeni normal kayıtla yapılır (override, MRP'nin okuduğu miktarı değiştirmek içindir).
- **İnceleme:** r1'in `…/submit` ve `…/approve` uçları override kaydında da çalışır; onaylayan hazırlayan ve gönderen olamaz (r1 kuralı). Onaylanan override `Approved` olur.
- **Etkinleştirme:** §23.2 ile aynı uç. Kaynak `Active` ve aralıklar aynı olduğu için K1 lafzıyla 409 döner; nasıl yerine geçeceği §24 S-1'dir. S-1 cevabı gelene kadar DL-3 yalnız taslak, gönderme, onay (ve S-4 ise ret) kısmıyla kabul edilebilir; override etkinleştirmesi AC-S20'nin S-1 kolu açık kalır.
- Override'ın da override'ı: kaynak `Active` olduğu sürece izinlidir (zincir `SourceQuantityId` ile izlenir).

### 23.5 Görev ayrılığı

- **Karar (K2):** etkinleştiren kişi kaydı onaylayan kişiden (`ReviewedBy`) farklıdır.
- **Öneri (§24 S-2):** etkinleştiren ayrıca hazırlayan (`PreparedBy`) ve gönderen (`SubmittedBy`) değildir. Sonuç: bir miktarın MRP'ye ulaşması için en az üç ayrı kişi gerekir (hazırlayan / gönderen, onaylayan, etkinleştiren). r1 zaten onaylayanın hazırlayan ve gönderen olmasını yasaklar.
- Override kaydında aynı kurallar override kaydının kendi aktörlerine uygulanır. Kaynağı etkinleştirmiş kişinin override hazırlaması yasak değildir (öneri).
- Bütün kontroller sunucudadır ve 409 döner; ekrandaki buton gizleme yalnız kolaylıktır. Kimlik karşılaştırması JWT `sub` ile yapılır; servis hesabı ya da sistem aktörü yalnız §23.3 geçişinde kullanılır.

### 23.6 Geri alma ve geçmişe dönük okuma

- **Geri alma (öneri, §24 S-5 seçenek A):** r2'de `Active` kaydı kaldıran ya da pasifleştiren komut yoktur. Yanlış `Active` miktar gerekçeli değişiklikle (§23.4) düzeltilir; değişmez iz her iki kaydı da gösterir. Gerekçe: K2 yeni izni yalnız `activate` ve `override` için açar; ayrı bir `deactivate` anahtarı bu kararla çelişir. Seçenek B (gerekçeli pasifleştirme, ayrı anahtar ve yeni dilim) ve seçenek C (sıfır miktarlı override) §24'te.
- **Geçmişe dönük okuma (öneri):** effective ucu "bugün bilinen" semantiğiyle okur: `asOf` tarihini kapsayan ve **şu an** `Active` olan kayıt döner; `Superseded` kayıt geçmiş tarihler için de dönmez. Bir run'ın o gün hangi miktarı okuduğu, tüketicinin run kanıtında sakladığı kayıt kimliği ve `recordVersion` ile izlenir (MOD-0189'a düşen madde (d)). "O tarihte bilinen" (bitemporal) okuma r2'de yoktur; gerekirse takip paketi.

### 23.7 Yürürlükteki miktar okuması ve sözleşme v1.2

- **Karar (K1):** MRP etkin miktarı yalnız `Active` kayıttan okur.
- `GET /api/v1/safety-stock/policies/manual-quantities/effective?skuId&warehouseId&asOf` (izin `safety-stock.policies.read`) yalnız `State = Active` ve aralığı `asOf`'u kapsayan tek kaydı döner. Yok → 404; birden fazla → 503 (bütünlük); bozuk iz → 503.
- **Bütünlük (öneri):** komutla etkinleşen kayıtta `Version = 4` ve oluştur, gönder, onayla, etkinleştir olmak üzere dört iz satırı (aktörler kayıttakiyle aynı); geçişle etkinleşen kayıtta aynı dört satırın sonuncusu geçiş satırıdır; override kaydında ilk satır override oluşturma satırıdır. Politika revision onay izi r1 kuralıyla aranır; `CurrentRevisionId` eşitliği §24 S-7 cevabına göre yeniden yazılır.
- **Sözleşme v1.2 (DRAFT, DL-4):** yeni dosya `services/Diten.SafetyStockService/contracts/drafts/safety-stock-read-v1.2.openapi.yaml`; v1.1'in bütün alanları aynı ad, tip ve anlamla kalır; eklemeli alanlar `state`, `kind`, `activatedAt`, `sourceQuantityId` (override değilse null). `source` değeri override için de `Manual` kalır (bugünkü tüketici başka değeri reddeder). Sözleşme dondurulmaz; MOD-0189 tüketici kabulü ve iki taraflı test DL-4'tür.

### 23.8 Ekran okuma uçları

Hepsi `safety-stock.policies.read`, JWT kiracısı + MDM'de doğrulanmış `X-Legal-Entity-Id` kapsamında; başka kiracı / şirket kaydı 404 ya da boş liste; soft delete filtresi; şirket payload'dan alınmaz (öneri, DL-5):

| Uç | Ne döner |
|---|---|
| `GET /api/v1/safety-stock/policies/manual-quantities?skuId&warehouseId&state&kind&asOf&page&pageSize&sort` | sayfa + `total`; sunucu modu |
| `GET /api/v1/safety-stock/policies/{policyId}/manual-quantities/{quantityId}` | tekil kayıt, kaynak / override bağlantıları |
| `GET /api/v1/safety-stock/policies/{policyId}/manual-quantities/{quantityId}/history` | kaydın değişmez yerel izi (kim, ne, ne zaman, önceki / sonraki durum, gerekçe) |
| `GET /api/v1/safety-stock/policies/{policyId}/history` | politika ve revision kararlarının değişmez yerel izi |
| `GET /api/v1/safety-stock/policies/manual-quantities/export?…` | aynı süzgeçle CSV; kişisel veri yok |
| `GET /api/v1/safety-stock/policies` (r1) | eklemeli `page`, `pageSize`, `total`, `skuId`, `warehouseId`; parametresiz çağrı r1 davranışını korur |

Geçmiş uçları AUD-001 §5 `c` yolu koşul 3'ün okuma ucudur (AC-S25).

### 23.9 Ekranlar

İki ekranın biçimi, dosya seti, alan sayımı, kolonlar, eylemler ve yardım anahtarları §9 ve §11'dedir. Özet: **SafetyStockQuantities** — liste + süzgeç (şirket, SKU, depo, tarih, durum, tür); oluştur ve gerekçeli değişiklik offcanvas'ı; QuickView'de ayrıntı, kaynak / override zinciri, değişmez geçmiş ve izne bağlı eylemler (gönder, onayla, reddet [S-4], etkinleştir, gerekçeli değişiklik). **SafetyStockPolicies** — liste + süzgeç (şirket, SKU, depo, revision durumu); oluştur ve yeni revision offcanvas'ı; QuickView'de revision kararları ve değişmez geçmiş, izne bağlı r1 eylemleri (gönder, onayla, reddet). Politika ekranının bu revizyonda olup olmayacağı §24 S-11'dir. Yükleme, boş, hata ve yetkisiz durumları ayrı çizilir; skeleton içeriğin biçimindedir.

### 23.10 Merkezi denetim bağlantısı (BL-501)

- **Öneri (DL-8):** SafetyStockService `Diten.BuildingBlocks.CentralAudit`'e bağlanır (yol `b`); her yazma komutu `ICentralAuditDeclaration` taşır, `CentralAuditBehavior` başarılı komutta olayı servisin giden kutusuna komutun Mongo işlemi içinde yazar (zorunlu katılım), dağıtıcı Platform `POST /api/internal/audit/append`'e iletir. Yerel `c` izi kalır.
- Eşleme ve kategori §21'de. r1 komutları da kapsanır.
- Kanıt: canlı Platform ile kaydın denetim listesinde görülmesi, başarısız komutun kayıt bırakmaması, giden kutusu sabotajında komutun geri alınması (AC-S31). Platform tarafında `Diten.SafetyStockService` kaynak adının kabul edildiği ölçülmedi; ölçüm DL-8'in ilk adımıdır, ret görülürse Platform değişikliği XMC-001 ile sahibine sorulur.
- Bağlantıyı kimin yapacağı (MVP-4 geliştiricisi mi merkezi hat mı) §24 S-12.

### 23.11 X maddeleri

| X | İş | Sahip | Bağlı olduğu dilim | Not |
|---|---|---|---|---|
| X-1 | Gateway rotası `/api/v1/safety-stock` ve `/api/v1/safety-stock/{everything}` → 5069; `GET`, `POST`, `OPTIONS`; Bearer | integration-agent | DL-6 / DL-7 kabulü | `ocelot.json` korunur; ayrıntı §15 |
| X-2 | 5069'un AGENTS.md §3 ve `.antigravity/rules/ports.md` kaydı | merkezi sahip (kullanıcı onayı) | X-1'in ön koşulu | pack_readiness R5 uyarısı bu kayıtla kapanır |
| X-3 | PKS-001 §4'e `safety-stock.*` → Diten.SafetyStockService / MOD-0191 satırı | `.antigravity` sahibi (kullanıcı onayı) | DL-2 / DL-3 kabulü | r1'in altı anahtarı ve r2'nin iki anahtarı aynı ad alanında |
| X-4 | Rol izin köprüsüne `override` fiili: RoleAssignments `_IndexL10n` satırı, `RoleAssignmentsIndex.{7 dil}.resx` `ActionVerb_Override`, `perm-label.js` aile kelimesi | Governance ekranı sahibi (XMC-001) | DL-3 kabulü | `activate` köprüde var; `role-assignments-label-ledger` testi ölçer |

## 24. Açık sorular (Beste)

| No | Soru | Seçenekler | Paket önerisi | Etkilediği dilim |
|---|---|---|---|---|
| S-1 | Onaylı override nasıl etkinleşir? Kaynak `Active` ve aralıklar aynı; K1 seçenek A lafzıyla 409 döner. | A: override etkinleşirken aynı işlemde kaynak `Superseded` olur (miktarı, aralığı değişmez; yalnız açık override bağıyla, başka hiçbir kayıt için). B: K1 lafzı — önce kaynak geri alınır (S-5), sonra override etkinleşir; aradaki haftalar DEGRADED. C: override yalnız kaynakla örtüşmeyen aralık için — kaynak değişmez olduğu için pratikte kullanılamaz. | A (MRP süreklidir, kaynak miktarı değişmez; seçilmeyen K1-B'den farkı: kendiliğinden aralık kapatma yok, yalnız açık override bağı) | DL-3 |
| S-2 | Görev ayrılığının tam kapsamı: etkinleştiren hazırlayan ve gönderen de olamaz mı? | Evet (en az üç kişi) / Hayır (yalnız K2: etkinleştiren ≠ onaylayan) | Evet | DL-2, DL-3 |
| S-3 | r1'in onay anı çakışma denetimi kaldırılıp yalnız etkinleştirmede `Active` kayıtlara bakılsın mı? | Evet / Hayır (o zaman override onaylanamaz) | Evet | DL-2, DL-3 |
| S-4 | Manuel miktara (ve override taslağına) gerekçeli ret eklensin mi? Bugün yok; hatalı taslak `InReview`'de kalır. | Evet, mevcut `safety-stock.policies.review` ile (anahtarın kapsamı manuel miktar retine genişler — PKS-001 §2) / Hayır | Evet, `review` ile (politikada ret zaten bu anahtarla) | DL-3 |
| S-5 | Geri alma kuralı | A: komut yok, düzeltme override ile. B: gerekçeli pasifleştirme (`Active → Retired`), yeni anahtar `safety-stock.quantities.deactivate` ve yeni dilim — K2'nin "yalnız iki yeni izin" sözüyle çelişir. C: sıfır miktarlı override (açık sıfır, sessiz değil) | A | DL-3 (B seçilirse yeni dilim) |
| S-6 | İzin adları | `safety-stock.quantities.activate` + `safety-stock.quantities.override` (öneri) / `safety-stock.policy.activate` + `safety-stock.override.create` (r1 §14 adayları) / `safety-stock.quantities.activate` + `safety-stock.quantity-overrides.create` (yeni fiil yok, X-4 gerekmez) | ilk seçenek | DL-2, DL-3 |
| S-7 | Politikaya yeni revision taslağı açılınca o serinin `Active` miktarı okunmaya devam etsin mi? Bugün 503 (ölçüldü) ve MRP tüm planı durduruyor. | A: `Active` miktar kendi onaylı revision'ına bağlı kalır, yeni taslak etkilemez. B: bugünkü davranış (503) korunur | A | DL-2 |
| S-8 | Golden Reference sapmaları G-0191-01 (r1 düz yapı r2'de taşınmaz) ve G-0191-02 (Update / Delete / BulkDelete yok) kabul mü? | Kabul / Önce FU-0191-GR | Kabul | DL-2…DL-7 |
| S-9 | Ekranda SKU, depo ve kullanıcı görünen adlarının kaynağı | Ürün ana verisi ve depo lookup uçları + kullanıcı adı çözümü (hangi uçlar ölçülmedi) / yalnız kimlik | Ürün / depo / kullanıcı lookup'ı, ölçümden sonra pakete yazılır | DL-5, DL-6, DL-7 |
| S-10 | Mockup brief ve turu gerekli mi? | Evet (DL-6 öncesi brief) / Hayır (Golden Reference desenleri yeter) | Evet (yeni ekranlar için alışılmış akış) | DL-6, DL-7 |
| S-11 | Politika ekranı (DL-7) bu revizyonda mı? K1 / K2'nin doğrudan gereği değil, ancak politika izinin `c` yolu koşul 3'ü için gerekiyor. | Bu revizyonda / ayrı revizyon | Bu revizyonda, ayrı dilim | DL-7 |
| S-12 | BL-501 bağlantısını kim yapar; kategori `MasterData` mı? | MVP-4 geliştiricisi / merkezi hat; `MasterData` / yeni Platform kategorisi (CT) | MVP-4 geliştiricisi, `MasterData` | DL-8 |
| S-13 | Aralığı tamamen geçmişte kalan `Approved` kaydın etkinleştirilmesine izin var mı? "Bugün bilinen" okuma nedeniyle geçmiş haftaların sonucu değişir. | İzin ver / Bitişi bugünden (UTC) önceyse 409 | 409 (şirket saat dilimi BL-628 gelince yeniden bakılır) | DL-2 |
| S-14 | Künyedeki `status` | `ready-for-dev` kalır (r1 kapsamı; r2 `approval_status: pending`, emsal MOD-0178 r20) / `draft`'a çekilir (r1 kapsamı da durur) | `ready-for-dev` kalır | tümü |

## 25. Değişiklik günlüğü

- **r2 (2026-11-23) — K1 / K2 revizyonu, taslak.** Yazar: module-pack-author ajanı (Claude, CT oturumu); onaylayıcı: Beste (yazar ≠ onaylayıcı). Kaynak: sahip kararları K1 / K2 (Beste, 2026-11-19, commit `c26108068`), WP-MOD0191-ACTIVATION-OVERRIDE-UI-SCOPE (origin/main `f38bc3784`). Eklenenler: künyeye `revision`, `approval_status: pending`, `status_note`, `approver`, `golden_reference: slim`, `data_mode: server`, `screens`, `form_field_count: 5`; sahip alanı MVP-4 devrine göre güncellendi. Bölümler: başta r2 notu; §3 r2 satırları ve r1 manuel miktar paragrafına r2 notu; §4 r2 alan tablosu; §5 r2 dilim yolları; §6 r2 korunan yollar; §7 beş r2 bağımlılık satırı; §9 iki ekranın layout sözleşmesi; §10 ölçülen taban, Golden Reference düzeni, G-0191-01 / G-0191-02; §11 alan sayımı ve Slim dosya seti; §12 r2 doğrulama tablosu; §13 r2 hata yolları; §14 r2 izin tablosu ve Tier-3 `override` kaydı; §15 Gateway kararı (gerekli, X-1 / X-2); §16 AC-S12…AC-S33; §17 dilim başına test ve sabotaj; §18 C grubu; §19 r2 kaynakları ve ölçümleri; §20 MOD-0189'a düşen maddeler ve X / FU maddeleri; §21 r2 komutları ve BL-501 eşlemesi; yeni §22 Teslim dilimleri, §23 normatif r2 bölümü, §24 Açık sorular (S-1…S-14), §25 bu günlük. r1 davranışı, AC-S01…AC-S11 ve §18 A / B onay kutuları değişmedi; r1 metnindeki değişiklikler yalnız r2 göstergeleridir (§3 dört tablo satırının sonuna r2 notu; bunlardan ikisinde r1'in "override / etkinleştirme açılmaz" ifadesi r2 onay bekleyen kapsama gösterge ile değiştirildi, §11 r1 paragrafına "r1 taslağı" etiketi, §12 manuel değişiklik satırında SoD için §23.5 göstergesi, §21 son cümlede "bu dilimde" → "r1 dilimlerinde").
- **r1 (2026-10-20, commit `189128a67`, sha256 `5337c4ac…`)** — Ali / CT onaylı izole dilimler: Yöntem A fixture çekirdeği, bellek içi revision çekirdeği, dört okuma ucu, beş kalıcı politika komutu, gerekçeli manuel miktar ve v1.1 effective okuma (§18 A). Revizyon etiketi r2 ile geriye dönük verildi.
