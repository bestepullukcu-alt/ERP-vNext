# WP-0187-BRD-01 — MOD-0187 Hasar Talepleri: "Yeni Talep" panelinde Neden Kodu ve Para Birimi serbest metin yerine Business Reference Data (BRD) açılır listeleri (Web) + hasar nedeni setinin BRD'de oluşturulması (Platform seed + izin listesi)

Tarih: 2026-12-07 · Veren: CT (merkez, Beste adına) · Sahip: **Beste** · Yürüten: geliştirici oturumu (MVP-6)
Durum: **hazır (ready-for-dev)** — 2026-12-09, CT. §11 S-1…S-8 kapandı (CCC-40…47); PICK-01 canlı tur 01 + B-1/G-1 (CCC-108, §2.8). Önceki: taslak; CT "hazır (ready-for-dev)"
işaretini koyar. Bu WP onaylandığında kod yazma iznidir; commit dışında push, PR ya da dağıtım izni değildir.

- Modül: **MOD-0187 — Claims Management** (`verify_module_id.py --discover "Claims Management"`: Blueprint + registry MOD-0187, sor
  "logistics claims" sahibi MOD-0187; HEAD `d93937e9e`), servis `Diten.SupplyChainService`, kiracı modülü (7 dil). Ekran
  `/SupplyChain/Claims` (Web 5001 → Gateway 5000). Servis kodu ve sözleşme bu WP'nin kapsamında **değildir**.
- İkinci modül (XMC-001): **MOD-0048-FU01 — Enterprise Business Reference Data Provider** (`--discover "Business Reference Data"`:
  Blueprint MOD-0048 "Reference Data Management", registry MOD-0048 + MOD-0048-FU01; paket
  `execution/domains/platform-shared-services/module-packs/MOD-0048-FU01-enterprise-business-reference-data-provider.md`,
  künye `owner: reference-data-owner / platform-shared-services` satır 10, `status: ready-for-dev` satır 9). Servis `Diten.Platform`.
  Bu WP Platform'a **yalnız veri + yapılandırma + test** ekler (seed JSON, iki appsettings listesi, kod varsayılan listesi, katalog testi);
  uç, şema, izin, Gateway rotası değişmez (TRM-17 emsali, aşağıda).
- Paketler (CT ölçümü 2026-12-07, `git show a74f6db9b:<yol> | tr -d '\r' | sha256sum`; `a74f6db9b` = PICK-01 dalının son kod commit'i):
  - MOD-0187 **r2**, LF sha256 `18c65871d60cb4299dc0e69de5fff8572069eebaa24d4e5e8f1fa67a7d355778` (WP-0187-PICK-01 K-1 ile aynı);
    `approvals.tsv` satır 120 — DL-2 korelasyon kökü içindir, bu işi kapsamaz.
  - MOD-0048-FU01, LF sha256 `2914b46d3f0dc52ae9215bc76b894f5a2a2798fed06ff4082adddd5807a7471a` (2972 satır); `approvals.tsv` satır
    **45**: aynı sha, `approve`, HIGH, 2026-11-02, not "§21 revizyonu …; kapsam: Treasury kümeleri ve hata sözleşmesi; ürün kodu yetkisi
    vermez". **Bu onay yeni bir hasar nedeni setini kapsamaz** → yetki yolu S-1.
- Yetki: `docs/records/decisions/2026-12/ct-owner-decisions-2026-12-07-01.md`
  - **CCC-4** (satır 14): neden kodu ayarlanabilir liste, kaynak BRD; seçilen kod bugünkü `reasonCode` metniyle gider (sözleşme değişmez);
    set ve kodları merkez BRD'de oluşturur (yerel / geliştirme verisi; üretim verisine yazılmaz); "BRD tüketim yolu (MOD-0048-FU01
    sağlayıcı, `ConsumableSets` izin listesi) ayrı iş notunda ölçülür" — **bu iş notu odur**; "gerekirse paket revizyonu ayrı karar".
  - **CCC-8** (satır 18): para birimi BRD para birimi setinden açılır liste; seçilen kod bugünkü `currency` metniyle gider; sözleşme
    değişmez; CCC-4 ile aynı iş notu.
  - **CCC-1** (satır 11): "karar kaydı + iş notu yeter" istisnası seçici işi içindir; yeni servis ucu bu istisnaya girmez. Bu WP yeni
    servis ucu **açmaz** (Platform `consumable-sets` ucu zaten var, aşağıda §12).
  - **CCC-2** (satır 12) sıra; **CCC-13** (satır 23) talep satırları bu WP'den **sonra**, paket revizyonuyla.
- Paketin şu hükümleri bu WP'nin değişikliğiyle çelişir; **CCC-4 / CCC-8 ile aşılır** (S-1'de seçilen yolla kayda geçer); paket metni bir
  sonraki revizyonda (CCC-13 revizyonu) hizalanır, bu WP paketi değiştirmez:
  - §22 satır 194-195: "No … new lookup … may be invented." (yeni Web adaptör rotası `GET api/create-options`)
  - §24 D187-03 satır 295: "… no invented two-decimal cap or ISO whitelist" (liste uydurulmaz: BRD'nin yayımlı setinden gelir; ama UI
    artık listede olmayan kodu sunmaz)
  - §26 satır 306: "No new currency/evidence lookup endpoint in this pack." (servis ucu yok; Web adaptör rotası var)
  - §32.3 satır 576: "… currency catalogue …" bağlı işlemler dışında.
  - §32.6 satır 628: `reasonCode` "Free text sent as typed; empty allowed; no HTML `required`, trim or maxlength" (S-2).
  - §32.6 satır 630: `currency` "Text sent as typed; no ISO list, no auto-uppercase".
  - §32.4 adaptör yüzeyi tablosu (PICK-01 ile beş rota) — altıncı rota eklenir.
  Yetki sırası: paket > `domain-config.md` > `AGENTS.md` > `.antigravity/`. WP ile paket başka bir yerde çelişirse **paket geçerlidir**;
  çelişkiyi CT'ye yaz, kendin çözme.
- Emsaller (salt-okunur ölçüldü):
  - **BRD set + 7 dil etiket:** `services/Diten.Platform/src/Diten.Platform.API/Seed/business-reference-data/crm-visit-reference.json`
    `visit-outcome-reason` (satır 7-21: `scope_type: tenant`, `label_tr/fr/es/zh/ar/ru` zorunlu öznitelik; satır 24-25 değer örneği;
    `display_name` = en).
  - **BRD set ekleme yolu (seed + izin listesi, kod yok):** MOD-0048-FU01 §21 TRM-17 (satır 2857-2972; §21.3 satır 2891-2905) ve
    uygulaması `c89a32392` (seed JSON + `appsettings.json` + `appsettings.Development.json` + `BusinessReferenceDataConsumableSetsOptions.cs`
    + test). Platform okuma ucu emsali `execution/domains/platform-shared-services/work-packs/WP-BRD-TENANT-CRM-SETS-mobile-reference-sets.md`.
  - **Platform katalog testi:** `services/Diten.Platform/tests/Diten.Platform.Application.Tests/BusinessReferenceData/CrmVisitReferenceCatalogTests.cs`
    (satır 54, 66, 92, 121, 135 — beş olgu).
  - **Web'de BRD okuyan SCE ekranı:** `frontend/Diten.Web/Controllers/OutboundShipmentsController.cs` satır 487-505 (`ReferenceSetAsync` →
    paylaşılan `Services/CrmReferenceSetReader` değişmeden), dile göre etiket `Models/Warehouse/OutboundDtos.cs` satır 368-374 (`TextFor`:
    `label_{dil}` yoksa `Label`).
  - **WP biçimi:** `WP-0187-PICK-01-claims-shipment-picker.md`.

Önek: `W = frontend/Diten.Web/`, `WT = frontend/Diten.Web.Tests/`, `P = services/Diten.Platform/`.

## 0. Başlama kapıları (fail-closed — biri tutmazsa kod yok)

1. **K-1 — Paket sha'ları.** `git show HEAD:<yol> | tr -d '\r' | sha256sum`: MOD-0187 → `18c65871…5778`; MOD-0048-FU01 → `2914b46d…471a`.
   Farklıysa **dur**: satır atıfları yeniden ölçülür, CT'ye yazılır.
2. **K-2 — PICK-01 kabulü.** **Karşılandı (2026-12-09):** PICK-01 hatta birleşti (`f94d92e27`), canlı tur 01 yazıldı
   (`docs/records/audits/2026-12/mod-0187-pick-01/canli-tur-01.md`, KOŞULLU), Beste kararı CCC-108: koşullu kabul + tur 01 yeter;
   B-1 ve G-1 bu işte düzeltilir (§2.8). Eski metin: WP-0187-PICK-01 CT kabulü **koşulsuz** yazılmış olmalı (bugün `docs/records/audits/2026-12/mod-0187-pick-01/ct-kabul-01.md`
   PICK-01 dalında: **KOŞULLU KABUL** — koşullar canlı tur, zh terim tutarlılığı, İadeler kapı testi boşluğu). Ya koşulsuz kabul kaydı
   ya da Beste'nin "koşullu kabul yeter, BRD-01 başlasın" kararı (S-7) olmadan kod yok. Kayıt yolu rapora.
3. **K-3 — Yetki yolu (S-1) ve sahiplik (XMC-001).** S-1 kararı karar kaydına yazılmış olmalı; Platform dosyalarına dokunma onayı
   (MOD-0048-FU01 sahibi = reference-data-owner / platform-shared-services; merkez) aynı kayıtta. Kayıt yolu rapora.
4. **K-4 — Sıra (CCC-2, CCC-13).** PICK-01'den sonra, talep satırları (CCC-13) paket revizyonundan önce. Bu WP talep satırlarına dokunmaz.
5. **K-5 — Dal ve çalışma kopyaları (S-7; BBB-8 emsali).** Önerilen dal `feature/sce/mod-0187-brd-01-claims-reason-currency`, taban PICK-01
   dal ucu **`df43d35a8`** (2026-12-09 CT ölçümü: `a74f6db9b` atası; arada yalnız kabul kaydı `4072094dc` ve zh düzeltmesi; K-1 ve K-6
   sha'larının hepsi `df43d35a8`'de aynı). Eski taban metni: `4072094dc`; kod `a74f6db9b`. Dal CT tarafından açılır. Ana checkout (`C:/Users/Ali/erp-vnext`) **dokunulmaz** (Inventory 5067
   `dotnet watch` oradan koşar). (a) dal worktree'si `git -c core.autocrlf=false worktree add <yol> <dal>`; (b) derleme / test / sabotaj
   için ayrık detached kopya (`--detach`, sabotaj commit edilmez). `git ls-files --eol` örneğinde `w/lf`; vitest için `node_modules` bağlantısı.
   Doğrula (çıkış 0): `git merge-base --is-ancestor a74f6db9b HEAD`.
6. **K-6 — Ölçülen dosyalar değişmemiş olmalı** (taban `a74f6db9b`, LF sha256). Farklıysa satır atıflarını yeniden ölç, farkı rapora yaz:

   | Dosya | LF sha256 (`a74f6db9b`) |
   |---|---|
   | `W/Controllers/SupplyChainClaimsController.cs` | `32d22f73d3e4b5e04a0bf5b5d9ea496f03d5800f43e0bfa5799b0896e933b418` |
   | `W/Views/SupplyChain/Claims/_CreateEditOffcanvas.cshtml` | `28d630c952b27dc295cc1a9479bab7d2997f9fa10ff4264748cf9e8c4a7e44ab` |
   | `W/wwwroot/assets/js/SupplyChain/Claims/index.js` | `a10fe82edccd57feb4b0a001b857a97ebd5291cb5b24bf6a5f8e04b08178388b` |
   | `W/Views/SupplyChain/Claims/_IndexL10n.cshtml` | `c29bda12fa39c7787221a7dc453c4118f33abafe0658450ed5a7e16d2abf5480` |
   | `W/Services/CrmReferenceSetReader.cs` (**değişmeyecek**) | `cd5380b334f096be1c18f415dc8a0ba96d10793eafad26f5b27d082b71b4c6be` |
   | `P/src/Diten.Platform.API/appsettings.json` | `93c391ad1e0959f362f28a80a810ea24ab427a06af768a50425f606623694d98` |
   | `P/src/Diten.Platform.API/appsettings.Development.json` | `1541610dbe7c960d1fd248a5e084933618e6f9ef2ca6e24443234de56af61d35` |
   | `P/src/Diten.Platform.Application/Features/BusinessReferenceData/Services/BusinessReferenceDataConsumableSetsOptions.cs` | `25edeeb3ebf030d6f0c3ff21f3abdfa74a73f5c24e7b1cdff9ec3780b3e59a27` |

7. **K-7 — Dilim başı taban koşusu** (§7) koşulmadan kod yazılmaz; taban kırmızıları adıyla rapora, aynı gün tabanda ölçülerek ayrılır.
8. **K-8 — Platform test kilidi.** Makinede aynı anda tek Platform test koşusu (makine geneli Mongo kilidi; iki koşu = yüzlerce kilit-zaman
   aşımı kırmızısı). Koşudan önce başka Platform koşusu olmadığı ölçülür.

## 1. Amaç

Beste'nin canlı geri bildirimi: "Yeni Talep" panelinde **Neden Kodu** ve **Para Birimi** serbest metin
(`_CreateEditOffcanvas.cshtml` satır 63-69 `input#claimReasonCode`, satır 83-91 `input#claimCurrency`; yardım "Yazıldığı gibi gönderilen üç
harfli kod"). Kullanıcı ikisini de **açılır listeden** seçer:

- Neden: BRD'de yeni, **kiracı kapsamlı ve ayarlanabilir** `logistics-claim-reason` seti (önerilen ad; S-6). Kiracı listeyi BRD yönetim
  ekranından (`/Platform/ReferenceData`, `W/Controllers/ReferenceDataController.cs` satır 11) yeni sürüm + yayınla değiştirir; kod değişmez.
- Para birimi: BRD'deki mevcut **`currency-minor-units`** seti (ISO 4217 List One, 165 kod; S-4).
- Seçilen **kod** bugünkü `reasonCode` / `currency` metni olarak gider; sözleşme, servis ve gövde şekli değişmez.

## 2. Kapsam

### 2.1 Platform — hasar nedeni seti (XMC-001; TRM-17 emsali, "yalnız seed + yapılandırma")

- **Yeni** `P/src/Diten.Platform.API/Seed/business-reference-data/supplychain-claims-reference.json`:
  - `catalog_version` `"2026.12.07-supplychain-claims-reference"`, `module` **`"BusinessReferenceData"`** (yükleyici başka modül adını
    reddeder: `treasury-reference.json` satır 4 notu, `invalid_catalog_module`), `note` (WP adı + CCC-4).
  - Tek set: `set_code` `logistics-claim-reason`, `set_name` "Logistics Claim Reason", `scope_type` **`tenant`**, `status` `Active`,
    `description` (MOD-0187 Hasar Talepleri "Yeni Talep" nedeni; kiracı kendi listesini yönetir).
  - `attribute_definitions`: `label_tr`, `label_fr`, `label_es`, `label_zh`, `label_ar`, `label_ru` — `data_type: string`,
    `is_required: true` (`crm-visit-reference.json` satır 15-20 aynen). `display_name` = en etiket.
  - `values`: §2.6'daki kodlar, `sort_order` 10, 20, …; hepsi `is_active: true`.
  - **Adı çakışma:** `claim-*` önekli setler CRM (MOD-0363 iddia yönetimi) setleridir (`crm-claims-reference.json` satır 30, 46);
    lojistik hasar seti bu yüzden `logistics-claim-` önekini taşır.
- `P/src/Diten.Platform.API/appsettings.json` `BusinessReferenceData:ConsumableSets` (satır 104-168) listesine `logistics-claim-reason`
  eklenir; **aynı kod** `BusinessReferenceDataConsumableSetsOptions.DefaultConsumableSets`'e (satır 34-120) yorumlu satırla eklenir
  (`BusinessReferenceDataConsumableSetsTests.The_shipped_configuration_and_the_code_default_list_the_same_sets` iki listenin eşitliğini sabitler).
- `P/src/Diten.Platform.API/appsettings.Development.json` `BusinessReferenceData:CatalogLoad:RequiredSetCodes` (satır 165-197) listesine
  `logistics-claim-reason` eklenir. Katalog yükleme **yalnız Development'ta** açık (`appsettings.json`'da `CatalogLoad` yok — 0 eşleşme;
  Development satır 159-163: `Enabled: true`, `TenantId` 97c5). Yükleyici klasördeki **her** `*.json`'u yükler
  (`P/src/Diten.Platform.API/Services/BusinessReferenceData/BusinessReferenceDataCatalogLoadWorker.cs` satır 52-55, 122-133) → yeni dosya
  için yol ayarı gerekmez. **Doğrudan Mongo'ya yazma yok**; veri Platform açılışında üretim yükleyicisiyle girer.
- `currency-minor-units` için Platform'da **değişiklik yok**: set zaten seed'de (`treasury-reference.json` satır 22), izin listesinde
  (`appsettings.json` satır 168) ve gerekli kodlarda (Development satır 196).
- Uç, sorgu, izin, rol tohumu, Gateway, `ocelot.json` değişmez. Platform ürün kodu değişikliği **yalnız** `DefaultConsumableSets`'e bir dize.

### 2.2 Web adaptörü — yeni `GET /SupplyChain/Claims/api/create-options`

`SupplyChainClaimsController`'da (`[Route("SupplyChain/Claims")]` satır 33):

- Öznitelikler: `[HttpGet("api/create-options")]`, `[JsonAdapterEndpoint]` (sınıf `[Authorize]`).
- Yetki (UAS-001 §4): `supplychain.claims.create` (`ClaimUiPermissions.Create`); yoksa Gateway çağrısı yapılmadan 403 `FORBIDDEN`.
  Yeni izin anahtarı **yok**; Platform ucu `[LoginOnly]` (`ConsumableReferenceDataController.cs` satır 43-44) — kiracı rolüne Platform
  izni verilmez.
- Kapsam: belirteç yoksa 401 `UNAUTHENTICATED`; kiracı JWT iddiasından (`TryResolveScopeClaim`; yoksa 403 `FORBIDDEN`). Şirket
  **gönderilmez** (setler kiracı / global; `X-Legal-Entity-Id` yok, `?legalEntityId=` yok). Sorgu dizgisinde kapsam anahtarı yok.
- Okuma: iki set (`logistics-claim-reason`, `currency-minor-units`) **paylaşılan `W/Services/CrmReferenceSetReader` ile, değiştirmeden**
  (`ReadAsync` satır 69; yol `/api/lookups/reference-data/consumable-sets/{setCode}/published-values` satır 34) — Outbound emsali
  (`OutboundShipmentsController.cs` satır 490-505). İki okuma paralel olabilir; istekler arası önbellek yok.
- Yanıt (tarayıcıya giden tek şekil):
  `{ "reasons": { "state": "ok"|"unavailable", "items": [ { "code", "label" } ] }, "currencies": { "state", "items": [ { "code", "label" } ] } }`
  - Yalnız `isActive == true` satırlar; `sortOrder`, sonra `code` (ordinal) sırası; kırpılmış `code` boşsa satır atılır; yinelenen kod
    (büyük/küçük harf duyarsız) bir kez.
  - `currencies`: yalnız `^[A-Z]{3}$` kodlar (sözleşme deseni, `shipment-bundle.openapi.yaml` satır 3694); uymayan satır atılır.
  - `label`: geçerli UI dili için `attributes.label_{dil}`, yoksa `label` (en) — `OutboundDtos.TextFor` kuralı; Claims'e ait yeni küçük
    model dosyasında yazılır (Warehouse modeline bağımlılık kurulmaz). `description`, `attributes`, `versionNumber` tarayıcıya **gitmez**.
- Hatalar: bir set okunamazsa (null yanıt, 2xx dışı, bozuk JSON, `reference_set_not_published`) o set `state: "unavailable"`, `items: []`;
  öteki set etkilenmez; yanıt yine 200. Ham Platform gövdesi tarayıcıya gitmez; günlükte yalnız set kodu + durum kodu + iz (RB-26).
  Yeni hata kodu **yok** (`PublishedCodes` satır 46 değişmez).

### 2.3 Görünüm — `W/Views/SupplyChain/Claims/_CreateEditOffcanvas.cshtml`

- Satır 63-69 bloğu: `<select id="claimReasonCode" class="form-select" aria-describedby="claimReasonCodeHelp">` + ilk seçenek
  `<option value="">@Localizer["ReasonSelect"]</option>`; yardım `<div id="claimReasonCodeHelp" class="form-text">@Localizer["ReasonCodeHelp"]</div>`;
  `bx-purchase-tag` simgesi kalır. Yorum: `@* 3 — reasonCode: WP-0187-BRD-01 (CCC-4) BRD set logistics-claim-reason; the code is sent as the frozen reasonCode string. *@`
- Satır 83-91 bloğu: `<select id="claimCurrency" class="form-select" dir="ltr" aria-describedby="claimCurrencyHelp">` + ilk seçenek
  `CurrencySelect`; yardım `CurrencyHelp` (yeni metin). Yorum: `@* 5 — currency: WP-0187-BRD-01 (CCC-8) BRD set currency-minor-units; the code is sent as the frozen currency string. *@`
- Kimlikler aynı kalır → `Create_form_has_exactly_the_six_contract_inputs_and_no_scope_fields` (`WT/Forms/ClaimFormContractTests.cs`
  satır 108-120) yeşil kalır. HTML `required` / `pattern` / `maxlength` **eklenmez** (`Create_form_adds_no_client_tightening` satır 140-150
  yeşil kalır); zorunluluk varsa (S-2) yalnız betikte.
- `ClaimCreateFormViewModel` (`ClaimViewModels.cs`) **değişmez** (alan adları aynı, doğrulama özniteliği yok — satır 124-136 testi).

### 2.4 Betik — `W/wwwroot/assets/js/SupplyChain/Claims/index.js`

- `openCreate` (satır 573-591): seçenekler sayfa ömründe **bir kez** okunur (`GET ${endpoint}/create-options`); `state: "ok"` olan set
  önbellekte tutulur, `unavailable` olan bir sonraki açılışta yeniden denenir. `form.reset()` sonrası iki liste ilk (boş) seçeneğe döner.
- Seçenek metni: neden → `label`; para birimi → `CODE — label` (`<bdi dir="ltr">` gerekmiyorsa `option` metni; Arapça RTL'de kod LTR
  kalır). Değer = `code` (aynen). Seçenekler `textContent` / `new Option()` ile kurulur; `innerHTML` yok (BRD etiketleri veri).
- Bir set `unavailable` → listenin altında yerel uyarı `ReferenceListUnavailable`, liste `disabled`; S-3 kararına göre kaydet kapalı.
- Kaydet düğmesi (`btnSaveClaim`, satır 643 / 684 çevresindeki durum mantığı): bugünkü koşullara ek olarak S-2 kararına göre neden ve
  para birimi seçili olmalı (öneri). Gövde: `buildCreateBody` (satır 658-668) **değişmez** — `.value` select'te de seçilen kodu verir;
  alan sırası ve "omitted when empty" kuralları aynı.
- İdempotency anahtarı pencere başına bir (`createIntent`, satır 588) — seçim değişince yenilenmez.
- Liste / ayrıntı görünümü (`oc-currency` satır 532, sütun satır 1137) **değişmez**: sunucudan gelen metin aynen gösterilir (eski serbest
  metin kayıtlar bozulmaz).

### 2.5 Yerelleştirme — `W/Resources/Views/SupplyChain/Claims/ClaimsIndex.{en,tr,fr,es,zh,ar,ru}.resx` (7 dil, hepsi aynı değişiklik)

| Anahtar | Değişiklik | en (öneri) | tr (öneri) |
|---|---|---|---|
| `ReasonSelect` | **yeni** | "Select a reason" | "Neden seçin" |
| `ReasonCodeHelp` | **yeni** | "The list is managed in Reference Data." | "Liste Referans Verileri'nde yönetilir." |
| `CurrencySelect` | **yeni** | "Select a currency" | "Para birimi seçin" |
| `CurrencyHelp` | **değişir** | "Currencies come from Reference Data." | "Para birimleri Referans Verileri'nden gelir." |
| `ReferenceListUnavailable` | **yeni** | "The list could not be loaded. Close the panel and open it again." | "Liste yüklenemedi. Paneli kapatıp yeniden açın." |

- Bugünkü değerler (taban): en `CurrencyHelp` = "Three-letter code sent exactly as typed, for example EUR." (`ClaimsIndex.en.resx`
  satır 58), tr = "Yazıldığı gibi gönderilen üç harfli kod, örneğin EUR." (`ClaimsIndex.tr.resx` satır 58); `ReasonCode` etiketi
  (satır 56) ve `CurrencyLabel` (satır 23) değişmez.
- Öteki 5 dil l10n-agent; zh terimi sayfadaki mevcut terimlerle tutarlı (PICK-01 kabul koşulu 2 dersi). `_IndexL10n.cshtml` köprüsüne
  yeni anahtarlar eklenir. `SharedResource` değişmez. `.cshtml` / `.js` içinde sabit görünen metin yok.
- **BRD etiketleri resx'e girmez**: nedenlerin 7 dil etiketi seed'deki `label_*` özniteliklerindedir (veri; kiracı değiştirebilir).

### 2.6 Hasar nedeni seti — önerilen kodlar (S-6; `display_name` = en, `label_tr` …)

| # | `value_code` | en (`display_name`) | tr (`label_tr`) |
|---|---|---|---|
| 1 | `TRANSIT_DAMAGE` | Damaged in transit | Taşıma sırasında hasar |
| 2 | `PACKAGING_DAMAGE` | Packaging damaged | Ambalaj hasarlı |
| 3 | `WET_OR_CONTAMINATED` | Wet or contaminated | Islanma / kirlenme |
| 4 | `TEMPERATURE_EXCURSION` | Temperature excursion (cold chain) | Sıcaklık sapması (soğuk zincir) |
| 5 | `SHORTAGE` | Short delivery (missing quantity) | Eksik teslimat (eksik adet) |
| 6 | `LOST` | Lost shipment | Kayıp gönderi |
| 7 | `WRONG_DELIVERY` | Wrong item or wrong address | Yanlış ürün ya da yanlış adres |
| 8 | `LATE_DELIVERY` | Late delivery | Geç teslimat |
| 9 | `OTHER` | Other | Diğer |

- Kod biçimi `UPPER_SNAKE` — aynı alandaki İadeler kapalı listesiyle aynı biçim (`SupplyChainReturnsController.cs` satır 394
  `ReasonCodes = ["DAMAGED", …, "OTHER"]`). fr/es/zh/ar/ru etiketleri l10n-agent yazar; seed'de 9 × 6 öznitelik eksiksiz olmalı.
- [Ç] `TEMPERATURE_EXCURSION` ilaç / soğuk zincir lojistiği için eklendi; Beste çıkarabilir.

### 2.7 Kapsam dışı

- Servis ve sözleşme (`docs/analysis/contracts/**`): `reasonCode` `{type: string}` (`shipment-bundle.openapi.yaml` satır 3692) ve
  `currency` `^[A-Z]{3}$` (satır 3694) aynen; servis doğrulaması `ClaimModels.cs` satır 32 (`Text` = yalnız JSON string, satır 25;
  para birimi deseni) değişmez. **Servis BRD'yi doğrulamaz** (SupplyChain kaynağında BRD okuyucusu yok — `referencedata|BusinessReference`
  araması 0 dosya); API'den BRD dışı kod gelirse bugünkü gibi kabul edilir (S-8).
- Talep satırları (CCC-13), "Dosya ekle" (CCC-3 sonrası), geçiş penceresindeki `resolutionCode` serbest metni.
- `currency-minor-units`'e çeviri etiketi eklemek (S-5), BRD yönetim ekranı, `CrmReferenceSetReader`, CRM / Treasury / Outbound dosyaları.
- Gateway, `ocelot.json`, `_Layout.cshtml`, `.antigravity/**`; İadeler dosyalarının tamamı.

### 2.8 PICK-01 canlı tur 01 düzeltmeleri (CCC-108; aynı dal, ayrı commit)

Kaynak: `docs/records/audits/2026-12/mod-0187-pick-01/canli-tur-01.md`. Dosyalar §3'te zaten izinli (F4 `index.js`, T6 vitest).

- **B-1 — süzgeç seçicisi süzgeçte seçili şirketi kullanır.** Bugün `shipmentPicker(…, any)` → `any ? legalEntityScope : formScope()`;
  `legalEntityScope` yalnız `applyFilters`'ta güncellendiği için süzgeç şirketi değiştirilip seçici açılınca eski (uygulanmış) şirket
  sorgulanıyor. Yeni: `any` dalında kapsam = `filterLegalEntity`'nin o anki değeri, boşsa `legalEntityScope` (oluşturma dalı değişmez:
  `formScope()`). Süzgeç şirketi değişince seçimi temizleyen `onFilterCompany` aynen kalır. WP-0187-PICK-01 §2.5 metni CT tarafından düzeltildi.
- **G-1 — Esc iki adımlı.** Açık Select2 listesindeyken ilk Esc yalnız listeyi kapatır, panel (ofcanvas) açık kalır ve odak seçicide kalır;
  liste kapalıyken Esc paneli kapatır (bugünkü davranış, odak "Talep Ekle"ye döner — korunur). Hem oluşturma hem süzgeç seçicisi için.
  BRD-01'in yeni iki select'i Select2 değilse etkilenmez; Select2 yapılırsa aynı kural.
- **Testler (vitest, üretim betiğini yükler):** T-B1 süzgeç şirketi değişip "Uygula" basılmadan seçici açılınca istek URL'sinde
  `legalEntityId` = süzgeçte seçili şirket; T-B1b oluşturma seçicisi hâlâ `formLegalEntity`; T-G1 açık listede Esc → panel açık,
  liste kapalı; T-G1b kapalı listede Esc → panel kapanır.
- **Sabotaj (§8'e ek):** S-B1 `any` dalını `legalEntityScope`'a geri çevir → T-B1 kırmızı; S-G1 Esc yakalamasını kaldır → T-G1 kırmızı.
- **Canlı tur 02 (§10'a ek):** B-1 ve G-1 adımları; tur 01'de ölçülemeyen kaydetme reddinde odak, `crm.account.read` olmayan kullanıcı,
  İadeler seçicisi.

## 3. İzinli dosyalar (başka yol yok)

| # | Dosya | Değişiklik |
|---|---|---|
| F1 | `W/Controllers/SupplyChainClaimsController.cs` | §2.2 yeni eylem; dosya başı yorumuna yüzey satırı |
| F2 | `W/Models/SupplyChain/Claims/ClaimReferenceOptions.cs` (yeni) | §2.2 yanıt modeli + `label_{dil}` seçimi + süzme (saf, `HttpClient` görmez) |
| F3 | `W/Views/SupplyChain/Claims/_CreateEditOffcanvas.cshtml` | §2.3 |
| F4 | `W/wwwroot/assets/js/SupplyChain/Claims/index.js` | §2.4 |
| F5 | `W/Views/SupplyChain/Claims/_IndexL10n.cshtml` | köprü anahtarları |
| F6-F12 | `W/Resources/Views/SupplyChain/Claims/ClaimsIndex.{en,tr,fr,es,zh,ar,ru}.resx` | §2.5 |
| F13 | `W/wwwroot/assets/js/SupplyChain/Claims/index.l10n.js` | yalnız köprü deseni gerektiriyorsa |
| P1 | `P/src/Diten.Platform.API/Seed/business-reference-data/supplychain-claims-reference.json` (yeni) | §2.1 (XMC-001) |
| P2 | `P/src/Diten.Platform.API/appsettings.json` | `ConsumableSets`'e bir satır (XMC-001) |
| P3 | `P/src/Diten.Platform.API/appsettings.Development.json` | `RequiredSetCodes`'a bir satır (XMC-001) |
| P4 | `P/src/Diten.Platform.Application/Features/BusinessReferenceData/Services/BusinessReferenceDataConsumableSetsOptions.cs` | `DefaultConsumableSets`'e bir satır + yorum (XMC-001) |
| T1 | `WT/Controllers/SupplyChainClaimsControllerTests.cs` | §5.1 T-1…T-4; rota yüzeyi testi (satır 505-519) altı rotaya |
| T2 | `WT/Forms/ClaimFormContractTests.cs` | §5.1 T-5…T-7 |
| T3 | `WT/JavaScript/ClaimIndexBehaviorTests.cs` | yalnız select'e bağlı iddia gerekiyorsa (satır 81-82 gövde sırası korunur) |
| T4 | `WT/Models/ClaimReferenceOptionsTests.cs` (yeni; klasör mevcut düzene göre) | §5.1 T-8 |
| T5 | `W/tests/claims-reference-lists.test.js` (yeni, vitest) | §5.2 |
| T6 | `W/tests/claims-shipment-picker.test.js` | §2.8 T-B1, T-B1b, T-G1, T-G1b; ayrıca sabit DOM'u (satır 91 `<input id="claimReasonCode" />…`) select'e çevirmek gerekirse |
| T7 | `P/tests/Diten.Platform.Application.Tests/BusinessReferenceData/LogisticsClaimReasonCatalogTests.cs` (yeni) | §5.3 (XMC-001) |

Başka dosya gerekirse **dur**, CT'ye yaz (XMC-001). Platform'un öteki seed dosyaları, `ConsumableReferenceDataController`, CRM kayma
testi ve `CrmReferenceSetReader` değişmez.

## 4. Değişmezler

- **D-1 Sözleşme / gövde:** `createClaim` gövdesi bayt düzeyinde aynı şekil; `reasonCode` ve `currency` seçilen kodun kendisi (kırpma,
  büyük harfe çevirme, etiket gönderme yok).
- **D-2 Kiracı izolasyonu:** BRD okumasında kiracı yalnız doğrulanmış belirteçten (Platform `TenantUserCaller`); `scope_key` ve şirket
  gönderilmez; A kiracısı B'nin neden setini görmez (Platform ucu bunu zaten sağlar — WP-BRD-TENANT-CRM-SETS §37 sabotaj 1).
- **D-3 Yetki:** yeni izin anahtarı yok; `Platform.BusinessReferenceData.Consumer.Read` kiracı rollerine verilmez; `create` yoksa
  seçenek uç 403 ve panel DOM'a çizilmez (UAS-001, mevcut `Uas_gate_precedes_every_protected_surface`).
- **D-4 Fail-closed liste:** liste okunamazsa serbest metne düşülmez (S-3 önerisi); uydurulmuş / kodda gömülü yedek liste yok (D119 ilkesi,
  MOD-0048-FU01 §21.4 satır 2913).
- **D-5 Mevcut BRD tüketicileri etkilenmez:** CRM, Treasury, Outbound, LE sihirbazı testleri değişmeden yeşil (TRM-17 AC-R4).
- **D-6 Üretim verisi:** seed yalnız Development yüklemesiyle girer; üretim veritabanına yazılmaz (CCC-4). `ConsumableSets` satırı
  yalnız okuma izin listesidir.
- **D-7 İadeler / PICK-01:** sevkiyat seçicisi, uygunluk, taşıyıcı kutusu, LE varsayılanı (BBB-3) davranışı aynı.

## 5. Kabul ölçütleri ve testler

| # | Ölçüt | Kanıt |
|---|---|---|
| AC-1 | `create` yoksa 403 `FORBIDDEN`, Gateway'e 0 çağrı; belirteç yok 401; kiracı iddiası yok 403 | T-1 |
| AC-2 | Gateway'e giden iki istek: yol tam `…/consumable-sets/logistics-claim-reason/published-values` ve `…/currency-minor-units/…`; `X-Tenant-Id` JWT'den; `X-Legal-Entity-Id`, `scope_key`, `legalEntityId` yok | T-2 |
| AC-3 | Yanıt şekli yalnız `reasons` / `currencies` × `state` / `items[code,label]`; `isActive=false`, boş kod, yinelenen kod, `^[A-Z]{3}$` dışı para birimi atılır; sıra `sortOrder` | T-3, T-8 |
| AC-4 | Bir set 404 / 503 / bozuk JSON → o set `unavailable`, öteki `ok`, HTTP 200; ham gövde yanıtta yok | T-4 |
| AC-5 | Etiket UI diline göre `label_{dil}`, yoksa `label` | T-8 |
| AC-6 | Form: iki `select`, aynı kimlikler, altı alan; `required` / `pattern` / `maxlength` yok; yardım anahtarları | T-5, mevcut iki form testi |
| AC-7 | 7 dil: yeni / değişen anahtarlar yedi dilde aynı küme, boş değil, adını yankılamıyor; `CurrencyHelp` "as typed" demiyor | T-6, `Seven_resources_have_identical_non_empty_non_echo_keys`, `L10n_bridge_exposes_every_module_key` |
| AC-8 | Rota yüzeyi tam altı: `GET api`, `GET api/create-options`, `GET api/eligible-shipments`, `GET api/shipments/{shipmentId:guid}`, `POST api`, `POST api/{claimId:guid}/transition` | T-7 (mevcut test güncellenir) |
| AC-9 | Betik: seçenekler bir kez okunur; seçilen kod gövdeye aynen; seçimsiz kaydet kapalı (S-2); liste okunamaz → uyarı + kapalı (S-3); `unavailable` set sonraki açılışta yeniden okunur | T5 (a)-(f) |
| AC-10 | Platform seed: set üretim yükleyicisinden tek kiracı seti olarak geçer; 9 değer; her değerde 6 `label_*` dolu; başka katalog aynı seti bildirmez; set `RequiredSetCodes` ve `ConsumableSets`'te; iki liste eşit | T-9…T-12 |
| AC-11 | Mevcut tüketiciler: Platform, CRM (kayma testi dahil), Web testleri yeni kırmızısız | §7 koşuları |

### 5.1 Web.Tests (`WT/`)

- **T-1** `Create_options_needs_create_permission` (Theory: izin yok / yalnız `read`) → 403 `FORBIDDEN`, yakalayıcıda 0 istek; belirteçsiz 401.
- **T-2** `Create_options_reads_the_two_sets_by_tenant_header_only`: iki istek, yollar tam; başlıkta `X-Tenant-Id`; URL'de
  `scope_key` / `legalEntityId` / `tenantId` yok; `X-Legal-Entity-Id` yok.
- **T-3** `Create_options_projects_code_and_label_only`: girdi `isActive:false`, boş kod, yinelenen kod, `"usd"`, `"EURO"`, `attributes`,
  `description` → yanıtta yalnız geçerli satırlar, yalnız `code` / `label`; sıra `sortOrder`.
- **T-4** `One_unreadable_set_does_not_hide_the_other`: neden seti 404 `reference_set_not_published` → `reasons.state=unavailable`,
  `currencies.state=ok`, HTTP 200; 502 boş gövde de aynı; gövde metni yanıtta yok.
- **T-5** (T2) `Create_form_has_reference_selects_for_reason_and_currency`: `select#claimReasonCode`, `select#claimCurrency`,
  `input#claimReasonCode` / `input#claimCurrency` yok, yardım anahtarları `ReasonCodeHelp` / `CurrencyHelp`.
- **T-6** (T2) `Currency_help_no_longer_says_typed`: en `CurrencyHelp` `(?i)as typed` içermez; tr "yazıldığı gibi" içermez.
- **T-7** rota yüzeyi testi altı rotaya güncellenir (adı da: `…_the_shipment_picker_and_the_create_options`).
- **T-8** (T4) `ClaimReferenceOptions` birim testleri: `label_tr` varken tr, yokken `label`; fr kültüründe `label_fr`; para birimi deseni;
  yinelenen kod (büyük/küçük harf) bir kez.

### 5.2 vitest (`W/tests/claims-reference-lists.test.js`, üretim betiğini yükler — kendi kopyası değil, Çekirdek 10)

Emsal `claims-create-opens-on-page-company.test.js` kurulumu. (a) `openCreate` `…/create-options` çağırır, iki listeyi doldurur, ikinci
açılış yeniden çağırmaz; (b) seçilen neden ve para birimi gövdeye kodun kendisi olarak gider (etiket değil); (c) seçimsiz kaydet kapalı,
ikisi seçilince (ve sevkiyat uygunsa) açık (S-2); (d) `reasons.state=unavailable` → uyarı görünür, liste `disabled`, kaydet kapalı;
sonraki açılış yeniden okur (S-3); (e) etiketteki `<img onerror>` metin olarak görünür, DOM'a öğe olarak girmez; (f) `form.reset()`
sonrası iki liste boş seçenekte, LE varsayılanı (BBB-3) korunur.

### 5.3 Platform (`P/tests/…/BusinessReferenceData/LogisticsClaimReasonCatalogTests.cs`, `CrmVisitReferenceCatalogTests` emsali)

- **T-9** `Catalog_parses_through_the_production_loader_as_one_tenant_set_with_9_active_values`.
- **T-10** `Every_value_carries_all_seven_languages` (`label_tr/fr/es/zh/ar/ru` dolu; en = `display_name`).
- **T-11** `The_set_passes_the_production_attribute_contract_a_draft_must_meet_before_publish` (bir `label_ar` silinince red).
- **T-12** `No_other_catalog_declares_the_set` + `The_set_is_required_by_the_development_load_and_consumable`.
- Mevcut `BusinessReferenceDataConsumableSetsTests` (iki liste eşit) ve `CrmReferenceSetDriftGuardTests` değişmeden yeşil.

## 6. Yetkisiz kullanıcı (UAS-001)

- `CanCreate` yoksa panel ve iki liste DOM'a çizilmez (mevcut kapı); seçenek ucu 403 döner, Gateway'e gitmez (T-1).
- Seçenek ucu 403 dönerse (oturum ortasında yetki düştü) pencere `closeCreateAsForbidden` ile kapanır (satır 652-656), ekle düğmeleri kapanır.
- Platform okuması kullanıcının kendi belirteciyle; kiracı rolüne Platform izni verilmez (D-3).

## 7. Ölçüm komutları (filtresiz; en fazla 2 tam koşu: dilim başı + dilim sonu)

- Ayrık kopyada: `dotnet test frontend/Diten.Web.Tests` (tam), `npm test` (`frontend/Diten.Web`, vitest tam). Çıktı dosyaya; boru yok.
- Platform: `dotnet test services/Diten.Platform/tests/Diten.Platform.Application.Tests` tam takım (uzun; makinede tek Platform koşusu, K-8);
  taban kırmızıları (ortam kaynaklı küme) yalnız **fark** olarak raporlanır.
- CRM: `dotnet test services/Diten.CrmService/tests/Diten.CrmService.Application.Tests` (kayma testi `ConsumableSets` değişikliğinden
  etkilenmemeli; dilim sonunda bir koşu).
- Yerelleştirme: 7 `ClaimsIndex` dosyasında yinelenen anahtar taraması; seed JSON'da 9 × 6 `label_*` sayımı.
- `git diff --stat a74f6db9b..<dilim-sonu>` yalnız §3 yollarını göstermeli; `W/Services/CrmReferenceSetReader.cs` görünmemeli (K-6 sha aynı).

## 8. Sabotaj listesi (üretim koduna / verisine tek değişiklik; her biri kırmızı, sonra bayt-eşit geri al; commit edilmez)

| # | Üretim dosyası | Geçici değişiklik | Kırmızı olması gereken |
|---|---|---|---|
| PS-1 | F1 | `create` denetimi silinir | T-1 |
| PS-2 | F1 | `create` yerine `read` denetlenir | T-1 |
| PS-3 | F1 | URL'ye `?scope_key=<tenant>` / `X-Legal-Entity-Id` eklenir | T-2 |
| PS-4 | F2 | `isActive` süzgeci kaldırılır | T-3 |
| PS-5 | F2 | para birimi deseni kaldırılır | T-3, T-8 |
| PS-6 | F2 | `label_{dil}` yerine hep `label` | T-8 |
| PS-7 | F1 | bir set okunamayınca tüm yanıt 503 | T-4 |
| PS-8 | F3 | `input type="text" id="claimCurrency"` geri konur | T-5 |
| PS-9 | F3 | `select#claimReasonCode`'a `required` eklenir | `Create_form_adds_no_client_tightening` |
| PS-10 | F4 | gövdeye kod yerine seçenek metni (etiket) yazılır | vitest (b) |
| PS-11 | F4 | `unavailable` durumunda kaydet açık bırakılır | vitest (d) |
| PS-12 | F4 | seçenek `innerHTML` ile kurulur | vitest (e) |
| PS-13 | P1 | bir değerden `label_ar` silinir | T-10, T-11 |
| PS-14 | P2 | `logistics-claim-reason` `ConsumableSets`'ten çıkarılır | `The_shipped_configuration_and_the_code_default_list_the_same_sets`, T-12 |
| PS-15 | P3 | `RequiredSetCodes`'tan çıkarılır | T-12 |
| PS-16 | `ClaimsIndex.ar.resx` | `ReasonCodeHelp` silinir | `Seven_resources_have_identical_non_empty_non_echo_keys` |

Testin kendi kopyasını bozmak sabotaj sayılmaz. Her sabotajdan sonra dosyanın LF sha256'sı önce = sonra; `git status` temiz.

## 9. Git ve süreç kuralları

- Dal CT tarafından açılır (K-5); `main`'e ve hat dalına doğrudan commit yok. Stage **yalnız açık dosya yoluyla**; `git add -A` /
  `git add .` yasak. Amend / rebase / force yok. Yıkıcı git komutu yok.
- Push ve PR bu WP'nin izni değildir; yalnız Beste'nin açık onayıyla, önce güncel ana dal birleştirilir.
- PR açıklaması zorunlu satırlar: "CCC-4 / CCC-8 — MOD-0187 r2 §22 :195, §24 :295, §26 :306, §32.3 :576, §32.4, §32.6 :628, :630
  aşıldı (S-1 yolu: …); paket metni CCC-13 revizyonunda hizalanır." ve "XMC-001 — MOD-0048-FU01: yalnız seed + izin listesi +
  `RequiredSetCodes` + `DefaultConsumableSets` bir satır + katalog testi; uç / izin / Gateway değişmedi."
- Commit iletisi sonu: boş satır + `Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>`.
- Geliştirici filo başlatmaz; canlı tur CT/Beste (§10).

## 10. Canlı tur adımları (CT / Beste; Gateway 5000 üzerinden, kiracı 97c5)

1. Platform yeniden başlatılır; günlükte `supplychain-claims-reference.json` yükleme satırı ve `set_code=logistics-claim-reason …
   set_found=True` doğrulama satırı görülür (`BusinessReferenceDataCatalogLoadWorker.cs` satır 70-93 günlük biçimi).
2. **Admin olmayan**, `supplychain.claims.create` + `supplychain.shipments.read` sahibi kullanıcıyla `/SupplyChain/Claims` → "Yeni Talep":
   Neden listesinde 9 seçenek (tr etiketleri), Para Birimi listesinde ISO kodları (`TRY — Turkish Lira` biçimi); yazarak arama yok,
   serbest metin kutusu yok.
3. Dil en / ar'a çevrilir: neden etiketleri o dilde; ar'da para birimi kodu LTR.
4. Uygun sevkiyat seçilir, `TRANSIT_DAMAGE` + `EUR` + tutar ile kaydedilir → listede para birimi `EUR`; ağ sekmesinde gövde
   `"reasonCode":"TRANSIT_DAMAGE","currency":"EUR"`.
5. **Ayarlanabilirlik:** Admin `/Platform/ReferenceData`'da `logistics-claim-reason` için yeni sürüm açar, bir değeri pasif yapar ve bir
   değer ekler, yayınlar → Hasar Talepleri sayfası yenilenince liste yeni sürümü gösterir (pasif değer yok). [Ç] Platform tarafında değer
   önbelleği olup olmadığı ölçülmedi; tur bunu ölçer (gecikme varsa süresi yazılır).
6. Neden seti yayından kaldırılmış / okunamaz bir durumda (ya da Platform kapalıyken) panel açılır → uyarı, kaydet kapalı (S-3).
7. `create` izni olmayan kullanıcı: panel ve listeler yok; `GET /SupplyChain/Claims/api/create-options` → 403.
8. PICK-01 seçicisi, uygunluk notu, taşıyıcı kutusu ve LE varsayılanı aynı; İadeler ekranı aynı.

## 11. Açık sorular (Beste) — **hepsi kapandı: CCC-40…CCC-47** (2026-12-07); sıra CCC-108

| # | Soru | Seçenekler | CT önerisi |
|---|---|---|---|
| S-1 | Yetki yolu (MOD-0187 §32.6 sapmaları + MOD-0048-FU01'e yeni set) | (a) karar kaydı + bu iş notu (CCC-1 / BBB-7 emsali), iki paket metni sonraki revizyonda hizalanır; (b) MOD-0048-FU01'e §22 eki + bağımsız inceleme + onay satırı (TRM-17 emsali), MOD-0187 için karar kaydı | **(a)** — değişiklik yalnız veri + yapılandırma, uç / izin yok; CCC-4 setleri merkezin oluşturacağını zaten söylüyor. Kayda "MOD-0048-FU01 sahibi olarak merkez Platform dosyalarına dokunmayı onaylar (XMC-001)" satırı da girer |
| S-2 | Neden boş bırakılabilir mi? (paket :628 "empty allowed") | (a) seçim zorunlu — kaydet seçilmeden açılmaz (yalnız betik; HTML `required` yok); (b) boş seçenek de gönderilebilir (bugünkü gibi `""`) | **(a)** — nedeni olmayan hasar talebi işe yaramaz; servis yine boşu kabul eder (API değişmez) |
| S-3 | Liste yüklenemezse ne olur? | (a) uyarı + kaydet kapalı (fail-closed); (b) serbest metin kutusuna düş | **(a)** — (b) BRD dışı kod girişini geri açar, CCC-4 amacına aykırı |
| S-4 | Hangi BRD para birimi seti? | (a) `currency-minor-units` — 165 ISO kodu, BRD'nin tek resmi para birimi listesi (D105), Platform'da hazır, değişiklik yok; (b) `base-currency` — Tüzel Kişilik sihirbazının 26 kodluk seçme listesi, kiracı izin listesinde değil (Platform'a ek satır gerekir); (c) Hasar Talepleri'ne özel yeni kısa set | **(a)** |
| S-5 | Para birimi listede nasıl görünsün? (`currency-minor-units` adları yalnız İngilizce) | (a) `TRY — Turkish Lira` (ad her dilde İngilizce; çeviri sonra ayrı BRD işinde `label_*` eklenerek); (b) yalnız kod `TRY`; (c) bu işte sete 6 dil etiketi ekle (165 × 6 çeviri, Treasury'yi de etkiler) | **(a)** |
| S-6 | Hasar nedeni listesi ve set adı | §2.6'daki 9 kod, set adı `logistics-claim-reason`, kod biçimi `UPPER_SNAKE`; ekle / çıkar / yeniden adlandır | **9 kod olduğu gibi** (Beste `TEMPERATURE_EXCURSION`'ı ürün gamına göre tutar ya da çıkarır) |
| S-7 | Ne zaman ve hangi dalda başlasın? | (a) PICK-01 dal ucundan yeni dal `feature/sce/mod-0187-brd-01-claims-reason-currency`, PICK-01 koşullu kabulü yeterli; (b) aynı, ama PICK-01 canlı turu yazıldıktan sonra; (c) PICK-01 hatta birleştikten sonra hattan | **(b)** — aynı dosyalara (`index.js`, panel) dokunuyor; seçici canlıda doğrulanmadan üstüne yığmak hatayı ayırmayı zorlaştırır |
| S-8 | Servis BRD dışı kodu reddetsin mi? (bugün API'den her metin kabul) | (a) şimdi değil; CCC-13 paket revizyonuna "servis BRD doğrulaması" maddesi olarak yazılır; (b) bu işe ekle (servis değişir, yeni Platform bağımlılığı, CCC-1 dışı) | **(a)** |

Kod sırasında çıkan yeni soru CT'ye yazılır; geliştirici kendisi karar vermez.

## 12. Ölçüm kaydı (2026-12-07; okunan kaynaklar)

- **BRD nerede:** Platform servisi. Kiracı okuma ucu `GET api/lookups/reference-data/consumable-sets/{setCode}/published-values`
  (`P/src/Diten.Platform.API/Controllers/ConsumableReferenceDataController.cs` satır 25, 43-65), `[LoginOnly]`, kiracı belirteçten, set kendi
  kapsamına göre (kiracı seti çağıranın kiracısında, global set referans kiracıdan; satır 14-23); Gateway `/api/lookups/{everything}` rotası
  (`gateway/Diten.ApiGateway/ocelot.json` satır 1831, 1839) — değişiklik yok. İzin listesi `BusinessReferenceData:ConsumableSets`
  (`appsettings.json` satır 104-168) + kod varsayılanı (`BusinessReferenceDataConsumableSetsOptions.cs` satır 34-120); liste dışı 404
  `reference_set_not_tenant_accessible`. Genel tüketici yolu Platform izni ister (WP-BRD-TENANT-CRM-SETS §Sorun 2).
- **Set / öğe modeli:** öğe `Code`, `Label`, `Description`, `IsActive`, `SortOrder`, `Attributes` (`BusinessReferenceDataStewardshipModels.cs`
  satır 159-171). Çok dilli etiket için ayrı alan yok; kural `attributes.label_{dil}` (seed `crm-visit-reference.json` satır 15-25; Web
  `OutboundDtos.cs` satır 368-374, `Models/CRM/AccountViewModels.cs` satır 379-385).
- **Kapsam:** set başına `scope_type` `tenant` | `global`; şirket (LE) kapsamı yok [Ç: seed ve uçta LE alanı görülmedi].
- **Para birimi setleri:** `currency-minor-units` (global, 165 ISO 4217 kodu, `treasury-reference.json` satır 2-4, 21-29; izin listesinde;
  MOD-0048-FU01 §21 revizyonu satır 2865-2869: tek para birimi listesi, Platform currencies lookup'ı da bu sete daraltılmış —
  `PlatformLookupProvider.cs` satır 20, 433-438) ve `base-currency` (global, 26 kod, `legal-entity-reference.json` satır 53-84; yalnız
  `sets/{setCode}` ucunda, `TenantReferenceDataController.cs` satır 35; izin listesinde **yok**).
- **Mevcut neden setleri:** `visit-outcome-reason` (CRM ziyaret), `claim-country-closure-reason` (CRM iddia, `crm-claims-reference.json`
  satır 30). Lojistik hasar nedeni seti **yok** (seed klasöründe `damage` 0 eşleşme). İadeler'in nedenleri BRD'de değil, kodda kapalı liste
  (`SupplyChainReturnsController.cs` satır 394).
- **Seed yolu:** `Seed/business-reference-data/*.json`, Development'ta açılışta üretim yükleyicisiyle (`BusinessReferenceDataCatalogLoadWorker.cs`
  satır 25-55, 122-133; Development satır 159-197); üretim `appsettings.json`'da `CatalogLoad` yok. TRM-17 aynı yolla teslim edildi
  (`c89a32392`: 5 dosya — seed, iki appsettings, options, test).
- **Web BRD okuyucusu:** `W/Services/CrmReferenceSetReader.cs` (satır 11-34, 69) — CRM ekranları ve Outbound (`OutboundShipmentsController.cs`
  satır 487-494) kullanıyor. Claims'te BRD okuması yok.
- **MOD-0187 bugün:** panel `input#claimReasonCode` (satır 68) ve `input#claimCurrency` (satır 88); gövde `buildCreateBody` (`index.js`
  satır 658-668) "as typed"; Web adaptörü bu alanları doğrulamaz (denetleyicide `reason|currency` 0 eşleşme); servis `reasonCode` için
  yalnız JSON string, `currency` için `\A[A-Z]{3}\z` (`ClaimModels.cs` satır 25, 32); sözleşme `shipment-bundle.openapi.yaml` 3.6.0
  satır 3685-3695. Neden kodu liste / ayrıntıda gösterilmiyor (`_DataTable.cshtml`, `_DetailsQuickView.cshtml` yalnız para birimi).
- **Servis değişikliği gerekmez:** seçilen kod bugünkü alanlara metin olarak gider; servis BRD'yi okumuyor (SupplyChain kaynağında BRD
  araması 0 dosya). CCC-1 "yeni servis ucu yok" korunur: Platform ucu var, yalnız Web adaptör rotası eklenir.
- **Ölçülmeyenler:** `pack_approval.py` (bu iş için kırmızı beklentisi PICK-01 emsalinden gelir, ölçüm değildir); Web / vitest / Platform
  taban sayıları; Platform consumable okumasının pasif (`isActive=false`) değerleri döndürüp döndürmediği [Ç: `CrmVisitReferenceCatalogTests`
  "8 active and 2 legacy" → pasif değer sette durabilir; adaptör yine süzer]; Platform tarafında yayımlı değer önbelleği (canlı tur 5);
  Platform tam takımının bugünkü ortam kaynaklı kırmızı kümesi.
- **Kısmi inceleme:** MOD-0187 paketinin §32 dışı bölümleri, MOD-0048 (FU01 olmayan) paketi ve PSS-012 yalnız aramayla tarandı; Blueprint
  satırı keşif aracının özetinden okundu, xlsx açılmadı.

## 13. Teslim raporu (bu sırayla)

1. K-1 iki paket sha256; taban commit'i; K-5 `merge-base` çıktısı; dal adı; K-2 ve K-3 kayıt yolları.
2. K-6 tablosundaki dosyaların tabandaki LF sha256'sı; dilim sonunda `CrmReferenceSetReader.cs` sha256'sı (değişmemiş olmalı).
3. Commit listesi (SHA + ileti) ve `git diff --stat a74f6db9b..<dilim-sonu>`.
4. Web.Tests, vitest, Platform, CRM sayıları dilim başı / sonu (geçen / kalan / atlanan); kırmızılar adıyla; taban kırmızılarının tabanda ölçümü.
5. Sabotaj tablosu: her PS için kırmızı test adı + geri alma sha kanıtı.
6. Seed: 9 değer × 6 `label_*` sayımı; l10n-agent'ın yazdığı 5 dilin kaynağı.
7. Açık kalan / yeni sorular.

## 14. Kural haritası (AGENTS.md §6.1)

`multi-tenancy` (D-2, AC-2), `security-jwt` + `permission-key-standard` (AC-1; yeni izin anahtarı yok), `localization-standard` (7 dil resx
+ BRD `label_*`), UAS-001 (§6), NET-001 (aynı köken adaptör; tarayıcı Gateway'e gitmez), `git-safety` GIT-002 (§9), XMC-001 (MOD-0048-FU01
Platform dosyaları P1-P4, T7 — S-1 / K-3), `docs-organization` (bu dosyanın yeri: PICK-01 ile aynı `work-packs/` kökü).
