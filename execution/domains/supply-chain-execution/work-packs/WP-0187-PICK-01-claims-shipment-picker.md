# WP-0187-PICK-01 — MOD-0187 Hasar Talepleri: "Yeni Talep" penceresinde sevkiyat UUID metin kutusu yerine "ara ve listeden seç" seçicisi + "Kanıt Referansları" yardım metni (yalnız Web)

Tarih: 2026-12-07 · Veren: CT (merkez, Beste adına) · Sahip: **Beste** · Yürüten: geliştirici oturumu (MVP-6)
Durum: **taslak (draft)** — "hazır" işaretini CT koyar (§0 kapıları ölçüldükten ve §9 açık soruları kapandıktan sonra). Bu WP kod, commit,
push, PR ya da dağıtım izni değildir.

- Modül: **MOD-0187 — Claims Management**, servis `Diten.SupplyChainService` (AGENTS.md §3 tablosu), kiracı modülü (7 dil). Ekran
  `/SupplyChain/Claims` (Web 5001 → Gateway 5000 → SupplyChain). Gateway, `ocelot.json` ve servis kodu bu WP'nin kapsamında **değildir**.
- Paket: `execution/domains/supply-chain-execution/module-packs/MOD-0187-claims-management.md` **r2**, LF sha256
  `18c65871d60cb4299dc0e69de5fff8572069eebaa24d4e5e8f1fa67a7d355778` (CT ölçümü 2026-12-07: `git show origin/main:<yol> | tr -d '\r' | sha256sum`,
  `origin/main` @ `fa6b5d517`; CT zinciri `HEAD` aynı bayt; 1093 satır). `approvals.tsv` (`origin/main`) satır **120**: aynı sha, `approve`,
  HIGH, 2026-11-30 — bu paket yolu için tek satır. O onay **DL-2 korelasyon kökü** içindir; bu WP'nin seçicisini kapsamaz (aşağı, "Yetki").
- Yetki: **CCC-1** (`docs/records/decisions/2026-12/ct-owner-decisions-2026-12-07-01.md`) — "karar kaydı + iş notu yeter" (AAA-2 / BBB-7
  emsali, bilinçli istisna). Paketin şu hükümleri bu WP'nin değişikliğiyle çelişir ve **CCC-1 istisnasıyla aşılır**; paket metni bir sonraki
  revizyonda hizalanır, bu WP paketi değiştirmez:
  - §22 satır 194-195: "No GET-by-ID, edit/delete/bulk, new lookup, paging/sorting/search … may be invented."
  - §32.3 satır 576: "… server paging/search/sort …" bağlı işlemler dışında.
  - §32.4 tablosu (satır 584-589): adaptör yüzeyi dört rota; yeni `GET api/eligible-shipments` bu tabloda yok.
  - §32.6 satır 626: `shipmentId` "UUID text + Resolve".
  **`pack_approval.py` (`scripts/pack_approval.py`) bu değişiklikte kırmızı kalır; PR açıklamasında CCC-1 istisnası olarak açıkça yazılır.**
  (CT bu taslak için `pack_approval.py`'yi koşmadı; kırmızı olacağı CCC-1 ve BBB-7 emsalinden gelen beklentidir, ölçüm değildir.)
  Yetki sırası: paket > `domain-config.md` > `AGENTS.md` > `.antigravity/`; CCC-1 yalnız yukarıdaki dört hükmü aşar. WP ile paket başka bir
  yerde çelişirse **paket geçerlidir**; çelişkiyi CT'ye yaz, kendin çözme.
- Karar kayıtları: CCC-1 (yetki yolu), **CCC-2** (sıra: MOD-0184 DL-3'ten hemen sonra, Yükler / Kapasite / S&OP'tan önce), **CCC-3**
  ("Kanıt Referansları" — şimdi yardım metni, dosya eki sonra MOD-0262-FU01 ile ayrı işte), **CCC-4** (Neden Kodu — bu WP'nin dışında);
  LE varsayılanı **BBB-3** (`e16def18a`).
- Emsal: MOD-0186 İadeler uygun-sevkiyat seçicisi — paket `MOD-0186-reverse-logistics.md` (r12) **§35.3** satır 1140-1147;
  `frontend/Diten.Web/Controllers/SupplyChainReturnsController.cs` `EligibleShipments` (MVP-1 hattı `ee02dfe11` satır 182-216,
  `origin/main` satır 180-214); `Views/SupplyChain/Returns/_CreateEditOffcanvas.cshtml` (hat satır 38-55);
  `wwwroot/assets/js/SupplyChain/Returns/index.js` `picker` / `shipmentPicker` (hat satır 269-327) ve bağlama (hat satır 1503-1509).

Önek: `W = frontend/Diten.Web/`, `WT = frontend/Diten.Web.Tests/`.

## 0. Başlama kapıları (fail-closed — biri tutmazsa kod yok)

1. **K-1 — Paket sha'sı.** `git show HEAD:execution/domains/supply-chain-execution/module-packs/MOD-0187-claims-management.md | tr -d '\r' | sha256sum`
   → `18c65871…5778`. Farklıysa **dur**: §22 / §32 satır atıfları yeniden ölçülür, CT'ye yazılır.
2. **K-2 — Sıra (CCC-2).** MOD-0184 DL-3 (WP-0184-DL3) CT kabulü yazılmış olmalı. CT bu WP'nin durum satırını "hazır" yapmadan kod yok.
3. **K-3 — Kısa dal.** Dal **CT tarafından** `origin/main`'den açılır; önerilen ad `feature/sce/mod-0187-pick-01-claims-shipment-picker` (S-3).
   Dal ana checkout'un hat dalı değildir; ana checkout'ta derleme / test yapılmaz (Inventory 5067 oradan `dotnet watch` ile koşar).
4. **K-4 — LE varsayılanı tabanda mı (BBB-3).** `git merge-base --is-ancestor e16def18a HEAD`. **2026-12-07 ölçümü: `e16def18a` `origin/main`
   @ `fa6b5d517`'de YOK** (yalnız MVP-1 hattında, `ee02dfe11`). Çıkış ≠ 0 ise §4 K-AC-6 karşılanamaz → **dur**, CT'ye yaz (S-1).
5. **K-5 — Ölçülen üretim dosyaları değişmemiş olmalı** (`origin/main` @ `fa6b5d517`, LF sha256). Tabanda farklıysa satır atıflarını yeniden ölç,
   farkı rapora yaz:

   | Dosya | LF sha256 |
   |---|---|
   | `W/Controllers/SupplyChainClaimsController.cs` | `3d45d3cc15773f5a4b301dd7d02ea42a9f2f30e39b9ac4e1c04ec776afe31645` |
   | `W/Views/SupplyChain/Claims/_CreateEditOffcanvas.cshtml` | `019f704d3a746e169e9160cc78c37dc96b1afe1903b224ff29d10bde1593ac89` |
   | `W/wwwroot/assets/js/SupplyChain/Claims/index.js` | `3a26db719e16a427aba7b0c85d5726e44e4353479fb142b611878e673fb015eb` (`e16def18a` öncesi; K-4 tutarsa değişir) |

6. **K-6 — LF worktree.** Dal worktree'si `git -c core.autocrlf=false worktree add <yol> <dal>`; sabotaj için ayrık
   `git -c core.autocrlf=false worktree add --detach <yol> <dilim-sonu>` (sabotaj commit edilmez). Kanıt `git ls-files --eol` örneğinde `w/lf`.
7. **K-7 — Dilim başı taban koşusu** (§6) koşulmadan kod yazılmaz; taban kırmızıları adıyla rapora, aynı gün `origin/main`'de ölçülerek ayrılır.

## 1. Amaç

Beste'nin canlı geri bildirimi (CCC tetikleyeni): "Yeni Talep" penceresi sevkiyatı UUID olarak elle istiyor ("Sevkiyatın UUID değerini girin",
`ShipmentIdHelp`). Kullanıcı sevkiyatı **numarası ya da kaynak belgesiyle arar ve listeden seçer**; seçim bugünkü çözümleme akışını
(`resolveShipment` → `GET api/shipments/{id}`) çalıştırır, uygunluk notu ve taşıyıcı onay kutusu bugünkü gibi davranır. Sözleşme ve servis
değişmez; gövdede giden `shipmentId` bugünkü UUID'dir.

Ayrıca (CCC-3): "Kanıt Referansları" yardım metni ne yazılacağını örnekle söyler — tutanak no, CMR / irsaliye no, fotoğraf dosya adı.

## 2. Kapsam

### 2.1 Web adaptörü — yeni `GET /SupplyChain/Claims/api/eligible-shipments?search=&page=`

Emsal `SupplyChainReturnsController.EligibleShipments`'ın Hasar Talepleri karşılığı; aynı dosyada değil, **`SupplyChainClaimsController`'da**.

- Öznitelikler: `[HttpGet("api/eligible-shipments")]`, `[JsonAdapterEndpoint]` (sınıf zaten `[Authorize]`).
- Yetki (UAS-001 §4, adaptörde görüntü kararı; otorite servistir): `supplychain.claims.create` **ve** `supplychain.shipments.read`
  (`ClaimUiPermissions.Create` + `.ShipmentRead`; bugünkü `ResolveShipment` ile aynı çift). Eksikse Gateway çağrısı yapılmadan 403
  `FORBIDDEN` (Claims yayımlı kodu; Returns'ün `INVALID_REQUEST`'i değil). Servis tarafında `queryShipments`
  `[HasPermission(ShipmentPermissions.Read)]` taşır (`services/Diten.SupplyChainService/src/Diten.SupplyChainService.Api/Controllers/ShipmentsController.cs:14`)
  — değişmez.
- Girdi sınırları (emsal): `page` 1-50, `search` ≤ 100 karakter (sözleşme `maxLength: 100`); dışı 400 `INVALID_REQUEST`. `search` kırpılır;
  boşsa gönderilmez.
- Kapsam: belirteç yoksa 401 `UNAUTHENTICATED`; tarayıcı izi (`X-Correlation-Id`) yoksa / bozuksa 400; kiracı JWT iddiasından
  (`TryResolveScopeClaim`, yoksa 403 `FORBIDDEN`); şirket **`?legalEntityId=`** ile (`LegalEntityScopeRequest.TryResolve`, yoksa 400
  `INVALID_REQUEST`). Gateway'e `Authorization` + `X-Tenant-Id` + `X-Legal-Entity-Id` + tarayıcı izi gider — bugünkü `LookupShipmentAsync`
  başlık politikası. Sorgu dizgisinde kapsam anahtarı **gönderilmez**.
- Downstream: `GET /api/shipment-bundle/shipments` (`queryShipments`, SHIPMENT-BUNDLE 3.5.0 eki: `search`, `orderBy`, `orderDir`).
  Sözleşmede `status` **tek değer** alır (`docs/analysis/contracts/shipment-bundle.openapi.yaml`, `queryShipments` parametreleri); emsal gibi
  uygun her durum için ayrı çağrı: `page={page}&pageSize=20&orderBy=plannedShipAt&orderDir=desc&status={durum}[&search=…]`.
  Durum listesi §2.4'teki tek kaynaktan (`ClaimUiLifecycle.EligibleShipmentStatuses`) okunur; adaptörde yeniden yazılmaz.
- Yanıt (tarayıcıya giden tek şekil): `{ "items": [ { "id", "number", "date", "status" } ], "hasMore": bool }`.
  `id` = `shipmentId` (yalnız UUID biçimindekiler; seçenek değeri, **metin olarak gösterilmez**), `number` = `shipmentNumber`,
  `date` = `plannedDeliverAt` yoksa `plannedShipAt`, `status` = sevkiyat durumu kodu. `lifecycleCorrelationId`, `carrierId`, müşteri ya da
  başka alan **taşınmaz**. `hasMore`: herhangi bir durum çağrısında `page × 20 < filteredTotal (yoksa total)`.
- Hatalar: Gateway 401/403 → aynı kod; 5xx, ulaşılamaz ya da zarf bozuk → 503 `CLAIM_REFERENCE_UNAVAILABLE`; başka 4xx → 400
  `INVALID_REQUEST`. Yalnız `PublishedCodes` kümesinden kod üretilir; ham gövde tarayıcıya gitmez; günlükte yalnız durum kodu ve iz (gövde yok).
- **Yok:** müşteri adı çözümü (Returns `ReturnNames` sınıfı Returns denetleyicisine özeldir; ona dokunulmaz — XMC-001), `any=true` (liste
  süzgeci kapsam dışı, §2.6), sevkiyat başına `getShipment`.

### 2.2 Görünüm — `W/Views/SupplyChain/Claims/_CreateEditOffcanvas.cshtml`

`origin/main` satır 36-47'deki blok (`claimShipmentId` metin kutusu + `btnResolveShipment` "Sorgula" düğmesi + `ShipmentIdHelp`) şununla değişir:

- `<select id="claimShipmentId" class="form-select" data-placeholder="@Localizer["ShipmentSelect"]" aria-describedby="claimShipmentIdHelp"></select>`,
  `.diten-field` + `bx-package` simgesiyle (Returns satır 43-46 deseni). `btnResolveShipment` **kalkar**.
- Yardım `<div id="claimShipmentIdHelp" class="form-text">@Localizer["ShipmentPickerHelp"]</div>` — "numara ya da kaynak belge ile arayın"
  (sözleşme: arama yalnız `shipmentNumber` ve `sourceDocumentId`'de; müşteri adıyla arama yok — metin bunu vaat etmez).
- `claimShipmentResolved`, `claimEligibilityNote`, `claimIneligibleNote` ve taşıyıcı onay kutusu **aynen kalır**. Uygunluk kuralı yalnız
  `EligibilityNote`'ta yazılı kalır (yardım metninde tekrar edilmez — Returns CT-T3 deseni).
- `formLegalEntity` seçimi ve konumu değişmez. Alan sayısı 6 kalır (`form_field_count: 6`); HTML doğrulama özniteliği eklenmez
  (`Create_form_adds_no_client_tightening`).
- Yorum satırı: `@* MOD-0187 WP-0187-PICK-01 (CCC-1): search picker through api/eligible-shipments; no UUID text input. *@`

### 2.3 Betik — `W/wwwroot/assets/js/SupplyChain/Claims/index.js`

- Select2 seçici (Returns `picker` deseni: `ajax.delay: 250`, iptal edilebilir `transport`, `processResults` + `pagination.more = hasMore`,
  `dropdownParent` = ofcanvas, `language.searching/noResults/errorLoading` → `PickerSearching` / `PickerNoResults` / `PickerUnavailable`).
  URL: `withScope(`${endpoint}/eligible-shipments?page=…[&search=…]`, formScope())` — **pencerenin şirketi** (`formLegalEntity`), sayfa
  süzgecinin değil; talep o şirkette oluşur.
- Satır metni: `number · durum etiketi · tarih` (`shipmentStatusLabel`, yerel tarih). Numara yoksa `NotProvided`. **GUID hiçbir zaman metin
  olarak gösterilmez**; UUID biçiminde olmayan `id` satırı atılır.
- Seçim (`change`) bugünkü `resolveShipment`'ı çalıştırır; geç yanıt koruması (`resolveSequence` + `input.value === requested`, CU-13) aynen
  kalır. Boş seçim (temizleme) uyarı göstermez, çözümlenmiş bilgiyi ve taşıyıcı kutusunu temizler, kaydet düğmesi kapalı kalır.
  Bugünkü "UUID değilse 400 uyarısı" dalı yalnız boş seçimde sessiz dönüşe çevrilir.
- Şirket (`formLegalEntity`) değişince seçim temizlenir (eski şirketin sevkiyatı yeni şirkette gönderilmez).
- `openCreate`: `form.reset()` sonrası seçici boşaltılır (Returns `setOption(..., '', '')` deseni); **`e16def18a` satırları (pencere
  sayfanın şirketiyle açılır) korunur** ve seçici bu şirketle çalışır.
- `btnResolveShipment` dinleyicisi ve `claimShipmentId` `input` dinleyicisi kalkar; yerine seçicinin `change` dinleyicisi.
- `buildCreateBody` `shipmentId`'yi seçicinin değerinden okur (bugünkü gibi `#claimShipmentId.value`); gövde şekli değişmez.
- İdempotency: anahtar pencere açılınca bir kez üretilir, seçim değişince **yenilenmez** (paket §32.8, Q403).

### 2.4 Tek kaynak — uygun durumlar

- `W/Models/SupplyChain/Claims/ClaimViewModels.cs` satır 80-82 `ClaimUiLifecycle.EligibleShipmentStatuses` zaten var; adaptör bunu kullanır.
- `index.js` satır 67 `ELIGIBLE_SHIPMENT_STATUSES` (aynı beş değer) kalır; parite testi (§5.1 T-5) iki listenin aynı olduğunu sabitler.

### 2.5 Yerelleştirme — `W/Resources/Views/SupplyChain/Claims/ClaimsIndex.{en,tr,fr,es,zh,ar,ru}.resx` (7 dil, hepsi aynı değişiklik)

| Anahtar | Değişiklik | en (öneri; diğer 6 dil l10n-agent / çevirmen) |
|---|---|---|
| `ShipmentSelect` | **yeni** | "Search and select a shipment" |
| `ShipmentPickerHelp` | **yeni** | "Search by shipment number or source document." |
| `PickerSearching` / `PickerNoResults` / `PickerUnavailable` | **yeni** (Returns'teki karşılıklarıyla aynı anlam) | "Searching…" / "No matching shipment." / "The list could not be loaded." |
| `EvidenceHelp` | **değişir** (CCC-3) | "Optional. Write a reference, e.g. damage report no., CMR / delivery note no., photo file name. References are sent in the order shown." |
| `ShipmentIdHelp`, `Resolve`, `ResolveFirst` | kullanılmıyorsa **silinir** (7 dilde birlikte); başka yerde kullanılıyorsa kalır — geliştirici `grep` ile ölçer, rapora yazar | — |

- tr `EvidenceHelp` önerisi: "İsteğe bağlı. Referans yazın; ör. tutanak no, CMR / irsaliye no, fotoğraf dosya adı. Referanslar gösterilen sırayla gönderilir."
- `W/Views/SupplyChain/Claims/_IndexL10n.cshtml` köprüsüne yeni anahtarlar eklenir (silinenler çıkar); `index.l10n.js` deseni neyse o izlenir.
- Hiçbir görünen metin `.cshtml` / `.js` içinde sabit yazılmaz. Yalnız sayfaya özel `ClaimsIndex` dosyaları; `SharedResource` değişmez.
- Ölçülen bugünkü değerler (hat `ee02dfe11`, `origin/main` ile fark yok): en `EvidenceHelp` = "Optional. References are sent in the order shown.",
  tr = "İsteğe bağlı. Referanslar gösterilen sırayla gönderilir."; en `ShipmentIdHelp` = "Enter the shipment's UUID.".

### 2.6 Kapsam dışı

- **reasonCode → CCC-4, ayrı WP.**
- Liste süzgecindeki `shipmentId` UUID metin kutusu (`_Filter.cshtml`, paket §32.5) — CCC-1 kapsamı "Yeni Talep" penceresi; süzgeç için S-4.
- Kanıt için "Dosya ekle" (CCC-3 "sonra": MOD-0262-FU01 belge deposu `main`'e girince ayrı iş, paket revizyonu ister).
- Seçici satırında müşteri adı (S-5).
- Yükler (MOD-0185), Kapasite (MOD-0192), S&OP (MOD-0190) seçicileri (CCC-2: kendi işlerine ek).
- DL-2 korelasyon kökü değişiklikleri (`ClaimRootResolution`, `CLAIM_CORRELATION_MISMATCH` kaldırılması) — DL-2 işi; bu WP onlara dokunmaz.
- Servis, sözleşme (`docs/analysis/contracts/**`), Gateway, `ocelot.json`, `_Layout.cshtml`, `.antigravity/**`, `SupplyChainReturnsController.cs`
  ve Returns görünüm / betikleri (emsal **yalnız okunur**).

## 3. İzinli dosyalar (başka yol yok)

| # | Dosya | Değişiklik |
|---|---|---|
| F1 | `W/Controllers/SupplyChainClaimsController.cs` | §2.1 yeni eylem; dosya başı yorumuna yeni yüzey satırı |
| F2 | `W/Views/SupplyChain/Claims/_CreateEditOffcanvas.cshtml` | §2.2 |
| F3 | `W/wwwroot/assets/js/SupplyChain/Claims/index.js` | §2.3 |
| F4 | `W/Views/SupplyChain/Claims/_IndexL10n.cshtml` | köprü anahtarları |
| F5-F11 | `W/Resources/Views/SupplyChain/Claims/ClaimsIndex.{en,tr,fr,es,zh,ar,ru}.resx` | §2.5 |
| F12 | `W/wwwroot/assets/js/SupplyChain/Claims/index.l10n.js` | yalnız köprü deseni gerektiriyorsa |
| T1 | `WT/Controllers/SupplyChainClaimsControllerTests.cs` | §5.1 T-1…T-4; rota yüzeyi testi (`Adapter_surface_is_exactly_the_four_bound_operations`, hat satır 313-326) beşinci rotayı içerir |
| T2 | `WT/Forms/ClaimFormContractTests.cs` | §5.1 T-5…T-7 |
| T3 | `WT/JavaScript/ClaimIndexBehaviorTests.cs` | eski "Resolve" düğmesine bağlı iddialar (hat satır 87, 220) seçiciye göre güncellenir; korumanın kendisi kalır |
| T4 | `W/tests/claims-shipment-picker.test.js` (yeni, vitest) | §5.2 |
| T5 | `W/tests/claims-create-opens-on-page-company.test.js` | yalnız seçici DOM'u gerektirirse (değiştirilirse rapora) |

`Models/SupplyChain/Claims/ClaimViewModels.cs` **değişmez** (liste zaten var). Başka dosya gerekirse **dur**, CT'ye yaz (XMC-001).

## 4. Kabul ölçütleri

| # | Ölçüt | Kanıt |
|---|---|---|
| K-AC-1 | Kiracı / şirket kapsamı: Gateway'e giden her çağrıda `X-Tenant-Id` JWT'den, `X-Legal-Entity-Id` `?legalEntityId=`'den; sorgu dizgisinde kapsam anahtarı yok; şirket yoksa 400, kiracı iddiası yoksa 403, Gateway çağrısı yapılmaz | T-2 |
| K-AC-2 | Yetki: `.create` ya da `shipments.read` eksikse 403 `FORBIDDEN`, Gateway'e 0 çağrı; servis `[HasPermission(ShipmentPermissions.Read)]` değişmez | T-1 |
| K-AC-3 | Durum kümesi: tam beş çağrı, `status` = Dispatched, InTransit, Delivered, Exception, Closed (sıra listeyle aynı), her biri `pageSize=20&orderBy=plannedShipAt&orderDir=desc`; `search` kırpılmış ve kaçışlı | T-3 |
| K-AC-4 | Yanıt şekli: yalnız `id/number/date/status` + `hasMore`; kök, taşıyıcı, ham gövde yok; UUID olmayan satır atılır | T-4 |
| K-AC-5 | 7 dil: yeni / değişen anahtarlar yedi dilde aynı küme, boş değil, adını yankılamıyor; `EvidenceHelp` en/tr örnekleri içeriyor | T-6 (var olan `Seven_resources_have_identical_non_empty_non_echo_keys`, `L10n_bridge_exposes_every_module_key`) + T-7 |
| K-AC-6 | LE varsayılanı korunur (BBB-3, `e16def18a`): pencere sayfanın şirketiyle açılır, seçici o şirketle arar | vitest `claims-create-opens-on-page-company` yeşil + T4 |
| K-AC-7 | Yetkisiz kullanıcıya iskelet yok (UAS-001): `CanCreate` yoksa ofcanvas / seçici DOM'a çizilmez (bugünkü `Uas_gate_precedes_every_protected_surface` yeşil kalır); 403 yanıtında pencere kapanır, ekle düğmeleri kapanır (`closeCreateAsForbidden`) | T2 var olan test + T4 |
| K-AC-8 | Geç yanıt bugünkü gibi düşer; seçim değişince eski sevkiyat bilgisi DOM'da kalmaz | T4 |
| K-AC-9 | Uygunluk: uygun olmayan durum (seçici yalnız uygunları getirse de çözümlemede durum değişmiş olabilir) kaydı kapatır; servis 422 `CLAIM_SHIPMENT_INELIGIBLE` otorite kalır | T4 |
| K-AC-10 | Gövde: `shipmentId` UUID olarak, alan sırası ve diğer alanlar bugünkü gibi; anahtar pencere başına bir | T3/T4 |

## 5. Testler

### 5.1 Web.Tests (`WT/`)

- **T-1** `Eligible_shipments_needs_create_and_shipments_read` (Theory: yalnız `.create`, yalnız `shipments.read`, hiçbiri) → 403
  `FORBIDDEN`, yakalayıcı işleyicide 0 istek.
- **T-2** `Eligible_shipments_scope_rides_headers_only`: istek URL'sinde `legalEntityId` / `tenantId` yok; başlıklar JWT ve sorgudan; şirket yok →
  400 ve 0 istek.
- **T-3** `Eligible_shipments_queries_each_claim_eligible_status_once`: beş istek, `status` değerleri `ClaimUiLifecycle.EligibleShipmentStatuses`
  ile **değil, sabit beşli dizi** ile karşılaştırılır (tek kaynağın kendisi sabotaj hedefidir); `" 0042 "` → `search=0042`; `page=0`, `51`,
  101 karakter → 400.
- **T-4** `Eligible_shipments_projects_four_fields_and_never_the_root`: gövdede `lifecycleCorrelationId` ve `carrierId` olan satır → yanıtta
  yalnız dört alan; UUID olmayan `shipmentId` satırı atılır; Gateway 502 boş gövde → 503 `CLAIM_REFERENCE_UNAVAILABLE`.
- Rota yüzeyi testi beş rotaya güncellenir (`GET api/eligible-shipments` eklenir).
- **T-5** (T2) `Eligible_status_lists_agree`: `ClaimViewModels.cs` listesi ile `index.js` `ELIGIBLE_SHIPMENT_STATUSES` aynı küme.
- **T-6** (T2) `Create_form_has_a_shipment_picker_not_a_uuid_input`: `select#claimShipmentId`, `type="text"` yok, `btnResolveShipment` yok,
  yardım `ShipmentPickerHelp`; altı alan testi yeşil kalır.
- **T-7** (T2) `Evidence_help_names_examples`: en `EvidenceHelp` "CMR" içerir; tr "tutanak" ve "irsaliye" içerir; en
  `ShipmentPickerHelp` müşteri adı vaat etmez (`(?i)customer name` yok — Returns `ReturnFormContractTests.cs:310-311` deseni).

### 5.2 vitest (`W/tests/claims-shipment-picker.test.js`, üretim betiğini yükler — kendi kopyası değil, Çekirdek 10)

Emsal `claims-create-opens-on-page-company.test.js` kurulumu. Senaryolar: (a) seçici URL'si `formLegalEntity` değerini taşır, süzgeç
şirketini değil; (b) seçim `GET …/api/shipments/{id}?legalEntityId=` çağırır, numara / durum / taşıyıcı kutusu dolar; (c) önceki seçimin geç
yanıtı DOM'u doldurmaz; (d) şirket değişince seçim temizlenir; (e) satır metninde UUID yok; (f) `openCreate` sonrası seçim boş, şirket = sayfa
şirketi; (g) 403 yanıtı pencereyi kapatır.

## 6. Ölçüm komutları (filtresiz; en fazla 2 tam koşu: dilim başı + dilim sonu)

- `dotnet test frontend/Diten.Web.Tests` (tam takım; süzgeç yalnız sabotaj koşularında). Çıktı dosyaya yönlendirilir, boruya verilmez.
- `npm test` (`frontend/Diten.Web`, `vitest run`) tam takım.
- Yerelleştirme: 7 `ClaimsIndex` dosyasında yinelenen anahtar taraması (hat birleşmesi notu: sessiz yinelenen satır görüldü).
- `git diff --stat <taban>..<dilim-sonu>` yalnız §3 yollarını göstermeli.

## 7. Sabotaj listesi (üretim koduna tek değişiklik; her biri kırmızı, sonra bayt-eşit geri al; commit edilmez)

| # | Üretim dosyası | Geçici değişiklik | Kırmızı olması gereken |
|---|---|---|---|
| PS-1 | F1 `EligibleShipments` | `ShipmentRead` denetimi silinir | T-1 |
| PS-2 | F1 | `Create` yerine `Read` denetlenir | T-1 |
| PS-3 | F1 | `X-Legal-Entity-Id` başlığı yerine `&legalEntityId=` sorguya eklenir | T-2 |
| PS-4 | `ClaimViewModels.cs:81-82` | `"Exception"` çıkarılır | T-3 ve T-5 |
| PS-5 | aynı yer | `"Planned"` eklenir | T-3 ve T-5 |
| PS-6 | F1 | `search` kırpılmadan gönderilir / 100 sınırı kaldırılır | T-3 |
| PS-7 | F1 | yanıt satırına `carrierId` eklenir | T-4 |
| PS-8 | F3 | seçici URL'sinde `formScope()` yerine `legalEntityScope` | vitest (a) |
| PS-9 | F3 | `change` dinleyicisi `resolveShipment` çağırmaz | vitest (b) |
| PS-10 | F3 | `isCurrent()` koruması kaldırılır | vitest (c) |
| PS-11 | F3 | `e16def18a` satırları silinir | `claims-create-opens-on-page-company` ve vitest (f) |
| PS-12 | F2 | `type="text"` giriş geri konur | T-6 |
| PS-13 | `ClaimsIndex.tr.resx` | `ShipmentPickerHelp` silinir | `Seven_resources_have_identical_non_empty_non_echo_keys` |
| PS-14 | `ClaimsIndex.en.resx` | `EvidenceHelp` eski metne döner | T-7 |

Testin kendi kopyasını bozmak sabotaj sayılmaz. Her sabotajdan sonra dosyanın LF sha256'sı önce = sonra; `git status` temiz.

## 8. Git ve süreç kuralları

- Dal: CT `origin/main`'den açar (K-3); `main`'e commit / push yok. Stage **yalnız açık dosya yoluyla** (`git add <yol>`); `git add -A` /
  `git add .` yasak. Amend / rebase / force yok.
- Push ve PR **bu WP'nin izni değildir**; yalnız Beste'nin açık onayıyla. Push / PR öncesi `origin/main` dala birleştirilir.
- PR açıklaması zorunlu satırlar: "CCC-1 istisnası — MOD-0187 paket r2 §22 :195, §32.3 :576, §32.4, §32.6 :626 aşıldı; `pack_approval.py`
  kırmızı (beklenen); paket metni sonraki revizyonda hizalanır." ve "CCC-3: yalnız yardım metni; dosya eki MOD-0262-FU01 sonrası ayrı iş."
- Ekran / canlı tur: geliştirici filo başlatmaz; canlı doğrulama (Gateway 5000 üzerinden, iki şirket, uygun / uygun olmayan sevkiyat) CT/Beste.
- Commit iletisi sonu: boş satır + `Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>`.

## 9. Açık sorular

- **S-1 — Taban ve `e16def18a` (BBB-3).** `e16def18a` `origin/main`'de yok (2026-12-07). Seçenekler: (a) MVP-1 hattı `main`'e girene kadar bu WP
  bekler; (b) dal MVP-1 hattından açılır; (c) dal `origin/main`'den açılır ve `e16def18a` dala alınır (cherry-pick değil, CT kararıyla
  birleştirme). Karar Beste / CT — **TBD**. Karar çıkmadan K-AC-6 ölçülemez.
- **S-2 — Beş durum = beş Gateway çağrısı.** `queryShipments` `status`'u tek değer alır; Returns iki durumla yapar, Hasar Talepleri beş.
  Sonuç: sayfa başına en çok 100 satır, sıralama durum bazında (global değil), `hasMore` herhangi bir durumda devam varsa true. Kabul mü,
  yoksa durumsuz sorgu + adaptörde süzme mi (sayfa boşluğu riski)? Sözleşmeye çok değerli `status` eklemek CCC-1 dışında (yeni karar ister).
  CT önerisi: emsal gibi beş çağrı. **TBD (Beste)**.
- **S-3 — Dal adı** `feature/sce/mod-0187-pick-01-claims-shipment-picker` — CT onayı.
- **S-4 — Liste süzgeci** (`_Filter.cshtml` `shipmentId` UUID metni) aynı seçiciye (`any=true` deseni) çevrilsin mi? CCC-1 metni yalnız "Yeni Talep"i
  adlandırır; CCC kaydında süzgeç için karar yok. **TBD**.
- **S-5 — Satırda müşteri adı.** Returns müşteri adını gösterir (CRM okuması, `crm.account.read`); Hasar Talebi satırında istenir mi? İstenirse
  Returns'ün özel `ReturnNames` sınıfı paylaşılmalı ya da kopyalanmalı (XMC-001 / tekrar) — ayrı karar. Bu taslak: **yok**.
- **S-6 — WP yeri.** Diğer MVP-6 WP'leri `work-packs/mvp6/` altında; bu taslak istenen yolda (`work-packs/` kökü). CT taşımak isterse belirtir.
- **S-7 — `ShipmentIdHelp` / `Resolve` / `ResolveFirst` silinmesi** başka testlerin sabitlediği anahtar listesine dokunuyorsa
  (`Mandatory_keys_and_all_eighteen_error_codes_are_localized`), silmek yerine bırakmak mı? Geliştirici ölçer, CT karar verir.

## 10. Ölçüm kaydı (bu taslak için, 2026-12-07)

- Uygun durumlar **paketten**: MOD-0187 r2 §32.6 satır 633: "Eligibility (Dispatched, InTransit, Delivered, Exception, Closed)". Paket
  §24 D187-01 satır 293 yalnız "Eligible Shipment statuses" kararının gerektiğini söyler (listeyi vermez); §29 satır 506 uygunluğun "final
  Claims annex"e uyduğunu söyler. **Kodla doğrulandı:** servis `services/Diten.SupplyChainService/src/Diten.SupplyChainService.Domain/Features/Claims/ClaimLifecycle.cs:10`
  aynı beşli (`CLAIM_SHIPMENT_INELIGIBLE` 422); Web `ClaimViewModels.cs:81-82` ve `index.js:67` aynı beşli. Claims eki (annex) dosyası
  ayrıca açılmadı.
- `origin/main` @ `fa6b5d517` ile MVP-1 hattı `ee02dfe11` arasında: Claims denetleyicisi, Claims görünümleri, 7 `ClaimsIndex` resx, Claims
  Web.Tests dosyaları **aynı**; `Claims/index.js` yalnız `e16def18a` (+5 satır) farkı; Returns denetleyicisi farklı (r12 kök değişikliği) ama
  `EligibleShipments` iki tarafta da var (main satır 184, hat 186).
- `queryShipments` sözleşmesi (`docs/analysis/contracts/shipment-bundle.openapi.yaml`, hat kopyası `version: 3.6.0`): `status` tek değer,
  `search` ≤ 100, yalnız `shipmentNumber` ve `sourceDocumentId`'de alt dizgi; `orderBy` `plannedShipAt` dahil.
- Ölçülmeyenler: `pack_approval.py` çıktısı; Web.Tests / vitest taban sayıları; servisin `queryShipments` deposunun kiracı / şirket süzgeci
  (Returns emsalinde kullanılan başlık politikası izlenir; depo bu taslakta okunmadı).

## 11. Teslim raporu (bu sırayla)

1. K-1 paket sha256; taban commit'i; K-4 `merge-base` çıktısı; dal adı.
2. K-5 üç dosyanın tabandaki LF sha256'sı.
3. Commit listesi (SHA + ileti) ve `git diff --stat <taban>..<dilim-sonu>`.
4. Web.Tests ve vitest sayıları dilim başı / sonu (geçen / kalan / atlanan); kırmızılar adıyla; taban kırmızılarının `main` ölçümü.
5. Sabotaj tablosu: her PS için kırmızı test adı + geri alma sha kanıtı.
6. Silinen / kalan resx anahtarları ve gerekçe (S-7).
7. Açık kalan sorular.

## 12. Kural haritası (AGENTS.md §6.1)

`multi-tenancy` (K-AC-1), `security-jwt` + `permission-key-standard` (K-AC-2; yeni izin anahtarı yok), `localization-standard` (7 dil),
UAS-001 (K-AC-7), NET-001 (aynı köken adaptör; tarayıcı Gateway'e gitmez), `git-safety` GIT-002 (§8), XMC-001 (Returns yalnız okunur),
`docs-organization` (bu dosyanın yeri — S-6).
