# 3PL-BUNDLE v1 — proposal (MOD-0179 3PL Integration / 3PL Entegrasyonu)

> **Durum: TASLAK (proposal) — sözleşme değil. Sürüm `1.0.0-draft`.** `docs/analysis/contracts/` altında 3PL-BUNDLE yok (bu dosya ilk
> taslaktır). **Dondurma ayrı CT adımıdır ve DL-5 başlamadan yapılır** (paket §8.16; WP-0179-DL1 §1.1): geliştirici bu dosyayı dondurmaz,
> `FROZEN` işareti koymaz, `docs/analysis/contracts/3pl-bundle.openapi.yaml` yazmaz. Dondurmada `info.version: 1.0.0`; v1.1 (dosya / EDI)
> eklemeli `1.1.0`.
>
> **Kaynak (davranış otoritesi):** paket `execution/domains/supply-chain-execution/module-packs/MOD-0179-3pl-integration.md` **r3**
> (LF sha256 `1ac6e1a7a22a05c90c56a69ffe65e2a9b7ea62b79e35b7db31eadbddc7d354ab`, `status: ready-for-dev`, onay satırı
> `execution/approvals/approvals.tsv:94` — onaylayan Ali / `GMG-ERP` 2026-11-13, commit `b3e9e6b7a`). Bu dosya yalnız kablo şeklidir; paketle
> çelişirse **paket kazanır** ve bu dosya düzeltilir. İş paketi:
> `execution/domains/supply-chain-execution/work-packs/mvp5-wms/WP-0179-DL1-partner-channel-core.md`. Kararlar:
> `docs/records/decisions/2026-11/mod0179-3pl-owner-decisions-01.md` (B-1…B-8 kabulü ve XMC-001 onayı: 2026-11-14 maddesi).
>
> **Dilim durumu:** paket §3'teki **42 servis ucunun hepsi** burada. **§4.1 (DL-1, 17 işlem) bağlayıcı taslaktır** — kod bu tabloya karşı
> yazılır ve sözleşme testi (`INVT/ThirdPartyLogistics/ThirdPartyDraftContract.cs`) her `/api/warehouse/third-party-logistics/*` DL-1 cevabını
> §3 şemalarına karşı **kapalı** (bilinmeyen üye = kırmızı) doğrular (paket AC-1, S-1). **§4.2 (DL-2, DL-5…DL-8; 24 yönetim işlemi) ve §4.3
> (DL-5 gelen uç; 1 işlem)** paketin §3 / §8'inden çıkarılmış **ön taslaktır**; her dilim kendi satırlarını ilk adımında bağlayıcı yapar
> (yalnız eklemeli). DL-3, DL-4, DL-9, DL-10, DL-11 servis ucu eklemez.
>
> **`BRIDGE-BASE` — Q-15 açık:** Blueprint'in andığı `BRIDGE-BASE` sözleşmesinin depoda karşılığı bulunmadı (paket §8.16). Bu taslak
> ona dayanmaz; karar CT'dedir.

## 1. Rules

1. Sunucu `/api/warehouse` (Gateway **5000** → `Diten.InventoryService` **5067**, mevcut `/api/warehouse/{everything}` rotası; `ocelot.json`
   değişmez — paket §15). Bütün işlemler `/api/warehouse/third-party-logistics/…` ailesindedir. Yönetim uçlarının çağıranı kiracı kabuğu
   kullanıcısıdır (`actor_type = tenant_user`; Web same-origin MVC proxy → Gateway). Gelen uç (§4.3) 3PL'in sistemidir.
2. `TenantId` token'dan, şirket `X-Legal-Entity-Id`'den sunucuda çözülür. Başka kiracı / aynı kiracıda başka şirket / bilinmeyen id → **404**
   `TPL_NOT_FOUND` (varlık açılmaz; paket AC-5). `tenantId` / `legalEntityId` gövdede (iç içe nesneler dahil) → **400**
   `VALIDATION_FAILED` (istek okuyucu); sorguda → **400** `INVALID_REQUEST` (servisin kapsam ara katmanı — MOD-0173; 0179 kodu çalışmaz)
   (paket AC-6).
3. Zarf: InventoryService'in ölçülmüş kablosu — başarı gövdesi şemanın kendisi (sarmalanmamış); hata `Error` =
   `{ error: { code, message, details?, correlationId }, contractVersion: "v1" }`. `error.message` `Accept-Language`'a göre 7 dilde
   (en, tr, fr, es, zh, ar, ru; bilinmeyen dil İngilizce).
4. **Boş isteğe bağlı üye yazılmaz** (JSON `null` yok). İstekte `null`, isteğe bağlı üyenin yokluğu sayılır. Şemalarda `?` isteğe bağlı üyedir.
5. **Başlıklar (yönetim uçları):** `Authorization: Bearer`, `X-Legal-Entity-Id`, `X-Correlation-Id` (yoksa sunucu üretir; her cevapta
   döner), `Accept-Language`; yazmalarda `Idempotency-Key`; değişebilir kayıtta `If-Match`. **PUT / DELETE yoktur** (paket AC-23); güncelleme
   `POST …/update`; hiçbir kayıt silinmez (ortak askıya alınır, kanal kapatılır, eşleme pasifleştirilir).
6. **Idempotency.** Her yönetim yazması `Idempotency-Key` başlığı alır, gövde `idempotencyKey` ile eşit (8–100 karakter). Anahtar kullanıcı +
   şirket + işlem (`operationId`) kapsamındadır. Aynı anahtar + aynı gövde → **ilk cevabın durum kodu ve gövdesi** (replay; yeni yazım ve
   merkezi kayıt yok; 201'in replay'i 201); farklı gövde → 400 `IDEMPOTENCY_KEY_REUSED`. **Sıra (bağlayıcı, paket §8.1):** izin (403) → biçim
   (400) → **anahtar araması** → varlık (404) → `If-Match` (409) → durum (409) → tekillik (409) ve iş kuralları (422 / 503). Parmak izi = işlem +
   hedef + normalleşmiş gövde (adlı alanlar üzerinde SHA-256); başlıklar girmez. v1.0'da istekte sır değeri hiç bulunmadığı için parmak izi
   bütün gövdeyi kapsar (paket §4.8). Başarısız komut anahtar bırakmaz. Eşzamanlı ikizde anahtar yeniden aranır.
7. **If-Match.** Değişebilir kayıt (`ThirdPartyPartner`, `ThirdPartyChannel`, `ThirdPartyMapping`) yaratma dışı yazmada
   `If-Match: W/"<version>"` ister; eksik → 400 `VALIDATION_FAILED`, bayat → 409 `TPL_CONFLICT`. Cevap `ETag: W/"<version>"`. Adlı muafiyet:
   kanalın teknik sinyal alanları (`lastSuccessAt`, `lastErrorAt`, `lastErrorCode`, `lastTestAt`, `lastTestResult`) `version`'ı artırmaz.
8. **Sırlar (paket §2.3 kural 4, §8.5; F-10, F-13).** Kanal sırrının **değeri** hiçbir istekte, cevapta, logda, merkezi kayıtta, idempotency
   deposunda ya da koleksiyonda bulunmaz. Kanal kaydı yalnız **referans** tutar; referansı **sunucu** üretir
   (`ThirdPartyLogistics:{TenantId:D}:{ChannelId:D}:{SecretName}`, DL-5) — istemci veremez. Kanal cevabında sır için yalnız
   `{ name, isSet, refSetAt? }` vardır. **DL-1'de** kanal create / update gövdesinde `secretRefs`, `ref` ya da herhangi bir sır / referans
   üyesi **400**'dür (kapalı gövde). `inboundKeyId` sır değildir ama sunucu üretir; gövdede gelirse 400.
9. Zamanlar UTC, `yyyy-MM-ddTHH:mm:ss.fffZ`. Kimlikler kanonik UUID (`D`). Sayfalama: `page` ≥ 1 (varsayılan 1), `pageSize` 1–200
   (varsayılan 25).
10. Yol kimlikleri `:guid` kısıtlıdır: UUID olmayan kesim hiçbir işleme eşleşmez (boş 404, yönlendirici).
11. **İş ortağı ana verisi** (ad, adres, iletişim, vergi no) MOD-0049-FU01'dedir; bu sözleşmenin hiçbir gövdesi onları **kabul etmez** ve
    `ThirdPartyPartner` kaydı onları **saklamaz** (paket §2.3 kural 3, AC-2). `displayName` yalnız okuma anında ana veriden gelir.

## 2. Sabitler

| Ad | Değer |
|---|---|
| Modül | `MOD-0179`, manifest `THIRD-PARTY-LOGISTICS`, SortOrder 179 |
| İzin alt ad alanı | `warehouse.third-party-logistics.*` (PKS-001 §4) |
| İş ortağı rolü / durumu | `ThirdPartyLogistics` / `Active` (MOD-0049-FU01) |
| Gerekçe (askı, etkinleştirme, kanal açma / kapama) | trim sonrası 10..500 karakter |
| Depo sayısı (ortak, kanal) | 1..20 |
| Eşik varsayılanları (Q-6) | 120 dk / 240 dk / 26 sa / %1,0; beklenen rapor saati yok |
| `inboundKeyId` | sunucu üretir, 26 karakter (Crockford base32), değişmez, **küresel** tekil |
| Kanal sır adları (API) | `ApiKey` \| `OAuthClientSecret` (kimlik doğrulama türüne göre) + `InboundSigningSecret` |
| v1.0'da etkin kanal türü | yalnız `Api` (`File` / `Edi` v1.1 — yaratma 422 `TPL_CHANNEL_TYPE_NOT_ENABLED`) |
| Eşleme stok durumu listesi | `Available`, `QualityInspection`, `Quarantine`, `Blocked`, `InTransit`, `Damaged`, `Expired` |

## 3. Schemas

### 3.1 `ThirdPartyPartner`

| Üye | Tip | Not |
|---|---|---|
| `partnerId` | uuid | |
| `businessPartnerId` | uuid | MOD-0049-FU01 iş ortağı |
| `partnerCode` | string | iş ortağının değişmez kodu; bağlamada bir kez kopyalanır |
| `displayName?` | string | yalnız tek kayıt okumasında, ana veriden (saklanmaz) |
| `masterData?` | `Available` \| `Unavailable` | yalnız tek kayıt okumasında; `Unavailable` = "Ana veriye ulaşılamadı" rozeti |
| `warehouses` | `ThirdPartyWarehouse[]` 1..20 | |
| `responsibleUserId` | uuid | |
| `responsibleUserName?` | string | |
| `contractNote?` | string 1..2000 | |
| `status` | `Active` \| `Suspended` | |
| `statusReason?`, `statusChangedAt?`, `statusChangedBy?` | string 10..500 / date-time / uuid | son askı / etkinleştirme |
| `thresholds` | `ThirdPartyThresholds` | |
| `createdBy`, `createdByName`, `createdAt`, `updatedAt?` | uuid / string / date-time | |
| `version` | int ≥ 1 | |
| `contractVersion` | `"v1"` | |

`ThirdPartyWarehouse` = `{ warehouseId, warehouseCode?, warehouseName?, locationRule, stockLocationId? }` — `locationRule` ∈ `Valid` \|
`NoStockLocation` \| `MultipleStockLocations` (paket §8.10.1: depo altında **tam bir** etkin stoklanabilir lokasyon; okuma anında hesaplanır,
saklanmaz); `stockLocationId` yalnız `Valid` iken. `warehouseCode` / `warehouseName` LOCATION'dan okunur (depo artık okunamıyorsa yazılmaz).

`ThirdPartyThresholds` = `{ shipmentConfirmMaxMinutes (5..2880), receiptConfirmMaxMinutes (5..10080), stockReportMaxAgeHours (1..168),
stockReportExpectedLocalTime? ("HH:mm"), errorRateTargetPercent (0..100, en çok bir ondalık) }`.

**Bakiye üyesi yoktur** (`onHand` / `available` / `reserved` — paket §2.3 kural 1). **Ad / adres / iletişim / vergi no üyesi yoktur.**

### 3.2 `ThirdPartyChannel`

| Üye | Tip | Not |
|---|---|---|
| `channelId`, `partnerId` | uuid | |
| `partnerCode` | string | |
| `type` | `Api` \| `File` \| `Edi` | v1.0'da yalnız `Api` yaratılır |
| `name` | string 2..80 | ortakta tekil |
| `warehouseIds` | uuid[] 1..20 | ortağın depolarının alt kümesi |
| `status` | `Open` \| `Closed` | |
| `statusReason?`, `statusChangedAt?`, `statusChangedBy?` | | son açma / kapama |
| `api?` | `{ outboundBaseUrl, authType, inboundKeyId, timeoutSeconds }` | `type = Api` iken; `authType` ∈ `ApiKey` \| `OAuthClientCredentials`; `timeoutSeconds` 5..120 |
| `secrets` | `ThirdPartyChannelSecret[]` | türün izinli adları, her biri `{ name, isSet, refSetAt? }` — **başka üye yok** |
| `lastSuccessAt?`, `lastErrorAt?`, `lastErrorCode?`, `lastTestAt?`, `lastTestResult?` | | teknik sinyal (DL-5); `version`'ı artırmaz |
| `createdBy`, `createdByName`, `createdAt`, `updatedAt?`, `version`, `contractVersion` | | |

`isSet` = referans kayıtlı **ve** çözülüyor (çözücü referansı kanal kaydından yeniden kurar — paket §8.5); DL-1'de referans yazan komut
olmadığı için her zaman `false`'tur. Değer, referans dizgesi ve çözümün içeriği **hiçbir üyede yoktur**.

### 3.3 `ThirdPartyMapping`

`{ mappingId, partnerId, kind, ourRef, ourDisplay?, partnerValue, status, createdBy, createdByName, createdAt, updatedAt?, version,
contractVersion }` — `kind` ∈ `Product` \| `Warehouse` \| `StockStatus`; `ourRef`: `Product` → SKU kimliği (uuid), `Warehouse` → ortağın
deposunun kimliği (uuid), `StockStatus` → §2 listesinden ad; `partnerValue` trim sonrası 1..64; `status` ∈ `Active` \| `Inactive`. Tekillik
yalnız **etkin** eşlemelerde, iki yönde: (ortak, tür, `partnerValue`) ve (ortak, tür, `ourRef`).

### 3.4 Sayfalar

`ThirdPartyPartnerPage`, `ThirdPartyChannelPage`, `ThirdPartyMappingPage` = `{ items[], total, page, pageSize, contractVersion }`. Liste
öğesinde `displayName` / `masterData` yazılmaz.

### 3.5 Kanonik mesaj modeli (ön taslak — DL-2; paket §8.3)

Zarf `{ kind, direction, externalMessageId, partnerCode, warehouseCode, occurredAt, lines[] }`; `kind` ∈ `ShipmentInstruction` (Out),
`InboundAdvice` (Out), `ShipmentConfirmation` (In), `ReceiptConfirmation` (In), `InventoryReport` (In), `Unsupported` (In). Satır
`{ productCode, lotNumber?, expiryDate?, quantity, uom, stockStatus? }` — ürün / depo / stok durumu değerleri eşlemelerden (§3.3) çevrilir;
eşleme yoksa `UnknownProductMapping` istisnası. **Ayrılmış ad:** `InvoiceAdvice` (ücret mutabakatı v2 — paket §8.17); v1'de gelirse
`Unsupported` olarak tanınır, işlenmez.

## 4. Operations

### 4.1 DL-1 — bağlayıcı (17 işlem)

| Yöntem + yol | operationId | x-permission | Gövde / parametre | Başarı | x-error-codes |
|---|---|---|---|---|---|
| `GET /third-party-logistics/partners` | `listThirdPartyPartners` | `warehouse.third-party-logistics.partners.read` | `status*` (`Active` \| `Suspended`), `q?` (kod araması), `page`, `pageSize` (sıra: `partnerCode`) | 200 `ThirdPartyPartnerPage` | VALIDATION_FAILED, TPL_INVENTORY_UNAVAILABLE |
| `POST /third-party-logistics/partners` | `createThirdPartyPartner` | `warehouse.third-party-logistics.partners.create` | `{ idempotencyKey, businessPartnerId, warehouseIds[1..20], responsibleUserId, responsibleUserName?, contractNote? }` | 201 `ThirdPartyPartner` | VALIDATION_FAILED, IDEMPOTENCY_KEY_REUSED, TPL_NOT_FOUND (iş ortağı), TPL_PARTNER_NOT_3PL, TPL_MDM_UNAVAILABLE, TPL_WAREHOUSE_NOT_EXTERNAL, TPL_WAREHOUSE_STOCK_LOCATION, TPL_PARTNER_ALREADY_LINKED, TPL_WAREHOUSE_TAKEN, TPL_INVENTORY_UNAVAILABLE |
| `GET /third-party-logistics/partners/{partnerId}` | `getThirdPartyPartner` | `warehouse.third-party-logistics.partners.read` | — | 200 `ThirdPartyPartner` (+ `displayName`, `masterData`) | TPL_NOT_FOUND, TPL_INVENTORY_UNAVAILABLE |
| `POST /third-party-logistics/partners/{partnerId}/update` | `updateThirdPartyPartner` | `warehouse.third-party-logistics.partners.update` | `If-Match`; `{ idempotencyKey, warehouseIds[1..20], responsibleUserId, responsibleUserName?, contractNote? }` (formun tamamı) | 200 `ThirdPartyPartner` | VALIDATION_FAILED, IDEMPOTENCY_KEY_REUSED, TPL_NOT_FOUND, TPL_CONFLICT, TPL_WAREHOUSE_NOT_EXTERNAL, TPL_WAREHOUSE_STOCK_LOCATION, TPL_WAREHOUSE_TAKEN, TPL_INVENTORY_UNAVAILABLE |
| `POST /third-party-logistics/partners/{partnerId}/suspend` | `suspendThirdPartyPartner` | `warehouse.third-party-logistics.partners.deactivate` | `If-Match`; `{ idempotencyKey, reason }` | 200 `ThirdPartyPartner` | VALIDATION_FAILED, IDEMPOTENCY_KEY_REUSED, TPL_NOT_FOUND, TPL_CONFLICT, TPL_INVALID_STATE |
| `POST /third-party-logistics/partners/{partnerId}/activate` | `activateThirdPartyPartner` | `warehouse.third-party-logistics.partners.activate` | `If-Match`; `{ idempotencyKey, reason }` | 200 `ThirdPartyPartner` | VALIDATION_FAILED, IDEMPOTENCY_KEY_REUSED, TPL_NOT_FOUND, TPL_CONFLICT, TPL_INVALID_STATE, TPL_WAREHOUSE_TAKEN |
| `POST /third-party-logistics/partners/{partnerId}/thresholds` | `updateThirdPartyThresholds` | `warehouse.third-party-logistics.settings.configure` | `If-Match`; `{ idempotencyKey, shipmentConfirmMaxMinutes, receiptConfirmMaxMinutes, stockReportMaxAgeHours, stockReportExpectedLocalTime?, errorRateTargetPercent }` | 200 `ThirdPartyPartner` | VALIDATION_FAILED, IDEMPOTENCY_KEY_REUSED, TPL_NOT_FOUND, TPL_CONFLICT |
| `GET /third-party-logistics/channels` | `listThirdPartyChannels` | `warehouse.third-party-logistics.channels.read` | `partnerId?`, `status*` (`Open` \| `Closed`), `page`, `pageSize` (sıra: `name`) | 200 `ThirdPartyChannelPage` | VALIDATION_FAILED, TPL_INVENTORY_UNAVAILABLE |
| `POST /third-party-logistics/channels` | `createThirdPartyChannel` | `warehouse.third-party-logistics.channels.configure` | `{ idempotencyKey, partnerId, type, name, warehouseIds[1..20], api?: { outboundBaseUrl, authType, timeoutSeconds } }` — `api` `type = Api` iken zorunlu | 201 `ThirdPartyChannel` | VALIDATION_FAILED, IDEMPOTENCY_KEY_REUSED, TPL_NOT_FOUND (ortak), TPL_CHANNEL_TYPE_NOT_ENABLED, TPL_CHANNEL_NAME_TAKEN, TPL_INVENTORY_UNAVAILABLE |
| `GET /third-party-logistics/channels/{channelId}` | `getThirdPartyChannel` | `warehouse.third-party-logistics.channels.read` | — | 200 `ThirdPartyChannel` | TPL_NOT_FOUND, TPL_INVENTORY_UNAVAILABLE |
| `POST /third-party-logistics/channels/{channelId}/update` | `updateThirdPartyChannel` | `warehouse.third-party-logistics.channels.configure` | `If-Match`; `{ idempotencyKey, name, warehouseIds[1..20], api: { outboundBaseUrl, authType, timeoutSeconds } }` (tür ve `inboundKeyId` değişmez) | 200 `ThirdPartyChannel` | VALIDATION_FAILED, IDEMPOTENCY_KEY_REUSED, TPL_NOT_FOUND, TPL_CONFLICT, TPL_CHANNEL_NAME_TAKEN |
| `POST /third-party-logistics/channels/{channelId}/close` | `closeThirdPartyChannel` | `warehouse.third-party-logistics.channels.configure` | `If-Match`; `{ idempotencyKey, reason }` | 200 `ThirdPartyChannel` | VALIDATION_FAILED, IDEMPOTENCY_KEY_REUSED, TPL_NOT_FOUND, TPL_CONFLICT, TPL_INVALID_STATE |
| `POST /third-party-logistics/channels/{channelId}/open` | `openThirdPartyChannel` | `warehouse.third-party-logistics.channels.configure` | `If-Match`; `{ idempotencyKey, reason }` | 200 `ThirdPartyChannel` | VALIDATION_FAILED, IDEMPOTENCY_KEY_REUSED, TPL_NOT_FOUND, TPL_CONFLICT, TPL_INVALID_STATE |
| `GET /third-party-logistics/mappings` | `listThirdPartyMappings` | `warehouse.third-party-logistics.mappings.read` | `partnerId?`, `kind*`, `status*` (`Active` \| `Inactive`), `page`, `pageSize` (sıra: tür, `partnerValue`) | 200 `ThirdPartyMappingPage` | VALIDATION_FAILED, TPL_INVENTORY_UNAVAILABLE |
| `POST /third-party-logistics/mappings` | `createThirdPartyMapping` | `warehouse.third-party-logistics.mappings.update` | `{ idempotencyKey, partnerId, kind, ourRef, partnerValue }` | 201 `ThirdPartyMapping` | VALIDATION_FAILED, IDEMPOTENCY_KEY_REUSED, TPL_NOT_FOUND (ortak), TPL_MAPPING_REF_UNKNOWN, TPL_MAPPING_TAKEN, TPL_INVENTORY_UNAVAILABLE |
| `POST /third-party-logistics/mappings/{mappingId}/update` | `updateThirdPartyMapping` | `warehouse.third-party-logistics.mappings.update` | `If-Match`; `{ idempotencyKey, partnerValue }` | 200 `ThirdPartyMapping` | VALIDATION_FAILED, IDEMPOTENCY_KEY_REUSED, TPL_NOT_FOUND, TPL_CONFLICT, TPL_INVALID_STATE, TPL_MAPPING_TAKEN |
| `POST /third-party-logistics/mappings/{mappingId}/deactivate` | `deactivateThirdPartyMapping` | `warehouse.third-party-logistics.mappings.update` | `If-Match`; `{ idempotencyKey }` | 200 `ThirdPartyMapping` | VALIDATION_FAILED, IDEMPOTENCY_KEY_REUSED, TPL_NOT_FOUND, TPL_CONFLICT, TPL_INVALID_STATE |

**Uç → izin (CT kararı B-1):** "Askıya al" eylemi `partners.deactivate` anahtarıdır; eşikler `settings.configure`; kanal yazmaları
`channels.configure`; eşleme yazmaları `mappings.update` (eşlemede `create` fiili yok). `settings.read` DL-1'de bildirilir, ucu yoktur
(eşikler ortak ayrıntısında `partners.read` ile okunur; ayar sayfası DL-3).

**Ortak bağlama kuralları (paket §4.1, §8.10.1, §12; AC-2, AC-3, AC-61):** iş ortağı MOD-0049-FU01'de **etkin** ve rolünde
`ThirdPartyLogistics` (bilinmeyen → 404 `TPL_NOT_FOUND`; pasif ya da rolsüz → 422 `TPL_PARTNER_NOT_3PL`; ana veriye ulaşılamadı → 503
`TPL_MDM_UNAVAILABLE`); her depo şirketin LOCATION `Warehouse` düğümü ve `operatingMode = external-integrated` (değilse 422
`TPL_WAREHOUSE_NOT_EXTERNAL`, `details.warehouseId`); altında **tam bir** etkin stoklanabilir lokasyon (sıfır ya da birden çok → 422
`TPL_WAREHOUSE_STOCK_LOCATION`, `details.warehouseId`, `details.stockLocationCount`); iş ortağı şirkette bir kez bağlanır (409
`TPL_PARTNER_ALREADY_LINKED`); bir depo aynı anda yalnız bir **etkin** ortağa bağlıdır (409 `TPL_WAREHOUSE_TAKEN`; eşzamanlı iki bağlamada tam
biri başarılı — tekil kısmi index). Askıdaki ortağın depoları serbesttir; etkinleştirme depo bu arada başka etkin ortağa bağlandıysa 409
`TPL_WAREHOUSE_TAKEN` alır.

**Kanal kuralları (paket §4.2, §8.2, §12; AC-4, AC-9):** `outboundBaseUrl` mutlak `https://` URL'sidir; kullanıcı bilgisi taşımaz; ana makine
`localhost` ya da değişmez IP ile loopback / RFC 1918 / link-local / benzeri özel adres olamaz (400 — SSRF; DNS denetimi gönderimde, DL-5).
`warehouseIds` ortağın depolarının alt kümesi değilse 400. Yeni kanal `Open`'dır; `inboundKeyId` yaratmada üretilir ve değişmez.

**Eşleme kuralları (paket §4.3, §12; AC-11; CT kararı B-8):** `Product` → SKU PRODUCT-MASTER'da var; `Warehouse` → ortağın depolarından
biri; `StockStatus` → §2 listesi; değilse 422 `TPL_MAPPING_REF_UNKNOWN`. PRODUCT-MASTER / LOCATION okunamadı → 503
`TPL_INVENTORY_UNAVAILABLE`. Pasif eşleme tekilliğe girmez ve kullanılmaz; pasifleştirilmiş eşleme yeniden etkinleştirilmez (yenisi yaratılır).

### 4.2 DL-2, DL-5…DL-8 — ön taslak (24 yönetim işlemi; paket §3; her dilimde bağlayıcı olur)

| Yöntem + yol | operationId | x-permission | Dilim |
|---|---|---|---|
| `GET /third-party-logistics/dashboard` | `getThirdPartyDashboard` | `warehouse.third-party-logistics.partners.read` | DL-2 |
| `GET /third-party-logistics/messages` | `listThirdPartyMessages` | `warehouse.third-party-logistics.messages.read` | DL-2 |
| `GET /third-party-logistics/messages/{messageId}` | `getThirdPartyMessage` | `warehouse.third-party-logistics.messages.read` | DL-2 |
| `GET /third-party-logistics/messages/{messageId}/raw` | `getThirdPartyMessageRaw` | `warehouse.third-party-logistics.raw-messages.read` | DL-2 |
| `POST /third-party-logistics/messages/held/process` | `processHeldThirdPartyMessages` | `warehouse.third-party-logistics.messages.update` | DL-2 |
| `POST /third-party-logistics/messages/{messageId}/discard` | `discardHeldThirdPartyMessage` | `warehouse.third-party-logistics.messages.update` | DL-2 |
| `GET /third-party-logistics/exceptions` | `listThirdPartyExceptions` | `warehouse.third-party-logistics.exceptions.read` | DL-2 |
| `GET /third-party-logistics/exceptions/{exceptionId}` | `getThirdPartyException` | `warehouse.third-party-logistics.exceptions.read` | DL-2 |
| `POST /third-party-logistics/exceptions/reprocess` | `reprocessThirdPartyExceptions` | `warehouse.third-party-logistics.exceptions.update` | DL-2 |
| `POST /third-party-logistics/exceptions/{exceptionId}/ignore` | `ignoreThirdPartyException` | `warehouse.third-party-logistics.exceptions.update` | DL-2 |
| `POST /third-party-logistics/exceptions/{exceptionId}/assign` | `assignThirdPartyException` | `warehouse.third-party-logistics.exceptions.update` | DL-2 |
| `POST /third-party-logistics/channels/{channelId}/secret-refs/{secretName}` | `setThirdPartyChannelSecretRef` | `warehouse.third-party-logistics.channels.configure` | DL-5 |
| `POST /third-party-logistics/channels/{channelId}/test` | `testThirdPartyChannel` | `warehouse.third-party-logistics.channels.configure` | DL-5 |
| `GET /third-party-logistics/instructions` | `listThirdPartyInstructions` | `warehouse.third-party-logistics.instructions.read` | DL-6 |
| `GET /third-party-logistics/instructions/{instructionId}` | `getThirdPartyInstruction` | `warehouse.third-party-logistics.instructions.read` | DL-6 |
| `POST /third-party-logistics/inbound-advices` | `sendInboundAdvice` | `warehouse.third-party-logistics.instructions.create` | DL-7 |
| `GET /third-party-logistics/stock-reports` | `listThirdPartyStockReports` | `warehouse.third-party-logistics.reconciliation.read` | DL-8 |
| `GET /third-party-logistics/reconciliation` | `listReconciliationLines` | `warehouse.third-party-logistics.reconciliation.read` | DL-8 |
| `GET /third-party-logistics/reconciliation/{lineId}` | `getReconciliationLine` | `warehouse.third-party-logistics.reconciliation.read` | DL-8 |
| `POST /third-party-logistics/reconciliation/{lineId}/notes` | `addReconciliationNote` | `warehouse.third-party-logistics.reconciliation.update` | DL-8 |
| `POST /third-party-logistics/reconciliation/{lineId}/investigate` | `markReconciliationInvestigating` | `warehouse.third-party-logistics.reconciliation.update` | DL-8 |
| `POST /third-party-logistics/reconciliation/{lineId}/resolve` | `resolveReconciliationLine` | `warehouse.third-party-logistics.reconciliation.update` | DL-8 |
| `GET /third-party-logistics/reconciliation/export` | `exportReconciliation` | `warehouse.third-party-logistics.reconciliation.export` | DL-8 |
| `GET /third-party-logistics/partners/{partnerId}/performance` | `getThirdPartyPerformance` | `warehouse.third-party-logistics.partners.read` | DL-8 |

Sabit kesimler (`dashboard`, `held`, `export`) parametreli yoldan önce eşleşir. `setThirdPartyChannelSecretRef` yalnız yol kesimindeki
`secretName`'i alır; gövdede `ref` ya da değer üyesi 400'dür (paket AC-39).

### 4.3 Gelen API ucu — ön taslak (DL-5; 1 işlem; JWT yok)

| Yöntem + yol | operationId | Kimlik | Dilim |
|---|---|---|---|
| `POST /third-party-logistics/inbound/{keyId}/messages` | `receiveThirdPartyMessage` | imza (izin anahtarı yok) | DL-5 |

- **Başlıklar:** `X-TPL-Timestamp` (UTC, ± 5 dk), `X-TPL-Message-Id` (tekrar anahtarı), `X-TPL-Signature` =
  HMAC-SHA256(`InboundSigningSecret`, `timestamp + "\n" + messageId + "\n" + sha256(body)`); karşılaştırma sabit süreli. Gövde ≤ 5 MB.
- **Kiracı kuralı (`X-Tenant-Id`):** kiracı ve şirket **yalnız `keyId`'nin kanalından** çözülür. İstekte `X-Tenant-Id` gelirse kiracıyı
  **belirlemez**; anahtarın kiracısından farklıysa 401, aynıysa yok sayılır. Gateway bu yolda başlık yazmaz (X-19).
- **401 gövdesizdir** (kod yok): bilinmeyen anahtar, yanlış imza, süresi geçmiş zaman, `X-Tenant-Id` uyuşmazlığı — mesaj kaydı dahil sıfır yazım.
- Başarı 202; aynı `X-TPL-Message-Id` → `Duplicate`; kapalı kanal → 409 `TPL_CHANNEL_CLOSED` (+ `Rejected` mesaj, `ChannelClosed` istisnası).

### 4.4 Giden API — ön taslak (DL-5)

Kanalın `outboundBaseUrl`'ine `POST {base}/messages` — gövde §3.5 kanonik zarfı (JSON); kimlik `ApiKey` başlığı ya da
`OAuthClientCredentials`; `Idempotency-Key` = mesaj kimliği; 5 deneme, üstel bekleme (1, 2, 4, 8, 16 dk), sonra `Failed` + `ConnectionAuth`
istisnası. Askıdaki ortak / kapalı kanal / ana veride pasif iş ortağı → `NotSent`. Özel ağ adresi gönderimde de reddedilir.

## 5. Error codes

| HTTP | Kod | Ne zaman | Dilim |
|---|---|---|---|
| 400 | `VALIDATION_FAILED` | biçim; eksik `If-Match`; gövdede / sorguda kiracı ya da şirket; gövdede sır / referans / sunucu üyesi; özel ağ adresi | DL-1 |
| 400 | `IDEMPOTENCY_KEY_REUSED` | aynı anahtar, farklı gövde | DL-1 |
| 401 | (gövdesiz) | gelen uç: anahtar, imza, zaman, `X-Tenant-Id` uyuşmazlığı | DL-5 |
| 403 | (servis geneli) | izin yok | DL-1 |
| 404 | `TPL_NOT_FOUND` | kayıt yok / başka kiracı / başka şirket; bilinmeyen iş ortağı | DL-1 |
| 409 | `TPL_CONFLICT` | bayat `If-Match` | DL-1 |
| 409 | `TPL_INVALID_STATE` | durum makinesi geçişe izin vermiyor (`details.status`) | DL-1 |
| 409 | `TPL_PARTNER_ALREADY_LINKED` | iş ortağı şirkette zaten bağlı | DL-1 |
| 409 | `TPL_WAREHOUSE_TAKEN` | depo başka etkin ortağa bağlı | DL-1 |
| 409 | `TPL_CHANNEL_NAME_TAKEN` | ortakta aynı adlı kanal var | DL-1 |
| 409 | `TPL_MAPPING_TAKEN` | etkin eşleme tekilliği (iki yön) | DL-1 |
| 409 | `TPL_CHANNEL_CLOSED` | kapalı kanala gelen mesaj | DL-5 |
| 422 | `TPL_PARTNER_NOT_3PL` | iş ortağı etkin değil ya da rolü yok | DL-1 |
| 422 | `TPL_WAREHOUSE_NOT_EXTERNAL` | depo şirketin `external-integrated` deposu değil | DL-1 |
| 422 | `TPL_WAREHOUSE_STOCK_LOCATION` | depoda sıfır ya da birden çok etkin stoklanabilir lokasyon | DL-1 |
| 422 | `TPL_CHANNEL_TYPE_NOT_ENABLED` | v1.0'da `File` / `Edi` kanal yaratma | DL-1 |
| 422 | `TPL_MAPPING_REF_UNKNOWN` | eşlemenin `ourRef`'i bilinmiyor | DL-1 |
| 422 | `TPL_PARTNER_MASTER_INACTIVE`, `TPL_BULK_LIMIT`, `TPL_BULK_MIXED`, `TPL_PARTNER_SUSPENDED`, `TPL_HELD_EXPIRED`, `TPL_OUT_OF_ORDER_UNCONFIRMED`, `TPL_SECRET_NAME_INVALID` | paket §8.15 | DL-2…DL-5 |
| 503 | `TPL_MDM_UNAVAILABLE` | iş ortağı ana verisine ulaşılamadı | DL-1 |
| 503 | `TPL_INVENTORY_UNAVAILABLE` | depo (Mongo) / LOCATION / PRODUCT-MASTER okunamadı ya da yazılamadı; hiçbir şey yazılmaz | DL-1 |
| 503 | `TPL_SECRET_UNRESOLVED` | sır referansı çözülmedi | DL-5 |

## 6. Durum makineleri (paket §8.2)

- **Ortak:** `Active` ⇄ `Suspended`; iki geçiş de gerekçe ister (10..500). Aynı duruma geçiş → 409 `TPL_INVALID_STATE`. Silme yok.
- **Kanal:** `Open` ⇄ `Closed`; iki geçiş de gerekçe ister (M-16). Aynı duruma geçiş → 409. Sağlık okumada hesaplanır (DL-2).
- **Eşleme:** `Active` → `Inactive` (son durum); pasif eşlemede düzenleme / pasifleştirme → 409.

## 7. v1.1 ekleri (bilgi — DL-10, DL-11; bu sürümde uygulanmaz)

- **Dosya (SFTP, CSV / XML):** düzenler §3.5 kanonik zarfının düzleştirilmiş biçimidir (satır başına bir kayıt; başlık alanları her satırda
  yinelenir). Ana makine anahtarı parmak izi zorunlu; dosya adı + sha256 tekrar anahtarı; giden dosya `.tmp` + yeniden adlandırma.
- **EDI eşleme tablosu (Q-3):**

  | Kanonik tür | EDIFACT | X12 |
  |---|---|---|
  | `ShipmentInstruction` | INSDES | 940 |
  | `InboundAdvice` | DESADV (giden) | 943 |
  | `ShipmentConfirmation` | DESADV (gelen) | 945 |
  | `ReceiptConfirmation` | RECADV | 944 |
  | `InventoryReport` | INVRPT | 846 |
  | `Unsupported` | INVOIC vb. | 210 / 810 vb. |

  Taşıma yalnız SFTP (Q-2); X12 856 kullanılmaz; CONTRL / 997 gönderilmez.

## 8. Merkezi denetim (paket §8.12, §21)

DL-1'in 12 yazma komutu `ICentralAuditDeclaration` taşır (yol b; `SourceModule = THIRD-PARTY-LOGISTICS`): başarılı ve yazan komut 1 kayıt,
replay 0, başarısız 0. Merkezi kayıt gövde taşımaz (AUD-001 §3: varlığı adlandırır, verisini kopyalamaz) — askı / etkinleştirme / kanal
açma-kapama **gerekçesi** kaydın kendi `statusReason` üyesindedir.

## 9. CT'ye açık noktalar ve düzeltme önerileri (paketle çelişki değil)

1. **404 kodu.** Paket §8.15 404 satırında kod adı vermiyor ("—"); servisin `Error` zarfı `code` ister. Taslak `TPL_NOT_FOUND` adını
   kullanır (emsal `BARCODE_DEVICE_NOT_FOUND`).
2. **`TPL_CHANNEL_NAME_TAKEN` ve `TPL_MAPPING_REF_UNKNOWN`** paket §8.15 listesinde yok; kanal adı tekilliği (§4.9) ve eşleme `ourRef`
   doğrulaması (§12, B-8) için eklendi. CT başka ad seçerse yalnız sabit değişir.
3. **`VALIDATION_FAILED`.** Paket §8.15 bu adı verir; InventoryService'in ortak doğrulama davranışı `INVALID_REQUEST` üretir
   (`InventoryErrorCodes`, MOD-0173). MOD-0179 ortak dosyaya dokunmadan kendi controller tabanında 400 biçim hatalarını `VALIDATION_FAILED`
   olarak yazar.
4. **Depo bilinmiyor / başka şirketin** durumu 404 değil 422 `TPL_WAREHOUSE_NOT_EXTERNAL`'dır (gövdedeki bir başvuru; varlık sızdırmaz).
5. **`responsibleUserId`** boş olmayan UUID olarak doğrulanır; Auth okuması yoktur (B-6). Ad gövdeden (`responsibleUserName?`) ya da
   sorumlu çağıranın kendisiyse token'dan gelir.
6. **Merkezi kayıtta gerekçe** (paket §21 "Status, gerekçe"): BL-501 kaydı gövde taşımadığı için gerekçe varlıkta tutulur (§8).
7. **Ortağın deposu çıkarılırken** o depoyu kullanan kanal / eşleme denetlenmez (DL-1); DL-2 sağlık hesabı ya da ayrı kural CT kararı.
8. **Liste öğesinde `displayName` yok** (ana veri okuması yalnız tek kayıtta); DL-3 ekranı ad isterse DL-4 istemcisinin toplu okumasıyla eklenir.
