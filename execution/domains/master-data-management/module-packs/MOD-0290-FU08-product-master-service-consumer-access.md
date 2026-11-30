---
id: MOD-0290-FU08
name: Product Master Service Consumer Access
parent: MOD-0290
parent_name: Product / Item / SKU Master
domain: master-data-management
service: Diten.MdmService
shell: none
golden_reference: none
entity_base: EntityBase
status: ready-for-dev
runtime_code_allowed: true
runtime_code_scope: "Yalnız DL-1 (MDM alıcı tarafı, anahtar kapalı doğar). DL-2 yalnız Auth istemcileri pilot ortamda dağıtılıp doğrulandıktan sonra. Onay satırı ve prompt kapısı olmadan dağıtılmaz."
owner: product-data-owner / mdm-domain-team
branch: feature/mdm/mod-0290-fu08-product-master-service-consumer-access
started: 2026-11-30
target: TBD
form_field_count: 0
data_classification: "Kiracı içinde ana veri okuması; kişisel veri yok. Jeton ve gizli değer günlüğe yazılmaz."
audit_class: "Yazma komutu yok (yalnız okuma uçları). Jeton verilişini Auth denetler (K2, kapalı-başarısız); MDM her iç çağrı için yapılandırılmış güvenlik günlüğü satırı yazar."
dependencies:
  - MOD-0290 (ebeveyn; `product-master-bundle` okuma sözleşmesi, ürün tüzel kişi kapsamı)
  - MOD-0290-FU04 (S4 sözleşme okumaları; S4'te ertelenen servisler arası yol bu pakete geçer)
  - MOD-0290-FU06 (kullanıcı yolunun okuma izni `mdm.product-master.read` beyanı — kullanıcı yolu bu pakette değişmez)
  - MOD-0220 (MDM tüzel kişi kaydı; `lookup-validation` ve tüzel kişi bağlamı doğrulaması)
  - MOD-0033-FU02 (Auth servis kimliği jetonu verilişi — Auth kulesi, XMC-001; dış bağımlılık)
---

# MOD-0290-FU08 — Product Master Service Consumer Access

> MDM'nin servisten servise çağrıları kabul etmesi: ürün ana verisi doğrulama okumaları ve tüzel kişi referans doğrulaması, Auth'un verdiği kiracı kapsamlı, tek hedef kitleli servis jetonuyla. Onay satırı ve prompt kapısı olmadan kod yazılmaz.
>
> **Künye notları:** `target` ve onaylayan **TBD** (AK-9). Sahibin 2026-11-30 tarih kaydı ([`mdm-dates-owner-decision-04.md`](../../../../docs/records/decisions/2026-11/mdm-dates-owner-decision-04.md)) bu paketi "Servis kimliği paketi (MOD-0290-FU08, A-3) onaya 2026-12-02 (Auth tarafı ayrı kulede)" diye adlandırır; bu tarih onaya sunuştur, teslim değildir. `owner` ebeveyn paketle aynı rol adıdır; paketi `module-pack-author` yazdı. `branch` kod dalı önerisidir; paket belgesi `chore/ct/mdm-ct-02` dalında tutulur.
>
> **DCP-002 kimlik kapısı — PASS (2026-11-30, HEAD `a7b23e3b7`):**
> `python3 .antigravity/scripts/verify_module_id.py . --check-id MOD-0290-FU08 --name "Product Master Service Consumer Access" --parent MOD-0290`
> → `OK  MOD-0290-FU08: proven against Blueprint/registry.` (çıkış 0). `git log --all -- '*MOD-0290-FU08*'`: 0 commit. Kayıt defteri satırını kule yazar.
>
> **Keşif (2026-11-30, HEAD `c36b6f98c`, origin/main `2cea20b67`):** `--discover "service token MDM reference consumer"` → çıkış 0; bulgu: paket 2, gateway 1, görev 3. Değerlendirme (çıkarım, rapor yalnız dosya adından eşleştirdi):
> - `MDM-030-api-consumer-and-credential-management-developer-portal.md` — yalnız eski dallarda, `draft`, `MOD-0033` kaynaklı dış API tüketicisi / geliştirici portalı; servis içi jeton kabulü değil. **Mükerrer değil.**
> - `MDM-041-reference-data-management.md` — yalnız eski dallarda, `draft`, referans veri yönetimi. **Mükerrer değil.**
> - Gateway `mdm` → 5059: bilgi.
> - Görev R-04, Q481, Q482 (`mvp6-process-pilot-01/CT-QUEUE.tsv`): Platform → MDM eski iç yolunun (`MdmServiceIdentity` gizli çifti) üretim tüketicisi olmadığı ve 403'ün 503'e eşlenmesi; bu paketin işi değil. origin/main'de MDM'de `PlatformServiceIdentity` / iç doğrulama ucu yok (0 eşleşme). **Mükerrer değil.**
> - BL-652 Seçenek 2 kaydı ([`mvp6-bl652-option2-owner-decision-2026-10-21.md`](../../../../docs/records/decisions/2026-10/mvp6-bl652-option2-owner-decision-2026-10-21.md)) ve kapsam belgesi `docs/roadmap/plans/mvp6-bl652-coupling-decision-01/OPTION2-S2S-SCOPE-v0.1.md`: aynı yetenek, **paket ya da kod yok** ("no code, no pack"). Bu paket BL-652 Seçenek 2'nin MDM tarafıdır.
> - MOD-0290-FU04 §3, §14, §15: `/api/internal/v1/product-master/validate` S4'te planlandı, kodlanmadı (`ProductMasterController.cs:15-20` "no service identity reads here (S4 measurement: Auth issues no such token)"). Bu paket o planı devralır.
>
> Otorite sırası: **Blueprint Excel** > Module Pack > [Domain Config](../domain-config.md) > `AGENTS.md` > `.antigravity/rules/`.

## 0. Kararlar

### 0.1 Sahip kararları

| # | Tarih | Karar |
|---|---|---|
| S-1 | 2026-11-30 (kule sohbeti, sözcüğü sözcüğüne "Ayrım önerin olsun") | Kullanıcı ekranındaki ürün seçicileri **kullanıcı jetonuyla** MDM'yi okur (izin rol şablonundan). Kayıt yazılırken servis içi doğrulama (BOM — Manufacturing, Sevkiyat — SupplyChain, GOAL) **servis jetonuyla** yapılır |
| S-2 | 2026-10-21 (BL-652 kaydı) | SupplyChain → MDM için Seçenek 2: Auth'un verdiği kiracı kapsamlı, tek hedef kitleli servis jetonu; mevcut deseni yeniden kullan. Ara durum: anahtarlar kiracının rol ekranından verilir; Seçenek 1 (Admin tabanını genişletme) reddedildi |
| S-3 | 2026-11-30 (tarih kaydı) | Paket 2026-12-02'de onaya; Auth tarafı ayrı kulede |

S-1'in karar kaydı kule tarafından `docs/records/decisions/2026-11/` altına yazılır (Ready-for-dev maddesi).

### 0.2 Bugünkü kod (kod okuması, origin/main `2cea20b67`, derlenmedi, koşulmadı)

| # | Gerçek | Yol:satır |
|---|---|---|
| G-1 | MDM tek JWT şeması: HS256 simetrik anahtar, tek issuer / audience (`JwtSettings`) | `services/Diten.MdmService/src/Diten.MdmService.Api/Program.cs:393-412` |
| G-2 | Hat sırası: kimlik doğrulama → kiracı çözümleme → yetkilendirme | `Program.cs:634-636` |
| G-3 | `[HasPermission]` yalnız `permission` claim'lerine bakar; `actor_type = platform_admin` her izni geçer | `services/Diten.MdmService/src/Diten.MdmService.Infrastructure/Authorization/PermissionAuthorizationHandler.cs:9-20` |
| G-4 | Kiracı: JWT `tenant_id` + `X-Tenant-Id`; çelişki 400 "Tenant mismatch", ikisi de yoksa 400 "Missing Tenant" | `services/Diten.MdmService/src/Diten.MdmService.Infrastructure/Middleware/TenantResolutionMiddleware.cs:29-53` |
| G-5 | `ProductMasterController` sınıf düzeyinde `[Authorize]` + `[HasPermission(mdm.product-master.read)]`; `stockable-items` `:57-68`, `skus/bulk-read` `:70-74`, `validate` `:76-80`; gövde sınırı 64 KB | `services/Diten.MdmService/src/Diten.MdmService.Api/Controllers/ProductMasterController.cs:21-24` |
| G-6 | `lookup-validation` `[HasPermission("mdm.legal-entities.read")]` | `services/Diten.MdmService/src/Diten.MdmService.Api/Controllers/LegalEntitiesController.cs:48-54` |
| G-7 | Ürün tüzel kişi kapsamı: `Enforced` kipte aday tüzel kişiler Platform'dan, **kullanıcının jetonu iletilerek** çözülür; kullanıcı jetonu yoksa 401 `LEGAL_ENTITY_SCOPE_UNAUTHENTICATED` | `.../Infrastructure/Authorization/PlatformTrustedLegalEntityScopeProviderClient.cs:65-68`; `.../Application/Features/ProductLegalEntityScopes/ProductLegalEntityScopeCandidateFacade.cs:45-61, 92-116`; guard `.../ProductItemSkuMaster/Handlers/QueryHandlers/GetGlobalProductsHandler.cs:135-218` |
| G-8 | Aday tüzel kişiler MDM'nin kendi deposunda kiracı + etkin süzgecinden geçer (`GetReferenceableByIdsAsync`) | `ProductLegalEntityScopeCandidateFacade.cs:110-116` |
| G-9 | Kullanıcı yolunda MDM `X-Legal-Entity-Id`'yi okumaz, Platform'a iletmez (testle sabit) | `services/Diten.MdmService/tests/Diten.MdmService.Application.Tests/Authorization/TrustedLegalEntityScopeDelegatedTokenForwardingTests.cs:16-29` |
| G-10 | Aktör kimliği `sub` / NameIdentifier'dan | `.../Infrastructure/Security/ProductIdentityActorContext.cs:20-25` |
| G-11 | Auth servis jetonu: RS256, 300 sn, claim'ler `sub` (istemci kimliği), `actor_type=service`, `service_name`, `tenant_id`, `jti`, `iat` (+ `iss`, `aud`, `nbf`, `exp`) | `services/Diten.AuthService/src/Diten.AuthService.Infrastructure/Services/ServiceIdentityTokenIssuer.cs:14, 47-56` |
| G-12 | Auth bugün yalnız `Diten.MDM` servis adına ve üç hedef kitleye jeton verir | `services/Diten.AuthService/src/Diten.AuthService.Application/Features/ServiceIdentityTokens/ServiceIdentityTokenAudiencePolicy.cs:5-17` |
| G-13 | Bir istemci kimliğinin **tek** `AllowedAudience`'ı var; istenen hedef kitle ona eşit olmalı; kiracı izni (grant) yoksa 403; veriliş denetim kaydı yazılamazsa jeton verilmez (503) | `.../Domain/Entities/ServiceClientIdentity.cs:7`; `.../Handlers/CommandHandlers/IssueServiceIdentityTokenHandler.cs:71-98` |
| G-14 | İstemci kimliği istemci kodundan türetilir (her ortamda aynı, gizli değil) | `.../Domain/Entities/ServiceClientIdentityIds.cs` |
| G-15 | Alıcı deseni (Platform): hedef kitle başına bir şema, tam 10 claim, `exp = nbf + 300`, RS256, yalnız açık anahtar, önceki anahtar süreli | `services/Diten.Platform/src/Diten.Platform.API/Security/TrustedServiceTokenValidationExtensions.cs:33-45, 182-258, 273-312` |
| G-16 | Çağıran deseni (MDM → Auth): jetonu kiracı / hedef kitle başına alır, önbellekler, gizli değeri döndürür | `.../Infrastructure/Audit/AuthTrustedSourceAuditServiceIdentityProvider.cs:18` |
| G-17 | Çağıranlar bugün kullanıcı jetonunu iletir: Platform doğrudan MDM'ye | `services/Diten.Platform/src/Diten.Platform.Infrastructure/Services/Mdm/MdmLegalEntityShortCodeReader.cs:52-58` |
| G-18 | Manufacturing tüzel kişi doğrulaması gateway üzerinden, `Authorization` + `X-Tenant-Id` iletir | `services/Diten.ManufacturingService/src/Diten.ManufacturingService.Infrastructure/LegalEntities/MdmLegalEntityReferenceValidator.cs:12-16, 44-46, 112-120` |
| G-19 | Manufacturing ürün doğrulaması `Permissive` varsayılan; `Http` kipinde gateway üzerinden `validate`, `Authorization`, `X-Tenant-Id`, `X-Legal-Entity-Id` iletir | `.../ManufacturingService.Infrastructure/DependencyInjection.cs:30-48`; `.../ProductMaster/HttpProductReferenceValidator.cs:15`; `.../ManufacturingService.Api/appsettings.json:27-29` |
| G-20 | SupplyChain tüzel kişi doğrulaması kullanıcı jetonunu iletir; 403 → `Unavailable` (503) | `services/Diten.SupplyChainService/src/Diten.SupplyChainService.Infrastructure/Common/MdmLegalEntityScopeValidator.cs:43-45, 58` |
| G-21 | Gateway `/api/product-master/{everything}` → 5059 | `gateway/Diten.ApiGateway/ocelot.json:465-479` |
| G-22 | Gateway testi: hiçbir rota `/api/internal/*` yüzeyini açamaz | `gateway/Diten.ApiGateway.Tests/Mod0290Fu04ProductMasterRouteCoverageTests.cs:63-75` |

### 0.3 Kararlar (kule önerisi, tek öneri)

| # | Karar | Gerekçe (ölçüm) |
|---|---|---|
| K-1 | **Ayrı iç yüzey.** Servis jetonu yalnız `/api/internal/v1/...` altındaki dört uçta kabul edilir; kullanıcı uçları (`/api/product-master/*`, `/api/legal-entities/*`) ve denetleyicileri **değişmez** | Kullanıcı yolu dosya düzeyinde dokunulmaz kalır (S-1); gateway testi iç yüzeyi zaten kapatıyor (G-22); FU04'ün planladığı yol (`/api/internal/v1/product-master/validate`); Platform'un iç uç deseni |
| K-2 | **Tek hedef kitle: `TRUSTED_MDM_REFERENCE_CONSUMER`** (BL-652 önerisi `TRUSTED_LEGAL_ENTITY_REFERENCE_CONSUMER`'ın yerine) | Bir istemcinin tek `AllowedAudience`'ı var (G-13); Manufacturing hem ürün hem tüzel kişi doğrular — iki hedef kitle servis başına iki istemci, iki gizli değer demek. Hedef kitle **alıcıyı** (MDM) adlandırır; uç düzeyi ayrım MDM'deki izin listesindedir (K-4). Ad, Auth'taki `TRUSTED_<…>_CONSUMER` dizisine uyar (G-12, G-15) |
| K-3 | **İstemciler:** `svc-manufacturing` → `Diten.Manufacturing`, `svc-supplychain` → `Diten.SupplyChain`, `svc-goal` → `Diten.GOAL`; her biri `AllowedAudience = TRUSTED_MDM_REFERENCE_CONSUMER` | Kebab istemci kodu (Auth testlerindeki biçim); servis adı `Diten.MDM` dizisine uyar (G-12); `Diten.SupplyChain` BL-652 kapsam belgesindeki ad |
| K-4 | **MDM jetonda neye bakar:** imza (Auth servis jetonu açık anahtarı, RS256), `iss` (Auth servis jetonu issuer'ı), `aud = TRUSTED_MDM_REFERENCE_CONSUMER`, tam 10 claim, `actor_type = service`, `exp = nbf + 300`, `tenant_id` Guid, ve **(`service_name`, `sub`) çifti uç grubunun izin listesinde**. `sub` istemci kodundan türetilen kimliğe sabitlenir (G-14). **İzin claim'ine bakılmaz** | Servis jetonunda izin claim'i yok ve olamaz: Auth tam 10 claim üretir (G-11), alıcı fazla claim'i reddeder (G-15). İzinler kiracı rol şablonundan **kullanıcıya** verilir (FU06, rol şablonu); makinenin yetkisi "hangi servis, hangi kiracı (grant), hangi hedef kitle"dir. `[HasPermission]` yoluna servis jetonu sokulsaydı yetki modeli insan rollerine bağlanırdı ve izin claim'i taşıyan bir servis jetonu her `[HasPermission]` ucunu geçerdi. İzin listesi kodda: incelenebilir, testle sabit |
| K-5 | **Kiracı:** jetonda `tenant_id` zorunlu. İç yollar için hatta bir adım: `UseAuthentication` → **iç yol servis kimliği adımı** → `UseTenantResolution` → `UseAuthorization`. Adım yalnız iç yol öneklerinde servis şemasıyla kimlik doğrular ve `HttpContext.User`'ı o sonuçla (başarısızsa anonimle) değiştirir. Böylece mevcut kiracı ara katmanı jetonun `tenant_id`'sini okur; `X-Tenant-Id` isteğe bağlıdır, gönderilirse eşit olmalıdır (çelişki 400, DCP-004 §7.4). Yetki işleyicisi `tenant_id == TenantContext` eşitliğini ayrıca doğrular | Adım olmadan kiracı ara katmanı anonim kullanıcıyla yalnız başlığı okur, servis şeması yetkilendirmede sonradan geçer: **A kiracısının jetonu B başlığıyla B verisini okur**. Adım bunu kapatır ve mevcut kiracı kuralını değiştirmeden yeniden kullanır (G-2, G-4) |
| K-6 | **Tüzel kişi bağlamı (ürün uçları):** `X-Legal-Entity-Id` zorunlu, tek değer, Guid. MDM kendi tüzel kişi deposunda kiracıya ait ve etkin olduğunu doğrular (`GetReferenceableByIdsAsync`, G-8). Ürün kapsamı, servis ilkesi için Platform'a gitmeden **bu tek tüzel kişiyle** çözülür: `ITrustedLegalEntityScopeProvider` seçicisi servis ilkesinde başlıktaki kimliği döndürür; kullanıcı ilkesinde bugünkü Platform istemcisine gider (değişmez). `lookup-validation` iç ucunda başlık istenmez (tüzel kişi çağrının konusudur) | Servis jetonunda kullanıcı yok; Platform kapsam çözümlemesi kullanıcı jetonu ister (G-7). Kaydın tüzel kişisini çağıran bilir (Manufacturing başlığı zaten iletiyor, G-19); sözleşme "Tenant+LegalEntity scoped (server-resolved)" diyor — sunucu doğrular. Kullanıcının o tüzel kişiye yetkisi **çağıranın** sorumluluğudur (§7 D-5) |
| K-7 | **Kabul eden uçlar ve izin listesi:** aşağıdaki tablo | En az yetki: her servis yalnız ihtiyaç duyduğu grubu alır |
| K-8 | **Doğrudan çağrı adresi:** çağıranlar MDM'yi gateway'siz, servis ağından çağırır: `{MdmService:BaseUrl}/api/internal/v1/...`; geliştirmede `http://localhost:5059` (AGENTS.md §3). Gateway değişmez | Gateway yalnız kullanıcı jetonunu doğrular (HS256, `JwtSettings`); servis jetonu orada geçmez. İç yüzey gateway'e kapalı (G-22) |
| K-9 | **Temsilci kullanıcı yok** (`X-Delegated-Authorization` v1'de yok); kullanıcı kimliği çağıranın kendi denetim kaydında kalır | S-1: kayıt yazılırken doğrulama servis kimliğiyle; MDM yalnız kiracı + etkinlik + kapsam cevaplar. BL-652 açık sorusu 2'yi kapatır (sahip onayı AK-4) |
| K-10 | **Anahtar:** `TrustedReferenceConsumer:Enabled` varsayılan `false`. `false` → şema, adım ve iç denetleyiciler kaydolmaz (iç rota 404). `true` + eksik / geçersiz anahtar yapılandırması → açılış durur (Platform deseni `CreatePublicKey`) | Kod dağıtımı davranışı değiştirmez; geri dönüş yapılandırmadır (§23) |
| K-11 | **Golden Reference: `none`.** Ekran, form, liste ve yeni MediatR komutu / sorgusu yok; iç uçlar mevcut sorguları (`ValidateProductMasterRefsQuery`, `BulkReadProductMasterSkusQuery`, `SearchProductMasterStockableItemsQuery`, `ValidateLegalEntityReferenceQuery`) gönderir. Form alanı 0 → slim / compact sayımı uygulanmaz (`module-pack-standard.md` §3 "Sayim Kurali"); `data_mode` yalnız DataTable modülünde zorunlu | Golden Reference klasör düzeni (`Commands/`, `Queries/`, `Handlers/CommandHandlers|QueryHandlers/`, `Validators/`, `{Module}Models.cs`) yeni MediatR tipi doğmadığı için boş kalırdı; yeni tip gerekirse o düzen birebir uygulanır (§10) |

**K-7 izin listesi** (uç grubu × istemci; ✔ kabul, — 403):

| Uç grubu | Uçlar | `svc-manufacturing` | `svc-supplychain` | `svc-goal` |
|---|---|---|---|---|
| `ProductMasterValidate` | `POST /api/internal/v1/product-master/validate` · `POST /api/internal/v1/product-master/skus/bulk-read` | ✔ (BOM) | ✔ (sevkiyat, iade, talep satırları) | ✔ (taslak kayıt) |
| `ProductMasterSearch` | `GET /api/internal/v1/product-master/stockable-items` | — | — | ✔ (taslak yazarken metinden kaleme; AK-3) |
| `LegalEntityReference` | `GET /api/internal/v1/legal-entities/{id}/lookup-validation` | ✔ (G-18) | ✔ (BL-652, G-20) | — |

## 1. Module Summary

MDM'ye ikinci bir giriş kapısı ekler: başka bir servis, kendi kullanıcısının kaydını yazarken (BOM, sevkiyat, GOAL taslağı) ürün ve tüzel kişi referanslarını MDM'ye **kendi servis kimliğiyle** doğrulatır. Kullanıcının MDM izni olmasa da kayıt yazılabilir (BL-652 sorunu); kiracı, tüzel kişi ve ürün kapsamı yine MDM'de uygulanır. Ekrandaki ürün seçicileri bugünkü gibi kullanıcı jetonuyla gateway üzerinden okur. Kullanıcı: servisler (Manufacturing, SupplyChain, GOAL); insan kullanıcısı yok.

## 2. Ownership and Boundaries

**Kapsamda (MDM):** servis jetonu alıcı şeması, iç yol servis kimliği adımı, uç grubu izin listesi ve yetki işleyicisi, dört iç uç, servis ilkesi için tüzel kişi bağlamı ve kapsam sağlayıcı seçicisi, anahtar ve yapılandırma, güvenlik günlüğü, testler.

**Kapsam dışı:**
- Auth değişiklikleri (hedef kitle, izinli çiftler, istemci beyanları, kiracı izinleri) — Auth kulesi, XMC-001 (§7).
- Çağıranların jeton sağlayıcısı ve çağrı değişikliği (Manufacturing, SupplyChain, GOAL) — kendi kuleleri / paketleri (§7, §22).
- Gateway (`ocelot.json`) — değişiklik yok (§16).
- Platform'un `MdmLegalEntityShortCodeReader` çağrısı (G-17) — kullanıcı jetonuyla kalır; Platform izin listesinde değil.
- Diğer sözleşme okumaları (`products/{id}`, `skus/{id}`, `skus/{id}/product`, `skus/{id}/uom`, `items/{id}`) — çağıran ihtiyacı ölçülmedi; ihtiyaç doğarsa izin listesi + uç eklemesi bu pakette yeni dilim ve yeni onay (§22 F-4).
- Yazma uçları, ekran, manifest, izin anahtarı.

## 3. Owned Objects

| Tür | Ad | |
|---|---|---|
| Kimlik doğrulama şeması | `MdmTrustedReferenceConsumer` (JWT Bearer, RS256, hedef kitle `TRUSTED_MDM_REFERENCE_CONSUMER`) | yeni |
| Ara katman | `TrustedReferenceConsumerAuthenticationMiddleware` (yalnız `/api/internal/v1/product-master`, `/api/internal/v1/legal-entities` önekleri) | yeni |
| Yetki ilkesi | `TrustedReferenceConsumer:ProductMasterValidate` · `:ProductMasterSearch` · `:LegalEntityReference` | yeni |
| Yetki gereksinimi / işleyici | `TrustedReferenceConsumerRequirement` · `TrustedReferenceConsumerAuthorizationHandler` | yeni |
| İzin listesi | `TrustedReferenceConsumerAllowlist` (kod sabiti: istemci kodu, servis adı, türetilmiş `sub`, uç grupları) | yeni |
| Sonuç işleyici | `TrustedReferenceConsumerAuthorizationResultHandler` (iç yollarda 401 / 403 gövdesi) | yeni |
| Tüzel kişi bağlamı | `TrustedConsumerLegalEntityContextFilter` (başlık + depo doğrulaması) · `TrustedConsumerLegalEntityScopeProvider` · `ActorAwareLegalEntityScopeProvider` (seçici) | yeni |
| Uç (API) | `POST /api/internal/v1/product-master/validate` · `POST /api/internal/v1/product-master/skus/bulk-read` · `GET /api/internal/v1/product-master/stockable-items` · `GET /api/internal/v1/legal-entities/{legalEntityId:guid}/lookup-validation` | yeni, mevcut sorgular |
| Denetleyici | `InternalProductMasterController` · `InternalLegalEntitiesController` | yeni |
| Seçenekler | `TrustedReferenceConsumerOptions` (`TrustedReferenceConsumer` bölümü) | yeni |
| Komut / sorgu | — (yeni MediatR tipi yok, K-11) | — |
| İzin anahtarı | — (yeni anahtar yok; manifest değişmez) | — |
| Varlık | — | — |

RCS-001: kayıt kodu yok (yeni kayıt türü yok).

## 4. Entity Fields

Yeni varlık, alan, koleksiyon ya da dizin yok. Kalıcı veri yazılmaz. Okunanlar mevcut koleksiyonlardır (ürün ana verisi, tüzel kişi). `entity_base: EntityBase` servis varsayılanıdır; `GlobalEntity` kullanılmaz.

**Yapılandırma alanları** (`TrustedReferenceConsumer` bölümü; değerler gizli değildir — açık anahtar):

| Alan | Tür | Kural |
|---|---|---|
| `Enabled` | bool | Varsayılan `false` (K-10) |
| `Issuer` | string | Auth servis jetonu issuer'ı (`ServiceIdentityTokenIssuer:Issuer` ile aynı; Platform `TrustedServiceTokenValidation:Issuer` ile aynı değer); ≤ 256, boşluksuz |
| `CurrentKeyId` / `CurrentPublicKeyPem` | string | RSA ≥ 2048 açık anahtar; `PRIVATE KEY` içerirse açılış durur |
| `PreviousKeyId` / `PreviousPublicKeyPem` / `PreviousValidUntilUtc` | string / string / DateTimeOffset (UTC) | Üçü birlikte ya da hiçbiri; anahtar döndürme penceresi |

## 5. Repo Scope

Yeni:
- `services/Diten.MdmService/src/Diten.MdmService.Infrastructure/Authorization/TrustedReferenceConsumerAuthentication.cs` (yeni) — şema kaydı, doğrulama parametreleri, tam claim denetimi (Platform G-15 deseni)
- `services/Diten.MdmService/src/Diten.MdmService.Infrastructure/Authorization/TrustedReferenceConsumerOptions.cs` (yeni)
- `services/Diten.MdmService/src/Diten.MdmService.Infrastructure/Authorization/TrustedReferenceConsumerAllowlist.cs` (yeni)
- `services/Diten.MdmService/src/Diten.MdmService.Infrastructure/Authorization/TrustedReferenceConsumerRequirement.cs` (yeni)
- `services/Diten.MdmService/src/Diten.MdmService.Infrastructure/Authorization/TrustedReferenceConsumerAuthorizationHandler.cs` (yeni)
- `services/Diten.MdmService/src/Diten.MdmService.Infrastructure/Authorization/TrustedReferenceConsumerAuthorizationResultHandler.cs` (yeni)
- `services/Diten.MdmService/src/Diten.MdmService.Infrastructure/Authorization/TrustedConsumerLegalEntityScopeProvider.cs` (yeni)
- `services/Diten.MdmService/src/Diten.MdmService.Infrastructure/Authorization/ActorAwareLegalEntityScopeProvider.cs` (yeni)
- `services/Diten.MdmService/src/Diten.MdmService.Infrastructure/Middleware/TrustedReferenceConsumerAuthenticationMiddleware.cs` (yeni)
- `services/Diten.MdmService/src/Diten.MdmService.Api/Controllers/Internal/InternalProductMasterController.cs` (yeni)
- `services/Diten.MdmService/src/Diten.MdmService.Api/Controllers/Internal/InternalLegalEntitiesController.cs` (yeni)
- `services/Diten.MdmService/src/Diten.MdmService.Api/Controllers/Internal/TrustedConsumerLegalEntityContextFilter.cs` (yeni)
- `services/Diten.MdmService/tests/Diten.MdmService.Api.Tests/TrustedReferenceConsumerHttpTests.cs` (yeni)
- `services/Diten.MdmService/tests/Diten.MdmService.Application.Tests/Authorization/TrustedReferenceConsumerTokenContractTests.cs` (yeni)
- `services/Diten.MdmService/tests/Diten.MdmService.Application.Tests/Authorization/TrustedReferenceConsumerAllowlistTests.cs` (yeni)
- `services/Diten.MdmService/tests/Diten.MdmService.Application.Tests/Authorization/TrustedReferenceConsumerAuthorizationHandlerTests.cs` (yeni)

Değişen:
- `services/Diten.MdmService/src/Diten.MdmService.Api/Program.cs` — şema kaydı JWT bloğunun içinde (`:393-417`), hat adımı `UseAuthentication` ile `UseTenantResolution` arasında (`:634-636`), anahtar kapalıyken iç denetleyicilerin uygulama modelinden çıkarılması
- `services/Diten.MdmService/src/Diten.MdmService.Infrastructure/DependencyInjection.cs` — kapsam sağlayıcı seçicisi, yetki işleyicisi, sonuç işleyicisi
- `services/Diten.MdmService/src/Diten.MdmService.Api/appsettings.json` — `TrustedReferenceConsumer: { Enabled: false }` (anahtar yok)
- `tests/architecture/TenantArchitecture.ArchitectureTests/TenantContradictionSiteGuardTests.cs` — **yalnız** bu koruma yeni ara katmanı kiracı çözümleme sitesi sayarsa (DL-1'de ölçülür); sayarsa site "kuralı uygular" listesine gerekçesiyle eklenir

Dayanılan (değişmez; değişirse iş durur ve kule karar verir):
- `services/Diten.MdmService/src/Diten.MdmService.Api/Controllers/ProductMasterController.cs`
- `services/Diten.MdmService/src/Diten.MdmService.Api/Controllers/LegalEntitiesController.cs`
- `services/Diten.MdmService/src/Diten.MdmService.Infrastructure/Middleware/TenantResolutionMiddleware.cs`
- `services/Diten.MdmService/src/Diten.MdmService.Infrastructure/Authorization/PermissionAuthorizationHandler.cs`
- `services/Diten.MdmService/src/Diten.MdmService.Infrastructure/Authorization/PlatformTrustedLegalEntityScopeProviderClient.cs`
- `services/Diten.MdmService/src/Diten.MdmService.Application/Features/ProductLegalEntityScopes/ProductLegalEntityScopeCandidateFacade.cs`
- `services/Diten.MdmService/src/Diten.MdmService.Application/Features/ProductMaster/**`
- `services/Diten.MdmService/tests/Diten.MdmService.Application.Tests/Authorization/TrustedLegalEntityScopeDelegatedTokenForwardingTests.cs`
- `services/Diten.MdmService/tests/Diten.MdmService.Application.Tests/Authorization/LegalEntitiesControllerPermissionTests.cs`
- `services/Diten.MdmService/tests/Diten.MdmService.Api.Tests/ProductMasterS4HttpTests.cs`
- `services/Diten.Platform/src/Diten.Platform.API/Security/TrustedServiceTokenValidationExtensions.cs` (desen)
- `services/Diten.AuthService/src/Diten.AuthService.Infrastructure/Services/ServiceIdentityTokenIssuer.cs` (claim biçimi)
- `services/Diten.AuthService/src/Diten.AuthService.Domain/Entities/ServiceClientIdentityIds.cs` (`sub` türetmesi)
- `tests/architecture/TenantArchitecture.ArchitectureTests/JwtClockSkewGuardTests.cs`
- `gateway/Diten.ApiGateway.Tests/Mod0290Fu04ProductMasterRouteCoverageTests.cs`

## 6. Protected Paths

`.antigravity/**` · `services/Diten.AuthService/**` · `services/Diten.Platform/**` · `services/Diten.ManufacturingService/**` · `services/Diten.SupplyChainService/**` · GOAL (bu depoda değil) · `gateway/**` (`ocelot.json` yalnız integration-agent) · `scripts/dev/setup-service-trust.*` · `execution/registries/**` · `docs/analysis/contracts/product-master-bundle.openapi.yaml` (AK-5 kararına kadar) · MDM kullanıcı denetleyicileri `ProductMasterController.cs`, `LegalEntitiesController.cs` ve `TenantResolutionMiddleware.cs`. Birine dokunmak gerekirse XMC-001: iş durur, sorulur.

## 7. Dependencies

| # | Bağımlılık | Sahip | Beklenen | Durum |
|---|---|---|---|---|
| D-1 | **Auth hedef kitle ve izinli çiftler** | Auth kulesi (XMC-001) | `ServiceIdentityTokenAudiencePolicy`'ye `TRUSTED_MDM_REFERENCE_CONSUMER`; izinli çiftler (`Diten.Manufacturing`, `Diten.SupplyChain`, `Diten.GOAL`) × bu hedef kitle; bugünkü `Diten.MDM` çiftleri değişmez (G-12) | **yok** — DL-2 önkoşulu; DL-1'i durdurmaz |
| D-2 | **Auth istemci beyanları** | Auth kulesi + ortam sahibi | `ServiceClientRegistry:Clients[]`'a üç istemci (K-3), kimlik bilgisi özeti Auth'ta, ham gizli değer yalnız çağıranda | **yok** — DL-2 önkoşulu |
| D-3 | **Kiracı izinleri (grant)** | Auth kulesi | Her istemci × kiracı × hedef kitle için etkin izin; bugün beyan listesindeki sabit kiracılar (G-13). Bütün kiracılara nasıl verileceği açık (AK-2) | **açık karar** — pilot kiracı için elle yeter |
| D-4 | **Auth servis jetonu açık anahtarı ve issuer'ı** MDM yapılandırmasında | Ortam sahibi | Platform'daki `TrustedServiceTokenValidation` ile aynı açık anahtar / issuer, MDM `TrustedReferenceConsumer` bölümünde; geliştirmede kurulum betiğinin genişletilmesi (`scripts/dev/setup-service-trust.sh` — CT altyapısı, §22 F-5) | DL-2 önkoşulu |
| D-5 | **Çağıran değişiklikleri** | Manufacturing, SupplyChain kuleleri; GOAL sahibi | Jeton sağlayıcı (G-16 deseni: kiracı başına al, önbellekle, 30 sn erken yenile); iç yolu doğrudan çağır (K-8); `X-Tenant-Id`, ürün uçlarında `X-Legal-Entity-Id`, `X-Correlation-Id` gönder; **kullanıcının `Authorization`'ını iç yola iletme**; MDM 401 / 403 / 5xx → kendi 503'ü, sıfır yazım (Q482 sınıflaması); kullanıcının o tüzel kişiye yetkisini **kendisi** denetler; kip anahtarı (`UserToken` / `ServiceToken`) ile geri dönüş | Her kulenin kendi paketi / BL-652 Seçenek 2 işi |
| D-6 | Ağ | Ortam sahibi | Manufacturing ve SupplyChain sunucularından MDM 5059'a erişim; GOAL'in ağ konumu bilinmiyor (AK-3) | DL-2'de ölçülür |
| D-7 | FU06 (kullanıcı yolu izni) | MDM | Ekran seçicileri `mdm.product-master.read` ile; bu paket değiştirmez | var / ayrı paket |
| D-8 | Denetim altyapısı | MDM | Yazma komutu olmadığı için gerekmez (§15); `tests/architecture/audit-ledger/Diten.MdmService.md` izleri etkilenmez | — |

## 8. Runtime Constraints

MDM 5059, Gateway 5000, Web 5001 (AGENTS.md §3). İç yüzey **yalnız servis ağından** çağrılır; gateway'de rotası yoktur ve olmaz (G-22). Her iç çağrı kiracı kapsamlıdır: kiracı jetonun `tenant_id`'sinden (K-5); başka kiracının kaydı 404 ya da sözleşmenin `notFound` listesi — varlık sızdırılmaz. Ürün uçlarında tüzel kişi bağlamı başlıktan ve MDM deposundan (K-6); ürün kapsamı `Preparation` kipte bugünkü gibi bütün kiracı ürünleri, `Enforced` kipte yalnız o tüzel kişinin kapsamı. Sözleşme sınırları aynen geçerli: gövde ≤ 64 KB (413), toplu okuma ≤ 200 kimlik, sayfa boyu sözleşmedeki gibi. Jeton ömrü 300 sn, saat kayması `JwtValidationDefaults.ClockSkew` (sabit değer yazılmaz, `JwtClockSkewGuardTests`). Silme yok, yazım yok. Anahtar kapalıyken (`Enabled=false`) iç rota yoktur (404) ve MDM'nin bugünkü davranışı birebir aynıdır.

## 9. Layout & Shell Contract

`shell: none` — ekran yok, Razor görünümü yok; `Layout` satırı yazılmaz. Arka uç modülü (`module-pack-standard.md` §2 "`shell` × Layout Turetme": `none` → backend-only). Kabul: AC-14 (pakette `.cshtml` dosyası yok).

## 10. Backend File Convention

Golden Reference (`GoldenReferenceSlim` / `GoldenReferenceCompact`) klasör düzeni bu pakette **boş kalır**: yeni Command, Query, Handler, Validator ya da `{Module}Models.cs` yok (K-11). İç denetleyiciler mevcut sorguları gönderir ve cevabı kullanıcı denetleyicisiyle **aynı biçimde** döner (ürün uçlarında sözleşmenin çıplak JSON'u ve `Error` biçimi; tüzel kişi ucunda MDM `Response<T>` zarfı, `CustomBaseController.CreateActionResultInstance`). Gövde okuma ve 413 davranışı `ProductMasterController.cs:82-111`'deki ile aynıdır; kod tekrarı yerine paylaşılan yardımcıya taşınması **yalnız** `ProductMasterController.cs`'e dokunmadan mümkünse yapılır, değilse iç denetleyicide aynı kuralla yazılır ve testle iki yolun aynı cevabı verdiği ölçülür (AC-12).

```text
services/Diten.MdmService/src/
├── Diten.MdmService.Api/Controllers/Internal/
│   ├── InternalProductMasterController.cs      [Route("api/internal/v1/product-master")]
│   ├── InternalLegalEntitiesController.cs      [Route("api/internal/v1/legal-entities")]
│   └── TrustedConsumerLegalEntityContextFilter.cs
└── Diten.MdmService.Infrastructure/
    ├── Authorization/TrustedReferenceConsumer*.cs · TrustedConsumerLegalEntityScopeProvider.cs · ActorAwareLegalEntityScopeProvider.cs
    └── Middleware/TrustedReferenceConsumerAuthenticationMiddleware.cs
```

Yeni bir MediatR tipi gerekirse (beklenmez) Golden Reference slim düzeni birebir uygulanır: `Features/ProductMaster/{Queries|Handlers/QueryHandlers}/`, adlarda `Command` / `Query` eki işleyici ve doğrulayıcıda yok.

## 11. Frontend File Contract

Yok. Ekran, görünüm, JS, resx yok; kullanıcı yolu değişmez (S-1). `verify_datatable_page.py` uygulanmaz (liste ekranı yok).

## 12. Validation Rules

Doğrulanan "alanlar" istek başlıkları ve jeton claim'leridir.

| Alan | Zorunlu | Kural | Hata |
|---|---|---|---|
| `Authorization` | Evet | `Bearer <jeton>`, tek değer, boşluksuz; RS256; `kid` yapılandırılmış güncel ya da süresi geçmemiş önceki anahtar | 401 `SERVICE_TOKEN_INVALID` |
| `iss` | Evet | `TrustedReferenceConsumer:Issuer` ile tam eşit | 401 `SERVICE_TOKEN_INVALID` |
| `aud` | Evet | Tek değer, tam `TRUSTED_MDM_REFERENCE_CONSUMER` | 401 `SERVICE_TOKEN_INVALID` |
| Claim kümesi | Evet | Tam 10 tür: `iss, aud, sub, actor_type, service_name, tenant_id, jti, iat, nbf, exp`; fazlası ya da eksiği yok, her biri tek | 401 `SERVICE_TOKEN_INVALID` |
| Zaman | Evet | `iat == nbf`, `exp == nbf + 300`, süresi geçmemiş | 401 `SERVICE_TOKEN_INVALID` |
| `actor_type` | Evet | Tam `service` (yani `platform_admin` geçişi bu yolda olamaz, G-3) | 401 `SERVICE_TOKEN_INVALID` |
| `sub` / `service_name` | Evet | `sub` Guid (D); (`service_name`, `sub`) izin listesinde ve uç grubu o istemciye açık; `sub` istemci kodundan türetilen kimlikle aynı | 403 `SERVICE_CONSUMER_NOT_ALLOWED` |
| `tenant_id` | Evet | Guid (D), boş değil | 401 `SERVICE_TOKEN_INVALID` |
| `X-Tenant-Id` | Hayır | Varsa jetonun `tenant_id`'sine eşit | 400 "Tenant mismatch" (mevcut ara katman, DCP-004 §7.4) |
| `X-Legal-Entity-Id` (yalnız ürün uçları) | Evet | Tek değer, Guid (D), boş değil | 400 `LEGAL_ENTITY_CONTEXT_REQUIRED` |
| `X-Legal-Entity-Id` (yalnız ürün uçları) | Evet | Kiracıda var ve etkin (`GetReferenceableByIdsAsync`) | 404 `LEGAL_ENTITY_CONTEXT_NOT_REFERENCEABLE` (başka kiracınınki de aynı cevap) |
| Gövde, sorgu dizgesi | — | Sözleşmenin bugünkü kuralları, değişmeden | Sözleşme kodları (400, 413, 404, 503) |

401 / 403 gövdesi yalnız iç yollarda: `{ "code": "...", "correlationId": "..." }`, `application/problem+json`; 401'de `WWW-Authenticate: Bearer error="invalid_token"`. Kodlar makine içindir; kullanıcıya görünen metin çağıranın kendi yerelleştirilmiş iletisidir (kullanıcı metni MDM'de yazılmaz). Ret nedeni (hangi denetim) yalnız günlükte, değer olmadan.

## 13. Failure Path to Verify

| Durum | Beklenen |
|---|---|
| Kullanıcı jetonu (geçerli, `mdm.product-master.read` var) iç uçta | 401 `SERVICE_TOKEN_INVALID`; sorgu çalışmaz |
| Servis jetonu kullanıcı ucunda (`/api/product-master/validate`, `/api/legal-entities/{id}/lookup-validation`) | 401 (bugünkü varsayılan şema reddeder); cevap bugünküyle aynı |
| Başka hedef kitle (`TRUSTED_REFERENCE_DATA_CONSUMER`, `TRUSTED_WORKFLOW_CONSUMER`) | 401 |
| Yanlış issuer · yanlış anahtar · HS256 · süresi geçmiş · `exp ≠ nbf + 300` · fazla claim (ör. `permission`) · iki `tenant_id` | 401 |
| İzin listesinde olmayan servis (`Diten.MDM`) ya da doğru servis adı + yanlış `sub` | 403 `SERVICE_CONSUMER_NOT_ALLOWED` |
| İzinli servis, kapalı uç grubu (`svc-goal` → `lookup-validation`; `svc-manufacturing` → `stockable-items`) | 403 `SERVICE_CONSUMER_NOT_ALLOWED` |
| Jeton A kiracısı, `X-Tenant-Id` B | 400 "Tenant mismatch"; B verisi okunmaz |
| Jeton A kiracısı, B kiracısının tüzel kişisi `X-Legal-Entity-Id`'de | 404 `LEGAL_ENTITY_CONTEXT_NOT_REFERENCEABLE` (var olmayanla aynı) |
| Jeton A kiracısı, `lookup-validation` B kiracısının tüzel kişisi | 404 (bugünkü cevap biçimi) |
| `validate` / `bulk-read` gövdesinde B kiracısının ya da kapsam dışı SKU'su | Sözleşmenin `notFound` listesi; varlık sızmaz |
| `X-Legal-Entity-Id` yok / bozuk / iki değer | 400 `LEGAL_ENTITY_CONTEXT_REQUIRED` |
| Pasif tüzel kişi başlıkta | 404 `LEGAL_ENTITY_CONTEXT_NOT_REFERENCEABLE` |
| `Enforced` kiracı, ürün başka tüzel kişinin kapsamında | `notFound` / 404 (kullanıcı yoluyla aynı kural); Platform çağrılmaz |
| Geçersiz jeton ya da kullanıcı jetonu **ve** `X-Tenant-Id` yok | 400 "Missing Tenant" (kiracı ara katmanı yetkilendirmeden önce çalışır — bugünkü sıra, G-2); jetonla ilgili AC'ler başlıkla ölçülür |
| `Enabled=false` | İç rota 404; kullanıcı yolu aynı |
| `Enabled=true`, açık anahtar eksik / özel anahtar / < 2048 bit | Açılış durur (adlı hata, değer yazılmaz) |
| Mongo erişilemez / kapsam kaydı okunamaz | Sözleşmenin bugünkü 503 kodları |
| Kullanıcı yolunda `X-Legal-Entity-Id` başlığı | Bugünkü gibi yok sayılır, Platform'a iletilmez (G-9) |
| Eşzamanlılık | Uygulanmaz: yazım yok; jeton önbelleği çağıranda |

## 14. Authorization Convention

```text
Policy:     [Authorize(Policy = "TrustedReferenceConsumer:{Grup}")]   // yalnız iç denetleyicilerde
            İlke şemaları: yalnız "MdmTrustedReferenceConsumer" (kullanıcı şeması ilkeye girmez)
Permission: YOK — izin anahtarı üretilmez, [HasPermission] iç uçlarda kullanılmaz (K-4)
Grup:       ProductMasterValidate | ProductMasterSearch | LegalEntityReference (K-7)
Actor type: service (claim actor_type=service); kimlik = (service_name, sub)
Scope:      Tenant (tenant_id, zorunlu) + ürün uçlarında tek tüzel kişi (X-Legal-Entity-Id, MDM doğrular)
Kullanıcı:  /api/product-master/* ve /api/legal-entities/* değişmez: [Authorize] + [HasPermission(...)], tenant_user
```

- **Neden izin claim'i değil (K-4):** servis jetonu izin taşımaz (G-11, G-15); izinler kiracı rolleri üzerinden insanlara verilir. Makine yetkisi Auth'ta (istemci + kiracı izni + hedef kitle) ve MDM'de (uç grubu izin listesi) iki ayrı yerde, ikisi de kodda / yapılandırmada incelenebilir.
- **`platform_admin` geçişi** (G-3) servis yolunda yoktur: `actor_type` tam `service` olmalıdır ve iç uçlarda `PermissionAuthorizationHandler` çalışmaz.
- Manifest, katalog ve Auth izin eşitlemesi değişmez (`ApiPermissions` dahil).
- PKS-001: yeni izin anahtarı yok; denetlenecek anahtar yok.

## 15. Audited Events

Paketin yazma komutu **yok**: dört iç uç yalnız okur ve mevcut sorguları gönderir. AUD-001 tablosu satırsızdır; istisna sınıfı kullanılmaz çünkü istisna gerektiren bir yazma komutu yoktur.

| Komut | Olay | Nesne | Yol | Önce / sonra | İstisna |
|---|---|---|---|---|---|
| — (yazma komutu yok) | — | — | — | — | — |

Güvenlik izi (denetim kaydı değil):
- **Jeton verilişi** Auth'ta denetlenir, kayıt yazılamazsa jeton verilmez (K2; G-13, `IssueServiceIdentityTokenHandler.cs:93-98`).
- **MDM** her iç çağrıda bir yapılandırılmış günlük satırı yazar: olay `mdm.trusted-consumer.request`, alanlar `serviceName`, `sub`, `tenantId`, uç grubu, `legalEntityId` (varsa), durum kodu, ret nedeni sınıfı, `correlationId`. Jeton, gövde, gizli değer yazılmaz.
- **Kaydın denetimi** çağıranda kalır: BOM / sevkiyat / GOAL taslağını yazan kullanıcı, çağıranın kendi denetim kaydında aktördür; MDM doğrulaması o kaydın girdisidir (K-9).

## 16. Gateway / API Routing Decision

Karar: Gateway değişikliği **gereksiz**.

- Kullanıcı yolu: Web (5001) → Gateway (5000) → `/api/product-master/{everything}` (G-21) ve `/api/legal-entities/*` → MDM 5059; değişmez.
- Servis yolu: çağıran → MDM 5059 doğrudan, `/api/internal/v1/...` (K-8). Gateway servis jetonunu doğrulamaz; iç yüzey gateway'e kapalıdır ve `No_route_opens_the_internal_surface` testi (`/api/internal/anything` dahil) bunu sabitler (G-22).
- `gateway/Diten.ApiGateway/**/ocelot.json` korumalı; integration-agent görevi yok. DL-1 kabulünde gateway testi yeşil kalır (AC-13).

## 17. Acceptance Criteria

- [ ] AC-1 (zorunlu) — DL-1: izin listesindeki istemcinin geçerli servis jetonuyla `POST /api/internal/v1/product-master/validate` ve `.../skus/bulk-read` 200; cevap, aynı gövde ve aynı tüzel kişi kapsamıyla kullanıcı ucunun cevabıyla bayt düzeyinde aynı (yalnız `correlationId` hariç).
- [ ] AC-2 (zorunlu) — DL-1: `svc-goal` jetonuyla `GET /api/internal/v1/product-master/stockable-items` 200; `svc-manufacturing` ve `svc-supplychain` ile 403 `SERVICE_CONSUMER_NOT_ALLOWED`.
- [ ] AC-3 (zorunlu) — DL-1: `GET /api/internal/v1/legal-entities/{id}/lookup-validation` `svc-manufacturing` ve `svc-supplychain` ile kiracının etkin tüzel kişisi için 200, bilinmeyen / pasif / başka kiracınınki için 404; `svc-goal` ile 403.
- [ ] AC-4 (zorunlu) — DL-1: §13'teki her jeton kusuru (yanlış hedef kitle, issuer, anahtar, algoritma, süre, `exp ≠ nbf + 300`, fazla / eksik / çift claim, `actor_type ≠ service`) 401 `SERVICE_TOKEN_INVALID`; sorgu çalışmaz.
- [ ] AC-5 (zorunlu) — DL-1: izin listesinde olmayan servis adı ve doğru servis adı + yanlış `sub` 403 `SERVICE_CONSUMER_NOT_ALLOWED`.
- [ ] AC-6 (zorunlu) — DL-1: A kiracısı jetonu + `X-Tenant-Id` B → 400 "Tenant mismatch"; B'nin hiçbir verisi cevaba girmez; başlıksız istek jetonun kiracısını kullanır.
- [ ] AC-7 (zorunlu) — DL-1: başka kiracının tüzel kişisi `X-Legal-Entity-Id`'de ve var olmayan tüzel kişi aynı 404 `LEGAL_ENTITY_CONTEXT_NOT_REFERENCEABLE` cevabını alır; başlık yok / bozuk / çift 400 `LEGAL_ENTITY_CONTEXT_REQUIRED`.
- [ ] AC-8 (zorunlu) — DL-1: `Enforced` kiracıda servis jetonuyla ürün okuması yalnız başlıktaki tüzel kişinin kapsamındaki ürünleri döner, diğerleri `notFound`; bu sırada Platform kapsam istemcisi **hiç çağrılmaz** (test çifti çağrı sayısı 0).
- [ ] AC-9 (zorunlu) — DL-1: kullanıcı jetonu (izinli) dört iç uçta 401; servis jetonu `/api/product-master/*` ve `/api/legal-entities/*` uçlarında 401.
- [ ] AC-10 (zorunlu) — DL-1: kullanıcı yolu değişmez — `git diff` `ProductMasterController.cs`, `LegalEntitiesController.cs`, `TenantResolutionMiddleware.cs`, `PermissionAuthorizationHandler.cs`, `PlatformTrustedLegalEntityScopeProviderClient.cs` için boş; `ProductMasterS4HttpTests`, `LegalEntitiesControllerPermissionTests`, `TrustedLegalEntityScopeDelegatedTokenForwardingTests` değişmeden yeşil; kullanıcı yolunda `X-Legal-Entity-Id` hâlâ yok sayılır.
- [ ] AC-11 (zorunlu) — DL-1: `Enabled=false` iken dört iç rota 404 ve hiçbir yeni şema kayıtlı değil; `Enabled=true` + eksik / özel / < 2048 bit anahtar açılışı adlı hatayla durdurur (değer yazılmaz).
- [ ] AC-12 (zorunlu) — DL-1: iç ürün uçlarında 64 KB üstü gövde 413 `RequestTooLarge`, bozuk gövde sözleşmenin 400'ü — kullanıcı ucuyla aynı kod.
- [ ] AC-13 (zorunlu) — DL-1: `JwtClockSkewGuardTests`, `TenantContradictionSiteGuardTests`, `Mod0290Fu04ProductMasterRouteCoverageTests` yeşil; MDM test takımı yeşil.
- [ ] AC-14 (zorunlu) — DL-1: pakette `.cshtml`, JS, resx, manifest ya da izin anahtarı değişikliği yok; yeni MediatR tipi yok.
- [ ] AC-15 (zorunlu) — DL-1: her iç çağrı tam bir `mdm.trusted-consumer.request` günlük satırı üretir; satırda jeton, gövde ya da gizli değer yok (günlük yakalama testi jeton dizgesini ve gövde işaretini 0 kez bulur).
- [ ] AC-16 (zorunlu) — DL-1: §18 sabotajlarının her biri adlı testte kırmızı, geri alınca yeşil; `git status --porcelain` boş.
- [ ] AC-17 (zorunlu) — DL-2: pilot ortamda Auth'un **gerçek** verdiği jetonla (elle üretilmiş değil) `svc-manufacturing` ve `svc-supplychain` için AC-1 ve AC-3 yeşil; jetonun `sub`'ı izin listesindeki sabit kimlikle aynı.
- [ ] AC-18 (zorunlu) — DL-2: pilot kiracıda `mdm.product-master.read` ve `mdm.legal-entities.read` **olmayan** gerçek kullanıcı, çağıranın kaydını (BOM ya da sevkiyat) yazabilir — kaydı yazan çağıran kulesinin ölçümü, MDM tarafı bu pakette yalnız iç uç günlüğüyle doğrulanır.
- [ ] AC-19 (zorunlu) — DL-2: geri dönüş provası: `Enabled=false` yapılandırmasıyla iç rotalar 404, çağıran fail-closed 503, sıfır yazım; `Enabled=true` ile geri gelir.

## 18. Test Expectations

Üretim koduyla, gerçek MDM barındırıcısı ve gerçek Mongo (`MdmTestMongo`, test başına kendi `mongod`'u) ile. DL-1'de jetonlar testte üretilen RSA 2048 anahtarıyla, Auth'un claim biçimi birebir (`ServiceIdentityTokenIssuer.cs:47-56`) taklit edilerek imzalanır — Auth bu paketin Repo Scope'unda olmadığı için; gerçek Auth jetonu DL-2'de (AC-17). Test çifti yalnız Platform kapsam istemcisi için (çağrı sayacı).

| Test | Ölçer |
|---|---|
| `TrustedReferenceConsumerHttpTests` (yeni, Api.Tests) | AC-1…AC-12, AC-15 |
| `TrustedReferenceConsumerTokenContractTests` (yeni) | Claim kümesi, zaman, algoritma, anahtar döndürme (önceki anahtar süresi içinde geçer, sonra 401) |
| `TrustedReferenceConsumerAllowlistTests` (yeni) | İzin listesi K-7 ile birebir; `sub` değerleri `ServiceClientIdentityIds` algoritmasıyla (`diten:auth:service-client:` + istemci kodu, SHA-256, sürüm 8) yeniden hesaplanınca aynı |
| `TrustedReferenceConsumerAuthorizationHandlerTests` (yeni) | İşleyici tek başına: kullanıcı kimliği (kimlik doğrulama türü farklı) reddedilir; `tenant_id ≠ TenantContext` reddedilir (hat adımı atlansa bile ikinci engel) |
| Mevcut: `ProductMasterS4HttpTests`, `LegalEntitiesControllerPermissionTests`, `TrustedLegalEntityScopeDelegatedTokenForwardingTests`, `JwtClockSkewGuardTests`, `TenantContradictionSiteGuardTests`, gateway `Mod0290Fu04ProductMasterRouteCoverageTests` | AC-10, AC-13 — değişmeden yeşil |

**Sabotajlar** (her biri adlı testte kırmızı, geri alınca yeşil):
1. `ValidAudience` denetimini kaldır → `TRUSTED_REFERENCE_DATA_CONSUMER` jetonu geçer → AC-4.
2. İzin listesi denetimini "her servis adı geçer" yap → AC-5, AC-2 (`svc-manufacturing` → `stockable-items`).
3. `sub` sabitlemesini kaldır → "doğru servis adı + yanlış `sub`" → AC-5.
4. Hat adımını (`TrustedReferenceConsumerAuthenticationMiddleware`) kaldır → A jetonu + B başlığı artık 400 değil → AC-6.
5. İşleyicideki `tenant_id == TenantContext` denetimini kaldır → `TrustedReferenceConsumerAuthorizationHandlerTests` kiracı satırı.
6. İç ilkeye kullanıcı şemasını ekle → kullanıcı jetonu iç uçta geçer → AC-9.
7. Servis şemasını `ProductMasterController`'a ekle → servis jetonu kullanıcı ucunda geçer → AC-9 (ve AC-10 diff).
8. Tüzel kişi depo doğrulamasını atla → başka kiracının tüzel kişisi 404 değil → AC-7.
9. Kapsam seçicisini servis ilkesinde Platform'a gönder → AC-8 (çağrı sayısı 0 değil).
10. Seçiciyi kullanıcı ilkesinde başlığı okuyacak hale getir → AC-10 (`TrustedLegalEntityScopeDelegatedTokenForwardingTests` + kullanıcı yolu başlık testi).
11. Tam claim sayısı denetimini kaldır → `permission` claim'li jeton geçer → AC-4.
12. `exp == nbf + 300` denetimini kaldır → 3600 sn'lik jeton geçer → AC-4.
13. `actor_type == service` denetimini kaldır → `actor_type=platform_admin` jetonu geçer → AC-4.
14. `Enabled=false`'ta denetleyicileri yine eşle → AC-11.
15. Günlük satırına `Authorization` başlığını ekle → AC-15.

Derleme: `dotnet build` MDM çözümü ve gateway testleri; MDM testleri CI'da (`.github/workflows/service-tests.yml`). Tarayıcı / RESX / DataTable doğrulayıcısı uygulanmaz (ekran yok).

## 19. Page Help (UXH-001)

Sayfa yok; yardım metni ve tur yok ("tur yok").

## 20. Ready-for-dev Checklist

- [x] DCP-002 kimlik kapısı (2026-11-30) ve keşif (mükerrer yok)
- [x] Golden Reference okundu; karar `none` gerekçeli (K-11); künye `service`, `shell`, `golden_reference`, `entity_base` dolu
- [x] Layout & Shell Contract: `shell: none`, layout yok (§9)
- [x] Backend File Convention: yeni MediatR tipi yok; yeni tip gerekirse slim düzeni
- [x] Frontend File Contract: yok
- [x] Validation Rules her başlık / claim için
- [x] Failure Path (çift kiracı, eksik başlık, yetkisiz servis, kullanıcı jetonu, anahtar kapalı)
- [x] Authorization Convention (ilke, aktör, izin anahtarı yok gerekçesi)
- [x] Gateway kararı: gereksiz
- [x] Audited Events: yazma komutu yok; güvenlik izi yazılı
- [x] Teslim dilimleri, kanıt seviyesi, plan sütunları
- [ ] S-1 karar kaydı (kule)
- [ ] Bağımsız inceleme (CT-APR-02) ve onay satırı (kule)
- [ ] AK-9: `target`, onaylayan, ikinci kişi — TBD
- [ ] DL-2 önkoşulu: D-1 / D-2 / D-3 Auth işi pilot ortamda dağıtılmış ve doğrulanmış (Auth kulesi, XMC-001)
- [ ] DL-2 önkoşulu: AK-1 (hedef kitle adı) Auth sahibinin onayıyla kapanmış

## 21. Implementation Notes

- **N-1 Hat sırası.** `app.UseAuthentication(); app.UseWhen(İçYol, b => b.UseMiddleware<TrustedReferenceConsumerAuthenticationMiddleware>()); app.UseTenantResolution(); app.UseAuthorization();` — `İçYol` yalnız `/api/internal/v1/product-master` ve `/api/internal/v1/legal-entities` önekleri (büyük-küçük harf duyarsız `StartsWithSegments`). Ara katman `AuthenticateAsync("MdmTrustedReferenceConsumer")` sonucunu `HttpContext.User`'a yazar; başarısızsa boş ilke (kullanıcı jetonu iç yola taşınmaz). Yetkilendirme ilkesi aynı şemayla yeniden doğrular (ASP.NET önbelleği; ikinci imza denetimi yok).
- **N-2 Kimlik doğrulama türü.** Şemanın `TokenValidationParameters.AuthenticationType = "MdmTrustedReferenceConsumer"`; işleyici ve kapsam seçicisi servis ilkesini bu türle tanır (claim içeriğiyle değil). Kullanıcı jetonu bu türü hiçbir yolda taşımaz.
- **N-3 Kapsam seçicisi.** `ActorAwareLegalEntityScopeProvider : ITrustedLegalEntityScopeProvider` — servis ilkesi → `TrustedConsumerLegalEntityScopeProvider` (`TenantId`, `SubjectId = sub`, `ModuleCode`, `PermissionKey` yankı, `EvaluatedAtUtc = şimdi`, `LegalEntityIds = [başlıktaki kimlik]`); kullanıcı ilkesi → bugünkü `PlatformTrustedLegalEntityScopeProviderClient`. Cephe (`ProductLegalEntityScopeCandidateFacade`) değişmez; başlıktaki kimliği yine kendi deposuyla süzer (G-8) — filtre önceden 404 verdiği için bu ikinci süzgeç savunma derinliğidir.
- **N-4 `sub` sabitleri.** İzin listesi `sub`'ı Guid sabiti olarak tutar; değerler `ServiceClientIdentityIds.FromClientCode` algoritmasıyla bir kez hesaplanıp koda yazılır, test aynı algoritmayla yeniden hesaplar (Auth derlemesine başvuru yok). Kimlikler gizli değildir (G-14 belge yorumu).
- **N-5 Sözleşme.** İç uçlar aynı `product-master-bundle` şemasını konuşur; yalnız sunucu adresi (`/api/internal/v1/product-master`), güvenlik şeması (servis jetonu) ve dört aktarım kodu (`SERVICE_TOKEN_INVALID`, `SERVICE_CONSUMER_NOT_ALLOWED`, `LEGAL_ENTITY_CONTEXT_REQUIRED`, `LEGAL_ENTITY_CONTEXT_NOT_REFERENCEABLE`) yenidir. Sözleşme dosyasına yazımı AK-5.
- **N-6 Platform deseni farkı.** Platform alıcısı `service_name`'i tek sabite bağlar (`Diten.MDM`, G-15 `:309`); MDM alıcısı izin listesine bağlar. Tam claim, zaman ve anahtar kuralları birebir aynıdır.
- **N-7 SAP / Oracle karşılaştırması.** SAP: iletişim kullanıcısı (communication user) + OAuth istemci kimlik bilgisi, kapsam iletişim düzenlemesinde (communication arrangement) uç bazında; Oracle Fusion: OAuth istemci kimlik bilgisi, kapsam istemci başına. Burada: Auth istemci kimlik bilgisi (OAuth client credentials'a denk), hedef kitle alıcı başına, uç düzeyi yetki alıcıdaki izin listesinde — SAP'nin iletişim düzenlemesine yakın. Fark: kiracı izni Auth'ta ayrı kayıt (çok kiracılı model).
- **N-8 Plan.** Plan satırı verilmedi; dilim sütunlarında `plan kimliği yok` / `plan satırı yok`. Kaynaklar: S-1 (2026-11-30), BL-652 kaydı (2026-10-21), FU04 §3 / §14 / §15 planı, tarih kaydı A-3.
- **N-9 Ölçüm tabanı.** §0.2 origin/main `2cea20b67` üzerinde salt okuma; derleme ve koşu yok. DL-1 prompt'u satır numaralarını yeniden ölçer.
- Dilim tablosu `## 24. Teslim dilimleri` altında (`scripts/pack_approval.py` `SLICE_HEADING`).
- Kurallar: `module-pack-standard.md`, `erp-architecture.md`, `response-envelope.md`, `routes.md`, `multi-tenancy`, `security-jwt`, `permission-key-standard.md`, `audit-trail-standard.md`, `handler-design.md`.

## 22. Follow-up Items

| # | Konu | Sahip | Regresyon riski |
|---|---|---|---|
| F-1 | Sözleşme dosyasına iç sunucu ve dört aktarım kodu (AK-5) | MDM | 🟢 yazılmazsa çağıranlar kodları pakette okur |
| F-2 | Çağıran işleri: Manufacturing (BOM ürün + tüzel kişi doğrulaması iç yola), SupplyChain (BL-652 Seçenek 2: `MdmLegalEntityScopeValidator` iç yola), GOAL (taslak doğrulama) | İlgili kuleler | 🟡 yapılmazsa BL-652 ara durumu (rol ataması) sürer |
| F-3 | BL-652 XMC-001 sorularının Auth sahibine gönderilmesi; ara durum (rol ataması) Seçenek 2 pilotta doğrulanana kadar kalır | Kule | 🟡 erken kaldırılırsa SupplyChain kayıtları 503 |
| F-4 | Başka sözleşme okumaları (`skus/{id}`, `products/{id}` …) servis yoluna gerekirse: uç + izin listesi satırı, aynı pakette yeni dilim ve yeni onay | MDM | 🟢 |
| F-5 | Geliştirme kurulum betiğinin MDM `TrustedReferenceConsumer` bölümünü ve çağıran gizli değerlerini yazması | CT altyapısı | 🟡 yoksa yerel DL-2 provası elle yapılandırılır |
| F-6 | `module-implementation-status.md` satırı, kod gelince | Kule | 🟢 |
| F-7 | Bütün kiracılar için kiracı izni (AK-2) | Auth kulesi | 🟡 yalnız beyanlı kiracılar çalışır; diğerlerinde çağıran 503 |

## 23. Canlı sıra ve geri dönüş

**Kanıt.** DL-1: E4 (gerçek Mongo, kiracı ve tüzel kişi kapsamı, ret yolları, günlük; yerel). DL-2: E5 (Auth + MDM + çağıran, pilot ortam, yeniden başlatma sonrası).

**Sıra:**
1. **MDM DL-1** birleştirilir ve dağıtılır, `Enabled=false` — davranış değişmez (AC-11). Auth'u beklemez.
2. **Auth (Auth kulesi, XMC-001):** hedef kitle + izinli çiftler (D-1), üç istemci beyanı (D-2), pilot kiracı izni (D-3); Auth pilot ortamda dağıtılır ve doğrulanır: `svc-manufacturing` pilot kiracı için jeton alır (200), başka hedef kitle ister (403), izinsiz kiracı ister (403). **Auth istemcileri pilot ortamda doğrulanmadan MDM `Enabled=true` yapılmaz.**
3. **MDM yapılandırması (pilot):** `TrustedReferenceConsumer` açık anahtar + issuer + `Enabled=true`; MDM yeniden başlatılır; anahtar hatalıysa açılış durur (adlı).
4. **Çağıranlar (kendi işleri, F-2):** pilot kiracıda kip `ServiceToken`; önce Manufacturing ya da SupplyChain'den biri.
5. **DL-2 ölçümü:** AC-17, AC-18, AC-19; yeniden başlatma sonrası tekrar.
6. Canlı ortam: 2–5 aynı sırayla. Ara durum rol atamaları (BL-652) kiracı yöneticisinin işidir; bu paket kaldırmaz.

**Geri dönüş (kademeli):**
- Tek çağıran sorunlu → Auth'ta o istemci `IsRevoked` (diğerleri etkilenmez) ya da çağıranın kipi `UserToken`.
- MDM tarafı → `Enabled=false` (yalnız yapılandırma + yeniden başlatma): iç rotalar 404, çağıranlar fail-closed 503 ve sıfır yazım, ardından çağıranlar `UserToken` kipine döner (BL-652 ara durumu: kullanıcının rolünde MDM okuma anahtarı).
- Anahtar döndürme → `Previous*` alanları süreli; eski anahtar `PreviousValidUntilUtc`'den sonra reddedilir.
- Veri göçü ve kalıcı durum yok; geri dönüş veri kaybı üretmez.

**Platform bağlantıları:** menü, Ctrl+K, manifest, dil, yetkisiz yüz, sayfa yardımı — uygulanmaz (ekran yok). Gateway — değişmez. Denetim — §15. Rol verimi — değişmez.

## 24. Teslim dilimleri

| dilim | ad | kapsadığı bölümler | gerekli kanıt seviyesi | plan yetenek kimliği | plan MVP |
|---|---|---|---|---|---|
| DL-1 | MDM servis jetonu alıcısı: şema, iç yol adımı, izin listesi, kiracı ve tüzel kişi bağlamı, dört iç uç, anahtar kapalı doğar (arka uç) | Owned Objects, Entity Fields, Repo Scope, Runtime Constraints, Backend File Convention, Validation Rules, Failure Path to Verify, Authorization Convention, Audited Events, Gateway / API Routing Decision, Acceptance Criteria, Test Expectations, Implementation Notes | E4 | plan kimliği yok | plan satırı yok |
| DL-2 | Ortam etkinleştirmesi ve uçtan uca ölçüm: Auth istemcileriyle gerçek jeton, pilot kiracıda çağıranlarla, geri dönüş provası | Dependencies, Runtime Constraints, Acceptance Criteria, Canlı sıra ve geri dönüş | E5 | plan kimliği yok | plan satırı yok |

DL-1 çekirdektir; DL-2 DL-1'e ve dış bağımlılıklara (D-1…D-4) dayanır.

## 25. Açık kararlar

| # | Karar | Kim | Durum |
|---|---|---|---|
| AK-1 | Hedef kitle adı `TRUSTED_MDM_REFERENCE_CONSUMER` (BL-652 önerisinin yerine, K-2) | Kule önerisi; Auth sahibi onayı | **Açık** — DL-1'i durdurmaz (sabit tek yerde); DL-2 önkoşulu |
| AK-2 | İstemcilerin kiracı izinlerinin bütün kiracılara verilişi (kiracı etkinleşince mi, modül hakkıyla mı, başka yolla mı) — BL-652 açık sorusu 3 | Auth sahibi + sahip | **Açık** — pilot için elle beyan yeter |
| AK-3 | GOAL: servis adı `Diten.GOAL`, ağ konumu (MDM 5059'a servis ağından erişebiliyor mu; erişemiyorsa iç yüzey gateway'e açılmaz, ayrı karar), `stockable-items` ihtiyacı | GOAL sahibi + sahip | **Açık** — `svc-goal` satırı DL-1'de kodda durur, Auth'ta beyan edilmedikçe jeton alamaz |
| AK-4 | Temsilci kullanıcı yok (K-9) — BL-652 açık sorusu 2 | Sahip | **Öneri**; S-1'in ayrımıyla uyumlu |
| AK-5 | Sözleşme dosyasına iç sunucu ve aktarım kodlarının yazımı: `PRODUCT-MASTER 1.1.0 FROZEN` (2026-12-02) sonrası ise v1.2 (BL-584), öncesi ise v1.1 taslağı | Kule + stok ekibi | **Açık** — DL-1'i durdurmaz (şema değişmez) |
| AK-6 | BL-652 Seçenek 2'nin zamanlaması: 2026-10-21 "sonra, acil değil"; S-1 (2026-11-30) servis jetonu ayrımını istiyor → kule bunu Seçenek 2'nin şimdi planlanması olarak okur | Sahip | **Teyit gerekli** (S-1 karar kaydında) |
| AK-7 | Auth ve MDM sahiplerinin XMC-001 izni ve Auth işini kimin yapacağı — BL-652 açık sorusu 1 | Sahip + Auth sahibi | **Açık** — DL-2 önkoşulu |
| AK-8 | Platform'un `MdmLegalEntityShortCodeReader` doğrudan çağrısı (G-17) kullanıcı jetonuyla kalır mı | Platform sahibi | **Kapsam dışı**; bu paket değiştirmez |
| AK-9 | `target` tarihi, onaylayan, ikinci kişi | Kule | **Açık: TBD** |
