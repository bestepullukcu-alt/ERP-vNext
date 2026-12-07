# Mobil notu — Eczane ön siparişi (MOD-0168, W6): uçlar, alanlar, durumlar, imza, kural iletileri, hatalar (2026-12-07)

> **Kimden:** CRM (CT). **Kime:** mobil ekip (Android ve iOS).
>
> **Ölçülen kod:** `origin/main` = `84b0713e42f17c29b3bf74f2d26518c8999f7da7` (2026-12-07). Her iddianın yanında `KISALTMA:satır` kanıtı var (kısaltmalar §0).
>
> **Kapsam:** MOD-0168 §22 "Mobil not yeri (W8)" iskeletini doldurur (`PACK:871-881`). 2026-10-23 karşılaştırma isteminin §6 bölümünün (`PAR:268-340`) yerine geçer; düzeltilen maddeler §17'de.
>
> **Kural:** alan ya da kod uydurulmadı. Koddan çıkmayan her şey **AÇIK** diye işaretli (§18).

## Kararlar (sahip, 2026-12-07) — AÇIK noktalara

| AÇIK | Karar | Ne zaman |
|---|---|---|
| AÇIK-1 Oluşturmada tekrar anahtarı | Oluşturma ve kopyalamaya tekrar anahtarı (`Idempotency-Key`) eklenecek; aynı anahtarla gelen ikinci istek ilk sonucu döner | Faz C paketi. O zamana kadar körlemesine tekrar etmeyin |
| AÇIK-3 İmza için Platform anahtarı | `platform.document-repository.visit-evidence.write` temsilci rolüne eklenecek | `ROL-VE-TEST-KULLANICISI.md` |
| AÇIK-4 403 / 503 | Bu nottaki ayrım geçerli: 403 "yetki eksik", 503 "tekrar deneyin" | Şimdi |
| AÇIK-5 Bekleyen siparişi geri çekme | Temsilci, onay verilmeden siparişini geri çekebilecek (taslağa dönüş) | Faz C paketi |
| AÇIK-6 "Bugün" UTC | Kiracı saat dilimi işiyle (A05-4) çözülecek | Faz G |
| AÇIK-12 Seçici uçları | Temsilciye göre süzülmüş seçici ucu yazılacak (A05-2.3); eczane geçmişi temsilcinin kendi ve ekibinin siparişlerinde açılacak | Faz C paketi |
| Diğerleri (2, 7, 8, 9, 10, 11) | Bilgi amaçlı; bu nottaki "mobil ne yapmalı" yönergesi geçerli | — |

## 0. Kısaltmalar (hepsi `origin/main` üzerinde)

| Kısaltma | Dosya |
|---|---|
| CTRL | `services/Diten.CrmService/src/Diten.CrmService.Api/Controllers/Commercial/PreOrderControllers.cs` |
| PERM | `services/Diten.CrmService/src/Diten.CrmService.Application/Features/Commercial/PreOrders/PreOrderPermissions.cs` |
| ERR | `…/Features/Commercial/PreOrders/PreOrderReasonCodes.cs` (hata kodları, sınırlar, zarf sırası) |
| SM | `…/Features/Commercial/PreOrders/PreOrderStateMachine.cs` |
| MOD | `…/Features/Commercial/PreOrders/PreOrderModels.cs` (girdi + DTO) |
| VAL | `…/Features/Commercial/PreOrders/Validators/PreOrderValidators.cs` |
| CMD | `…/Features/Commercial/PreOrders/Handlers/CommandHandlers/PreOrderCommandHandlers.cs` |
| QRY | `…/Features/Commercial/PreOrders/Handlers/QueryHandlers/PreOrderQueryHandlers.cs` |
| CTX | `…/Features/Commercial/PreOrders/PreOrderContext.cs` |
| APR | `…/Features/Commercial/PreOrders/PreOrderApprovalService.cs` |
| TX / TXR | `…/PreOrders/PreOrderTransmissionService.cs` / `…/PreOrders/PreOrderTransmissionRetry.cs` |
| NTF / DOC / PORT | `…/PreOrders/PreOrderNotifications.cs` / `…/PreOrders/PreOrderDocuments.cs` / `…/PreOrders/PreOrderPorts.cs` |
| ENT / SET | `services/Diten.CrmService/src/Diten.CrmService.Domain/Entities/Commercial/PreOrder.cs` / `…/PreOrderSettings.cs` |
| REPO / PREPO | `services/Diten.CrmService/src/Diten.CrmService.Persistence/Repositories/Commercial/PreOrderRepositories.cs` / `…/PricingRepositories.cs` |
| PRC / EVAL / MATH / PCON | `…/Features/Commercial/Pricing/PricingReasonCodes.cs` / `…/Pricing/Evaluation/PricingEvaluator.cs` / `…/Pricing/Evaluation/PricingMath.cs` / `…/Pricing/Contracts/PricingContracts.cs` |
| ENV / BASE / HP | `…/Application/Common/Models/Response.cs` / `…/Api/Controllers/CustomBaseController.cs` / `…/Infrastructure/Authorization/HasPermissionAttribute.cs` |
| GWC / STORE | `…/Infrastructure/Workflow/GatewayClaimWorkflowClient.cs` / `…/Infrastructure/Artifacts/HttpVisitEvidenceStore.cs` |
| VEXR | `…/Features/VisitExecution/VisitExecutionRules.cs` |
| PWF | `services/Diten.Platform/src/Diten.Platform.API/Controllers/WorkflowDefinitionsController.cs` |
| PCS / PDR | `services/Diten.Platform/src/Diten.Platform.Application/Contracts/DocumentRepository/ContentStorageOptions.cs` / `…/Features/DocumentRepository/DocumentRepositoryModels.cs` |
| MTX | `scripts/rbac/w6_cfg_role_matrix.json` |
| WEB | `frontend/Diten.Web/Controllers/Commercial/PreOrdersController.cs` |
| RESX | `frontend/Diten.Web/Resources/Views/Commercial/CommercialRules.tr.resx` (diğer 6 dil aynı adla) |
| OCE | `gateway/Diten.ApiGateway/ocelot.json` |
| PACK / PAR | `execution/domains/commercial-suite/module-packs/MOD-0168-order-capture.md` / `execution/domains/commercial-suite/work-packs/mobile/2026-10-23-parity-check/MOBILE-PARITY-CHECK-2026-10-23.md` |

## 1. Akış (mobil temsilci)

1. **Bağlam:** `GET context`. Satan şirket, ülke, para birimi, fiyat modu, geçerli fiyat listesi ve "onay kime gider" önizlemesi gelir (`QRY:111-133`).
2. **Taslak oluştur:** `POST api/commercial/pre-orders`. **Numara bu ilk kayıtta sunucuda verilir** (`CMD:225`). Satır, depo, not, teslim tarihi sonradan `PUT {id}` ile değişir.
3. **Canlı fiyat / kural:** her satır değişiminde `POST preview` (kaydetmez). Birim fiyat, KDV, bedava kutu, birleşik indirim ve kural bulguları buradan gelir (`QRY:135-187`). **İstemci fiyat, KDV ya da indirim hesaplamaz** (`CTX:192-195`).
4. **Eczacı imzası:** `POST {id}/signature`, JSON + base64 (§7).
5. **Gönder:** `POST {id}/submit`. Sonuç ya "onay bekliyor", ya "kendiliğinden onaylandı ve depoya iletildi" (§9).
6. **Onay mobilde YOK.** Yönetici Görev Merkezi'nden ya da e-postadaki bağlantıdan karar verir (`PACK:871-881`; karar ucu `decision` için `approve` anahtarı gerekir, `CTRL:86-89`; temsilciye verilmez, §3).
7. **Sonrası:** liste ve ayrıntıyı okuyun. Onaylanmış, iletilmiş ya da iletimi başarısız siparişi iptal edebilirsiniz. Reddedilen ya da iptal edilen sipariş kopyalanır (§6).

## 2. Uç noktalar (`api/commercial/pre-orders`, Gateway üzerinden)

Gateway rotası: `/api/commercial/pre-orders` (GET, POST) ve `/api/commercial/pre-orders/{everything}` (GET, PUT, POST); CRM'e (5061) gider (`OCE:3815-3846`). Web (5001) gibi mobil de Gateway'e (5000) gider.

| Yöntem / yol | Gövde / sorgu | İzin (`[HasPermission]`) | Mobil temsilci kullanır mı | Kanıt |
|---|---|---|---|---|
| `GET /` | `status` (virgüllü liste), `from`, `to` (`yyyy-MM-dd`), `repUserId`, `pharmacyAccountId`, `depotAccountId`, `skuId`, `legalEntityId`, `countryCode`, `awaitingMe`, `search`, `page` (varsayılan 1), `pageSize` (varsayılan 25, en çok 100) | `commercial.pre-orders.read` | **evet** (kendi listesi) | `CTRL:23-30`, `QRY:50-51`, `ERR:56` |
| `GET /{id}` | — | `.read` | **evet** | `CTRL:60-63`, `QRY:94-109` |
| `GET /context` | — | `.create` | **evet** | `CTRL:37-40` |
| `POST /preview` | `{ pharmacyAccountId, lines[] }` | `.create` | **evet** | `CTRL:42-45` |
| `GET /export` | listenin süzgeçleri (sayfa yok; en çok 5000 satır) → `.xlsx` | `.export` | hayır | `CTRL:47-58`, `ERR:57` |
| `POST /` | `PreOrderInput` (§5.1) → **201** | `.create` | **evet** | `CTRL:32-35`, `CMD:229` |
| `PUT /{id}` | `PreOrderInput` (tam değiştirme, §5.1) | `.create` | **evet** | `CTRL:65-68` |
| `POST /{id}/discard` | `{ expectedVersion? }` (gövde isteğe bağlı) | `.create` | **evet** (taslağı sil) | `CTRL:70-73` |
| `POST /{id}/signature` | `{ signerName, imageBase64, mediaType, expectedVersion? }`; istek gövdesi en çok 15 MB | `.create` | **evet** | `CTRL:75-79` |
| `POST /{id}/submit` | `{ expectedVersion? }` (gövde isteğe bağlı) | `.submit` | **evet** | `CTRL:81-84` |
| `POST /{id}/decision` | `{ decision, reason, linkToken?, expectedVersion? }` | `.approve` | **hayır** (onay mobilde yok) | `CTRL:86-89`, `MOD:26` |
| `POST /{id}/cancel` | `{ reason, expectedVersion? }` | `.cancel` | **evet** | `CTRL:91-94`, `MOD:28` |
| `POST /{id}/copy` | — (gövde yok) → **201** | `.create` | **evet** | `CTRL:96-99`, `CMD:696` |
| `POST /{id}/retry-transmission` | `{ expectedVersion? }` | `.retry-transmission` | hayır (satış operasyonu) | `CTRL:101-104` |
| `POST /{id}/depot-response` | `{ status, partialLines[], note, expectedVersion? }` | `.record-depot-response` | hayır (satış operasyonu) | `CTRL:106-109`, `MOD:32-33` |
| `GET /{id}/document?copy=depot\|pharmacy` | `copy` yoksa `depot` → `application/pdf` | `.read` | isteğe bağlı (eczane kopyası) | `CTRL:113-121`, `DOC:292-296` |
| `GET /{id}/pharmacy-history` | — | `.read` + **yalnız siparişin onaycısı ya da `read-all`**; temsilciye **404** | hayır | `CTRL:124-127`, `QRY:196-200` |

Mobilin dokunmadığı iki komşu uç: `api/commercial/pre-order-settings` (`commercial.pre-order-settings.read|update`) ve `api/commercial/pre-order-approval-links/{token}` (`.approve`) (`CTRL:130-161`).

## 3. İzinler ve temsilci rolü

**Anahtarlar** (PKS-001 biçimi): `commercial.pre-orders.read`, `.read-all`, `.create`, `.submit`, `.approve`, `.cancel`, `.record-depot-response`, `.retry-transmission`, `.export`; ayarlar `commercial.pre-order-settings.read|update` (`PERM:7-17`).

**Temsilci rolü (`CrmUser`) bugün şunları alıyor** (`MTX:18-33`):

| Anahtar | Neden |
|---|---|
| `commercial.pre-orders.read` | liste, ayrıntı, PDF |
| `commercial.pre-orders.create` | bağlam, önizleme, taslak oluştur / düzenle / sil, imza, kopyala |
| `commercial.pre-orders.submit` | gönder |
| `commercial.pre-orders.cancel` | onaylı / iletilmiş / iletimi başarısız siparişi iptal |
| `platform.workflow.instances.start` | **Gönder** onay turunu Platform'da (MOD-0023) **temsilcinin kendi token'ıyla** başlatır: CRM, `POST /api/v1/workflow/instances` çağırır; Platform bu ucu `instances.start` ile korur (`APR:77-83`, `GWC:12-16`, `GWC:80`, `PWF:87-88`). Anahtar yoksa Platform 403 döner, CRM **403 `pre_order_workflow_unavailable`** verir (`GWC:94-96`, `APR:90-91`). |
| `platform.workflow.instances.view` | Ayrıntı okunurken (`GET /{id}`) bekleyen siparişin onay sonucu Platform'dan uzlaştırılır: `instances/by-objects` ve `tasks` (`QRY:107`, `APR:333`, `APR:344`); ikisi de `instances.view` ister (`PWF:121-122`, `PWF:134-135`). Uzlaştırma hata yutar; anahtar yoksa okuma bozulmaz, yalnız durum geç güncellenir (`APR:352-356`). |
| `crm.account.read`, `crm.contact.read`, `crm.account-contact.read`, `crm.visit-plan.read`, `mdm.product-master.read` | seçim listeleri ve mobil CRM okumaları (§15) |

Gerekçe Web'de de yazılı: "CRM onay turunu çağıranın token'ıyla başlatır" (`MTX:11-16`; SoD için servis token'ı kullanılmaz, `GWC:12-16`).

**İmza için ek Platform anahtarı:** imza görseli MOD-0262 belge deposuna, `CrmVisitEvidence` kapsamına, **temsilcinin token'ıyla** yazılır (`CMD:349-353`, `STORE:13-17`, `STORE:24`, `STORE:42-73`). Bu kapsama yazmak `platform.document-repository.visit-evidence.write` ister (`PDR:29`). W6 rol matrisinde bu anahtar yok (`MTX:18-33`); W3'ten gelen ziyaret kanıtı yetkisi gerekiyor. → **AÇIK-3**.

**Temsilciye VERİLMEZ:** `.approve`, `.read-all`, `.record-depot-response`, `.retry-transmission`, `.export`, `commercial.pre-order-settings.*` (`MTX:35-79`; paket rol önerisi `PACK:612-613`).

**Yetkisiz çağrı:** `[HasPermission]` bir ASP.NET yetki politikasıdır (`HP:6-12`). Anahtar yoksa **403 döner ve gövde boştur** (`errors` yok).

## 4. Görünürlük (kim neyi görür)

| Kim | Ne görür | Kanıt |
|---|---|---|
| `read-all` sahibi | kiracının tüm siparişleri | `CTX:42-44`, `CTX:110` |
| Diğerleri (temsilci dahil) | **kendi** siparişleri (`rep.userId == çağıran`) + çözülen onaycısı olduğu siparişler + **ekip** siparişleri | `CTX:42-44` |

- **Ekip** = çağıranın bugünkü bölge (territory) düğümleri ve alt düğümlerinde aktif birincil ataması olan temsilciler. Bu, ziyaret kanıtı / W5 kuralıdır (`CTX:12-36`). Paketteki "Reports-to altı" yerine kodda bölge alt ağacı var.
- Kapsam dışı ya da başka kiracının kaydı **404 `pre_order_not_found`** döner (varlık sızdırmaz) (`CTX:116-121`, `ERR:76`).
- Listede `repUserId` kapsam dışındaysa liste boş döner, hata vermez (`QRY:80`).
- **Yazma yetkisi görünürlükten dardır:** düzenleme, silme, imza ve gönderim yalnız siparişi açan temsilcinin yetkisidir. Başkasının siparişi → **403 `pre_order_not_owner`** (`CMD:858-861`). İptal için sahip ya da yönetici gerekir (`CMD:615-618`).

## 5. Alanlar ve doğrulama

### 5.1 Taslak gövdesi `PreOrderInput` (`POST /`, `PUT /{id}`) — `MOD:9-16`

| Alan | Tür | Zorunlu | Kural | Hata | Kanıt |
|---|---|---|---|---|---|
| `pharmacyAccountId` | Guid | **evet** (PUT'ta da) | kiracının, silinmemiş, `accountType = pharmacy` kurumu | 400 `pre_order_pharmacy_invalid` | `VAL:18-21`, `CMD:240`, `CMD:35-41`, `PORT:104-111` |
| `depotAccountId` | Guid? | taslakta hayır, gönderimde evet | `accountType` = `distributor` \| `wholesaler`; `Guid.Empty` geçersiz | 400 `pre_order_depot_invalid` | `VAL:23-26`, `CMD:66-72`, `PORT:107` |
| `requestedDeliveryDate` | `yyyy-MM-dd`? | hayır | bugün ya da sonrası. **"Bugün" UTC günüdür** | 400 `pre_order_delivery_date_invalid` | `VAL:28-31`, `CTX:94-95` |
| `note` | string? | hayır | ≤ 1000 karakter | 400 `pre_order_note_too_long` | `VAL:33-36`, `ERR:52` |
| `visitId` | Guid? | hayır | ziyaret bağı. **Sunucu varlığını ve sahipliğini denetlemez** (→ AÇIK-11) | — | `CMD:316` |
| `lines` | dizi? | taslakta boş olabilir; gönderimde 1–50 | ≤ 50 satır; aynı SKU iki satırda olamaz | 400 `pre_order_lines_invalid` | `VAL:41-59`, `CMD:387-390`, `ERR:51` |
| `lines[].skuId` | Guid | evet | MDM'de **Active** SKU. Retired ise `pre_order_sku_retired`; yok ya da aktif değilse `pre_order_sku_not_found` (400); MDM'e ulaşılamazsa 503 | 400 / 503 | `VAL:51-54`, `CMD:84-114` |
| `lines[].quantity` | int | evet | ≥ 1 | 400 `pre_order_lines_invalid` | `VAL:61-64` |
| `lines[].mf` | `{ buy, free }`? | hayır | "10+2" = `{buy:10, free:2}`; ikisi de ≥ 1 | 400 `pre_order_mf_invalid` | `VAL:66-69`, `MOD:9` |
| `lines[].discountPct` | decimal? | hayır | 0 ≤ x < 100, en çok 1 ondalık. **Adetli modda (fiyat listesi yokken) hiç gönderilmez** | 400 `pre_order_discount_invalid` · 400 `pre_order_discount_not_allowed` | `VAL:71-74`, `CMD:301-304` |
| `expectedVersion` | int? | hayır (önerilir) | okunan `version`; farklıysa 409 | 409 `pre_order_stale_version` | `MOD:16`, `CMD:870-873` |

**Sunucunun yazdığı, istemcinin gönderemediği alanlar:** satan şirket, ülke, para birimleri, fiyat modu (`MOD:13`). Bunlar temsilcinin bugünkü birincil koltuğundan ve MDM'den gelir (`CTX:144-176`, `CMD:213-224`).

**`PUT` tam değiştirmedir.** Gönderilmeyen alan silinir:
- `lines` yoksa satırlar boşalır (`CMD:300`, `CMD:317`);
- `depotAccountId` yoksa depo kalkar (`CMD:286-313`).

Her `PUT`'ta taslağın bütün halini gönderin.

**İmza otomatik silinir:** satırlar (SKU, adet, MF, iskonto) ya da eczane değişirse kayıtlı imza silinir ve olay kaydına `signature-cleared` düşer (`CMD:261-267`, `CMD:137-140`). Depo, not ya da tarih değişikliği imzayı silmez.

### 5.2 Önizleme `POST /preview` — `MOD:18`, `QRY:135-187`

- Gövde: `{ pharmacyAccountId, lines[] }`. Satır kuralları taslaktakiyle aynıdır (`QRY:143`).
- **`pharmacyAccountId` bugün kullanılmıyor:** ne denetleniyor ne değerlendirmeye giriyor; eczane segmenti ilk sürümde kapalı (`QRY:142-163`, `CTX:216`). → AÇIK-2
- Yanıt `PreOrderPreviewDto` (`MOD:79-81`):

| Alan | Anlam |
|---|---|
| `mode` | `priced` \| `quantity` |
| `currency` | fiyat listesinin para birimi |
| `priceList` | `{ id, version, name, kind, currency, validFrom }` (`PCON:40`) |
| `tier` | fiyat kademesi |
| `outcome` | `ok` \| `soft` \| `hard` |
| `lines[]` | `{ lineNo, skuId, outcome, unitPrice, vatRate, netAmount, vatAmount, freeQuantity, mfRatioPct, combinedDiscountPct, findings[], ruleKey, ruleVersion }` (`MOD:75-77`) |
| `totals` | `{ net, vat, gross, effectiveDiscountPct, listSubtotal, discountAmount }` (`PCON:72`) |
| `fx` | yerel karşılık; yalnız liste para birimi yerel olandan farklıysa ve kur varsa (`CTX:266-282`) |
| `approvalRequired`, `approvalReasons[]` | `tenant-setting` \| `soft-exceeded` (`QRY:169-178`, `ENT:354-358`) |
| `ruleSetFingerprint` | kullanılan kural kümesinin izi |

- **Taslak satırlarında değerlendirme yoktur.** `PUT` / `POST` satıra fiyat ya da bulgu yazmaz; bunlar yalnız gönderimde yazılır (`CMD:452-463`, `CTX:221-252`). Taslak ayrıntısında `outcome:"ok"` ve boş `findings` görürsünüz (`ENT:120-121`). Ekranda gösterilecek fiyat ve kural için **her zaman `preview`** çağırın.

### 5.3 Bağlam `GET /context` — `MOD:65-71`, `QRY:111-133`

`{ legalEntityId, legalEntityCode, legalEntityName, companyPrefix, countryCode, localCurrencyCode, priceMode (priced|quantity), currency, priceList, tier, approvalMode (always|auto-within-limits), approver{ available, resolution, positionCode, positionName, managers[{ userId, displayName, positionId, positionCode }] } }` (`PORT:37-41`).

- Temsilcinin birincil koltuğu yoksa → **422 `pre_order_no_seat`**.
- Platform ya da MDM'e ulaşılamazsa → **503 `pre_order_context_unavailable`** (`CTX:146-171`).

Aynı kontrol taslak oluştururken de çalışır.

### 5.4 Yanıt `PreOrderDto` (ayrıntı, oluştur, her komutun yanıtı) — `MOD:48-55`

| Alan | Not | Kanıt |
|---|---|---|
| `id`, `code` | `code` = `{ÖNEK}-ORD-000123` | `ENT:12-13`, `CMD:225` |
| `status` | §6 | `ENT:305-317` |
| `fulfilment` | bugün yalnız `depot` | `ENT:325-328` |
| `priceMode`, `currency`, `countryCode`, `localCurrencyCode` | sunucunun | `ENT:18-26` |
| `seller` | `{ legalEntityId, prefix, code, name, address, taxNumber }` | `ENT:58-70` |
| `pharmacy`, `depot` | `{ accountId, name, accountCode, accountType, cityRef, cityName, address, gln, pharmacyCode, taxNumber, email, segmentCode }`. `gln`, `pharmacyCode`, `taxNumber` bugün null (MOD-0149 taşımıyor) | `ENT:73-94`, `CMD:74-80` |
| `rep` | `{ userId, displayName, positionId, positionCode }` | `ENT:96-102` |
| `visitId`, `requestedDeliveryDate`, `note` | | |
| `lines[]` | `{ lineNo, skuId, skuLevel, sku{ code, name, form, packQuantity, packUomCode, gtin }, quantity, mf{buy,free}, freeQuantity, discountPct, unitPrice, vatRate, netAmount, vatAmount, mfRatioPct, combinedDiscountPct, outcome, findings[{code, severity, params}], ruleRef{ruleKey, ruleVersion} }` | `ENT:104-156` |
| `totals` | `{ net, vat, gross, effectiveDiscountPct, listSubtotal, discountAmount }` (gönderimden sonra) | `ENT:158-171` |
| `fx`, `price`, `evaluation` | gönderimde sabitlenir (D12) | `ENT:173-200`, `CMD:452-463` |
| `approvalRequirement` | `{ required, reasons[], approverPositionId, approverPositionCode, approverPositionName, approverUserIds[], approverNames{}, fallbackLevel }` | `ENT:202-221` |
| `signature` | `{ binaryRef, signerName, signedAt, capturedByUserId }`; görsel yanıtta yok | `ENT:223-231` |
| `approval` | `{ workflowInstanceId, submissionNo, decision, decidedByUserId, decidedAt, reason, auto, channel (work-center\|email-link\|auto) }` | `ENT:233-245` |
| `transmission` | `{ attempts[{ at, dispatchIds[], status (sent\|failed), reasonCode, byUserId }], lastStatus, transmittedAt, depotDocumentRef, pharmacyCopyRef, nextAttemptAtTicks }` | `ENT:247-268`, `ENT:368-372` |
| `cancellation` | `{ byUserId, at, reason, notifiedDepot, notifiedPharmacy }` | `ENT:270-277` |
| `depotResponse` | `{ status (delivered\|partial), partialLines[{lineNo, deliveredQuantity}], note, byUserId, at }` | `ENT:279-292` |
| `copiedFromPreOrderId`, `submissionNo` | | `ENT:45-48` |
| `events[]` | `{ at, type, byUserId, payload{} }`; yalnız eklenir. Türler: `created`, `updated`, `discarded`, `signature-captured`, `signature-cleared`, `submitted`, `auto-approved`, `approval-requested`, `approver-unresolved`, `approved`, `rejected`, `changes-requested`, `transmission-attempted`, `transmitted`, `transmission-failed`, `cancelled`, `depot-response-recorded`, `copied-from` | `ENT:294-302`, `ENT:375-395` |
| `createdBy`, `createdAt`, `updatedAt`, `version` | | `MOD:54-55` |
| `can` | `{ edit, submit, decide, cancel, copy, recordDepotResponse, retryTransmission }`: **düğmeler buradan açılır**; sunucu yine denetler | `MOD:46`, `CTX:130-139` |

### 5.5 Liste satırı `PreOrderRowDto` — `MOD:57-63`

`{ id, code, createdAt, status, pharmacyAccountId, pharmacyName, pharmacyCityRef, depotAccountId, depotName, repUserId, repName, lineCount, priceMode, currency, gross, localCurrencyCode, localGross, effectiveDiscountPct, outcome, depotResponseStatus, awaitingMe, sellerCode, countryCode }`

- Sayfa zarfı: `{ items, total, page, pageSize }`.
- Sıra: `createdAt` azalan (`REPO:131`).
- `search` sipariş no, eczane adı ve depo adında arar; büyük / küçük harf duyarsız (`REPO:124-128`).

## 6. Durum makinesi — kim, hangi durumda, ne yapar

Durumlar: `draft`, `pending_approval`, `approved`, `transmitted`, `transmission_failed`, `rejected`, `cancelled` (`ENT:305-317`). Geçişlerin tek kaynağı `SM:28-43`.

| Durumdayken | Eylem (uç) | Sonuç | Kim | İzin | Kanıt |
|---|---|---|---|---|---|
| (yok) | oluştur `POST /` | `draft` + numara | temsilci | `.create` | `CMD:183-230` |
| `draft` | düzenle `PUT`, imza | `draft` | yalnız sahibi | `.create` | `SM:46`, `CMD:844-876` |
| `draft` | sil `discard` | `cancelled` (numara boşa düşer) | yalnız sahibi | `.create` | `SM:30`, `CMD:323-334` |
| `draft` | gönder `submit`, onay gerekir | `pending_approval` | yalnız sahibi | `.submit` | `SM:32`, `CMD:498-518` |
| `draft` | gönder, onay gerekmez (`auto-within-limits` + yumuşak bulgu yok) | `approved` → hemen iletim → `transmitted` / `transmission_failed` | yalnız sahibi | `.submit` | `SM:31`, `CMD:480-496` |
| `pending_approval` | onayla / reddet / değişiklik iste (`decision`) | `approved` / `rejected` / `draft` (imza silinir) | **yalnız çözülen onaycı, sahibi değil** | `.approve` | `SM:33-35`, `CMD:553-561`, `APR:181-217` |
| `pending_approval` | düzenle / gönder | **409 `pre_order_not_editable`** | — | — | `CMD:865-866` |
| `pending_approval` | iptal | **409 `pre_order_invalid_transition`**: bekleyen sipariş geri çekilemez (→ AÇIK-5) | — | — | `SM:40-42`, `CMD:620-623` |
| `approved` | sistem iletimi | `transmitted` \| `transmission_failed` | sistem | — | `SM:36-37`, `TX:27-86` |
| `transmission_failed` | yeniden dene (zamanlayıcı ya da `retry-transmission`) | `transmitted` \| `transmission_failed` | sistem / satış op. | `.retry-transmission` | `SM:38-39`, `CMD:699-725` |
| `approved`, `transmitted`, `transmission_failed` | iptal `cancel` (gerekçe zorunlu) | `cancelled` | sahibi **ya da** yöneticisi (onaycısı ya da bölge ekip lideri) | `.cancel` | `SM:40-42`, `CTX:49-51`, `CMD:597-648` |
| `transmitted` | depo cevabı | durum aynı, `depotResponse` dolar | satış op. | `.record-depot-response` | `SM:55`, `CMD:727-764` |
| `rejected`, `cancelled` | kopyala `copy` | **yeni** `draft` (yeni numara; satır, eczane, depo, not kopyalanır; fiyat, imza ve onay kopyalanmaz) | görebilen her `.create` sahibi; yeni taslak çağıranın olur | `.create` | `SM:52`, `CMD:650-697` |

- `rejected` ve `cancelled` son durumdur.
- Tek ters geçiş `pending_approval → draft`'tır (değişiklik iste) (`SM:5-8`).
- Kopyada eski teslim tarihi geçmişse boş bırakılır. Adetli modda iskontolar düşer (`CMD:669-683`).

## 7. İmza (`POST /{id}/signature`)

**Biçim: JSON, multipart DEĞİL** (`MOD:20`, `CTRL:78`).

| Alan | Kural | Kanıt |
|---|---|---|
| `signerName` | zorunlu, kırpılır, ≤ 200 | `VAL:148-152`, `ERR:54` |
| `mediaType` | `image/png` \| `image/jpeg` | `VAL:154-157` |
| `imageBase64` | düz base64 ya da `data:…;base64,…` (önek atılır); boş olmamalı; **çözülmüş hali ≤ 10 MB** | `VAL:159-177`, `ERR:55` |
| `expectedVersion` | isteğe bağlı | `MOD:20` |

- Bozuk değer → **400 `pre_order_signature_invalid`**.
- İstek gövdesi sınırı 15 MB'tır (`CTRL:77`); 10 MB'lık görselin base64 hali sığar.
- **MOD-0262 kuralı:** görsel `CrmVisitEvidence` kapsamına yazılır. Kapsamın kendi kuralı: `.jpg/.jpeg/.png`, `image/jpeg|image/png`, varsayılan en çok 10 MB (`PCS:72-89`). CRM dosya adını `pre-order-signature.png|.jpg` verir (`CMD:352-353`).
- **Depo yazamazsa:** Platform 4xx dönerse (408 / 429 hariç) **400 `pre_order_store_unavailable`**, ulaşılamazsa ya da 5xx dönerse **503** aynı kod (`CMD:355-359`). Kayıt değişmez. Sürüm çakışmasında yüklenen görsel geri alınır (`CMD:367-373`).
- **`context` alanı yok.** O alan ziyaret imzasınındır (W3 notu §2). Ön sipariş imzasında yalnız yukarıdaki dört alan var (`MOD:20`).
- Yanıtta görsel dönmez; yalnız `signature{ binaryRef, signerName, signedAt, capturedByUserId }` döner (`ENT:223-231`). Görseli geri okuyan uç yok (→ AÇIK-8). Belgede (PDF) basılıdır (`DOC:304-307`).
- İmza yalnız `draft`'ta alınır. Satır ya da eczane değişirse silinir (§5.1). Yönetici "değişiklik iste" derse de silinir (`APR:211-217`). Sonra yeniden imza alın.

## 8. Kural iletileri (MOD-0156 değerlendirmesi): kod + parametre

Sunucu cümle döndürmez; mobil her kodu 7 dilde kendi yazar (`PRC:4-6`, `ENT:144-150`). Kapalı küme 12 koddur (`PRC:8-25`).

| Kod | Önem | Ne zaman | Parametreler | Kanıt |
|---|---|---|---|---|
| `discount.soft-exceeded` | soft | fiyatlı mod, iskonto > yumuşak sınır | `value` (iskonto %), `limit` (%) | `EVAL:118-122`, `EVAL:164-175` |
| `discount.hard-exceeded` | hard | iskonto > tavan | `value`, `limit` | aynı |
| `mf.soft-exceeded` | soft | MF oranı > yumuşak sınır (iki modda da) | `value` ("10+2"), `valuePct`, `limit` ("10+1"), `limitPct` | `EVAL:124-132`, `EVAL:177-190` |
| `mf.hard-exceeded` | hard | MF oranı > tavan (varsa yumuşak yazılmaz) | `value`, `valuePct`, `limit`, `limitPct` | aynı |
| `combined.soft-exceeded` | soft | fiyatlı mod, iskonto > 0 ya da MF varken birleşik indirim > sınır | `valuePct`, `limitPct` | `EVAL:134-138` |
| `combined.hard-exceeded` | hard | birleşik > tavan | `valuePct`, `limitPct` | aynı |
| `quantity.below-min` | hard | adet < en az | `value`, `min` | `EVAL:141-144` |
| `quantity.soft-exceeded` | soft | adet > yumuşak üst sınır | `value`, `limit` | `EVAL:150-153` |
| `quantity.hard-exceeded` | hard | adet > tavan | `value`, `limit` | `EVAL:146-149` |
| `sku.retired` | hard | SKU emekli | `skuId` | `EVAL:88-91` |
| `price.sku-not-in-list` | hard | fiyatlı modda SKU listede yok | `skuId`, `priceListName` | `EVAL:103-107` |
| `discount.not-allowed-quantity-mode` | hard | adetli modda iskonto > 0 | — | `EVAL:111-114` |

- **Parametre biçimi:** değerler metindir, değişmez kültürle yazılır: ondalık `"12.5"`, tam sayı `"15"`, Guid `"d0c…-…"` (`CTX:254-262`). Yüzdeler 0,1'e yuvarlıdır (`MATH:22-25`). MF metni `"a+b"` biçimindedir (`MATH:52`).
- **Sonuç:** satırın sonucu en kötü bulgusudur, siparişinki en kötü satırıdır. Kural yoksa `ok` (`EVAL:156-157`, `EVAL:72`). `soft` → yönetici onayı gerekir (`approvalReasons` içinde `soft-exceeded`). `hard` → gönderilemez.
- **Web'in 7 dil metinleri hazır:** anahtar `Rule.<kod>` (uzun) ve `Rule.Reason.<kod>` (kısa), yer tutucular `{value}`, `{limit}`, `{valuePct}`, `{limitPct}`, `{min}`, `{skuId}`, `{priceListName}` (`RESX:16-83`; `.en/.fr/.es/.zh/.ar/.ru` dosyaları aynı adla). Mobil aynı metinleri alabilir.

## 9. Gönderim (`submit`) — sırayla denetimler ve sonuçlar

Denetimler bu sırayla çalışır (`CMD:378-519`):

1. Sahip ve `draft` mı (§6).
2. 1–50 satır → yoksa 400 `pre_order_lines_invalid`.
3. Depo seçili mi → **400 `pre_order_depot_required`**.
4. İmza var mı → **422 `pre_order_signature_required`**.
5. Eczane ve depo yeniden okunur. Depo kurumunda e-posta yoksa → **422 `pre_order_depot_no_email`**.
6. SKU'lar yeniden okunur (emekli / yok → 400).
7. Değerlendirme yapılır. Sert bulgu varsa → **422 `pre_order_hard_limit`**; kayıt `draft` kalır.
8. Fiyat, kur ve sonuç **şimdi** sabitlenir; `submissionNo` bir artar (`CMD:452-466`).

**Onay gerekir mi** (`CMD:469-478`):
- `approvalMode = always` → her zaman (`tenant-setting`).
- Yumuşak bulgu varsa → evet (`soft-exceeded`).
- Kiracı varsayılanı `always` (`SET:10`).

Sonuçlar:

| Sonuç | Durum | Kanıt |
|---|---|---|
| Onay gerekmez | `approved` (`approval.auto=true`, `channel=auto`) → aynı istekte iletim → yanıtta `transmitted` ya da `transmission_failed` | `CMD:480-496` |
| Onaycı bulunamadı (Platform yanıt verdi, yönetici yok) | **422 `pre_order_no_approver`**; kayıt `draft` | `CMD:498-502` |
| Platform'a ulaşılamadı | **Reddedilmez:** `pending_approval`, `fallbackLevel:"unresolved"`. Sahibi ayrıntıyı okuyunca onaycı yeniden çözülür ve tur başlar | `CMD:505-511`, `APR:309-324` |
| Onay turu başladı | `pending_approval`; yöneticiye e-posta + Görev Merkezi görevi | `APR:73-125` |
| İş akışı şablonu yok | **409 `pre_order_workflow_template_missing`** | `APR:88-89` |
| Platform iş akışını reddetti (yetki) | **403 `pre_order_workflow_unavailable`** | `APR:90-91` |
| İş akışına ulaşılamadı | **503 `pre_order_workflow_unavailable`** | `APR:92` |

## 10. Depoya iletim ve yeniden deneme

- İletim sistem adımıdır; temsilci tetiklemez. Onaydan hemen sonra çalışır. Depo nüshası ve eczane kopyası PDF üretilir, depoya e-posta gider. Eczane kopyası en iyi çabadır, denemeyi bozmaz (`NTF:265-320`, `TX:7-12`).
- **Başarısız deneme:** `transmission_failed` olur, onay geri alınmaz. Zamanlayıcı artan beklemeyle yeniden dener: 5, 10, 20, 40 … dk, en çok 6 sa. Başarısızlık sayısı kiracının `TransmissionRetryMax` değerini (varsayılan 5, 0–10) aşmayana dek sürer (`TX:74-83`, `TXR:9-14`, `TXR:29-37`, `SET:62-63`). Sonrasında yalnız satış operasyonu `retry-transmission` ile yeniden dener; yalnız `transmission_failed` durumunda (`CMD:712-715`).
- Onaylanmış ama hiç denenmemiş sipariş 2 dk sonra zamanlayıcıya düşer (`TXR:19-28`).
- **Deneme neden kodları** (`transmission.attempts[].reasonCode`; temsilciye bilgi): `transmitter_error`, `document_failed`, `document_too_large`, `document_store_unavailable`, `signature_unavailable`, `depot_no_email`, `platform-unavailable`. Platform posta katmanından başka kodlar da gelebilir (`TX:43`, `NTF:244-248`, `NTF:297-305`, `DOC:104-106`). → AÇIK-9
- Mobil yalnız `status`, `transmission.lastStatus` ve `transmittedAt` göstermeli; yeniden deneme düğmesi temsilciye çıkmaz (`can.retryTransmission`, `CTX:139`).

## 11. Belge (PDF)

`GET /{id}/document?copy=depot|pharmacy`:
- Her durumda, aynı şablondan üretilir; görünürlük kuralı geçerli (`DOC:285-308`).
- Dil satan şirketin ülke dilidir, yoksa varsayılan (`DOC:109-110`).
- Depo nüshasında iskonto yüzdeleri basılmaz (satır, birleşik, etkin) (`DOC:115-116`, `PACK:335`).
- Dosya adı `{code}-{copy}.pdf` (`DOC:112`).

## 12. Hata zarfı ve kodlar

**Zarf:** `{ data, errors[], statusCode, isSuccessful }` (`ENV:3-8`, `BASE:10-23`).

**Bu modülde sıra `errors = [kod, mesaj]`:**
- Kod birinci, İngilizce geliştirici mesajı ikinci (`ERR:5-6`, `ERR:74`).
- Ziyaret yürütme uçlarında sıra **ters**tir: `[mesaj, kod]` (`VEXR:14-16`).
- 2026-10-23 notundaki "ön sipariş ve fiyat uçlarında sıra ters" bilgisi **doğrulandı** (`PAR:44-45`). Fiyat (MOD-0156) de `[kod, mesaj]` kullanıyor (`services/Diten.CrmService/src/Diten.CrmService.Application/Features/Commercial/Pricing/PricingCommon.cs:28`).

**Tek istisna — sert sınır (422 `pre_order_hard_limit`):** dizi `[kod, mesaj, "L{satırNo}:{bulguKodu}", …]` biçimindedir; her sert bulgu için bir satır (`CMD:437-443`). Parametre taşımaz. Ayrıntı için aynı satırlarla `preview` çağırın.

**Gövdesiz durumlar:** 401 (oturum yok) ve izin politikasından gelen 403'ün gövdesi yoktur (`HP:6-12`). 403 gövdeli ise aşağıdaki iş kurallarındandır.

| HTTP | Kod | Ne zaman | Kanıt |
|---|---|---|---|
| 400 | `pre_order_request_invalid` | gövde yok, kiracı yok, bilinmeyen `status` süzgeci, gerekçe > 500, `copy` ≠ depot/pharmacy | `ERR:9`, `ERR:80`, `QRY:59-66`, `VAL:94`, `DOC:293-296` |
| 400 | `pre_order_pharmacy_invalid` · `pre_order_depot_invalid` | §5.1 | `CMD:35-72` |
| 400 | `pre_order_depot_required` | depo seçmeden gönderim | `CMD:392-395` |
| 400 | `pre_order_lines_invalid` · `pre_order_mf_invalid` · `pre_order_discount_invalid` · `pre_order_discount_not_allowed` | satır kuralları | `VAL:41-74`, `CMD:301-304`, `CMD:432-435`, `QRY:164-167` |
| 400 | `pre_order_sku_retired` · `pre_order_sku_not_found` | SKU MDM'de emekli / yok / aktif değil | `CMD:101-114` |
| 400 | `pre_order_delivery_date_invalid` · `pre_order_note_too_long` | tarih geçmiş / not > 1000 | `VAL:28-36` |
| 400 | `pre_order_signature_invalid` | §7 | `VAL:144-178` |
| 400 | `pre_order_reason_required` | iptalde (ya da red / değişiklik isteğinde) gerekçe yok | `VAL:89-92`, `VAL:97-103` |
| 400 / 503 | `pre_order_store_unavailable` | imza deposu reddetti / ulaşılamadı | `CMD:355-359` |
| 403 | `pre_order_not_owner` | başkasının taslağını düzenleme / imzalama / gönderme / silme | `CMD:858-861` |
| 403 | `pre_order_cancel_forbidden` | sahip ya da yönetici olmayan iptal | `CMD:615-618` |
| 403 | `pre_order_sod` · `pre_order_not_approver` | (onaycı) kendi siparişi / onaycı değil | `CMD:553-561` |
| 403 / 503 | `pre_order_workflow_unavailable` | §9 | `APR:90-92`, `APR:136-139` |
| 404 | `pre_order_not_found` | yok, başka kiracının ya da kapsam dışı | `ERR:76` |
| 409 | `pre_order_stale_version` | `expectedVersion` eski ya da yazma yarışı kaybedildi → **yeniden oku** | `ERR:78`, `CTX:123-128` |
| 409 | `pre_order_not_editable` | `draft` dışında düzenleme; `pending_approval`'da gönderim | `CMD:863-867` |
| 409 | `pre_order_invalid_transition` | durumda olmayan eylem (iptal, kopya, ikinci gönderim …) | `ERR:82-83` |
| 409 | `pre_order_already_decided` · `pre_order_link_unusable` | (onaycı) | `CMD:541-546`, `CMD:572-576` |
| 409 | `pre_order_workflow_template_missing` | §9 | `APR:88-89` |
| 422 | `pre_order_signature_required` · `pre_order_depot_no_email` · `pre_order_hard_limit` · `pre_order_no_approver` | §9 | `CMD:397-502` |
| 422 | `pre_order_no_seat` · `pre_order_no_company_prefix` | temsilcinin birincil koltuğu / şirketinin ORD öneki yok (oluşturma, bağlam, önizleme) | `CTX:146-171`, `CMD:201-205` |
| 503 | `pre_order_context_unavailable` | Platform koltuk / MDM okunamadı | `ERR:85-86`, `CMD:92-95`, `CMD:246-249` |

Mobilin görmeyeceği kodlar da var: `pre_order_decision_invalid`, `pre_order_depot_response_invalid`, `pre_order_settings_invalid`, `pre_order_prefix_locked` (`ERR:38-43`). Bilinmeyen kodda genel ret mesajı gösterin.

## 13. Eşzamanlılık ve tekrar (idempotency)

- **`version`** her başarılı yazmada +1 olur. Yazma koşulludur (`Id + TenantId + Version`) (`PREPO:19-33`). Yeni taslağın ilk sürümü `0`'dır (`CMD:207`, `CMD:228`).
- **`expectedVersion` her uçta isteğe bağlıdır** (`MOD:16-33`):
  - gönderirseniz okunan sürümle karşılaştırılır; farklıysa 409 `pre_order_stale_version` (`CMD:870-873`, `CMD:625-628`);
  - göndermezseniz sunucu yüklediği sürümle yazar; arada başka yazma olursa yine 409 (`CTX:123-128`).
  - **Mobil her yazmada `expectedVersion` göndermeli.** 409'da kaydı yeniden okuyup kullanıcıya gösterin; sessiz üzerine yazma yok.
- **Yanıt her zaman güncel `PreOrderDto`'dur** (yeni `version` dahil). Kurum güncellemesindeki gibi `data:true` dönmez (`CMD:229`, `CMD:272`).
- **Tekrar anahtarı yok:** `POST /` ve `POST /{id}/copy` için istemci tekrar anahtarı alanı yok (`MOD:14-16`). Zaman aşımından sonra körlemesine tekrar **ikinci taslak ve ikinci numara** açar (`CMD:225`). → AÇIK-1
- Diğer komutlar durum makinesi sayesinde güvenlidir. İkinci `submit` → 409 `pre_order_not_editable` ya da `pre_order_invalid_transition`; ikinci `cancel` → 409 `pre_order_invalid_transition` (`CMD:865-867`, `CMD:620-623`). Bu durumda kaydı okuyup sonucu gösterin.

## 14. Çevrimdışı taslak ve numara (D15)

- **Numara yalnız sunucuda, taslak ilk kaydedilince verilir:** `{ÖNEK}-ORD-{6 hane}`. Önek satan şirketin ORD önekidir; sayaç kiracı × önek başınadır (`CMD:225`, `PACK:779`). Silinen taslağın numarası geri verilmez (`SM:30`, `PACK:779`).
- **Çevrimdışı:** taslak cihazda tutulur ve numarasız gösterilir. Bağlantı gelince `POST /`, ardından gerekirse `PUT` yapılır.
- **Bağlam, önizleme, imza ve gönderim çevrimiçi ister:** koltuk, MDM, fiyat listesi, belge deposu ve iş akışı sunucu tarafındadır (`CTX:144-176`, `QRY:135-187`). Çevrimdışı fiyat ya da kural hesabı yapılmaz (§1).
- Taslağın fiyat modu her kayıtta o günün listesine göre yeniden belirlenir (`CMD:298-319`). Liste kalkmışsa iskontolu satır 400 `pre_order_discount_not_allowed` alır.

## 15. Seçim listeleri

CRM'de ön siparişe özel seçici ucu **yok**. Web kendi vekilinde şunları kullanıyor:

| Seçici | Uç | Kanıt |
|---|---|---|
| Eczane | `GET api/crm/accounts?accountType=pharmacy&page=1&pageSize=20&search=` | `WEB:530-535`, `WEB:585` |
| Depo | aynı uç, `accountType=distributor` ve `wholesaler` | `WEB:537-543` |
| Ürün | MDM `GET api/product-master/stockable-items?status=Active&page=1&pageSize=25&q=`; `skuLevel = Item` satırları atılır | `WEB:545-575` |

Mobil aynısını yapmalı. Sunucu yine Active SKU ve kurum türünü denetler (§5.1). Ayrı uç isteniyorsa → AÇIK-12.

## 16. Örnek istek / yanıt

Değerler örnektir; alan adları koddaki gibidir (JSON camelCase).

```http
POST /api/commercial/pre-orders            (Authorization: Bearer …, X-Tenant-Id: …)
{ "pharmacyAccountId": "8f1c…", "depotAccountId": "2b7e…", "requestedDeliveryDate": "2026-12-09",
  "note": "Sabah teslim", "visitId": null,
  "lines": [ { "skuId": "a41d…", "quantity": 10, "mf": { "buy": 10, "free": 2 }, "discountPct": 5.5 } ],
  "expectedVersion": null }
→ 201 { "data": { "id": "c0de…", "code": "MG-ORD-000002", "status": "draft", "fulfilment": "depot",
          "priceMode": "priced", "currency": "TRY", "countryCode": "TR", "localCurrencyCode": "TRY",
          "lines": [ { "lineNo": 1, "skuId": "a41d…", "quantity": 10, "mf": { "buy": 10, "free": 2 },
                       "discountPct": 5.5, "outcome": "ok", "findings": [], "unitPrice": null, … } ],
          "signature": null, "submissionNo": 0, "version": 0,
          "can": { "edit": true, "submit": true, "decide": false, "cancel": false, "copy": false,
                   "recordDepotResponse": false, "retryTransmission": false }, … },
        "statusCode": 201, "isSuccessful": true, "errors": null }

POST /api/commercial/pre-orders/preview
{ "pharmacyAccountId": "8f1c…", "lines": [ { "skuId": "a41d…", "quantity": 10, "mf": { "buy": 10, "free": 2 }, "discountPct": 5.5 } ] }
→ 200 { "data": { "mode": "priced", "currency": "TRY", "tier": "pharmacist-purchase", "outcome": "soft",
          "lines": [ { "lineNo": 1, "skuId": "a41d…", "outcome": "soft", "unitPrice": 110.00, "vatRate": 10,
                       "netAmount": 1039.50, "vatAmount": 103.95, "freeQuantity": 2, "mfRatioPct": 16.7,
                       "combinedDiscountPct": 21.3,
                       "findings": [ { "code": "mf.soft-exceeded", "severity": "soft",
                                       "params": { "value": "10+2", "valuePct": "16.7", "limit": "10+1", "limitPct": "9.1" } } ],
                       "ruleKey": "…", "ruleVersion": 3 } ],
          "totals": { "net": 1039.50, "vat": 103.95, "gross": 1143.45, "effectiveDiscountPct": 21.3,
                      "listSubtotal": 1100.00, "discountAmount": 60.50 },
          "fx": null, "approvalRequired": true, "approvalReasons": [ "tenant-setting", "soft-exceeded" ],
          "ruleSetFingerprint": "9e0c…" }, "statusCode": 200, "isSuccessful": true, "errors": null }

POST /api/commercial/pre-orders/c0de…/signature
{ "signerName": "Ecz. Ayşe Yılmaz", "mediaType": "image/png", "imageBase64": "iVBORw0KGgo…", "expectedVersion": 1 }
→ 200 { "data": { …, "signature": { "binaryRef": "…", "signerName": "Ecz. Ayşe Yılmaz", "signedAt": "2026-12-07T09:41:12+00:00",
          "capturedByUserId": "…" }, "version": 2 }, … }

POST /api/commercial/pre-orders/c0de…/submit
{ "expectedVersion": 2 }
→ 200 { "data": { …, "status": "pending_approval", "submissionNo": 1,
          "approvalRequirement": { "required": true, "reasons": [ "tenant-setting", "soft-exceeded" ],
                                   "approverPositionName": "Bölge Müdürü", "approverUserIds": [ "…" ], "fallbackLevel": "LineManager", … },
          "version": 3 }, … }

POST …/submit   // sert sınır
→ 422 { "data": null, "statusCode": 422, "isSuccessful": false,
        "errors": [ "pre_order_hard_limit", "A line is beyond a hard limit; the order cannot be sent.", "L1:discount.hard-exceeded" ] }

PUT /api/commercial/pre-orders/c0de…   // biri araya girdi
→ 409 { "errors": [ "pre_order_stale_version", "The pre-order was changed by someone else; reload it." ], "statusCode": 409, … }

POST /api/commercial/pre-orders/c0de…/cancel
{ "reason": "Eczane vazgeçti", "expectedVersion": 7 }
→ 200 { "data": { …, "status": "cancelled", "cancellation": { "reason": "Eczane vazgeçti", "notifiedDepot": true, … } }, … }
```

Örnekteki sayıların kaynakları: değerlendirme `EVAL:78-161`; yuvarlama `MATH:22-42`; yanıt biçimleri `MOD:48-81`; mesaj metinleri `ERR:78`, `CMD:439`.

## 17. 2026-10-23 karşılaştırma notundan farklar (§6, `PAR:268-340`)

| Konu | Not 2026-10-23 diyordu | `origin/main` | Kanıt |
|---|---|---|---|
| `pre_order_depot_required` | gönderim ret nedenleri listesinde | **400** (422 değil) | `CMD:392-395` |
| `pre_order_workflow_unavailable` | 503 | 503 **ya da 403** (Platform iş akışını yetkiyle reddederse) | `APR:90-92` |
| `pharmacy-history` | "temsilciye büyük ihtimalle 404" | **kesin 404**: yalnız onaycı ya da `read-all` | `QRY:197-200` |
| `GET/PUT {id}` | "yalnız sahip, yalnız taslak (`expectedVersion`)" | `GET` görünürlük kuralıyla çalışır (sahip + onaycı + ekip); `PUT` yalnız sahip + taslak; `expectedVersion` **isteğe bağlı** | `CTX:40-54`, `CMD:844-876` |
| `copy` | "reddedilen / iptal edilenden" | aynı; ayrıca **201** ve yeni numara | `CMD:650-697` |
| İmza silinmesi | "satır ya da eczane değişince" | aynı; ayrıca "değişiklik iste" kararında | `CMD:261-267`, `APR:211-217` |
| Liste süzgeçleri | `status, from, to, pharmacyAccountId, depotAccountId, skuId, awaitingMe, search, page` | + `repUserId`, `legalEntityId`, `countryCode`, `pageSize` (en çok 100); `status` virgüllü çoklu | `CTRL:25-27`, `QRY:59-67` |
| Hard limit gövdesi | `+L{n}:{kod}` | doğrulandı; parametre yok | `CMD:439-442` |
| İmza için Platform anahtarı | yazmıyordu | `platform.document-repository.visit-evidence.write` gerekir | `STORE:13-17`, `PDR:29` |
| Ekip tanımı | "Reports-to zinciri" (onaycı için) | onaycı = Reports-to (Platform), **görünürlük ekibi = bölge alt ağacı** | `APR:53`, `CTX:12-36` |

## 18. AÇIK noktalar

- **AÇIK-1 — Oluşturmada tekrar anahtarı yok.** `POST /` ve `copy` zaman aşımından sonra tekrarlanırsa ikinci taslak ve ikinci numara açılır (`MOD:14-16`, `CMD:225`). Mobil körlemesine tekrar etmemeli; önce kendi listesinde (`search`, `pharmacyAccountId`) aramalı. Backend'e `clientRequestId` gibi bir alan eklensin mi? Sahip kararı gerekir.
- **AÇIK-2 — `preview` içindeki `pharmacyAccountId` kullanılmıyor.** Denetlenmiyor, segment de kapalı (`QRY:142-163`, `CTX:216`; MOD-0168 AÇIK-5 kararı "ilk sürüm segmentsiz"). Mobil yine göndermeli; ileride segment gelince anlam kazanır.
- **AÇIK-3 — İmza için Platform anahtarı.** `platform.document-repository.visit-evidence.write` temsilci rolünde olmalı (`STORE:13-17`, `PDR:29`). W6 matrisinde yok (`MTX:18-33`); yoksa imza 400 `pre_order_store_unavailable` alır (`CMD:355-358`). Canlı kiracıdaki rolde ölçülmedi.
- **AÇIK-4 — İş akışı reddinin durum kodu.** Platform start'ı reddederse 403, ulaşılamazsa 503; ikisi de `pre_order_workflow_unavailable` (`APR:90-92`). Rol matrisi açıklaması yalnız "503" diyor (`MTX:13-15`). Mobil 403'ü "yetki eksik, yöneticinize başvurun", 503'ü "tekrar deneyin" diye ayırmalı.
- **AÇIK-5 — Bekleyen siparişi geri çekme yok.** `pending_approval`'da iptal ya da geri çekme geçişi yok (`SM:28-43`). Temsilci ancak yöneticinin "değişiklik iste" kararını bekleyebilir. Ürün kararı gerekir.
- **AÇIK-6 — "Bugün" UTC.** Teslim tarihi denetimi UTC gününe göre (`CTX:94-95`); paket kiracı saat dilimi diyor (`PACK:557`). TR'de 00:00–03:00 arası "bugün" seçimi 400 alabilir.
- **AÇIK-7 — Gönderimde teslim tarihi yeniden denetlenmiyor.** Taslakta geçerli olan tarih gönderim günü geçmişte kalsa da gönderim kabul edilir (`CMD:378-466`; tarih denetimi yalnız `VAL:28-31`, oluştur / güncelle).
- **AÇIK-8 — İmza görselini geri okuyan uç yok.** Yalnız meta veri ve PDF var (`CTRL:23-127`).
- **AÇIK-9 — İletim neden kodları açık uçlu.** Platform posta katmanının hata kodu olduğu gibi yazılıyor (`NTF:304-305`). Mobil bu kodları yerelleştirmemeli; yalnız durumu göstermeli.
- **AÇIK-10 — Varsayılan fiyat kademesi.** Ülke ayarı yoksa `pharmacist-purchase` (`SET:66`, `CTX:104-106`). Mobil bağlamdaki `tier`'i göstermeli; kendisi seçmemeli.
- **AÇIK-11 — `visitId` denetlenmiyor.** Var olmayan ya da başkasının ziyaret kimliği de saklanır (`CMD:316`). Mobil yalnız kendi takviminden gelen kimliği göndermeli. Sunucu denetimi eklensin mi? Sahip kararı gerekir.
- **AÇIK-12 — Seçici uçları.** CRM'de ön siparişe özel eczane / depo / ürün seçici ucu yok (`PAR:403-410` "bilinen eksik"). Mobil §15'teki uçları kullanacak mı, yoksa backend ayrı uç mu yazacak?
