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

# MOD-0033-FU05 — Platform Legal Entity Name MDM Reference Client (rev 1.2)

> **Sürüm: rev 1.2 (2026-12-18) — onaysız.** rev 1.1 (sha256 `9d16494a…`, commit `05a45bf5c`) üzerindeki iki incelemenin
> bulgularını kapatır: security-agent güvenlik incelemesi (`docs/records/reviews/MOD-0033-FU05/2026-12-18-9d16494a-security.md`,
> sonuç KOŞULLU; F-1 ve F-2 ORTA, F-3…F-8 DÜŞÜK) ve CT-APR-02 dar kontrolü
> (`docs/records/reviews/MOD-0033-FU05/2026-12-18-9d16494a.md`, sonuç UYGUN; F-1…F-3 DÜŞÜK). Kapanış tablosu en sonda
> ("Revizyon notu — rev 1.2"). Künye, tek dilim (DL-1), DL-1'in kod kapsamı (Auth'ta tek satırlık çift) ve K-1…K-4'ün CT
> önerileri değişmedi. **Bu sürüm onaysızdır;** rev 1.1 üzerindeki incelemeler bu sürümü kapsamaz, yeni sha256 üzerinde yeniden
> inceleme gerekir.
>
> Önceki sürüm: rev 1.1 (2026-12-17), rev 1 (sha256 `ea28cef4…`, commit `9717f5923`) üzerindeki bağımsız incelemenin
> (`docs/records/reviews/MOD-0033-FU05/2026-12-17-ea28cef4.md`, KOŞULLU) beş bulgusunu kapattı ("Revizyon notu — rev 1.1").
>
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
> verir; **paket onayı değildir**. Sözün karar kaydı **karar kaydı 01**'dir:
> `docs/records/decisions/2026-12/mod-0033-fu05-decisions-01.md` (bu paketle aynı commit, `9717f5923`). Kayıt soruyu ve cevabı
> aynen, aktaranı (CT · Destek), kapsamı ("yalnız tüzel kişi adı için") ve bu sınırın MDM izin listesinde uygulanacağını
> (karar 3) yazar; onay satırı değildir. K-5 bu kayıtla kapandı (rev 1.1, F-4).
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
> `--discover "platform legal entity name mdm service identity"` → çıkış 3 ("inceleme gerekli"). Rapor depodadır:
> `docs/records/audits/2026-12/mod-0033-fu05/DISCOVERY.txt` (1181 satır). Raporun son satırı `rapor-sha256:
> de85f3316056f901d4b00454c04cb3c3ade232f274b53c35d00d002bc9788022`; kendi HEAD satırı (13. satır) `depo HEAD
> c42d90f9dcc5a620515dde4b4a26a7e5ce5de956` (bu dalın atası). rev 1'deki `055ef28d…` / `27eea69e0` değerleri depoda olmayan
> önceki bir koşunundu; kanıt depodaki rapordur (rev 1.1, F-4). Bulguların okunuşu: `sor` MOD-0220
> (tüzel kişi kaydının sahibi) = **üretici** (MDM tüzel kişi verisi), mükerrer değil; `sor` MOD-0289 = sözcük eşleşmesi
> (banka); registry MOD-0018-FU21/FU22, MOD-0290-FU03, MOD-0220-FU01, MOD-0362-FU03 = tüzel kişi kapsamı ya da kısa kod
> işleri, hizmet kimliği eşleşmesi değil; paketler MDM-027, CAND-CAP-0008-FU03 aynı neden; gateway `legal-entities`/`mdm` →
> 5059 = alıcı servis; görevler Q363…Q486, TRM-14 = MVP-6 tüzel kişi ve kısa kod işleri. Hiçbiri `Diten.Platform` ×
> `TRUSTED_MDM_REFERENCE_CONSUMER` eşleşmesini yapmıyor. Aracın kendi `EKSİK` satırları (raporun 59-62. satırları, dört):
> bu makinede olmayan ya da son fetch'ten sonra itilen dallar, commit edilmemiş ya da başka makinedeki işler, kayıtlı olmayan
> görev kaynakları görülmedi; paketlerin iş kapsamı okunmadı (dosya adından eşleşti). Kayıtta `MOD-0033-FU05` satırı yok (`grep -n "MOD-0033-FU05" execution/registries/module-id-registry.md` → 0; K-1).
>
> **Golden Reference kararı.** Slim de Compact da değil. Yalnız arka uç güvenlik politikası; sayfa, DataTable, form, rota
> yok. `shell: none`, `golden_reference: none`, `form_field_count: 0`, liste olmadığı için `data_mode` yok (FU03, FU04 gibi).
>
> **Ölçüm tabanı.** HEAD `27eea69e0` (dal `chore/ct/auth-ct-01`), `origin/main` `b33340d11`
> (`git rev-list --left-right --count HEAD...origin/main` → `23 0`). `git diff --stat b33340d11 HEAD -- services/Diten.AuthService
> services/Diten.Platform services/Diten.MdmService` → boş: buradaki her kod atfı main ile aynıdır. Her `dosya:satır` numaralı
> okuma ya da `grep -n` ile okundu. Hiçbir şey derlenmedi, koşulmadı. **(aktarılan)** işaretli metin ölçülmedi.
> **rev 1.1 tabanı:** HEAD `0ac72915c`, `origin/main` `b33340d11` (`34 0`); aynı `git diff --stat` yine boş. rev 1.1'de eklenen
> her kod atfı bu HEAD'de `git grep -n` ya da numaralı okumayla ölçüldü.
> **rev 1.2 tabanı:** HEAD `ee8909488`, `origin/main` `b33340d11` (`40 0`); aynı `git diff --stat` yine boş. rev 1.2'de eklenen
> her kod atfı (`ServiceIdentityTokenAudit.cs`, `GeneratorCommand.cs`, `OwnerOnlyFile.cs`, `ServiceClientRegistryStartup.cs`,
> `ServiceClientCredentialVerifier.cs`, işletim servisi, kayıt doğrulayıcısı ve uzlaştırıcısı, jeton denetleyicisi,
> imzalayıcı, `DevTrustBootstrapCommand.cs`, `AuthAuditService.cs`, `PlatformSystemTenant.cs`) bu HEAD'de numaralı okumayla
> ya da `git grep -n` ile ölçüldü.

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
  İ5); DL-1 için yeni iz gerekmez (Audited Events). Engel değil. **Ama** bugünkü iz jeton verişini gün başına bir satırla
  tutar (`ServiceIdentityTokenAudit.cs:10-13`); çalınmış sırrın kullanımını ayırt edemez (T-7a). Veriş başına iz canlıdan
  önce ayrı bir iş olarak şarttır (Follow-up 7; "Canlıdan önce şartlar" C-2); bu dilim onu yazmaz.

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
kiracının kimliği "bulunamadı"dır (FU08 K-5 `:107`). **(a)'ya ek negatif test (rev 1.2, güvenlik F-4):** `service_name =
Diten.Platform` ama `sub` ≠ `FromClientCode("svc-platform")` olan jeton, ad ucu dahil her iç uçta 403 alır. Neden: Auth aynı
hizmet adıyla ikinci bir kimliğin bildirilmesini engellemez; kayıt doğrulayıcısı yalnız istemci kodunun tekrarını reddeder
(`ServiceClientRegistryValidator.cs:61`), ikinci kod da aynı çifte girer. MDM'nin izni yalnız `service_name`'e değil
`(service_name, sub)` çiftine bağlamalıdır.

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
| T-6 | **Kiracılar arası sızma:** Platform bütün kiracılara hizmet eder; birçok kiracı için izni olan Platform, A kiracısına hizmet ederken B için jeton isteyebilir. Auth bunu ayırt edemez: B için izin varsa B jetonu verir. **Ek (rev 1.2, güvenlik F-3): kiracı kapanınca izin açık kalır** | Bugün izin yok. İşleyici yalnız etkin izin satırına bakar (`IssueServiceIdentityTokenHandler.cs:84-89`), kiracının etkin olup olmadığına bakmaz; `serviceClientTenantGrants`'a yalnız Auth'un jeton, kayıt ve işletim kodu dokunur (`git grep -n -i "serviceClientTenantGrant" -- services`; Platform'un kiracı kapatma akışı yok). Kayıt doğrulayıcısı kiracı kimliğinde yalnız biçimi, boş GUID'i ve tekrarı reddeder (`ServiceClientRegistryValidator.cs:54-57`); sistem kiracısını (`00000000-0000-0000-0000-000000000001`, `services/Diten.AuthService/src/Diten.AuthService.Domain/Authorization/PlatformSystemTenant.cs:16`) kabul eder | (1) İzin sayısı en azda tutulur: kiracı başına liste, yalnız pilot kiracı (K-3); **listede yalnız etkin kiracılar, sistem kiracısı yok** (İA-1 adım 3); (2) Platform istemcisi kiracıyı yalnız `ITenantContext`'ten alır ve kiracı parametresi kaldırılınca kırmızıya dönen test (MOD-0024-FU02 ölçüt 36, `:162`); (3) MDM jetonun kiracısını yetkili sayar, başka kiracının kimliği "bulunamadı" (ölçüt (c)); (4) **DL-6'nın jeton önbelleği ve ad önbelleği kiracı anahtarlıdır:** jeton önbelleğinin anahtarı en az `(tenant_id, audience)`, ad önbelleğinin anahtarı en az `(tenant_id, tüzel kişi kimliği)`; A kiracısı için alınmış jeton ya da okunmuş ad B kiracısının isteğine asla dönmez. Bu, DL-6'nın kabul ölçütü olarak beklenir (anahtardan kiracı çıkarılınca kırmızıya dönen test); bu paket yazmaz (XMC-001); (5) **kiracı kapanınca iznin kapanması** canlıdan önce kabul ölçütüdür ("Canlıdan önce şartlar" C-3; Follow-up 3 ve 5). O yol yokken tek bir kiracının iznini kapatan yol yoktur; T-7b'deki iki yol bütün `svc-platform`'u kapatır | DL-6 (Platform), MDM işi, Auth sahibi (K-3; C-3) |
| T-7 | **Kimlik bilgisi çalınması:** Platform en yetkili servistir | Sır yalnız Platform'un sır deposunda; jeton 300 s; döndürme FU02 Bölüm E (Development'ta işletim koşucusu, İA-1) | Patlama yarıçapı = MDM izin listesinin Platform'a verdiği uç grupları × izinli kiracılar. T-1 (a) ve T-6 (1) bu yarıçapı "yalnız ad, yalnız izinli kiracılar"a indirir. Ham sır repoya, günlüğe ve rapora girmez. Döndürme Development dışında yok (Ölçülemeyenler); canlıdan önceki yolu K-2'ye bağlıdır (T-7b) | Ortam sahibi, MDM işi |
| T-7a | **Tespit (rev 1.2, güvenlik F-1): çalınmış sırrın kullanımı bugün Auth'ta ayırt edilemez** | Jeton verişinin denetimi **gün başına bir satırdır**: satır kimliği `(istemci kodu, kiracı, hedef kitle, UTC gün)` anahtarından türetilir ve yoksa oluşturulur (`ServiceIdentityTokenAudit.cs:10-13`, `:43-44`; `IssueServiceIdentityTokenHandler.cs:123-128`; `AuthAuditService.cs:29-48`); ret satırı aynı anahtar artı sonuç kodu başına birdir (`ServiceIdentityTokenAudit.cs:46-47`), `invalid_credential` dahil. Satırda `jti`, kaynak adres ve sayı yok (`:49-56`); `jti` imzalayıcıda üretilir (`ServiceIdentityTokenIssuer.cs:51`) ve işleyiciye dönmez (`IServiceIdentityTokenIssuer.cs:8`). Çalınmış sırla alınan jetonlar Platform'un o günkü tek satırına karışır | **Bugün Auth'ta tespit yok.** Canlıdan önce ayrı bir iş: veriş başına `jti` ve kaynak adres taşıyan ya da sayaçlı iz, Auth'ta ya da MDM'de (Follow-up 7; "Canlıdan önce şartlar" C-2); Follow-up 5'e (iptal ve döndürme) bağlı, çünkü tespit kapatma yolu olmadan işe yaramaz. **Bu dilim bu izi yazmaz;** DL-1 kapsamı değişmez | Auth sahibi (Follow-up 7), MDM sahibi (iz MDM'de kurulursa) |
| T-7b | **İptal (acil kapatma) yok:** kimlik bilgisi çalınır ya da kötüye kullanılırsa `svc-platform`'u hemen kapatacak bir Auth yolu bulunmalı | **Bugün Auth'ta iptal yolu yok (ölçüldü):** `git grep -n "IsRevoked =" -- services/Diten.AuthService/src services/Diten.AuthService/tools` → 0 sonuç; `git grep -n "IsEnabled = false" -- …` (aynı yollar) → 0 sonuç; `Set(x => x.IsRevoked` / `Set(x => x.IsEnabled` → 0 sonuç. Kod iptal edilmiş kimliği ve kapatılmış izni **okur** ve onurlandırır (`IssueServiceIdentityTokenHandler.cs:57`; `ServiceClientTenantGrantRepository.cs:22`; uzlaştırıcı onları olduğu gibi bırakır, `ServiceClientRegistryReconciler.cs:14-18`, `:240-247`) ama onları **yazan** kod yok: uzlaştırıcı yalnız ekler, bildirgeyi silmek hiçbir şeyi değiştirmez (`:17`); işletim koşucusu yalnız okur ya da döndürür ve yalnız Development'ta çalışır (İA-1 tablosu). Doğrudan Mongo yazımı onaylı bir yol değildir (Protected Paths) | **Acil kapatmanın iki yolu, sahipleriyle:** (1) **Auth sahibi:** DL-1 çiftini geri alan değişiklik + Auth'un yeniden dağıtımı. Aynı anda o ortamın `svc-platform` bildirgesi Auth yapılandırmasından çıkarılır (ortam sahibi; canlıda yayın Beste'dedir), yoksa kayıt doğrulayıcısı açılışı durdurur (`ServiceClientRegistryValidator.cs:43-44`). Sonuç: işleyici yeni jeton vermez (`IssueServiceIdentityTokenHandler.cs:77`); kalıcı kimlik ve izinler Mongo'da kalır; çalınmış sır, çift yeniden açılınca yeniden jeton alır. **Yol 1 tek yönlüdür (rev 1.2, güvenlik F-4):** döndürme yalnız Development'ta vardır (Ö-1) ve işletim servisi isteği çift tablosuna göre denetler (`ServiceClientOperationalProvisioningService.cs:235`), yani çift kapalıyken döndürme de yapılamaz. Bu yüzden canlıda yol 1, Ö-1 ve Ö-2 kapanmadan (Follow-up 5) geri alınamaz; o zamana dek **tek kurtarma yolu yeni bir istemci kodudur** (yeni kimlik, yeni `sub`, yeni sır) **ve MDM izin listesinde `sub` değişimidir** (MDM sahibi). Çift yeniden açılınca eski kimlik de (aynı hizmet adı) Auth'tan jeton alır, ama MDM eski `sub`'ı reddeder (Runtime Constraints, ölçüt (a) ek negatif testi). Yerel Development'ta döndürme mümkündür, ancak önce çiftin açılmasını ister; açık pencere için aşağıdaki "Döndürme penceresi". (2) **MDM sahibi:** Platform'u MDM izin listesinden çıkarmak (ad uç grubunda Platform ✔ → —); jeton verilmeye devam eder ama MDM her uçta 403 döner. Bu yolun kod mu yapılandırma mı olduğu MDM iç bağlantı işinin paketinde belirlenir (Ölçülemeyenler). **İki yolda da** önceden verilmiş jetonlar süreleri dolana dek (≤ 300 s, `ServiceIdentityTokenIssuer.cs:14`) geçerlidir; MDM tasarımında `jti` tekrar önbelleği yok (FU08 K-12). **Döndürme penceresi (rev 1.2, dar kontrol F-3):** işletim döndürmesi eski sırrı 300 s daha geçerli bırakır (`PreviousValidUntilUtc = now + 300 s`, `ServiceClientOperationalProvisioningService.cs:84`; doğrulayıcı eski sırrı `nowUtc < PreviousValidUntilUtc` iken kabul eder, `ServiceClientCredentialVerifier.cs:23-27`). Çalınmış eski sır döndürmeden sonra 300 s daha jeton alabilir ve o jetonlar 300 s yaşar: **açık pencere yaklaşık 600 s**. Döndürme bu yüzden anında kapatma değildir. **Yol 1'de çift, döndürmenin `PreviousValidUntilUtc`'si geçmeden yeniden açılmaz.** Döndürme çift açıkken yapılabildiğinden (yukarıda) bunun bugünkü tek uygulanabilir biçimi: yol 2 (MDM'de Platform —) döndürme boyunca ve `PreviousValidUntilUtc` + 300 s dolana dek kapalı tutulur; yol 2'nin biçimi belirlenene dek (Ö-3) kurtarma yeni istemci kodudur. **Canlıdan önce:** Development dışında iptal ve döndürme yolu ayrı bir Auth işiyle kurulmuş ve sınanmış olmalıdır; K-2'nin canlı kolu buna bağlıdır (Açık kararlar altındaki not). FU05 bu yolu eklemez (Runtime Constraints: "iptal eden … kod eklenmez") | Auth sahibi (yol 1, canlı öncesi Auth işi), ortam sahibi (bildirge), MDM sahibi (yol 2) |
| T-8 | **Platform içinde kapsam kayması:** başka bir Platform özelliği (örn. kısa kod okuyucusu, `MdmLegalEntityShortCodeReader.cs`) aynı `svc-platform` kimliğini MDM'nin başka verisi için kullanmak ister | Auth hangi Platform özelliğinin çağırdığını göremez (jeton istemci başına) | MDM izin listesinde yeni uç grubu = MDM paket revizyonu + MDM sahibi onayı; Platform'da ikinci kullanım = o özelliğin paketinde onay. "G1 = yalnız tüzel kişi adı" sözü karar kaydı 01'dedir (`docs/records/decisions/2026-12/mod-0033-fu05-decisions-01.md`; K-5 kapandı) | MDM sahibi, Platform paket sahipleri |
| T-9 | Yanlış birleştirilmiş politika (paralel dal, "MDM × her şey" ya da joker geri gelir) | Tablo tam, kapalı | Bir seferde bir değişiklik kuralı (Dependencies) + birleşme tabanına göre tam küme testi (AC-1, AC-9) | Auth (bu paket) |
| T-10 | Bildirge hatası (yanlış hedef kitle, yanlış hizmet adı) | Doğrulayıcı açılışı durdurur, yalnız giriş sırası ve alan adı yazılır, değer yazılmaz (`ServiceClientRegistryValidator.cs:79-81`) | AC-7 | Auth (var olan) |

Kalan risk (kabul edilmesi gereken, sahibin bilgisine): T-1 ve T-6'nın kapanışı Auth dışındadır. T-7b: bugün acil kapatma
yalnız yeniden dağıtım (Auth) ya da MDM izin listesi değişikliğiyle olur, anında değildir; Development dışında iptal ve döndürme
yolu yoktur; döndürmenin kendisi yaklaşık 600 s açık pencere bırakır. T-7a: bugün Auth'ta çalınmış sırrın kullanımını
ayırt eden iz yoktur (gün başına bir satır). T-6 (5): kapanan kiracının izni açık kalır. Bunların canlı öncesi kapanışı
"Canlıdan önce şartlar" listesindedir. Bu paket onaylansa da,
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
   **Dosyanın yolu (rev 1.2, güvenlik F-2).** Üreteç ham sırrı `--secret-file` yoluna yeni, yalnız sahibinin okuyup
   yazabildiği bir dosya olarak yazar ve tam yolunu ekrana basar (`services/Diten.AuthService/tools/Diten.AuthService.ServiceClientCredentialGenerator/GeneratorCommand.cs:40-50`,
   `:66`; `OwnerOnlyFile.cs:15-52`: Unix'te `CreateNew` + 0600, Windows'ta yalnız sahip ACL'i); dosyayı hiçbir zaman silmez.
   İptal yolu olmadığından (T-7b) unutulan ya da eşitlenen dosya süresiz geçerli bir kimlik bilgisidir. Bu yüzden yol:
   - **hiçbir git çalışma ağacında değildir** (ana çalışma kopyası ve `.claude/worktrees/**` dahil); kontrol: dosyanın
     klasöründe `git -C <klasör> rev-parse --is-inside-work-tree` hata verir;
   - **hiçbir eşitlenen klasörde değildir:** Masaüstü ve Belgeler (iCloud eşitlemesi açıksa), iCloud Drive, Google Drive,
     OneDrive, Dropbox ve benzeri.
3. Ortam sahibi Auth yapılandırmasına **git dışında** (ortam değişkeni ya da sır deposu; repodaki `appsettings*.json` değil) bir
   giriş ekler: `ClientCode = svc-platform`, `ServiceName = Diten.Platform`, `AllowedAudience = TRUSTED_MDM_REFERENCE_CONSUMER`,
   özet, sürüm, `Tenants = [K-3 kiracıları]`. CT girişin metnini özetsiz hazırlar. **Şartlar (rev 1.1, F-2):**
   - **Boş bir sıra numarası.** Giriş, o ortamın hiçbir yapılandırma kaynağında kullanılmayan bir dizi sırasına yazılır
     (ör. `ServiceClientRegistry__Clients__1__ClientCode`, `…__Clients__1__Tenants__0`). Yerel Development'ta `Clients__0__`
     doludur: `DevTrustBootstrapCommand.cs:265-277` aynı bölüme `diten-mdm-workflow` girişini (`:24`; `Diten.MDM` /
     `TRUSTED_WORKFLOW_CONSUMER`, `:27-28`) dizinin ilk öğesi olarak `appsettings.Development.local.json`'a (`:23`) yazar.
     Ortam sahibi, girişi yazmadan önce o ortamda dolu sıra numaralarını sayar. **Bu sayım, adım 5'teki yeniden
     başlatmadan önce zorunlu kontroldür (rev 1.2, dar kontrol F-2):** sayım yapılmadan Auth yeniden başlatılmaz, çünkü
     yanlış sırayla yazılan izin açılışta kalıcı olarak yazılır (adım 6).
   - **Sıra numarası mı, istemciye özel anahtar mı (rev 1.2, güvenlik F-5; okuma sonucu).** `ServiceClientRegistryStartup.cs:54-75`
     okundu: okuyucu `Clients` altındaki her alt anahtarı, sayısal olsun olmasın, bir giriş sayar (`:61` `GetChildren()`;
     `:66` anahtar `Index` olarak taşınır, `ServiceClientRegistryModels.cs:9` `string Index`); doğrulayıcı `Index`'i yalnız
     hata iletisinde kullanır (`ServiceClientRegistryValidator.cs:81`). Yani kod, `ServiceClientRegistry__Clients__svc-platform__ClientCode`
     gibi istemciye özel bir anahtarı reddetmez ve başka bir girişin sıra numarasıyla çakıştırmaz. **Okumayla kesinleşmeyenler:**
     (i) bunu gösteren test yok; kayıt testleri yalnız sayısal sıra yazar (`services/Diten.AuthService/tests/Diten.AuthService.ServiceClientRegistry.Tests/ServiceClientRegistryValidationTests.cs:325`,
     `Support/RegistryStartup.cs:37`); (ii) hedef ortamın yapılandırma aracının tireli bir anahtar adını taşıyıp taşımadığı
     ölçülmedi; (iii) istemciye özel anahtar, birden çok Auth örneğinde izin kümesinin örneklerin bildirgelerinin birleşimi
     olmasını çözmez. **Bu yüzden iki seçenek birbirinin yerine geçmez (açık madde Ö-8, C-4):** istemciye özel anahtar ancak
     bir Auth testi onu gösterdikten sonra kullanılır, o zamana dek yukarıdaki boş sıra numarası kuralı geçerlidir; ve hangi
     anahtar kullanılırsa kullanılsın adım 6, **her bildirge değişikliğinden sonra** ve o ortamdaki **bütün Auth örnekleri**
     açıldıktan sonra yeniden koşar.
   - **Kiracı listesi tam yazılır.** `Tenants__0__` … `Tenants__n-1__` K-3 listesinin her kiracısı için, aynı kaynakta ve
     aynı sıra numarasının altında yazılır; o sıra numarasının altında başka kaynaktan gelen öğe kalmaz. **K-3 listesine
     yalnız etkin kiracılar girer; sistem kiracısı (`00000000-0000-0000-0000-000000000001`, `PlatformSystemTenant.cs:16`)
     girmez (rev 1.2, güvenlik F-3).** Doğrulayıcı ikisini de reddetmez (`ServiceClientRegistryValidator.cs:54-57`; T-6);
     ortam sahibi listeyi yazmadan önce her kiracının o ortamda etkin olduğunu ölçer.
   - **Gerekçe (ölçüldü):** .NET yapılandırması dizileri sıra numarasıyla, anahtar anahtar birleştirir ve sonraki kaynak
     öncekini ezer; ortam değişkenleri ve komut satırı yerel ayar dosyasının önüne geçer (`services/Diten.AuthService/src/Diten.AuthService.Api/Program.cs:29-32`
     notu: "user secrets, environment variables and the command line still win"). Kayıt bölümü sıra numaralarını
     `GetChildren()` ile okur (`ServiceClientRegistryStartup.cs:54`, `:61`, `:72`), bu yüzden boşluklu sıra (yalnız `1`)
     ayrı bir giriş olarak okunur. `Clients__0__` ile yazılan giriş yerel MDM girişinin alanlarını ezer (MDM girişi kaybolur)
     ve dosyadaki fazla `Tenants` öğeleri sessizce `svc-platform`'a geçer: istenmeyen kiracı izni (T-6).
   - **İnsana bağlı değişiklik kaydı (rev 1.2, güvenlik F-6; AUD-001).** Kayıt yolunun yazdığı kimlik ve izin satırlarının
     aktörü sistemdir (`ServiceClientRegistryReconciler.cs:43`, `:88`, `:94-101`, `:166-178`); bildirgeyi yazan insan hiçbir
     silinemeyen kayıtta yok. Bu yüzden ortam sahibi, girişi yazdığı anda ortam başına bir değişiklik kaydı satırı ekler:
     kim, ne zaman (UTC), ortam, istemci kodu, kimlik bilgisi sürümü, kiracı listesi, kullanılan sıra numarası ya da anahtar.
     **Sır, özet ve jeton yazılmaz.** Kayıt yalnız eklenir; düzeltme yeni satırdır. Kaydın yeri ortam sahibince seçilir
     (Ö-10). Adım 6'nın kontrolü bu kayda bağlanır.
4. Ham sır yalnız Platform'un sır deposuna kurulur (anahtar adları DL-6'nındır; bu paket yazmaz). **Kurulum doğrulanınca
   üretecin dosyası imha edilir (rev 1.2, güvenlik F-2):** dosya silinir; Çöp Kutusu'na taşınmaz, arşivlenmez, kopyalanmaz,
   yedeğe alınmaz. Sırrın tek kalıcı yeri Platform'un sır deposudur.
5. Auth yeniden başlatılır — **yalnız adım 3'teki sıra numarası (ya da anahtar) sayımı yapıldıktan sonra** (rev 1.2, dar
   kontrol F-2).
6. CT'nin salt okur kontrolleri (kanıt, ölçüt değil): açılış bildirimleri kimliği ve her kiracı iznini yalnız istemci koduyla
   gösterir; **girişten sonraki ilk açılışta "granted service client svc-platform for tenant …" bildirimlerinin sayısı K-3
   listesindeki kiracı sayısına tam eşittir ve kiracı kümesi K-3 listesiyle aynıdır** (`ServiceClientRegistryReconciler.cs:234-235`;
   fazla bildirim, sıra numarası çakışmasının ya da yanlış kiracı listesinin işaretidir: Auth durdurulur, ortam sahibine
   bildirilir. **İstenmeyen kiracı izni kalıcıdır (rev 1.2, dar kontrol F-2):** bildirim görüldüğünde uzlaştırıcı izni
   Mongo'ya etkin olarak yazmıştır (`ServiceClientRegistryReconciler.cs:170-179`); Auth'u durdurmak ya da bildirgeyi
   düzeltmek onu kapatmaz (uzlaştırıcı yalnız ekler, `:14-18`), kapatan onaylı yol yoktur (T-7b). **Kapatma yolu T-7b yol
   1'dir** (DL-1 çiftini geri alan değişiklik + bildirgeyi çıkarma + yeniden dağıtım; Auth sahibi ve ortam sahibi); bu, tek
   kiracıyı değil bütün `svc-platform`'u kapatır. Bu yüzden adım 3'teki sayım adım 5'ten önce zorunludur. Eksik bildirim, önceden var olan bir iznin işaretidir ve `read-grant` ile ayrıca ölçülür); aynı açılışta
   `diten-mdm-workflow` gibi var olan girişler için "differs from configuration" uyarısı (`:237-238`) yoktur; çıktıda özet, sır
   ya da jeton metni yok; `authAuditLogs`'ta iki olay türü `svc-platform` için var ve `auth.service_client.tenant_granted`
   satırlarının sayısı da K-3 listesine eşittir; Development'ta
   ortam sahibinin koştuğu `read-identity` ve `read-grant` "completed" döner. Gerçek jeton isteği (izinli kiracı + MDM hedef
   kitlesi → 200; izinsiz kiracı ve `TRUSTED_REFERENCE_DATA_CONSUMER` → 403) ham sırrı gerektirir; ortam sahibi ya da DL-6
   istemcisi koşar, CT yalnız denetim satırlarını okur. **rev 1.2 ekleri:**
   - **Dosya beyanı (güvenlik F-2):** ortam sahibi "üretecin yazdığı ham sır dosyası artık yok; kopyası, arşivi, yedeği
     alınmadı" diye beyan eder; CT beyanı kaydeder, dosyayı görmez.
   - **Değişiklik kaydıyla eşleşme (güvenlik F-6):** `authAuditLogs`'taki `svc-platform` istemci kodu ve
     `auth.service_client.tenant_granted` kiracı kümesi, adım 3'teki değişiklik kaydının kiracı listesine eşittir.
   - **Yineleme (güvenlik F-5):** bu kontroller yalnız ilk açılışta değil, **her bildirge değişikliğinden sonra** ve o
     ortamdaki **bütün Auth örnekleri** açıldıktan sonra yeniden koşar. Açılış bildirimleri örnek başınadır, her örnekte
     sayılır; denetim satırları ortak veritabanındadır ve bütün örneklerin bildirgelerinin birleşimini gösterir. Auth örnek
     sayısı ortam sahibince bildirilir (Ö-8).

**Hangi ortamlar:** K-2. Kayıt yolu her ortamda çalışır; işletim koşucusu yalnız Development'ta (ölçüldü). Development
dışında kimlik bilgisi döndürmenin yolu bu ölçümde bulunamadı; iptal yolu hiçbir ortamda yok (T-7b; Ölçülemeyenler). Bu
yüzden K-2'nin canlı kolu, canlıdan önce kurulmuş ve sınanmış bir iptal ve döndürme yoluna bağlıdır (Açık kararlar altındaki
not) ve "Canlıdan önce şartlar" listesinin tamamına.

## Ölçülemeyenler

Bu paketin ölçümüyle doğrulanamayan, ya da ölçülüp "yok" çıkan, sahibin bilgisine giden noktalar. Hiçbiri DL-1'i engellemez;
hepsi İA-1'den (canlı için canlıdan) önce kapanmalıdır.

| # | Ne | Neden ölçülemedi / ne ölçüldü | Kim taşır |
|---|---|---|---|
| Ö-1 | Development dışında kimlik bilgisi döndürme yolu | İşletim koşucusu yalnız Development'ta çalışır (`DevelopmentServiceClientOperationalProvisioningEligibility.cs:24-48`); uzlaştırıcı var olan kimliği değiştirmez (`ServiceClientRegistryReconciler.cs:14-18`). Başka yol bulunamadı | Auth sahibi (Follow-up 5; K-2 notu) |
| Ö-2 | İptal yolu (kimliği iptal etme, izni kapatma) | Hiçbir ortamda yok: `IsRevoked =`, `IsEnabled = false`, `Set(x => x.IsRevoked` / `IsEnabled` git grep → 0 (T-7b). Acil kapatma yalnız T-7b'deki iki yolla | Auth sahibi (Follow-up 5; K-2 notu) |
| Ö-3 | MDM izin listesinden Platform'u çıkarmanın biçimi ve süresi (T-7b yol 2) | MDM iç bağlantı işinin paketi bu dalda yok; FU08 deseninde liste MDM paketinin tablosudur (`MOD-0290-FU08-…md:116-124`), kod mu yapılandırma mı olduğu o pakette belirlenir | MDM sahibi |
| Ö-4 | Hedef ortamların Auth yapılandırma kaynaklarında hangi `Clients` sıra numaralarının dolu olduğu (İA-1 adım 3) | CT yalnız yerel Development'ı görür (`Clients__0__` dolu, ölçüldü); öteki ortamları ortam sahibi İA-1 sırasında sayar | Ortam sahibi |
| Ö-5 | DL-6'nın jeton ve ad önbelleklerinin kiracı anahtarlı olması (T-6 (4)) | DL-6 kodu ve tasarımı yok; MOD-0024-FU02 bu dalda yok | Platform (MOD-0024-FU02 DL-6) |
| Ö-6 | AC sabotajlarının gerçekten kırmızıya döndüğü | Sabotajlar yalnız kod okunarak kuruldu; hiçbiri koşulmadı (Implementation Notes "Koşulmayan") | DL-1 işçisi; teslim kaydı |
| Ö-7 | MOD-0262-FU01'in `TRUSTED_DOCUMENT_REPOSITORY_CONSUMER`'ı Auth hedef kitle listesine DL-1'den önce ekleyip eklemeyeceği | Bugün Auth listesinde yok (`ServiceIdentityTokenAudiencePolicy.cs:19-24`); Platform alıcısı tanımlı (`TrustedServiceTokenValidationExtensions.cs:30`). AC-2 tabana bağlı yazıldığı için iki sıra da ölçülebilir | Auth sahibi (Dependencies kuralı) |
| Ö-8 | İstemciye özel (sayısal olmayan) `Clients` anahtarının gerçekten ayrı bir giriş olarak okunduğu; hedef ortamın yapılandırma aracının tireli anahtar adını taşıdığı; o ortamdaki Auth örnek sayısı (İA-1 adım 3 ve 6; güvenlik F-5) | Okuma: okuyucu sayısal olmayan anahtarı kabul eder (`ServiceClientRegistryStartup.cs:61`, `:66`); test yok (testler yalnız sayısal sıra, `ServiceClientRegistryValidationTests.cs:325`, `Support/RegistryStartup.cs:37`); ortam aracı ve örnek sayısı depoda yok | Auth sahibi (test, C-4), ortam sahibi (araç, örnek sayısı) |
| Ö-9 | **Canlıda 5056 yalnız iç ağdan erişilir** (güvenlik F-7) | Jeton ucunu kod iç tutmaz: `[AllowAnonymous]` (`InternalServiceIdentityTokensController.cs:13`), `issue` eyleminde hız sınırı yok (`:23`; dosyada `limit` → 0, Auth'taki `AnonymousDoorLimit` bu uca uygulanmaz); her istek iki kez 100.000 turluk PBKDF2 hesaplar (`ServiceClientCredentialVerifier.cs:11`, `:18-27`, bilinmeyen istemcide `:43-47`), CPU büyütme etkisi. Gateway bu ucu yönlendirmez (`ocelot.json`'da `service-tokens` → 0); "iç" kalması yalnız dağıtıma bağlıdır, canlının ağ yapısı depoda yok | Ortam sahibi (ağ, C-5); hız sınırı ayrı Auth işi (Follow-up 8) |
| Ö-10 | İA-1 değişiklik kaydının yeri (adım 3; güvenlik F-6) | Kayıt bugün yok; silinemeyen ve yalnız eklenen bir yer gerekir; ortam başına seçilir | Ortam sahibi |
| Ö-11 | Canlı imzalayıcı adı (`iss`) ve canlı MDM doğrulayıcısının yüklediği anahtarlar (güvenlik F-8) | Geliştirme imzalayıcı adı `diten-auth-service-identity` (`DevTrustBootstrapCommand.cs:25`); imzalayıcı `iss`'i yapılandırmadan alır (`ServiceIdentityTokenIssuer.cs:30`, `:55`); K-2 her ortamda aynı istemci kodu, yani aynı `sub`. Ortamlar arası ayrım yalnız imza anahtarına dayanır; canlı yapılandırma depoda yok | Ortam sahibi, MDM sahibi (C-6) |

## Canlıdan önce şartlar

rev 1.2'de toplandı (güvenlik incelemesi `2026-12-18-9d16494a-security.md` F-1…F-8 ve rev 1.1 K-2 notu). Hiçbiri DL-1'i
engellemez ve hiçbiri DL-1'in kapsamına girmez. **İA-1'in canlı ortamda koşulması** (K-2'nin canlı kolu) bu listenin
tamamının kapanmasına bağlıdır; yerel Development kolu için yalnız İA-1 adımları geçerlidir.

| # | Şart | Kaynak | Sahip | Kapanış kanıtı |
|---|---|---|---|---|
| C-1 | Development dışında çalışan, sınanmış iptal (kimliği iptal etme, izni kapatma) ve kimlik bilgisi döndürme yolu | rev 1.1 K-2 notu; T-7b; Ö-1, Ö-2 | Auth sahibi (Follow-up 5) | Ayrı Auth paketi, kendi güvenlik incelemesi, kabul kaydı |
| C-2 | Veriş başına iz: her jeton verişi için `jti` ve kaynak adres taşıyan ya da sayaçlı iz, Auth'ta ya da MDM'de; çalınmış sırrın kullanımı Platform'un meşru kullanımından ayırt edilebilir | güvenlik F-1; T-7a | Auth sahibi ya da MDM sahibi (Follow-up 7) | Ayrı paket; C-1'e bağlı (Follow-up 5) |
| C-3 | Kiracı kapanınca `svc-platform`'un o kiracıdaki izninin kapanması, kabul ölçütüyle | güvenlik F-3; T-6 (5) | Auth sahibi (Follow-up 3 ve 5) | Kapanan kiracı için jeton isteği 403, testle |
| C-4 | Bildirge anahtarı: ya istemciye özel anahtarın ayrı giriş olarak okunduğu bir Auth testiyle gösterilir, ya da o ortamda sıra numarası kuralı (İA-1 adım 3) uygulanır; **her iki durumda** adım 6 her bildirge değişikliğinden sonra bütün Auth örneklerinde yeniden koşar | güvenlik F-5; Ö-8 | Auth sahibi (test), ortam sahibi (adım 6) | Test adı ve koşusu ya da ortam sahibinin sayım kaydı |
| C-5 | Canlıda 5056 yalnız iç ağdan erişilir; jeton ucuna hız sınırı ayrı Auth işi olarak değerlendirilir | güvenlik F-7; Ö-9 | Ortam sahibi (ağ), Auth sahibi (Follow-up 8) | Ortam sahibinin ağ beyanı; hız sınırı için Auth sahibinin kararı |
| C-6 | Ortama özel `iss` (canlı imzalayıcı adı geliştirmeninkinden farklı) ve canlı MDM doğrulayıcısının geliştirme anahtarını yüklememesi | güvenlik F-8; Ö-11; K-2 notu | Ortam sahibi, MDM sahibi | Canlı yapılandırmanın ortam sahibince beyanı; MDM iç bağlantı işinin ölçütü |
| C-7 | MDM izni `(service_name, sub)` çiftine bağlı; aynı hizmet adı, farklı `sub` → 403 negatif testi | güvenlik F-4; Runtime Constraints ölçüt (a) | MDM sahibi | MDM iç bağlantı işinin kabul kaydı (İA-1'in her ortamdaki ön koşuluyla zaten gerekli) |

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

Gateway değişikliği yok. Jeton ucu Ocelot dışındadır (FU02 §15; `ocelot.json`'da `service-tokens` → 0). **"İç kalır"
iddiasını kod zorlamaz (rev 1.2, güvenlik F-7):** uç `[AllowAnonymous]`'dır ve hız sınırı yoktur
(`InternalServiceIdentityTokensController.cs:13`, `:23`); canlıda 5056'ya yalnız iç ağdan erişilmesi dağıtıma bağlıdır (Ö-9,
"Canlıdan önce şartlar" C-5). Platform → MDM çağrısı doğrudan
`{MdmService:BaseUrl}/api/internal/v1/...` adresine gider (FU08 K-8 deseni, `MOD-0290-FU08-…md:110`); kararı MDM işi ve
DL-6'nındır. integration-agent görevi yok.

## Acceptance Criteria

AC durumu kabul kaydında izlenir (`scripts/acceptance_record.py`); burada her madde yalnız "tanımlı"dır. Her maddenin
sabotajı **üretim kodunu** bozar, test dublörünü değil; teslim kaydında "boz, kırmızı, geri koy, yeşil" olarak gösterilir.
Satır numaraları bugünkü tabandır (DL-1 düzenlemesinden sonra kayabilir; kayıt yeni satırı yazar). **Taban** = DL-1 dalının
main ile birleşme tabanı; hiçbir ölçüt sabit çift ya da hedef kitle sayısı varsaymaz. Bütün maddeler DL-1'indir.

- [ ] AC-1 (zorunlu) — **Çift tablosu tam, tabana göre:** politikanın doğru kümesi `ServiceIdentityTokenAudiencePolicyTests`'te literal yazılmış beklenen kümeye tam eşittir; beklenen kümenin tabana göre farkı tam bir giriş ekler, (`Diten.Platform`, `TRUSTED_MDM_REFERENCE_CONSUMER`), hiçbirini silmez; hedef kitle listesinin farkı +0 −0'dır. Matris tabandaki her hizmet adını ve hedef kitleyi, artı `Diten.Platform`'u kapsar (`KnownServices`'e eklenir). `PlatformServiceName` sabiti literal `"Diten.Platform"`'a eşittir. Sabotaj: (i) yeni satır kaldırılınca kırmızı; (ii) `PlatformServiceName` değeri `"Diten.PlatformService"` yapılınca kırmızı.
- [ ] AC-2 (zorunlu) — **Platform başka hedef kitle alamaz.** "Başka hedef kitle" = **tabandaki her hedef kitle, artı Diten.Platform'un tek çifti dışındakiler**: tabandaki `IsAllowedAudience` listesinin her üyesi, `TRUSTED_MDM_REFERENCE_CONSUMER` hariç. Bugün dördü: denetim, iş akışı, referans verisi, tedarikçi uygunluğu (`ServiceIdentityTokenAudiencePolicy.cs:19-24`). Liste sabit yazılmaz, testte tabandaki listeden türetilir; MOD-0262-FU01 ya da başka bir paket DL-1'den önce bir hedef kitle eklerse (örn. alıcısı Platform olan `TRUSTED_DOCUMENT_REPOSITORY_CONSUMER`, `TrustedServiceTokenValidationExtensions.cs:30`) o da kapsanır. Her X ("başka hedef kitle") için: politika düzeyinde `Diten.Platform` × X → false; işleyici düzeyinde (a) `svc-platform` (`AllowedAudience = TRUSTED_MDM_REFERENCE_CONSUMER`) X'i, X için etkin yanlış amaçlı izin satırı varken, isteyince 403 audience-not-permitted ve ret denetim satırı; (b) `AllowedAudience = TRUSTED_WORKFLOW_CONSUMER` olan kalıcı bir `Diten.Platform` kimliği, MDM hedef kitlesi için etkin izinle `TRUSTED_MDM_REFERENCE_CONSUMER` isteyince 403; (c) `Diten.MDM` hâlâ `TRUSTED_MDM_REFERENCE_CONSUMER` alamaz; (d) `AllowedAudience = X` olan kalıcı bir `Diten.Platform` kimliği, X için etkin izinle X isteyince 403 audience-not-permitted (Failure Path 2. satır). **(a) iki katmanla korunur:** çift tablosu (`IssueServiceIdentityTokenHandler.cs:77`) ve kimlik–istek eşitlik denetimi (`:78`, kimliğin hedef kitlesi MDM'dir, istek X'tir); tek katmanı bozan sabotaj (a)'yı kırmızıya çeviremez, bu yüzden (a) birleşik sabotajla ölçülür. Sabotaj: (i) tabloya `IsPair(…, PlatformServiceName, X)` eklenince, X başına ayrı koşu, politika düzeyi satırı ve (d) kırmızı; (ii) `:78` eşitlik denetimi kaldırılınca (b) kırmızı; (iii) (i) ve (ii) birlikte uygulanınca, X başına ayrı koşu, (a) kırmızı.
- [ ] AC-3 (zorunlu) — **Büyük/küçük harf ve önek biçimleri reddedilir:** `diten.platform`, `DITEN.PLATFORM`, `Diten.platform`, `Diten.Platform `, ` Diten.Platform`, `Diten.Platform\t`, `Diten.PlatformService`, `Diten.Platform.API`, `Diten.Plat`, `Diten.` × `TRUSTED_MDM_REFERENCE_CONSUMER` politika düzeyinde false; `Diten.Platform` × hedef kitlenin küçük harf (`trusted_mdm_reference_consumer`), karışık harf (`Trusted_Mdm_Reference_Consumer`), sonda boşluklu (`TRUSTED_MDM_REFERENCE_CONSUMER `), başta boşluklu (` TRUSTED_MDM_REFERENCE_CONSUMER`) ve virgüllü (`TRUSTED_MDM_REFERENCE_CONSUMER,TRUSTED_WORKFLOW_CONSUMER`) biçimleri politika düzeyinde false; `diten.platform` ve `Diten.PlatformService` hizmet adlı bildirge açılışı durdurur; `diten.platform` hizmet adlı kalıcı kimlik etkin izinle 403 alır. Sabotaj: (i) `IsPair`'daki hizmet adı karşılaştırması (`ServiceIdentityTokenAudiencePolicy.cs:58`) `OrdinalIgnoreCase` yapılınca hizmet adı büyük/küçük harf satırları kırmızı; (ii) aynı satır `serviceName.StartsWith(allowedService, StringComparison.Ordinal)` yapılınca hizmet adı önek satırları kırmızı; (iii) `IsPair`'daki hedef kitle karşılaştırması (`:59`) `OrdinalIgnoreCase` yapılınca hedef kitlenin küçük ve karışık harf satırları kırmızı; (iv) aynı satır `audience.StartsWith(allowedAudience, StringComparison.Ordinal)` yapılınca sonda boşluklu ve virgüllü hedef kitle satırları kırmızı; **(v) (rev 1.2, dar kontrol F-1)** `:58` `string.Equals(serviceName.Trim(), allowedService, StringComparison.Ordinal)` yapılınca baştaki boşluklu (` Diten.Platform`), sondaki boşluklu (`Diten.Platform `) ve sondaki sekmeli hizmet adı satırları kırmızı; **(vi)** `:58` `allowedService.StartsWith(serviceName, StringComparison.Ordinal)` yapılınca (girdi, izinli adın öneki) `Diten.Plat` ve `Diten.` satırları kırmızı; **(vii)** `:59` `string.Equals(audience.Trim(), allowedAudience, StringComparison.Ordinal)` yapılınca baştaki ve sondaki boşluklu hedef kitle satırları kırmızı. Böylece AC-3'teki her hizmet adı ve hedef kitle biçiminin en az bir ayrı sabotajı vardır: büyük/küçük harf → (i), (iii); izinli adla başlayan uzun girdi → (ii), (iv); baştaki ve sondaki boşluk → (v), (vii); izinli adın öneki olan kısa girdi → (vi). Kod okumasına göre (v)–(vii)'nin her biri adı verilen satırları kırmızıya çevirir; hiçbiri koşulmadı (Ö-6). Koşuda kırmızıya dönmeyen olursa dilim durur: ya test düzeltilir ya da teslim kaydı o biçimin ayrı sabotajı olmadığını adıyla ve açıkça yazar.
- [ ] AC-4 (zorunlu) — **Veriş:** kayıtlı `svc-platform` kimliği (`Diten.Platform`, `AllowedAudience = TRUSTED_MDM_REFERENCE_CONSUMER`), etkin kimlik bilgisi ve A kiracısı için etkin izinle 200 ve tek RS256 jeton alır: `aud = TRUSTED_MDM_REFERENCE_CONSUMER`, `service_name = Diten.Platform`, `tenant_id = A`, `sub = ServiceClientIdentityIds.FromClientCode("svc-platform")`, `iat == nbf`, `exp − nbf = 300`, tam on claim. Sabotaj: yeni satır kaldırılınca kırmızı.
- [ ] AC-5 (zorunlu) — **Kiracılar arası:** yalnız A için izinle B isteği 403 (kayıtlı istisna, 404 değil), jeton yok, sonuç tenant-grant-missing ile ret denetim satırı; gerçek Mongo izin testi `svc-platform` için A/B yalıtımını gösterir. Sabotaj: izin deposundaki kiracı süzgeci (`ServiceClientTenantGrantRepository.cs:19`) kaldırılınca kırmızı.
- [ ] AC-6 (zorunlu) — **Eksik hedef kitle değeri:** boş `AllowedAudience`'lı kalıcı `Diten.Platform` kimliği, MDM hedef kitlesi için etkin izinle 403 alır; `AllowedAudience`'sız `svc-platform` bildirgesi açılışı durdurur. Sabotaj: boş değer geri dönüşü (`ServiceIdentityTokenAudiencePolicy.cs:43`) `TrustedMdmReferenceConsumer`'a çözülecek biçime getirilince kırmızı.
- [ ] AC-7 (zorunlu) — **Kayıt ve işletim:** (`svc-platform`, `Diten.Platform`, MDM hedef kitlesi, iki kiracı) bildirgesi doğrulanır ve kimliği `FromClientCode("svc-platform")` olan bir kimliğe ve iki etkin izne uzlaşır; her oluşturmanın `auth.service_client.registered` / `auth.service_client.tenant_granted` denetim satırı vardır ve özet içermez; (`Diten.Platform`, `TRUSTED_WORKFLOW_CONSUMER`), (`Diten.Platform`, `TRUSTED_REFERENCE_DATA_CONSUMER`), (`Diten.Platform`, `TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER`) ve (`Diten.MDM`, `TRUSTED_MDM_REFERENCE_CONSUMER`) bildirgeleri açılışı giriş sırası ve alanla, değer olmadan durdurur. İşletim `read-identity` ve `read-grant` yeni çifti kabul eder; (`Diten.Platform`, `TRUSTED_REFERENCE_DATA_CONSUMER`) isteği sözleşme hatası alır. Sabotaj: kayıt doğrulayıcısının çift denetimi (`ServiceClientRegistryValidator.cs:43-44`) atlanınca, ve ayrı koşuda işletim çift denetimi (`ServiceClientOperationalProvisioningService.cs:235-236`) atlanınca, her biri bir testi kırmızıya çevirir.
- [ ] AC-8 (zorunlu) — **İmzalayıcıda derin savunma:** `ServiceIdentityTokenIssuer.Issue` doğrudan çağrıldığında (`Diten.Platform`, `TRUSTED_WORKFLOW_CONSUMER`) ve (`diten.platform`, `TRUSTED_MDM_REFERENCE_CONSUMER`) için reddeder, (`Diten.Platform`, `TRUSTED_MDM_REFERENCE_CONSUMER`) için jeton üretir; işleyici reddi bugünkü gibi 503'e eşler. Sabotaj: imzalayıcının çift denetimi (`ServiceIdentityTokenIssuer.cs:27`) kaldırılınca kırmızı.
- [ ] AC-9 (zorunlu) — **Var olan çiftler değişmez ve sızıntı yok:** tabanda doğru olan her çift hâlâ doğrudur ve aynı claim'leri üretir (AC-1'in küme farkı: silinen yok); boş `AllowedAudience`'lı MDM kimliği hâlâ `TRUSTED_AUDIT_SOURCE_INGEST`'e çözülür; `svc-platform` veriş, ret ve kayıt testlerinin yakalanan günlükleri, denetim satırları ve hata metinleri ham sırrı ve verilen jetonu içermez; AuthService paketlerinin tamamı ve Auth API Release derlemesi geçer; Platform `TrustedServiceTokenValidation` testleri değiştirilmeden koşar ve geçer. Sabotaj: (i) taban çiftlerinden biri (örn. `:35`) silinince tam küme testi kırmızı; (ii) `IssueServiceIdentityTokenHandler.cs:156`'da `ServiceIdentityTokenAudit.Metadata`'ya `request.ClientSecret` verilince ret-sırsızlık testi kırmızı.
- [ ] AC-10 (zorunlu) — **Denetim, gerçek Mongo (rev 1.2, güvenlik F-1: kodun bugünkü davranışı):** `svc-platform`'un verilen jetonları için `authAuditLogs`'ta **(istemci kodu, kiracı, hedef kitle, UTC gün) başına bir satır** vardır; reddedilen istekleri için aynı anahtar **artı sonuç kodu başına bir satır**. Satır kimliği bu anahtardan türetilir ve yoksa oluşturulur (`ServiceIdentityTokenAudit.cs:10-13`, `:43-47`; `IssueServiceIdentityTokenHandler.cs:123-128`; `AuthAuditService.cs:29-48`): aynı gün aynı anahtarla ikinci veriş yeni satır yazmaz, ilk satır yeterlidir. Satır istemci kodu, hedef kitle, UTC gün ve sonuç dışında bir şey taşımaz (`ServiceIdentityTokenAudit.cs:49-56`). **Test "her istek bir satır" iddia etmez**; veriş başına iz bu dilimin işi değildir (T-7a, Follow-up 7). Denetim yazılamazsa jeton verilmez, 503 `AuditUnavailableCode`. Sabotaj: işleyicide `TryRecordIssuedAsync` sonucu yok sayılıp jeton yine verilince (`IssueServiceIdentityTokenHandler.cs:94-98`) kırmızı.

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
| AC-2 | `ServiceIdentityTokenAudiencePolicyTests` (X listesi tabandaki `IsAllowedAudience` listesinden türetilir), `ServiceIdentityTokenHandlerTests` ((a) yanlış amaçlı izinler, (b) yanlış amaçlı kimlik, (d) `AllowedAudience = X` kimliği) | birim | S-3 X başına fazla Platform satırı → politika satırı ve (d) kırmızı; S-4 `:78` eşitlik kaldır → (b) kırmızı; S-15 S-3 + S-4 birlikte, X başına → (a) kırmızı ((a) iki katmanla korunur) |
| AC-3 | `ServiceIdentityTokenAudiencePolicyTests`, `ServiceClientRegistryValidationTests`, `ServiceIdentityTokenHandlerTests` | birim | S-5 `:58` `OrdinalIgnoreCase`; S-6 `:58` `StartsWith`; S-16 `:59` `OrdinalIgnoreCase`; S-17 `:59` `StartsWith`; S-18 `:58` `serviceName.Trim()` → boşluklu ve sekmeli hizmet adı satırları; S-19 `:58` `allowedService.StartsWith(serviceName)` → `Diten.Plat`, `Diten.`; S-20 `:59` `audience.Trim()` → baştaki ve sondaki boşluklu hedef kitle satırları |
| AC-4 | `ServiceIdentityTokenIssueTests`, `ServiceIdentityTokenSecurityContractTests` | birim / güvenlik sözleşmesi | S-1 |
| AC-5 | `ServiceIdentityTokenMongoTests` (A/B), `ServiceIdentityTokenHandlerTests` (ret denetimi) | gerçek Mongo / birim | S-7 kiracı süzgeci kaldır (`ServiceClientTenantGrantRepository.cs:19`) |
| AC-6 | `ServiceIdentityTokenHandlerTests`, `ServiceClientRegistryValidationTests` | birim | S-8 `:43` geri dönüş |
| AC-7 | `ServiceClientRegistryValidationTests`, `ServiceClientRegistryReconcilerTests`, `ServiceClientOperationalProvisioningRunnerTests` | birim | S-9 kayıt çift denetimi; S-10 işletim çift denetimi |
| AC-8 | `ServiceIdentityTokenIssueTests` | birim | S-11 imzalayıcı `:27` |
| AC-9 | FU02/FU03/FU04 paketleri; tam küme testi; AuthService paketlerinin tamamı + Release derleme; Platform `TrustedServiceTokenValidationTests` değiştirilmeden | regresyon | S-12 taban çifti sil; S-13 sır denetim metadatasına |
| AC-10 | `ServiceIdentityTokenAuditMongoTests` (`svc-platform` vakası), `ServiceIdentityTokenHandlerTests` (denetim yazılamaz) | gerçek Mongo / birim | S-14 `:94-98` denetim sonucu yok sayılır |

Yirmi sabotaj (S-1…S-20; rev 1.2'de S-18…S-20 eklendi). S-3 ve S-15 X başına birer koşudur: bugün tabanda X dört olduğundan dörder koşu; öteki on sekiz sabotaj birer koşu; toplam 18 + 4 + 4 = **26 koşu**. DL-1'den önce tabana bir hedef kitle girerse (Ö-7) S-3 ve S-15 birer koşu artar (28). Teslim kaydı X listesini tabandan yazar. Gerçek Mongo testleri testin kendi dinamik `127.0.0.1` kopya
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
- [x] "Canlıdan önce şartlar" (C-1…C-7) yazıldı; hiçbiri DL-1 kapsamına girmez (rev 1.2).
- [ ] K-1 kayıt satırı main'de, onay satırından önce.
- [x] K-5 karar kaydı (G1 sözü) — kapandı: kayıt 01 (`docs/records/decisions/2026-12/mod-0033-fu05-decisions-01.md`, `9717f5923`).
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
| **FU05 DL-1** | **~4 sa (3–6)**: sabit + bir satır (< 0,5 sa); matris ve dokuz test dosyasında `svc-platform` vakaları (FU04 ile aynı biçim); 26 sabotaj koşusu (rev 1.1: S-15…S-17, rev 1.2: S-18…S-20 eklendi); Auth paketlerinin tamamı, gerçek Mongo, Release derleme (sabit maliyet); başka paket önce birleşirse yeniden tabanlama (+0,5–1 sa) | tahmin, FU04 boyutundan |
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
   Hangi model seçilirse seçilsin, kiracı kapanınca iznin kapanması kabul ölçütüdür (rev 1.2, güvenlik F-3; T-6 (5); C-3).
4. Platform'un öteki MDM okumaları (kısa kod okuyucusu `MdmLegalEntityShortCodeReader.cs`, MOD-0040-FU02 DL-9 arka plan
   çağıranları) bu kimliği kendiliğinden kullanamaz; her biri MDM izin listesinde ayrı satır ve kendi paket onayıdır (T-8).
5. **Development dışında iptal ve döndürme yolu** (Ölçülemeyenler Ö-1, Ö-2; T-7b) — ayrı Auth işi, kendi paketi ve güvenlik
   incelemesiyle; Auth sahibine soru olarak taşınır. K-2'nin canlı kolu bu işin kabulüne bağlıdır (Açık kararlar altındaki not).
   Follow-up 7 (veriş başına iz) bu işe bağlıdır (C-1, C-2).
6. **DL-6 önbelleklerinin kiracı anahtarı** (T-6 (4), Ö-5) — MOD-0024-FU02 DL-6'nın kabul ölçütü olarak CT, Platform
   kulesine bildirir; bu paket yazmaz (XMC-001).
7. **Veriş başına jeton izi — canlıdan önce şart** (rev 1.2, güvenlik F-1; T-7a; C-2). Bugünkü iz gün başına bir satırdır
   (`ServiceIdentityTokenAudit.cs:10-13`, `:43-44`) ve çalınmış sırrın kullanımını ayırt edemez. Ayrı iş: her veriş için
   `jti` ve kaynak adres taşıyan ya da sayaçlı iz, Auth'ta ya da MDM'de; kendi paketi ve güvenlik incelemesiyle. **Follow-up
   5'e bağlıdır:** tespit, iptal ve döndürme yolu olmadan işe yaramaz; iki iş birlikte planlanır. Auth'ta kurulursa `jti`
   bugün imzalayıcıda üretilir (`ServiceIdentityTokenIssuer.cs:51`) ve işleyiciye dönmez (`IServiceIdentityTokenIssuer.cs:8`),
   kaynak adres işleyicide yok; bunların taşınması o işin kapsamıdır. **FU05 DL-1 bu izi yazmaz;** AC-10 bugünkü davranışı
   ölçer.
8. **Jeton ucuna hız sınırı** (rev 1.2, güvenlik F-7; Ö-9; C-5) — ayrı Auth işi; uç `[AllowAnonymous]` ve her istek iki
   PBKDF2 hesabı yapar. Auth sahibine soru olarak taşınır.

## Audited Events

**Servisin bugünkü denetim altyapısı:** `auth-kullanici-iletimi` kabul edilmiş (yol `b`); `auth-gunlugu` ve `auth-rbac-gunlugu`
`aday`; `auth-tedarikci-erisim-gecmisi` yol `c` (`tests/architecture/audit-ledger/Diten.AuthService.md:12-15`). Jeton verişi kayıtlı
istisnadır (`:28`, sınıf İ5).

| Komut | Olay | Nesne (tür) | Yol | Değişen alanlar | İstisna sınıfı + gerekçe |
|---|---|---|---|---|---|
| `IssueServiceIdentityTokenCommand` (değişmez; bir yeni çift) | `ServiceIdentityTokenAudit.IssuedEvent` / `DeniedEvent` (var olan) | jeton isteği (geçici) | var olan İ5 | istemci kodu, kiracı, hedef kitle, UTC gün, sonuç — **gün başına bir satır** (veriş için anahtar başına, ret için anahtar + sonuç kodu başına; `ServiceIdentityTokenAudit.cs:10-13`) | İ5 — kalıcı iş kaydı değişmez; `svc-platform` satırları var olan olaylarda görünür. Veriş başına iz yok (T-7a); canlıdan önce Follow-up 7 |

- DL-1 yazma komutu eklemez, değiştirmez.
- İA-1 kimliği ve izinleri yalnız var olan FU02 Bölüm F kayıt defteriyle oluşturur; o yol her oluşturmadan önce kendi denetim
  satırını yazar (`auth.service_client.registered`, `auth.service_client.tenant_granted`, `ServiceClientRegistryReconciler.cs:20-45`);
  değişmez. İşletim koşucusunun döndürmesi kendi günlüğüne yazılır; okumaları iz bırakmaz (İA-1 tablosu).
- Kayıt yolunun satırlarında aktör sistemdir (`system:service-client-registry`, `ServiceClientRegistryReconciler.cs:43`);
  bildirgeyi yazan insan İA-1 adım 3'teki ortam başına değişiklik kaydında tutulur (rev 1.2, güvenlik F-6; Ö-10). Bu kayıt
  kod değildir, DL-1'e girmez.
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
3. K-1 kayıt satırı main'de (K-5 kapandı: karar kaydı 01, bu paketle aynı commit); sahibin «onayla» sözü; CT-APR-01 satırı main'de.
4. İstem (prompt) → kapı → işçi (DL-1) → security-agent kod incelemesi (TK-3) → kabul → birleştirme (sahip).
5. Sonra: MDM iç bağlantı işi (MDM sahibi, Runtime Constraints (a)–(c)) → MOD-0024-FU02 DL-6.
6. En son: İA-1, K-2'deki ortamlarda; canlı ortamda yalnız "Canlıdan önce şartlar" (C-1…C-7) kapandıktan sonra.

Bugün MDM'de bu jetonu kabul eden iç uç yoktur; eşleşme o zamana dek etkisizdir (FU03'teki `Diten.GOAL` eşleşmesi gibi).

## Açık kararlar

"Sahip" sütunu = karar veren. En çok beş karar.

| # | Konu | Seçenekler | CT önerisi (karar değil) | Sahip | Ne zamandan önce |
|---|---|---|---|---|---|
| K-1 | Kayıt satırı `MOD-0033-FU05` | ayrı değişiklik, main'de · yok | Ayrı değişiklik; onay satırından önce main'de (FU04 K-7 deseni). «Onayla» sözü K-1'i kapsamaz | CT · Auth hazırlar; sahip birleştirir | onay satırı |
| K-2 | `svc-platform` istemci kodu ve hangi ortamlara girer | kod: `svc-platform` · başka; ortam: yalnız yerel Development · Development + canlı | Kod `svc-platform`, her ortamda aynı (MDM `sub`'ı koddan türetir, FU08 `:278`; kod değişirse `sub` değişir — servisler arası sözleşme). Ortam: **yalnız yerel Development**, MDM iç bağlantı işi ve DL-6 orada çalıştıktan sonra; MOD-0024-FU02 karar 3 deneme yalnız yerelde ve yapay veriyle der (`mod0024-fu02-owner-decisions-2026-12-17-01.md:33-36`). Canlı: MOD-0024-FU02 canlı kapısı (ölçüt 45, iki kayıt) geçtikten sonra, ayrı sözle; yayın Beste'dedir | Auth sahibi + MDM sahibi (kod); ortam sahibi (ortam) | İA-1 |
| K-3 | Platform için kiracı izni modeli | kiracı başına liste (FU02 F.1) · bütün kiracılar (yeni Auth işi) | Şimdi kiracı başına liste, yalnız yerel pilot kiracı(lar); "bütün kiracılar" FU05'e girmez, canlıdan önce ayrı Auth paketi + güvenlik incelemesi (Follow-up 3; T-6) | Auth sahibi | İA-1 (canlı için: canlıdan önce) |
| K-4 | Güvenlik incelemesini kim yapar | security-agent alt ajanı · Codex (yalnız inceleme) · ikisi | **security-agent** alt ajanı, yazandan ve bağımsız inceleyiciden ayrı, ipucusuz, salt okunur: (1) paket onayından önce tehdit modeli, (2) kod kabulünden önce DL-1 farkı ve sabotaj kaydı (TK-3); kayıt `docs/records/reviews/MOD-0033-FU05/`. Codex isteğe bağlı ikinci göz | Auth sahibi | paket onayı / kod kabulü |
| K-5 | G1 sözünün karar kaydı («Üçü de önerin gibi», aktarılan) | kayıt · yok | **Kapandı: kayıt 01** — `docs/records/decisions/2026-12/mod-0033-fu05-decisions-01.md` (`9717f5923`): soru metni aynen, cevap, aktaran (CT · Destek), "yalnız tüzel kişi adı için" kapsamı ve bunun MDM izin listesiyle uygulanacağı (karar 3); onay değildir | CT · Auth (yazdı); sahip (söz) | — (kapandı) |

**K-2 notu (rev 1.1, F-3; K-2'nin CT önerisi değişmedi).** K-2'nin canlı kolu ("Development + canlı") için ek ön koşul:
Development dışında çalışan, sınanmış bir **iptal** (kimliği iptal etme, izni kapatma) ve **kimlik bilgisi döndürme** yolu,
ayrı bir Auth işiyle kurulmuş olmalıdır (T-7b; Ölçülemeyenler Ö-1, Ö-2; Follow-up 5). O yol yokken canlıda tek acil kapatma
T-7b'deki iki yoldur (yeniden dağıtım ya da MDM izin listesi değişikliği). Yerel Development kolu bu nottan etkilenmez.

**K-2 notuna ek (rev 1.2, güvenlik F-8; K-2'nin CT önerisi değişmedi).** K-2 her ortamda aynı istemci kodunu, yani aynı
`sub`'ı önerir. Bu durumda ortamlar arası ayrım yalnız imza anahtarına dayanır: geliştirme imzalayıcı adı
`diten-auth-service-identity`'dir (`DevTrustBootstrapCommand.cs:25`; imzalayıcı `iss`'i yapılandırmadan alır,
`ServiceIdentityTokenIssuer.cs:30`, `:55`), anahtar karışıklığında yerel jeton canlıda kabul edilebilir. Canlı kolun ek ön
koşulu: ortama özel `iss` ve canlı MDM doğrulayıcısının geliştirme anahtarını yüklememesi ("Canlıdan önce şartlar" C-6;
Ö-11). K-2'nin canlı kolu ayrıca bütün "Canlıdan önce şartlar" listesine bağlıdır.

## Revizyon notu — rev 1.1 (2026-12-17)

rev 1 (sha256 `ea28cef4…`, commit `9717f5923`) üzerindeki bağımsız inceleme
`docs/records/reviews/MOD-0033-FU05/2026-12-17-ea28cef4.md` (KOŞULLU) bulgularının kapanışı. Her iddia rev 1.1 tabanında
(HEAD `0ac72915c`) `git grep -n` ya da numaralı okumayla ölçüldü; hiçbir şey derlenmedi, koşulmadı. Künye, tek dilim (DL-1)
ve K-1…K-4'ün CT önerileri değişmedi. Paket onaysızdır.

| Bulgu | Önem | Ne değişti | Nerede |
|---|---|---|---|
| F-1 | ORTA | AC-2 sabotajı (i) politika satırlarına ve yeni (d) vakasına (`AllowedAudience = X` olan `Diten.Platform` kimliği; Failure Path 2. satır) bağlandı. (a)'nın iki katmanla korunduğu (`IssueServiceIdentityTokenHandler.cs:77` çift tablosu + `:78` eşitlik) açıkça yazıldı; (a) (iii) = (i)+(ii) birleşik sabotajıyla (S-15, X başına) ölçülür. Test Expectations AC-2 satırı ve sabotaj sayısı (17 sabotaj, bugün 23 koşu) düzeltildi | Acceptance Criteria AC-2; Test Expectations (AC-2 satırı, sayım paragrafı); Implementation Notes tahmini |
| F-2 | ORTA | İA-1 adım 3: boş sıra numarası şartı (`Clients__1__` örneği; yerel Development'ta `Clients__0__` `diten-mdm-workflow` girişince dolu, `DevTrustBootstrapCommand.cs:265-277`), kiracı listesinin tam yazılması, gerekçe (`Program.cs:29-32` birleşme ve öncelik; `ServiceClientRegistryStartup.cs:54`, `:61`, `:72` `GetChildren()`). Adım 6: ilk açılıştaki `svc-platform` izin bildirimi sayısı ve kiracı kümesi K-3 listesine tam eşit; `tenant_granted` denetim satırı sayısı da | İA-1 adım 3 ve 6 |
| F-3 | ORTA | T-7b iptal satırı eklendi: bugün iptal yolu yok (`IsRevoked =` → 0, `IsEnabled = false` → 0, `Set(x => x.IsRevoked` / `IsEnabled` → 0); iki acil kapatma yolu sahipleriyle (Auth sahibi: DL-1 geri alma + bildirgeyi çıkarma + yeniden dağıtım; MDM sahibi: izin listesinden çıkarma); ≤ 300 s kalan jeton penceresi. Canlı öncesi iptal ve döndürme yolu K-2'ye bağlandı (K-2 notu, Follow-up 5). T-6'ya (4) DL-6 jeton ve ad önbelleğinin kiracı anahtarlı olması şartı. "Ölçülemeyenler" bölümü (Ö-1…Ö-7) eklendi; İA-1 "Hangi ortamlar" ve Follow-up 5 ona atıf yapar | Tehdit modeli (T-6, T-7, T-7b, kalan risk); İA-1 "Hangi ortamlar"; Ölçülemeyenler; Follow-up 5–6; Açık kararlar altındaki K-2 notu |
| F-4 | DÜŞÜK | Başlık notundaki "karar kaydı yok" metni karar kaydı 01'e (`docs/records/decisions/2026-12/mod-0033-fu05-decisions-01.md`) bağlandı; K-5 "kapandı: kayıt 01"; hazır listesindeki K-5 maddesi işaretlendi; T-8 ve Sıra 3 buna göre. DCP-002 kanıtı depodaki `DISCOVERY.txt` ile eşitlendi: rapor-sha256 `de85f331…`, raporun HEAD satırı `c42d90f9d…`, dört `EKSİK` satırı | Başlık notu (Dayanak, DCP-002 kanıtı); Tehdit modeli T-8; Ready-for-dev Checklist; Sıra 3; Açık kararlar K-5 |
| F-5 | DÜŞÜK | AC-2 "tabandaki her hedef kitle, artı Diten.Platform'un tek çifti dışındakiler" olarak, tabandaki `IsAllowedAudience` listesinden türetilen X ile yazıldı; MOD-0262-FU01'in `TRUSTED_DOCUMENT_REPOSITORY_CONSUMER`'ı önce eklemesi kapsandı (Ö-7). AC-3'e `:59` için `OrdinalIgnoreCase` sabotajı (S-16) ve hedef kitle biçimleri adıyla eklendi; ayrıca `:59` `StartsWith` sabotajı (S-17) sonda boşluklu ve virgüllü biçimler için | Acceptance Criteria AC-2, AC-3; Test Expectations AC-3 satırı |

Değişmeyen: künye (frontmatter), Teslim dilimleri (DL-1 tek dilim), K-1…K-4'ün CT önerileri, AC-1 ve AC-4…AC-10, Runtime
Constraints, Repo Scope, Protected Paths.

## Revizyon notu — rev 1.2 (2026-12-18)

rev 1.1 (sha256 `9d16494a…`, commit `05a45bf5c`) üzerindeki iki incelemenin bulgularının kapanışı: security-agent güvenlik
incelemesi `docs/records/reviews/MOD-0033-FU05/2026-12-18-9d16494a-security.md` (KOŞULLU; "G-" önekiyle) ve CT-APR-02 dar
kontrolü `docs/records/reviews/MOD-0033-FU05/2026-12-18-9d16494a.md` (UYGUN; "D-" önekiyle). Her kod atfı rev 1.2 tabanında
(HEAD `ee8909488`, `origin/main` `b33340d11`) numaralı okumayla ya da `git grep -n` ile ölçüldü; hiçbir şey derlenmedi,
koşulmadı, hiçbir sabotaj uygulanmadı. Künye, tek dilim (DL-1), DL-1'in kod kapsamı (Auth'ta tek satırlık çift; üretim
dosyası ve test dosyaları listesi aynı) ve K-1…K-4'ün CT önerileri değişmedi. **Paket onaysızdır.**

| Bulgu | Önem | Ne değişti | Nerede |
|---|---|---|---|
| G F-1 | ORTA | AC-10 koda uyduruldu: veriş için (istemci kodu, kiracı, hedef kitle, UTC gün) başına bir satır, ret için aynı anahtar + sonuç kodu başına bir satır (`ServiceIdentityTokenAudit.cs:10-13`, `:43-47`; `IssueServiceIdentityTokenHandler.cs:123-128`; `AuthAuditService.cs:29-48`); testin "her istek bir satır" iddia etmeyeceği açıkça yazıldı. T-7a "tespit" satırı: bugün Auth'ta çalınmış sırrın kullanımını ayırt eden iz yok. Follow-up 7: veriş başına `jti` ve kaynak adres taşıyan ya da sayaçlı iz, Auth'ta ya da MDM'de, canlıdan önce şart, Follow-up 5'e bağlı (C-2). DL-1 bu izi yazmaz; kapsam büyümedi | AC-10; Tehdit modeli T-7a ve kalan risk; Dependencies "Denetim"; Audited Events; Follow-up 5 ve 7; Canlıdan önce şartlar C-2 |
| G F-2 | ORTA | İA-1 adım 2: üretecin dosya yolu hiçbir git çalışma ağacında (`git -C <klasör> rev-parse --is-inside-work-tree` hata verir) ve eşitlenen klasörde (Masaüstü/Belgeler iCloud, iCloud Drive, Google Drive, OneDrive, Dropbox) olmaz (`GeneratorCommand.cs:40-50`, `:66`; `OwnerOnlyFile.cs:15-52`). Adım 4: sır depoya kurulunca dosya imha edilir; arşivlenmez, kopyalanmaz, yedeğe alınmaz. Adım 6: ortam sahibinin "dosya artık yok" beyanı | İA-1 adım 2, 4, 6 |
| G F-3 | DÜŞÜK | T-6'ya "kiracı kapanınca izin açık kalır" tehdidi ve (5) kapanış; İA-1 adım 3: K-3 listesinde yalnız etkin kiracılar, sistem kiracısı (`PlatformSystemTenant.cs:16`) yok (doğrulayıcı reddetmez, `ServiceClientRegistryValidator.cs:54-57`); kiracı kapanınca iznin kapanması canlıdan önce kabul ölçütü | Tehdit modeli T-6; İA-1 adım 3; Follow-up 3; C-3 |
| G F-4 | DÜŞÜK | MDM ölçüt (a)'ya negatif test: aynı hizmet adı, farklı `sub` → 403 (`ServiceClientRegistryValidator.cs:61` yalnız istemci kodu tekrarını engeller). T-7b yol 1 tek yönlü: döndürme yalnız Development'ta ve çift açıkken (`ServiceClientOperationalProvisioningService.cs:235`); canlıda Ö-1/Ö-2 kapanmadan geri alınamaz; tek kurtarma yeni istemci kodu + MDM'de `sub` değişimi | Runtime Constraints ölçüt (a); Tehdit modeli T-7b; C-7 |
| G F-5 | DÜŞÜK | `ServiceClientRegistryStartup.cs:54-75` okundu: okuyucu sayısal olmayan anahtarı ayrı giriş olarak kabul eder (`:61`, `:66`), ama test yok, ortam aracının tireli adı taşıması ve örnek sayısı ölçülmedi, istemciye özel anahtar çok örnekli birleşimi çözmez. Sonuç: istemciye özel anahtar ancak bir Auth testiyle gösterilince kullanılır (açık madde Ö-8); her iki durumda adım 6 her bildirge değişikliğinden sonra bütün Auth örneklerinde yeniden koşar | İA-1 adım 3 ve 6; Ölçülemeyenler Ö-8; C-4 |
| G F-6 | DÜŞÜK | İA-1 adım 3'e ortam başına insana bağlı değişiklik kaydı (kim, ne zaman, istemci kodu, kimlik bilgisi sürümü, kiracı listesi, sıra/anahtar; sır, özet, jeton yok; yalnız eklenir); adım 6 kontrolü bu kayda bağlandı; kaydın yeri açık (Ö-10) | İA-1 adım 3 ve 6; Audited Events; Ö-10 |
| G F-7 | DÜŞÜK | "Jeton ucu iç kalır" iddiasının kodla zorlanmadığı yazıldı (`InternalServiceIdentityTokensController.cs:13`, `:23`; PBKDF2 `ServiceClientCredentialVerifier.cs:11`, `:18-27`, `:43-47`); Ölçülemeyenler'e "canlıda 5056 yalnız iç ağdan" (ortam sahibi); hız sınırı ayrı Auth işi | Gateway / API Routing Decision; Ö-9; Follow-up 8; C-5 |
| G F-8 | DÜŞÜK | K-2 notuna ek: aynı `sub` ile ortamlar arası ayrım yalnız imza anahtarına dayanır (`DevTrustBootstrapCommand.cs:25`; `ServiceIdentityTokenIssuer.cs:30`, `:55`); canlıdan önce ortama özel `iss` ve canlı MDM doğrulayıcısının geliştirme anahtarını yüklememesi şart. K-2'nin CT önerisi değişmedi | Açık kararlar altındaki K-2 notu eki; Ö-11; C-6 |
| D F-1 | DÜŞÜK | AC-3'e üç sabotaj: (v)/S-18 `:58` `serviceName.Trim()`, (vi)/S-19 `:58` `allowedService.StartsWith(serviceName)`, (vii)/S-20 `:59` `audience.Trim()`; okumaya göre baştaki boşluklu `Diten.Platform`, `Diten.Plat`, `Diten.` ve baştaki boşluklu hedef kitle satırları kırmızıya döner; kırmızı vermeyen olursa ayrı sabotajı olmadığı teslim kaydında açıkça yazılır. Sayım: 20 sabotaj, bugün 26 koşu (Ö-7 ile 28) | AC-3; Test Expectations (AC-3 satırı, sayım paragrafı); Implementation Notes tahmini |
| D F-2 | DÜŞÜK | İA-1 adım 6: istenmeyen kiracı izni kalıcıdır (`ServiceClientRegistryReconciler.cs:170-179`, `:14-18`); kapatma yolu T-7b yol 1. Adım 3'teki sayım adım 5'teki yeniden başlatmadan önce zorunlu kontrol | İA-1 adım 3, 5, 6 |
| D F-3 | DÜŞÜK | T-7b "Döndürme penceresi": eski sır döndürmeden sonra 300 s geçerli (`ServiceClientOperationalProvisioningService.cs:84`, `ServiceClientCredentialVerifier.cs:23-27`), jeton 300 s yaşar, açık pencere ≈ 600 s; yol 1'de çift `PreviousValidUntilUtc` geçmeden yeniden açılmaz; döndürme çift açıkken yapılabildiğinden bugünkü uygulanabilir biçim: yol 2 döndürme boyunca ve `PreviousValidUntilUtc` + 300 s dolana dek kapalı, yoksa yeni istemci kodu | Tehdit modeli T-7b; kalan risk |

Eklenen bölüm: "Canlıdan önce şartlar" (C-1…C-7; C-1 rev 1.1 K-2 notundan taşındı). Ready-for-dev Checklist'e bir satır,
Sıra 6'ya canlı koşulu eklendi.
