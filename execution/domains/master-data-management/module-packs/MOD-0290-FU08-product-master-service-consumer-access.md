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
runtime_code_scope: "Yalnız DL-1 (MDM alıcı tarafı, anahtar kapalı doğar). DL-2 yalnız Auth MOD-0033-FU03 DL-1 ve pilot istemci beyanları pilot ortamda dağıtılıp doğrulandıktan sonra. Onay satırı ve prompt kapısı olmadan dağıtılmaz."
owner: product-data-owner / mdm-domain-team
branch: feature/mdm/mod-0290-fu08-product-master-service-consumer-access
started: 2026-11-30
target: TBD
form_field_count: 0
data_classification: "Kiracı içinde ana veri okuması; kişisel veri yok. Jeton ve gizli değer günlüğe yazılmaz."
audit_class: "Yazma komutu yok (yalnız okuma uçları). Jeton verilişini Auth denetler (K2, kapalı-başarısız); MDM her iç çağrı için yapılandırılmış güvenlik günlüğü satırı yazar (§15)."
dependencies:
  - MOD-0290 (ebeveyn; `product-master-bundle` okuma sözleşmesi, ürün tüzel kişi kapsamı)
  - MOD-0290-FU04 (S4 sözleşme okumaları; S4'te ertelenen servisler arası yol bu pakete geçer)
  - MOD-0290-FU06 (kullanıcı yolunun okuma izni `mdm.product-master.read` beyanı — kullanıcı yolu bu pakette değişmez)
  - MOD-0220 (MDM tüzel kişi kaydı; `lookup-validation` ve tüzel kişi bağlamı doğrulaması)
  - MOD-0033-FU03 (Auth "Service Identity Reference Read Audience" — hedef kitle, izinli çiftler, istemci beyanları; Auth kulesi, XMC-001; dış bağımlılık)
---

# MOD-0290-FU08 — Product Master Service Consumer Access

> MDM'nin servisten servise çağrıları kabul etmesi: ürün ana verisi doğrulama okumaları ve tüzel kişi referans doğrulaması, Auth'un verdiği kiracı kapsamlı, tek hedef kitleli servis jetonuyla. Onay satırı ve prompt kapısı olmadan kod yazılmaz.
>
> **Künye notları:** `target` ve onaylayan **TBD** (AK-9). Sahibin 2026-11-30 tarih kaydı ([`mdm-dates-owner-decision-04.md`](../../../../docs/records/decisions/2026-11/mdm-dates-owner-decision-04.md)) bu paketi "Servis kimliği paketi (MOD-0290-FU08, A-3) onaya 2026-12-02 (Auth tarafı ayrı kulede)" diye adlandırır; bu tarih onaya sunuştur, teslim değildir. `owner` ebeveyn paketle aynı rol adıdır; paketi `module-pack-author` yazdı. `branch` kod dalı önerisidir; paket belgesi `chore/ct/mdm-ct-02` dalında tutulur.
>
> **DCP-002 kimlik kapısı — PASS (2026-11-30, HEAD `a7b23e3b7`):**
> `python3 .antigravity/scripts/verify_module_id.py . --check-id MOD-0290-FU08 --name "Product Master Service Consumer Access" --parent MOD-0290`
> → `OK  MOD-0290-FU08: proven against Blueprint/registry.` (çıkış 0). `git log --all -- '*MOD-0290-FU08*'`: 0 commit (o an). Kayıt defteri satırını kule yazdı.
>
> **Keşif (2026-11-30, HEAD `c36b6f98c`, origin/main `2cea20b67`):** `--discover "service token MDM reference consumer"` → çıkış 0; bulgu: paket 2, gateway 1, görev 3. Değerlendirme (çıkarım, rapor yalnız dosya adından eşleştirdi):
> - `MDM-030-api-consumer-and-credential-management-developer-portal.md` — yalnız eski dallarda, `draft`, `MOD-0033` kaynaklı dış API tüketicisi / geliştirici portalı; servis içi jeton kabulü değil. **Mükerrer değil.**
> - `MDM-041-reference-data-management.md` — yalnız eski dallarda, `draft`, referans veri yönetimi. **Mükerrer değil.**
> - Gateway `mdm` → 5059: bilgi.
> - Görev R-04, Q481, Q482 (`mvp6-process-pilot-01/CT-QUEUE.tsv`): Platform → MDM eski iç yolunun (`MdmServiceIdentity` gizli çifti) üretim tüketicisi olmadığı ve 403'ün 503'e eşlenmesi; bu paketin işi değil. MDM'de `PlatformServiceIdentity` / iç doğrulama ucu yok (0 eşleşme). **Mükerrer değil.**
> - BL-652 Seçenek 2 kaydı ve kapsam belgesi: aynı yetenek, **paket ya da kod yok** ("no code, no pack"). Bu paket BL-652 Seçenek 2'nin MDM tarafıdır.
> - MOD-0290-FU04 §3, §14, §15: `/api/internal/v1/product-master/validate` S4'te planlandı, kodlanmadı (`ProductMasterController.cs:15-20` "no service identity reads here (S4 measurement: Auth issues no such token)"). Bu paket o planı devralır.
> - Auth tarafı: MOD-0033-FU03 (Auth kulesi, taslak, yerel commit `84fcc654f`, sha256 `6fd9773a…`, onaysız) — bu paketin Auth karşılığı; mükerrer değil, eşi (§7 D-1).
>
> **Değişen bölümler (tur 1 DÜZELT, [`2026-11-30-5e29d4f3-son-bakis.md`](../../../../docs/records/reviews/MOD-0290-FU08/2026-11-30-5e29d4f3-son-bakis.md)):** F-1 ad sözleşmesi §7 D-1'de tek tabloda, Auth bağımlılığı MOD-0033-FU03, ad eşleşme koşulu, AK-11; F-2 anahtar kapalıyken yeni hizmet kaydı yok (K-10, AC-11, AC-20), 401 / 403 gövdesi şema olaylarından (küresel sonuç işleyicisi kaldırıldı); F-3 ilke çözümü (§14, AC-21, sabotaj 16–17); F-4 BL-592 eşitliği (K-6, AC-1, AC-8, AK-10); F-5 satırlar taban `8954c1b6c`; F-6 dayanak listesi (§5); F-7 AC-11 / AC-19 istek biçimi; F-8 adlı testler, sabotaj 18–19; F-9 `MapInboundClaims = false`; F-10 tekrar önbelleği yok (§8, §12); F-11 S-1 kaydı, AK-6 açık; F-12 günlük bileşeni (§15); F-13 koruma testi değişmez (§5). Auth kulesi notları: §0.2 G-11, G-14, §7 D-1 / D-2, §23 sıra, AK-3, AK-11.
>
> **Değişen bölümler (tur 2 KOŞULLU, [`2026-11-30-852dde12-son-bakis.md`](../../../../docs/records/reviews/MOD-0290-FU08/2026-11-30-852dde12-son-bakis.md); taban `fe000297e`):** F-14 boş `AllowedAudience` metni (G-13, §7 D-1); F-15 adlar ad sözleşmesine atıfla (K-7, AC-2 / AC-3 / AC-17, §23), "eşleşme" tanımı (§7 D-1), AK-11 `Diten.Procurement`; F-16 iç denetleyici çıkarma düzeneği (K-10, §3, §5, AC-20, sabotaj 21); F-17 kurucu kuralı ve bileşim kökü koruması (K-10, §10, AC-22, sabotaj 22); F-18 AC-8 istek biçimi; F-19 ret nedeni taşıma, hata ayrıntısı sızmaz (§12, §15, AC-23, sabotaj 23–24).
>
> Otorite sırası: **Blueprint Excel** > Module Pack > [Domain Config](../domain-config.md) > `AGENTS.md` > `.antigravity/rules/`.

## 0. Kararlar

### 0.1 Sahip kararları

| # | Tarih | Karar |
|---|---|---|
| S-1 | 2026-11-30 — kayıt [`mdm-service-consumer-split-owner-decision-01.md`](../../../../docs/records/decisions/2026-11/mdm-service-consumer-split-owner-decision-01.md); söz CT · Destek ve koordinasyon sohbetinden **aktarıldı**: "Ayrım önerin olsun" | Kullanıcı ekranındaki ürün seçicileri **kullanıcı jetonuyla** MDM'yi okur (izin rol şablonundan). Kayıt yazılırken servis içi doğrulama (BOM — Manufacturing, Sevkiyat — SupplyChain, GOAL) **servis jetonuyla** yapılır. Kayıt yalnız tasarım yönüdür; paket onayı değildir |
| S-2 | 2026-10-21 ([`mvp6-bl652-option2-owner-decision-2026-10-21.md`](../../../../docs/records/decisions/2026-10/mvp6-bl652-option2-owner-decision-2026-10-21.md)) | SupplyChain → MDM için Seçenek 2: Auth'un verdiği kiracı kapsamlı, tek hedef kitleli servis jetonu; mevcut deseni yeniden kullan. Ara durum: anahtarlar kiracının rol ekranından verilir; Seçenek 1 reddedildi; Seçenek 2 "sonra, acil değil" |
| S-3 | 2026-11-30 (tarih kaydı) | Paket 2026-12-02'de onaya; Auth tarafı ayrı kulede |

S-1'in BL-652 Seçenek 2'yi şimdi zamanladığı **çıkarımdır**; sahibin kendi sözü gerekir (AK-6).

### 0.2 Bugünkü kod (kod okuması, taban `8954c1b6c` — inceleme ZIP'inin kaynağı; derlenmedi, koşulmadı)

Taban ile origin/main `2cea20b67` arasında aşağıdaki dosyalardan yalnız `Program.cs` ve `Infrastructure/DependencyInjection.cs` farklıdır (banka ana verisi satırları; `git diff --stat origin/main 8954c1b6c`); satırlar tabana göredir.

| # | Gerçek | Yol:satır |
|---|---|---|
| G-1 | MDM tek JWT şeması: HS256 simetrik anahtar, tek issuer / audience (`JwtSettings`) | `services/Diten.MdmService/src/Diten.MdmService.Api/Program.cs:392-415`; `AddAuthorization()` `:417` |
| G-2 | Hat sırası: kimlik doğrulama → kiracı çözümleme → yetkilendirme | `Program.cs:632-634` |
| G-3 | `[HasPermission]` yalnız `permission` claim'lerine bakar; `actor_type = platform_admin` her izni geçer | `services/Diten.MdmService/src/Diten.MdmService.Infrastructure/Authorization/PermissionAuthorizationHandler.cs:9-20` |
| G-3b | İlke adı `Permission:` ile başlıyorsa sağlayıcı ilkeyi kurar (şemasız, `RequireAuthenticatedUser` + `PermissionRequirement`); başlamıyorsa `DefaultAuthorizationPolicyProvider`'a, yani `AuthorizationOptions`'a kayıtlı ilkelere bırakır; kayıtlı değilse çerçeve hata verir | `.../Infrastructure/Authorization/PermissionPolicyProvider.cs:15-28`; kayıt `.../Infrastructure/DependencyInjection.cs:34-35` |
| G-4 | Kiracı: JWT `tenant_id` + `X-Tenant-Id`; çelişki 400 "Tenant mismatch", ikisi de yoksa 400 "Missing Tenant" | `.../Infrastructure/Middleware/TenantResolutionMiddleware.cs:29-53` |
| G-5 | `ProductMasterController` sınıf düzeyinde `[Authorize]` + `[HasPermission(mdm.product-master.read)]`; `stockable-items` `:57-68`, `skus/bulk-read` `:70-74`, `validate` `:76-80`; gövde sınırı 64 KB `:82-111` | `services/Diten.MdmService/src/Diten.MdmService.Api/Controllers/ProductMasterController.cs:21-24` |
| G-6 | `lookup-validation` `[HasPermission("mdm.legal-entities.read")]` | `.../Api/Controllers/LegalEntitiesController.cs:48-54` |
| G-7 | Ürün tüzel kişi kapsamı: guard yalnız `Enforced` kipte sağlayıcıya sorar (`Preparation` → bütün kiracı ürünleri); sağlayıcı Platform'a **kullanıcının jetonunu** iletir; kullanıcı jetonu yoksa 401 | guard `.../Application/Features/ProductItemSkuMaster/Handlers/QueryHandlers/GetGlobalProductsHandler.cs:135-218`; `.../Infrastructure/Authorization/PlatformTrustedLegalEntityScopeProviderClient.cs:65-68`; `.../Application/Features/ProductLegalEntityScopes/ProductLegalEntityScopeCandidateFacade.cs:45-61, 92-116`; kayıt `DependencyInjection.cs:110-128` |
| G-7b | **BL-592 kapısı (Platform):** Platform kapsam çözümlemesi (modül, izin) çifti Platform'un yapılandırılmış listesinde değilse **ya da** kullanıcının jetonu o izni taşımıyorsa 403 `LEGAL_ENTITY_SCOPE_FORBIDDEN` döner; MDM bunu adıyla 403 olarak iletir | `services/Diten.Platform/src/Diten.Platform.API/Security/TrustedLegalEntityScopeRequestExecutor.cs:68-72`; `.../TrustedLegalEntityScopeCredentialAuthenticator.cs:13-15, 97-101`; MDM eşlemesi `services/Diten.MdmService/tests/Diten.MdmService.Api.Tests/ProductMasterS4HttpTests.cs:844-860`, uyarı testi `:890-903` |
| G-8 | Aday tüzel kişiler MDM'nin kendi deposunda kiracı + etkin süzgecinden geçer | `ProductLegalEntityScopeCandidateFacade.cs:110-116`; `.../Domain/Repositories/ILegalEntityRepository.cs:26` |
| G-9 | Kullanıcı yolunda MDM `X-Legal-Entity-Id`'yi okumaz, Platform'a iletmez (testle sabit) | `services/Diten.MdmService/tests/Diten.MdmService.Application.Tests/Authorization/TrustedLegalEntityScopeDelegatedTokenForwardingTests.cs:16-29` |
| G-10 | Aktör kimliği NameIdentifier, yoksa `sub` | `.../Infrastructure/Security/ProductIdentityActorContext.cs:20-25` |
| G-11 | Auth servis jetonu: RS256, 300 sn, claim'ler `sub` (istemci kimliği), `actor_type=service`, `service_name`, `tenant_id`, `jti`, `iat` (+ `iss`, `aud`, `nbf`, `exp`) | `services/Diten.AuthService/src/Diten.AuthService.Infrastructure/Services/ServiceIdentityTokenIssuer.cs:14, 45-53, 54-56` |
| G-12 | Auth bugün yalnız `Diten.MDM` servis adına ve üç hedef kitleye jeton verir | `services/Diten.AuthService/src/Diten.AuthService.Application/Features/ServiceIdentityTokens/ServiceIdentityTokenAudiencePolicy.cs:5-17` |
| G-13 | Bir istemci kimliğinin **tek** `AllowedAudience`'ı var; istenen hedef kitle ona eşit olmalı; kiracı izni yoksa 403; veriliş denetimi yazılamazsa jeton verilmez (503). **Boş değer:** yeni beyanda boş `AllowedAudience` doğrulayıcıda reddedilir ve Auth açılmaz; `TRUSTED_AUDIT_SOURCE_INGEST`'e çözülme yalnız önceden kalıcı kimlikte olur — ikisi de kapalı-başarısız | `.../Domain/Entities/ServiceClientIdentity.cs:7`; `.../Registry/ServiceClientRegistryValidator.cs:36, 67-68` (taban `fe000297e`); `ServiceIdentityTokenAudiencePolicy.cs:19-25`; `.../Registry/ServiceClientRegistryReconciler.cs:127`; `.../Handlers/CommandHandlers/IssueServiceIdentityTokenHandler.cs:71-98` |
| G-13b | Beyan doğrulayıcısı, politika çifti olmayan istemci beyanında **Auth açılışını durdurur** | `.../ServiceIdentityTokens/Registry/ServiceClientRegistryValidator.cs:41-44` |
| G-14 | İstemci kimliği istemci kodundan türetilir (`diten:auth:service-client:` + kod, SHA-256, sürüm 8). **Koşul:** bu türetme yalnız kayıt defteri uzlaştırıcısının oluşturduğu kimliklerde tutar; istemci kodu her ortamda birebir aynı olmalıdır | `.../Domain/Entities/ServiceClientIdentityIds.cs`; `.../Registry/ServiceClientRegistryReconciler.cs` |
| G-15 | Alıcı deseni (Platform): hedef kitle başına bir şema, `MapInboundClaims = false`, tam 10 claim, `exp = nbf + 300`, RS256, yalnız açık anahtar, önceki anahtar süreli | `services/Diten.Platform/src/Diten.Platform.API/Security/TrustedServiceTokenValidationExtensions.cs:33-45, 62, 182-258, 273-312` |
| G-16 | Çağıran deseni (MDM → Auth): jetonu kiracı / hedef kitle başına alır, önbellekler | `.../Infrastructure/Audit/AuthTrustedSourceAuditServiceIdentityProvider.cs:18` |
| G-17 | Platform doğrudan MDM'ye kullanıcı jetonuyla | `services/Diten.Platform/src/Diten.Platform.Infrastructure/Services/Mdm/MdmLegalEntityShortCodeReader.cs:52-58` |
| G-18 | Manufacturing tüzel kişi doğrulaması gateway üzerinden, `Authorization` + `X-Tenant-Id` iletir | `services/Diten.ManufacturingService/src/Diten.ManufacturingService.Infrastructure/LegalEntities/MdmLegalEntityReferenceValidator.cs:12-16, 44-46, 112-120` |
| G-19 | Manufacturing ürün doğrulaması `Permissive` varsayılan; `Http` kipinde gateway üzerinden `validate`, `Authorization`, `X-Tenant-Id`, `X-Legal-Entity-Id` iletir | `.../ManufacturingService.Infrastructure/DependencyInjection.cs:30-48`; `.../ProductMaster/HttpProductReferenceValidator.cs:15`; `.../ManufacturingService.Api/appsettings.json:27-29` |
| G-20 | SupplyChain tüzel kişi doğrulaması kullanıcı jetonunu iletir; 403 → `Unavailable` (503) | `services/Diten.SupplyChainService/src/Diten.SupplyChainService.Infrastructure/Common/MdmLegalEntityScopeValidator.cs:43-45, 58` |
| G-21 | Gateway `/api/product-master/{everything}` → 5059 | `gateway/Diten.ApiGateway/ocelot.json:465-479` |
| G-22 | Gateway testi: hiçbir rota `/api/internal/*` yüzeyini açamaz | `gateway/Diten.ApiGateway.Tests/Mod0290Fu04ProductMasterRouteCoverageTests.cs:63-75` |
| G-23 | Kiracı çelişki koruması yalnız `TenantResolutionMiddleware.cs` adlı dosyaları bulur ve sayıyı sabitler | `tests/architecture/TenantArchitecture.ArchitectureTests/TenantContradictionSiteGuardTests.cs:63-75, 194-196` |

### 0.3 Kararlar (kule önerisi, tek öneri)

| # | Karar | Gerekçe (ölçüm) |
|---|---|---|
| K-1 | **Ayrı iç yüzey.** Servis jetonu yalnız `/api/internal/v1/...` altındaki dört uçta kabul edilir; kullanıcı uçları ve denetleyicileri **değişmez** | Kullanıcı yolu dosya düzeyinde dokunulmaz kalır (S-1); gateway iç yüzeye kapalı (G-22); FU04'ün planladığı yol |
| K-2 | **Tek hedef kitle** (adı §7 D-1 ad sözleşmesinde) | Bir istemcinin tek `AllowedAudience`'ı var (G-13) ve Auth bu modeli koruyor (FU03): servis başka alıcıya giderse ayrı istemci açılır. Hedef kitle alıcıyı (MDM) adlandırır; uç düzeyi ayrım MDM izin listesindedir (K-4) |
| K-3 | **İstemciler** §7 D-1 ad sözleşmesindeki üç istemci; başka yerde ad yazılmaz, sözleşmeye atıf yapılır | F-1 |
| K-4 | **MDM jetonda neye bakar:** imza (Auth servis jetonu açık anahtarı, RS256), `iss`, `aud` (ad sözleşmesi), tam 10 claim, `actor_type = service`, `iat = nbf`, `exp = nbf + 300`, `tenant_id` Guid, ve **(`service_name`, `sub`) çifti uç grubunun izin listesinde**; `sub` ad sözleşmesindeki istemci kodundan türetilen kimliğe sabitli (G-14). Şema `MapInboundClaims = false` (claim adları ham kalır: `sub`, `tenant_id`; G-15 ile aynı). **İzin claim'ine bakılmaz** | Servis jetonunda izin claim'i yok ve olamaz: Auth tam 10 claim üretir (G-11), alıcı fazla claim'i reddeder. İzinler kiracı rol şablonundan insanlara verilir (FU06); makinenin yetkisi "hangi servis, hangi kiracı (grant), hangi hedef kitle"dir. İzin listesi kodda: incelenebilir, testle sabit |
| K-5 | **Kiracı:** jetonda `tenant_id` zorunlu. Hat: `UseAuthentication` → **iç yol servis kimliği adımı** → `UseTenantResolution` → `UseAuthorization`. Adım yalnız iç yol öneklerinde servis şemasıyla kimlik doğrular ve `HttpContext.User`'ı o sonuçla (başarısızsa anonimle) değiştirir; mevcut kiracı ara katmanı jetonun `tenant_id`'sini okur; `X-Tenant-Id` isteğe bağlı, gönderilirse eşit olmalı (400, DCP-004 §7.4). Yetki işleyicisi `tenant_id == TenantContext` eşitliğini ayrıca doğrular | Adım olmadan kiracı ara katmanı anonim kullanıcıyla yalnız başlığı okur, servis şeması sonra geçer: **A kiracısının jetonu B başlığıyla B verisini okur**. Adım kiracı çözmez (kiracı tek yerde kalır, G-23) |
| K-6 | **Tüzel kişi bağlamı ve BL-592 eşitliği.** Ürün uçlarında `X-Legal-Entity-Id` zorunlu, tek değer, Guid; MDM kendi deposunda kiracıya ait ve etkin olduğunu doğrular (G-8). Kapsam: `Preparation` kipte kullanıcı yoluyla aynı (bütün kiracı ürünleri; sağlayıcı çağrılmaz, G-7). **`Enforced` kipte servis ilkesi için sağlayıcı 403 `LEGAL_ENTITY_SCOPE_FORBIDDEN` döner** — kullanıcı yolunun BL-592 kapısında aldığı retle aynı kod (G-7b); malzeme kalemi okumaları kullanıcı yolunda olduğu gibi kapsamdan bağımsız kalır. Platform çağrılmaz. `Enforced` kiracıda servis yolunun ürün cevabı vermesi AK-10'a (Platform'da servis kimliğiyle eşdeğer kapsam sorusu) bağlıdır. `lookup-validation` iç ucunda başlık istenmez | **Mekanizma ölçüldü:** BL-592 kapısı yalnız Platform'un yapılandırmasındadır ve yalnız kullanıcı jetonuyla (öznesiyle ve izniyle) sorulabilir (G-7b); servis jetonunun öznesi yok. MDM içi kopya (Platform listesinin MDM'de aynası) iki yerde kayan bir liste olurdu — reddedildi. Böylece servis yolu `Enforced` kiracıda kullanıcı yolunun reddettiği hiçbir şeyi kabul etmez (sıkı alt küme). Başlık, AK-10 mekanizmasının girdisidir ve çağıranın tüzel kişi bağlamını şimdiden fail-closed doğrular; çağıranlar AK-10 gelince değişmez |
| K-7 | **Kabul eden uçlar ve izin listesi:** aşağıdaki tablo | En az yetki |
| K-8 | **Doğrudan çağrı adresi:** `{MdmService:BaseUrl}/api/internal/v1/...`; geliştirmede `http://localhost:5059` (AGENTS.md §3). Gateway değişmez | Gateway yalnız kullanıcı jetonunu doğrular; iç yüzey gateway'e kapalı (G-22) |
| K-9 | **Temsilci kullanıcı yok** (`X-Delegated-Authorization` v1'de yok); kullanıcı kimliği çağıranın kendi denetim kaydında kalır | S-1 ayrımı; BL-652 açık sorusu 2 (AK-4) |
| K-10 | **Anahtar ve kayıt (F-2, tek yol):** `TrustedReferenceConsumer:Enabled` varsayılan `false`. `false` iken **hiçbir yeni hizmet kaydolmaz**: şema, ilkeler, gereksinim işleyicisi, iç yol adımı, kapsam seçicisi ve iç denetleyiciler yok; `ITrustedLegalEntityScopeProvider` bugünkü gibi doğrudan `PlatformTrustedLegalEntityScopeProviderClient`'tır. **İç denetleyicileri çıkaran düzenek (F-16):** `TrustedReferenceConsumerControllerFeatureProvider : ControllerFeatureProvider` (`Api/Controllers/Internal/`), `Program.cs`'te `AddControllers().ConfigureApplicationPartManager(m => m.FeatureProviders.Add(...))` ile **her iki kipte** eklenir; `Enabled=false` iken `ControllerFeature.Controllers`'tan tam şu iki tipi çıkarır: `Diten.MdmService.Api.Controllers.Internal.InternalProductMasterController`, `Diten.MdmService.Api.Controllers.Internal.InternalLegalEntitiesController`; `true` iken hiçbir şey çıkarmaz. **Kurucu kuralı (F-17):** iç denetleyicilerin kurucuları yalnız her zaman kayıtlı hizmetlere bağlanır (`IMediator`, `IRequestCorrelation`); tüzel kişi filtresi `[TypeFilter]` ile çalışma anında kurulur ve yalnız her zaman kayıtlı `ILegalEntityRepository`'ye bağlanır; yeni tiplerde isteğe bağlı (varsayılanlı) `Diten.*` kurucu parametresi yok — çünkü bileşim kökü koruması bütün `ControllerBase` tiplerini yansımayla, özellik sağlayıcısından bağımsız tarar (`services/Diten.MdmService/tests/Diten.MdmService.Application.Tests/CompositionRootGuardTests.cs:41-45, 88-90`) ve kapalı kipte koşar. 401 / 403 gövdeleri küresel sonuç işleyicisiyle değil, **şemanın kendi `OnChallenge` / `OnForbidden` olaylarıyla** yazılır (yalnız bu şemayı adlandıran ilkelerde çalışır). `true` + eksik / geçersiz anahtar → açılış durur (G-15 deseni) | Kod dağıtımı davranışı **yapı gereği** değiştirmez (kayıt yoksa etki yok) ve bu DI kapsayıcısında ölçülebilir (AC-20). Açıkken küresel kalan tek bileşen kapsam seçicisidir; kullanıcı ilkesinde bugünkü istemciye geçer — AC-10 kullanıcı yolu testlerini iki kipte de koşar |
| K-11 | **Golden Reference: `none`.** Ekran, form, liste ve yeni MediatR komutu / sorgusu yok; iç uçlar mevcut sorguları gönderir. Form alanı 0 → slim / compact sayımı uygulanmaz (`module-pack-standard.md` §3 "Sayim Kurali"); `data_mode` yalnız DataTable modülünde zorunlu | Golden Reference klasör düzeni yeni MediatR tipi doğmadığı için boş kalırdı; yeni tip gerekirse birebir uygulanır (§10) |
| K-12 | **Jeton tekrarı (F-10):** `jti` tekrar önbelleği **yok** | Uçlar salt okur; jeton 300 sn yaşar, tek hedef kitlelidir ve kiracıya bağlıdır; çalınan jetonun tekrarı, sahibinin zaten yapabildiği okumaları 300 sn boyunca yineler, durum değiştirmez. Önbellek çok kopyalı MDM'de paylaşılan depo ister (yeni bağımlılık) ve getirisi bu riske göre düşük. Çağıranla MDM arası servis ağıdır |

**K-7 izin listesi** (uç grubu × istemci; ✔ kabul, — 403; sütunlar §7 D-1 ad sözleşmesindeki istemcilerdir, ad burada tekrar yazılmaz):

| Uç grubu | Uçlar | İstemci 1 (§7 D-1) | İstemci 2 (§7 D-1) | İstemci 3 (§7 D-1) |
|---|---|---|---|---|
| `ProductMasterValidate` | `POST /api/internal/v1/product-master/validate` · `POST /api/internal/v1/product-master/skus/bulk-read` | ✔ (BOM) | ✔ (sevkiyat, iade, talep satırları) | ✔ (taslak kayıt; AK-3) |
| `ProductMasterSearch` | `GET /api/internal/v1/product-master/stockable-items` | — | — | ✔ (taslak yazarken metinden kaleme; AK-3) |
| `LegalEntityReference` | `GET /api/internal/v1/legal-entities/{id}/lookup-validation` | ✔ (G-18) | ✔ (BL-652, G-20) | — |

AK-11 (Procurement istemcisi) kabul edilirse bu tabloya bir sütun ve izin listesine bir satır eklenir: yeni paket revizyonu ve yeni onay.

## 1. Module Summary

MDM'ye ikinci bir giriş kapısı ekler: başka bir servis, kendi kullanıcısının kaydını yazarken (BOM, sevkiyat, GOAL taslağı) ürün ve tüzel kişi referanslarını MDM'ye **kendi servis kimliğiyle** doğrulatır. Kullanıcının MDM izni olmasa da kayıt yazılabilir (BL-652 sorunu); kiracı ve tüzel kişi bağlamı MDM'de uygulanır, `Enforced` kapsamlı kiracıda servis yolu kullanıcı yolundan daha geniş hiçbir şey cevaplamaz (K-6). Ekrandaki ürün seçicileri bugünkü gibi kullanıcı jetonuyla gateway üzerinden okur. Kullanıcı: servisler (Manufacturing, SupplyChain, GOAL); insan kullanıcısı yok.

## 2. Ownership and Boundaries

**Kapsamda (MDM):** servis jetonu alıcı şeması ve olayları, iç yol servis kimliği adımı (günlük satırı dahil), uç grubu izin listesi, ilkeler ve yetki işleyicisi, dört iç uç, tüzel kişi bağlamı filtresi, servis ilkesi için kapsam sağlayıcısı ve seçicisi, anahtar ve yapılandırma, testler.

**Kapsam dışı:**
- Auth değişiklikleri — MOD-0033-FU03 (Auth kulesi, XMC-001; §7).
- Platform'da servis kimliğiyle kapsam sorusu (AK-10) — Platform sahibi.
- Çağıranların jeton sağlayıcısı ve çağrı değişikliği (Manufacturing, SupplyChain, GOAL) — kendi kuleleri / paketleri (§7 D-5, §22).
- Gateway (`ocelot.json`) — değişiklik yok (§16).
- Platform'un `MdmLegalEntityShortCodeReader` çağrısı (G-17) — kullanıcı jetonuyla kalır.
- Diğer sözleşme okumaları (`products/{id}`, `skus/{id}`, `skus/{id}/product`, `skus/{id}/uom`, `items/{id}`) — çağıran ihtiyacı ölçülmedi (§22 F-4).
- Yazma uçları, ekran, manifest, izin anahtarı.

## 3. Owned Objects

| Tür | Ad | |
|---|---|---|
| Kimlik doğrulama şeması | `MdmTrustedReferenceConsumer` (JWT Bearer, RS256, `MapInboundClaims = false`, hedef kitle §7 D-1; `OnTokenValidated` tam claim denetimi, `OnChallenge` 401 gövdesi, `OnForbidden` 403 gövdesi) | yeni |
| Ara katman | `TrustedReferenceConsumerAuthenticationMiddleware` (yalnız `/api/internal/v1/product-master`, `/api/internal/v1/legal-entities` önekleri; kimlik doğrulama + günlük satırı) | yeni |
| Yetki ilkesi | `TrustedReferenceConsumer:ProductMasterValidate` · `:ProductMasterSearch` · `:LegalEntityReference` (yalnız `AuthorizationOptions`'a kayıtlı; `Permission:` öneki yok) | yeni |
| Yetki gereksinimi / işleyici | `TrustedReferenceConsumerRequirement` · `TrustedReferenceConsumerAuthorizationHandler` | yeni |
| İzin listesi | `TrustedReferenceConsumerAllowlist` (kod sabiti: istemci kodu, servis adı, türetilmiş `sub`, uç grupları) | yeni |
| Tüzel kişi bağlamı | `TrustedConsumerLegalEntityContextFilter` (başlık + depo doğrulaması) | yeni |
| Kapsam | `TrustedConsumerLegalEntityScopeProvider` (servis ilkesi: 403 `LEGAL_ENTITY_SCOPE_FORBIDDEN`, K-6) · `ActorAwareLegalEntityScopeProvider` (seçici; yalnız açıkken kayıtlı) | yeni |
| Uç (API) | `POST /api/internal/v1/product-master/validate` · `POST /api/internal/v1/product-master/skus/bulk-read` · `GET /api/internal/v1/product-master/stockable-items` · `GET /api/internal/v1/legal-entities/{legalEntityId:guid}/lookup-validation` | yeni, mevcut sorgular |
| Denetleyici | `InternalProductMasterController` · `InternalLegalEntitiesController` | yeni |
| Özellik sağlayıcı | `TrustedReferenceConsumerControllerFeatureProvider` (kapalıyken iki iç denetleyiciyi çıkarır, K-10) | yeni |
| Ret işareti | `TrustedReferenceConsumerRefusal` (`HttpContext.Items` anahtarı + neden numaralandırması, §12) | yeni |
| Seçenekler | `TrustedReferenceConsumerOptions` (`TrustedReferenceConsumer` bölümü) | yeni |
| Komut / sorgu | — (yeni MediatR tipi yok, K-11) | — |
| İzin anahtarı | — (yeni anahtar yok; manifest değişmez) | — |
| Varlık | — | — |

RCS-001: kayıt kodu yok (yeni kayıt türü yok).

## 4. Entity Fields

Yeni varlık, alan, koleksiyon ya da dizin yok. Kalıcı veri yazılmaz. Okunanlar mevcut koleksiyonlardır (ürün ana verisi, tüzel kişi, kapsam yayılım durumu). `entity_base: EntityBase` servis varsayılanıdır; `GlobalEntity` kullanılmaz.

**Yapılandırma alanları** (`TrustedReferenceConsumer` bölümü; değerler gizli değildir — açık anahtar):

| Alan | Tür | Kural |
|---|---|---|
| `Enabled` | bool | Varsayılan `false` (K-10) |
| `Issuer` | string | Auth servis jetonu issuer'ı (Platform `TrustedServiceTokenValidation:Issuer` ile aynı değer); ≤ 256, boşluksuz |
| `CurrentKeyId` / `CurrentPublicKeyPem` | string | RSA ≥ 2048 açık anahtar; `PRIVATE KEY` içerirse açılış durur |
| `PreviousKeyId` / `PreviousPublicKeyPem` / `PreviousValidUntilUtc` | string / string / DateTimeOffset (UTC) | Üçü birlikte ya da hiçbiri; anahtar döndürme penceresi |

## 5. Repo Scope

Yeni:
- `services/Diten.MdmService/src/Diten.MdmService.Infrastructure/Authorization/TrustedReferenceConsumerAuthentication.cs` (yeni) — şema kaydı, doğrulama parametreleri, olaylar
- `services/Diten.MdmService/src/Diten.MdmService.Infrastructure/Authorization/TrustedReferenceConsumerOptions.cs` (yeni)
- `services/Diten.MdmService/src/Diten.MdmService.Infrastructure/Authorization/TrustedReferenceConsumerAllowlist.cs` (yeni)
- `services/Diten.MdmService/src/Diten.MdmService.Infrastructure/Authorization/TrustedReferenceConsumerRequirement.cs` (yeni)
- `services/Diten.MdmService/src/Diten.MdmService.Infrastructure/Authorization/TrustedReferenceConsumerAuthorizationHandler.cs` (yeni)
- `services/Diten.MdmService/src/Diten.MdmService.Infrastructure/Authorization/TrustedConsumerLegalEntityScopeProvider.cs` (yeni)
- `services/Diten.MdmService/src/Diten.MdmService.Infrastructure/Authorization/ActorAwareLegalEntityScopeProvider.cs` (yeni)
- `services/Diten.MdmService/src/Diten.MdmService.Infrastructure/Middleware/TrustedReferenceConsumerAuthenticationMiddleware.cs` (yeni)
- `services/Diten.MdmService/src/Diten.MdmService.Api/Controllers/Internal/InternalProductMasterController.cs` (yeni)
- `services/Diten.MdmService/src/Diten.MdmService.Api/Controllers/Internal/InternalLegalEntitiesController.cs` (yeni)
- `services/Diten.MdmService/src/Diten.MdmService.Api/Controllers/Internal/TrustedConsumerLegalEntityContextFilter.cs` (yeni)
- `services/Diten.MdmService/src/Diten.MdmService.Api/Controllers/Internal/TrustedReferenceConsumerControllerFeatureProvider.cs` (yeni)
- `services/Diten.MdmService/src/Diten.MdmService.Infrastructure/Authorization/TrustedReferenceConsumerRefusal.cs` (yeni)
- `services/Diten.MdmService/tests/Diten.MdmService.Api.Tests/TrustedReferenceConsumerHttpTests.cs` (yeni)
- `services/Diten.MdmService/tests/Diten.MdmService.Api.Tests/TrustedReferenceConsumerCompositionTests.cs` (yeni)
- `services/Diten.MdmService/tests/Diten.MdmService.Application.Tests/Authorization/TrustedReferenceConsumerTokenContractTests.cs` (yeni)
- `services/Diten.MdmService/tests/Diten.MdmService.Application.Tests/Authorization/TrustedReferenceConsumerAllowlistTests.cs` (yeni)
- `services/Diten.MdmService/tests/Diten.MdmService.Application.Tests/Authorization/TrustedReferenceConsumerAuthorizationHandlerTests.cs` (yeni)

Değişen:
- `services/Diten.MdmService/src/Diten.MdmService.Api/Program.cs` — yalnız `Enabled` doğruysa: şema kaydı JWT bloğunda (`:392-415`), ilkeler `AddAuthorization` (`:417`), hat adımı `UseAuthentication` ile `UseTenantResolution` arasında (`:632-633`); kapalıyken iç denetleyiciler uygulama modelinden çıkarılır
- `services/Diten.MdmService/src/Diten.MdmService.Infrastructure/DependencyInjection.cs` — yalnız `Enabled` doğruysa kapsam seçicisi ve yetki işleyicisi (`:34-35`, `:110-128` çevresi); kapalıyken dosyanın davranışı bugünküyle aynı
- `services/Diten.MdmService/src/Diten.MdmService.Api/appsettings.json` — `TrustedReferenceConsumer: { Enabled: false }` (anahtar yok)

**Koşullu koruma testi (F-13, karar):** `TenantContradictionSiteGuardTests.cs` **değişmez**. Koruma yalnız `TenantResolutionMiddleware.cs` adlı dosyaları bulur (G-23); yeni ara katmanın adı farklıdır ve kiracı çözmez (K-5: `X-Tenant-Id` ve `tenant_id` okumaz). Bu bir tasarım kuralıdır: ara katman kiracı okursa iş durur ve kule karar verir.

**Dayanak** (değişmez; incelemede okunur — ZIP'e girer; değişirse iş durur ve kule karar verir):
- `services/Diten.MdmService/src/Diten.MdmService.Api/Controllers/ProductMasterController.cs`
- `services/Diten.MdmService/src/Diten.MdmService.Api/Controllers/LegalEntitiesController.cs`
- `services/Diten.MdmService/src/Diten.MdmService.Api/Controllers/CustomBaseController.cs`
- `services/Diten.MdmService/src/Diten.MdmService.Infrastructure/Middleware/TenantResolutionMiddleware.cs`
- `services/Diten.MdmService/src/Diten.MdmService.Infrastructure/Authorization/PermissionAuthorizationHandler.cs`
- `services/Diten.MdmService/src/Diten.MdmService.Infrastructure/Authorization/PermissionPolicyProvider.cs`
- `services/Diten.MdmService/src/Diten.MdmService.Infrastructure/Authorization/PermissionRequirement.cs`
- `services/Diten.MdmService/src/Diten.MdmService.Infrastructure/Authorization/HasPermissionAttribute.cs`
- `services/Diten.MdmService/src/Diten.MdmService.Infrastructure/Authorization/PlatformTrustedLegalEntityScopeProviderClient.cs`
- `services/Diten.MdmService/src/Diten.MdmService.Infrastructure/Security/ProductIdentityActorContext.cs`
- `services/Diten.MdmService/src/Diten.MdmService.Infrastructure/Audit/AuthTrustedSourceAuditServiceIdentityProvider.cs`
- `services/Diten.MdmService/src/Diten.MdmService.Application/Contracts/Authorization/ITrustedLegalEntityScopeProvider.cs`
- `services/Diten.MdmService/src/Diten.MdmService.Application/Features/ProductLegalEntityScopes/ProductLegalEntityScopeCandidateFacade.cs`
- `services/Diten.MdmService/src/Diten.MdmService.Application/Features/ProductItemSkuMaster/Handlers/QueryHandlers/GetGlobalProductsHandler.cs`
- `services/Diten.MdmService/src/Diten.MdmService.Application/Features/ProductMaster/ProductMasterContract.cs`
- `services/Diten.MdmService/src/Diten.MdmService.Application/Features/ProductMaster/ProductMasterReader.cs`
- `services/Diten.MdmService/src/Diten.MdmService.Application/Features/ProductMaster/Handlers/ProductMasterQueryHandler.cs`
- `services/Diten.MdmService/src/Diten.MdmService.Application/Features/ProductMaster/Queries/ProductMasterQueries.cs`
- `services/Diten.MdmService/src/Diten.MdmService.Domain/Repositories/ILegalEntityRepository.cs`
- `services/Diten.MdmService/tests/Diten.MdmService.Application.Tests/Authorization/TrustedLegalEntityScopeDelegatedTokenForwardingTests.cs`
- `services/Diten.MdmService/tests/Diten.MdmService.Application.Tests/Authorization/LegalEntitiesControllerPermissionTests.cs`
- `services/Diten.MdmService/tests/Diten.MdmService.Api.Tests/ProductMasterS4HttpTests.cs`
- `services/Diten.MdmService/tests/Diten.MdmService.Application.Tests/CompositionRootGuardTests.cs`
- `services/Diten.Platform/src/Diten.Platform.API/Security/TrustedServiceTokenValidationExtensions.cs`
- `services/Diten.Platform/src/Diten.Platform.API/Security/TrustedLegalEntityScopeRequestExecutor.cs`
- `services/Diten.Platform/src/Diten.Platform.API/Security/TrustedLegalEntityScopeCredentialAuthenticator.cs`
- `services/Diten.Platform/src/Diten.Platform.Infrastructure/Services/Mdm/MdmLegalEntityShortCodeReader.cs`
- `services/Diten.AuthService/src/Diten.AuthService.Infrastructure/Services/ServiceIdentityTokenIssuer.cs`
- `services/Diten.AuthService/src/Diten.AuthService.Application/Features/ServiceIdentityTokens/ServiceIdentityTokenAudiencePolicy.cs`
- `services/Diten.AuthService/src/Diten.AuthService.Application/Features/ServiceIdentityTokens/Handlers/CommandHandlers/IssueServiceIdentityTokenHandler.cs`
- `services/Diten.AuthService/src/Diten.AuthService.Application/Features/ServiceIdentityTokens/Registry/ServiceClientRegistryValidator.cs`
- `services/Diten.AuthService/src/Diten.AuthService.Application/Features/ServiceIdentityTokens/Registry/ServiceClientRegistryReconciler.cs`
- `services/Diten.AuthService/src/Diten.AuthService.Domain/Entities/ServiceClientIdentity.cs`
- `services/Diten.AuthService/src/Diten.AuthService.Domain/Entities/ServiceClientIdentityIds.cs`
- `services/Diten.ManufacturingService/src/Diten.ManufacturingService.Infrastructure/LegalEntities/MdmLegalEntityReferenceValidator.cs`
- `services/Diten.ManufacturingService/src/Diten.ManufacturingService.Infrastructure/ProductMaster/HttpProductReferenceValidator.cs`
- `services/Diten.ManufacturingService/src/Diten.ManufacturingService.Infrastructure/DependencyInjection.cs`
- `services/Diten.ManufacturingService/src/Diten.ManufacturingService.Api/appsettings.json`
- `services/Diten.SupplyChainService/src/Diten.SupplyChainService.Infrastructure/Common/MdmLegalEntityScopeValidator.cs`
- `gateway/Diten.ApiGateway/ocelot.json`
- `gateway/Diten.ApiGateway.Tests/Mod0290Fu04ProductMasterRouteCoverageTests.cs`
- `tests/architecture/TenantArchitecture.ArchitectureTests/JwtClockSkewGuardTests.cs`
- `tests/architecture/TenantArchitecture.ArchitectureTests/TenantContradictionSiteGuardTests.cs`
- `docs/records/decisions/2026-11/mdm-service-consumer-split-owner-decision-01.md`
- `docs/records/decisions/2026-11/mdm-dates-owner-decision-04.md`
- `docs/records/decisions/2026-10/mvp6-bl652-option2-owner-decision-2026-10-21.md`
- `docs/roadmap/plans/mvp6-bl652-coupling-decision-01/OPTION2-S2S-SCOPE-v0.1.md`
- `execution/domains/master-data-management/module-packs/MOD-0290-FU04-item-material-master.md`
- `execution/domains/platform-shared-services/module-packs/MOD-0033-FU03-service-identity-reference-read-audience.md` (Auth kulesi dalında, commit `84fcc654f`; ad sözleşmesi karşılaştırması için)

## 6. Protected Paths

`.antigravity/**` · `services/Diten.AuthService/**` · `services/Diten.Platform/**` · `services/Diten.ManufacturingService/**` · `services/Diten.SupplyChainService/**` · `services/Diten.ProcurementService/**` · GOAL (bu depoda değil) · `gateway/**` (`ocelot.json` yalnız integration-agent) · `scripts/dev/setup-service-trust.*` · `execution/registries/**` · `tests/architecture/**` · `docs/analysis/contracts/product-master-bundle.openapi.yaml` (AK-5 kararına kadar) · MDM kullanıcı denetleyicileri `ProductMasterController.cs`, `LegalEntitiesController.cs` ve `TenantResolutionMiddleware.cs`, `PermissionPolicyProvider.cs`, `PermissionAuthorizationHandler.cs`. Birine dokunmak gerekirse XMC-001: iş durur, sorulur.

## 7. Dependencies

### D-1 — Auth MOD-0033-FU03 ve ad sözleşmesi

**Ad sözleşmesi** (bu paketteki tek tanım; diğer bölümler buna atıf yapar):

| Öğe | Değer | Kullanıldığı yer |
|---|---|---|
| Hedef kitle | `TRUSTED_MDM_REFERENCE_CONSUMER` | Auth politika çifti ve istemci `AllowedAudience`'ı; MDM şemasının `ValidAudience`'ı |
| İstemci 1 | kod `svc-manufacturing` · servis adı `Diten.Manufacturing` · `sub` = `FromClientCode("svc-manufacturing")` | Auth beyanı; MDM izin listesi |
| İstemci 2 | kod `svc-supplychain` · servis adı `Diten.SupplyChain` · `sub` = `FromClientCode("svc-supplychain")` | Auth beyanı; MDM izin listesi |
| İstemci 3 | kod `svc-goal` · servis adı `Diten.GOAL` · `sub` = `FromClientCode("svc-goal")` | Auth beyanı; MDM izin listesi (AK-3) |
| `AllowedAudience` | her yeni istemcide **açıkça** `TRUSTED_MDM_REFERENCE_CONSUMER`. Boş değerli yeni beyan doğrulayıcıda reddedilir ve Auth açılmaz (`ServiceClientRegistryValidator.cs:36, 67-68`); `TRUSTED_AUDIT_SOURCE_INGEST`'e çözülme yalnız önceden kalıcı kimlikte olur (`ServiceIdentityTokenAudiencePolicy.cs:19-25`, `ServiceClientRegistryReconciler.cs:127`) ve o jeton MDM'de 401 alır — iki yol da kapalı-başarısız (G-13) | Auth beyanı |
| Değişmeyen | `Diten.MDM` çiftleri | Auth |
| MDM şema adı | `MdmTrustedReferenceConsumer` (yalnız MDM içi, paylaşılmaz) | MDM |

`sub` değerleri MDM izin listesinde Guid sabitidir ve `ServiceClientIdentityIds.FromClientCode(istemci kodu)` ile türetilir (G-14); **istemci kodu değişirse `sub` değişir**. Türetme yalnız kayıt defteri uzlaştırıcısının oluşturduğu kimliklerde tutar; istemci kodu her ortamda birebir aynı yazılır.

**"Eşleşme" tanımı:** MDM izin listesindeki her (istemci kodu, servis adı, hedef kitle) üçlüsü FU03 onaylı sürümünün politika çiftlerinde ve istemci tablosunda **birebir aynı yazımla** bulunur — yani MDM izin listesi FU03 onaylı çiftlerinin birebir yazılmış **alt kümesidir**. FU03'teki fazla çiftler (ör. AK-11 Procurement istemcisi) onayı durdurmaz; MDM izin listesinde olmadıkları için MDM'de 403 `SERVICE_CONSUMER_NOT_ALLOWED` kalırlar.

**Eşleşme durumu:** Auth kulesinin MOD-0033-FU03 taslağı (commit `84fcc654f`, sha256 `6fd9773a…`, `draft`) aynı adları taşır (2026-11-30 teyidi; FU03 satır 80-86). **Koşul: FU03'ün onaylı sürümündeki adlarla eşleşme kule tarafından doğrulanmadan bu paket onaya, DL-1 dağıtıma gitmez** (taslak teyidi geldi; FU03 onaylanınca son kontrol).

**Ad değişirse:** yeni paket revizyonu + yeni bağımsız inceleme + yeni onay; `TrustedReferenceConsumerAllowlistTests` (sabitler yeniden hesaplanır) ve AC-1, AC-2, AC-3, AC-4, AC-5, AC-9, AC-17, AC-18, AC-21 yeniden koşar.

**FU03 dilimleri (Auth kulesi):** FU03 DL-1 = politika çiftleri (`ServiceIdentityTokenAudiencePolicy`'ye hedef kitle ve üç servis adı çifti). FU03 DL-2 = pilot istemci beyanları + kiracı izinleri (ortam sahibinin işi; aşağıda D-2, D-3'ün pilot kısmı). **Sıra zorunlu:** FU03 DL-1 dağıtılmadan istemci beyanı yazılırsa Auth açılışta durur (G-13b).

### Diğer bağımlılıklar

| # | Bağımlılık | Sahip | Beklenen | Durum |
|---|---|---|---|---|
| D-2 | Auth istemci beyanları | FU03 DL-2, ortam sahibi | `ServiceClientRegistry:Clients[]`'a ad sözleşmesindeki istemciler, `AllowedAudience` açıkça yazılı; özet Auth'ta, ham gizli değer yalnız çağıranda | DL-2 önkoşulu |
| D-3 | Kiracı izinleri (grant) | Auth kulesi | İstemci × kiracı × hedef kitle; pilot için beyan listesi yeter; bütün kiracılar AK-2 | DL-2 önkoşulu (pilot) |
| D-4 | Auth servis jetonu açık anahtarı ve issuer'ı MDM yapılandırmasında | Ortam sahibi | Platform'daki `TrustedServiceTokenValidation` ile aynı değerler; geliştirme kurulum betiği §22 F-5 | DL-2 önkoşulu |
| D-5 | Çağıran değişiklikleri | Manufacturing, SupplyChain kuleleri; GOAL sahibi | Jeton sağlayıcı (G-16 deseni); iç yolu doğrudan çağır (K-8); `X-Tenant-Id`, ürün uçlarında `X-Legal-Entity-Id`, `X-Correlation-Id`; **kullanıcının `Authorization`'ını iç yola iletme**; MDM 401 / 403 / 5xx → kendi 503'ü, sıfır yazım (Q482); kullanıcının o tüzel kişiye yetkisini **kendisi** denetler; kip anahtarı (`UserToken` / `ServiceToken`) | Her kulenin kendi işi (§22 F-2) |
| D-6 | Ağ | Ortam sahibi | Manufacturing ve SupplyChain sunucularından MDM 5059'a erişim; GOAL AK-3 | DL-2'de ölçülür |
| D-7 | Platform'da servis kimliğiyle kapsam sorusu | Platform sahibi | AK-10; yoksa `Enforced` kiracıda servis yolu ürün okumalarında 403 (K-6) | Açık karar |
| D-8 | FU06 (kullanıcı yolu izni) | MDM | Ekran seçicileri `mdm.product-master.read` ile; bu paket değiştirmez | ayrı paket |
| D-9 | Denetim altyapısı | MDM | Yazma komutu olmadığı için gerekmez (§15) | — |

## 8. Runtime Constraints

MDM 5059, Gateway 5000, Web 5001 (AGENTS.md §3). İç yüzey **yalnız servis ağından** çağrılır; gateway'de rotası yoktur ve olmaz (G-22). Her iç çağrı kiracı kapsamlıdır: kiracı jetonun `tenant_id`'sinden (K-5); başka kiracının kaydı 404 ya da sözleşmenin `notFound` listesi — varlık sızdırılmaz. Ürün uçlarında tüzel kişi bağlamı başlıktan ve MDM deposundan; ürün kapsamı `Preparation` kipte kullanıcı yoluyla aynı, `Enforced` kipte 403 `LEGAL_ENTITY_SCOPE_FORBIDDEN` (K-6, AK-10'a kadar). Sözleşme sınırları aynen geçerli: gövde ≤ 64 KB (413), toplu okuma ≤ 200 kimlik. Jeton ömrü 300 sn, saat kayması `JwtValidationDefaults.ClockSkew` (`JwtClockSkewGuardTests`). **Jeton tekrar önbelleği yok** (K-12: salt okuma, 300 sn, tek hedef kitle, kiracıya bağlı). Silme yok, yazım yok. Anahtar kapalıyken (`Enabled=false`) yeni hizmet kaydı yoktur ve MDM'nin davranışı bugünküyle birebir aynıdır (K-10).

## 9. Layout & Shell Contract

`shell: none` — ekran yok, Razor görünümü yok; `Layout` satırı yazılmaz. Arka uç modülü (`module-pack-standard.md` §2 "`shell` × Layout Turetme": `none` → backend-only). Kabul: AC-14.

## 10. Backend File Convention

Golden Reference (`GoldenReferenceSlim` / `GoldenReferenceCompact`) klasör düzeni bu pakette **boş kalır**: yeni Command, Query, Handler, Validator ya da `{Module}Models.cs` yok (K-11). İç denetleyiciler mevcut sorguları (`ValidateProductMasterRefsQuery`, `BulkReadProductMasterSkusQuery`, `SearchProductMasterStockableItemsQuery`, `ValidateLegalEntityReferenceQuery`) gönderir ve cevabı kullanıcı denetleyicisiyle **aynı biçimde** döner (ürün uçlarında sözleşmenin çıplak JSON'u ve `Error` biçimi; tüzel kişi ucunda MDM `Response<T>` zarfı, `CustomBaseController.CreateActionResultInstance`). Gövde okuma ve 413 kuralı `ProductMasterController.cs:82-111` ile aynıdır; `ProductMasterController.cs`'e dokunulmaz — iç denetleyicide aynı kuralla yazılır ve iki yolun aynı cevabı verdiği ölçülür (AC-12). İç denetleyici kurucuları yalnız her zaman kayıtlı hizmetlere bağlanır (K-10 kurucu kuralı; AC-22).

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

Yeni bir MediatR tipi gerekirse (beklenmez) Golden Reference slim düzeni birebir uygulanır.

## 11. Frontend File Contract

Yok. Ekran, görünüm, JS, resx yok; kullanıcı yolu değişmez (S-1). `verify_datatable_page.py` uygulanmaz.

## 12. Validation Rules

Doğrulanan "alanlar" istek başlıkları ve jeton claim'leridir. Adlar §7 D-1.

| Alan | Zorunlu | Kural | Hata |
|---|---|---|---|
| `Authorization` | Evet | `Bearer <jeton>`, tek değer; RS256; `kid` güncel ya da `PreviousValidUntilUtc`'si geçmemiş önceki anahtar | 401 `SERVICE_TOKEN_INVALID` |
| `iss` | Evet | `TrustedReferenceConsumer:Issuer` ile tam eşit | 401 `SERVICE_TOKEN_INVALID` |
| `aud` | Evet | Tek değer, tam ad sözleşmesindeki hedef kitle | 401 `SERVICE_TOKEN_INVALID` |
| Claim kümesi | Evet | Tam 10 tür: `iss, aud, sub, actor_type, service_name, tenant_id, jti, iat, nbf, exp`; fazlası ya da eksiği yok, her biri tek; ham adlarla okunur (`MapInboundClaims = false`) | 401 `SERVICE_TOKEN_INVALID` |
| Zaman | Evet | `iat == nbf`, `exp == nbf + 300`, süresi geçmemiş | 401 `SERVICE_TOKEN_INVALID` |
| `jti` | Evet | Guid (D); **tekrar denetimi yok** (K-12) | 401 (biçim) |
| `actor_type` | Evet | Tam `service` | 401 `SERVICE_TOKEN_INVALID` |
| `sub` / `service_name` | Evet | (`service_name`, `sub`) izin listesinde ve uç grubu o istemciye açık | 403 `SERVICE_CONSUMER_NOT_ALLOWED` |
| `tenant_id` | Evet | Guid (D), boş değil; işleyicide `TenantContext`'e eşit | 401 (biçim) / 403 (eşitsizlik, savunma derinliği) |
| `X-Tenant-Id` | Hayır | Varsa jetonun `tenant_id`'sine eşit | 400 "Tenant mismatch" (mevcut ara katman) |
| `X-Legal-Entity-Id` (yalnız ürün uçları) | Evet | Tek değer, Guid (D), boş değil | 400 `LEGAL_ENTITY_CONTEXT_REQUIRED` |
| `X-Legal-Entity-Id` (yalnız ürün uçları) | Evet | Kiracıda var ve etkin | 404 `LEGAL_ENTITY_CONTEXT_NOT_REFERENCEABLE` (başka kiracınınki de aynı) |
| Kapsam (`Enforced` kiracı, ürün okuması) | — | K-6 | 403 `LEGAL_ENTITY_SCOPE_FORBIDDEN` |
| Gövde, sorgu dizgesi | — | Sözleşmenin bugünkü kuralları | Sözleşme kodları (400, 413, 404, 503) |

**401 / 403 cevabı ve ret nedeni (F-19, tek mekanizma):**
- **Ret işareti:** reddeden bileşen nedeni `HttpContext.Items[TrustedReferenceConsumerRefusal.Key]`'e tek bir numaralandırma değeri olarak yazar (`Token` · `Allowlist` · `Tenant` · `LegalEntity` · `Scope` · `Contract`): şemanın `OnAuthenticationFailed` / `OnTokenValidated` başarısızlığı → `Token`; yetki işleyicisi `context.Fail()`'den önce → `Allowlist` ya da `Tenant`; tüzel kişi filtresi → `LegalEntity`; servis kapsam sağlayıcısı → `Scope`. Başka taşıma yolu (claim, başlık, istisna iletisi) kullanılmaz.
- **Okuyanlar:** `OnForbidden` 403 gövdesinin kodunu işaretten seçer (`Allowlist` → `SERVICE_CONSUMER_NOT_ALLOWED`, `Tenant` → `SERVICE_CONSUMER_NOT_ALLOWED`; işaret yoksa da `SERVICE_CONSUMER_NOT_ALLOWED`); günlük ara katmanı (§15) ret nedeni sınıfını işaretten yazar, işaret yoksa durum kodundan `contract`.
- **Hata ayrıntısı sızmaz:** şema `IncludeErrorDetails = false`; `OnChallenge` gövdeyi kendisi yazar ve `context.HandleResponse()` çağırır (çerçevenin varsayılan meydan okuması çalışmaz). `WWW-Authenticate` tam olarak: jeton yoksa `Bearer`, jeton geçersizse `Bearer error="invalid_token"` — **`error_description` ve `error_uri` hiç yok**.
- **Gövde:** `{ "code": "...", "correlationId": "..." }`, `application/problem+json`; başka alan yok. Kodlar makine içindir; kullanıcı metni çağıranın yerelleştirilmiş iletisidir. Ret nedeninin ayrıntısı yalnız günlükte, değer olmadan.

## 13. Failure Path to Verify

Aksi yazılmadıkça istek geçerli `X-Tenant-Id` taşır.

| Durum | Beklenen |
|---|---|
| Kullanıcı jetonu (`mdm.product-master.read` var) iç uçta | 401 `SERVICE_TOKEN_INVALID` |
| Kullanıcının `platform_admin` jetonu iç uçta | 401 `SERVICE_TOKEN_INVALID` (`PermissionAuthorizationHandler` iç ilkede yok) |
| Servis jetonu kullanıcı ucunda | 401 (bugünkü varsayılan şema reddeder) |
| Başka hedef kitle (`TRUSTED_REFERENCE_DATA_CONSUMER`, `TRUSTED_WORKFLOW_CONSUMER`) | 401 |
| Yanlış issuer · yanlış anahtar · HS256 · süresi geçmiş · `exp ≠ nbf + 300` · fazla claim (ör. `permission`) · iki `tenant_id` · pencere sonrası önceki anahtar | 401 |
| İzin listesinde olmayan servis (`Diten.MDM`) ya da doğru servis adı + yanlış `sub` | 403 `SERVICE_CONSUMER_NOT_ALLOWED` |
| İzinli servis, kapalı uç grubu | 403 `SERVICE_CONSUMER_NOT_ALLOWED` |
| Jeton A, `X-Tenant-Id` B | 400 "Tenant mismatch"; B verisi okunmaz |
| Jeton A, başlıksız | Jetonun kiracısı (A) |
| Geçersiz / kullanıcı jetonu **ve** `X-Tenant-Id` yok | 400 "Missing Tenant" (kiracı ara katmanı yetkilendirmeden önce, G-2) |
| Jeton A, B kiracısının tüzel kişisi `X-Legal-Entity-Id`'de | 404 `LEGAL_ENTITY_CONTEXT_NOT_REFERENCEABLE` |
| Jeton A, `lookup-validation` B kiracısının tüzel kişisi | 404 (bugünkü biçim) |
| `validate` / `bulk-read` gövdesinde B kiracısının SKU'su | `notFound` listesi |
| `X-Legal-Entity-Id` yok / bozuk / iki değer · pasif tüzel kişi | 400 `LEGAL_ENTITY_CONTEXT_REQUIRED` · 404 `LEGAL_ENTITY_CONTEXT_NOT_REFERENCEABLE` |
| `Enforced` kiracı, ürün okuması | 403 `LEGAL_ENTITY_SCOPE_FORBIDDEN`; malzeme kalemi okuması kullanıcı yoluyla aynı; Platform çağrılmaz |
| `Enabled=false`, başlıklı istek | 404 (rota yok); başlıksız 400 "Missing Tenant" |
| `Enabled=true`, açık anahtar eksik / özel anahtar / < 2048 bit | Açılış durur (adlı hata, değer yazılmaz) |
| Mongo erişilemez / kapsam kaydı okunamaz | Sözleşmenin bugünkü 503 kodları |
| Kullanıcı yolunda `X-Legal-Entity-Id` | Bugünkü gibi yok sayılır (G-9) |
| Aynı jetonun 300 sn içinde ikinci kullanımı | Kabul (K-12) |

## 14. Authorization Convention

```text
Policy:     [Authorize(Policy = "TrustedReferenceConsumer:{Grup}")]   // yalnız iç denetleyicilerde
Çözüm:      Ad "Permission:" ile başlamaz → PermissionPolicyProvider:17-19 → DefaultAuthorizationPolicyProvider →
            Program.cs'te AddAuthorization(o => o.AddPolicy(...)) ile kayıtlı ilke (yalnız Enabled=true)
İlke:       AuthenticationSchemes = ["MdmTrustedReferenceConsumer"] (tam bu, başka şema yok)
            Requirements = [DenyAnonymousAuthorizationRequirement, TrustedReferenceConsumerRequirement(Grup)]
            PermissionRequirement YOK
Permission: YOK — izin anahtarı üretilmez, [HasPermission] iç uçlarda kullanılmaz (K-4)
Grup:       ProductMasterValidate | ProductMasterSearch | LegalEntityReference (K-7)
Actor type: service (actor_type=service); kimlik = (service_name, sub), adlar §7 D-1
Scope:      Tenant (tenant_id, zorunlu) + ürün uçlarında tek tüzel kişi bağlamı (K-6)
Kullanıcı:  /api/product-master/* ve /api/legal-entities/* değişmez: [Authorize] + [HasPermission(...)], tenant_user
```

- **Neden izin claim'i değil (K-4).**
- **Neden `Permission:` öneki değil:** önekli ad sağlayıcıda şemasız bir `PermissionRequirement` ilkesine dönüşür (G-3b); varsayılan kullanıcı şeması ve `platform_admin` geçişi (G-3) devreye girerdi. AC-21 çözülen ilkenin şemasını ve gereksinim türlerini ölçer.
- **Kayıtsız ad:** çerçeve hata verir (500), sessizce geçmez; AC-21 bunu da kapatır.
- Manifest, katalog ve Auth izin eşitlemesi değişmez. PKS-001: yeni anahtar yok.

## 15. Audited Events

Paketin yazma komutu **yok**: dört iç uç yalnız okur ve mevcut sorguları gönderir. AUD-001 tablosu satırsızdır.

| Komut | Olay | Nesne | Yol | Önce / sonra | İstisna |
|---|---|---|---|---|---|
| — (yazma komutu yok) | — | — | — | — | — |

**Güvenlik izi (denetim kaydı değil):**
- **Jeton verilişi** Auth'ta denetlenir; kayıt yazılamazsa jeton verilmez (K2; G-13).
- **MDM günlük satırı (F-12):** yazan bileşen `TrustedReferenceConsumerAuthenticationMiddleware` (katman: `Diten.MdmService.Infrastructure/Middleware`, hatta `UseTenantResolution`'dan önce). `await next()` çevresindeki `try/finally`'de, cevap durum koduyla **her** iç yol isteği için tam bir satır yazar — başarı, 400 (kiracı ara katmanı, tüzel kişi filtresi), 401 (şema), 403 (işleyici, kapsam), 404, 413, 5xx ve yakalanmamış istisna (500 olarak) dahil. Olay `mdm.trusted-consumer.request`; alanlar `serviceName`, `sub`, `tenantId` (jetondan, doğrulanmışsa), uç grubu, `legalEntityId` (varsa), durum kodu, ret nedeni sınıfı (`token` · `allowlist` · `tenant` · `legal-entity` · `scope` · `contract`; `HttpContext.Items` ret işaretinden, §12), `correlationId`. Günlükçü kategorisi `Diten.MdmService.TrustedReferenceConsumer`; 2xx `Information`, diğerleri `Warning`. Jeton, `Authorization` başlığı, gövde, gizli değer yazılmaz. `Enabled=false` iken bileşen kayıtlı değildir, satır yazılmaz.
- **Kaydın denetimi** çağıranda kalır (K-9).

## 16. Gateway / API Routing Decision

Karar: Gateway değişikliği **gereksiz**.

- Kullanıcı yolu: Web (5001) → Gateway (5000) → `/api/product-master/{everything}` (G-21) ve `/api/legal-entities/*` → MDM 5059; değişmez.
- Servis yolu: çağıran → MDM 5059 doğrudan, `/api/internal/v1/...` (K-8). İç yüzey gateway'e kapalıdır; `No_route_opens_the_internal_surface` (`/api/internal/anything` dahil) bunu sabitler (G-22).
- `ocelot.json` korumalı; integration-agent görevi yok. DL-1 kabulünde gateway testi yeşil kalır (AC-13).

## 17. Acceptance Criteria

Aksi yazılmadıkça istekler geçerli `X-Tenant-Id` taşır; adlar §7 D-1.

- [ ] AC-1 (zorunlu) — DL-1: **`Preparation` kipteki kiracıda** izin listesindeki istemcinin geçerli servis jetonuyla `POST /api/internal/v1/product-master/validate` ve `.../skus/bulk-read` 200; cevap, aynı gövdeyle kullanıcı ucunun cevabıyla bayt düzeyinde aynı (yalnız `correlationId` hariç). `Enforced` kiracıdaki davranış AC-8'dedir.
- [ ] AC-2 (zorunlu) — DL-1: §7 D-1 İstemci 3'ün jetonuyla `GET /api/internal/v1/product-master/stockable-items` 200 (`Preparation` kiracı); İstemci 1 ve İstemci 2 ile 403 `SERVICE_CONSUMER_NOT_ALLOWED` (K-7).
- [ ] AC-3 (zorunlu) — DL-1: `GET /api/internal/v1/legal-entities/{id}/lookup-validation` §7 D-1 İstemci 1 ve İstemci 2 ile kiracının etkin tüzel kişisi için 200, bilinmeyen / pasif / başka kiracınınki için 404; İstemci 3 ile 403 (K-7).
- [ ] AC-4 (zorunlu) — DL-1: §13'teki her jeton kusuru (yanlış hedef kitle, issuer, anahtar, algoritma, süre, `exp ≠ nbf + 300`, fazla / eksik / çift claim, `actor_type ≠ service`, penceresi geçmiş önceki anahtar) 401 `SERVICE_TOKEN_INVALID`; sorgu çalışmaz.
- [ ] AC-5 (zorunlu) — DL-1: izin listesinde olmayan servis adı ve doğru servis adı + yanlış `sub` 403 `SERVICE_CONSUMER_NOT_ALLOWED`.
- [ ] AC-6 (zorunlu) — DL-1: A kiracısı jetonu + `X-Tenant-Id` B → 400 "Tenant mismatch"; B'nin hiçbir verisi cevaba girmez; başlıksız istek jetonun kiracısını kullanır.
- [ ] AC-7 (zorunlu) — DL-1: başka kiracının tüzel kişisi `X-Legal-Entity-Id`'de ve var olmayan tüzel kişi aynı 404 `LEGAL_ENTITY_CONTEXT_NOT_REFERENCEABLE`; başlık yok / bozuk / çift 400 `LEGAL_ENTITY_CONTEXT_REQUIRED`.
- [ ] AC-8 (zorunlu) — DL-1: **`Enforced` kiracıda**, geçerli servis jetonu, `X-Tenant-Id` ve kiracının etkin tüzel kişisi `X-Legal-Entity-Id`'de iken istek biçimine göre:
  - `POST .../validate` gövdesinde en az bir **kalem dışı** kimlik (GSKU / LSKU / Bitmiş Ürün ya da Global Ürün) → 403 `LEGAL_ENTITY_SCOPE_FORBIDDEN`;
  - `POST .../skus/bulk-read` `skuIds` içinde en az bir kalem dışı kimlik → 403 `LEGAL_ENTITY_SCOPE_FORBIDDEN`;
  - `GET .../stockable-items` `skuLevel` ve `materialType` olmadan ya da `skuLevel` ≠ `Item` (handler'ın `itemsOnly = false` dalı, `ProductMasterQueryHandler.cs:177`) → 403 `LEGAL_ENTITY_SCOPE_FORBIDDEN`;
  - **yalnız kalem içeren** istekler — kalem kimliğinden oluşan `validate` / `bulk-read` gövdesi ve `stockable-items?skuLevel=Item` ya da `materialType` dolu (`itemsOnly = true`) — 200 ve cevap kullanıcı yolunun aynı istekteki cevabıyla aynı (`ProductMasterS4HttpTests.cs:826-842`, `S4_FIX1_B1_Item_reads_do_not_ask_the_product_scope`).
  Kod, kullanıcı yolunun BL-592 kapısındaki retle aynıdır (`ProductMasterS4HttpTests.cs:844-860` eşlemesi); Platform kapsam istemcisi **hiç çağrılmaz** (test çifti çağrı sayısı 0); servis yolu aynı kiracıda kullanıcı yolunun reddettiği hiçbir ürünü döndürmez.
- [ ] AC-9 (zorunlu) — DL-1: kullanıcı jetonu (izinli) dört iç uçta 401; servis jetonu `/api/product-master/*` ve `/api/legal-entities/*` uçlarında 401.
- [ ] AC-10 (zorunlu) — DL-1: kullanıcı yolu değişmez — `git diff` `ProductMasterController.cs`, `LegalEntitiesController.cs`, `TenantResolutionMiddleware.cs`, `PermissionAuthorizationHandler.cs`, `PermissionPolicyProvider.cs`, `PlatformTrustedLegalEntityScopeProviderClient.cs` için boş; `ProductMasterS4HttpTests`, `LegalEntitiesControllerPermissionTests`, `TrustedLegalEntityScopeDelegatedTokenForwardingTests` değişmeden yeşil, **hem `Enabled=false` hem `Enabled=true`** barındırıcıda; kullanıcı yolunda `X-Legal-Entity-Id` iki kipte de yok sayılır (`TrustedReferenceConsumerHttpTests.User_path_ignores_the_legal_entity_header_when_enabled`).
- [ ] AC-11 (zorunlu) — DL-1: `Enabled=false` iken geçerli servis jetonu + geçerli `X-Tenant-Id` ile dört iç rota 404; aynı istek `X-Tenant-Id`'siz 400 "Missing Tenant". `Enabled=true` + eksik / özel / < 2048 bit anahtar açılışı adlı hatayla durdurur (değer yazılmaz).
- [ ] AC-12 (zorunlu) — DL-1: iç ürün uçlarında 64 KB üstü gövde 413 `RequestTooLarge`, bozuk gövde sözleşmenin 400'ü — kullanıcı ucuyla aynı kod.
- [ ] AC-13 (zorunlu) — DL-1: `JwtClockSkewGuardTests`, `TenantContradictionSiteGuardTests` (değişmeden), `Mod0290Fu04ProductMasterRouteCoverageTests` yeşil; MDM test takımı yeşil.
- [ ] AC-14 (zorunlu) — DL-1: pakette `.cshtml`, JS, resx, manifest ya da izin anahtarı değişikliği yok; yeni MediatR tipi yok.
- [ ] AC-15 (zorunlu) — DL-1: §15'teki her durum sınıfı (2xx, 400, 401, 403, 404, 413, 500) için iç yol isteği tam bir `mdm.trusted-consumer.request` satırı üretir; satırda jeton dizgesi ve gövde işareti 0 kez geçer.
- [ ] AC-16 (zorunlu) — DL-1: §18 sabotajlarının her biri adlı testte kırmızı, geri alınca yeşil; `git status --porcelain` boş.
- [ ] AC-17 (zorunlu) — DL-2: pilot ortamda Auth'un **gerçek** verdiği jetonla (elle üretilmiş değil), geçerli `X-Tenant-Id` ile, §7 D-1 İstemci 1 ve İstemci 2 için AC-1 (pilot kiracı `Preparation` ise) ve AC-3 yeşil; jetonun `sub`'ı izin listesindeki sabitle aynı; pilot kiracının kapsam kipi ölçülür ve kayda yazılır.
- [ ] AC-18 (zorunlu) — DL-2: pilot kiracıda `mdm.product-master.read` ve `mdm.legal-entities.read` **olmayan** gerçek kullanıcı, çağıranın kaydını (BOM ya da sevkiyat) yazabilir — çağıran kulesinin ölçümü; MDM tarafı iç uç günlüğüyle doğrulanır.
- [ ] AC-19 (zorunlu) — DL-2: geri dönüş provası: `Enabled=false` + yeniden başlatma sonrası geçerli servis jetonu ve `X-Tenant-Id` ile iç rotalar 404 (başlıksız 400 "Missing Tenant"), çağıran fail-closed 503, sıfır yazım; `Enabled=true` ile geri gelir.
- [ ] AC-20 (zorunlu) — DL-1: `Enabled=false` barındırıcının DI kapsayıcısında `TrustedReferenceConsumer*`, `TrustedConsumer*`, `ActorAwareLegalEntityScopeProvider` tiplerinden hiçbiri kayıtlı değil; `ITrustedLegalEntityScopeProvider` `PlatformTrustedLegalEntityScopeProviderClient`'a çözülür; `IAuthenticationSchemeProvider` `MdmTrustedReferenceConsumer`'ı bilmez; `IAuthorizationMiddlewareResultHandler` çerçevenin varsayılanıdır; `ApplicationPartManager.PopulateFeature(ControllerFeature)` sonucunda `InternalProductMasterController` ve `InternalLegalEntitiesController` **yok**, `TrustedReferenceConsumerControllerFeatureProvider` `FeatureProviders` listesinde **var**; `EndpointDataSource`'ta `/api/internal/v1/product-master` ya da `/api/internal/v1/legal-entities` ile başlayan rota yok. `Enabled=true` barındırıcıda iki denetleyici ve dört rota var (`TrustedReferenceConsumerCompositionTests`).
- [ ] AC-21 (zorunlu) — DL-1: `Enabled=true` barındırıcıda `IAuthorizationPolicyProvider.GetPolicyAsync("TrustedReferenceConsumer:{Grup}")` üç grubun her biri için null değil; `AuthenticationSchemes` tam `["MdmTrustedReferenceConsumer"]`; gereksinimler `DenyAnonymousAuthorizationRequirement` + `TrustedReferenceConsumerRequirement`, `PermissionRequirement` yok; kullanıcının `platform_admin` jetonu dört iç uçta 401 (`TrustedReferenceConsumerHttpTests.A_platform_admin_user_token_is_refused_on_every_internal_endpoint`).
- [ ] AC-22 (zorunlu) — DL-1: `CompositionRootGuardTests` (`EveryControllerConstructorParameter_IsResolvableFromTheProductionContainer`, `EveryOptionalDitenDependency_IsRegisteredInTheProductionContainer`; `:41-52`) **değişmeden ve `Enabled=false` varsayılanıyla** yeşil — iki iç denetleyici yansımayla taranır (`:88-90`) ve kurucuları yalnız her zaman kayıtlı hizmetlere bağlıdır; yeni tiplerde isteğe bağlı `Diten.*` kurucu parametresi yok.
- [ ] AC-23 (zorunlu) — DL-1: geçersiz jetonla 401 cevabında `WWW-Authenticate` tam `Bearer error="invalid_token"`, jetonsuz istekte tam `Bearer`; hiçbir 401 / 403 cevabında `error_description` ya da `error_uri` yok ve gövde yalnız `code` + `correlationId` taşır; izin listesi retinde 403 gövde kodu `SERVICE_CONSUMER_NOT_ALLOWED` ve günlük satırının ret nedeni `allowlist`, kiracı eşitsizliği retinde günlük `tenant`, jeton retinde `token`, tüzel kişi retinde `legal-entity`, kapsam retinde `scope` (`TrustedReferenceConsumerHttpTests.Refusal_reasons_reach_the_body_and_the_log_line`, `...Challenges_carry_no_error_description`).

## 18. Test Expectations

Üretim koduyla, gerçek MDM barındırıcısı ve gerçek Mongo (`MdmTestMongo`, test başına kendi `mongod`'u) ile. DL-1'de jetonlar testte üretilen RSA 2048 anahtarıyla, Auth'un claim biçimi birebir (`ServiceIdentityTokenIssuer.cs:45-56`) taklit edilerek imzalanır — Auth bu paketin Repo Scope'unda olmadığı için; gerçek Auth jetonu DL-2'de (AC-17). Test çifti yalnız Platform kapsam istemcisi için (çağrı sayacı).

| Test | Ölçer |
|---|---|
| `TrustedReferenceConsumerHttpTests` (yeni, Api.Tests) | AC-1…AC-12, AC-15, AC-21 (HTTP), AC-23 |
| `TrustedReferenceConsumerCompositionTests` (yeni, Api.Tests) | AC-20 (kayıt, özellik, rota), AC-21 (ilke çözümü) |
| `CompositionRootGuardTests` (mevcut, değişmez) | AC-22 |
| `TrustedReferenceConsumerTokenContractTests` (yeni) | Claim kümesi, zaman, algoritma, issuer, anahtar döndürme penceresi |
| `TrustedReferenceConsumerAllowlistTests` (yeni) | İzin listesi K-7 ile birebir; `sub` sabitleri `ServiceClientIdentityIds` algoritmasıyla yeniden hesaplanınca aynı |
| `TrustedReferenceConsumerAuthorizationHandlerTests` (yeni) | İşleyici tek başına: kullanıcı kimliği (kimlik doğrulama türü farklı) reddedilir; `tenant_id ≠ TenantContext` reddedilir |
| Mevcut: `ProductMasterS4HttpTests`, `LegalEntitiesControllerPermissionTests`, `TrustedLegalEntityScopeDelegatedTokenForwardingTests`, `JwtClockSkewGuardTests`, `TenantContradictionSiteGuardTests`, `Mod0290Fu04ProductMasterRouteCoverageTests` | AC-10, AC-13 — değişmeden yeşil |

**Sabotajlar** (her biri adlı testte kırmızı, geri alınca yeşil):

| # | Sabotaj | Kırmızı olan test |
|---|---|---|
| 1 | `ValidAudience` denetimini kaldır | `TrustedReferenceConsumerTokenContractTests.A_token_for_another_audience_is_refused` (AC-4) |
| 2 | İzin listesini "her servis adı geçer" yap | `TrustedReferenceConsumerHttpTests.A_service_outside_the_allowlist_is_forbidden` (AC-5), `...A_closed_endpoint_group_is_forbidden_for_an_allowed_client` (AC-2) |
| 3 | `sub` sabitlemesini kaldır | `TrustedReferenceConsumerHttpTests.The_right_service_name_with_the_wrong_sub_is_forbidden` (AC-5) |
| 4 | Hat adımını kaldır | `TrustedReferenceConsumerHttpTests.A_token_for_tenant_A_with_header_B_is_a_tenant_mismatch` (AC-6) |
| 5 | İşleyicideki `tenant_id == TenantContext` denetimini kaldır | `TrustedReferenceConsumerAuthorizationHandlerTests.A_token_tenant_other_than_the_context_tenant_fails` |
| 6 | İç ilkeye kullanıcı şemasını ekle | `TrustedReferenceConsumerHttpTests.A_user_token_is_refused_on_every_internal_endpoint` (AC-9) |
| 7 | Servis şemasını `ProductMasterController`'a ekle | `TrustedReferenceConsumerHttpTests.A_service_token_is_refused_on_the_user_endpoints` (AC-9) + AC-10 diff |
| 8 | Tüzel kişi depo doğrulamasını atla | `TrustedReferenceConsumerHttpTests.Another_tenants_legal_entity_in_the_header_is_not_found` (AC-7) |
| 9 | Servis sağlayıcısı `Enforced`'ta başlıktaki tüzel kişiyi aday döndürsün | `TrustedReferenceConsumerHttpTests.An_enforced_tenant_refuses_product_reads_like_the_user_path` (AC-8) |
| 10 | Seçici kullanıcı ilkesinde başlığı okusun | `TrustedReferenceConsumerHttpTests.User_path_ignores_the_legal_entity_header_when_enabled` (AC-10) |
| 11 | Tam claim sayısı denetimini kaldır | `TrustedReferenceConsumerTokenContractTests.A_token_with_an_extra_permission_claim_is_refused` (AC-4) |
| 12 | `exp == nbf + 300` denetimini kaldır | `TrustedReferenceConsumerTokenContractTests.A_token_living_longer_than_300_seconds_is_refused` (AC-4) |
| 13 | `actor_type == service` denetimini kaldır | `TrustedReferenceConsumerTokenContractTests.A_token_whose_actor_is_not_service_is_refused` (AC-4) |
| 14 | `Enabled=false`'ta denetleyicileri yine eşle | `TrustedReferenceConsumerHttpTests.Disabled_internal_routes_are_not_found` (AC-11) |
| 15 | Günlük satırına `Authorization` başlığını ekle | `TrustedReferenceConsumerHttpTests.The_request_log_line_holds_no_token_or_body` (AC-15) |
| 16 | İlke adını `Permission:` önekiyle kaydet ya da `AddAuthenticationSchemes`'i kaldır | `TrustedReferenceConsumerCompositionTests.Each_internal_policy_names_only_the_service_scheme_and_requirement` (AC-21) |
| 17 | Sabotaj 16 + hat adımını kaldır | `TrustedReferenceConsumerHttpTests.A_platform_admin_user_token_is_refused_on_every_internal_endpoint` (AC-21) |
| 18 | `PreviousValidUntilUtc` denetimini kaldır | `TrustedReferenceConsumerTokenContractTests.A_previous_key_token_is_refused_after_its_window` (AC-4) |
| 19 | `ValidateIssuer`'ı kapat | `TrustedReferenceConsumerTokenContractTests.A_token_from_another_issuer_is_refused` (AC-4) |
| 20 | Kapsam seçicisini ya da şemayı `Enabled` denetiminin dışına taşı | `TrustedReferenceConsumerCompositionTests.Nothing_new_is_registered_when_disabled` (AC-20) |
| 21 | `TrustedReferenceConsumerControllerFeatureProvider`'ı ekleme ya da kapalıyken bir denetleyiciyi çıkarmasın | `TrustedReferenceConsumerCompositionTests.Internal_controllers_are_not_in_the_feature_when_disabled` (AC-20) |
| 22 | Bir iç denetleyici kurucusuna yalnız açıkken kayıtlı bir hizmet (ör. `TrustedReferenceConsumerAllowlist`) ekle | `CompositionRootGuardTests.EveryControllerConstructorParameter_IsResolvableFromTheProductionContainer` (AC-22) |
| 23 | Şemada `IncludeErrorDetails = true` ya da `OnChallenge`'dan `HandleResponse()`'u kaldır | `TrustedReferenceConsumerHttpTests.Challenges_carry_no_error_description` (AC-23) |
| 24 | Yetki işleyicisi ret işaretini yazmasın | `TrustedReferenceConsumerHttpTests.Refusal_reasons_reach_the_body_and_the_log_line` (AC-23) |

Derleme: `dotnet build` MDM çözümü ve gateway testleri; MDM testleri CI'da (`.github/workflows/service-tests.yml`). Tarayıcı / RESX / DataTable doğrulayıcısı uygulanmaz.

## 19. Page Help (UXH-001)

Sayfa yok; yardım metni ve tur yok ("tur yok").

## 20. Ready-for-dev Checklist

- [x] DCP-002 kimlik kapısı (2026-11-30) ve keşif (mükerrer yok)
- [x] Golden Reference okundu; karar `none` gerekçeli (K-11); künye `service`, `shell`, `golden_reference`, `entity_base` dolu
- [x] Layout & Shell Contract: `shell: none` (§9)
- [x] Backend File Convention: yeni MediatR tipi yok
- [x] Frontend File Contract: yok
- [x] Validation Rules her başlık / claim için
- [x] Failure Path (çift kiracı, eksik başlık, yetkisiz servis, kullanıcı jetonu, anahtar kapalı)
- [x] Authorization Convention (ilke çözümü, aktör, izin anahtarı yok gerekçesi)
- [x] Gateway kararı: gereksiz
- [x] Audited Events: yazma komutu yok; güvenlik izi ve yazan bileşen
- [x] Teslim dilimleri, kanıt seviyesi, plan sütunları
- [x] S-1 karar kaydı bağlandı (`mdm-service-consumer-split-owner-decision-01.md`)
- [x] İnceleme turu 1 (DÜZELT) bulguları F-1…F-13 işlendi
- [x] İnceleme turu 2 (KOŞULLU) bulguları F-14…F-19 işlendi
- [ ] **Ad eşleşmesi:** MOD-0033-FU03 onaylı sürümünün adları §7 D-1 ile birebir (kule) — onay satırından önce
- [ ] Bağımsız inceleme (yeni sürüm) ve onay satırı (kule)
- [ ] AK-9: `target`, onaylayan, ikinci kişi — TBD
- [ ] DL-2 önkoşulu: FU03 DL-1 ve pilot istemci beyanları (`AllowedAudience` açık) pilot ortamda dağıtılmış ve doğrulanmış

## 21. Implementation Notes

- **N-1 Hat sırası.** `app.UseAuthentication(); if (enabled) app.UseWhen(İçYol, b => b.UseMiddleware<TrustedReferenceConsumerAuthenticationMiddleware>()); app.UseTenantResolution(); app.UseAuthorization();` — `İçYol` yalnız `/api/internal/v1/product-master` ve `/api/internal/v1/legal-entities` (`StartsWithSegments`, büyük-küçük harf duyarsız). Ara katman `AuthenticateAsync("MdmTrustedReferenceConsumer")` sonucunu `HttpContext.User`'a yazar; başarısızsa boş ilke. Ara katman `X-Tenant-Id` ya da `tenant_id` okumaz (F-13).
- **N-2 Kimlik doğrulama türü.** `TokenValidationParameters.AuthenticationType = "MdmTrustedReferenceConsumer"`, `MapInboundClaims = false`; işleyici ve kapsam seçicisi servis ilkesini bu türle tanır (claim içeriğiyle değil). `ProductIdentityActorContext` ham `sub`'ı okur (G-10).
- **N-3 Kapsam.** `ActorAwareLegalEntityScopeProvider` (yalnız açıkken): servis ilkesi → `TrustedConsumerLegalEntityScopeProvider`, DL-1'de her zaman `Fail(403, "LEGAL_ENTITY_SCOPE_FORBIDDEN")` (guard yalnız `Enforced` kipte sağlayıcıya sorar, G-7; `Preparation` kipte çağrılmaz); kullanıcı ilkesi → bugünkü `PlatformTrustedLegalEntityScopeProviderClient`. **401 değil 403:** sağlayıcının 401'i sözleşmede 503 `PRODUCT_MASTER_UNAVAILABLE`'a eşlenir (`ProductMasterS4HttpTests.cs:844-851`) ve kesinti gibi görünürdü. Cephe değişmez. AK-10 gelince sağlayıcı başlıktaki tüzel kişiyle Platform'a servis kimliğiyle sorar; çağıranlar değişmez.
- **N-4 `sub` sabitleri** §7 D-1; Auth derlemesine başvuru yok; test algoritmayı yeniden hesaplar.
- **N-5 Sözleşme.** İç uçlar aynı `product-master-bundle` şemasını konuşur; yeni olanlar sunucu adresi, güvenlik şeması ve dört aktarım kodu (`SERVICE_TOKEN_INVALID`, `SERVICE_CONSUMER_NOT_ALLOWED`, `LEGAL_ENTITY_CONTEXT_REQUIRED`, `LEGAL_ENTITY_CONTEXT_NOT_REFERENCEABLE`). Sözleşme dosyasına yazımı AK-5.
- **N-6 Platform deseni farkı.** Platform alıcısı `service_name`'i tek sabite bağlar (`Diten.MDM`, G-15 `:309`); MDM alıcısı izin listesine bağlar. Tam claim, zaman, anahtar kuralları ve `MapInboundClaims = false` birebir aynı.
- **N-7 SAP / Oracle karşılaştırması.** SAP: iletişim kullanıcısı + OAuth istemci kimlik bilgisi, kapsam iletişim düzenlemesinde uç bazında; Oracle Fusion: OAuth istemci kimlik bilgisi, kapsam istemci başına. Burada: Auth istemci kimlik bilgisi, hedef kitle alıcı başına, uç düzeyi yetki alıcıdaki izin listesinde — SAP'nin iletişim düzenlemesine yakın. Fark: kiracı izni Auth'ta ayrı kayıt.
- **N-8 Plan.** Plan satırı verilmedi; dilim sütunlarında `plan kimliği yok` / `plan satırı yok`. Kaynaklar: S-1, BL-652 kaydı, FU04 §3 / §14 / §15 planı, tarih kaydı A-3.
- **N-9 Ölçüm tabanı.** §0.2 `8954c1b6c` üzerinde salt okuma; derleme ve koşu yok. DL-1 prompt'u satırları yeniden ölçer.
- Dilim tablosu `## 24. Teslim dilimleri` altında (`scripts/pack_approval.py` `SLICE_HEADING`).
- Kurallar: `module-pack-standard.md`, `erp-architecture.md`, `response-envelope.md`, `routes.md`, `multi-tenancy`, `security-jwt`, `permission-key-standard.md`, `audit-trail-standard.md`, `handler-design.md`.

## 22. Follow-up Items

| # | Konu | Sahip | Regresyon riski |
|---|---|---|---|
| F-1 | Sözleşme dosyasına iç sunucu ve dört aktarım kodu (AK-5) | MDM | 🟢 |
| F-2 | Çağıran işleri: Manufacturing (BOM ürün + tüzel kişi doğrulaması iç yola), SupplyChain (BL-652 Seçenek 2), GOAL (taslak doğrulama) | İlgili kuleler | 🟡 yapılmazsa BL-652 ara durumu (rol ataması) sürer |
| F-3 | BL-652 XMC-001 soruları; ara durum (rol ataması) Seçenek 2 pilotta doğrulanana kadar kalır | Kule | 🟡 erken kaldırılırsa SupplyChain kayıtları 503 |
| F-4 | Başka sözleşme okumaları servis yoluna gerekirse: uç + izin listesi satırı, yeni dilim ve yeni onay | MDM | 🟢 |
| F-5 | Geliştirme kurulum betiğinin MDM `TrustedReferenceConsumer` bölümünü ve çağıran gizli değerlerini yazması | CT altyapısı | 🟡 yoksa yerel DL-2 provası elle |
| F-6 | `module-implementation-status.md` satırı, kod gelince | Kule | 🟢 |
| F-7 | Bütün kiracılar için kiracı izni (AK-2) | Auth kulesi | 🟡 yalnız beyanlı kiracılar çalışır |
| F-8 | AK-10 Platform servis kimliği kapsam sorusu; gelince N-3 sağlayıcısı değişir, AC-8 yeniden yazılır (yeni dilim, yeni onay) | Platform + MDM | 🟡 gelmezse `Enforced` kiracıda servis yolu ürün okumalarında 403 |

## 23. Canlı sıra ve geri dönüş

**Kanıt.** DL-1: E4 (gerçek Mongo, kiracı ve tüzel kişi bağlamı, ret yolları, günlük; yerel). DL-2: E5 (Auth + MDM + çağıran, pilot ortam, yeniden başlatma sonrası).

**Sıra:**
1. **MDM DL-1** birleştirilir ve dağıtılır, `Enabled=false` — yeni hizmet kaydı yok, davranış değişmez (AC-11, AC-20). Auth'u beklemez; ancak paket onayı §7 D-1 ad eşleşmesini bekler.
2. **Auth FU03 DL-1** (politika çiftleri) pilot ortamda dağıtılır ve doğrulanır. **Önce bu:** istemci beyanı politika çiftinden önce yazılırsa Auth açılışta durur (G-13b).
3. **Auth FU03 DL-2** (ortam sahibi): pilot istemci beyanları + pilot kiracı izinleri. Doğrulama: §7 D-1 İstemci 1 pilot kiracı için jeton alır (200), başka hedef kitle ister (403), izinsiz kiracı ister (403).
4. **MDM yapılandırması (pilot):** `TrustedReferenceConsumer` açık anahtar + issuer + `Enabled=true`; MDM yeniden başlatılır; anahtar hatalıysa açılış durur (adlı). **Auth istemcileri pilot ortamda doğrulanmadan `Enabled=true` yapılmaz.**
5. **Çağıranlar (kendi işleri, F-2):** pilot kiracıda kip `ServiceToken`.
6. **DL-2 ölçümü:** AC-17, AC-18, AC-19; yeniden başlatma sonrası tekrar.
7. Canlı ortam: 2–6 aynı sırayla. Ara durum rol atamaları (BL-652) kiracı yöneticisinin işidir; bu paket kaldırmaz.

**DL-2 canlı kontrol listesi:**
- [ ] FU03 onaylı sürümündeki adlar §7 D-1 ile aynı (son kontrol)
- [ ] Her beyanlı istemcide `AllowedAudience` **açıkça** §7 D-1 hedef kitlesi (boş değil); istemci kodları ortamlar arasında birebir aynı
- [ ] MDM izin listesi, FU03 onaylı çiftlerinin birebir alt kümesi (§7 D-1 "Eşleşme" tanımı)
- [ ] Gerçek jetonun `sub`'ı izin listesindeki sabitle aynı
- [ ] Pilot kiracının ürün kapsam kipi ölçüldü (`Preparation` → ürün okumaları 200; `Enforced` → 403, AK-10)
- [ ] MDM `TrustedReferenceConsumer:Issuer` ve açık anahtarı Platform'unkiyle aynı
- [ ] MDM 5059'a çağıran sunucularından erişim
- [ ] Geri dönüş provası (AC-19)

**Geri dönüş (kademeli):**
- Tek çağıran sorunlu → Auth'ta o istemci `IsRevoked` ya da çağıranın kipi `UserToken`.
- MDM tarafı → `Enabled=false` + yeniden başlatma: yeni hizmetler kaydolmaz, iç rotalar 404, çağıranlar fail-closed 503 ve sıfır yazım, ardından çağıranlar `UserToken` kipine döner (BL-652 ara durumu).
- Anahtar döndürme → `Previous*` alanları süreli.
- Veri göçü ve kalıcı durum yok.

**Platform bağlantıları:** menü, Ctrl+K, manifest, dil, yetkisiz yüz, sayfa yardımı — uygulanmaz (ekran yok). Gateway — değişmez. Denetim — §15. Rol verimi — değişmez.

## 24. Teslim dilimleri

| dilim | ad | kapsadığı bölümler | gerekli kanıt seviyesi | plan yetenek kimliği | plan MVP |
|---|---|---|---|---|---|
| DL-1 | MDM servis jetonu alıcısı: şema, iç yol adımı ve günlük, izin listesi, kiracı ve tüzel kişi bağlamı, BL-592 eşitliği, dört iç uç, anahtar kapalı doğar (arka uç) | Owned Objects, Entity Fields, Repo Scope, Runtime Constraints, Backend File Convention, Validation Rules, Failure Path to Verify, Authorization Convention, Audited Events, Gateway / API Routing Decision, Acceptance Criteria, Test Expectations, Implementation Notes | E4 | plan kimliği yok | plan satırı yok |
| DL-2 | Ortam etkinleştirmesi ve uçtan uca ölçüm: Auth FU03 istemcileriyle gerçek jeton, pilot kiracıda çağıranlarla, geri dönüş provası | Dependencies, Runtime Constraints, Acceptance Criteria, Canlı sıra ve geri dönüş | E5 | plan kimliği yok | plan satırı yok |

DL-1 çekirdektir; DL-2 DL-1'e ve dış bağımlılıklara (§7 D-1…D-4) dayanır.

## 25. Açık kararlar

| # | Karar | Kim | Durum |
|---|---|---|---|
| AK-1 | Hedef kitle adı (§7 D-1) | Auth sahibi | **Taslak teyidi geldi** (FU03 `84fcc654f`); FU03 onaylanınca son kontrol — onay satırının önkoşulu |
| AK-2 | İstemcilerin kiracı izinlerinin bütün kiracılara verilişi — BL-652 açık sorusu 3 | Auth sahibi + sahip | **Açık** — pilot için elle beyan yeter |
| AK-3 | GOAL: bu depoda yok, portu AGENTS.md §3'te yok; ağ konumu, `stockable-items` ihtiyacı. **§7 D-1 İstemci 3 çifti GOAL bağlanana kadar kullanılmaz** (Auth politika çifti olabilir; istemci beyanı ve kiracı izni GOAL bağlanınca). Erişemiyorsa iç yüzey gateway'e açılmaz, ayrı karar | GOAL sahibi + sahip | **Açık** |
| AK-4 | Temsilci kullanıcı yok (K-9) — BL-652 açık sorusu 2 | Sahip | **Öneri** |
| AK-5 | Sözleşme dosyasına iç sunucu ve aktarım kodlarının yazımı: `PRODUCT-MASTER 1.1.0 FROZEN` (2026-12-02) sonrası v1.2 (BL-584), öncesi v1.1 taslağı | Kule + stok ekibi | **Açık** — DL-1'i durdurmaz |
| AK-6 | BL-652 Seçenek 2'nin şimdi zamanlanması: 2026-10-21 "sonra, acil değil"; S-1 aktarılmış söz — kule bunu zamanlama olarak **okur**, ama bu çıkarımdır | Sahip (kendi sözü) | **Açık** |
| AK-7 | Auth ve MDM sahiplerinin XMC-001 izni ve Auth işini kimin yapacağı — BL-652 açık sorusu 1 | Sahip + Auth sahibi | **Kısmen:** Auth kulesi FU03'ü yazıyor (sahip kararı A, Auth kulesi notu); onay açık |
| AK-8 | Platform'un `MdmLegalEntityShortCodeReader` doğrudan çağrısı (G-17) | Platform sahibi | **Kapsam dışı** |
| AK-9 | `target` tarihi, onaylayan, ikinci kişi | Kule | **Açık: TBD** |
| AK-10 | **`Enforced` kiracıda servis yolunun ürün cevabı:** öneri — Platform kapsam çözümlemesine servis kimliğiyle (istemci + tüzel kişi + izin anahtarı) soru, BL-592 çift listesi aynen uygulanır (Platform değişikliği, Platform sahibi, XMC-001). Elenen: MDM içinde Platform listesinin aynası (iki yerde kayan liste). O gelene kadar K-6 (403) | Platform sahibi + sahip | **Açık** — DL-1'i durdurmaz; `Enforced` pilot kiracıda ürün okumaları 403 |
| AK-11 | **Procurement istemcisi** (MOD-0140 DL-7) aynı hedef kitle altında 4. istemci mi. Önerilen adlar: kod `svc-procurement` → servis adı `Diten.Procurement` (Auth kulesi düzeltmesi 2026-11-30: jeton servis adı ailesi `Diten.<Alan>`; `Diten.ProcurementService` denetim kaynağı adıdır, ayrı şey; FU03 taslağı satır 86 ile aynı). FU03'te D-5 olarak açık. Kabul edilirse: §7 D-1 ad sözleşmesine satır, K-7 tablosuna sütun, izin listesine satır, FU03 politika çifti; yeni paket revizyonu ve yeni onay. Kabul edilmeden FU03'e eklenirse bu paketin onayını durdurmaz, MDM'de 403 kalır (§7 D-1 "Eşleşme") | Sahip + Auth kulesi + Procurement kulesi | **Açık** |
