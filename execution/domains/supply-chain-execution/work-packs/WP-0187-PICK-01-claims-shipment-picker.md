# WP-0187-PICK-01 — MOD-0187 Hasar Talepleri: sevkiyat UUID metin kutuları ("Yeni Talep" penceresi + liste süzgeci) yerine "ara ve listeden seç" seçicisi (müşteri adıyla) + "Kanıt Referansları" yardım metni (yalnız Web)

Tarih: 2026-12-07 · Veren: CT (merkez, Beste adına) · Sahip: **Beste** · Yürüten: geliştirici oturumu (MVP-6)
Durum: **hazır (ready-for-dev) — CT hazır işareti 2026-12-07; kod sırası MOD-0184 DL-3'ten sonra (CCC-2).** Açık sorular CCC-15 / CCC-16
ile kapandı (§9). Bu WP kod yazma iznidir; commit dışında push, PR ya da dağıtım izni değildir.

- Modül: **MOD-0187 — Claims Management**, servis `Diten.SupplyChainService` (AGENTS.md §3 tablosu), kiracı modülü (7 dil). Ekran
  `/SupplyChain/Claims` (Web 5001 → Gateway 5000 → SupplyChain). Gateway, `ocelot.json` ve servis kodu bu WP'nin kapsamında **değildir**.
- Paket: `execution/domains/supply-chain-execution/module-packs/MOD-0187-claims-management.md` **r2**, LF sha256
  `18c65871d60cb4299dc0e69de5fff8572069eebaa24d4e5e8f1fa67a7d355778` (CT ölçümü 2026-12-07, `git show <ref>:<yol> | tr -d '\r' | sha256sum`:
  `origin/main` @ `fa6b5d517` ve MVP-1 hattı `ee02dfe11` aynı bayt; 1093 satır). `approvals.tsv` satır **120** (iki ref'te de): aynı sha,
  `approve`, HIGH, 2026-11-30 — bu paket yolu için tek satır. O onay **DL-2 korelasyon kökü** içindir; bu WP'nin seçicisini kapsamaz.
- Yetki: **CCC-1** (`docs/records/decisions/2026-12/ct-owner-decisions-2026-12-07-01.md`) — "karar kaydı + iş notu yeter" (AAA-2 / BBB-7
  emsali, bilinçli istisna). Paketin şu hükümleri bu WP'nin değişikliğiyle çelişir ve **CCC-1 istisnasıyla aşılır**; paket metni bir sonraki
  revizyonda hizalanır, bu WP paketi değiştirmez:
  - §22 satır 194-195: "No GET-by-ID, edit/delete/bulk, new lookup, paging/sorting/search … may be invented."
  - §32.3 satır 576: "… server paging/search/sort …" bağlı işlemler dışında.
  - §32.4 tablosu (satır 584-589): adaptör yüzeyi dört rota; yeni `GET api/eligible-shipments` bu tabloda yok.
  - §32.5 (satır 609-): liste süzgecinde `shipmentId` "UUID text input (not a lookup)" (CCC-15 S-4 ile seçiciye çevrilir).
  - §32.6 satır 626: `shipmentId` "UUID text + Resolve".
  **`pack_approval.py` (`scripts/pack_approval.py`) bu değişiklikte kırmızı kalır; PR açıklamasında CCC-1 istisnası olarak açıkça yazılır.**
  (CT bu WP için `pack_approval.py`'yi koşmadı; kırmızı olacağı CCC-1 ve BBB-7 emsalinden gelen beklentidir, ölçüm değildir.)
  Yetki sırası: paket > `domain-config.md` > `AGENTS.md` > `.antigravity/`; CCC-1 yalnız yukarıdaki beş hükmü aşar. WP ile paket başka bir
  yerde çelişirse **paket geçerlidir**; çelişkiyi CT'ye yaz, kendin çözme.
- **XMC-001 onayı (CCC-16):** MOD-0186 İadeler'in müşteri adı okuma parçası (`ReturnNames.CustomerAsync` ve ona bağlı tekilleştirme / eşzamanlılık
  kapısı) paylaşılan bir parçaya taşınır; **İadeler davranışı değişmez** (§2.7, K-AC-11, K-AC-12). Bu onay yalnız o parça içindir; İadeler'in
  başka bir dosyası ya da davranışı bu WP'de değişmez.
- Karar kayıtları (hepsi aynı dosya): CCC-1 (yetki yolu), **CCC-2** (sıra: MOD-0184 DL-3'ten hemen sonra), **CCC-3** ("Kanıt Referansları" —
  şimdi yardım metni, dosya eki sonra MOD-0262-FU01 ile ayrı işte), **CCC-4** (Neden Kodu — bu WP'nin dışında), **CCC-15** (S-1 hat dalı,
  S-2 beş çağrı, S-4 süzgeç, S-7 anahtar silme), **CCC-16** (S-5 müşteri adı + XMC-001); LE varsayılanı **BBB-3** (`e16def18a`); ayrık
  derleme kopyası **BBB-8** emsali.
- Emsal: MOD-0186 İadeler uygun-sevkiyat seçicisi — paket `MOD-0186-reverse-logistics.md` (r12) **§35.3** satır 1140-1147 (oluşturma
  seçicisi + `any=true` liste süzgeci); hat `ee02dfe11`'de `frontend/Diten.Web/Controllers/SupplyChainReturnsController.cs` `EligibleShipments`
  satır 182-216, `ReturnNames` satır 460-544 (`CustomerAsync` 471-481, `Once` 521-530, `Gate` 532-538);
  `Views/SupplyChain/Returns/_CreateEditOffcanvas.cshtml` satır 38-55; `Views/SupplyChain/Returns/_Filter.cshtml` satır 32-35;
  `wwwroot/assets/js/SupplyChain/Returns/index.js` `picker` / `shipmentPicker` / `customerText` satır 269-327, süzgeç 1259-1270, bağlama 1503-1509.

Önek: `W = frontend/Diten.Web/`, `WT = frontend/Diten.Web.Tests/`.

## 0. Başlama kapıları (fail-closed — biri tutmazsa kod yok)

1. **K-1 — Paket sha'sı.** `git show HEAD:execution/domains/supply-chain-execution/module-packs/MOD-0187-claims-management.md | tr -d '\r' | sha256sum`
   → `18c65871…5778`. Farklıysa **dur**: §22 / §32 satır atıfları yeniden ölçülür, CT'ye yazılır.
2. **K-2 — Sıra (CCC-2).** MOD-0184 DL-3 (WP-0184-DL3) CT kabulü yazılmış olmalı; yazılmadan kod yok. Kabul kaydının yolu rapora.
3. **K-3 — Dal (CCC-15 S-1, S-3).** Dal adı **`feature/sce/mod-0187-pick-01-claims-shipment-picker`** (CT onayı). Taban **MVP-1 hattı**
   `feature/sce/mod-0173-inventory-ledger-valuation` @ **`ee02dfe11`** (`origin/main` değil). Dal CT tarafından açılır; geliştirici dal açmaz.
   CT ölçümü 2026-12-07: yerel hat ref'i = `ee02dfe11`; `origin/feature/sce/mod-0173-inventory-ledger-valuation` = `902383037` (yerel hattın
   atası, 1365 commit geride — hat itilmemiş). Taban yerel `ee02dfe11`'dir.
   Doğrula (çıkış 0): `git merge-base --is-ancestor ee02dfe11 HEAD` ve `git merge-base --is-ancestor e16def18a HEAD` (BBB-3 tabanda).
4. **K-4 — Ayrık çalışma kopyaları (BBB-8 emsali).** Ana checkout (`C:/Users/Ali/erp-vnext`, hat dalı) **dokunulmaz**: Inventory 5067 oradan
   `dotnet watch` ile koşar; derleme / test / sabotaj orada yapılmaz, oraya commit girmez. İki ayrı worktree:
   (a) dal worktree'si `git -c core.autocrlf=false worktree add <yol> feature/sce/mod-0187-pick-01-claims-shipment-picker` (commit'ler burada);
   (b) derleme ve sabotaj için ayrık kopya `git -c core.autocrlf=false worktree add --detach <yol> <dilim-sonu>` (sabotaj commit edilmez).
   Kanıt `git ls-files --eol` örneğinde `w/lf`. vitest için `node_modules` bağlantısı (junction) ayrık kopyada kurulur.
5. **K-5 — Ölçülen üretim dosyaları değişmemiş olmalı** (taban `ee02dfe11`, LF sha256). Farklıysa satır atıflarını yeniden ölç, farkı rapora yaz:

   | Dosya | LF sha256 (`ee02dfe11`) |
   |---|---|
   | `W/Controllers/SupplyChainClaimsController.cs` | `3d45d3cc15773f5a4b301dd7d02ea42a9f2f30e39b9ac4e1c04ec776afe31645` |
   | `W/Views/SupplyChain/Claims/_CreateEditOffcanvas.cshtml` | `019f704d3a746e169e9160cc78c37dc96b1afe1903b224ff29d10bde1593ac89` |
   | `W/Views/SupplyChain/Claims/_Filter.cshtml` | `e3aba284cb48c6bf3d765f034835217f051e3541fe9ecae95958a699794d2134` |
   | `W/wwwroot/assets/js/SupplyChain/Claims/index.js` | `d5a99d20072672560afbe7d5899c5b7f4d6e0030f2c636a8782fa8c6f1f16ed5` (`e16def18a` dahil) |
   | `W/Controllers/SupplyChainReturnsController.cs` | `5bf1e8c25fb6641485f84c6bd71da19e2a4715bcfcf7c06d14c19a3362f32999` |
   | `WT/Controllers/SupplyChainReturnsControllerTests.cs` (değişmeyecek) | `d05228ade336f768cc44e8a4bccc3ab93535131b7a448393784e98984db49c9a` |

6. **K-6 — Dilim başı taban koşusu** (§6) koşulmadan kod yazılmaz; taban kırmızıları adıyla rapora, aynı gün **hat tabanında** (`ee02dfe11`)
   ölçülerek ayrılır. İadeler testlerinin dilim başı sonucu ayrıca kaydedilir (K-AC-12 karşılaştırması).

## 1. Amaç

Beste'nin canlı geri bildirimi (CCC tetikleyeni): "Yeni Talep" penceresi sevkiyatı UUID olarak elle istiyor ("Sevkiyatın UUID değerini girin",
`ShipmentIdHelp`); liste süzgeci de aynı UUID kutusunu kullanıyor. Kullanıcı sevkiyatı **numarası ya da kaynak belgesiyle arar, satırda
numara · müşteri · durum · tarih görür ve listeden seçer**. Oluşturma penceresinde seçim bugünkü çözümleme akışını
(`resolveShipment` → `GET api/shipments/{id}`) çalıştırır; uygunluk notu ve taşıyıcı onay kutusu bugünkü gibi davranır. Süzgeçte seçim
dondurulmuş `shipmentId` sorgu parametresini gönderir. Sözleşme ve servis değişmez; giden `shipmentId` bugünkü UUID'dir.

Ayrıca (CCC-3): "Kanıt Referansları" yardım metni ne yazılacağını örnekle söyler — tutanak no, CMR / irsaliye no, fotoğraf dosya adı.

## 2. Kapsam

### 2.1 Web adaptörü — yeni `GET /SupplyChain/Claims/api/eligible-shipments?search=&page=&any=`

Emsal `SupplyChainReturnsController.EligibleShipments`'ın Hasar Talepleri karşılığı; **`SupplyChainClaimsController`'da**.

- Öznitelikler: `[HttpGet("api/eligible-shipments")]`, `[JsonAdapterEndpoint]` (sınıf zaten `[Authorize]`).
- Yetki (UAS-001 §4, adaptörde görüntü kararı; otorite servistir):
  - `any=false` (oluşturma penceresi): `supplychain.claims.create` **ve** `supplychain.shipments.read` (bugünkü `ResolveShipment` çifti).
  - `any=true` (liste süzgeci): `supplychain.claims.read` **ve** `supplychain.shipments.read` (Returns emsali: süzgeç okuma yetkisiyle).
  - Eksikse Gateway çağrısı yapılmadan 403 `FORBIDDEN` (Claims yayımlı kodu; Returns'ün `INVALID_REQUEST`'i değil).
  - Servis tarafında `queryShipments` `[HasPermission(ShipmentPermissions.Read)]` taşır
    (`services/Diten.SupplyChainService/src/Diten.SupplyChainService.Api/Controllers/ShipmentsController.cs:14`) — değişmez. Yeni izin anahtarı yok.
- Girdi sınırları (emsal): `page` 1-50, `search` ≤ 100 karakter (sözleşme `maxLength: 100`); dışı 400 `INVALID_REQUEST`. `search` kırpılır;
  boşsa gönderilmez.
- Kapsam: belirteç yoksa 401 `UNAUTHENTICATED`; tarayıcı izi (`X-Correlation-Id`) yoksa / bozuksa 400; kiracı JWT iddiasından
  (`TryResolveScopeClaim`, yoksa 403 `FORBIDDEN`); şirket **`?legalEntityId=`** ile (`LegalEntityScopeRequest.TryResolve`, yoksa 400
  `INVALID_REQUEST`). Gateway'e `Authorization` + `X-Tenant-Id` + `X-Legal-Entity-Id` + tarayıcı izi gider — bugünkü `LookupShipmentAsync`
  başlık politikası. Sorgu dizgisinde kapsam anahtarı **gönderilmez**.
- Downstream: `GET /api/shipment-bundle/shipments` (`queryShipments`, SHIPMENT-BUNDLE 3.5.0 eki: `search`, `orderBy`, `orderDir`).
  Sözleşmede `status` **tek değer** alır; **CCC-15 S-2: beş durum için beş ayrı çağrı** (İadeler yolu):
  `page={page}&pageSize=20&orderBy=plannedShipAt&orderDir=desc&status={durum}[&search=…]`. Sonuç: sayfa başına en çok 100 satır; sıralama
  durum bazında (global değil); `hasMore` herhangi bir durum çağrısında `page × 20 < filteredTotal (yoksa total)` ise true. `any=true`'da tek
  çağrı, `status` gönderilmez.
  Durum listesi §2.4'teki tek kaynaktan (`ClaimUiLifecycle.EligibleShipmentStatuses`) okunur; adaptörde yeniden yazılmaz.
- Yanıt (tarayıcıya giden tek şekil): `{ "items": [ { "id", "number", "date", "status", "customer" } ], "hasMore": bool }`.
  `id` = `shipmentId` (yalnız UUID biçimindekiler; seçenek değeri, **metin olarak gösterilmez**), `number` = `shipmentNumber`,
  `date` = `plannedDeliverAt` yoksa `plannedShipAt`, `status` = sevkiyat durumu kodu, `customer` = §2.7'deki paylaşılan parçanın sonucu
  (`{state, name?, code?}`) — `crm.account.read` yoksa `null` ve CRM çağrısı yapılmaz. `customerRef`, `lifecycleCorrelationId`, `carrierId`
  ya da başka alan **taşınmaz**.
- Hatalar: Gateway 401/403 → aynı kod; 5xx, ulaşılamaz ya da zarf bozuk → 503 `CLAIM_REFERENCE_UNAVAILABLE`; başka 4xx → 400
  `INVALID_REQUEST`. Müşteri okuması başarısızsa satır kalır, `customer.state = "unavailable"` (seçici bozulmaz). Yalnız `PublishedCodes`
  kümesinden kod üretilir; ham gövde tarayıcıya gitmez; günlükte yalnız durum kodu ve iz (gövde ve CRM verisi yok, RB-26).
- **Yok:** sevkiyat başına `getShipment`; müşteri adıyla arama (sözleşme `search` yalnız numara ve kaynak belge).

### 2.2 Görünüm — oluşturma penceresi `W/Views/SupplyChain/Claims/_CreateEditOffcanvas.cshtml`

Hat satır 36-47'deki blok (`claimShipmentId` metin kutusu + `btnResolveShipment` "Sorgula" düğmesi + `ShipmentIdHelp`) şununla değişir:

- `<select id="claimShipmentId" class="form-select" data-placeholder="@Localizer["ShipmentSelect"]" aria-describedby="claimShipmentIdHelp"></select>`,
  `.diten-field` + `bx-package` simgesiyle (Returns satır 43-46 deseni). `btnResolveShipment` **kalkar**.
- Yardım `<div id="claimShipmentIdHelp" class="form-text">@Localizer["ShipmentPickerHelp"]</div>` — "numara ya da kaynak belge ile arayın"
  (müşteri adıyla arama vaat edilmez; satırda müşteri **gösterilir** ama aranmaz).
- `claimShipmentResolved`, `claimEligibilityNote`, `claimIneligibleNote` ve taşıyıcı onay kutusu **aynen kalır**. Uygunluk kuralı yalnız
  `EligibilityNote`'ta yazılı kalır (Returns CT-T3 deseni).
- `formLegalEntity` seçimi ve konumu değişmez. Alan sayısı 6 kalır (`form_field_count: 6`); HTML doğrulama özniteliği eklenmez
  (`Create_form_adds_no_client_tightening`).
- Yorum satırı: `@* MOD-0187 WP-0187-PICK-01 (CCC-1): search picker through api/eligible-shipments; no UUID text input. *@`

### 2.3 Görünüm — liste süzgeci `W/Views/SupplyChain/Claims/_Filter.cshtml` (CCC-15 S-4)

Hat satır 37-42'deki çip (`input#filterShipmentId` UUID metni + `filterShipmentIdHelp` / `ShipmentIdHelp`) Returns `_Filter.cshtml` satır 32-35
deseniyle değişir: `<select id="filterShipmentId" class="form-select form-select-sm" data-placeholder="@Localizer["ShipmentSelect"]"></select>`;
`filterShipmentIdHelp` kalkar. Yorum: `@* WP-0187-PICK-01 (CCC-15 S-4): shipment picker; sends the frozen shipmentId parameter. *@`
Süzgecin öteki çipleri (şirket, durum) değişmez. Sorgu parametreleri yine yalnız `shipmentId` ve `status` (§32.5).

### 2.4 Tek kaynak — uygun durumlar

- `W/Models/SupplyChain/Claims/ClaimViewModels.cs` satır 80-82 `ClaimUiLifecycle.EligibleShipmentStatuses` zaten var; adaptör bunu kullanır.
- `index.js` satır 67 `ELIGIBLE_SHIPMENT_STATUSES` (aynı beş değer) kalır; parite testi (T-5) iki listenin aynı olduğunu sabitler.

### 2.5 Betik — `W/wwwroot/assets/js/SupplyChain/Claims/index.js`

- Select2 seçici (Returns `picker` deseni: `ajax.delay: 250`, iptal edilebilir `transport`, `processResults` + `pagination.more = hasMore`,
  `dropdownParent` = ofcanvas ya da `document.body`, `language.searching/noResults/errorLoading` → `PickerSearching` / `PickerNoResults` /
  `PickerUnavailable`).
- **Oluşturma seçicisi:** URL `withScope(`${endpoint}/eligible-shipments?page=…[&search=…]`, formScope())` — **pencerenin şirketi**
  (`formLegalEntity`), sayfa süzgecinin değil; talep o şirkette oluşur.
- **Süzgeç seçicisi:** URL `…&any=true…`, `withScope(…, legalEntityScope)` — sayfanın uygulanmış şirketi. **Düzeltme 2026-12-09
  (canlı tur 01 B-1, CCC-108):** kapsam süzgeçte o an seçili şirket (`filterLegalEntity`, boşsa `legalEntityScope`); kod WP-0187-BRD-01 §2.8'de. `applyFilters` `shipmentId`'yi
  seçicinin değerinden alır (yorum "chosen in the picker; backend validates"); `syncFilterControls` seçiciyi uygulanmış değere getirir
  (Returns `setOption` deseni; uygulanmış değer boşsa temizlenir). Süzgeç şirketi değişince süzgeç seçimi temizlenir.
- Satır metni: `number · müşteri · durum etiketi · tarih`. Müşteri metni Returns `customerText` kuralıyla: `resolved` → "kod · ad",
  `oldRecord` → `OldRecord`, `notFound` → `NameNotFound`, öteki → `NameUnavailable`; `customer === null` (yetki yok) → müşteri parçası
  gösterilmez. Numara yoksa `NotProvided`. **GUID hiçbir zaman metin olarak gösterilmez**; UUID biçiminde olmayan `id` satırı atılır.
- Oluşturmada seçim (`change`) bugünkü `resolveShipment`'ı çalıştırır; geç yanıt koruması (`resolveSequence` + `input.value === requested`,
  CU-13) aynen kalır. Boş seçim (temizleme) uyarı göstermez, çözümlenmiş bilgiyi ve taşıyıcı kutusunu temizler, kaydet düğmesi kapalı kalır.
  Bugünkü "UUID değilse 400 uyarısı" dalı yalnız boş seçimde sessiz dönüşe çevrilir.
- Pencere şirketi (`formLegalEntity`) değişince oluşturma seçimi temizlenir.
- `openCreate`: `form.reset()` sonrası seçici boşaltılır; **`e16def18a` satırları (pencere sayfanın şirketiyle açılır) korunur** ve seçici
  o şirketle çalışır.
- `btnResolveShipment` dinleyicisi ve `claimShipmentId` `input` dinleyicisi kalkar; yerine seçicinin `change` dinleyicisi.
- `buildCreateBody` `shipmentId`'yi seçicinin değerinden okur; gövde şekli değişmez.
- İdempotency: anahtar pencere açılınca bir kez üretilir, seçim değişince **yenilenmez** (paket §32.8, Q403).

### 2.6 Yerelleştirme — `W/Resources/Views/SupplyChain/Claims/ClaimsIndex.{en,tr,fr,es,zh,ar,ru}.resx` (7 dil, hepsi aynı değişiklik)

| Anahtar | Değişiklik | en (öneri; diğer 6 dil l10n-agent / çevirmen) |
|---|---|---|
| `ShipmentSelect` | **yeni** | "Search and select a shipment" |
| `ShipmentPickerHelp` | **yeni** | "Search by shipment number or source document." |
| `PickerSearching` / `PickerNoResults` / `PickerUnavailable` | **yeni** | "Searching…" / "No matching shipment." / "The list could not be loaded." |
| `OldRecord` / `NameNotFound` / `NameUnavailable` | **yeni** (yoksa; Returns'teki anlamla) | "Old record" / "Not found" / "Name unavailable" |
| `EvidenceHelp` | **değişir** (CCC-3) | "Optional. Write a reference, e.g. damage report no., CMR / delivery note no., photo file name. References are sent in the order shown." |
| `ShipmentIdHelp`, `Resolve`, `ResolveFirst` | **silinir** (CCC-15 S-7; 7 dilde birlikte) | — |

- tr `EvidenceHelp`: "İsteğe bağlı. Referans yazın; ör. tutanak no, CMR / irsaliye no, fotoğraf dosya adı. Referanslar gösterilen sırayla gönderilir."
- Silmeden önce geliştirici `grep` ile üç anahtarın başka kullanımı olmadığını ölçer (görünüm, köprü, betik, testler); kullanım çıkarsa
  **dur**, CT'ye yaz. Bir testin zorunlu anahtar listesi (`Mandatory_keys_and_all_eighteen_error_codes_are_localized`) bunlardan birini
  içeriyorsa liste güncellenir (gerekçe rapora).
- `W/Views/SupplyChain/Claims/_IndexL10n.cshtml` köprüsüne yeni anahtarlar eklenir, silinenler çıkar; `index.l10n.js` deseni neyse o izlenir.
- Hiçbir görünen metin `.cshtml` / `.js` içinde sabit yazılmaz. Yalnız sayfaya özel `ClaimsIndex` dosyaları; `SharedResource` ve
  `ReturnsIndex` dosyaları değişmez.
- Ölçülen bugünkü değerler (hat `ee02dfe11`): en `EvidenceHelp` = "Optional. References are sent in the order shown.",
  tr = "İsteğe bağlı. Referanslar gösterilen sırayla gönderilir."; en `ShipmentIdHelp` = "Enter the shipment's UUID.".

### 2.7 Paylaşılan müşteri adı parçası (CCC-16, XMC-001 onaylı)

- **Taşınan:** `ReturnNames`'in müşteri yolu — `CustomerAsync` (hat satır 471-481) ve onun kullandığı istek-içi tekilleştirme (`Once`) +
  en çok 4 eşzamanlı okuma kapısı (`Gate`, `SemaphoreSlim(4)`). Kural aynen: `customerRef` yok → `oldRecord`; küçük harf GUID değil →
  `notFound`, CRM çağrısı yok; CRM 404 → `notFound`; 200 → `resolved {name, code}` (`ShipmentCustomer.ReadDetail`); öteki / istisna →
  `unavailable`. İstekler arası ya da kiracılar arası önbellek yok; her okumada çağıranın belirteci. CRM'den okunan hiçbir şey günlüğe yazılmaz.
- **Biçim (bağlayıcı):** yeni dosya `W/Models/SupplyChain/Shipments/ShipmentCustomerNames.cs` (mevcut `ShipmentCustomer` ile aynı ad alanı,
  `Diten.Web.Models.SupplyChain.Shipments`), istek başına örneklenen `internal sealed class ShipmentCustomerNames`. Gateway okuması dışarıdan
  verilir: kurucu `Func<string, CancellationToken, Task<(int Status, string Body)>> gatewayGet` alır — böylece **her denetleyici kendi başlık
  politikasıyla** okur (Returns: `GatewayGetAsync` + Returns başlıkları; Claims: §2.1 başlıkları). Sınıf `HttpClient`, `Request`, `User`
  ya da denetleyici türü görmez. `crm.account.read` sabiti (`CrmAccountRead`) bu sınıfa ya da ortak bir sabite taşınır; iki denetleyici aynı
  sabiti kullanır, metin değişmez.
- **Returns tarafı (en küçük değişiklik):** `ReturnNames.CustomerAsync` gövdesi paylaşılan parçaya devredilir (aynı imza; `ReturnNames`
  içinde bir `ShipmentCustomerNames` örneği). `LocationAsync`, `LotAsync`, `SkusAsync`, `Label` ve Returns'ün öteki tüm kodu **değişmez**.
  Konum / parti okumaları da `Once`/`Gate` kullandığından `ReturnNames`'in kendi `Once`/`Gate`'i yerinde kalabilir; müşteri okumasının
  tekilleştirme ve 4'lü kapısı paylaşılan sınıfta olur. **Bir istekteki toplam eşzamanlı okuma sayısı İadeler için artmamalı**: müşteri +
  konum + parti okumaları bugün aynı 4'lü kapıyı paylaşıyor; paylaşılan sınıf ayrı kapı açarsa İadeler'de üst sınır 4'ten 8'e çıkar → bu
  kabul edilmez. Çözüm geliştiricinin: ya `ReturnNames` kapısını paylaşılan sınıfa verir (ör. kurucuya isteğe bağlı `SemaphoreSlim`), ya da
  paylaşılan sınıf yalnız saf eşleme (CRM yanıtı → `{state,…}`) olur ve kapı/tekilleştirme her denetleyicide kalır. Seçilen biçim rapora
  yazılır, K-AC-11 kanıtı ona göre verilir.
- **Claims tarafı:** `EligibleShipments` satırları için istek başına bir `ShipmentCustomerNames`; `crm.account.read` yoksa hiç örneklenmez.
- Bu parçadan başka İadeler dosyasına dokunulmaz. `WT/Controllers/SupplyChainReturnsControllerTests.cs` **değiştirilmez**.

### 2.8 Kapsam dışı

- **reasonCode → CCC-4, ayrı WP.**
- Kanıt için "Dosya ekle" (CCC-3 "sonra": MOD-0262-FU01 belge deposu `main`'e girince ayrı iş, paket revizyonu ister).
- Müşteri adıyla arama (sözleşme `search` yalnız numara ve kaynak belge; sözleşme değişikliği CCC-1 dışında).
- Yükler (MOD-0185), Kapasite (MOD-0192), S&OP (MOD-0190) seçicileri (CCC-2: kendi işlerine ek).
- DL-2 korelasyon kökü değişiklikleri (`ClaimRootResolution`, `CLAIM_CORRELATION_MISMATCH` kaldırılması) — DL-2 işi; bu WP onlara dokunmaz.
- Servis, sözleşme (`docs/analysis/contracts/**`), Gateway, `ocelot.json`, `_Layout.cshtml`, `.antigravity/**`; İadeler'in görünüm, betik,
  resx ve test dosyaları; `SupplyChainReturnsController.cs`'in §2.7 dışındaki her satırı.

## 3. İzinli dosyalar (başka yol yok)

| # | Dosya | Değişiklik |
|---|---|---|
| F1 | `W/Controllers/SupplyChainClaimsController.cs` | §2.1 yeni eylem; dosya başı yorumuna yeni yüzey satırı |
| F2 | `W/Views/SupplyChain/Claims/_CreateEditOffcanvas.cshtml` | §2.2 |
| F3 | `W/Views/SupplyChain/Claims/_Filter.cshtml` | §2.3 |
| F4 | `W/wwwroot/assets/js/SupplyChain/Claims/index.js` | §2.5 |
| F5 | `W/Views/SupplyChain/Claims/_IndexL10n.cshtml` | köprü anahtarları |
| F6-F12 | `W/Resources/Views/SupplyChain/Claims/ClaimsIndex.{en,tr,fr,es,zh,ar,ru}.resx` | §2.6 |
| F13 | `W/wwwroot/assets/js/SupplyChain/Claims/index.l10n.js` | yalnız köprü deseni gerektiriyorsa |
| F14 | `W/Models/SupplyChain/Shipments/ShipmentCustomerNames.cs` (yeni) | §2.7 paylaşılan parça |
| F15 | `W/Controllers/SupplyChainReturnsController.cs` | **yalnız** §2.7: `ReturnNames.CustomerAsync` devri (+ gerekirse kapı paylaşımı, `CrmAccountRead` sabitinin yeri). Başka satır yok |
| T1 | `WT/Controllers/SupplyChainClaimsControllerTests.cs` | §5.1 T-1…T-4, T-8; rota yüzeyi testi (`Adapter_surface_is_exactly_the_four_bound_operations`, hat satır 313-326) beşinci rotayı içerir |
| T2 | `WT/Forms/ClaimFormContractTests.cs` | §5.1 T-5…T-7, T-9 |
| T3 | `WT/JavaScript/ClaimIndexBehaviorTests.cs` | eski "Resolve" düğmesine / UUID girişine bağlı iddialar (hat satır 87, 220) seçiciye göre güncellenir; korumanın kendisi kalır |
| T4 | `WT/Models/ShipmentCustomerNamesTests.cs` (yeni; klasör adı mevcut düzene göre) | §5.1 T-10 |
| T5 | `W/tests/claims-shipment-picker.test.js` (yeni, vitest) | §5.2 |
| T6 | `W/tests/claims-create-opens-on-page-company.test.js` | yalnız seçici DOM'u gerektirirse (değiştirilirse rapora) |

`Models/SupplyChain/Claims/ClaimViewModels.cs` **değişmez**. Başka dosya gerekirse **dur**, CT'ye yaz (XMC-001).
**`WT/Controllers/SupplyChainReturnsControllerTests.cs` ve öteki İadeler testleri değiştirilmez** — değiştirmek gerekirse bu, İadeler
davranışının değiştiği anlamına gelir: **dur**, CT'ye yaz.

## 4. Kabul ölçütleri

| # | Ölçüt | Kanıt |
|---|---|---|
| K-AC-1 | Kiracı / şirket kapsamı: Gateway'e giden her çağrıda (sevkiyat ve CRM) `X-Tenant-Id` JWT'den, `X-Legal-Entity-Id` `?legalEntityId=`'den; sorgu dizgisinde kapsam anahtarı yok; şirket yoksa 400, kiracı iddiası yoksa 403, Gateway çağrısı yapılmaz | T-2 |
| K-AC-2 | Yetki: `any=false` için `.create` + `shipments.read`, `any=true` için `.read` + `shipments.read`; eksikse 403 `FORBIDDEN`, Gateway'e 0 çağrı; `crm.account.read` yoksa `customer: null` ve CRM'e 0 çağrı; servis `[HasPermission(ShipmentPermissions.Read)]` değişmez | T-1, T-8 |
| K-AC-3 | Durum kümesi: `any=false`'ta tam beş çağrı, `status` = Dispatched, InTransit, Delivered, Exception, Closed (sıra listeyle aynı), her biri `pageSize=20&orderBy=plannedShipAt&orderDir=desc`; `any=true`'da tek çağrı, `status` yok; `search` kırpılmış ve kaçışlı | T-3 |
| K-AC-4 | Yanıt şekli: yalnız `id/number/date/status/customer` + `hasMore`; `customerRef`, kök, taşıyıcı, ham gövde yok; UUID olmayan satır atılır | T-4 |
| K-AC-5 | 7 dil: yeni / değişen anahtarlar yedi dilde aynı küme, boş değil, adını yankılamıyor; silinen üç anahtar yedi dilde yok; `EvidenceHelp` en/tr örnekleri içeriyor | T-6, T-7, var olan `Seven_resources_have_identical_non_empty_non_echo_keys`, `L10n_bridge_exposes_every_module_key` |
| K-AC-6 | LE varsayılanı korunur (BBB-3, `e16def18a`): pencere sayfanın şirketiyle açılır, oluşturma seçicisi o şirketle arar; süzgeç seçicisi uygulanmış şirketle arar | vitest `claims-create-opens-on-page-company` yeşil + T5 (a), (h) |
| K-AC-7 | Yetkisiz kullanıcıya iskelet yok (UAS-001): `CanCreate` yoksa ofcanvas / seçici DOM'a çizilmez (`Uas_gate_precedes_every_protected_surface` yeşil); 403 yanıtında pencere kapanır, ekle düğmeleri kapanır (`closeCreateAsForbidden`) | T2 var olan test + T5 (g) |
| K-AC-8 | Geç yanıt bugünkü gibi düşer; seçim değişince eski sevkiyat bilgisi DOM'da kalmaz | T5 (c) |
| K-AC-9 | Uygunluk: çözümlemede uygun olmayan durum kaydı kapatır; servis 422 `CLAIM_SHIPMENT_INELIGIBLE` otorite kalır | T5 (b) |
| K-AC-10 | Gövde: `shipmentId` UUID olarak, alan sırası ve diğer alanlar bugünkü gibi; anahtar pencere başına bir; süzgeç yalnız `shipmentId` ve `status` gönderir | T3 / T5 (h) |
| K-AC-11 | **Paylaşım biçimi (CCC-16):** müşteri adı kuralı tek yerde (F14); Returns `ReturnNames.CustomerAsync` ona devreder; Claims aynı parçayı kullanır; parça `HttpClient`/`Request`/`User` görmez, başlık politikası çağıranın; İadeler'de bir istekteki eşzamanlı okuma üst sınırı 4 kalır | T-10 + kod okuması (rapor §11 madde 6) |
| K-AC-12 | **İadeler davranışı değişmez:** `WT/Controllers/SupplyChainReturnsControllerTests.cs` bayt-eşit (LF sha256 = K-5 tablosu) ve **tamamı yeşil** (özellikle `Rb3_Eligible_picker_asks_delivered_and_closed_with_search_and_resolves_the_customer`, `Rb25_*`, `VerF2_*`); İadeler vitest / JavaScript testleri yeşil; dilim başı / sonu İadeler sayıları aynı | §6 koşuları, K-5 sha |

## 5. Testler

### 5.1 Web.Tests (`WT/`)

- **T-1** `Eligible_shipments_needs_create_and_shipments_read` (Theory: yalnız `.create`, yalnız `shipments.read`, hiçbiri; `any=true` için
  yalnız `.read`, yalnız `shipments.read`) → 403 `FORBIDDEN`, yakalayıcı işleyicide 0 istek.
- **T-2** `Eligible_shipments_scope_rides_headers_only`: sevkiyat ve CRM isteklerinin URL'sinde `legalEntityId` / `tenantId` yok; başlıklar
  JWT ve sorgudan; şirket yok → 400 ve 0 istek.
- **T-3** `Eligible_shipments_queries_each_claim_eligible_status_once`: `any=false` beş istek, `status` değerleri **sabit beşli dizi** ile
  karşılaştırılır (tek kaynağın kendisi sabotaj hedefidir); `any=true` tek istek, `status` yok; `" 0042 "` → `search=0042`; `page=0`, `51`,
  101 karakter → 400.
- **T-4** `Eligible_shipments_projects_five_fields_and_never_the_root`: gövdede `lifecycleCorrelationId`, `carrierId`, `customerRef` olan satır →
  yanıtta yalnız beş alan; UUID olmayan `shipmentId` satırı atılır; Gateway 502 boş gövde → 503 `CLAIM_REFERENCE_UNAVAILABLE`.
- **T-8** `Eligible_shipments_customer_follows_crm_permission_and_states`: `crm.account.read` yok → `customer: null`, CRM'e 0 istek; var →
  `customerRef` yok `oldRecord`, büyük harf / bozuk → `notFound` ve CRM'e 0 istek, CRM 404 → `notFound`, 200 → `resolved` ad + kod, 503 →
  `unavailable` ve satır kalır; aynı `customerRef` iki satırda → CRM'e **bir** istek.
- Rota yüzeyi testi beş rotaya güncellenir (`GET api/eligible-shipments` eklenir).
- **T-5** (T2) `Eligible_status_lists_agree`: `ClaimViewModels.cs` listesi ile `index.js` `ELIGIBLE_SHIPMENT_STATUSES` aynı küme.
- **T-6** (T2) `Create_form_has_a_shipment_picker_not_a_uuid_input`: `select#claimShipmentId`, `type="text"` yok, `btnResolveShipment` yok,
  yardım `ShipmentPickerHelp`; altı alan testi yeşil kalır.
- **T-9** (T2) `Filter_has_a_shipment_picker_not_a_uuid_input`: `_Filter.cshtml`'de `select#filterShipmentId`, `input#filterShipmentId` yok,
  `filterShipmentIdHelp` yok.
- **T-7** (T2) `Evidence_help_names_examples_and_old_keys_are_gone`: en `EvidenceHelp` "CMR" içerir; tr "tutanak" ve "irsaliye" içerir; en
  `ShipmentPickerHelp` müşteri adıyla arama vaat etmez (`(?i)customer name` yok — `ReturnFormContractTests.cs:310-311` deseni);
  `ShipmentIdHelp`, `Resolve`, `ResolveFirst` yedi dilde yok.
- **T-10** (T4) `ShipmentCustomerNames` birim testleri: T-8'deki durum eşlemesi doğrudan sınıf üzerinde (sahte `gatewayGet` ile); tekilleştirme;
  kapı biçimine göre eşzamanlılık üst sınırı (paylaşılan kapı verildiyse onu kullandığı).

### 5.2 vitest (`W/tests/claims-shipment-picker.test.js`, üretim betiğini yükler — kendi kopyası değil, Çekirdek 10)

Emsal `claims-create-opens-on-page-company.test.js` kurulumu. Senaryolar: (a) oluşturma seçicisi URL'si `formLegalEntity` değerini taşır,
süzgeç şirketini değil; (b) seçim `GET …/api/shipments/{id}?legalEntityId=` çağırır, numara / durum / taşıyıcı kutusu dolar, uygun olmayan
durum kaydı kapatır; (c) önceki seçimin geç yanıtı DOM'u doldurmaz; (d) pencere şirketi değişince seçim temizlenir; (e) satır metninde UUID
yok, müşteri `resolved` / `oldRecord` / `notFound` / `unavailable` / `null` için doğru metin; (f) `openCreate` sonrası seçim boş, şirket =
sayfa şirketi; (g) 403 yanıtı pencereyi kapatır; (h) süzgeç seçicisi `any=true` ve uygulanmış şirketle arar, uygula `shipmentId`'yi seçimden
gönderir, sıfırla seçimi temizler.

## 6. Ölçüm komutları (filtresiz; en fazla 2 tam koşu: dilim başı + dilim sonu)

- Ayrık kopyada (K-4 b): `dotnet test frontend/Diten.Web.Tests` (tam takım; süzgeç yalnız sabotaj koşularında). Çıktı dosyaya yönlendirilir,
  boruya verilmez.
- `npm test` (`frontend/Diten.Web`, `vitest run`) tam takım.
- İadeler karşılaştırması: dilim başı ve sonu `SupplyChainReturnsControllerTests` ve İadeler vitest dosyalarının geçen / kalan sayıları
  (tam koşunun içinden okunur; ayrı süzgeçli koşu gerekmez).
- Yerelleştirme: 7 `ClaimsIndex` dosyasında yinelenen anahtar taraması (hat birleşmesi notu: sessiz yinelenen satır görüldü).
- `git diff --stat ee02dfe11..<dilim-sonu>` yalnız §3 yollarını göstermeli; `WT/Controllers/SupplyChainReturnsControllerTests.cs` görünmemeli.

## 7. Sabotaj listesi (üretim koduna tek değişiklik; her biri kırmızı, sonra bayt-eşit geri al; commit edilmez)

| # | Üretim dosyası | Geçici değişiklik | Kırmızı olması gereken |
|---|---|---|---|
| PS-1 | F1 `EligibleShipments` | `ShipmentRead` denetimi silinir | T-1 |
| PS-2 | F1 | `any=false`'ta `Create` yerine `Read` denetlenir | T-1 |
| PS-3 | F1 | `X-Legal-Entity-Id` başlığı yerine `&legalEntityId=` sorguya eklenir | T-2 |
| PS-4 | `ClaimViewModels.cs:81-82` | `"Exception"` çıkarılır | T-3 ve T-5 |
| PS-5 | aynı yer | `"Planned"` eklenir | T-3 ve T-5 |
| PS-6 | F1 | `search` kırpılmadan gönderilir / 100 sınırı kaldırılır | T-3 |
| PS-7 | F1 | yanıt satırına `carrierId` (ya da `customerRef`) eklenir | T-4 |
| PS-8 | F1 | `crm.account.read` denetimi kaldırılır (müşteri her zaman okunur) | T-8 |
| PS-9 | F14 | büyük harf GUID'de de CRM çağrılır (`IsCustomerRef` atlanır) | T-8, T-10 **ve** `Rb25_A_malformed_stored_customer_is_not_found_with_no_crm_call` |
| PS-10 | F14 | CRM 404 → `unavailable` | T-8, T-10 **ve** İadeler `Rb25_*` |
| PS-11 | F14 | tekilleştirme kaldırılır (her satıra CRM çağrısı) | T-8, T-10 |
| PS-12 | F4 | oluşturma seçicisi URL'sinde `formScope()` yerine `legalEntityScope` | vitest (a) |
| PS-13 | F4 | `change` dinleyicisi `resolveShipment` çağırmaz | vitest (b) |
| PS-14 | F4 | `isCurrent()` koruması kaldırılır | vitest (c) |
| PS-15 | F4 | `e16def18a` satırları silinir | `claims-create-opens-on-page-company` ve vitest (f) |
| PS-16 | F4 | süzgeç seçicisinden `any=true` düşer | vitest (h) |
| PS-17 | F2 | `type="text"` giriş geri konur | T-6 |
| PS-18 | F3 | süzgeçte `input#filterShipmentId` geri konur | T-9 |
| PS-19 | `ClaimsIndex.tr.resx` | `ShipmentPickerHelp` silinir | `Seven_resources_have_identical_non_empty_non_echo_keys` |
| PS-20 | `ClaimsIndex.en.resx` | `EvidenceHelp` eski metne döner | T-7 |
| PS-21 | `ClaimsIndex.ru.resx` | `ResolveFirst` geri eklenir | T-7 ve yedi dil eşitliği |

PS-9 ve PS-10 İadeler testlerini de kırmızıya çevirmelidir — paylaşılan parçanın İadeler'e gerçekten bağlı olduğunun kanıtı budur; yalnız
Claims testleri kırmızıysa paylaşım yapılmamış demektir (K-AC-11 kırmızı). Testin kendi kopyasını bozmak sabotaj sayılmaz. Her sabotajdan
sonra dosyanın LF sha256'sı önce = sonra; `git status` temiz.

## 8. Git ve süreç kuralları

- Dal: CT hattan açar (K-3); `main`'e ve hat dalına (`feature/sce/mod-0173-inventory-ledger-valuation`) doğrudan commit yok. Stage **yalnız
  açık dosya yoluyla** (`git add <yol>`); `git add -A` / `git add .` yasak. Amend / rebase / force yok.
- Push ve PR **bu WP'nin izni değildir**; yalnız Beste'nin açık onayıyla. Push / PR öncesi güncel ana dal birleştirilir; dalın hatta mı
  `main`'e mi gideceğini CT söyler (hat birleşmesi sırası).
- PR açıklaması zorunlu satırlar: "CCC-1 istisnası — MOD-0187 paket r2 §22 :195, §32.3 :576, §32.4, §32.5 süzgeç, §32.6 :626 aşıldı;
  `pack_approval.py` kırmızı (beklenen); paket metni sonraki revizyonda hizalanır.", "CCC-16 / XMC-001: İadeler müşteri adı parçası paylaşıldı,
  İadeler testleri değişmeden yeşil." ve "CCC-3: yalnız yardım metni; dosya eki MOD-0262-FU01 sonrası ayrı iş."
- Ekran / canlı tur: geliştirici filo başlatmaz; canlı doğrulama (Gateway 5000 üzerinden, iki şirket, uygun / uygun olmayan sevkiyat, süzgeç,
  `crm.account.read` olan / olmayan kullanıcı, İadeler seçicisi aynı) CT/Beste.
- Commit iletisi sonu: boş satır + `Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>`.

## 9. Açık sorular — kapandı (CCC-15, CCC-16; Beste 2026-12-07)

| # | Soru | Karar |
|---|---|---|
| S-1 | Taban ve `e16def18a` | **Dal MVP-1 hattından** (`ee02dfe11`), derleme ayrık detached kopyada (CCC-15, BBB-8 emsali) → K-3, K-4 |
| S-2 | Beş durum = beş çağrı | **Kabul**, İadeler yolu (CCC-15) → §2.1 |
| S-3 | Dal adı | `feature/sce/mod-0187-pick-01-claims-shipment-picker` (CT onayı) → K-3 |
| S-4 | Liste süzgeci | **Aynı işte seçiciye çevrilir** (CCC-15) → §2.3 |
| S-5 | Satırda müşteri adı | **Görünür**; XMC-001 onaylı, `ReturnNames` paylaşılır, İadeler davranışı değişmez (CCC-16) → §2.7, K-AC-11/12 |
| S-6 | WP yeri | **Olduğu yerde kalır** (`work-packs/` kökü; CT) |
| S-7 | Eski anahtarlar | `ShipmentIdHelp`, `Resolve`, `ResolveFirst` **7 dilde silinir** (CCC-15) → §2.6 |

Kod sırasında çıkan yeni soru CT'ye yazılır; geliştirici kendisi karar vermez.

## 10. Ölçüm kaydı (2026-12-07)

- Uygun durumlar **paketten**: MOD-0187 r2 §32.6 satır 633: "Eligibility (Dispatched, InTransit, Delivered, Exception, Closed)". Paket
  §24 D187-01 satır 293 yalnız "Eligible Shipment statuses" kararının gerektiğini söyler (listeyi vermez); §29 satır 506 uygunluğun "final
  Claims annex"e uyduğunu söyler. **Kodla doğrulandı:** servis `services/Diten.SupplyChainService/src/Diten.SupplyChainService.Domain/Features/Claims/ClaimLifecycle.cs:10`
  aynı beşli (`CLAIM_SHIPMENT_INELIGIBLE` 422); Web `ClaimViewModels.cs:81-82` ve `index.js:67` aynı beşli. Claims eki (annex) ayrıca açılmadı.
- `origin/main` @ `fa6b5d517` ile hat `ee02dfe11` arasında: Claims denetleyicisi, Claims görünümleri, 7 `ClaimsIndex` resx, Claims Web.Tests
  dosyaları **aynı**; `Claims/index.js` yalnız `e16def18a` (+5 satır) farkı; Returns denetleyicisi farklı (r12 kök değişikliği).
  `e16def18a` `origin/main`'de **yok**, hatta var (taban kararı bu yüzden hattır).
- `queryShipments` sözleşmesi (`docs/analysis/contracts/shipment-bundle.openapi.yaml`, hat kopyası `version: 3.6.0`): `status` tek değer,
  `search` ≤ 100, yalnız `shipmentNumber` ve `sourceDocumentId`'de alt dizgi; `orderBy` `plannedShipAt` dahil.
- `ReturnNames` (hat satır 460-544): müşteri, konum, parti ve SKU okumaları aynı `SemaphoreSlim(4)` kapısını ve istek-içi önbelleği paylaşır
  (K-AC-11'deki "üst sınır 4" koşulunun kaynağı).
- Ölçülmeyenler: `pack_approval.py` çıktısı; Web.Tests / vitest taban sayıları; servisin `queryShipments` deposunun kiracı / şirket süzgeci
  (İadeler emsalindeki başlık politikası izlenir; depo okunmadı); CRM hesap ucunun (`/api/crm/accounts/{id}`) Claims kullanıcısı için yetki
  davranışı (İadeler'de `crm.account.read` ile ölçülmüş emsal; Claims'te canlı turda doğrulanır).

## 11. Teslim raporu (bu sırayla)

1. K-1 paket sha256; taban commit'i (`ee02dfe11`); K-3 iki `merge-base` çıktısı; dal adı; K-2 kabul kaydı yolu.
2. K-5 altı dosyanın tabandaki LF sha256'sı; dilim sonunda `SupplyChainReturnsControllerTests.cs` sha256'sı (değişmemiş olmalı).
3. Commit listesi (SHA + ileti) ve `git diff --stat ee02dfe11..<dilim-sonu>`.
4. Web.Tests ve vitest sayıları dilim başı / sonu (geçen / kalan / atlanan); kırmızılar adıyla; taban kırmızılarının hat tabanında ölçümü;
   İadeler testlerinin dilim başı / sonu sayıları ayrı satırda.
5. Sabotaj tablosu: her PS için kırmızı test adı (PS-9 / PS-10'da İadeler testinin adı da) + geri alma sha kanıtı.
6. §2.7 paylaşım biçimi: seçilen kapı / tekilleştirme yerleşimi ve gerekçesi; F15'teki değişen satırlar (diff).
7. Silinen resx anahtarlarının `grep` kanıtı (başka kullanım yok).
8. Açık kalan / yeni sorular.

## 12. Kural haritası (AGENTS.md §6.1)

`multi-tenancy` (K-AC-1), `security-jwt` + `permission-key-standard` (K-AC-2; yeni izin anahtarı yok), `localization-standard` (7 dil),
UAS-001 (K-AC-7), NET-001 (aynı köken adaptör; tarayıcı Gateway'e gitmez), `git-safety` GIT-002 (§8), XMC-001 (CCC-16 onayı, yalnız §2.7),
`docs-organization` (bu dosyanın yeri — S-6 kapandı).
