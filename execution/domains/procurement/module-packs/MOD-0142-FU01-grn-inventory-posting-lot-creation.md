---
id: MOD-0142-FU01
name: GRN Inventory Posting and Lot Creation
domain: procurement
service: Diten.ProcurementService
shell: tenant
golden_reference: compact
data_mode: server
entity_base: EntityBase
status: draft
approval_status: pending
revision: "r2 (2026-11-25) — sahip kararları S-1, S-2, S-5 (Beste; docs/records/decisions/2026-11/mod-0142-fu01-owner-decisions-01.md) işlendi: S-1 = Evet (kullanıcı token'ı, Gateway üzerinden; GRN rolüne inventory.movements.create, trace.lots.create, trace.lots.read), S-2 = A (kesin rette bu denemede yazılmış satırlar aynı akışta REVERSAL ile hemen geri alınır; GRN Posted olmaz), S-5 = konum zorunlu ve şirketin LOCATION kayıtlarından seçilir (Web seçici + API'de LOCATION doğrulaması; yeni AC-18, AC-19; seçici ve doğrulama kullanıcı token'ıyla yapıldığından GRN rolüne inventory.locations.read de gerekir). Dilim tablosunun pack_readiness R1 ENGEL'leri (bölüm adları) giderildi. S-3, S-4, S-6…S-12 açık. r1 (9eb3c649a, LF sha256 d6a16816…) incelenmedi, onaylanmadı ve r2 ile yer değiştirir. r1 (2026-11-25) — ilk taslak."
owner: procurement / merkez (Beste) — MVP-2 sahibi; geliştirme merkezi ekip
approver: Beste (MVP-2 sahibi)
risk: HIGH
branch: feature/procurement/mod-0142-fu01-grn-inventory-posting (henüz açılmadı)
started: 2026-11-25
target: TBD
form_field_count: 12
parent: MOD-0142
---

# MOD-0142-FU01 — Mal kabul (GRN) → Inventory gerçek stok kaydı + lot açma

> **Taslak — kod yetkisi yok.** `status: draft`, `approval_status: pending`. Kod; bu sürümün bağımsız incelemesi (CT-APR-02),
> onay satırı (CT-APR-01, yüksek risk: entegrasyon + izin + sözleşme) ve Bölüm 23'teki açık soruların DL-1'i bekletenleri
> kapandıktan sonra, dilim sırasıyla yazılır. Sahip Beste "açalım" dedi (2026-11-25); geliştirme merkezi ekipte, Cihan
> beklenmiyor.
>
> **Revizyon r2 (2026-11-25) — taslak, onay bekliyor.** Beste S-1, S-2 ve S-5'i cevapladı
> (`docs/records/decisions/2026-11/mod-0142-fu01-owner-decisions-01.md`): **S-1 = Evet** (kullanıcı token'ı; Bölüm 14),
> **S-2 = A** (kesin rette hemen geri alma; Bölüm 8.2 adım 5), **S-5 = konum zorunlu ve LOCATION listesinden seçilir** (Web seçici
> + API doğrulaması; Bölüm 8.2 adım 2a, 11, 12, AC-18, AC-19). S-3, S-4, S-6…S-12 açık kalır; DL-1'i bekleten açık sorular S-3 ve
> S-4'tür. r2 ölçümleri bu çalışma ağacının HEAD'inde (`32ce7df6c`) alındı; değişikliklerin listesi "Değişiklik günlüğü"ndedir.
>
> **Ölçüm tabanı:** `origin/main` `22d30cc75` (2026-11-25 fetch; #459 MOD-0140 DL-3 dahil). Bütün `yol:satır` atıfları bu
> commit'tedir. Paketi yazan çalışma ağacının HEAD'i (`103c6b2fe`) main'de olmayan belge commit'leri taşıyor; kod atıflarının
> hiçbiri o farka düşmüyor (Procurement domain dosyaları iki uçta aynı).
>
> **Ana paket (MOD-0142) bu işi açıkça erteledi:** `MOD-0142-receiving-grn.md:87` ("mock şimdi, gerçek 0173 sonra; GRN kodu
> değişmez"), `:143` (mock/gerçek), `:174` (progressive integration), `:181` ("mock→gerçek geçiş doğrulaması → integration smoke
> follow-up"). Bu FU o ertelemenin karşılığıdır. Ölçüm, ana paketin "GRN kodu değişmez" varsayımının **tutmadığını** gösterdi
> (Bölüm 1.1): gerçek INVENTORY/TRACE sözleşmesiyle çalışmak için GRN el kodunda da değişiklik gerekir.

## 0. Kimlik ve keşif (DCP-002)

### 0.1 Kimlik ön kontrolü

- `python .antigravity/scripts/verify_module_id.py . --check-id MOD-0142-FU01 --name "GRN Inventory Posting and Lot Creation" --parent MOD-0142`
  → `OK  MOD-0142-FU01: proven against Blueprint/registry.` (çıkış 0, 2026-11-25). Ebeveyn `MOD-0142 Receiving (GRN)`
  Blueprint'te ve registry'de (`module-id-registry.md:355`); `--check-id MOD-0142 --name "Receiving (GRN)"` de çıkış 0.
- `MOD-0142-FU*` hiçbir yerde yok: `git grep "MOD-0142-FU" origin/main` boş; çalışma ağacında `execution/` + `docs/` boş;
  yerel/uzak ref adlarında `0142|grn` yok. Kimlik **uydurulmadı**: yeni modül değil, MOD-0142'nin takip paketi (yeni SoR
  nesnesi yok, yeni servis yok, yeni rota yok).
- Registry satırı henüz yok → CT adımı (Bölüm 24, C-1). Bu paket registry'yi değiştirmez.

### 0.2 Keşif çıktısı ve bulgu kararları

Komut: `python .antigravity/scripts/verify_module_id.py . --discover "<sorgu>"` (araç sha256 `ae87a566…b51a`, depo HEAD
`103c6b2fe`, origin/main `22d30cc75`, 568 ref, Blueprint 8.8 1005 satır, registry 287 satır).

| Sorgu | Çıkış | rapor-sha256 | Bulgular |
|---|---|---|---|
| `goods receipt inventory posting` | 3 (inceleme gerekli) | `1cb12daa9c6d6376ce9f68a37a2296578dfe2e7ad5abb082928a2e76ab0cdc00` | sor 1, gateway 1 |
| `GRN lot` | 3 (inceleme gerekli) | `306b20414170bfc2be264e8ea5eae1c2dc0b8ccfdc7bfdaa878e14a3007e0f72` | gateway 1 |
| `inventory posting` | 3 (inceleme gerekli) | `4436d6cd07cefa0f1bc9cb97d065e46bb26e6fcfbab290698cdfa27bbb14ae64` | gateway 1 |
| `receipt lot creation` | 0 (eşleşme yok) | `280d37fa7542d42be95c910e51b06e5614165e8e299279c32fc639f8099d157e` | — |

Her bulgu için karar:

| # | Bulgu | Karar | Gerekçe |
|---|---|---|---|
| K-1 | `BULGU sor: 'goods receipts' sahibi MOD-0142 (Receiving (GRN))` | **Mükerrer değil** — bu FU'nun ebeveyni | SoR nesnesi (goods receipts) MOD-0142'de kalır; FU yeni SoR nesnesi açmaz, yalnız ebeveynin mevcut `RecordGrn`/`ReverseGrn` akışını gerçek tüketiciye bağlar. Açıklama türü: onaylı ebeveyn–takip ilişkisi. |
| K-2 | `BULGU gateway: 'inventory' → servis port(lar)ı 5067` (iki sorguda) | **Mükerrer değil** — üretici–tüketici | `/api/inventory` (`ocelot.json:890`) ve `/api/inventory/{everything}` (`:907`, GET/POST/OPTIONS `:908-912`) MOD-0173'ün rotası; GRN yalnız `postMovement` tüketir. Yeni rota yok, rota değişikliği yok. |
| K-3 | `BULGU gateway: 'grn' → servis port(lar)ı 5065` | **Mükerrer değil** — ebeveynin kendi rotası | `/api/grn` MOD-0142'nin mevcut rotası; FU yeni uç açmaz. |
| K-4 | `blueprint 0 · registry 0 · paket 0 · görev 0` (dört sorguda) | Çakışma yok | Ne Blueprint'te ayrı bir "GRN posting" yeteneği, ne registry'de, ne bir dalda/pakette, ne kayıtlı CT kuyruklarında aynı iş var. |
| K-5 | Keşfin dışında okunan ilgili iş: TRACE `createLot` özeti "Lot oluştur (GR sırasında 0142 çağırır)" (`trace.openapi.yaml:82`); SupplyChain `InventoryMovementClient` (MOD-0183, `InventoryMovementClient.cs:10-28`) | **Mükerrer değil** | TRACE ucu bu tüketici için tasarlanmış üretici; SCE istemcisi başka modülün (sevkiyat çıkışı) istemcisi — **emsal** olarak alınır, paylaşılmaz (servisler arası iç tip paylaşımı yok). |

**Kısmi inceleme (aracın kendi EKSİK satırları):** bu makinede olmayan ya da son fetch'ten sonra itilen dallar, commit edilmemiş
ya da başka makinedeki işler, kayıtlı olmayan görev kaynakları (sohbetler, notlar) görülmedi; paketlerin iş kapsamı okunmadı
(dosya adı + künye id). Araç "son fetch: 2026-11-20T13:06" yazdı; fetch 2026-11-25'te koştu, origin/main `22d30cc75`'e ilerledi
(araç FETCH_HEAD zamanını okuyor). Blueprint ve registry çalışma ağacından (HEAD) okundu; registry'nin HEAD↔main farkı yalnız
MOD-0193 ve MOD-0040 satırları (bu işle ilgisiz).

### 0.3 XMC-001 tablosu

| Yol | Sahip | Bu FU ne yapar | İzin |
|---|---|---|---|
| `services/Diten.ProcurementService/**` (Grn, Common, Infrastructure, Api `Program.cs`/appsettings, Persistence DI, testler) | MOD-0142 — merkez (Beste, MVP-2) | kod (DL-1, DL-2) | kendi modülü. `Persistence/DependencyInjection.cs`, `Program.cs`, `ProcurementApiFactory.cs` MOD-0140 ile **paylaşılan** dosyalar → aynı servis, aynı sahip; değişiklik yalnız INVENTORY/TRACE kayıt satırları, MOD-0140 satırlarına dokunulmaz |
| `docs/analysis/contracts/grn-event.openapi.yaml` | MOD-0142 (OWNED-FROZEN v1) | additive 1.1.0 (Bölüm 15.1) | sahip onayı (Beste) — Bölüm 23 S-3 |
| `frontend/Diten.Web/Controllers/GrnController.cs`, `Views/Procurement/Grn/**`, `Resources/Views/Procurement/Grn/**`, `Models/Procurement/Grn/**` | MOD-0142 ekranı | kod (DL-3) | kendi ekranı |
| `services/Diten.InventoryService/**` (MOD-0173 INVENTORY + MOD-0174 TRACE) | merkez (bizim) | **kod değişikliği YOK** — yalnız tüketim | gerekmez |
| `docs/analysis/contracts/inventory-bundle.openapi.yaml` (1.8.0 FROZEN), `trace.openapi.yaml` (1.4.0 FROZEN), `location.openapi.yaml` (1.1.0 FROZEN, MOD-0173-FU02; r2, S-5) | MOD-0173 / MOD-0174 / MOD-0173-FU02 | değişiklik yok — yalnız tüketim | — |
| `gateway/Diten.ApiGateway/ocelot.json` | `integration-agent` | değişiklik yok (`:890`, `:907`, `:924`, `:942`, `:960`, `:978` + mevcut `/api/grn`) | — |
| `services/Diten.MdmService/**`, `services/Diten.AuthService/**` | MDM / Auth sahipleri | **yok** — servis token'ı yok (Bölüm 14, S-1 kararı), izinler kiracı rol yapılandırması | — |
| `services/Diten.SupplyChainService/**` (`InventoryMovementClient`) | MVP-5/MVP-6 | dokunulmaz — yalnız emsal | — |
| `tests/architecture/audit-ledger/Diten.ProcurementService.md` | Control Tower | "Bilinen borç"tan dört GRN satırı çıkar (Bölüm 21) | CT adımı C-4 |

## 1. Module Summary

MOD-0142 GRN bugün INVENTORY'ye **mock** ile post ediyor: `Persistence/DependencyInjection.cs:74-78`
`services.AddSingleton<IInventoryPostingClient, MockInventoryPostingClient>()` (görevde verilen `:61` atfı eskimiş; `:61` artık
MOD-0140 tedarikçi deposu seçimi). Mock deterministik `txn-…`/`lot-…` üretir (`IInventoryPostingClient.cs:56-72`), stok hiçbir
yerde artmaz. Bu FU, GRN kaydını **gerçek** MOD-0173 INVENTORY `postMovement` ve MOD-0174 TRACE `createLot` uçlarına Gateway
(5000) üzerinden, kullanıcının kendi token'ıyla bağlar; lotlu SKU'da önce lot açılır, hareket gerçek `lotId` ile post edilir.
Mal kabul konumu zorunludur ve şirketin LOCATION kayıtlarından seçilir; API konumu hiçbir yukarı akış yazımından önce LOCATION'da
doğrular (S-5 kararı, r2). Kesin rette o denemede yazılmış satırlar hemen geri alınır, GRN `Posted` olmaz (S-2 kararı, r2).
Hedef kullanıcı: depo/mal kabul operatörü. Kazanç: mal kabul sonrası stok MOD-0173 bakiyesinde gerçekten görünür (G2A golden
flow'un GRN→0173 segmenti, E5).

### 1.1 Ölçülen boşluklar (gerçek uçla çalışmayı engelleyen)

| # | Ölçüm | Sonuç gerçek uçta |
|---|---|---|
| B-1 | `RecordGrnHandler.cs:117-135` her satırı `PostMovementAsync` ile post ediyor; `try/catch` yok, dönüş yalnız `InventoryMovementResult(TransactionId, LotId, IdempotentReplay)` (`IInventoryPostingClient.cs:31-34`) — ret/erişilemezlik ifade edilemiyor | INVENTORY 422/503 → istisna → 500; satır 0 post edilmiş, satır 1 düşmüşse stok kısmen artmış, GRN hiç yazılmamış |
| B-2 | Satır anahtarı `{key}#{i}` (`:118`, `:188-189`) kararlı; ama `GrnId` (`:98`, `:184-185`) ve `receivedAt` (`:101`) **her denemede yeniden üretiliyor** | INVENTORY parmak izi `documentGroupId`, `sourceDocumentId`, `transactionDate`, `postingDate` içerir (`RequestFingerprint.cs:21,39,42-43`); aynı anahtarla farklı gövde → **400 `IDEMPOTENCY_KEY_REUSED`** (`InternalMovementPostingService.cs:342-347`). Yani yarıda kalan GRN'i aynı anahtarla tekrar göndermek bugünkü kodla mümkün değil |
| B-3 | İstek kaydı `LotNumber` taşıyor (`IInventoryPostingClient.cs:19`); INVENTORY `lotId` ister (`PostMovementCommand.cs:35`; şema `inventory-bundle.openapi.yaml:413`) | Lotlu SKU → 422 `LOT_REQUIRED` (`InventoryErrorCodes.cs:34`); uydurma id → 422 `UNKNOWN_LOT` (`:47`). Önce TRACE `createLot` gerekir |
| B-4 | İstek kaydı `WarehouseId/LocationId` (`:15-16`); INVENTORY giriş hareketi `toWarehouseId` **ve** `toLocationId` ister (`MovementDirectionRules.cs:56-61`); GRN `locationId` nullable (`grn-event.openapi.yaml:81`) | Konumsuz GRN → INVENTORY 400 `INVALID_REQUEST` |
| B-5 | `ReverseGrnHandler.cs:57-75` REVERSAL'ı `sourceModule=MOD-0142`, `sourceType=GOODS_RECEIPT`, `sourceDocumentId=GrnId`, depo/konum/lot/seri dolu gönderiyor | INVENTORY REVERSAL zarfı `sourceModule=MOD-0173`, `sourceType=REVERSAL`, `sourceDocumentId=<orijinal transactionId UUID>` ister (`ReversalRules.cs:7-34`), yön ve lot/seri **gönderilmez** (`MovementDirectionRules.cs:109-112`, `MovementRequestParser.cs:125-126`) → bugünkü ters kayıt gerçek uçta **400** |
| B-6 | `transactionDate`/`postingDate` zorunlu (`inventory-bundle.openapi.yaml:398`); istek kaydında yok | 400 |
| B-7 | Web her POST'ta yeni anahtar üretiyor (`frontend/Diten.Web/Controllers/GrnController.cs:313-319`) | 503 sonrası kullanıcı tekrar kaydederse yeni GRN açılır; yarıda kalan Draft sahipsiz kalır |
| B-8 | GRN-EVENT `recordGrn` yalnız 201/422 bildiriyor (`grn-event.openapi.yaml:32-46`) | 503/409/403 sözleşmede yok → additive 1.1.0 gerekir (Bölüm 15.1) |
| B-9 | `DeleteGrnHandler.cs:30-34` ve `BulkDeleteGrnHandler.cs:38` her Draft'ı siler | Satırları kısmen post edilmiş Draft silinirse stok sahipsiz kalır |

## 2. Ownership and Boundaries

- **In-scope:** GRN→INVENTORY ve GRN→TRACE gerçek HTTP istemcileri; `Inventory:Mode` anahtarı; Draft-önce kayıt + kaldığı yerden
  devam + telafi (Bölüm 8.2 durum makinesi); hata eşlemesi; REVERSAL zarfı; GRN-EVENT 1.1.0 additive; Web'de anahtarın
  tekrar gönderimde korunması ve yeni hata kodlarının 7 dilde gösterimi; dört GRN komutunun merkezi denetim işareti;
  **(r2, S-5)** depo ve konumun şirketin LOCATION kayıtlarından seçilmesi (Web seçici) ve API'de konumun LOCATION'da doğrulanması.
- **Out-of-scope:** INVENTORY/TRACE/LOCATION kodu ya da sözleşmesi (değişmez); servis token'ı (MOD-0033-FU02; S-1 kararı: kullanıcı
  token'ı); depo varsayılan mal kabul konumu (FU02 adayı) ve konum ana verisi yönetimi (MOD-0173-FU02'nin ekranı);
  `SUPPLIER_RETURN` (iade iş akışı); üretim/son kullanma tarihi
  ve tedarikçi lotu alanları (S-6); `SkuLevel=Item` (S-7); `GoodsReceived` olayının gerçek event bus'a yayını (ana paket);
  PRODUCT-MASTER gerçek doğrulayıcısı (`PermissiveProductReferenceValidator`, `Persistence/DependencyInjection.cs:70-72` —
  INVENTORY zaten fail-closed doğruluyor, ayrı iş).
- **Shadow stock yasağı korunur:** GRN yalnız dönen `transactionId`/`lotId` referanslarını saklar; bakiye INVENTORY'dedir.

## 3. Owned Objects

- **Entity (mevcut, additive alanlar):** `GoodsReceipt` (+ `RequestFingerprint`, `PostingState`, `PostingAttempt`,
  `ReverseStartedAt`), `GrnLine` (+ `PostedAttempt`, `ReversalTransactionId`, `CompensationTransactionId`).
- **Commands (mevcut, davranışı değişir):** `RecordGrnCommand`, `ReverseGrnCommand`, `DeleteGrnCommand`, `BulkDeleteGrnCommand`.
  **Yeni komut yok.**
- **Queries:** değişmez (`GetGrnList`, `GetGrnById`; Draft zaten listede görünür).
- **Seam'ler (Application/Common):** `IInventoryPostingClient` (sonuç türü genişler: `InventoryCallOutcome`), yeni `ITraceLotClient`
  (`CreateOrResolveLotAsync`), yeni `ILocationReferenceClient` (`ValidateReceivingLocationAsync`; r2, S-5).
- **Uygulamalar:** `HttpInventoryPostingClient`, `HttpTraceLotClient`, `HttpLocationReferenceClient` (Infrastructure);
  `MockInventoryPostingClient`, `MockTraceLotClient`, `MockLocationReferenceClient` (yalnız `Testing` ortamında seçilebilir).
- **Web seçici proxy'leri (r2, S-5; servis ucu değil):** `GrnController` içinde `GET Grn/api/warehouses?search=` ve
  `GET Grn/api/locations?parentId=&search=` — Gateway `/api/locations/search`'e kullanıcı token'ıyla gider (emsal
  `SupplyChainShipmentsController.cs:234-251`, `:698-710`).
- **Servis:** `GrnInventoryPostingService` (Application/Features/Grn/Services) — lot + hareket + telafi orkestrasyonu; handler
  yalnız kurar, çağırır, kaydeder (handler-design).
- **API uçları:** değişmez (`POST /api/grn`, `POST /api/grn/{grnId}/reverse`, `DELETE /api/grn/{grnId}`, `DELETE /api/grn/bulk`).
- **İzinler:** yeni GRN izni yok. Tüketilen izinler Bölüm 14.

## 4. Entity Fields

| Alan | Tür | Kural | Index |
|---|---|---|---|
| GoodsReceipt.RequestFingerprint | string (SHA-256 hex) | Draft yazılırken istek gövdesinden (normalize: trim, Decimal kanonik) hesaplanır; aynı anahtarla farklı gövde → 409 `IDEMPOTENCY_KEY_REUSED` | — |
| GoodsReceipt.PostingState | enum(NotStarted, InProgress, Uncertain, CompensationPending, Compensated, Completed) | Bölüm 8.2; `Status=Posted` ⇔ `Completed` | — |
| GoodsReceipt.PostingAttempt | int ≥ 1 | yalnız kesin ret + tamamlanmış telafiden sonra artar | — |
| GoodsReceipt.ReverseStartedAt | DateTimeOffset? | ters kaydın ilk denemesinde yazılır; REVERSAL `transactionDate`/`postingDate` buradan (kararlı parmak izi) | — |
| GrnLine.PostedAttempt | int? | satır hangi denemede post edildi | — |
| GrnLine.CompensationTransactionId | string? | telafi REVERSAL'ının id'si | — |
| GrnLine.ReversalTransactionId | string? | `ReverseGrn` REVERSAL'ının id'si (satır satır kalıcı) | — |
| GoodsReceipt.GrnId / ReceivedAt | (mevcut) | **Draft'ta bir kez** üretilir; devam eden denemeler aynı değeri kullanır (B-2) | (mevcut) |
| GrnLine.LotId / InventoryTransactionId | (mevcut) | gerçek TRACE `lotId` / INVENTORY `transactionId` | — |

`form_field_count: 12` ana paketten (`MOD-0142-receiving-grn.md:68`); bu FU forma kullanıcı alanı eklemez (anahtar gizli teknik
alan). Mongo: yeni alanlar additive, mevcut belgeler `PostingState` yokken `Status`'tan türetilir (Posted→Completed,
Draft→NotStarted); taşıma betiği yok.

## 5. Repo Scope

**DL-1 / DL-2 (backend):**
- `services/Diten.ProcurementService/src/Diten.ProcurementService.Application/Common/IInventoryPostingClient.cs` (sözleşme
  kaydı + sonuç türü; Mock aynı dosyada kalabilir ya da `MockInventoryPostingClient.cs`'e ayrılır)
- `…Application/Common/ITraceLotClient.cs` (yeni) + `MockTraceLotClient`
- `…Application/Common/ILocationReferenceClient.cs` (yeni, r2 — S-5) + `MockLocationReferenceClient`
- `…Application/Features/Grn/Validators/RecordGrnValidator.cs` (`LocationId` boş olamaz; r2 — S-5)
- `…Application/Features/Grn/Services/GrnInventoryPostingService.cs` (yeni)
- `…Application/Features/Grn/Handlers/CommandHandlers/{RecordGrn,ReverseGrn,DeleteGrn,BulkDeleteGrn}Handler.cs`
- `…Application/Features/Grn/Commands/{RecordGrn,ReverseGrn,DeleteGrn,BulkDeleteGrn}Command.cs` (merkezi denetim bildirimi)
- `…Application/Features/Grn/GrnModels.cs` (REVERSAL zarf sabitleri, hata kodları)
- `…Domain/Entities/GoodsReceipt.cs` (additive alanlar)
- `…Persistence/DependencyInjection.cs` (yalnız `:74-78` Mock kaydı kaldırılır), `…Persistence/Repositories/GrnRepository.cs`
  (merkezi denetim enlist), `…Persistence/GrnIndexConfiguration.cs` (gerekirse)
- `…Infrastructure/Clients/HttpInventoryPostingClient.cs`, `…Infrastructure/Clients/HttpTraceLotClient.cs`,
  `…Infrastructure/Clients/HttpLocationReferenceClient.cs` (yeni, r2 — S-5),
  `…Infrastructure/Clients/InventoryModeRegistration.cs` (yeni), `…Infrastructure/DependencyInjection.cs`
- `…Api/Program.cs` (`AddHttpClient` + zaman aşımı), `…Api/appsettings.json`, `…Api/appsettings.Development.json`
- `docs/analysis/contracts/grn-event.openapi.yaml` (1.1.0 additive — sahip onayından sonra)
- Testler: `services/Diten.ProcurementService/tests/Diten.ProcurementService.Api.Tests/Grn/**`,
  `…/TestInfrastructure/ProcurementApiFactory.cs` (yalnız `Inventory:Mode=Mock` ayarı)

**DL-3 (Web):** `frontend/Diten.Web/Controllers/GrnController.cs` (r2: iki seçici proxy eylemi), `Models/Procurement/Grn/GrnViewModels.cs`
(r2: `LocationId` zorunlu; seçili depo / konumun görünen kod ve adı geri çizim için), `Views/Procurement/Grn/{Create,_Form}.cshtml`,
`wwwroot/assets/js/Procurement/Grn/form.js` (r2: depo ve konum seçicisi; emsal `wwwroot/assets/js/SupplyChain/Shipments/create.js`),
`Resources/Views/Procurement/Grn/GrnIndex.{en,tr,fr,es,zh,ar,ru}.resx`.
Liste ekranı dosyaları (`Index.cshtml`, `_DataTable.cshtml`, `_Filter.cshtml`, `index.js`) **dokunulmaz** (BL-440 tetiklenmez).

## 6. Protected Paths

- `.antigravity/**`
- `services/Diten.InventoryService/**`, `services/Diten.SupplyChainService/**`, `services/Diten.MdmService/**`,
  `services/Diten.AuthService/**` ve diğer domain servisleri
- `docs/analysis/contracts/inventory-bundle.openapi.yaml`, `trace.openapi.yaml`, `product-master-bundle.openapi.yaml`,
  `location.openapi.yaml` (CONSUMED — K16)
- `gateway/Diten.ApiGateway/**/ocelot.json` (değişiklik gerekmiyor)
- `frontend/Diten.Web/Views/Archive/**`, `Views/Shared/_Layout.cshtml`
- `execution/registries/**` (CT adımı)

## 7. Dependencies

- **INVENTORY-BUNDLE 1.8.0 FROZEN** (`inventory-bundle.openapi.yaml:9-10`): `POST /api/inventory/movements`
  (`InventoryController.cs:19,27-28`, `[HasPermission("inventory.movements.create")]`; `InventoryPermissions.cs:14`). Yanıtlar
  201 yeni / 200 replay / 400 / 403 / 422 / 503 (`inventory-bundle.openapi.yaml:97-137`). Doğrulama okumaları `GET balance`
  (`InventoryController.cs:92-93`), `GET transactions` (`:109-110`), izin `inventory.stock.read` (`InventoryPermissions.cs:12`).
- **TRACE-BUNDLE 1.4.0 FROZEN** (`trace.openapi.yaml:8-9`): `POST /api/trace/lots` (`TraceController.cs:28,61-67`,
  `trace.lots.create` — `TracePermissions.cs:12`); 201 / 200 replay / 400 / 409 `LOT_ALREADY_EXISTS` / 422 / 503
  (`trace.openapi.yaml:80-104`). 409 **lotId döndürmez** (`CreateLotHandler.cs:216-233`) → mevcut lotu bulmak için
  `GET /api/trace/lots?skuId&skuLevel&q` (`TraceController.cs:43-59`, `trace.lots.read` — `TracePermissions.cs:10`).
  Yeni lot `Draft` doğar ve `Draft` stok alabilir (`LotStatusRules.cs:31`).
- **LOCATION 1.1.0 FROZEN (r2, S-5)** (`location.openapi.yaml:8-11`, sahip MOD-0173-FU02, Inventory 5067): API doğrulaması
  `GET /api/locations/{id}` (getLocation, `LocationsController.cs:35-38`) ve `GET /api/locations/{id}/path` (getLocationPath,
  `:49-52`); Web seçicisi `GET /api/locations/search` (searchLocations, `:110-111`; `type`, `status`, `parentId`, `search`,
  `pageSize ≤ 200` — `location.openapi.yaml:105-125`). Hepsi `inventory.locations.read` (`InventoryPermissions.cs:20`).
  INVENTORY giriş hareketi aynı kuralı ayrıca uygular: konum var, `Active`, `isStockable`, çağıranın LE'si ve yolu `toWarehouseId`
  deposunu içerir; değilse 422 `UNKNOWN_LOCATION` (`MovementMasterDataValidator.cs:308-339`).
- **Gateway:** `/api/inventory/{everything}` (`ocelot.json:907`, POST var), `/api/trace/{everything}` (`:978`, POST var),
  `/api/locations` ve `/api/locations/{everything}` (`:924`, `:942`, GET var; r2).
- **Emsal:** `services/Diten.SupplyChainService/src/Diten.SupplyChainService.Infrastructure/Features/Shipments/InventoryMovementClient.cs:10-28`
  (kullanıcı token'ı + `Idempotency-Key` + `X-Legal-Entity-Id` + `X-Correlation-Id`, Gateway), sonuç sınıflaması `:36-55`;
  kayıt `Diten.SupplyChainService.Api/Program.cs:94-97`; ayar `appsettings.Development.json:11-13`
  (`Inventory:ReferenceBaseUrl = http://127.0.0.1:5000/`).
- **Merkezi denetim:** Procurement'ta yol `b` kabul edilmiş (`tests/architecture/audit-ledger/Diten.ProcurementService.md:12`;
  `Program.cs:39` `AddCentralAudit<ProcurementCentralAuditScope>(…, RequireEnlistment = true)`). Engel yok.
- **Rol yapılandırması (kod değil):** GRN kullanıcısının kiracı rolünde Bölüm 14'teki izinler (C-5).
- **Çalışan filo (yalnız DL-4):** Gateway 5000, Procurement 5065, Inventory 5067, Auth, MDM (INVENTORY ürün/konum/LE okur).

## 8. Runtime Constraints

### 8.1 Anahtar ve ayarlar

- `Inventory:Mode` = `Http` | `Mock`. Yok → `Http`. Tanınmayan değer → açılış durur (MOD-0140 `Suppliers:Model` deseni,
  `Persistence/DependencyInjection.cs:44-46`). `Mock` yalnız `IHostEnvironment.EnvironmentName == "Testing"` iken kabul edilir
  (test fabrikası `ProcurementApiFactory.cs:50` bunu kurar); başka ortamda `Mock` → açılış durur. Mode INVENTORY, TRACE ve
  LOCATION istemcilerini birlikte seçer (LOCATION: r2).
- `Inventory:ReferenceBaseUrl`: `appsettings.json` `http://localhost:5000/`, `appsettings.Development.json`
  `http://127.0.0.1:5000/` (Gateway; servis portu 5067'ye doğrudan gidilmez). `Http` modunda mutlak http/https değilse açılış
  durur (emsal çağrı anında 503'e düşüyor; burada erken hata seçildi — S-9).
- `Inventory:RequestTimeoutSeconds` (varsayılan 10; emsal `Program.cs:94`). Tek `AddHttpClient` kaydı iki istemci için ayrı
  tipli istemci.
- Başlıklar (her çağrı): `Authorization` = gelen isteğin token'ı aynen; `Idempotency-Key` = gövdedeki `idempotencyKey`;
  `X-Legal-Entity-Id` = `ITenantContext.LegalEntityId` (GRN'in LE'si); `X-Correlation-Id` = gelen istekte UUID ise o, yoksa
  GRN başına bir kez üretilen UUID (bütün satırlarda aynı). `X-Tenant-Id` gönderilmez (emsal F-8).

### 8.2 Kayıt durum makinesi (recordGrn)

1. **Ön koşul (çağrı yok):** `Idempotency-Key` zorunlu (sözleşme `grn-event.openapi.yaml:76` zaten zorunlu yazıyor; kod bugün
   zorlamıyor) → yoksa 422 `VALIDATION_FAILED`. `locationId` boşsa 422 `VALIDATION_FAILED` (B-4; S-5 kararı). Mevcut doğrulamalar
   (`RecordGrnHandler.cs:57-95`) aynı.
2. **Replay / devam:** anahtarla kayıt var mı?
   - `Completed` → mevcut GRN 201 (bugünkü davranış, `:48-55`); LOCATION dahil hiçbir yukarı akış çağrılmaz.
   - parmak izi farklı → 409 `IDEMPOTENCY_KEY_REUSED`, çağrı yok.
   - `InProgress` / `Uncertain` → aynı `GrnId`, `ReceivedAt`, `PostingAttempt` ile 3'ten devam.
   - `CompensationPending` → önce telafiyi bitir (5), sonra 2a ve `PostingAttempt+1` ile 3.
   - `Compensated` → 2a, sonra `PostingAttempt+1` ile 3 (kullanıcı ana veriyi düzeltip aynı anahtarla yeniden gönderebilir).
   - yok → 2a, sonra Draft yaz (`Status=Draft`, `PostingState=InProgress`, `PostingAttempt=1`, `GrnId`, `ReceivedAt`, parmak izi).
     Benzersiz index çakışması (eşzamanlı aynı anahtar) → kaydı oku, bu adımı baştan uygula.
2a. **LOCATION doğrulaması (r2, S-5 kararı — stok ve lot etkisi yok):** yeni kayıtta ve her yeni denemeden (`PostingAttempt+1`)
   önce, Draft yazılmadan ve TRACE / INVENTORY çağrılmadan; `InProgress` / `Uncertain` devamında tekrarlanmaz (gövde aynı, parmak
   izi denetli; INVENTORY her harekette aynı kuralı ayrıca uygular). `ILocationReferenceClient` Gateway üzerinden, §8.1 başlıklarıyla
   (`Idempotency-Key` hariç) `GET api/locations/{locationId}` ve `GET api/locations/{locationId}/path` çağırır. Geçerli: 200,
   `status = Active`, `isStockable = true`, `legalEntityId` = GRN'in LE'si ve yolda `type = Warehouse`, `id = WarehouseId` öğesi
   (INVENTORY kuralının aynısı, `MovementMasterDataValidator.cs:308-339`). Sonuçlar: kural dışı ya da 404 → 422 `UNKNOWN_LOCATION`
   (INVENTORY ile aynı kod; yeni kod yok); 401 → 401; 403 → 403 `INVENTORY_FORBIDDEN`; zarflı 503, zaman aşımı, bağlantı hatası,
   5xx ya da okunamayan 2xx → 503 `LOCATION_MASTER_UNAVAILABLE`. Hata yollarında yeni kayıtta Draft yazılmaz; mevcut Draft'ın durumu ve
   `PostingAttempt`'i değişmez.
3. **Lotlar (stok etkisi yok):** `lotNumber` dolu her ayrı (skuId, skuLevel, lotNumber) için TRACE `createLot`; anahtar
   `{key}#lot#{n}` (n = ilk görülme sırası; denemeden bağımsız → replay 200 aynı lot). Gövde: `idempotencyKey, itemId, lotNumber,
   skuId, skuLevel`; diğer alanlar gönderilmez (S-6). 409 `LOT_ALREADY_EXISTS` → `GET /api/trace/lots?skuId=&skuLevel=&q=<lotNumber>`,
   `lotNumber` birebir eşit tek kayıt → onun `lotId`'si; sıfır ya da birden çok → 422 `LOT_RESOLUTION_FAILED` (S-4).
4. **Hareketler:** her satır için `POST /api/inventory/movements`, anahtar `{key}#a{PostingAttempt}#{i}`. Gövde eşlemesi Bölüm 19.1.
   Başarılı satırın `InventoryTransactionId`, `LotId`, `PostedAttempt` değeri satır satır kalıcı yazılır (sürüm denetimli
   güncelleme). Hepsi başarılı → `Status=Posted`, `PostingState=Completed`, `GoodsReceived` kayıtları, 201.
5. **Kesin ret (422 / 400 / 403) satır k'da — S-2 kararı: A, hemen geri alma (Beste 2026-11-25):** `PostingState=CompensationPending` **önce** yazılır; bu denemede post edilmiş
   0..k-1 satırları için REVERSAL (anahtar `{key}#a{n}#{i}#comp`, zarf Bölüm 19.2); her başarı `CompensationTransactionId` olarak
   yazılır; replay ya da 422 `ALREADY_REVERSED` başarı sayılır. Hepsi bitince `PostingState=Compensated`, `ReceivingExceptions`'a
   kod + satır numarası eklenir, yanıt Bölüm 13 eşlemesine göre. Telafi belirsiz kalırsa `CompensationPending` kalır, 503.
6. **Geçici / belirsiz (503 zarflı; zaman aşımı; bağlantı; 409; 500/502/504; zarfsız 503; okunamayan 2xx):** satır post
   edilmemiş **ya da belirsiz** → `PostingState=Uncertain`, GRN `Draft`, yanıt 503. Aynı anahtarla tekrar → 2'deki devam;
   INVENTORY replay'i ilk sonucu döndürür, mükerrer hareket olmaz (emsal `InventoryMovementClient.cs:43-51`).
- **Değişmez:** `Status=Posted` ⇔ bütün satırlar bu denemede post edildi. Posted olmayan GRN'in net stok etkisi ya sıfırdır
  (`Compensated`, `NotStarted`) ya da belirsizdir ve GRN `Draft` + `Uncertain`/`CompensationPending` olarak görünür; MOD-0143
  yalnız Posted GRN'i eşler (`RunThreeWayMatchHandler.cs:74`).
- **Silme:** `DeleteGrn`/`BulkDeleteGrn` yalnız `PostingState ∈ {NotStarted, Compensated}` Draft'ı siler; diğer Draft → 409
  `INVALID_STATE` (B-9; mevcut kod, `DeleteGrnHandler.cs:33`).

### 8.3 Diğer

- Tenant + LE izolasyonu her sorguda (değişmez). Soft delete. Decimal string, float yok.
- INVENTORY tek satırlık uçtur; çok satırlı atomik post yok (`inventory-bundle.openapi.yaml` yalnız `/movements`) — telafi bu
  yüzden gerekli.

## 9. Layout & Shell Contract

- `shell: tenant` → DL-3'te dokunulan `Views/Procurement/Grn/Create.cshtml` ve `_Form.cshtml`'in bağlı olduğu sayfalarda
  `Layout = "_LayoutTenantShell"` **açıkça** yazılı kalır (ana paket `MOD-0142-receiving-grn.md:100`). Yeni sayfa yok.

## 10. Backend File Convention

Golden Reference **Compact** yapısı korunur (ana paket §10): `Features/Grn/{Commands,Queries,Handlers/CommandHandlers,
Handlers/QueryHandlers,Validators}/`, `GrnModels.cs`. Ek: `Features/Grn/Services/GrnInventoryPostingService.cs` (dış çağrı
orkestrasyonu handler'da değil — handler-design "Dış servis HTTP çağrısı" satırı; emsal InventoryService
`Features/Inventory/Services/`). Arayüzler `Application/Common/`, HTTP uygulamaları `Infrastructure/Clients/` (handler-design
"Dış Servis Client Interface'leri"). Adlandırma: handler/validator sonekleri yok (`RecordGrnHandler`). Servisler arası iç tip
paylaşımı yok; INVENTORY/TRACE gövdeleri sözleşme alan adlarıyla JSON olarak yazılır.

## 11. Frontend File Contract

DL-3 yalnız mevcut Compact dosyalarına dokunur (Bölüm 5). `_CreateEditOffcanvas`, `_DetailsQuickView` yok (compact).
- Create formu gizli `IdempotencyKey` alanı taşır: GET'te bir kez üretilir, başarısız POST'ta (422/409/503) aynı değerle geri
  çizilir; yalnız başarıda yeni form yeni anahtar alır. `GrnController.cs:313-319`'daki "her POST'ta yeni anahtar" kaldırılır.
- **Depo ve konum listeden seçilir (r2, S-5 kararı):** bugünkü serbest metin alanları (`_Form.cshtml:50-62`; `LocationId` isteğe bağlı,
  `GrnViewModels.cs:19-23`) kaldırılır. Depo: LOCATION `type = Warehouse`, `status = Active` kayıtlarında aramalı seçici
  (`GET Grn/api/warehouses?search=` → Gateway `/api/locations/search`). Konum (zorunlu, `*`): seçilen deponun altında katman katman
  açılan liste (`GET Grn/api/locations?parentId=&search=`, `status = Active`); yalnız `isStockable = true` düğüm seçilebilir, diğerleri
  yalnız açılır. Depo değişince konum temizlenir. Seçici öğesi kod + ad gösterir, forma kimlik gider. Emsal: MOD-0183 sevkiyat
  seçicisi (`SupplyChainShipmentsController.cs:234-251`, `:698-710`; `wwwroot/assets/js/SupplyChain/Shipments/create.js`).
- Proxy eylemleri `procurement.grn.create` yoksa 403 döner (form zaten çizilmez); yukarı akış 403 (`inventory.locations.read` yok) ve
  503 / zaman aşımında seçici yerelleştirilmiş ileti gösterir ve kaydet kapalı kalır; elle metin girişi ya da sabit yedek liste yoktur.
  Tarayıcı servis portunu (5067) çağırmaz; arama ≤ 100 karakter, sayfa boyu sabit (emsal).
- Başarısız POST'ta (422 / 409 / 503) seçili depo ve konum kimlik + görünen kod / ad ile geri çizilir. Sunucu doğrulaması
  `LocationId`'yi zorunlu tutar (`[Required]`, yerelleştirilmiş ileti); API ayrıca LOCATION'da doğrular (Bölüm 8.2 adım 2a).
- Hata kodları resx anahtarlarına eşlenir (bugün ham metin, `GrnController.cs:295-311`): en az `INVENTORY_UNAVAILABLE`,
  `IDEMPOTENCY_KEY_REUSED`, `INVENTORY_FORBIDDEN`, `LOT_RESOLUTION_FAILED`, `GRN_POSTING_UNCERTAIN` ve geçirilen yukarı akış
  kodları için genel "Mal kabul stok kaydına işlenemedi: {kod}" metni. **7 dil** (en, tr, fr, es, zh, ar, ru); bir dil eksikse
  dilim bitmez.

## 12. Validation Rules

| Alan | Zorunlu | Kural | Ön kontrol |
|---|---|---|---|
| `Idempotency-Key` başlığı | Evet | boş değil (sözleşme `:76`) | çağrıdan önce 422 `VALIDATION_FAILED` |
| WarehouseId | Evet | (mevcut) + Web'de LOCATION `type = Warehouse`, `Active` listesinden seçilir (r2, S-5); API'de konumun yolu bu depoyu içermeli | LOCATION (2a) → 422 `UNKNOWN_LOCATION`; INVENTORY ayrıca |
| LocationId | **Evet (FU01 ile; S-5 kararı)** | boş değil; şirketin LOCATION kaydı: var, `Active`, `isStockable`, GRN'in LE'si, yolu `WarehouseId` deposunu içerir; Web'de listeden seçilir (serbest metin yok) | boşsa çağrıdan önce 422 `VALIDATION_FAILED`; kural dışıysa LOCATION doğrulamasında (2a) 422 `UNKNOWN_LOCATION` — TRACE / INVENTORY çağrısı ve Draft yazımı yok |
| Line.LotNumber | Hayır | doluysa TRACE `createLot`; SKU lotsuz → TRACE 422 `PRODUCT_NOT_LOT_CONTROLLED` geçirilir (sessizce düşürülmez); boşsa ve SKU lotlu → INVENTORY 422 `LOT_REQUIRED` geçirilir | TRACE / INVENTORY |
| Line.SkuLevel | Evet | (mevcut) Gsku/Lsku/FinishedGood; `Item` yok (S-7) | — |
| Aynı anahtar, farklı gövde | — | 409 `IDEMPOTENCY_KEY_REUSED` | parmak izi |

## 13. Failure Path to Verify

Hata eşlemesi (recordGrn; `ReverseGrn` aynı tabloyu kullanır, telafi yerine "kısmi ters kayıt" kuralı Bölüm 19.2):

| Yukarı akış yanıtı | Sınıf | GRN yanıtı | GRN durumu |
|---|---|---|---|
| LOCATION (2a) 404 ya da kural dışı (pasif, stoklanamaz, başka LE, başka depo) — r2, S-5 | kesin ret, işlenmedi | 422 `UNKNOWN_LOCATION` | yeni kayıtta Draft yok; mevcut Draft değişmez |
| LOCATION (2a) 403 | kesin ret, işlenmedi | 403 `INVENTORY_FORBIDDEN` | aynı |
| LOCATION (2a) 503 zarflı, zaman aşımı, bağlantı, 5xx, okunamayan 2xx | geçici, işlenmedi | 503 `LOCATION_MASTER_UNAVAILABLE` | aynı |
| INVENTORY 201 / 200 (`transactionId` okunur) | başarı | — | satır post edildi |
| 2xx ama gövde okunamıyor / `transactionId` yok | belirsiz | 503 `GRN_POSTING_UNCERTAIN` | Draft, Uncertain |
| INVENTORY/TRACE 422 (her kod) | kesin ret | 422, kod **aynen** (ör. `LOT_REQUIRED`, `UNKNOWN_LOT`, `UNKNOWN_LOCATION`, `ITEM_NOT_ACTIVE`, `LOT_BELOW_MIN_REMAINING_SHELF_LIFE`) | telafi → Draft, Compensated |
| INVENTORY/TRACE 400 (`INVALID_REQUEST`, `LOT_NUMBER_INVALID`, `LOT_DATES_INVALID`) | kesin ret | 422, kod aynen | telafi → Compensated |
| INVENTORY/TRACE 400 `IDEMPOTENCY_KEY_REUSED` | kesin ret (anahtar tasarımı bozuk) | 409 `IDEMPOTENCY_KEY_REUSED` + hata günlüğü | telafi → Compensated |
| 403 (izin yok ya da `CROSS_LE_FORBIDDEN`) | kesin ret | 403 `INVENTORY_FORBIDDEN` (zarfta `CROSS_LE_FORBIDDEN` varsa o) | telafi → Compensated |
| TRACE 409 `LOT_ALREADY_EXISTS` | çözülür | (adım 3 araması) | — |
| 401 | kesin, işlenmedi | 401 (token süresi) | Draft, Uncertain (yeniden giriş sonrası devam) |
| 503 + INVENTORY/TRACE zarfı (`INVENTORY_UNAVAILABLE`, `PRODUCT_MASTER_UNAVAILABLE`, `LOCATION_MASTER_UNAVAILABLE`, `LEGAL_ENTITY_MASTER_UNAVAILABLE`) | geçici, işlenmedi | 503, kod aynen | Draft, Uncertain |
| zaman aşımı, bağlantı hatası, 409 (INVENTORY), 500, 502, 504, zarfsız 503, 3xx | belirsiz | 503 `GRN_POSTING_UNCERTAIN` | Draft, Uncertain |

Ek senaryolar:
- **Replay** (aynı anahtar, Completed) → 201 aynı GRN, INVENTORY/TRACE çağrısı yok.
- **Devam** (aynı anahtar, Uncertain) → INVENTORY 200 replay'leri + kalan satırlar; tek hareket/satır.
- **Eşzamanlı aynı anahtar** → tek Draft (benzersiz index), tek hareket/satır.
- **Yetkisiz GRN kullanıcısı** (`procurement.grn.create` yok) → 403, çağrı yok (mevcut).
- **Cross-tenant/LE okuma** → 404 (mevcut).
- **Telafi sırasında süreç çökmesi** → `CompensationPending` kalır; sonraki deneme telafiyi bitirir, ardından yeni deneme.
- **Listede olmayan konum (r2, S-5)** — Web seçicisi atlanıp API'ye bilinmeyen, pasif, stoklanamaz ya da başka depodaki konum
  gönderilir → 422 `UNKNOWN_LOCATION`, TRACE lot açılmaz, INVENTORY hareketi yok, Draft yok.

## 14. Authorization Convention

- GRN uçları değişmez: `procurement.grn.{read,create,reverse,delete,bulk-delete}` (ana paket §14).
- **Kimlik yayılımı: kullanıcı token'ı (servis token'ı yok) — S-1 kararı: Evet (Beste, 2026-11-25, karar kaydı
  `docs/records/decisions/2026-11/mod-0142-fu01-owner-decisions-01.md`; "Sevkiyatta da aynı yöntem kullanılıyor").** Procurement →
  INVENTORY / TRACE / LOCATION çağrıları kullanıcının token'ıyla Gateway üzerinden yapılır (emsal SupplyChain `InventoryMovementClient`).
  GRN kullanıcısının kiracı rolünde ayrıca: `inventory.movements.create` (`InventoryPermissions.cs:14`), `trace.lots.create`
  (`TracePermissions.cs:12`), `trace.lots.read` (`TracePermissions.cs:10`; yalnız 409 çözümü için) — S-1 kararı;
  **`inventory.locations.read`** (`InventoryPermissions.cs:20`) — S-5 kararının gereği (r2): Web seçicisi ve API'nin LOCATION
  doğrulaması aynı kullanıcı token'ıyla LOCATION okur. Doğrulama/E5 kullanıcısında `inventory.stock.read`. Rol şablonu / atama CT
  adımı C-5'tir (kod değil).
- **Kabul edilen risk (S-1):** bu izinler GRN kullanıcısına doğrudan INVENTORY'de serbest hareket post etme yetkisi de verir (görev
  ayrılığı riski); sahip kullanıcı token'ını MVP-2 için seçti. MOD-0033-FU02 servis kimliği token'ı bu FU'nun kapsamı dışında kalır
  (Bölüm 20).
- Eksik izinde INVENTORY/TRACE/LOCATION 403 döner → GRN 403 `INVENTORY_FORBIDDEN`, stok etkisi yok (ilk çağrıda düşer; LOCATION
  doğrulaması ve lot aşaması hareketlerden önce olduğundan). UAS-001: Web, kullanıcının `procurement.grn.create`'i yoksa formu zaten çizmiyor (değişmez).
- Permission formatı PKS-001 (tenant servis, lowercase-dotted). Yeni izin anahtarı yok → katalog / rol köprüsü değişmez.

## 15. Gateway / API Routing Decision

- **Gateway değişikliği gerekmiyor.** `/api/inventory/{everything}` (`ocelot.json:907`, POST), `/api/trace/{everything}`
  (`:978`, POST) ve `/api/locations`, `/api/locations/{everything}` (`:924`, `:942`, GET; r2) mevcut; `/api/grn` mevcut (keşif K-3).
  Web seçicileri `GrnController` proxy'si üzerinden Gateway'e gider. `integration-agent` görevi yok.

### 15.1 GRN-EVENT 1.1.0 (additive, sahip onayı — S-3)

`recordGrn` yanıtlarına 403, 409, 503 eklenir; açıklamaya: geçirilen yukarı akış 422 kodları, `VALIDATION_FAILED` için
`Idempotency-Key` ve `locationId` zorunluluğu (çalışma kuralı — S-5 kararı; şema alanı `nullable` kalır), LOCATION doğrulaması
(422 `UNKNOWN_LOCATION`, 503 `LOCATION_MASTER_UNAVAILABLE`; r2), Draft devam semantiği. S-3 (bu ek sürümün onayı) açıktır.
`reverseGrn` (ASSUMPTION-GRN-02) için aynı. Şema, alan, yol, enum değişmez; `contractVersion` `v1` kalır. Sözleşme dizinine
satır (CT adımı C-3).

## 16. Acceptance Criteria

- [ ] AC-1 (zorunlu) — `Inventory:Mode` yok ya da `Http` iken DI `IInventoryPostingClient` → `HttpInventoryPostingClient`,
  `ITraceLotClient` → `HttpTraceLotClient`, `ILocationReferenceClient` → `HttpLocationReferenceClient` (r2) çözer; `Mock` yalnız `Testing` ortamında kabul edilir, `Development`/`Production`'da
  açılış hata ile durur; tanınmayan değer açılışı durdurur; `Persistence/DependencyInjection.cs`'de Mock kaydı kalmaz.
- [ ] AC-2 (zorunlu) — Her INVENTORY/TRACE/LOCATION çağrısı `{Inventory:ReferenceBaseUrl}api/inventory/movements` /
  `api/trace/lots` / `api/locations/{id}` ve `api/locations/{id}/path` (r2) adresine gider ve `Authorization` (gelen token aynen),
  `Idempotency-Key` (= gövde anahtarı; LOCATION okumalarında yok),
  `X-Legal-Entity-Id` (= GRN LE), `X-Correlation-Id` (GRN boyunca tek UUID) taşır; `X-Tenant-Id` taşımaz.
- [ ] AC-3 (zorunlu) — `GOODS_RECEIPT_PO` gövdesi `inventory-bundle.openapi.yaml` 1.8.0 `MovementRequest` şemasına (dosyadan
  okunan şema; kopya değil) uyar: `toWarehouseId`, `toLocationId`, `toStockStatus`, `lotId` (TRACE'ten), `documentGroupId=GrnId`,
  `sourceModule=MOD-0142`, `sourceType=GOODS_RECEIPT`, `sourceDocumentId=GrnId`, `transactionDate=postingDate=ReceivedAt`;
  `from*`, `lotNumber` yok.
- [ ] AC-4 (zorunlu) — Lotlu SKU satırında hareketten önce TRACE `createLot` çağrılır ve hareket dönen **gerçek** `lotId` ile post
  edilir; aynı (sku, seviye, lotNumber) için GRN başına tek `createLot`; 409 `LOT_ALREADY_EXISTS` → birebir eşleşen mevcut lotun
  id'si kullanılır, eşleşme yok/çok → 422 `LOT_RESOLUTION_FAILED`, hareket yok.
- [ ] AC-5 (zorunlu; S-2 kararı A) — INVENTORY ya da TRACE 422 (ve 400) döndüğünde GRN `Posted` **olmaz**: yanıt 422 + yukarı akış kodu; bu
  denemede post edilmiş satırlar REVERSAL ile telafi edilir; sonunda GRN `Draft` + `Compensated`, net stok etkisi sıfır;
  `ReceivingExceptions` kod + satır numarası taşır.
- [ ] AC-6 (zorunlu) — INVENTORY 503 (zarflı) ya da belirsiz sonuçta (zaman aşımı, 502/504, zarfsız 503, 409) GRN `Posted`
  **olmaz**: yanıt 503, GRN `Draft` + `Uncertain`; aynı anahtarla yeniden gönderim aynı `GrnId`/`ReceivedAt` ile devam eder,
  her satır için INVENTORY'de **tek** hareket oluşur (INVENTORY 200 replay), sonuç `Posted`.
- [ ] AC-7 (zorunlu) — Idempotent tekrar: `Posted` GRN'i aynı anahtarla yeniden gönderme 201 + aynı `GrnId` döndürür, INVENTORY ve
  TRACE çağrılmaz; aynı anahtar + farklı gövde 409 `IDEMPOTENCY_KEY_REUSED`, çağrı yok. `Idempotency-Key` yoksa ya da
  `locationId` boşsa 422 `VALIDATION_FAILED`, çağrı yok.
- [ ] AC-8 (zorunlu) — Telafi ortasında kesinti: `CompensationPending` kalıcıdır; sonraki aynı-anahtar isteği önce telafiyi
  tamamlar (replay ya da `ALREADY_REVERSED` başarı sayılır), sonra `PostingAttempt+1` anahtarlarıyla yeniden dener; yeniden
  denemede ters çevrilmiş bir hareketin id'si Posted GRN satırına **yazılmaz**.
- [ ] AC-9 (zorunlu) — `ReverseGrn` REVERSAL'ı INVENTORY zarfıyla gönderir: `sourceModule=MOD-0173`, `sourceType=REVERSAL`,
  `sourceDocumentId=<satırın InventoryTransactionId>`, item/sku/seviye/miktar/birim orijinalle aynı, `from*`/`to*`/`lotId`/
  `serialIds` yok, tarihler `ReverseStartedAt`; satır satır `ReversalTransactionId` yazılır; hepsi bitince `Reversed`. Satır k'da
  422 (ör. `REVERSAL_QUALITY_RECORD_LOCKED`) → GRN `Posted` kalır, yanıt 422 + kod, ters çevrilmiş satırlar kayıtlı; aynı anahtarla
  tekrar kalan satırlardan devam eder (S-8).
- [ ] AC-10 (zorunlu) — `DeleteGrn`/`BulkDeleteGrn` `PostingState ∈ {Uncertain, InProgress, CompensationPending}` Draft'ı 409
  `INVALID_STATE` ile reddeder; `NotStarted`/`Compensated` Draft silinir.
- [ ] AC-11 (zorunlu) — `RecordGrnCommand`, `ReverseGrnCommand`, `DeleteGrnCommand`, `BulkDeleteGrnCommand` merkezi denetim
  bildirimi taşır (yol `b`, `RequireEnlistment`); `audit-ledger/Diten.ProcurementService.md` "Bilinen borç"tan dört satır çıkar ve
  `AuditTrailStandardTests` yeşil.
- [ ] AC-12 (zorunlu) — **E5 canlı (Gateway 5000, gerçek filo):** lotlu SKU ile `POST /api/grn` → 201 `Posted`; satırın `lotId`'si
  `GET /api/trace/lots/{lotId}` ile okunur (aynı lotNumber/SKU); `GET /api/inventory/transactions?lotId=` `GOODS_RECEIPT_PO`,
  `sourceDocumentId=GrnId` hareketini gösterir ve `transactionId` GRN satırındakiyle aynıdır; `GET /api/inventory/balance`
  (warehouse/location/lot/status) önceki değere göre tam GRN miktarı kadar artmıştır.
- [ ] AC-13 (zorunlu) — **E5 canlı idempotent tekrar:** AC-12 isteği aynı anahtarla yeniden → 201 aynı `GrnId`; `transactions` sayısı
  ve `balance` değişmez.
- [ ] AC-14 (zorunlu) — **E5 canlı ret ve kesinti:** (a) bilinmeyen konumlu GRN (API'ye doğrudan) → 422 `UNKNOWN_LOCATION`
  (LOCATION doğrulamasından, r2), GRN listesinde kayıt yok, `GET /api/trace/lots?q=<lotNumber>` yeni lot göstermez, `transactions` ve
  `balance` değişmez; (b) Inventory (5067) durdurulmuşken GRN → 503, GRN Draft; Inventory açıldıktan sonra aynı anahtarla
  → 201 Posted, satır başına tek hareket.
- [ ] AC-15 (zorunlu) — **E5 canlı ters kayıt:** AC-12 GRN'i `POST /api/grn/{grnId}/reverse` → 200 `Reversed`; `transactions`'ta
  `REVERSAL` (`sourceDocumentId` = orijinal `transactionId`) görünür, `balance` AC-12 öncesine döner.
- [ ] AC-16 (zorunlu) — Web: 503 sonrası formu tekrar kaydetmek aynı `Idempotency-Key`'i gönderir (yeni GRN açılmaz); yeni hata
  kodları 7 dilde yerelleştirilmiş görünür; `Create.cshtml` `Layout = "_LayoutTenantShell"` açık; resx 7-dil parite testi yeşil.
- [ ] AC-17 (zorunlu) — INVENTORY ve TRACE kodunda, sözleşmelerinde (`location.openapi.yaml` dahil) ve `ocelot.json`'da değişiklik
  yoktur (`git diff --stat` boş); GRN-EVENT değişikliği yalnız additive (1.1.0, şema farkı yok).
- [ ] AC-18 (zorunlu, DL-1; r2 — S-5 kararı) — `recordGrn` yeni kayıtta ve her yeni denemeden önce, Draft yazılmadan ve TRACE /
  INVENTORY çağrılmadan konumu LOCATION'da doğrular (`GET api/locations/{locationId}` + `/path`, kullanıcı token'ıyla Gateway
  üzerinden): kayıt yok (404), `status ≠ Active`, `isStockable = false`, başka LE ya da yolu `WarehouseId` deposunu içermeyen konum →
  422 `UNKNOWN_LOCATION`; LOCATION 503 / zaman aşımı / okunamayan yanıt → 503 `LOCATION_MASTER_UNAVAILABLE`; LOCATION 403 → 403
  `INVENTORY_FORBIDDEN`. Üç durumda da yeni kayıtta Draft yazılmaz, mevcut Draft'ın durumu değişmez, sahte TRACE ve INVENTORY
  istemcilerinin çağrı sayısı 0'dır. Geçerli konumda akış lot adımından sürer; `Completed` replay'de ve `InProgress` / `Uncertain`
  devamında LOCATION çağrılmaz. `locationId` boşsa LOCATION da çağrılmadan 422 `VALIDATION_FAILED` (AC-7).
- [ ] AC-19 (zorunlu, DL-3; r2 — S-5 kararı) — Web Create formunda depo ve konum serbest metin değildir: depo LOCATION
  `type = Warehouse`, `Active` kayıtlarında aranarak seçilir (`GET Grn/api/warehouses?search=`); konum seçilen deponun altında katman
  katman açılan listeden seçilir (`GET Grn/api/locations?parentId=&search=`) ve yalnız `isStockable = true` düğüm seçilebilir; iki
  proxy de Gateway `/api/locations/search`'e kullanıcı token'ıyla gider, render edilen HTML / JS'de `5067` yoktur; `procurement.grn.create`
  olmayan çağrı 403. Konum seçilmeden kaydet sunucu doğrulamasında reddedilir (`LocationId` zorunlu, 7 dilde ileti, API çağrısı yok);
  seçici 403 / 503'te yerelleştirilmiş ileti görünür, kaydet kapalıdır, elle metin girişi ya da sabit yedek liste yoktur; başarısız
  POST'tan sonra form seçili depo ve konumu (kimlik + kod / ad) geri çizer; yeni resx anahtarları 7 dilde (parite testi yeşil).

## 17. Test Expectations

**Birim / entegrasyon (DL-1, DL-2; Procurement test projesi, `Testing` ortamı):**
- HTTP istemcileri `HttpMessageHandler` sahtesiyle: başlıklar (AC-2), gövde (AC-3, şema `inventory-bundle.openapi.yaml`'dan
  okunur), Bölüm 13 tablosunun her satırı ayrı vaka.
- `GrnInventoryPostingService`: parmak izi denetleyen sahte INVENTORY (gerçek kuralı taklit eder: aynı anahtar + farklı gövde →
  400 `IDEMPOTENCY_KEY_REUSED`; REVERSAL zarf kuralları; 422 `ALREADY_REVERSED`). **Sahtenin kendisi** ayrı bir testle INVENTORY'nin
  `RequestFingerprint` alan listesine bağlanır: sahte, parmak izi alanlarını `RequestFingerprint.cs:18-44`'ten okunmuş sabit
  listeden alır ve liste o dosyadaki anahtarlarla karşılaştırılır (dosya metni okunur; kopya değil).
- Durum makinesi: devam, telafi, telafi ortasında kesinti, eşzamanlı aynı anahtar, silme kuralı (AC-5…AC-10).
- Mode anahtarı: ortam × değer matrisi (AC-1); üretim ortamında DI çözümü `HttpInventoryPostingClient`.
- LOCATION doğrulaması (AC-18, r2): `HttpLocationReferenceClient` sahte handler'la — 200 geçerli; 404; `Inactive`; `isStockable=false`;
  başka LE; yolda depo yok; 401; 403; zarflı 503; zaman aşımı; okunamayan 2xx. Her ret vakasında yeni kayıt yok, mevcut Draft
  değişmez, sahte TRACE / INVENTORY çağrı sayısı 0; `Completed` replay ve `Uncertain` devamında LOCATION çağrı sayısı 0.
- Web (AC-19, r2): proxy eylemleri (izin 403, arama > 100 → 400, yukarı akış 403 / 503 eşlemesi, `isStockable` alanı), `_Form.cshtml`
  taraması (depo / konum için serbest metin `input` yok, seçici öğeleri var), `LocationId` zorunluluğu, geri çizim, resx 7-dil parite.
- Mevcut `GrnBackendTests` `FakeInventoryPostingClient` ile kalır; yeni sonuç türüne uyarlanır.

**Sabotajlar (her guard için; kanıt dosyasında kırmızı çıktı):**
| # | Sabotaj | Kırmızı olması gereken |
|---|---|---|
| S1 | `Mock` ortam kontrolünü kaldır | AC-1 Development vakası |
| S2 | `Authorization` ya da `X-Legal-Entity-Id` başlığını düşür | AC-2 |
| S3 | Gövdeye `lotNumber` yaz, `lotId` yazma | AC-3 + AC-4 |
| S4 | Devamda `GrnId`'yi yeniden üret | AC-6 (sahte 400 `IDEMPOTENCY_KEY_REUSED`) |
| S5 | 422'de satırı Posted say (catch + devam) | AC-5 |
| S6 | Telafiyi atla | AC-5 (net stok ≠ 0) |
| S7 | `CompensationPending`'i telafiden sonra yaz | AC-8 kesinti vakası |
| S8 | REVERSAL'da GRN zarfını (MOD-0142/GOODS_RECEIPT/GrnId) geri koy | AC-9 |
| S9 | Silmede `PostingState` kontrolünü kaldır | AC-10 |
| S10 | `RecordGrnCommand`'dan denetim bildirimini kaldır | AC-11 (`AuditTrailStandardTests`) |
| S11 | Web'de anahtarı her POST'ta yenile | AC-16 |
| S12 | LOCATION doğrulamasını (adım 2a) atla | AC-18 (bilinmeyen konumda sahte TRACE / INVENTORY çağrısı > 0, 422 yok) |
| S13 | Yol denetimini (konum `WarehouseId` altında) kaldır | AC-18 "başka depodaki konum" vakası |
| S14 | Web'de konum seçicisini serbest metin `input`'a geri çevir ya da `LocationId` zorunluluğunu kaldır | AC-19 form taraması / doğrulama vakası |

**Canlı (DL-4, E5):** AC-12…AC-15, Gateway 5000 üzerinden, istek/yanıt gövdeleri ve `balance`/`transactions` önce-sonra değerleri
kanıt dosyasında; filo Inventory 5067'yi ana çalışma kopyasından `dotnet watch` ile koşturuyor olabilir — build/sabotaj ayrık
çalışma ağacında.
**Build:** ProcurementService + Web 0 hata; Procurement test takımının tamamı (filtre yok); Inventory takımı koşturulmaz (kod
değişmiyor) ama AC-17 diff kanıtı zorunlu.

## 18. Ready-for-dev Checklist

- [x] Golden Reference Compact (ana paket) okundu; yeni sayfa yok
- [x] Frontmatter tam (service/shell/golden_reference/data_mode/entity_base)
- [x] Layout & Shell Contract açık (`_LayoutTenantShell`)
- [x] Backend/Frontend dosya yolları yazılı
- [x] Validation her alan için
- [x] Failure Path ≥4 senaryo + hata eşleme tablosu
- [x] Authorization: izinler + kimlik yayılımı + S-1 kararı (r2) + S-5'in gerektirdiği `inventory.locations.read`
- [x] Gateway kararı (değişiklik yok)
- [x] Audited Events (dört komut)
- [x] S-1, S-2, S-5 cevaplandı (Beste, 2026-11-25; karar kaydı `docs/records/decisions/2026-11/mod-0142-fu01-owner-decisions-01.md`)
  ve r2'ye işlendi
- [ ] S-3, S-4 cevaplandı (DL-1 kapısı)
- [ ] Registry satırı (C-1), bağımsız inceleme + onay satırı (C-2)
- [ ] GRN-EVENT 1.1.0 sahip onayı (C-3)

## 19. Implementation Notes

### 19.1 Alan eşlemesi — `GOODS_RECEIPT_PO` (INVENTORY `MovementRequest`)

| INVENTORY alanı | Kaynak |
|---|---|
| idempotencyKey (+ başlık) | `{grnKey}#a{PostingAttempt}#{lineIndex}` |
| documentGroupId | `GrnId` (sözleşme örneği `inventory-bundle.openapi.yaml:79`) |
| movementType | `GOODS_RECEIPT_PO` |
| movementReason | gönderilmez |
| itemId, skuId, skuLevel | satır |
| toWarehouseId, toLocationId | başlık `WarehouseId`, `LocationId` |
| toStockStatus | satır `ToStockStatus` |
| quantity, uomId | satır (Decimal string) |
| lotId | TRACE `createLot` / çözüm sonucu; lotNumber yoksa gönderilmez |
| serialIds | satır (varsa) |
| sourceModule / sourceType | `MOD-0142` / `GOODS_RECEIPT` (`GrnModels.cs:23-26`) |
| sourceDocumentId | `GrnId` |
| sourceLineId | `PoLineId` (mevcut davranış; boşsa gönderilmez) |
| sourceSystem | gönderilmez (INVENTORY anlamı DEC-INV-19 dış LE; GRN `SourceSystem` farklı anlam) |
| transactionDate, postingDate | `ReceivedAt` (Draft'ta bir kez) |

Yanıt: `transactionId` → `GrnLine.InventoryTransactionId`; `balanceSnapshot.lotId` bilgi amaçlı okunur, GRN'deki `LotId` TRACE'ten
gelir (ikisi farklıysa belirsiz → 503 `GRN_POSTING_UNCERTAIN`, hata günlüğü).

### 19.2 REVERSAL eşlemesi (ölçülen kısım + ölçülemeyen)

Ölçülen (`ReversalRules.cs:7-34`, `MovementDirectionRules.cs:109-112`, `MovementRequestParser.cs:125-126`,
`InternalMovementPostingService.cs:357-381`): `movementType=REVERSAL`, `sourceModule=MOD-0173`, `sourceType=REVERSAL`,
`sourceDocumentId=<orijinal transactionId, UUID>`, `itemId/skuId/skuLevel/quantity/uomId` orijinalle **birebir**, `from*`/`to*`/
`lotId`/`serialIds` **yok**; ters bacakları sunucu türetir. Zarf hatası 400 `INVALID_REQUEST`; ikinci ters kayıt 422
`ALREADY_REVERSED` (`InventoryErrorCodes.cs:35`); MOD-0175 kalite kaydı kilidi 422 `REVERSAL_QUALITY_RECORD_LOCKED` (`:107`;
sözleşme 1.8.0 `inventory-bundle.openapi.yaml:60-68`), okunamazsa 503 `INVENTORY_UNAVAILABLE`. Anahtar `{reverseKey}#{i}`;
`reverseKey` ilk denemede GRN'e yazılır (bugün yalnız başarıda yazılıyor — `ReverseGrnHandler.cs:78-79`), farklı anahtarla gelen
yeni istek bekleyen ters kaydı kayıtlı anahtarla sürdürür.
**Ölçülemeyen → açık soru:** (S-8) kalite kilidi ya da başka kesin ret satır k'da gelirse "kısmen ters çevrilmiş" GRN'in iş
anlamı; GRN-EVENT `status` enum'unda böyle bir değer yok. (S-10) `QUALITY_INSPECTION`/`QUARANTINE` statüsüne alınmış GRN
satırının MOD-0175 karantina kaydı açıp açmadığı ve bunun ters kaydı ne sıklıkla kilitleyeceği — canlı ölçülmedi. (S-11) Telafi
REVERSAL'ının da aynı kilide takılma olasılığı (GRN satırı birkaç saniye içinde karar almış bir karantina kaydına dönüşemez; risk
düşük ama ölçülmedi).

### 19.3 Diğer notlar

- Ana paketin "contract sınırı → GRN kodu değişmez" beklentisi (`MOD-0142-receiving-grn.md:87,174`) bu ölçümle düzeltilir:
  B-1…B-6 GRN el kodunda değişiklik ister. Ana pakete not düşmek CT adımıdır (C-6), bu FU ana paketi değiştirmez.
- Plan hizalaması: bu modülün plan dosyası satırı bana verilmedi ve depoda bulunamadı (`docs/roadmap/**`'ta MOD-0142 için MVP
  satırı yok; yalnız MVP-6 KPI tanımlarında kaynak olarak geçiyor, `mvp6-development-plan-v10.0.md:122-124`). MVP-2 ataması sahip
  kararıdır (Beste, 2026-11-25), plan satırı değildir → dilim tablosunda `plan kimliği yok` / `plan satırı yok`.
- r2 ölçümleri (HEAD `32ce7df6c`): `LocationsController.cs:25` (rota) ve `:35-60` (frozen v1 okumaları, hepsi `inventory.locations.read`) ve
  `:110-111` (search); `InventoryPermissions.cs:20`; `MovementMasterDataValidator.cs:308-339` (INVENTORY konum kuralı, tek kod
  `UNKNOWN_LOCATION`); `ocelot.json:924`, `:942` (GET var); bugünkü form `_Form.cshtml:50-62` serbest metin, `GrnViewModels.cs:19-23`
  (`WarehouseId` `[Required]`, `LocationId` isteğe bağlı); emsal seçici `SupplyChainShipmentsController.cs:234-251`, `:698-710`.
- Procurement test takımı Windows'ta: yeni çalışma ağacında tedarikçi yaml'ları CRLF ile çıkarsa 15 yanlış kırmızı görülür —
  ağaç `core.autocrlf=false` ile alınır.

## 20. Follow-up Items

- **FU02 adayı:** depo varsayılan mal kabul konumu (LOCATION rol verisi; konum seçici r2'de S-5 kararıyla FU01'e alındı), Draft GRN
  için "kaydı yeniden dene" düğmesi (Details), lot üretim/son kullanma/tedarikçi lotu alanları (S-6), `SkuLevel=Item` (S-7).
- Servis kimliği token'ına geçiş (MOD-0033-FU02) — S-1 kararı MVP-2 için kullanıcı token'ı; geçiş ayrı iş, sahip ve tarih TBD.
- `GoodsReceived` olayının gerçek event bus'a yayını (ana paket §16).
- PRODUCT-MASTER gerçek doğrulayıcısı (`PermissiveProductReferenceValidator`).

## 21. Audited Events

Servisin bugünkü durumu (`tests/architecture/audit-ledger/Diten.ProcurementService.md`): kabul edilmiş iz
`procurement-merkezi-iletim` (yol `b`, `:12`; `Program.cs:39` `RequireEnlistment = true`). GRN'in dört komutu "Bilinen borç"ta
(`:36`, `:48`, `:54`, `:56`). Bu FU dördünün davranışını değiştirdiği için (geçiş kuralı, module-pack-standard §10.1) dördü de
işaretlenir; borç listesi dört satır küçülür. Stok ve lot yazımları ayrıca INVENTORY'de merkezi denetimli
(`PostMovementCommand.cs:14-17`, `CreateLotCommand.cs:9-12`).

| Komut | Olay adı | Nesne (tür) | Yol | Önceki/sonraki ya da değişen alanlar | İstisna sınıfı + gerekçe |
|---|---|---|---|---|---|
| RecordGrnCommand | `procurement.grn.recorded` (Posted) / `procurement.grn.posting-failed` (Compensated / Uncertain) | GoodsReceipt | b | Sonra: GrnId, PoId, WarehouseId, LocationId, Status, PostingState, PostingAttempt, satır başına ItemId/SkuId/Quantity/UomId/LotId/InventoryTransactionId; hata kodu | — |
| ReverseGrnCommand | `procurement.grn.reversed` / `procurement.grn.reverse-failed` | GoodsReceipt | b | Önce/sonra: Status; satır başına ReversalTransactionId; hata kodu | — |
| DeleteGrnCommand | `procurement.grn.deleted` | GoodsReceipt | b | Önce: GrnId, Status, PostingState | — |
| BulkDeleteGrnCommand | `procurement.grn.bulk-deleted` | GoodsReceipt | b | silinen GrnId listesi | — |

- **Kayda yazılmayan alanlar:** `Authorization` token'ı, `Idempotency-Key` değeri (yalnız varlığı), yukarı akış yanıt gövdelerinin
  ham metni.
- **Yazma hatası:** yol `b` + `RequireEnlistment` → olay, GRN deposunun Mongo işleminde outbox'a yazılır; yazılamazsa GRN
  güncellemesi de geri alınır (kapalı-başarısız). Her durum geçişi (Draft yaz, satır post, Posted/Compensated) ayrı işlem; olay
  yalnız komutun **son** durum yazımında enlist edilir. K2 sınıfı mı (GxP mal kabul kaydı) — S-12; iki cevapta da yol yeterli.

## 22. Bağımlılık kapıları (dilim başına)

| Dilim | Başlamadan önce |
|---|---|
| DL-1 | C-1 registry satırı; C-2 inceleme + onay; S-3 (GRN-EVENT 1.1.0) ve S-4 (lot çözümü) cevaplı (S-1, S-2, S-5 r2'de kapandı); C-4 defter adımı DL-1 PR'ında |
| DL-2 | DL-1 kabul; S-8 cevaplı |
| DL-3 | DL-1 kabul (hata kodları sabit) |
| DL-4 | DL-1, DL-2, DL-3 kabul; C-5 rol izinleri (`inventory.locations.read` dahil) test kiracısında verilmiş; lotlu + lotsuz birer SKU, aktif depo + altında stoklanabilir konum (LOCATION) hazır; filo ayakta |

## 23. Açık sorular

r2 durumu (2026-11-25): S-1, S-2 ve S-5 Beste tarafından cevaplandı ve kapandı (karar kaydı
`docs/records/decisions/2026-11/mod-0142-fu01-owner-decisions-01.md`). S-3, S-4 ve S-6…S-12 açıktır (paketteki önerilerle);
DL-1'i bekletenler S-3 ve S-4'tür.

**Beste'ye (MVP-2 sahibi, MOD-0142):**
- **S-1 — kimlik yayılımı — Kapandı: Evet (2026-11-25).** GRN kullanıcısının token'ı + rolüne `inventory.movements.create`,
  `trace.lots.create`, `trace.lots.read`; çağrılar Gateway üzerinden (SupplyChain `InventoryMovementClient` emsali). Görev ayrılığı
  riski (aynı kullanıcı INVENTORY'de doğrudan hareket post edebilir) kabul edildi; servis token'ı (MOD-0033-FU02) ayrı iş. Rol
  ataması C-5. İşlendiği yerler: Bölüm 14, 0.3, 20, 24.
- **S-2 — kesin rette telafi — Kapandı: A, hemen geri alma (2026-11-25).** Bu denemede post edilmiş satırlar aynı işlem akışında
  REVERSAL ile telafi edilir; GRN `Posted` olmaz, `Draft` + `Compensated` (net stok 0); yarım GRN stokta görünmez. B seçilmedi.
  İşlendiği yerler: Bölüm 1, 8.2 adım 5, AC-5, AC-8.
- **S-3 — GRN-EVENT 1.1.0 additive** (403/409/503 + yeni kodlar `IDEMPOTENCY_KEY_REUSED`, `INVENTORY_FORBIDDEN`,
  `GRN_POSTING_UNCERTAIN`, `LOT_RESOLUTION_FAILED` + geçirilen yukarı akış kodları). Onay?
- **S-4 — mevcut lot:** TRACE 409 `LOT_ALREADY_EXISTS` lotId vermiyor; öneri `listLots` ile birebir eşleşen lotu kullanmak
  (`trace.lots.read` gerekir). Aynı lot numarasının ikinci teslimatta yeniden kullanılması iş kuralı olarak doğru mu, yoksa
  ret mi (422)? `q` aramasının lot numarasında büyük/küçük harf ve kısmi eşleşme davranışı ölçülmedi — DL-1'de birebir
  filtre istemcide.
- **S-5 — `locationId` — Kapandı: zorunlu ve listeden seçilir (2026-11-25).** Serbest metin depo / konum yerine şirketin LOCATION
  kayıtlarından seçim; INVENTORY giriş hareketinin `toLocationId` zorunluluğuyla tutarlı. Seçici FU02'ye değil FU01'e (DL-3) girer;
  API ayrıca LOCATION'da doğrular (DL-1). Gereği: GRN rolüne `inventory.locations.read` (Bölüm 14, C-5). Depo varsayılan mal kabul
  konumu FU02 adayı kalır. İşlendiği yerler: Bölüm 2, 3, 5, 7, 8.2 adım 2a, 11, 12, 13, 15, AC-14, AC-18, AC-19, 17.

**Beste'ye (DL-2 / DL-4'ü bekletir):**
- **S-6 — lot tarihleri:** GRN v1'de üretim/son kullanma/tedarikçi lotu alanı yok; lot tarihsiz açılır. INVENTORY'nin raf ömrü
  kancası tarihsiz lotta `NotApplicable` der (`inventory-bundle.openapi.yaml:524`). Tarihler sonra TRACE `updateLot` (Draft lot)
  ile mi girilecek, yoksa GRN'e additive alan mı (FU02)?
- **S-7 — `SkuLevel=Item`:** GRN-EVENT SkuLevel `[Gsku, Lsku, FinishedGood]` (`grn-event.openapi.yaml:60`); hammadde/ambalaj
  (`Item`) GRN ile alınamıyor. Additive enum değeri tüketicileri (MOD-0143) etkileyebilir — FU02 mi, şimdi mi?
- **S-8 — kısmi ters kayıt:** satır k'da kesin ret gelirse GRN `Posted` kalır, ters çevrilen satırlar kayıtlı, aynı anahtarla
  devam. Bu yeterli mi, yoksa ekranda "kısmen ters çevrildi" göstergesi (additive alan) gerekir mi?
- **S-9 — ReferenceBaseUrl yoksa:** öneri açılışta hata (erken); emsal çağrı anında 503 veriyor. Hangisi?
- **S-10 / S-11 — MOD-0175 karantina etkileşimi** (Bölüm 19.2): canlıda ölçülecek; ret gelirse S-8 kuralı uygulanır.

**Control Tower'a:**
- **S-12 — K2 sınıfı:** GRN komutları GxP kaydı sayılıp K2 mi? Yol `b` + `RequireEnlistment` iki durumda da kapalı-başarısız.

## 24. CT adımları

- **C-1:** `execution/registries/module-id-registry.md`'ye satır: `MOD-0142-FU01 | GRN Inventory Posting and Lot Creation |
  grn-inventory-posting-lot-creation | Follow-up | draft | | MOD-0142 | procurement | DCP-002 --check-id … --parent MOD-0142 OK
  (2026-11-25); pack execution/domains/procurement/module-packs/MOD-0142-FU01-grn-inventory-posting-lot-creation.md; sahip Beste
  (MVP-2).` (Bu paket registry'yi değiştirmez.)
- **C-2:** bağımsız inceleme (CT-APR-02, `reviews.tsv` + bulgu dosyası) → onay satırı (CT-APR-01, yüksek risk; onaylayıcı Beste,
  paketi yazmamış olmalı).
- **C-3:** GRN-EVENT 1.1.0 sahip onayı + sözleşme dizini satırı.
- **C-4:** `tests/architecture/audit-ledger/Diten.ProcurementService.md` "Bilinen borç"tan `BulkDeleteGrnCommand`,
  `DeleteGrnCommand`, `RecordGrnCommand`, `ReverseGrnCommand` çıkar (DL-1 PR'ında; test zorlar).
- **C-5:** test kiracısında GRN rolüne `inventory.movements.create`, `trace.lots.create`, `trace.lots.read` (S-1 kararı, 2026-11-25)
  ve `inventory.locations.read` (S-5 kararının gereği, r2) (+ doğrulama kullanıcısına `inventory.stock.read`) — rol yapılandırması
  (kod değil); rol şablonu / atama notu.
- **C-6:** ana pakete (`MOD-0142-receiving-grn.md` §19/§20) "gerçek entegrasyon MOD-0142-FU01'de; 'GRN kodu değişmez' varsayımı
  B-1…B-6 ile düzeltildi" notu.
- **C-7:** kod gelince `execution/registries/module-implementation-status.md` MOD-0142 satırı; MVP-2 CT kuyruğuna DL-1…DL-4
  satırları.

## Teslim dilimleri

| dilim | ad | kapsadığı bölümler | gerekli kanıt seviyesi | plan yetenek kimliği | plan MVP |
|---|---|---|---|---|---|
| DL-1 | Çekirdek: HTTP istemcileri (LOCATION doğrulaması + TRACE createLot + INVENTORY postMovement), `Inventory:Mode`, ayarlar, Draft-önce durum makinesi (devam + telafi), hata eşlemesi, silme kuralı, GRN-EVENT 1.1.0, dört komutun denetimi | Owned Objects, Entity Fields, Repo Scope, Dependencies, Runtime Constraints, Backend File Convention, Validation Rules, Failure Path to Verify, Authorization Convention, Gateway / API Routing Decision, Audited Events, Acceptance Criteria, Test Expectations | E4 | plan kimliği yok | plan satırı yok |
| DL-2 | REVERSAL eşlemesi: INVENTORY zarfı, satır satır ters kayıt kimliği, kararlı tarih/anahtar, kısmi ters kayıtta devam | Runtime Constraints, Failure Path to Verify, Implementation Notes, Acceptance Criteria, Test Expectations | E4 | plan kimliği yok | plan satırı yok |
| DL-3 | Web: anahtarın tekrar gönderimde korunması, depo / konum seçicisi (S-5), yeni hata kodlarının 7 dilde gösterimi | Layout & Shell Contract, Frontend File Contract, Validation Rules, Acceptance Criteria, Test Expectations | E4 | plan kimliği yok | plan satırı yok |
| DL-4 | Canlı uçtan uca kanıt (Gateway 5000; getBalance/getTransactions, tekrar, 422/503, lot, ters kayıt) | Acceptance Criteria, Test Expectations | E5 | plan kimliği yok | plan satırı yok |

Kabul ölçütleri (r2'de bölüm adlarından ayrıldı; pack_readiness R1): DL-1 → AC-1…AC-8, AC-10, AC-11, AC-17, AC-18; DL-2 → AC-9
(Implementation Notes 19.2); DL-3 → AC-16, AC-19; DL-4 → AC-12…AC-15.

## Değişiklik günlüğü

- **r2 (2026-11-25) — sahip kararları S-1, S-2, S-5, taslak.** Yazar: module-pack-author ajanı (Claude, CT oturumu); onaylayıcı:
  Beste (yazar ≠ onaylayıcı). Kaynak: `docs/records/decisions/2026-11/mod-0142-fu01-owner-decisions-01.md`; ölçüm tabanı HEAD
  `32ce7df6c` (r1 atıfları `22d30cc75`'te kaldı). r1 (`9eb3c649a`, LF sha256 `d6a16816…`) incelenmedi ve onaylanmadı; r2 onun yerine
  geçer. Değişenler: künyeye `revision`; başta r2 notu; Bölüm 0.3 (LOCATION sözleşmesi, Gateway satırları), 1 (S-2, S-5 özeti), 2
  (kapsam: seçici FU01'e girdi), 3 (`ILocationReferenceClient`, Web seçici proxy'leri), 5 (yeni dosyalar), 7 (LOCATION 1.1.0
  bağımlılığı, Gateway), 8.1 (Mode LOCATION'ı da seçer), 8.2 (yeni adım 2a, adım 5'te S-2 kararı), 11 (depo / konum seçicisi), 12
  (WarehouseId, LocationId satırları), 13 (üç LOCATION satırı, yeni senaryo), 14 (S-1 kararı, `inventory.locations.read`, kabul
  edilen risk), 15 ve 15.1 (LOCATION rotaları ve kodları), 16 (AC-1, AC-2, AC-5, AC-14, AC-17; yeni AC-18, AC-19), 17 (LOCATION ve
  Web test maddeleri, sabotaj S12–S14), 18 (S-1 / S-2 / S-5 işaretlendi), 19.3 (r2 ölçümleri), 20 (FU02 adayı, servis token'ı), 22
  (DL-1 ve DL-4 kapıları), 23 (S-1, S-2, S-5 "Kapandı"), 24 C-5; Teslim dilimleri tablosunda "kapsadığı bölümler" yalnız başlık
  adlarıyla yazıldı ve AC eşlemesi tablonun altına alındı (r1'deki beş R1 ENGEL'i giderildi). S-3, S-4, S-6…S-12 ve diğer davranış
  (durum makinesi, REVERSAL, denetim satırları, izin anahtarları) değişmedi. r2 kod izni vermez; CT-APR-02 ve CT-APR-01 gerekir.
- **r1 (2026-11-25, `9eb3c649a`)** — ilk taslak.
