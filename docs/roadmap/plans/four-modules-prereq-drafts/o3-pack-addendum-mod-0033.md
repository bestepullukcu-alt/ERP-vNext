# Ö-3 A: MOD-0033 eki, tam metin (servis–alıcı çiftleri)

> **TASLAK, onay değil.** Paket değildir; kod, kimlik ayırma, sır ya da dağıtım izni vermez. Hazırlık tarihi: 2026-12-25.
> Kod ve belgeler okundu (`origin/main` `b321fb4b6`); derleme ve test koşulmadı. Saatler ajan süresidir ve tahmindir. **[öneri]** yazan adlar «onayla» ile kesinleşir.

## Kısa cevap

- **Ne:** kimlik servisi, İK servisine üç, Platform'a bir "şu alıcıya gidebilir" hakkı verir. Kod olarak tek dosyada dört satır, üç ad ve testler.
- **Nereye:** MOD-0033 altında **yeni ek paket** (**ID: ayrılacak**). Onaylı paketlerin hiçbirine dokunulmaz.
- **Dördüncü çift MOD-0033-FU05'ten sonra girer.** Önce girerse FU05'in onaylı metni değişir ve onayı düşer. İlk üç çift FU05'i bozmaz.
- **Beşinci çift (İzin) bu metinde yok.** B2'de gerekmez; hazır metni sonda, ayrı işaretlidir.
- **Saat:** 2,5–4. İlk çift tek başına 1,5–2.

**Örnek.** İK uzmanı forma "Ayşe" yazar. Uzmanın rehber izni yoktur; soruyu İK servisi kendi adıyla sorar. Kimlik servisi bugün İK servisini tanımadığı için belirteç vermez.

## Neden yeni ek paket

| Yol | Sonuç |
|---|---|
| **Yeni ek paket (öneri)** | Emsal budur: FU03, FU04 ve FU05'in her biri kendi çiftini ayrı paketle ekledi. Eski onaylar yerinde kalır |
| FU03'ü ya da FU04'ü değiştirmek | Kodları ana dalda. Paket değişince bugünkü onay satırı düşer, bir şey kazanılmaz |
| MOD-0033 ana paketi | Kota modelini anlatır, `in-progress`; servis belirteci konusu değil |

**Düzeltme.** Önceki taslaklar FU05 için "onaysız" izlenimi veriyordu. Ölçüldü: FU05 sürüm 1.2'nin (`21412ed352cd…`) onay satırı ve incelemesi kendi dalında var (`chore/auth/mod0033-fu05-mod0018-fu33-approval`).
Ana dala girmemiş, kodu hiçbir yerel ya da uzak dal ucunda görülmedi (son çekilen bilgiye göre).

---

## BÖLÜM 1 — Pakete girecek tam metin

Dosya adı kimlik ayrılınca verilir. `<ID>` yerine ayrılan numara yazılır; başka boşluk yoktur.

~~~~markdown
---
id: <ID>
name: HCM and Platform Service Client Audience Pairs
parent: MOD-0033
domain: platform-shared-services
service: Diten.AuthService
shell: none
golden_reference: none
entity_base: GlobalEntityBase
status: draft
owner: auth-owner
branch: feature/pss/<ID>-hcm-service-pairs
started: 2026-12-29
target: 2026-12-30
form_field_count: 0
---

# <ID>: İK ve Platform servis çiftleri

> Golden Reference: ikisi de değil. Ekran, form ve liste yok.
> `GlobalEntityBase` FU02'den gelir ve değişmez: servis kimliği kiracı kaydı değildir. Kiracı hakkı ayrı `ServiceClientTenantGrant : EntityBase` satırındadır.
> Bu metne onay; sır, istemci bildirgesi, kiracı hakkı, veri değişikliği, servis başlatma ya da dağıtım izni vermez.

## Module Summary

Kimlik servisi, kapalı bir tabloda yazılı (servis adı, kitle) çiftlerine 300 saniyelik belirteç verir. Bugün tabloda yedi çift var. Bu paket dört çift ekler:

| # | İstemci kodu | `service_name` | `audience` | Alıcı | Dilim |
|---|---|---|---|---|---|
| 1 | `svc-hcm-directory` | `Diten.HCM` | `TRUSTED_ORGANIZATION_DIRECTORY_CONSUMER` (yeni) | Platform, kişi ve birim rehberi | DL-1 |
| 2 | `svc-hcm-workflow` | `Diten.HCM` | `TRUSTED_WORKFLOW_CONSUMER` | Platform, onay motoru | DL-2 |
| 3 | `svc-hcm-mdm` | `Diten.HCM` | `TRUSTED_MDM_REFERENCE_CONSUMER` | MDM, şirket denetimi | DL-2 |
| 4 | `svc-platform-hcm-usage` | `Diten.Platform` | `TRUSTED_HCM_DIRECTORY_USAGE_CONSUMER` (yeni) | İK servisi, "bu pozisyon kullanılıyor mu" | DL-3 |

Bir istemci yalnız bir kitle alır; bu yüzden İK servisinin üç ayrı istemcisi vardır. Kod girdiğinde çiftler tek başına hiçbir veriyi açmaz: istemci bildirgesi, kiracı hakkı ve alıcı uç ayrıca gerekir.

## Ownership and Boundaries

- MOD-0033 çift tablosunun, kitle listesinin, istemci kimliğinin ve kiracı hakkının sahibidir.
- "Bu belirteçle ne okunabilir" sorusunu **alıcı** yanıtlar: rehber uçları Ö-4 (MOD-0288), motor MOD-0023-FU06, MDM uçları MOD-0290-FU08 ve Ö-10, kullanım ucu MOD-0251. Alıcı hem kitleye hem servis adına hem istemci kimliğine (`sub`) bakar.
- Bir kitle bir alıcı yeteneğini adlandırır. Rehber için iş akışı kitlesi kullanılmaz: aynı kitleyi `Diten.MDM` de taşır, ona kişi rehberi açılmış olurdu.
- Bu paket Platform, MDM ve HCM dosyalarına dokunmaz (XMC-001).

## Owned Objects

- İki servis adı sabiti: `HcmServiceName = "Diten.HCM"`, `PlatformServiceName = "Diten.Platform"`. İkincisi FU05 ile ana dala girmişse yeniden tanımlanmaz, var olan kullanılır.
- İki yeni kitle sabiti: `TrustedOrganizationDirectoryConsumer`, `TrustedHcmDirectoryUsageConsumer`.
- Dört izinli çift.
- Yeni varlık, koleksiyon, dizin, uç, izin anahtarı, komut ya da ayar modeli yok.

## Entity Fields

Değişmez. `ServiceClientIdentity` bir servis adı ve bir kitle taşır. İstemci kodu her ortamda aynıdır; belirteçteki `sub` koddan türetilir (`ServiceClientIdentityIds.FromClientCode`), kod değişirse alıcılardaki sabit değer de bozulur.

## Repo Scope

Üretim, tek dosya: `services/Diten.AuthService/src/Diten.AuthService.Application/Features/ServiceIdentityTokens/ServiceIdentityTokenAudiencePolicy.cs`

Testler (var olan dokuz dosya genişler):

- `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/ServiceIdentityTokens/`: `ServiceIdentityTokenAudiencePolicyTests.cs`, `ServiceIdentityTokenHandlerTests.cs`, `ServiceIdentityTokenIssueTests.cs`,
  `ServiceIdentityTokenSecurityContractTests.cs`, `ServiceIdentityTokenMongoTests.cs`, `ServiceClientOperationalProvisioningRunnerTests.cs`
- `services/Diten.AuthService/tests/Diten.AuthService.ServiceClientRegistry.Tests/`: `ServiceClientRegistryValidationTests.cs`, `ServiceClientRegistryReconcilerTests.cs`, `ServiceIdentityTokenAuditMongoTests.cs`

Politikayı çağıran sınıflar düzenlenmez. Bir test bunun gerektiğini gösterirse dilim durur ve kapsam yeniden onaya gider.

## Protected Paths

Repo Scope'ta sayılmayan her yol. Adıyla: `services/Diten.Platform/**`, `services/Diten.MdmService/**`, `services/Diten.HcmService/**`, `services/Diten.AuthService/tools/**`, `scripts/dev/setup-service-trust.sh`,
`gateway/**`, `frontend/**`, her `appsettings*.json`, `.antigravity/**`, `execution/approvals/**`, `execution/registries/**`, MOD-0033 ailesinin öteki paketleri. Doğrudan Mongo yazımı yok.

## Dependencies

- MOD-0033-FU02, FU03, FU04: ana dalda, değişmeden kullanılır.
- **MOD-0033-FU05 aynı dosyaya dokunur.** Bu dosyada bir seferde bir değişiklik yapılır; her dilim bir öncekinin birleştiği tabandan açılır.
- **DL-3, FU05'in kodu tabandayken başlar.** Sahip DL-3'ü öne almak isterse önce FU05 metni yeni sürüm ve yeni onay alır.
- Kod dağıtılmadan istemci bildirgesi eklenmez: kayıt doğrulayıcısı bilinmeyen çiftte kimlik servisini açılışta durdurur (`ServiceClientRegistryValidator.cs:41-44`).

## Runtime Constraints

- Belirteç sözleşmesi değişmez: `POST /api/internal/v1/auth/service-tokens/issue`; başlıklar `X-Service-Client-Id`, `X-Service-Client-Secret`; gövde yalnız `tenantId` ve `audience`; RS256, 300 saniye, bir kiracı, bir kitle.
- Tablo kapalı, tam ve harfe duyarlıdır: taban tablo değişmeden, artı dilimin çiftleri. Joker, önek, ayarla genişleme yok.
- `Diten.HCM` yalnız üç kitlesini alır. `Diten.Platform`, tabandaki çiftleri dışında yalnız `TRUSTED_HCM_DIRECTORY_USAGE_CONSUMER` alır; kendisinin alıcı olduğu denetim, iş akışı, referans verisi ve rehber kitlelerini alamaz.
- Çiftin kodda sabit olması bilerektir (SEC-001 sapması, FU04 ile aynı gerekçe): ayar dosyası kimin hangi belirteci alacağını genişletemez. Sabitte sır yoktur.
- Kiracı hakkı olmayan istek 403 alır, 404 değil. Bu FU02'den beri kayıtlı istisnadır: uç kiracı kaydı okumaz.

**Tehdit özeti**

| Tehdit | Karşılık | Kalan risk |
|---|---|---|
| İK servisi ele geçirilir, rehbere ve motora ulaşır | Üç ayrı sır; her belirteç tek alıcı, tek kiracı, 300 saniye | Süreç ele geçerse üç sır birlikte gider |
| İş akışı belirteci rehberde kullanılır | Ayrı kitle; alıcı kitleyi tam eşitlikle ister | Alıcının kendi testi (Ö-4) |
| Aynı servis adıyla ikinci istemci bildirilir | Alıcı `sub` değerini de sabitler | Alıcı paketinde yazılmalı; bu paket yazamaz |
| Sır çalınır | Döndürme FU02 Bölüm E | Anında iptal yolu bugün yok; veriş izi gün başına bir satırdır, kötüye kullanım seçilemez. Canlıdan önce FU05'in C-2 işi gerekir |
| Kiracı kapanır, hakkı açık kalır | Bugün kendiliğinden kapanmaz (FU05 T-6) | Kapanışta elle kapatılır; sahibin bilgisine |

Ham sır ve belirteç hiçbir günlüğe, denetim satırına, hata metnine, teste ya da rapora yazılmaz.

## Layout & Shell Contract

Uygulanmaz: ekran yok, Razor layout yok.

## Backend File Convention

Yeni klasör, komut, sorgu ya da işleyici yok. Var olan politika dosyası genişler.

## Frontend File Contract

Uygulanmaz.

## Validation Rules

| Alan | Kural | Nerede | Hata |
|---|---|---|---|
| `audience` (gövde) | kapalı listenin tam üyesi | istek doğrulayıcısı | 400 |
| (servis adı, kitle) | tabloda | işleyici; kayıt; imzalayıcı | 403; açılış durur; 503 |
| istemcinin kitlesi = istenen kitle | tam eşitlik | işleyici | 403 |
| (kiracı, istemci, kitle) hakkı | etkin satır var | işleyici | 403 |

## Failure Path to Verify

Yanlış harf (`diten.hcm`), önekli ad (`Diten.HcmService`), başka istemcinin kitlesi, kiracı hakkı yok, boş kalıcı kitle, bilinmeyen istemci, yanlış sır, denetim yazılamıyor (503, belirteç verilmez).

## Authorization Convention

Kullanıcı izni yok, yeni izin anahtarı yok. Yetki: istemci sırrı + kapalı çift + kiracı hakkı.

## Gateway / API Routing Decision

Gerekmez. `ocelot.json` değişmez; belirteç ucu dışarı açılmaz.

## Acceptance Criteria

Her ölçüt dilimin **kendi** çiftleri için koşar; "taban", dilim dalının ana dalla birleşme tabanıdır.

- [ ] AC-1 (zorunlu) — [DL-1, DL-2, DL-3] Politikanın doğru kümesi, testte tek tek yazılmış beklenen kümeye tam eşittir; tabana göre fark yalnız dilimin çiftleridir, silinen çift yoktur. `KnownServices` listesine `Diten.HCM` ve `Diten.Platform` eklenir. Sabotaj: yeni satır silinir; ayrıca servis adı `"Diten.HcmService"` yapılır.
- [ ] AC-2 (zorunlu) — [DL-1, DL-2, DL-3] Kitle listesinin tabana göre farkı DL-1'de bir, DL-2'de sıfır, DL-3'te bir yeni kitledir. Sabotaj: listeye fazladan bir kitle eklenir.
- [ ] AC-3 (zorunlu) — [DL-1, DL-2] `Diten.HCM`, o dilime kadar kendisine yazılmamış her kitle için reddedilir: denetim, referans verisi, tedarikçi uygunluğu ve İK kullanım kitlesi her dilimde; iş akışı ve MDM kitlesi DL-1'de. Liste testte politikadan türetilir. Sabotaj: `Diten.HCM` × her kitle.
- [ ] AC-4 (zorunlu) — [DL-2] Rehber istemcisi iş akışı kitlesini, iş akışı istemcisi rehber kitlesini isteyince, yanlış kitle için etkin hak satırı olsa bile 403 alır. Sabotaj: işleyicideki kitle eşitliği kaldırılır.
- [ ] AC-5 (zorunlu) — [DL-3] `Diten.Platform`, tabandaki çiftleri ile yeni çifti dışında hiçbir kitleyi alamaz; rehber ve iş akışı kitlesi buna dahildir. Sabotaj: `Diten.Platform` × `TRUSTED_ORGANIZATION_DIRECTORY_CONSUMER` eklenir.
- [ ] AC-6 (zorunlu) — [DL-1, DL-2, DL-3] Servis adının ve kitlenin küçük harf, boşluklu, önekli, sonekli ve virgüllü biçimleri reddedilir. Sabotaj: karşılaştırma harf duyarsız yapılır.
- [ ] AC-7 (zorunlu) — [DL-1, DL-2, DL-3] Hakkı olan istemci 200 ve tek belirteç alır: kitle, servis adı, kiracı ve `sub` beklenen değerdir, ömür 300 saniyedir. Sabotaj: yeni satır silinir.
- [ ] AC-8 (zorunlu) — [DL-1, DL-2, DL-3] Yalnız A kiracısına hakkı olan istemci B için 403 alır; gerçek Mongo ile ölçülür. Sabotaj: hak deposundaki kiracı süzgeci kaldırılır.
- [ ] AC-9 (zorunlu) — [DL-1, DL-2, DL-3] Dilimin istemci kodlarıyla yazılmış bildirge kabul edilir ve bir kimlik ile kiracı başına bir hak oluşturur. Tabloda olmayan çift taşıyan bildirge açılışı durdurur; iletide değer yoktur. Sabotaj: kayıt doğrulayıcısının çift denetimi atlanır.
- [ ] AC-10 (zorunlu) — [DL-1, DL-2, DL-3] İmzalayıcı doğrudan çağrıldığında da tabloda olmayan çifti reddeder. Sabotaj: imzalayıcının çift denetimi kaldırılır.
- [ ] AC-11 (zorunlu) — [DL-1, DL-2, DL-3] Tabandaki her çift aynı alanlarla belirteç üretir; boş kalıcı kitle hâlâ `TRUSTED_AUDIT_SOURCE_INGEST` okunur. Yakalanan günlük ve denetim satırlarında ham sır ve belirteç yoktur. Kimlik servisi testleri ve Platform'un servis belirteci testleri yeşildir. Sabotaj: tabandan bir çift silinir.

## Test Expectations

Birim (tablo ve harf biçimleri), işleyici, imzalayıcı, kayıt doğrulayıcısı, gerçek Mongo (hak ve denetim). Her sabotaj ayrı koşulur, kırmızı görülür, geri alınır ve rapora yazılır. Alıcı uçlarla uçtan uca kanıt bu pakette değil, alıcı paketlerdedir.

## Ready-for-dev Checklist

- [ ] Kimlik ayrıldı, `verify_module_id.py --check-id` ön kontrolü yeşil, kayıt defterinde satır var
- [ ] Dört istemci kodu, iki servis adı ve iki yeni kitle adı sahipçe onaylandı
- [ ] Bağımsız inceleme ve güvenlik incelemesi tamam; onay satırı bu sürümün sha256'sını taşır
- [ ] DL-3 için: FU05 kodu tabanda

## Implementation Notes

Yeni sabitler var olanların yanına, yeni satırlar tablonun sonuna eklenir. Paketin plan satırı yoktur; dilimler MOD-0251'in ön koşulu Ö-3'ten gelir.

**İşletim adımı (kod değil, ayrı izin).** Ortam başına dört istemci: `service-trust-chain-runbook.md` "Auth — declare the client" adımıyla kod, servis adı, kitle, özet, sürüm ve kiracı listesi yazılır; ham sır yalnız çağıran servisin sır deposunda durur.
Önce kod dağıtılır, sonra bildirge eklenir. Alıcı uç hazır değilken bildirge eklenmez.

**Geri alma.** Önce çağıran servis kapatılır, sonra istemci bildirgesi ayardan çıkarılır, en son kod geri alınır. Sıra bozulursa kimlik servisi açılmaz. Veritabanındaki kimlik ve hak satırları kalır ama çift tabloda olmadığı için belirteç üretmez. Şema ve veri değişikliği yoktur.

## Follow-up Items

- İzin için Platform → İK özet çifti: ayrı sürüm ve ayrı onay.
- Anında iptal yolu ve veriş başına iz: FU05'in canlı öncesi şartları.
- Kapanan kiracının hakkını kapatma.

## Audited Events

| Komut | Olay | Yol ya da istisna |
|---|---|---|
| `IssueServiceIdentityTokenCommand` | var olan veriş ve ret olayları | Değişmez; kayıtlı istisna İ5 (`tests/architecture/audit-ledger/Diten.AuthService.md`) |

Yeni yazma komutu yoktur. Bildirge uzlaştırması bugünkü denetim olaylarını yazar.

## Teslim dilimleri

| dilim | ad | kapsadığı bölümler | ölçütler | gerekli kanıt seviyesi | plan yetenek kimliği | plan MVP |
|---|---|---|---|---|---|---|
| DL-1 | Çekirdek: İK rehber çifti (1) | Owned Objects, Repo Scope, Validation Rules | AC-1…3, 6…11 | otomatik test, gerçek Mongo | plan kimliği yok | plan satırı yok |
| DL-2 | İK iş akışı ve MDM çiftleri (2, 3) | Owned Objects, Repo Scope, Validation Rules | AC-1…4, 6…11 | otomatik test, gerçek Mongo | plan kimliği yok | plan satırı yok |
| DL-3 | Platform kullanım çifti (4); FU05'ten sonra | Owned Objects, Repo Scope, Validation Rules | AC-1, 2, 5…11 | otomatik test, gerçek Mongo | plan kimliği yok | plan satırı yok |
~~~~

---

## BÖLÜM 2 — Eski ve yeni cümleler

### 2.1 Kod: `ServiceIdentityTokenAudiencePolicy.cs`

| Satır | Bugün | Yeni |
|---|---|---|
| 9'dan sonra | `public const string GoalServiceName = "Diten.GOAL";` | Artı DL-1: `public const string HcmServiceName = "Diten.HCM";` · DL-3 (FU05 eklemediyse): `public const string PlatformServiceName = "Diten.Platform";` |
| 17'den sonra | `public const string TrustedSupplierEligibilityConsumer = …;` | Artı DL-1: `TrustedOrganizationDirectoryConsumer = "TRUSTED_ORGANIZATION_DIRECTORY_CONSUMER"` · DL-3: `TrustedHcmDirectoryUsageConsumer = "TRUSTED_HCM_DIRECTORY_USAGE_CONSUMER"` |
| 24 | `\|\| string.Equals(audience, TrustedSupplierEligibilityConsumer, StringComparison.Ordinal);` | Aynı satır, ardından yeni kitlelerin aynı biçimdeki satırları; noktalı virgül sona |
| 37 | `\|\| IsPair(serviceName, audience, SupplyChainServiceName, TrustedSupplierEligibilityConsumer);` | Aynı satır, ardından DL-1: `IsPair(…, HcmServiceName, TrustedOrganizationDirectoryConsumer)` · DL-2: `(…, HcmServiceName, TrustedWorkflowConsumer)` ve `(…, HcmServiceName, TrustedMdmReferenceConsumer)` · DL-3: `(…, PlatformServiceName, TrustedHcmDirectoryUsageConsumer)` |

`Audience_list_is_exactly_the_expected_literals` ve `Pair_table_allows_exactly_the_expected_pairs` testlerinin beklenen listeleri aynı commit'te büyür.

### 2.2 Kayıt defteri

`execution/registries/module-id-registry.md`, 139. satırdan (MOD-0033-FU04) sonra, onaydan **önce** ayrı commit. Eski: satır yok. Yeni:

```text
| <ID> | HCM and Platform Service Client Audience Pairs | hcm-platform-service-client-audience-pairs | Follow-up | draft |  | MOD-0033 | platform-shared-services | <ön kontrol çıktısı ve tarihi> |
```

### 2.3 Yalnız DL-3 FU05'ten önce istenirse: FU05 metni

Önerilmez. Satırlar FU05 sürüm 1.2'nindir (`21412ed352cd…`, kendi dalında).

| Satır | Eski | Yeni |
|---|---|---|
| 143 | "**Platform başka hiçbir hedef kitleyi alamaz:** denetim (…), iş akışı (…)," | "**Platform, tabandaki çiftleri dışında** başka hiçbir hedef kitleyi alamaz: denetim (…), iş akışı (…)," |
| 255 | "`Diten.Platform` başka hiçbir hedef kitleyi alamaz;" | "`Diten.Platform`, tabandaki çiftleri dışında başka hiçbir hedef kitleyi alamaz;" |
| 551 (AC-2) | "tabandaki `IsAllowedAudience` listesinin her üyesi, `TRUSTED_MDM_REFERENCE_CONSUMER` hariç." | "tabandaki `IsAllowedAudience` listesinin her üyesi; `TRUSTED_MDM_REFERENCE_CONSUMER` ile tabanda `Diten.Platform`'a izinli kitleler hariç." |

İlk iki dilim FU05'i bozmaz: AC-2 kitle listesini tabandan türetir ve Platform rehber kitlesini gerçekten alamaz. FU05'in "yedi çift" anlatımı eskir ama ölçümü tabana bakar.

### 2.4 Çalışan paketi (bilgi; bu ek değiştirmez)

`MOD-0251-core-hr-employee-master.md:226` Ö-3'ün sahibini "MOD-0018, kimlik servisi" yazar. Doğrusu "MOD-0033 (çiftler) ve MOD-0018 (onaylayıcı soruları), kimlik servisi". Sıradaki sürümüne alınabilir; kod bunu beklemez.

---

## AYRI İŞARETLİ — Beşinci çift (yalnız İzin; **B2'de gerekmez**)

Sahip B ya da A'yı seçerse ya da İzin kodu 11 Ocak'tan sonra başlarken gerekir. Bölüm 1'e **şimdi yazılmaz**; eklenince paket yeni sürüm ve yeni «onayla» ister. Saat: **+0,5–1**.

| Yer | Eklenecek metin |
|---|---|
| Module Summary tablosu | `\| 5 \| svc-platform-hcm-summary \| Diten.Platform \| TRUSTED_HCM_EMPLOYEE_SUMMARY_CONSUMER (yeni) \| İK servisi, çalışan özeti \| DL-4 \|` |
| Owned Objects | "Üçüncü yeni kitle: `TrustedHcmEmployeeSummaryConsumer`. Kullanım kitlesinden ayrıdır: 'bu pozisyon kullanılıyor mu' diyebilen istemci çalışan özetini okuyamaz." |
| Runtime Constraints | "`Diten.Platform`, tabandaki çiftleri dışında yalnız kullanım ve özet kitlelerini alır." |
| Acceptance Criteria | "- [ ] AC-12 (zorunlu) — [DL-4] `svc-platform-hcm-usage` özet kitlesini, `svc-platform-hcm-summary` kullanım kitlesini, etkin hak satırı olsa bile alamaz (403). Sabotaj: kitle eşitliği kaldırılır." AC-1, 2, 5…11 bu dilimde de koşar |
| Teslim dilimleri | "DL-4 · Platform özet çifti (5), İzin için" |

---

## Saat

| Parça | Saat |
|---|---|
| DL-1, rehber çifti | 1,5–2 |
| DL-2, iş akışı ve MDM çiftleri | 0,5–1 |
| DL-3, Platform kullanım çifti | 0,5–1 |
| **Toplam** | **2,5–4** |
| Beşinci çift (ayrı) | +0,5–1 |

MOD-0018 ekiyle (3,5–5) birlikte 6–9; plandaki sayı değişmez. İnceleme, güvenlik incelemesi ve birleştirme bekleme süreleri dahil değildir.

## Bekleyen iş

Çalışan DL-3 (1. çift), DL-4 (2), DL-5 (3), Ö-4c ve DL-6 (4).

## Kimlik ve keşif

**ID: ayrılacak**, üst kimlik MOD-0033. `--discover "HCM service client audience pairs"`: çıkış 3 (inceleme gerekli); Blueprint, kayıt ve paket bulgusu 0, yalnız bir Gateway satırı. Rapor `2043a08f7f3a…`. FU05 numarası doludur.

## Sahibe düşen onay

1. Bu metne **29 Aralık sabahı** «onayla». Öncesinde: kimlik ayırma, kayıt satırı, bağımsız inceleme ve güvenlik incelemesi.
2. Sıra: "İlk üç çift FU05'i beklemesin; dördüncü çift FU05'ten sonra girsin." (öneri: evet) Plandaki "Ö-3'ün çifti FU05'ten önce girsin" sözü yalnız ilk üç çift için doğrudur.
3. FU05'in kodu en geç 5 Ocak akşamına dek girsin: Ö-4c takvimde 6 Ocak'tadır. Girmezse Ö-4c bekler ya da FU05'e 2.3'teki yeni sürüm ve onay gerekir.
   Takvim dört çifti 30 Aralık'ta bitmiş sayıyor; dördüncüsü (0,5–1 saat) bu sıraya göre FU05'in arkasına kayar.

## Doğrulanmayanlar

- Hiçbir test koşulmadı. İki yeni kitle adını alıcı ekipler henüz onaylamadı.
- FU05'in başka bir makinede yazılıyor olup olmadığı bilinmiyor.
- Yerel kurulum aracı yalnız MDM istemcisini tanır; İK istemcilerinin yerelde elle bildirilmesi gerekir. Süresi ölçülmedi.

## Açık sorular

1. DL-1 ile DL-2 tek commit olsun mu? **Öneri:** evet, onay aynı gün gelirse; tablo bir kez açılır, dokuz test bir kez ölçülür.
2. MOD-0033'ü kim onaylar? **Öneri:** FU03 ve FU04 gibi kimlik servisi sahibi.
