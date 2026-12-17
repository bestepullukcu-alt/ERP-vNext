---
id: MOD-0033-FU05
name: Platform Legal Entity Name MDM Reference Client
domain: platform-shared-services
service: Diten.AuthService
shell: none
golden_reference: none
entity_base: GlobalEntityBase
status: ready-for-dev
owner: auth-owner
branch: chore/ct/auth-ct-01
started: 2026-12-17
target: "Onay satırı main'e girdikten sonra ölçülür"
form_field_count: 0
parent_module: MOD-0033
consumers: MOD-0024-FU02 (Diten.Platform, DL-6 şirket adı okuyucusu) / alıcı Diten.MdmService (MDM iç bağlantı işi)
---

# MOD-0033-FU05 — Platform Legal Entity Name MDM Reference Client (rev 1)

> **ONAY YOK — KOD İZNİ YOK.** Künyeye `ready-for-dev` yazıldı, çünkü onay aracı `status: draft` künyeli sürüme yazılan
> onay satırını kod izni saymaz (S-49; FU04 rev 3.2 notu). Bu sürüm hiçbir kodu yetkilendirmez. Kod için hepsi gerekir:
> 1. bağımsız inceleme (CT-APR-02; yazandan ayrı, ipucusuz, salt okunur) ve `execution/approvals/reviews.tsv` satırı;
> 2. **güvenlik incelemesi** (security-agent) bu sürümün tehdit modeline ("Tehdit modeli" bölümü), açık ENGEL yok;
> 3. kayıt satırı `MOD-0033-FU05` main'de (K-1), onay satırından önce;
> 4. sahibin (Auth sahibi) bu sürüme «onayla» sözü ve bu sürümün sha256'sına bağlı CT-APR-01 onay satırı main'de;
> 5. istem (prompt), kapı ve işçi başlatma sözü.
>
> Bu metin hiçbir kimlik bilgisini, sırrı, kiracı iznini (grant), yapılandırmayı, veri değişikliğini, servis başlatmayı,
> push'u ya da PR'ı yetkilendirmez.
>
> **Dayanak (aktarılan).** 2026-12-17'de CT · Destek, Ali'ye (Auth sahibi) şu soruyu sordu: "G1 (Ek A) Platform mevcut MDM
> okuyucu listesine yalnız tüzel kişi adı için eklenir (Auth sahibi sözü — Ali)". Cevap: «Üçü de önerin gibi». Bu söz yön
> verir; **paket onayı değildir**. Sözün depoda karar kaydı yok (`git grep -n "Üçü de önerin gibi" -- docs execution` →
> bu dalda (HEAD `27eea69e0`; `origin/main`'de değil) yalnız onay dosyasının 172. satırı, başka bir paketin, MOD-0018-FU27'nin satırı; 12-17 karar kaydı
> `ct-owner-decisions-2026-12-17-01.md` (`eb0224d3e`) G1'i içermiyor). Kayıt K-5'tir.
>
> **İhtiyacın kaynağı (ölçüldü, `d024b600d`).** MOD-0024-FU02 r15 karar 2 (a): Platform şirket adını MDM'den kendi hizmet
> kimliğiyle okur, kullanıcıya ek yetki gerekmez (`MOD-0024-FU02-task-request-screen.md:188`). Aynı satır: "**Auth sahibinin
> sözü hâlâ gerekli:** … Auth'ta yeni izinli eşleşme gerekir … istemci eklemek kendi onayı olan kod değişikliğidir (`:27-28`);
> güvenlik incelemesi gerekir. Sıra: Auth sözü → MDM iç bağlantı işi → DL-6". Ölçüt 36 (`:162`): `LegalEntityName` Platform'un
> şirket adı okuyucusundan hizmet kimliğiyle ve çağıranın kiracısıyla gelir; kullanıcı jetonu MDM'ye iletilmez. Karar kaydı
> `docs/records/decisions/2026-12/mod0024-fu02-owner-decisions-2026-12-17-01.md:17-22` (aynı commit) Auth sözünü açık bırakır
> (`:41`). DL-6 (`:182`) bu pakete ve MDM iç bağlantı işine bağlıdır. MOD-0024-FU02 bu dalda yok; `git show d024b600d:…`
> ile okundu.
>
> **DCP-002 kanıtı.** Paket yazarı 2026-12-17'de koştu:
> `python3 .antigravity/scripts/verify_module_id.py . --check-id MOD-0033-FU05 --name "Platform Legal Entity Name MDM Reference Client" --parent MOD-0033`
> → `OK  MOD-0033-FU05: proven against Blueprint/registry.` (çıkış 0). Keşif:
> `--discover "platform legal entity name mdm service identity"` → çıkış 3 ("inceleme gerekli"), `rapor-sha256
> 055ef28d05e063aefaa8c1a1d06797af91905cb2228592605f8a22c237d20a3e`, HEAD `27eea69e0`. Bulguların okunuşu: `sor` MOD-0220
> (tüzel kişi kaydının sahibi) = **üretici** (MDM tüzel kişi verisi), mükerrer değil; `sor` MOD-0289 = sözcük eşleşmesi
> (banka); registry MOD-0018-FU21/FU22, MOD-0290-FU03, MOD-0220-FU01, MOD-0362-FU03 = tüzel kişi kapsamı ya da kısa kod
> işleri, hizmet kimliği eşleşmesi değil; paketler MDM-027, CAND-CAP-0008-FU03 aynı neden; gateway `legal-entities`/`mdm` →
> 5059 = alıcı servis; görevler Q363…Q486, TRM-14 = MVP-6 tüzel kişi ve kısa kod işleri. Hiçbiri `Diten.Platform` ×
> `TRUSTED_MDM_REFERENCE_CONSUMER` eşleşmesini yapmıyor. Aracın kendi `EKSİK` satırları: itilmemiş dallar ve commit
> edilmemiş işler görülmedi. Kayıtta `MOD-0033-FU05` satırı yok (`grep -n "MOD-0033-FU05" execution/registries/module-id-registry.md` → 0; K-1).
>
> **Golden Reference kararı.** Slim de Compact da değil. Yalnız arka uç güvenlik politikası; sayfa, DataTable, form, rota
> yok. `shell: none`, `golden_reference: none`, `form_field_count: 0`, liste olmadığı için `data_mode` yok (FU03, FU04 gibi).
>
> **Ölçüm tabanı.** HEAD `27eea69e0` (dal `chore/ct/auth-ct-01`), `origin/main` `b33340d11`
> (`git rev-list --left-right --count HEAD...origin/main` → `23 0`). `git diff --stat b33340d11 HEAD -- services/Diten.AuthService
> services/Diten.Platform services/Diten.MdmService` → boş: buradaki her kod atfı main ile aynıdır. Her `dosya:satır` numaralı
> okuma ya da `grep -n` ile okundu. Hiçbir şey derlenmedi, koşulmadı. **(aktarılan)** işaretli metin ölçülmedi.

## Module Summary

FU02, AuthService'e kısa ömürlü (300 s), RS256, tek kiracılı, tek hedef kitleli hizmet jetonu verdi. FU03 kapalı
`(service_name, audience)` çift tablosunu kurdu ve MDM'yi alıcı yapan ilk hedef kitleyi, `TRUSTED_MDM_REFERENCE_CONSUMER`'ı
açtı; FU04 tedarikçi uygunluğu için bir çift ekledi. İkisi de main'de (`1c8d19cd2` `origin/main`'in atası). Bugünkü tablo
yedi çifttir (`services/Diten.AuthService/src/Diten.AuthService.Application/Features/ServiceIdentityTokens/ServiceIdentityTokenAudiencePolicy.cs:30-37`):

| # | `service_name` | `audience` |
|---|---|---|
| 1–3 | `Diten.MDM` | `TRUSTED_AUDIT_SOURCE_INGEST`, `TRUSTED_WORKFLOW_CONSUMER`, `TRUSTED_REFERENCE_DATA_CONSUMER` |
| 4 | `Diten.Manufacturing` | `TRUSTED_MDM_REFERENCE_CONSUMER` |
| 5 | `Diten.SupplyChain` | `TRUSTED_MDM_REFERENCE_CONSUMER` |
| 6 | `Diten.GOAL` | `TRUSTED_MDM_REFERENCE_CONSUMER` |
| 7 | `Diten.SupplyChain` | `TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER` |

**FU05 tek bir çift ekler:** (`Diten.Platform`, `TRUSTED_MDM_REFERENCE_CONSUMER`). Yeni hedef kitle yok; Platform mevcut MDM
okuyucu listesine dördüncü istemci olarak girer (G1). Politika dosyasının kendi notu bunun ayrı onaylı bir kod değişikliği
olduğunu söyler (`:26-29`: "Adding a client is a code change with its own approval (MOD-0033-FU03 D-5)").

| İstemci kodu (K-2) | `service_name` | `AllowedAudience` |
|---|---|---|
| `svc-platform` | `Diten.Platform` | `TRUSTED_MDM_REFERENCE_CONSUMER` |

Neden: Platform bugün MDM'yi yalnız kullanıcının kendi jetonuyla çağırır; örnek
`services/Diten.Platform/src/Diten.Platform.Infrastructure/Services/Mdm/MdmLegalEntityShortCodeReader.cs:52-58`
(`Authorization` başlığını kullanıcı isteğinden kopyalar). MDM'nin tüzel kişi okuma uçlarının hepsi
`[HasPermission("mdm.legal-entities.read")]` ister (`services/Diten.MdmService/src/Diten.MdmService.Api/Controllers/LegalEntitiesController.cs:27`,
`:35`, `:43`, `:51`). MOD-0024-FU02 karar 2 (a) "kullanıcıya ek yetki yok" der; bu yüzden Platform'un kendi kimliği gerekir.

**Tek dilim: DL-1** (bir üretim dosyası). Kimliğin ve kiracı izninin ortamlara girişi kod değildir; "İşletim adımı İA-1"
bölümünde yazılıdır ve dilim sayılmaz.

**Bugün etkisizdir (inert).** FU03'teki `Diten.GOAL` çifti gibi (FU03 pack `:236-237`: "inert until a `svc-goal` identity and
grant exist"): (1) hiçbir ortamda `svc-platform` kimliği ve izni yoktur, bu yüzden çift jeton üretmez; (2) MDM'de bu jetonu
kabul eden iç uç yoktur (`git grep -l -E "TRUSTED_MDM_REFERENCE_CONSUMER|TrustedReferenceConsumer" -- services/Diten.MdmService`
→ 0 dosya; MOD-0290-FU08 kodu main'de değil); (3) Platform'da jeton isteyen istemci yoktur (MOD-0024-FU02 DL-6'nın işi).
Çift, MDM iç bağlantı işi ve DL-6 teslim edilene dek hiçbir veriye erişim açmaz.

## Ownership and Boundaries

- **MOD-0033 (Auth)** çifti, hedef kitle listesini, istemci kimliği ve kiracı izni modelini ve jeton verişini sahiplenir
  (FU02 §2; FU03 §2; FU04 §2). FU05'i MOD-0033 adına Auth sahibi onaylar (FU03 D-2, FU04 K-6 emsali).
- **MDM (MDM iç bağlantı işi; MDM sahibi)** alıcıyı sahiplenir: şema, iç uç, uç grubu başına `(service_name, sub)` izin
  listesi, kiracı ve tüzel kişi denetimleri, her cevap. Desen MOD-0290-FU08 K-4 ve K-7'dir
  (`execution/domains/master-data-management/module-packs/MOD-0290-FU08-product-master-service-consumer-access.md:106`,
  `:116-124`). **"Yalnız tüzel kişi adı" sınırı burada konur, Auth'ta değil** (Runtime Constraints). Bu paket MDM'nin hiçbir
  dosyasına dokunmaz (XMC-001).
- **Platform (MOD-0024-FU02 DL-6)** istemciyi sahiplenir: jeton sağlayıcı, kiracı başına önbellek, MDM çağrısı, hata eşleme,
  Platform tarafı sır yapılandırması. Bu paketin dışındadır.
- **Bir hedef kitle = bir alıcı (FU03 `:104-110`).** `TRUSTED_MDM_REFERENCE_CONSUMER`'ın alıcısı yalnız MDM'dir. Platform bu
  hedef kitlenin alıcısı **değildir** ve olmayacaktır: Platform'un dört şeması tek tam hedef kitleye ve `service_name =
  Diten.MDM`'e bağlıdır (`services/Diten.Platform/src/Diten.Platform.API/Security/TrustedServiceTokenValidationExtensions.cs:17-30`,
  `:224-225`, `:309`, `:331-332`). Platform'un kendisi için jeton alması anlamsızdır ve reddedilir (AC-2).
- **Platform başka hiçbir hedef kitleyi alamaz:** denetim (`TRUSTED_AUDIT_SOURCE_INGEST`), iş akışı (`TRUSTED_WORKFLOW_CONSUMER`),
  referans verisi (`TRUSTED_REFERENCE_DATA_CONSUMER`), tedarikçi uygunluğu (`TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER`). İlk
  üçünün alıcısı Platform'un kendisidir; dördüncüsünün alıcısı Satın Alma'dır.

## Owned Objects

- **Bir izinli çift**: (`Diten.Platform`, `TRUSTED_MDM_REFERENCE_CONSUMER`).
- **Bir hizmet adı sabiti**: `PlatformServiceName = "Diten.Platform"`, mevcut sabitlerin yanında (`:5-9`).
- Yeni hedef kitle, varlık, koleksiyon, dizin, uç, **izin anahtarı**, komut ya da yapılandırma modeli yok.
- İşletim verisi, **kod değil** (İA-1): bir `ServiceClientIdentity` (`svc-platform`), hizmet verdiği her kiracı için bir
  `ServiceClientTenantGrant`, ortam başına kimlik bilgisi.

**Ad, ölçüldü.** Hizmet adı ailesi `Diten.<Alan>`'dır (`:5-9`: `Diten.MDM`, `Diten.Manufacturing`, `Diten.SupplyChain`,
`Diten.GOAL`). Servis klasörünün adı da `Diten.Platform`'dur (`AGENTS.md:58`). `"Diten.Platform"` dizgesi depoda başka
yerlerde etiket olarak geçer (örnek `services/Diten.Building.Blocks/src/Diten.BuildingBlocks.BackgroundJobs/BackgroundJobSchedulerOptions.cs:9`),
ama hiçbiri hizmet kimliği değeri değildir; jetondaki `service_name` yalnız kalıcı kimlikten gelir
(`IssueServiceIdentityTokenHandler.cs:91` → `ServiceIdentityTokenIssuer.cs:49`), başka bir bileşen onu enjekte edemez.

## Entity Fields

Değişmez. `ServiceClientIdentity : GlobalEntityBase` **bir** `ServiceName` ve **bir** `AllowedAudience` taşır
(`services/Diten.AuthService/src/Diten.AuthService.Domain/Entities/ServiceClientIdentity.cs:3-7`). `GlobalEntityBase`
gerekçesi (FU02'den, değişmedi): hizmet istemcisi kiracıya ait bir iş kaydı değil, bütün kiracılara hizmet edebilen bir
birinci taraf servis kimliğidir; kiracı sınırı ayrı `ServiceClientTenantGrant : EntityBase` satırındadır
(`ServiceClientTenantGrant.cs:3-7`; benzersiz dizin `ux_service_client_grant_tenant_client_audience_active`,
`services/Diten.AuthService/src/Diten.AuthService.Persistence/Configurations/MongoDbIndexConfigurations.cs:240`).

**Açık hedef kitle.** Boş `AllowedAudience` `TRUSTED_AUDIT_SOURCE_INGEST`'e çözülür (`ServiceIdentityTokenAudiencePolicy.cs:39-45`).
`svc-platform` `AllowedAudience = TRUSTED_MDM_REFERENCE_CONSUMER`'ı açıkça taşır. Eksik değer zararsızdır: kayıt defteri
reddeder (`ServiceClientRegistryValidator.cs:36`); kalıcı boş değer denetim hedef kitlesine çözülür, bu da istenen hedef
kitleye eşit değildir (`IssueServiceIdentityTokenHandler.cs:78`) ve `Diten.Platform` için tabloda yoktur (AC-6). Göç ya da
geri doldurma yok.

## Repo Scope

### DL-1 — Auth çift politikası (çekirdek, tek dilim)

Üretim, tek dosya:

- `services/Diten.AuthService/src/Diten.AuthService.Application/Features/ServiceIdentityTokens/ServiceIdentityTokenAudiencePolicy.cs`
  — `PlatformServiceName` sabiti ve `IsPair(serviceName, audience, PlatformServiceName, TrustedMdmReferenceConsumer)` satırı.

Testler (var olan dosyalar genişler; FU04'ün dokunduğu dokuz test dosyası, `git show --stat 1c8d19cd2`):

- `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/ServiceIdentityTokens/ServiceIdentityTokenAudiencePolicyTests.cs`
- `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/ServiceIdentityTokens/ServiceIdentityTokenHandlerTests.cs`
- `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/ServiceIdentityTokens/ServiceIdentityTokenIssueTests.cs`
- `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/ServiceIdentityTokens/ServiceIdentityTokenSecurityContractTests.cs`
- `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/ServiceIdentityTokens/ServiceIdentityTokenMongoTests.cs`
- `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/ServiceIdentityTokens/ServiceClientOperationalProvisioningRunnerTests.cs`
- `services/Diten.AuthService/tests/Diten.AuthService.ServiceClientRegistry.Tests/ServiceClientRegistryValidationTests.cs`
- `services/Diten.AuthService/tests/Diten.AuthService.ServiceClientRegistry.Tests/ServiceClientRegistryReconcilerTests.cs`
- `services/Diten.AuthService/tests/Diten.AuthService.ServiceClientRegistry.Tests/ServiceIdentityTokenAuditMongoTests.cs`

Politikanın çağıranları davranışı onun üzerinden değiştirir ve **düzenlenmez** (`git grep -n "ServiceIdentityTokenAudiencePolicy\."
-- services/Diten.AuthService/src` → dokuz çağrı): istek doğrulayıcısı (`IssueServiceIdentityTokenValidator.cs:14`), işleyici
(`IssueServiceIdentityTokenHandler.cs:71`, `:77`), imzalayıcı
(`services/Diten.AuthService/src/Diten.AuthService.Infrastructure/Services/ServiceIdentityTokenIssuer.cs:27`), kayıt doğrulayıcısı
ve uzlaştırıcısı (`ServiceClientRegistryValidator.cs:41`, `:43`; `ServiceClientRegistryReconciler.cs:127`), işletim servisi
(`ServiceClientOperationalProvisioningService.cs:184`, `:235`). Bir test bunlardan birinin değişmesi gerektiğini gösterirse dilim
durur, kapsam yeniden onaya gider.

### İA-1 — İşletim adımı (dilim değil, depo değişikliği yok)

Bölüm "İşletim adımı İA-1: `svc-platform`". Depo dosyası yok.

## Protected Paths

DL-1'de sayılmayan her yol. Yakın oldukları için adıyla: **bütün `services/Diten.Platform/**`** (DL-6 istemcisi ve
`TrustedServiceTokenValidationExtensions.cs` dahil), **bütün `services/Diten.MdmService/**`** (MDM iç bağlantı işi),
ManufacturingService, SupplyChainService, ProcurementService, Gateway ve `gateway/Diten.ApiGateway/ocelot.json`
(yalnız integration-agent), frontend, her `appsettings*.json` ve `appsettings.Development.local.json`, sır depoları,
`scripts/dev/setup-service-trust.sh`, `services/Diten.AuthService/tools/**` (geliştirme güven kurulumu yalnız `Diten.MDM` /
`TRUSTED_WORKFLOW_CONSUMER` bildirir, `DevTrustBootstrapCommand.cs:27-28`; genişletilmez), kayıt uzlaştırıcısı ve işletim kodu,
işleyici, ayrıştırıcı, denetleyici ve imzalayıcı, insan jetonu `TokenService` ve `JwtSettings.Secret`, `.antigravity/**`,
`execution/approvals/approvals.tsv`, `execution/approvals/reviews.tsv`, `execution/registries/module-id-registry.md` (K-1 ayrı
değişiklik), `docs/records/**`, ve MOD-0033, MOD-0033-FU02, FU03, FU04, MOD-0290-FU08, MOD-0024-FU02 paketleri. Doğrudan Mongo
yazımı yok; FU02 Bölüm F'nin bugünkü hali dışında açılışta otomatik kayıt yok.

## Dependencies

- **MOD-0033-FU02** (imzalayıcı, kimlik/izin modeli, Bölüm F kayıt defteri, Bölüm E döndürme), **FU03 DL-1** (kapalı tablo)
  ve **FU04 DL-1**: main'de, değişmeden kullanılır.
- **Aynı politika dosyasındaki öteki paketler (FU04 K-4 kuralı).** `git grep -l -E "ServiceIdentityTokenAudiencePolicy|IsAllowedPair"
  -- execution docs ':!docs/records'` şunları listeler: MOD-0262-FU01, MOD-0012-FU01 (ve `WP-0012-FU01-DL2-resolve-contract.md`),
  MOD-0040-FU02, PKG-A taslakları, MOD-0126, MOD-0290, MOD-0290-FU08 ve MOD-0033 ailesi. Bunların planladığı değişikliklerin
  hiçbiri Auth kodunda yok (tablo yedi çift, Module Summary); durumları bu pakette tek tek yeniden ölçülmedi (FU04 "Order"
  tablosu). FU03 D-5 (`svc-procurement`) da aynı dosyaya bir çift ekleyecek. **Kural:** main'de bu dosyaya bir seferde bir
  değişiklik; FU05 DL-1 dalı bir önceki birleşmeden sonra main'den kesilir; paralel dal yok. AC-1 ve AC-9 sabit sayıya değil,
  dalın main ile birleşme tabanına bakar; bu yüzden hangisi önce birleşirse birleşsin ölçülebilir.
- **Auth içinde sıra.** DL-1 kodu, İA-1 bildirgesinden önce o ortama dağıtılır; yoksa kayıt doğrulayıcısı Auth açılışını
  durdurur (`ServiceClientRegistryValidator.cs:43-44`).
- **MDM iç bağlantı işi (MDM sahibi; XMC-001).** Bu paket ona dokunmaz. Bu paketin "yalnız ad" vaadi o işin kabul ölçütüne
  bağlıdır (Runtime Constraints). MOD-0024-FU02 karar kaydı MDM sahibi onayını içerir (`mod0024-fu02-owner-decisions-2026-12-17-01.md:16`);
  işin paketi ya da kaydı bu dalda bulunamadı.
- **MOD-0024-FU02 DL-6 (Platform istemcisi).** Bu paketin dışında; MDM iç bağlantı işinden sonra gelir (`:182`, `:188`).
- **Denetim.** Auth defteri jeton verişini kayıtlı istisna olarak tutar (`tests/architecture/audit-ledger/Diten.AuthService.md:28`; FU03 ve FU04 bunu `:26` diye atıfladı, satır kaydı,
  İ5); yeni iz gerekmez (Audited Events). Engel değil.

## Runtime Constraints

Jeton sözleşmesi FU02'den değişmez: `POST /api/internal/v1/auth/service-tokens/issue`; başlıklar `X-Service-Client-Id`,
`X-Service-Client-Secret`; gövde yalnız `tenantId` ve `audience`; `kid` ile RS256; tam olarak `iss`, `aud`, `sub` (kimlik id),
`actor_type=service`, `service_name`, **bir** `tenant_id`, `jti`, `iat`, `nbf`, `exp` (`ServiceIdentityTokenIssuer.cs:47-54`);
ömür 300 s (`:14`); yenileme yok; jeton başına bir kiracı ve bir hedef kitle. Tüzel kişi claim'i yok.

DL-1 politikası:

- İzinli çiftler kapalı, ordinal, tam bir tablodur: DL-1 dalının main ile birleşme tabanındaki tablo, değişmeden, artı
  (`Diten.Platform`, `TRUSTED_MDM_REFERENCE_CONSUMER`). Hedef kitle listesi değişmez (+0 −0).
- **Tek yön.** Çift, Platform'un **MDM için** jeton almasına izin verir. `Diten.Platform` başka hiçbir hedef kitleyi alamaz;
  `Diten.MDM` `TRUSTED_MDM_REFERENCE_CONSUMER`'ı hâlâ alamaz (alıcı kendine jeton almaz).
- Joker, önek eşleşmesi, büyük/küçük harf katlama ya da yapılandırmayla genişleme yok (`:57-59` `StringComparison.Ordinal`).
  `diten.platform`, `DITEN.PLATFORM`, `Diten.Platform ` ve `Diten.PlatformService`, `Diten.Platform.API` gibi önek/sonek
  biçimleri reddedilir (AC-3).
- **SEC-001 sapması, gerekçesiyle (FU04 F-8 ile aynı).** `.antigravity/rules/security-jwt.md:14` Audience gibi değerlerin
  kodda sabit tutulmamasını ister. Çift tablosu ve hizmet adı bilerek derleme zamanı sabitidir: (1) imzalayıcının **güven
  sınırıdır**, doğrulayıcının bağlantı ayarı değil; yapılandırma bir çift ekleyebilseydi bir ortam dosyası kod incelemesi,
  onay satırı ve sabotaj testi olmadan kimin hangi jetonu alacağını genişletirdi; (2) kayıt doğrulayıcısı bildirgeyi açılışta
  bu kapalı listeye göre denetler (`ServiceClientRegistryValidator.cs:41-44`), yazım hatası jeton vermez, Auth'u durdurur;
  (3) sabitte sır yok. Yapılandırmada kalanlar: imzalayıcı, imza anahtarı, anahtar kimliği (`ServiceIdentityTokenIssuer.cs:30-32`),
  istemci bildirgeleri ve izinler (FU02 F.1).

**"Yalnız tüzel kişi adı" sınırı Auth'ta değildir (onay kartına bilgi satırı).**

> **Bilgi (onay kartı):** Bu paket Platform'a yalnız "MDM'ye giden jetonu alabilir" hakkını verir. Platform'un MDM'de
> **hangi veriyi** okuyabileceğini MDM'nin istemci izin listesi belirler (MOD-0290-FU08 deseni: uç grubu × istemci, varsayılan
> 403, `MOD-0290-FU08-…md:106`, `:116-124`; FU03 `:116`). "Yalnız tüzel kişi adı" o listenin ve MDM iç bağlantı işinin kabul
> ölçütüdür. O iş main'e girmeden bu paket "yalnız ad" vaadini veremez.

Neden Auth sınırlayamaz (ölçüldü): hedef kitle alıcıyı adlandırır, ucu değil (FU03 §3: "per-endpoint limits live in FU08's
allow list"; FU08 K-2 `:104`); jeton izin claim'i taşımaz ve taşıyamaz (tam on claim, `ServiceIdentityTokenIssuer.cs:47-54`);
alıcı fazla claim'i reddeder (FU08 K-4 `:106`). MDM iç bağlantı işi için **bu paketin beklediği kabul ölçütleri** (MDM
pakete yazar; bu paket yazmaz, XMC-001): (a) `Diten.Platform` / `FromClientCode("svc-platform")` yalnız ad okuma uç grubunda
✔, bütün öteki iç uç gruplarında (bugünkü FU08 tasarımında `ProductMasterValidate`, `ProductMasterSearch`,
`LegalEntityReference`) — (403), her biri için negatif test; (b) ad ucu yalnız istenen kimlikler için "bulundu (ad, arşivli
dahil)" ya da "bulunamadı" döner, başka alan döndürmez (MOD-0024-FU02 `:188`); (c) jetonun kiracısı yetkilidir, başka
kiracının kimliği "bulunamadı"dır (FU08 K-5 `:107`).

Güvenlik: ham sır ve jeton hiçbir zaman saklanmaz, günlüğe, denetim satırına, hata iletisine, test çıktısına ya da rapora
yazılmaz; Auth yalnız kimlik bilgisi özeti saklar. Kimlik bilgisi, sır ve izinler yalnız sahibin işletim adımlarıdır (İA-1).
Oluşturan, döndüren, iptal eden ya da izin veren kod eklenmez.

Kiracı yalıtımı: jeton başına bir `tenant_id`, kalıcı `(kiracı, kimlik, hedef kitle)` izni bulunduktan sonra konur
(`IssueServiceIdentityTokenHandler.cs:84-89`, `:91`).

**Kiracılar arası 403, 404 değil — kayıtlı istisna (FU04 F-9 ile aynı).** `multi-tenancy.md:54` kiracılar arası erişimde
404 ister. Jeton ucunda izni olmayan kiracı isteği 403 döner (`:84-89`), FU02'den değişmeden. Gerekçe: uç kiracıya ait kayıt
okumaz, `tenantId` istemcinin istediği kapsamdır, kaynak kimliği değil; yabancı, bilinmeyen ve kapalı izinli kiracıya aynı
403 döner (varlık kâhini değil); çağıran kimliği doğrulanmış birinci taraf servistir ve ret denetlenir. FU05 değiştirmez;
AC-5 ölçer.

## Tehdit modeli

Paket onayından önce yazıldı; security-agent bunu inceler (K-4).

Korunan şey: MDM'deki kiracı ana verisi ve Auth'un "hangi servis hangi jetonu alır" sınırı. Saldırgan modeli: (i) Platform
kodunda hata ya da Platform sürecinin ele geçirilmesi (kimlik bilgisi çalınması); (ii) yanlış yapılandırılmış bildirge;
(iii) yanlış birleştirilmiş politika değişikliği.

| # | Tehdit | Bugünkü durum (ölçüldü) | Nasıl kapanır | Kim kapatır |
|---|---|---|---|---|
| T-1 | **Platform bu jetonla MDM'nin başka iç uçlarına ulaşır** (ürün doğrulama, toplu SKU, stoklanabilir kalem araması, tüzel kişi doğrulaması ya da ileride eklenecek iç uçlar) | MDM'de iç alıcı yok (Module Summary, inert). FU08 tasarımı izin listesini uç grubu × `(service_name, sub)` olarak kurar, listede olmayan → 403 (`MOD-0290-FU08-…md:106`, `:116-124`); FU08'de Platform sütunu yok | MDM iç bağlantı işinin ölçüt (a)'sı: Platform yalnız ad grubunda ✔, öteki her grupta 403 ve negatif test. Yeni bir iç uç grubu açıldığında Platform sütunu varsayılan "—"dur; eklemek MDM paket revizyonu + MDM sahibi onayıdır (FU08 `:124` deseni). **Auth bunu kapatamaz**; bu paket o ölçütü bağımlılık olarak yazar | MDM sahibi (MDM işi) |
| T-2 | Platform jetonu MDM'nin **kullanıcı yolu** uçlarına (`api/legal-entities…`, yazma uçları dahil) sunulur | MDM kullanıcı şeması HS256 simetrik anahtar ve insan JWT'sinin `ValidAudience`'ı ile doğrular (`services/Diten.MdmService/src/Diten.MdmService.Api/Program.cs:413-423`); RS256 hizmet jetonu, `aud = TRUSTED_MDM_REFERENCE_CONSUMER` ile hem imzada hem hedef kitlede düşer | Değişiklik gerekmez; MDM işi bu şemayı genişletmemeli (FU08 K-10 tek yol) | MDM sahibi |
| T-3 | Jeton başka alıcıya sunulur (Platform'un kendisi, Satın Alma) | Platform: tam hedef kitle + `service_name = Diten.MDM` (`TrustedServiceTokenValidationExtensions.cs:17-30`, `:224-225`, `:309`, `:331-332`) → iki kez düşer. Satın Alma alıcısı yalnız `TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER` kabul edecek (FU04 §2) | Bir hedef kitle = bir alıcı; FU05 yeni hedef kitle açmaz | — (var olan) |
| T-4 | Platform başka bir hedef kitle alır (denetim, iş akışı, referans verisi, tedarikçi uygunluğu) ve Platform'un kendi alıcılarına ya da Satın Alma'ya gider | Tablo Platform'a hiçbir çift vermiyor | Kapalı tablo + işleyici eşitlik denetimi + imzalayıcı + kayıt + işletim denetimi (AC-1, AC-2, AC-7, AC-8) | Auth (bu paket) |
| T-5 | Büyük/küçük harf ya da önek oyunu (`diten.platform`, `Diten.PlatformService`) | Ordinal tam eşleşme (`:57-59`) | AC-3, sabotajlı | Auth (bu paket) |
| T-6 | **Kiracılar arası sızma:** Platform bütün kiracılara hizmet eder; birçok kiracı için izni olan Platform, A kiracısına hizmet ederken B için jeton isteyebilir. Auth bunu ayırt edemez: B için izin varsa B jetonu verir | Bugün izin yok | (1) İzin sayısı en azda tutulur: kiracı başına liste, yalnız pilot kiracı (K-3); (2) Platform istemcisi kiracıyı yalnız `ITenantContext`'ten alır ve kiracı parametresi kaldırılınca kırmızıya dönen test (MOD-0024-FU02 ölçüt 36, `:162`); (3) MDM jetonun kiracısını yetkili sayar, başka kiracının kimliği "bulunamadı" (ölçüt (c)) | DL-6 (Platform), MDM işi, Auth sahibi (K-3) |
| T-7 | **Kimlik bilgisi çalınması:** Platform en yetkili servistir | Sır yalnız Platform'un sır deposunda; jeton 300 s; döndürme FU02 Bölüm E (Development'ta işletim koşucusu, İA-1) | Patlama yarıçapı = MDM izin listesinin Platform'a verdiği uç grupları × izinli kiracılar. T-1 (a) ve T-6 (1) bu yarıçapı "yalnız ad, yalnız izinli kiracılar"a indirir. Ham sır repoya, günlüğe ve rapora girmez | Ortam sahibi, MDM işi |
| T-8 | **Platform içinde kapsam kayması:** başka bir Platform özelliği (örn. kısa kod okuyucusu, `MdmLegalEntityShortCodeReader.cs`) aynı `svc-platform` kimliğini MDM'nin başka verisi için kullanmak ister | Auth hangi Platform özelliğinin çağırdığını göremez (jeton istemci başına) | MDM izin listesinde yeni uç grubu = MDM paket revizyonu + MDM sahibi onayı; Platform'da ikinci kullanım = o özelliğin paketinde onay. Bu paket "G1 = yalnız tüzel kişi adı" sözünü kayda geçirir (K-5) | MDM sahibi, Platform paket sahipleri |
| T-9 | Yanlış birleştirilmiş politika (paralel dal, "MDM × her şey" ya da joker geri gelir) | Tablo tam, kapalı | Bir seferde bir değişiklik kuralı (Dependencies) + birleşme tabanına göre tam küme testi (AC-1, AC-9) | Auth (bu paket) |
| T-10 | Bildirge hatası (yanlış hedef kitle, yanlış hizmet adı) | Doğrulayıcı açılışı durdurur, yalnız giriş sırası ve alan adı yazılır, değer yazılmaz (`ServiceClientRegistryValidator.cs:79-81`) | AC-7 | Auth (var olan) |

Kalan risk (kabul edilmesi gereken, sahibin bilgisine): T-1 ve T-6'nın kapanışı Auth dışındadır. Bu paket onaylansa da,
MDM iç bağlantı işi ölçüt (a)–(c) ile main'e girmeden ve DL-6 ölçüt 36 ile kabul edilmeden İA-1 hiçbir ortamda
koşulmamalıdır (K-2 önerisi).

## İşletim adımı İA-1: `svc-platform` (kod değil)

Platform için hizmet kimliği (`svc-platform` → `Diten.Platform`, `TRUSTED_MDM_REFERENCE_CONSUMER`) ve kiracı izni satırları
her ortama ayrı bir işletim adımıyla girer. **Ölçüm, görevdeki varsayımı düzeltir:** kimlik ve izin
`ServiceClientOperationalProvisioningService` ile **oluşturulamaz**. Sınıfın kendi notu: "existing identities only; no grant,
catalog or startup writes" (`services/Diten.AuthService/src/Diten.AuthService.Application/Features/ServiceIdentityTokens/Operational/ServiceClientOperationalProvisioningService.cs:9`);
işlemleri yalnız `read-identity`, `read-grant`, `rotate-credential`'dır (`ServiceClientOperationalProvisioningModels.cs:7-12`).
Oluşturma yolu FU02 F.1 kayıt defteridir.

**Yol, ölçüldü.**

| Ne | Nasıl çalışır | Kanıt |
|---|---|---|
| Oluşturma (kimlik + izin) | Auth yapılandırmasındaki `ServiceClientRegistry:Clients[]` bölümü, **her ortamda** normal Auth açılışında okunur ve bütünüyle doğrulanır; tek hatalı giriş Auth'u yazmadan önce durdurur | `services/Diten.AuthService/src/Diten.AuthService.Api/Services/ServiceIdentityTokens/ServiceClientRegistryStartup.cs:9-16`, `:30-40`; `Program.cs:91`; `ServiceClientRegistryValidator.cs:6-8` |
| Giriş alanları | `ClientCode`, `ServiceName`, `AllowedAudience`, `CredentialHash`, `CredentialVersion`, `Tenants` — ham sır alanı yok; bilinmeyen alan açılışı durdurur | `ServiceClientRegistryStartup.cs:20-28`, `:73-75`; doğrulayıcı `:30-62` |
| Uzlaştırma | Yalnız ekler: eksik kimliği `FromClientCode(ClientCode)` kimliğiyle, eksik izni etkin olarak oluşturur; var olanı değiştirmez; bildirgeyi silmek hiçbir şeyi değiştirmez | `ServiceClientRegistryReconciler.cs:11-18`, `:81` |
| Denetim | Her oluşturmadan **önce** denetim satırı (`auth.service_client.registered`, `auth.service_client.tenant_granted`; aktör `system:service-client-registry`; istemci kodu, hizmet adı, hedef kitle, kiracı — özet yok); denetim yazılamazsa ekleme yok, açılış reddedilir | `ServiceClientRegistryReconciler.cs:20-45` |
| Açılış bildirimleri | Yalnız istemci kodu ve kiracı: "created service client …", "granted service client … for tenant …" | `ServiceClientRegistryReconciler.cs:231-235` |
| Kimlik bilgisi özeti | Çevrimdışı üreteç `services/Diten.AuthService/tools/Diten.AuthService.ServiceClientCredentialGenerator`: ham sır yalnız yeni, sahibe özel bir dosyaya; standart çıktıda yalnız özet ve sürüm | `GeneratorCommand.cs:5-14`, `:22-23`, `:40-60` |
| İşletim koşucusu | `--service-client-operational-run`; tek atımlık süreç, normal Auth'u başlatmaz; **yalnız Development** (`DOTNET_ENVIRONMENT` ve `ASPNETCORE_ENVIRONMENT`); yapılandırma yalnız süreç ortam değişkenlerinden; `ServiceClientOperationalProvisioning` seçenekleri tam bir işlemi önceden yetkilendirir; aktör Platform kiracısında `platform_admin` ve `auth.service-clients.provision` izinli, taze insan jetonu; işletim işareti SHA-256 ile eşleşir | `Program.cs:16-20`; `ServiceClientOperationalBootstrap.cs:12-26`; `DevelopmentServiceClientOperationalProvisioningEligibility.cs:24-48`; `ServiceClientOperationalActorAuthorizer.cs:91-120`, `:142-161`; `DefaultRolePermissionTemplate.cs:19` |
| Koşucunun denetimi | `rotate-credential` işlemi `serviceClientOperationalProvisioningOperations` günlüğüne kanıtla yazılır ve yeni sırrı bir kez devralınan boruya verir; `read-identity` / `read-grant` hiçbir şey yazmaz | `ServiceClientOperationalProvisioningOperationRepository.cs:12`; `ServiceClientOperationalProvisioningService.cs:51-65`, `:128-138`, `:141-156` |
| Kuru çalıştırma | **Bayrak yok**, iki yolda da. Eşdeğeri: doğrulayıcı yazmadan önce durdurur (bildirge için); `read-identity` / `read-grant` salt okur (Development'ta doğrulama için) | yukarıdaki satırlar |

**Adımlar (her ortam için ayrı; kim: ortam sahibi; yerel Development'ta Auth sahibi, canlıda yayın Beste'dedir).**

1. Ön koşul: FU05 DL-1 o ortama dağıtılmış (yoksa açılış durur); MDM iç bağlantı işi ve DL-6 o ortamda var (K-2 önerisi;
   kullanılmayan kimlik bilgisi yararsız açıklıktır, FU04 K-9 gerekçesi).
2. Ortam sahibi üreteci koşar: ham sır sahibe özel dosyaya, özet + sürüm ekrana. Ham sır repoya, sohbete, rapora girmez.
3. Ortam sahibi Auth yapılandırmasına **git dışında** (ortam değişkeni ya da sır deposu; repodaki `appsettings*.json` değil) bir
   giriş ekler: `ClientCode = svc-platform`, `ServiceName = Diten.Platform`, `AllowedAudience = TRUSTED_MDM_REFERENCE_CONSUMER`,
   özet, sürüm, `Tenants = [K-3 kiracıları]`. CT girişin metnini özetsiz hazırlar.
4. Ham sır yalnız Platform'un sır deposuna kurulur (anahtar adları DL-6'nındır; bu paket yazmaz).
5. Auth yeniden başlatılır.
6. CT'nin salt okur kontrolleri (kanıt, ölçüt değil): açılış bildirimleri kimliği ve her kiracı iznini yalnız istemci koduyla
   gösterir; çıktıda özet, sır ya da jeton metni yok; `authAuditLogs`'ta iki olay türü `svc-platform` için var; Development'ta
   ortam sahibinin koştuğu `read-identity` ve `read-grant` "completed" döner. Gerçek jeton isteği (izinli kiracı + MDM hedef
   kitlesi → 200; izinsiz kiracı ve `TRUSTED_REFERENCE_DATA_CONSUMER` → 403) ham sırrı gerektirir; ortam sahibi ya da DL-6
   istemcisi koşar, CT yalnız denetim satırlarını okur.

**Hangi ortamlar:** K-2. Kayıt yolu her ortamda çalışır; işletim koşucusu yalnız Development'ta (ölçüldü). Development
dışında kimlik bilgisi döndürmenin yolu bu ölçümde bulunamadı (Ölçülemeyenler).

## Layout & Shell Contract

Yalnız arka uç. `shell: none`; `.cshtml` oluşturulmaz, bu yüzden Razor `Layout` satırı yazılmaz. Gezinme, sayfa, tarayıcı
yüzeyi yok.

## Backend File Convention

DL-1, `Application/Features/ServiceIdentityTokens/` altında tek bir statik politika sınıfını düzenler; komut, sorgu, işleyici,
doğrulayıcı, model ya da DI kaydı eklenmez; Golden Reference CQRS klasörleri uygulanmaz (FU02 §10, FU03 §10, FU04 §10).
Politika, çiftlerin karar verildiği tek yer olarak kalır.

## Frontend File Contract

Yok. Görünüm, JS, rota yok.

**Yerelleştirme:** kullanıcıya görünen metin **yoktur**; yeni `.resx` anahtarı yok, 2/7 dil kuralı bu pakete uygulanmaz. Jeton
ucunun var olan sabit API ret iletileri (`IssueServiceIdentityTokenHandler.cs:52`, `:62`, `:81`, `:88`) değişmez ve yeni ileti
eklenmez.

## Validation Rules

| Alan / olgu | Kural | Nerede | Cevap |
|---|---|---|---|
| `audience` (gövde) | kapalı listenin tam üyesi, ≤ 128, virgül ve denetim karakteri yok | istek doğrulayıcısı (`IssueServiceIdentityTokenValidator.cs:13-14`) | 400 |
| `tenantId` (gövde) | boş olmayan GUID | istek doğrulayıcısı (`:12`) | 400 |
| `(service_name, audience)` | kapalı çift tablosunda | işleyici, imzalayıcı, kayıt, işletim | 403 (işleyici); açılış durur (kayıt); sözleşme hatası (işletim); 503 (imzalayıcı reddi) |
| kimliğin `AllowedAudience`'ı | istenen hedef kitleye eşit; boş → denetim hedef kitlesi | işleyici (`:71-82`) | 403 |
| kimliğin `AllowedAudience`'ı | kapalı listeden çözülebilir | işleyici (`:71-75`) | 409 |
| kiracı izni | etkin `(kiracı, kimlik, hedef kitle)` satırı | izin deposu (`ServiceClientTenantGrantRepository.cs:16-23`) | 403 (kayıtlı istisna) |
| kayıt bildirgesi | bütün alanlar var; `ServiceName` + `AllowedAudience` tabloda | kayıt doğrulayıcısı | açılış durur; giriş sırası ve alan adı, değer yok |

## Failure Path to Verify

| Durum | Beklenen |
|---|---|
| `svc-platform` (`Diten.Platform`, MDM hedef kitlesi) `TRUSTED_AUDIT_SOURCE_INGEST`, `TRUSTED_WORKFLOW_CONSUMER`, `TRUSTED_REFERENCE_DATA_CONSUMER` ya da `TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER` ister | 403, o hedef kitle için etkin yanlış amaçlı izin satırı olsa bile |
| `AllowedAudience`'ı bu dört hedef kitleden biri olan `Diten.Platform` kimliği (kalıcı, yanlış amaçlı) o hedef kitleyi ister | 403 (çift tabloda yok) |
| `AllowedAudience = TRUSTED_WORKFLOW_CONSUMER` olan `Diten.Platform` kimliği, MDM hedef kitlesi için etkin izinle `TRUSTED_MDM_REFERENCE_CONSUMER` ister | 403 (kimlik hedef kitlesi ≠ istek) |
| `diten.platform`, `DITEN.PLATFORM`, `Diten.Platform ` , ` Diten.Platform`, `Diten.Platform\t`, `Diten.PlatformService`, `Diten.Platform.API`, `Diten.Plat` hizmet adlı kimlik MDM hedef kitlesini ister | 403; aynı adla bildirge açılışı durdurur |
| Kiracılar arası: A için izin, B için istek | 403 kiracı izni yok (kayıtlı istisna), jeton yok, ret denetlenir |
| Boş `AllowedAudience`'lı `Diten.Platform` kimliği MDM hedef kitlesini ister | 403 |
| Bilinmeyen istemci; yanlış, süresi dolmuş ya da iptal edilmiş kimlik bilgisi | 401, bugünkü gövde |
| Jeton imzalandıktan sonra denetim yazılamaz | 503, jeton verilmez (`IssueServiceIdentityTokenHandler.cs:93-98`) |
| (`Diten.Platform`, `TRUSTED_WORKFLOW_CONSUMER`) bildirgesi; `AllowedAudience`'sız bildirge; yinelenen istemci kodu | Auth açılışı durur; ileti yalnız giriş sırası ve alan |
| DL-1 kodundan önce dağıtılan bildirge | Auth açılışı durur |
| Eşzamanlı kimlik bilgisi döndürme | FU02 Bölüm E CAS, tek kazanan (değişmedi) |

## Authorization Convention

- Jeton ucu kullanıcı JWT'si almaz. İstemci kimlik doğrulaması servisi kanıtlar; kalıcı kiracı/hedef kitle izni verişi
  yetkilendirir; çift tablosu hangi servisin hangi hedef kitleyi isteyebileceğini sınırlar.
- Jeton izin, rol, e-posta ya da kullanıcı claim'i taşımaz. **Yeni izin anahtarı yok.** MOD-0024-FU02 karar 2 (a)'nın
  "kullanıcıya ek yetki yok" şartı burada da korunur: `mdm.legal-entities.read` kimseye verilmez, değişmez.
- Jetonun MDM'de ne yapabileceğine yalnız MDM karar verir (izin listesi, Runtime Constraints). `Modules.*` / `Platform.*`
  biçimleri uygulanmaz.
- İşletim koşucusu var olan `auth.service-clients.provision` iznini ister (`ServiceClientOperationalActorAuthorizer.cs:18`,
  `:93-94`); değişmez.

## Gateway / API Routing Decision

Gateway değişikliği yok. Jeton ucu iç kalır ve Ocelot dışındadır (FU02 §15). Platform → MDM çağrısı doğrudan
`{MdmService:BaseUrl}/api/internal/v1/...` adresine gider (FU08 K-8 deseni, `MOD-0290-FU08-…md:110`); kararı MDM işi ve
DL-6'nındır. integration-agent görevi yok.

## Acceptance Criteria

AC durumu kabul kaydında izlenir (`scripts/acceptance_record.py`); burada her madde yalnız "tanımlı"dır. Her maddenin
sabotajı **üretim kodunu** bozar, test dublörünü değil; teslim kaydında "boz, kırmızı, geri koy, yeşil" olarak gösterilir.
Satır numaraları bugünkü tabandır (DL-1 düzenlemesinden sonra kayabilir; kayıt yeni satırı yazar). **Taban** = DL-1 dalının
main ile birleşme tabanı; hiçbir ölçüt sabit çift ya da hedef kitle sayısı varsaymaz. Bütün maddeler DL-1'indir.

- [ ] AC-1 (zorunlu) — **Çift tablosu tam, tabana göre:** politikanın doğru kümesi `ServiceIdentityTokenAudiencePolicyTests`'te literal yazılmış beklenen kümeye tam eşittir; beklenen kümenin tabana göre farkı tam bir giriş ekler, (`Diten.Platform`, `TRUSTED_MDM_REFERENCE_CONSUMER`), hiçbirini silmez; hedef kitle listesinin farkı +0 −0'dır. Matris tabandaki her hizmet adını ve hedef kitleyi, artı `Diten.Platform`'u kapsar (`KnownServices`'e eklenir). `PlatformServiceName` sabiti literal `"Diten.Platform"`'a eşittir. Sabotaj: (i) yeni satır kaldırılınca kırmızı; (ii) `PlatformServiceName` değeri `"Diten.PlatformService"` yapılınca kırmızı.
- [ ] AC-2 (zorunlu) — **Platform başka hedef kitle alamaz:** politika düzeyinde `Diten.Platform` × denetim, iş akışı, referans verisi, tedarikçi uygunluğu → false; işleyici düzeyinde (a) `svc-platform` bu dördünü, her biri için etkin yanlış amaçlı izin satırı varken, isteyince 403 audience-not-permitted ve ret denetim satırı; (b) `AllowedAudience = TRUSTED_WORKFLOW_CONSUMER` olan kalıcı bir `Diten.Platform` kimliği, MDM hedef kitlesi için etkin izinle `TRUSTED_MDM_REFERENCE_CONSUMER` isteyince 403; (c) `Diten.MDM` hâlâ `TRUSTED_MDM_REFERENCE_CONSUMER` alamaz. Sabotaj: (i) tabloya `IsPair(…, PlatformServiceName, X)` eklenince, X = dört hedef kitlenin her biri için ayrı koşu, (a) kırmızı; (ii) işleyicideki kimlik–istek eşitlik denetimi (`IssueServiceIdentityTokenHandler.cs:78`) kaldırılınca (b) kırmızı.
- [ ] AC-3 (zorunlu) — **Büyük/küçük harf ve önek biçimleri reddedilir:** `diten.platform`, `DITEN.PLATFORM`, `Diten.platform`, `Diten.Platform `, ` Diten.Platform`, `Diten.Platform\t`, `Diten.PlatformService`, `Diten.Platform.API`, `Diten.Plat`, `Diten.` × `TRUSTED_MDM_REFERENCE_CONSUMER` politika düzeyinde false; `Diten.Platform` × hedef kitlenin küçük harf, boşluklu ve virgüllü biçimleri false; `diten.platform` ve `Diten.PlatformService` hizmet adlı bildirge açılışı durdurur; `diten.platform` hizmet adlı kalıcı kimlik etkin izinle 403 alır. Sabotaj: (i) `IsPair`'daki karşılaştırma (`ServiceIdentityTokenAudiencePolicy.cs:58`) `OrdinalIgnoreCase` yapılınca büyük/küçük harf satırları kırmızı; (ii) aynı satır `serviceName.StartsWith(allowedService, StringComparison.Ordinal)` yapılınca önek satırları kırmızı.
- [ ] AC-4 (zorunlu) — **Veriş:** kayıtlı `svc-platform` kimliği (`Diten.Platform`, `AllowedAudience = TRUSTED_MDM_REFERENCE_CONSUMER`), etkin kimlik bilgisi ve A kiracısı için etkin izinle 200 ve tek RS256 jeton alır: `aud = TRUSTED_MDM_REFERENCE_CONSUMER`, `service_name = Diten.Platform`, `tenant_id = A`, `sub = ServiceClientIdentityIds.FromClientCode("svc-platform")`, `iat == nbf`, `exp − nbf = 300`, tam on claim. Sabotaj: yeni satır kaldırılınca kırmızı.
- [ ] AC-5 (zorunlu) — **Kiracılar arası:** yalnız A için izinle B isteği 403 (kayıtlı istisna, 404 değil), jeton yok, sonuç tenant-grant-missing ile ret denetim satırı; gerçek Mongo izin testi `svc-platform` için A/B yalıtımını gösterir. Sabotaj: izin deposundaki kiracı süzgeci (`ServiceClientTenantGrantRepository.cs:19`) kaldırılınca kırmızı.
- [ ] AC-6 (zorunlu) — **Eksik hedef kitle değeri:** boş `AllowedAudience`'lı kalıcı `Diten.Platform` kimliği, MDM hedef kitlesi için etkin izinle 403 alır; `AllowedAudience`'sız `svc-platform` bildirgesi açılışı durdurur. Sabotaj: boş değer geri dönüşü (`ServiceIdentityTokenAudiencePolicy.cs:43`) `TrustedMdmReferenceConsumer`'a çözülecek biçime getirilince kırmızı.
- [ ] AC-7 (zorunlu) — **Kayıt ve işletim:** (`svc-platform`, `Diten.Platform`, MDM hedef kitlesi, iki kiracı) bildirgesi doğrulanır ve kimliği `FromClientCode("svc-platform")` olan bir kimliğe ve iki etkin izne uzlaşır; her oluşturmanın `auth.service_client.registered` / `auth.service_client.tenant_granted` denetim satırı vardır ve özet içermez; (`Diten.Platform`, `TRUSTED_WORKFLOW_CONSUMER`), (`Diten.Platform`, `TRUSTED_REFERENCE_DATA_CONSUMER`), (`Diten.Platform`, `TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER`) ve (`Diten.MDM`, `TRUSTED_MDM_REFERENCE_CONSUMER`) bildirgeleri açılışı giriş sırası ve alanla, değer olmadan durdurur. İşletim `read-identity` ve `read-grant` yeni çifti kabul eder; (`Diten.Platform`, `TRUSTED_REFERENCE_DATA_CONSUMER`) isteği sözleşme hatası alır. Sabotaj: kayıt doğrulayıcısının çift denetimi (`ServiceClientRegistryValidator.cs:43-44`) atlanınca, ve ayrı koşuda işletim çift denetimi (`ServiceClientOperationalProvisioningService.cs:235-236`) atlanınca, her biri bir testi kırmızıya çevirir.
- [ ] AC-8 (zorunlu) — **İmzalayıcıda derin savunma:** `ServiceIdentityTokenIssuer.Issue` doğrudan çağrıldığında (`Diten.Platform`, `TRUSTED_WORKFLOW_CONSUMER`) ve (`diten.platform`, `TRUSTED_MDM_REFERENCE_CONSUMER`) için reddeder, (`Diten.Platform`, `TRUSTED_MDM_REFERENCE_CONSUMER`) için jeton üretir; işleyici reddi bugünkü gibi 503'e eşler. Sabotaj: imzalayıcının çift denetimi (`ServiceIdentityTokenIssuer.cs:27`) kaldırılınca kırmızı.
- [ ] AC-9 (zorunlu) — **Var olan çiftler değişmez ve sızıntı yok:** tabanda doğru olan her çift hâlâ doğrudur ve aynı claim'leri üretir (AC-1'in küme farkı: silinen yok); boş `AllowedAudience`'lı MDM kimliği hâlâ `TRUSTED_AUDIT_SOURCE_INGEST`'e çözülür; `svc-platform` veriş, ret ve kayıt testlerinin yakalanan günlükleri, denetim satırları ve hata metinleri ham sırrı ve verilen jetonu içermez; AuthService paketlerinin tamamı ve Auth API Release derlemesi geçer; Platform `TrustedServiceTokenValidation` testleri değiştirilmeden koşar ve geçer. Sabotaj: (i) taban çiftlerinden biri (örn. `:35`) silinince tam küme testi kırmızı; (ii) `IssueServiceIdentityTokenHandler.cs:156`'da `ServiceIdentityTokenAudit.Metadata`'ya `request.ClientSecret` verilince ret-sırsızlık testi kırmızı.
- [ ] AC-10 (zorunlu) — **Denetim, gerçek Mongo:** `svc-platform`'un verilen ve reddedilen her isteği `authAuditLogs`'ta istemci kodu, kiracı, hedef kitle, UTC gün ve (ret için) sonuç koduyla bir satırdır; denetim yazılamazsa jeton verilmez, 503 `AuditUnavailableCode`. Sabotaj: işleyicide `TryRecordIssuedAsync` sonucu yok sayılıp jeton yine verilince (`IssueServiceIdentityTokenHandler.cs:94-98`) kırmızı.

**Teslim kaydı kanıtları (AC değil; üretim kodu sabotajı olmayan süreç kanıtları, dilim kaydında gösterilir):**

- TK-1 — DL-1 farkı: `git diff --name-only <taban>..<DL-1 başı>` yalnız Repo Scope yollarını listeler; Platform, MDM, başka servis,
  `appsettings*`, `ocelot.json`, araç dosyası yok. Liste dışı her yol dilimi düşürür.
- TK-2 — Alıcı yalıtımı: `<taban>..<DL-1 başı>` farkı `services/Diten.Platform/src/Diten.Platform.API/Security/TrustedServiceTokenValidationExtensions.cs`'i
  listelemez; DL-1 başında `git grep -l "TRUSTED_MDM_REFERENCE_CONSUMER" -- services/Diten.Platform/src/Diten.Platform.API` → 0
  dosya (Platform bu hedef kitlenin alıcısı olmaz; DL-6 istemcisi Infrastructure'da gönderici olarak kalabilir).
- TK-3 — Güvenlik incelemesi: security-agent'ın DL-1 farkı ve sabotaj kaydı üzerindeki incelemesi `docs/records/reviews/MOD-0033-FU05/`
  altında, açık ENGEL yok — kod kabulünden önce zorunlu.

## Test Expectations

| AC | Test (dosya) | Tür | Sabotaj (üretim kodu) |
|---|---|---|---|
| AC-1 | `ServiceIdentityTokenAudiencePolicyTests`: matris + tam küme + sabit literal; küme farkı teslim kaydında | birim + süreç | S-1 yeni satır kaldır; S-2 sabit değeri değiştir |
| AC-2 | `ServiceIdentityTokenAudiencePolicyTests`, `ServiceIdentityTokenHandlerTests` (yanlış amaçlı izinler, yanlış amaçlı kimlik) | birim | S-3a…d dört ayrı fazla Platform satırı; S-4 `:78` eşitlik kaldır |
| AC-3 | `ServiceIdentityTokenAudiencePolicyTests`, `ServiceClientRegistryValidationTests`, `ServiceIdentityTokenHandlerTests` | birim | S-5 `:58` `OrdinalIgnoreCase`; S-6 `:58` `StartsWith` |
| AC-4 | `ServiceIdentityTokenIssueTests`, `ServiceIdentityTokenSecurityContractTests` | birim / güvenlik sözleşmesi | S-1 |
| AC-5 | `ServiceIdentityTokenMongoTests` (A/B), `ServiceIdentityTokenHandlerTests` (ret denetimi) | gerçek Mongo / birim | S-7 kiracı süzgeci kaldır (`ServiceClientTenantGrantRepository.cs:19`) |
| AC-6 | `ServiceIdentityTokenHandlerTests`, `ServiceClientRegistryValidationTests` | birim | S-8 `:43` geri dönüş |
| AC-7 | `ServiceClientRegistryValidationTests`, `ServiceClientRegistryReconcilerTests`, `ServiceClientOperationalProvisioningRunnerTests` | birim | S-9 kayıt çift denetimi; S-10 işletim çift denetimi |
| AC-8 | `ServiceIdentityTokenIssueTests` | birim | S-11 imzalayıcı `:27` |
| AC-9 | FU02/FU03/FU04 paketleri; tam küme testi; AuthService paketlerinin tamamı + Release derleme; Platform `TrustedServiceTokenValidationTests` değiştirilmeden | regresyon | S-12 taban çifti sil; S-13 sır denetim metadatasına |
| AC-10 | `ServiceIdentityTokenAuditMongoTests` (`svc-platform` vakası), `ServiceIdentityTokenHandlerTests` (denetim yazılamaz) | gerçek Mongo / birim | S-14 `:94-98` denetim sonucu yok sayılır |

On dört sabotaj koşusu (S-3 dört koşudur; toplam 17 koşu). Gerçek Mongo testleri testin kendi dinamik `127.0.0.1` kopya
kümesini ve sabit test veritabanını kullanır, 27017'deki uygulama veritabanını asla (FU02 E.5). Sayılar tabanla karşılaştırılan
gerçek koşu sayılarıdır (FU04 kaydı: ServiceIdentityTokens 390 → 489, Registry 172 → 183, Application 3381 → 3480; bu sayılar
yeni taban değildir, yalnız büyüklük fikri verir); bilinen eski kırmızılar adıyla yazılır. Sabotajında kırmızıya dönmeyen
test koruma değildir.

## Ready-for-dev Checklist

- [x] Golden Reference kararı (`none`), künye tam; `target` tarihsiz.
- [x] Layout & Shell: `.cshtml` yok, `Layout` satırı yok.
- [x] Validation Rules, Failure Path (yineleme, eksik, yetkisiz, kiracılar arası, eşzamanlılık), Authorization, Gateway yazıldı.
- [x] Audited Events yazıldı; yeni yazma komutu yok.
- [x] Her AC'nin üretim kodu sabotajı var; süreç kanıtları AC dışında (TK-1…TK-3).
- [x] Tehdit modeli yazıldı; "yalnız ad" sınırı Runtime Constraints'te ve onay kartı bilgi satırında.
- [x] İşletim adımı İA-1 kodda ölçüldü (oluşturma = kayıt defteri; işletim koşucusu yalnız okuma/döndürme, yalnız Development).
- [x] Kimlik ön kontrolü `OK` (çıkış 0).
- [ ] K-1 kayıt satırı main'de, onay satırından önce.
- [ ] K-5 karar kaydı (G1 sözü).
- [ ] Bağımsız inceleme (CT-APR-02) ve security-agent incelemesi bu sha256 üzerinde; açık ENGEL yok (K-4).
- [ ] Sahibin «onayla» sözü ve CT-APR-01 satırı main'de.
- [ ] Politika dosyasında başka paketin dalı açık değil (Dependencies kuralı).

## Implementation Notes

**Risk: YÜKSEK.** Nedenler: (1) bu paketin ilk onayı (`pack_approval.py` ilk onayı YÜKSEK hesaplar, FU03 ve FU04 gibi);
(2) hangi servisin hangi jetonu alacağına karar veren güvenlik politikasını değiştirir — servisler arası güven sınırı;
(3) istemci **en yetkili servis** olan Platform'dur ve bütün kiracılara hizmet eder (T-6, T-7); (4) asıl veri sınırı (yalnız
ad) Auth dışında, henüz yazılmamış MDM işindedir (T-1). Hafifletmeler: tek üretim dosyası, tabana göre tam küme testi, her
denetim için sabotaj, iki güvenlik incelemesi (paket ve kod), bir seferde bir değişiklik kuralı, işletim adımının MDM işi ve
DL-6'dan sonraya bırakılması.

**Tahmin (ölçülen ve tahmin edilen ayrı).**

| Kalem | Değer | Tür |
|---|---|---|
| FU04 DL-1 kod commit'i | `1c8d19cd2`: 10 dosya, +754 −9, 13 sabotaj | **ölçüldü** (`git show --stat`) |
| FU04 DL-1 süresi | ölçülmedi | — |
| **FU05 DL-1** | **~4 sa (3–6)**: sabit + bir satır (< 0,5 sa); matris ve dokuz test dosyasında `svc-platform` vakaları (FU04 ile aynı biçim); 17 sabotaj koşusu; Auth paketlerinin tamamı, gerçek Mongo, Release derleme (sabit maliyet); başka paket önce birleşirse yeniden tabanlama (+0,5–1 sa) | tahmin, FU04 boyutundan |
| İA-1 (yerel Development) | **~1 sa** sahip + CT | tahmin |
| Sayılmayan | MDM iç bağlantı işi; DL-6; güvenlik incelemeleri; ortam başına İA-1 | — |

**Plan hizalaması.** Plan satırı verilmedi, plan çalışma kitabı depoda değil; MOD-0024-FU02 de `plan satırı yok` der
(`:177-182`). Uydurulmadı: `plan kimliği yok` / `plan satırı yok`.

**Kayıt satırı (K-1).** `MOD-0033-FU05` `execution/registries/module-id-registry.md`'ye ayrı bir değişiklikle, onay satırından
**önce** main'e girer (FU03 D-8, FU04 K-7 deseni). Bu paket yazmaz.

**Kod dalı önerisi.** `feature/pss/mod-0033-fu05-platform-mdm-reference-client-dl1`, politika dosyasındaki bir önceki birleşmeden
sonra main'den kesilir. `branch` alanı paket metninin dalıdır.

**Koşulmayan.** Derleme, test, servis ya da canlı çağrı yok. Sahibin G1 sözü aktarılandır (aktarılan).

## Follow-up Items

1. **MDM iç bağlantı işi (MDM sahibi):** Platform için yalnız ad uç grubu ve Runtime Constraints'teki (a)–(c) ölçütleri. CT, MDM
   kulesine bildirir; bu paket yazmaz (XMC-001).
2. **MOD-0024-FU02 DL-6 (Platform):** istemci, sır anahtar adları, kiracıyı `ITenantContext`'ten alma (ölçüt 36).
3. **Bütün kiracılar için izin modeli** (FU03 Follow-up 5): Platform her kiracıya hizmet ettiğinden kiracı başına liste her yeni
   kiracıda bildirge değişikliği ve Auth yeniden başlatması ister (uzlaştırıcı yalnız açılışta çalışır,
   `ServiceClientRegistryStartup.cs:13-16`). Canlıdan önce ayrı Auth paketi ve kendi güvenlik incelemesiyle karar verilir (K-3).
4. Platform'un öteki MDM okumaları (kısa kod okuyucusu `MdmLegalEntityShortCodeReader.cs`, MOD-0040-FU02 DL-9 arka plan
   çağıranları) bu kimliği kendiliğinden kullanamaz; her biri MDM izin listesinde ayrı satır ve kendi paket onayıdır (T-8).
5. Development dışında kimlik bilgisi döndürme yolu (Ölçülemeyenler) — Auth sahibine soru olarak taşınır.

## Audited Events

**Servisin bugünkü denetim altyapısı:** `auth-kullanici-iletimi` kabul edilmiş (yol `b`); `auth-gunlugu` ve `auth-rbac-gunlugu`
`aday`; `auth-tedarikci-erisim-gecmisi` yol `c` (`tests/architecture/audit-ledger/Diten.AuthService.md:12-15`). Jeton verişi kayıtlı
istisnadır (`:28`, sınıf İ5).

| Komut | Olay | Nesne (tür) | Yol | Değişen alanlar | İstisna sınıfı + gerekçe |
|---|---|---|---|---|---|
| `IssueServiceIdentityTokenCommand` (değişmez; bir yeni çift) | `ServiceIdentityTokenAudit.IssuedEvent` / `DeniedEvent` (var olan) | jeton isteği (geçici) | var olan İ5 | istemci kodu, kiracı, hedef kitle, UTC gün, sonuç | İ5 — kalıcı iş kaydı değişmez; `svc-platform` satırları var olan olaylarda görünür |

- DL-1 yazma komutu eklemez, değiştirmez.
- İA-1 kimliği ve izinleri yalnız var olan FU02 Bölüm F kayıt defteriyle oluşturur; o yol her oluşturmadan önce kendi denetim
  satırını yazar (`auth.service_client.registered`, `auth.service_client.tenant_granted`, `ServiceClientRegistryReconciler.cs:20-45`);
  değişmez. İşletim koşucusunun döndürmesi kendi günlüğüne yazılır; okumaları iz bırakmaz (İA-1 tablosu).
- Asla kaydedilmez: ham sır, jeton, kimlik bilgisi özeti.

## Teslim dilimleri

| dilim | ad | kapsadığı bölümler | gerekli kanıt seviyesi | plan yetenek kimliği | plan MVP |
|---|---|---|---|---|---|
| DL-1 | çekirdek dilim — Auth kapalı çift tablosuna (`Diten.Platform`, `TRUSTED_MDM_REFERENCE_CONSUMER`) eklenir; veriş, ret, kayıt ve işletim davranışı tek politika dosyası üzerinden; bugün etkisiz (inert) | Module Summary, Ownership and Boundaries, Owned Objects, Entity Fields, Repo Scope, Protected Paths, Runtime Constraints, Tehdit modeli, Validation Rules, Failure Path to Verify, Authorization Convention, Acceptance Criteria, Test Expectations, Audited Events | E4 | plan kimliği yok | plan satırı yok |

DL-1 tek başına birleşebilir: kimlik ve izin olmadan yeni çift jeton üretmez, MDM iç bağlantı işi gelmeden hiçbir uç jetonu
kabul etmez. İA-1 dilim değildir (depo değişikliği yok); K-2'ye bağlıdır.

## Sıra

1. FU05 paketi (bu sürüm).
2. Bağımsız inceleme (CT-APR-02) **ve** security-agent güvenlik incelemesi (tehdit modeli) — ikisi de bu sha256 üzerinde.
3. K-1 kayıt satırı ve K-5 karar kaydı main'de; sahibin «onayla» sözü; CT-APR-01 satırı main'de.
4. İstem (prompt) → kapı → işçi (DL-1) → security-agent kod incelemesi (TK-3) → kabul → birleştirme (sahip).
5. Sonra: MDM iç bağlantı işi (MDM sahibi, Runtime Constraints (a)–(c)) → MOD-0024-FU02 DL-6.
6. En son: İA-1, K-2'deki ortamlarda.

Bugün MDM'de bu jetonu kabul eden iç uç yoktur; eşleşme o zamana dek etkisizdir (FU03'teki `Diten.GOAL` eşleşmesi gibi).

## Açık kararlar

"Sahip" sütunu = karar veren. En çok beş karar.

| # | Konu | Seçenekler | CT önerisi (karar değil) | Sahip | Ne zamandan önce |
|---|---|---|---|---|---|
| K-1 | Kayıt satırı `MOD-0033-FU05` | ayrı değişiklik, main'de · yok | Ayrı değişiklik; onay satırından önce main'de (FU04 K-7 deseni). «Onayla» sözü K-1'i kapsamaz | CT · Auth hazırlar; sahip birleştirir | onay satırı |
| K-2 | `svc-platform` istemci kodu ve hangi ortamlara girer | kod: `svc-platform` · başka; ortam: yalnız yerel Development · Development + canlı | Kod `svc-platform`, her ortamda aynı (MDM `sub`'ı koddan türetir, FU08 `:278`; kod değişirse `sub` değişir — servisler arası sözleşme). Ortam: **yalnız yerel Development**, MDM iç bağlantı işi ve DL-6 orada çalıştıktan sonra; MOD-0024-FU02 karar 3 deneme yalnız yerelde ve yapay veriyle der (`mod0024-fu02-owner-decisions-2026-12-17-01.md:33-36`). Canlı: MOD-0024-FU02 canlı kapısı (ölçüt 45, iki kayıt) geçtikten sonra, ayrı sözle; yayın Beste'dedir | Auth sahibi + MDM sahibi (kod); ortam sahibi (ortam) | İA-1 |
| K-3 | Platform için kiracı izni modeli | kiracı başına liste (FU02 F.1) · bütün kiracılar (yeni Auth işi) | Şimdi kiracı başına liste, yalnız yerel pilot kiracı(lar); "bütün kiracılar" FU05'e girmez, canlıdan önce ayrı Auth paketi + güvenlik incelemesi (Follow-up 3; T-6) | Auth sahibi | İA-1 (canlı için: canlıdan önce) |
| K-4 | Güvenlik incelemesini kim yapar | security-agent alt ajanı · Codex (yalnız inceleme) · ikisi | **security-agent** alt ajanı, yazandan ve bağımsız inceleyiciden ayrı, ipucusuz, salt okunur: (1) paket onayından önce tehdit modeli, (2) kod kabulünden önce DL-1 farkı ve sabotaj kaydı (TK-3); kayıt `docs/records/reviews/MOD-0033-FU05/`. Codex isteğe bağlı ikinci göz | Auth sahibi | paket onayı / kod kabulü |
| K-5 | G1 sözünün karar kaydı («Üçü de önerin gibi», aktarılan) | kayıt · yok | CT · Auth `docs/records/decisions/2026-12/` altına kayıt yazar: soru metni aynen, cevap, aktaran (CT · Destek), "yalnız tüzel kişi adı için" kapsamı ve bunun MDM izin listesiyle uygulanacağı; onay değildir | CT · Auth (yazar); sahip (söz) | onay satırı |
