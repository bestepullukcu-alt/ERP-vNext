# WP-0175-Q5-03 — MOD-0175 `listHoldsBySource`: bir kaynak belgenin karantina kayıtları (`GET /api/quarantine/holds/by-source`)

Tarih: 2026-12-04 · Veren: merkez CT (Beste adına) · Durum: **hazır (ready) — G-1/G-2 sahip kararı BBB-7 ile (bilinçli istisna, `pack_approval.py` kırmızı kalır), G-5 BBB-8 ile kapandı (`ct-owner-decisions-2026-12-04-11.md`); kod sırası CT kuyruğunda (MOD-0186 İş A'dan sonra)**

> Bu belge kod, commit, push, PR ya da dağıtım izni değildir. Paket ile bu iş notu çelişirse **paket geçerlidir**; çelişkiyi CT'ye
> yaz, kendin çözme.

- **Kimlik:** WP-0175-Q5-03 = paketteki **FU-0175-Q5-03**. **Modül:** MOD-0175 Quarantine / Blocked Stock (supply-chain-execution,
  kiracı modülü). Servis `Diten.InventoryService`, port **5067** (AGENTS.md §3 tablosu, `:81`; `gateway/Diten.ApiGateway/ocelot.json`
  `/api/quarantine` ve `/api/quarantine/{everything}` → `localhost:5067`, `fc350594e`'de ölçüldü). Paketin ön bilgisindeki
  "Diten.InventoryService (5066, …)" §3 ile çelişir; port §3'ten alınır (K-8).
- **Kimlik ön kontrolü:** `PYTHONUTF8=1 python3 .antigravity/scripts/verify_module_id.py . --check-id MOD-0175 --name "Quarantine / Blocked Stock"`
  → `OK  MOD-0175: proven against Blueprint/registry.`, çıkış 0 (2026-12-04, bu worktree). Yeni kimlik açılmadı.
- **Paket:** `execution/domains/supply-chain-execution/module-packs/MOD-0175-quarantine-blocked-stock.md`, ön bilgi `status: ready-for-dev`.
  LF sha256 `4796743f63b6a7a972c8fced2619688705f52be44098ebc2e4ced4c436b369da` — bu worktree `HEAD`, MVP-1 hattı `fc350594e` ve
  `origin/main` `fa6b5d517`'de **aynı** (ölçüldü: `git show <ref>:… | tr -d '\r' | sha256sum`).
- **İşin paketteki kaydı:**
  - Q5 açıkları `:1412` — "**O-Q5-3** — `listBySource` is not served."
  - Q5 CT kabulü (2026-10-09) kararları `:1426` — "**O-Q5-3** `listHoldsBySource` not served → **FU-0175-Q5-03**, with MOD-0177 recall
    (its first consumer)."
  - Pakette bu FU için kapsam, kabul ölçütü ya da dosya listesi **yok** (`grep -n "Q5-03"` → yalnız `:1426`) → G-2.
- **Öteki kayıtlar:**
  - MOD-0177 paketi `MOD-0177-recall-readiness.md:1339` **O-R3-5** "`listHoldsBySource` still not served by 0175"; CT kabulü `:1343`
    "O-R3-5 → FU-0175-Q5-03".
  - Sözleşme notu: QUARANTINE 1.3.0 `listHoldsBySource`'u MOD-0177 için tarif etti (changelog, `quarantine.openapi.yaml:18`).
  - Kod: `QuarantineController.cs:21-22` "The by-source list is frozen in the contract and not served yet (FU-0175-Q5-03, with MOD-0177)".
- **Tetikleyen kusur:** MOD-0186 DL-6 canlı turu **CT-T1** — `docs/records/audits/2026-12/mod-0186-dl6/ct-canli-tur-01.md`
  (dal `feature/sce/mod-0186-dl6-correlation-root`, commit `4f54ec3c7`): İade Ayrıntı sayfasındaki "Karantina kayıtları" kutusu
  "yüklenemedi", `GET /SupplyChain/Returns/api/{returnId}/holds` → 503 `DEPENDENCY_UNAVAILABLE`. Teşhis (§4.1): `by-source`
  `holds/{holdId}` rotasına düşüp 404 alıyor; Web adaptörü bunu 503'e çeviriyor; Gateway rotası ve port doğru. Karar: "**İş B açılır**
  (MOD-0175, FU-0175-Q5-03; XMC-001 onayı Beste'den)".
- **Sahip onayı:** Beste (sahip) 2026-12-04'te bu işin açılmasını onayladı (XMC-001: CT-T1'in çözümü). Onayın yazılı yeri bugün
  yukarıdaki tur kaydının §4.1 satırıdır. Bu satır yalnız **işin açılmasını** onaylar; kodlama yetkisi değildir (G-2).
- **Ölçüm tabanı:** bu worktree `HEAD` `8ded6cb23` (ayrık; `ef2fa3821`'den), MVP-1 hattı `fc350594e`, `origin/main` `fa6b5d517`.
  Kaynaklar `git show` / `git grep` ile okundu. Karantina dosyaları (`QuarantineController.cs`, sözleşme, fikstürler) `HEAD` ile
  `fc350594e` arasında **farksız**. `SupplyChainReturnsController.cs` farklı; bu notta onun satır numaraları **`fc350594e`'dendir**.
  Build, test ve canlı ölçüm **koşulmadı**.

## 0. Başlama kapıları (fail-closed — biri tutmazsa kod yok)

| # | Kapı | Bugün (ölçüm, 2026-12-04) | Kim |
|---|---|---|---|
| G-1 | **Paket onaylı.** `PYTHONUTF8=1 python3 scripts/pack_approval.py check execution/domains/supply-chain-execution/module-packs/MOD-0175-quarantine-blocked-stock.md --ref <dal başı>` → "onaylı", çıkış 0 | **Ölçülemedi / satır yok.** `execution/approvals/approvals.tsv`'de bu paket yolu için **hiç satır yok** (`grep -n MOD-0175 approvals.tsv` → yalnız `MOD-0175-FU01-…` satırları 65, 70, 76). Paket `approvals.tsv` öncesi dönemde `ready-for-dev` oldu (ön bilgi `status_note`: "ready-for-dev (owner) 2026-10-08"); MVP-1 kapanışı `docs/records/audits/2026-10/mvp1-closure-rep001/ct-decision-mod-0175-2026-10-21.md` `decision: accepted`. `pack_approval.py check … --ref HEAD` (bu worktree) → "sonuç: onay dosyası güvenilmez — hiçbir onay geçmez", **çıkış 1** (bu ayrık hatta `approvals.tsv` `d7ee584cbb78` ve `aaf5214ee2aa` commit'lerinde yalnız ekleme değil). `--ref origin/main` → "**sonuç: onay yok — paket kural başlangıcından sonra değişti; onay satırı gerekli**", **çıkış 1**. Kapı **KAPALI** → K-1 (paket için onay satırı gerekir) | CT ölçer, Beste karar verir |
| G-2 | **Kodlama yetkisi:** FU pakette yetkili mi? | **Hayır (ölçüldü).** Paket FU'yu yalnız **adlandırır** (`:1426`); kapsam, AC, dosya listesi, sabotaj yok. Sözleşme operasyonu FROZEN 1.4.0'da zaten tanımlı (`quarantine.openapi.yaml:69-79`) ama sözleşme kodlama yetkisi değildir. Beste'nin 2026-12-04 onayı işin **açılmasıdır** (CT-T1 §4.1). **Açık soru K-1:** bu iş notu + karar kaydı kodlama yetkisi sayılır mı (WP-0140-CURSOR-FIX-01 AAA-2 emsali), yoksa paket revizyonu (FU-0175-Q5-03 bölümü) + yeniden onay mı gerekir? Karar yazılıp `main`'e girmeden kod yok | Beste (yetki), Ali (paket yeniden onayı gerekirse) |
| G-3 | **Sözleşme.** `listHoldsBySource` FROZEN ve kod değişikliği sözleşme gerektirmiyor | **Karşılandı.** `quarantine.openapi.yaml` `version: 1.4.0`, `x-status: FROZEN` (`:12-13`); yol `:69-79`, `x-permission: quarantine.holds.read`, parametreler `sourceModule`, `sourceDocumentId` (ikisi `required`), yanıt `200` = `HoldRef` dizisi, özet "≤ 200". Sözleşme **değişmez** (Bölüm 2.3) | — |
| G-4 | **İzin anahtarı gerçekten var** | **Karşılandı.** `QuarantinePermissions.cs:10` `HoldsRead = "quarantine.holds.read"`; `All` listesinde (`:32`); manifestte bildirilir (`Api/ModuleRegistration/QuarantineBlockedStockManifestProvider.cs` `QuarantinePermissions`'ı kullanır); sözleşme `x-permissions.owned` (`:33`); Web tüketici sabiti `SupplyChainReturnsController.cs:391` `QuarantineHoldsRead = "quarantine.holds.read"`. Yeni anahtar **yok** | — |
| G-5 | **Dal ve çalışma yeri** | **Yazılı karar yok.** Öneri (bellek kuralı "tek çalışma dalı"): kod MVP-1 hattında, `feature/sce/mod-0173-inventory-ledger-valuation` (ana checkout `fc350594e`); derleme / test / sabotaj **ayrık worktree**'de (Inventory 5067 ana checkout'tan `dotnet watch` ile koşar). Alternatif: `origin/main`'den kısa dal + ayrı PR (DL-6 emsali P-5). → K-2 | Beste |
| G-6 | **Aynı dosyada açık iş** | **Ölçüldü, çakışma görülmedi:** `git grep -n "QuarantineController\|QuarantineRepository" -- execution/domains/supply-chain-execution/work-packs` → 0 satır. Not: `ExpiryQuarantineTypeExemptionTests` `QuarantineApplyEngine` satırını sabitler — bu iş o dosyaya **dokunmaz**. İş başında `git log -1 --format=%h -- <Bölüm 3 dosyaları>` yeniden ölçülür | CT |
| G-7 | **Tüketici dalı** | MOD-0186 Web adaptörü (`SupplyChainReturnsController.Holds`) MVP-1 hattında (`fc350594e`) var; bu worktree `HEAD`'inde de var (satırlar farklı). Kod G-5'teki dalda yazılır | CT |

**Kapı durumu: KAPALI.** Açılması için G-1 (onay satırı ya da sahibin "eski onay geçerli" kararı), G-2 (kodlama yetkisi, K-1) ve G-5
(dal, K-2) gerekir. G-3, G-4, G-6 iş başında yeniden ölçülür.

## 1. Kök neden (kod okuması, ölçüldü)

| Yer | Ne oluyor |
|---|---|
| `services/Diten.InventoryService/src/Diten.InventoryService.Api/Controllers/Quarantine/QuarantineController.cs:21-22` | Başlık yorumu: by-source listesi sözleşmede, sunulmuyor |
| aynı dosya `:35-42` `[HttpGet("holds")]` | `listHolds` — `by-source` buraya girmez |
| aynı dosya `:44-47` `[HttpGet("holds/{holdId}")]` | `GET holds/by-source` bu rotaya düşer, `holdId = "by-source"` |
| `…Application/Features/Quarantine/Handlers/QueryHandlers.cs:199-201` | `TryParseId("by-source")` başarısız → `404 QUARANTINE_HOLD_NOT_FOUND` |
| `QuarantineController.cs:303-313` `CompanyChecked` | 404'ü olduğu gibi geçirir (kimlik Guid değil) |
| `frontend/Diten.Web/Controllers/SupplyChainReturnsController.cs:292-293` (`fc350594e`) | `GatewayGetAsync("/api/quarantine/holds/by-source?sourceModule=MOD-0186&sourceDocumentId={returnId:D}")`; 200 değilse `PickerFailure(status)` |
| aynı dosya `:430-434` `PickerFailure` | 401/403 → aynen, **öteki her durum (404 dahil) → 503 `DEPENDENCY_UNAVAILABLE`** |

Sonuç: sunucu ucu eklendiğinde Inventory 200 + dizi döner; Web adaptörü **değişmeden** çalışır (Bölüm 5).

## 2. Kapsam

### 2.1 Uç

- **Yeni eylem** `QuarantineController`'da: `[HttpGet("holds/by-source")]`, `[HasPermission(QuarantinePermissions.HoldsRead)]`,
  `[FromQuery] string? sourceModule`, `[FromQuery] string? sourceDocumentId`. Gövde iş kuralı taşımaz (dosya başı kuralı);
  `IMediator` ile yeni sorguya gider (`ListHoldsBySourceQuery`, `Application/Features/Quarantine/Queries/QuarantineQueries.cs`).
- **Rota önceliği:** `holds/by-source` sabit segmenttir. ASP.NET Core öznitelik yönlendirmesinde sabit segment `{holdId}`
  parametresinden önce eşleşir (bildirim sırasından bağımsız). Bu yine de **testle** sabitlenir (AC-5). `holds/{holdId}`'e
  `by-source` için özel dal yazılmaz; `GetHold` davranışı değişmez.
- **Yalnız GET.** `PATCH /holds/by-source` gibi bir yöntem eklenmez. `PATCH holds/{holdId}` ile `holdId = by-source` bugünkü gibi
  404 kalır (AC-5c).

### 2.2 Davranış

- **Süzgeç:** çağıranın kiracısı + şirket kapsamı + silinmemiş (`QuarantineRepository.Scope<T>()` `:68-70`: `TenantId`, `LegalEntityId`,
  `IsDeleted = false`) **ve** `SourceDocument.Module == sourceModule` **ve** `SourceDocument.Id == sourceDocumentId`. Kiracı ve şirket
  token'dan / W-0173-02 kapsamından gelir; istekte kiracı ya da şirket parametresi **yoktur**. Sabit ya da varsayılan kiracı yazılmaz.
- **Kiracılar arası:** başka kiracının ya da başka şirketin belgesine ait kayıt **dönmez**; yanıt **200 + boş dizi**. Gerekçe:
  sözleşme bu operasyon için yalnız `200` tanımlar (`:78-79`); "another tenant → 404" kuralı (`info.description`) tek kayıt
  okumalarına (`getHold`) aittir. Boş liste var olmayan belge ile başka kiracının belgesini **ayırt ettirmez** (sızıntı yok).
  `X-Legal-Entity-Id` başlığıyla izinsiz şirket istenirse mevcut kapsam ara katmanı `403 CROSS_LE_FORBIDDEN` döner (değişmez).
- **Eşleşme:** `ordinal` tam eşitlik. `sourceDocumentId` bir Guid olarak çözülebiliyorsa `ToString("D")` (küçük harf) biçimine
  çevrilerek aranır. Ölçülen yazıcılar küçük harf `D` yazar: MOD-0186 `CustomerReturnMovementMapper.cs:41`
  `returnId.ToString()` (`fc350594e`) → `QuarantineIntake.cs:118-124` `SourceDocument.Id = transaction.SourceDocumentId`. → K-4.
- **Durumlar:** kaydın durumundan bağımsız hepsi döner (`Open`, `DecisionPending`, `Decided`, `Voided`). Web adaptörü `status`'u
  gösterir (`HoldLink`, `SupplyChainReturnsController.cs:323-324`). → K-5.
- **Sıra ve sınır:** `EnteredAtUtc` artan, eşitlikte `HoldNumber` ordinal artan; **en çok 200** öğe (sözleşme özeti "≤ 200").
  Sayfalama ve kesilme işareti yok (sözleşmede yok). 200'ü aşan kaynak bugün beklenmez (bir iade / geri çağırma vakası / GRN satır
  sayısı); aşarsa ilk 200 döner. → K-6.
- **Gövde:** `HoldRef[]` — `listHolds` sayfa öğesiyle **aynı eşleme** (`QuarantineMapping.HoldRef(...)`, lot bilgisi
  `QuarantineFacts.LotsAsync`, `activeDecision` `QuarantineReads.ActiveAsync`, ayarlar `SettingsAsync`). Yeni DTO yok; dönüş tipi
  `Response<IReadOnlyList<HoldRefDto>>` (gerçek tip adı iş başında `ListHoldsHandler` dönüşünden ölçülür). Gövde sarmalanmaz
  (sözleşme R-1: "unwrapped success body").
- **Okuma anında uzlaştırma yok:** `listHolds`'un "read-time reconciliation" yan etkisi bu uca **eklenmez** (salt okunur, yan etkisiz).
  → K-7.
- **Doğrulama:** `sourceModule` ya da `sourceDocumentId` yok / boş / yalnız boşluk ya da `QuarantineContract.MaxTextLength`'ten uzun →
  **400 `INVALID_REQUEST`** (`QuarantineSupport.Invalid<T>`, mevcut desen `QueryHandlers.cs:131,141`); hiçbir şey okunmaz. Sözleşme bu
  operasyona `400` yazmıyor → K-3.
- **İzin:** `quarantine.holds.read`; izinsiz → 403 (mevcut `HasPermission` davranışı); token yok → 401.
- **Denetim (AUD-001):** okuma ucu; denetim satırı yazmaz.

### 2.3 Değişmeyenler (bağlayıcı)

- `docs/analysis/contracts/quarantine.openapi.yaml` (**sürüm 1.4.0 kalır**; yeni fikstür yok — `Contract/Fixtures/quarantine-v1.3.0.openapi.yaml`
  1.4.0'ın karşılaştırma tabanıdır ve sha'sı sabittir, `QuarantineContractTests.cs:59-66`).
- `GetHold`, `ListHolds`, `UpdateHold` ve öteki bütün eylemler; `CompanyChecked`; intake, kaynak ters kaydı, geri çağırma portu.
- `QuarantinePermissions.cs`, manifest sağlayıcısı, `ocelot.json`, `gateway/**`, `.antigravity/**`, `_Layout.cshtml`, paket dosyaları.
- Web: `SupplyChainReturnsController.cs`, `details.js`, `.resx` (Bölüm 5). MOD-0177 Recall kodu.

## 3. İzinli ve yasaklı dosyalar

Önek `S = services/Diten.InventoryService/src/Diten.InventoryService.`, `T = services/Diten.InventoryService/tests/Diten.InventoryService.Tests`.

| # | Dosya | Değişiklik |
|---|---|---|
| A1 | `S.Api/Controllers/Quarantine/QuarantineController.cs` | Yeni `ListHoldsBySource` eylemi (2.1); başlık yorumu `:16-23` "not served yet" cümlesi güncellenir |
| A2 | `S.Application/Features/Quarantine/Queries/QuarantineQueries.cs` | `ListHoldsBySourceQuery(string? SourceModule, string? SourceDocumentId)` |
| A3 | `S.Application/Features/Quarantine/Handlers/QueryHandlers.cs` | `ListHoldsBySourceHandler` (2.2); mevcut handler'lar değişmez |
| A4 | `S.Domain/Quarantine/Repositories/QuarantineRepositories.cs` | `IQuarantineRepository.ListHoldsBySourceAsync(string module, string documentId, int limit, CancellationToken)` |
| A5 | `S.Persistence/Quarantine/QuarantineRepository.cs` | Uygulama: `Scope<QuarantineHold>()` **zorunlu** + iki eşitlik + sıra + `Limit(200)` |
| A6 | `S.Persistence/Quarantine/QuarantineIndexConfiguration.cs` | (K-9 kararına bağlı) benzersiz **olmayan** indeks `{ TenantId, LegalEntityId, SourceDocument.Module, SourceDocument.Id }` (DB-001 tenant-first) |
| T1 | `T/Api/` altında yeni `HoldsBySourceApiTests.cs` (emsal `T/Api/HoldNoteLockTests.cs` gerçek host deseni) | AC-1…AC-8 |
| T2 | `T/Quarantine/` altında yeni ya da mevcut indeks testi (A6 seçilirse) | indeks adı ve anahtarları |

**Yasak (dokunmadan dur, CT'ye yaz):** `docs/analysis/contracts/**` ve `T/Contract/Fixtures/**`; `QuarantinePermissions.cs`;
`QuarantineApplyEngine.cs` (satır sabitleyen koruma); `QuarantineIntake.cs`, `QuarantineSourceReversal*.cs`, Recall dosyaları;
`frontend/**` (XMC-001: MOD-0186 Web'i bu işin kapsamında değildir); `services/Diten.SupplyChainService/**`; `gateway/**`, `ocelot.json`;
`.antigravity/**`; paket dosyaları; `execution/approvals/**`.

## 4. Kabul ölçütleri

Gerçek host + gerçek Mongo (Inventory takımının kendi replica set'i, Bölüm 7). Hata kodları **adıyla** doğrulanır.

- **AC-1 (sözleşme şekli):** fikstür: aynı kiracı ve şirkette `SourceDocument = { MOD-0186, CUSTOMER_RETURN, R1 }` taşıyan iki kayıt,
  `{ MOD-0186, …, R2 }` bir kayıt, `{ MOD-0177, RECALL_CASE, C1 }` bir kayıt. `GET /api/quarantine/holds/by-source?sourceModule=MOD-0186&sourceDocumentId=R1`
  → **200**, gövde **dizi**, tam 2 öğe (R1'inkiler), her öğe sözleşmenin `HoldRef` şemasına uyar (zorunlu alanlar `:517`, `holdNumber`
  deseni `^KRN-\d{4}-\d{4,}$`), `sourceDocument.module/id` istenenle aynı. Şema doğrulaması `quarantine.openapi.yaml`'dan okunur,
  kopyasından değil.
- **AC-2 (MOD-0177 eşi):** `sourceModule=MOD-0177&sourceDocumentId=C1` → 1 öğe, `source = Recall` (QUARANTINE 1.3.0 tarifi).
- **AC-3 (kiracı izolasyonu):** B kiracısında `{ MOD-0186, R1 }` taşıyan kayıt var; A kiracısının kullanıcısı aynı sorguyla yalnız A'nın
  kayıtlarını alır; A'da hiç yoksa **200 + `[]`** (404 değil, 403 değil). Aynı testte B'nin kaydının kimliği gövdede geçmez.
- **AC-4 (şirket izolasyonu ve silinmiş kayıt):** aynı kiracıda başka şirketin (`LegalEntityId`) `{ MOD-0186, R1 }` kaydı dönmez;
  `IsDeleted = true` kayıt dönmez.
- **AC-5 (rota önceliği):**
  - a) `GET /api/quarantine/holds/by-source?…` `ListHoldsBySource`'a gider: 200 + dizi (bugünkü 404 `QUARANTINE_HOLD_NOT_FOUND` değil).
  - b) `GET /api/quarantine/holds/{gerçek holdId}` hâlâ `getHold`: 200 + `HoldDetail` + `ETag`.
  - c) `PATCH /api/quarantine/holds/by-source` bugünkü davranışını korur (iş başında ölçülür ve aynen sabitlenir).
- **AC-6 (izin):** `quarantine.holds.read`'siz kullanıcı → 403; token yok → 401. Eylemde `[HasPermission(QuarantinePermissions.HoldsRead)]`
  var (`AuthorizationGuardTests` / `AnyPermissionEndpointTests` yeşil kalır).
- **AC-7 (doğrulama):** `sourceModule` yok, `sourceDocumentId` yok, ikisi boş, ikisi yalnız boşluk, sınırdan uzun → 400
  `INVALID_REQUEST` (K-3 kararına göre; karar "boş liste" olursa AC bu karara göre yazılır).
- **AC-8 (sınır ve sıra):** aynı kaynağa 201 kayıt → 200 öğe; sıra `EnteredAtUtc` artan, eşitlikte `HoldNumber`. `Voided` kayıt da
  listede (K-5 kararına göre).
- **AC-9 (değişmezlik):** `QuarantineContractTests` (sürüm 1.4.0, fikstür sha'ları) değişmeden yeşil; `git diff --stat -- docs/analysis/contracts services/Diten.InventoryService/tests/Diten.InventoryService.Tests/Contract/Fixtures` boş.
- **AC-10 (gerileme):** Inventory **tam** takımı (süzgeçsiz) ve mimari testler: iş başına göre yeni kırmızı yok; atlanan Mongo testi yok.
- **AC-11 (canlı, E4 — Bölüm 6):** İade Ayrıntı sayfasında "Karantina kayıtları" kutusu yüklenir; Gateway üzerinden by-source 200.

## 5. Web adaptörü — değişiklik gerekiyor mu?

**Hayır (çıkarım, kod okumasıyla).** Gerekçe (`fc350594e`):

- Adaptör yalnız 200 + JSON dizi bekler (`SupplyChainReturnsController.cs:293-294`). Bu iş sonrası Inventory her geçerli istekte 200
  + dizi döner; kiracılar arası ve bulunmayan belge için de **boş dizi** (2.2). Boş dizi adaptörde `lines[*].holds = []`,
  `other = []` üretir; hata değildir.
- İstek yolu ve sorgu dizgesi sözleşmeyle aynı (`:292`; Web testi `SupplyChainReturnsControllerTests.cs:638` bunu sabitler).
- Eşleme alanları sözleşmede zorunlu: `item.skuId` (`ItemRef` `:417`), `lot.lotId` (`LotInfo` `:421`), `holdId`, `holdNumber`, `status`.
- İzin kapısı ve UAS-001 (RB-10) Web'de zaten var (`:288`); değişmez.
- 404 → 503 eşlemesi (`:430-434`) bu işten sonra by-source için tetiklenmez. Eşlemenin kendisi MOD-0186'nındır; değiştirmek **kapsam
  dışı** (XMC-001). Not: Inventory bu sürüme geçmeden Web canlıya çıkarsa kutu yine 503 gösterir — dağıtım sırası Inventory önce.
- 400 (K-3) Web'den gelmez: Web iki parametreyi her zaman dolu gönderir (`returnId:guid` rota kısıtı).

Ölçülmedi: Web testlerinin gerçek Inventory'ye karşı koşusu (Web testleri sahte Gateway kullanır, `:590`).

## 6. Canlı doğrulama (E4, Gateway 5000 üzerinden; geliştirici filo başlatmaz, CT/Beste yürütür)

**Ölçülen (tur kaydı, `ct-canli-tur-01.md` §1):** iade `23d0dc4a-e84d-4372-b2f7-518d9136fdb2` (RMA-23D0DC4AE84D4372B2F7518D9136FDB2)
Teslim al adımında D01 / KBL-01'e alındı; satır 1 "Stok kaydedildi" (Posted, `EvidenceType = inventory-customer-return`). Karantina
kaydının oluşup oluşmadığı **ölçülmedi**.

**Çıkarım (kod okuması, ölçülmedi):**
- MOD-0186 hareketi `movementType = CUSTOMER_RETURN`, `toStockStatus = QUARANTINE`, `sourceModule = "MOD-0186"`,
  `sourceType = "CUSTOMER_RETURN"`, `sourceDocumentId = returnId`, `toLocationId` verildiyse onu taşır
  (`CustomerReturnMovementMapper.cs:15-16, 29-47`, `fc350594e`).
- Inventory intake (`QuarantineIntake.TargetOf`, `:45-60`) giriş sınıfı, `ToStockStatus ∈ HoldStatuses`, depo ve lokasyon dolu ise
  **Hold** açar; `Source = CustomerReturn` (`:63-69`); `SourceDocument = { Module = MOD-0186, Type = CUSTOMER_RETURN, Id = returnId,
  Number = hareket numarası }` (`:118-124`). Lokasyonsuz teslim almada (`toLocationId` yok) kayıt **açılmaz** → by-source boş döner.
- Dolayısıyla turdaki iade için en az bir `KRN-2026-…` kaydı beklenir.

**Adımlar (iş birleştikten ve Inventory yeniden başlatıldıktan sonra):**
1. Salt okunur Mongo ölçümü (Inventory geliştirme veritabanı): `quarantine` kayıt koleksiyonunda `SourceDocument.Module = "MOD-0186"`,
   `SourceDocument.Id = "23d0dc4a-…"` olan kayıt(lar) — sayı, `HoldNumber`, `Status`, `TenantId`, `LegalEntityId` (GMG). Koleksiyon
   adı `QuarantineCollections.Holds`'tan okunur. Yazma yok.
2. Tarayıcı → Web 5001 → İade Ayrıntı (`/SupplyChain/Returns/Details/23d0dc4a-…`): "Karantina kayıtları" kutusu yüklenir; satır 1'in
   altında `KRN-…` bağlantısı (ya da eşleşmezse "diğer" listesinde); ağ kaydında `…/api/{returnId}/holds` → 200.
3. Eski iade `23662329…` (CT-T1'de de 503) için aynı kutu: 200; kayıt yoksa boş durum (hata değil).
4. `quarantine.holds.read`'siz kullanıcı: kutu yok, istek yok (RB-10, değişmeden).
5. Sonuç CT-T1 satırının kapanışı olarak tur kaydına yazılır.

Mongo'da kayıt **yoksa** bu işin kusuru değildir: intake'in MOD-0186 hareketini neden almadığı ayrı teşhis edilir (K-10).

## 7. Test ortamı ve komutlar

- **Çalışma yeri:** ana checkout'ta derleme / test / sabotaj **yok** (Inventory 5067 oradan `dotnet watch` ile koşar). Ayrık worktree,
  LF: `git -c core.autocrlf=false worktree add --detach <yol> <taban>`.
- **Mongo:** Inventory takımı kendi geçici replica set'ini başlatır; **`INVENTORY_TEST_MONGO` boş bırakılır**. **27017 kullanılmaz**
  (ortak geliştirme Mongo'su). Aynı anda **tek** Inventory koşusu; Platform testleriyle paralel koşturma yok.
- **Komut (süzgeçsiz, çıktı dosyaya, boru yok):**
  `dotnet test services/Diten.InventoryService/tests/Diten.InventoryService.Tests/Diten.InventoryService.Tests.csproj -c Release --logger "trx;LogFileName=wp-0175-q5-03.trx" > <kanıt klasörü>/inventory-suite.txt 2>&1`
- **Mimari:** `dotnet test tests/architecture/TenantArchitecture.ArchitectureTests/TenantArchitecture.ArchitectureTests.csproj -c Release > <kanıt klasörü>/architecture.txt 2>&1`
- İş başında (değişiklikten önce) aynı iki koşu yapılır, sayılar yazılır; taban kırmızıları adıyla, aynı gün `main`'de ölçülerek ayrılır.
- Web takımı bu işte koşulmaz (Web dosyası değişmez); CT kabulünde `SupplyChainReturnsControllerTests` ayrıca koşulabilir.

## 8. Sabotaj listesi (üretim kodunda tek değişiklik; her biri kırmızı, sonra bayt-eşit geri al)

| S | Geçici değişiklik | Kırmızıya dönmesi gereken |
|---|---|---|
| S1 | Depo sorgusunda `Scope<QuarantineHold>()` yerine yalnız `SourceDocument` eşitlikleri (kiracı süzgeci yok) | AC-3 |
| S2 | `Scope` yerine yalnız `TenantId` eşitliği (şirket ve `IsDeleted` yok) | AC-4 (iki alt durum) |
| S3 | Yeni eylemin rotası `holds/by-source` → `holds/bysource` (ya da eylem silinir) | AC-5a (istek yeniden `getHold`'a düşer, 404) |
| S4 | Eylemden `[HasPermission(...)]` silinir | AC-6 (ve `AuthorizationGuardTests`) |
| S5 | `SourceDocument.Module` eşitliği silinir (yalnız `Id`) | AC-1 / AC-2 (yanlış modülün kaydı döner — fikstürde aynı `Id`'yi iki modülde kullan) |
| S6 | `Limit(200)` → `Limit(201)` ya da silinir | AC-8 |
| S7 | Boş sonuçta 404 döndürülür | AC-3 (boş dizi beklenir) |
| S8 | Doğrulama dalı silinir (boş parametre süzgeçsiz okur) | AC-7 |
| S9 | Sıralamadan `HoldNumber` eşitlik dalı silinir | AC-8 sıra kontrolü (fikstürde aynı `EnteredAtUtc`) |

Her biri: değişiklik + kırmızı test adı + çıktı özeti → geri al (sha256 eşit) → yeşil; `git status` temiz; hiçbiri commit'e girmez.
"Sabotaj kanıtı olmayan guard, guard değildir": S1 ve S2 kırmızıya dönmezse iş **bitmemiştir**.

## 9. Kurallar

- **Git:** `main`'e commit / push yok; stage yalnız açık dosya yoluyla; push / PR / merge yalnız açık onayla; push öncesi `origin/main`
  birleştirilir; yıkıcı git komutu yok; `--no-verify` yok.
- **Dil:** ekranda yeni metin yok; `.resx` değişmez. API hata kodu `INVALID_REQUEST` mevcuttur.
- **Kayıt kodu (RCS-001):** yeni kayıt türü yok.
- **XMC-001:** Web, SupplyChain, Recall, sözleşme dosyalarında düzeltme gerekirse dokunmadan dur ve sor.
- **Port:** yalnız §3 tablosu (Inventory 5067, Gateway 5000, Web 5001). Test için açılan geçici portlar takımın kendi seçimidir.

## 10. Açık sorular

| # | Soru | Sahip | CT önerisi | Durum |
|---|---|---|---|---|
| K-1 | Bu işin **kodlama yetkisi** nereden gelir? Paket FU'yu yalnız adlandırıyor, kapsamını yazmıyor; ana paketin `approvals.tsv`'de satırı yok ve `pack_approval.py` `origin/main`'de "onay yok — onay satırı gerekli" diyor | Beste (yetki); onay satırı / paket revizyonu Ali (GMG-ERP, yazan ≠ onaylayan) | İki adım: (1) mevcut paket baytlarına onay satırı (ya da FU-0175-Q5-03 bölümü eklenmiş küçük revizyon + onay); (2) bu iş notu kapsamı sınırlar. Yalnız karar kaydıyla gitmek (AAA-2 emsali) mümkün ama G-1 aracı yine kırmızı kalır | **karar BBB-7** — karar kaydı + bu iş notu yeter (AAA-2 emsali, bilinçli istisna); G-1 aracı kırmızı kalır, PR'da açıklanır (`ct-owner-decisions-2026-12-04-11.md`) |
| K-2 | Hangi dalda yazılır? | Beste | Tek çalışma dalı (MVP-1 hattı, `feature/sce/mod-0173-inventory-ledger-valuation`), ayrık worktree'de derleme; modül sonunda tek PR | **karar BBB-8** — tek çalışma dalı (MVP-1 hattı), ayrık worktree'de derleme/test (`ct-owner-decisions-2026-12-04-11.md`) |
| K-3 | Eksik ya da boş parametre: 400 mü, boş liste mi? Sözleşme bu operasyona `400` yazmıyor | merkez CT (sözleşme sahibi) | 400 `INVALID_REQUEST`, sözleşme değişmeden (genel hata şeması). Sözleşmeye `400` eklemek ayrı eklemeli sürüm ister; bu işte yok | **CT kararı** — öneri kabul: 400 `INVALID_REQUEST`, sözleşme değişmez |
| K-4 | `sourceDocumentId` büyük/küçük harf: Guid ise küçük harfe çevirelim mi? | merkez CT | Evet, Guid çözülürse `D` biçimi; değilse ordinal tam eşitlik | **CT kararı** — öneri kabul |
| K-5 | Kapanmış (`Decided`) ve iptal edilmiş (`Voided`) kayıtlar listede olsun mu? | Beste | Evet, hepsi; kullanıcı iadeden doğan kaydın sonucunu da görmeli. Web zaten durumu gösteriyor | **karar BBB-9** — hepsi listelenir (`ct-owner-decisions-2026-12-04-11.md`) |
| K-6 | 200'den fazla kayıt olursa ne olur? Sözleşmede sayfalama ya da "kesildi" işareti yok | merkez CT | İlk 200 (sabit sıra); bugün gerçekçi değil. Gerekirse ayrı eklemeli sürüm | **CT kararı** — öneri kabul: ilk 200, sabit sıra |
| K-7 | `listHolds` gibi okuma anında karar uzlaştırması yapılsın mı? | merkez CT | Hayır; salt okunur kalsın. Durum, kayıt sayfasında `getHold` ile uzlaşır | **CT kararı** — öneri kabul: uzlaştırma yok |
| K-8 | Paketin ön bilgisinde Inventory portu 5066 yazıyor; §3 ve `ocelot.json` 5067 | CT (paket yazarı) | §3 geçerli; paket bir sonraki revizyonda düzeltilir. Bu iş paket dosyasına dokunmaz | **CT kararı** — öneri kabul; paket revizyonunda düzeltilir |
| K-9 | `SourceDocument` için yeni Mongo indeksi eklensin mi? | merkez CT | Evet, `{ TenantId, LegalEntityId, SourceDocument.Module, SourceDocument.Id }`, benzersiz değil (DB-001). Hayır denirse A6/T2 düşer | **CT kararı** — öneri kabul: indeks eklenir |
| K-10 | Canlıda iadeye bağlı karantina kaydı yoksa (intake almadıysa) ne yapılır? | Beste | Ayrı teşhis işi (MOD-0175 intake / MOD-0186 hareket alanları); bu işin kabulü yalnız ucun doğru çalışmasıdır | **karar BBB-10** — öneri kabul: ayrı teşhis işi (`ct-owner-decisions-2026-12-04-11.md`) |
| K-11 | MOD-0177 (Recall) bu ucu bugün kullanıyor mu, kullanmalı mı? | MOD-0177 sahibi (Beste) | Bugün kullanmıyor (Inventory testlerinde `by-source` çağrısı yok; ölçüldü). Recall ekranına bağlanması ayrı iş | **karar BBB-10** — öneri kabul: bağlama ayrı iş (`ct-owner-decisions-2026-12-04-11.md`) |

## 11. Ölçüm kaydı (bu taslak için)

- `verify_module_id.py --check-id MOD-0175` → OK, çıkış 0.
- `pack_approval.py check … --ref HEAD` → "onay dosyası güvenilmez — hiçbir onay geçmez", çıkış 1 (bu ayrık hattın
  `approvals.tsv` geçmişi yalnız ekleme değil).
- `pack_approval.py check … --ref origin/main` (`fa6b5d517`) → "onay yok — paket kural başlangıcından sonra değişti; onay satırı
  gerekli", çıkış 1.
- Paket sha256 üç ref'te eşit (`4796743f…`).
- `approvals.tsv`'de ana paket satırı yok; FU01 satırları 65, 70, 76.

**Tahmini boyut:** küçük (S). Üretim kodu ~80-120 satır (eylem, sorgu, handler, depo yöntemi, isteğe bağlı indeks); testler ~250-350
satır; bir geliştirici günü + bir Inventory tam koşusunun iki katı (önce / sonra) + sabotajlar.

## 12. Teslim raporu

1. G-1…G-7 ölçümleri (`pack_approval.py` çıktısı dahil), dilim başı HEAD, ayrık worktree yolu, LF kanıtı.
2. Commit listesi (SHA + ileti, `feat(sce): MOD-0175 FU-0175-Q5-03 — listHoldsBySource`).
3. Inventory ve mimari sayıları (önce / sonra; kırmızılar adıyla; atlanan 0).
4. AC-1…AC-10 test adı + sonuç; AC-11 "canlı turda".
5. S1…S9 çıktıları (kırmızı test adı, geri alma sha256, yeşil).
6. `git diff --name-only` (yalnız Bölüm 3 tablosu) ve sözleşme / fikstür farkı boş kanıtı.
7. Açık noktalar ve CT'ye sorular.

## Ek CT-1 — izinli listeye eklenen iki test dosyası (merkez CT kararı, 2026-12-04)

- **Neden:** Geliştirici ilk tam koşuda tek kırmızı ölçtü: `QuarantineContractTests.Every_route_slices_Q1_to_Q5_serve_is_an_operation_of_the_contract` sunulan rota sayısını 23'e sabitliyor; yeni uç bunu 24 yapıyor. Dosya §3 listesinde değildi; geliştirici dokunmadan durdu (doğru davranış).
- **Karar (Q-A):** AC-9'un "değişmeden" ifadesi sözleşme YAML'ı ve fikstür baytları içindir. Rota sayacı sözleşmedeki operasyonların sunulma kapsamını izler; sunulan operasyon artınca güncellenmesi beklenir. `QuarantineContractTests.cs` izinli listeye eklenir: sayaç 23 → 24 + `GET /holds/by-source` kontrolü.
- **Karar (Q-B):** `ContractValidatingHandler.cs` izinli listeye eklenir: by-source girdisi `{id}` kalıbından önce (`[200,400,401,403,503]`, `HoldRefArray`). Ek sabotaj: girdi `{id}`'den sonraya alınınca en az bir test kırmızı.
- **Not:** Sürücü iç içe `SourceDocument.Id`'yi `SourceDocument._id` olarak saklar; §6 canlı ölçümü `SourceDocument._id` ile yapılır.
