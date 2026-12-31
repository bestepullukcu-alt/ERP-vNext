---
id: MOD-0360-FU03
name: User Account and Person Link
domain: platform-shared-services
service: Diten.AuthService
shell: none
golden_reference: none
entity_base: EntityBase
status: ready-for-dev
approval_status: "bekliyor"
runtime_code_allowed: false
revision: "r19 (2026-12-30) — açık kiracılar listesi netleşti: ayarın okunma biçimi ve “hepsini kapat” değeri (AC-72), depodaki ayar dosyalarında anahtar bulunmaması (AC-73), açılış satırı ve kapalı kiracıda denetim sırası (AC-71), acil kapatmada HCM'nin bekleyen işi (Bölüm 7.3, 19.5). Onay yalnız DL-1 içindir; DL-2 ayrı onay ister, hazır değil. Bu sürüm incelenmedi; onay satırı yok"
owner: MOD-0360 / Auth sahibi
author: "bestepullukcu-alt (yazan hesap; metin module-pack-author ajanıyla yazıldı)"
approver: "GMG-ERP (onaylayan hesap; Auth sahibi, execution/approvals/approvers.tsv içinde yüksek risk yetkisi var)"
requester: MOD-0251 / İnsan kaynakları (tüketici isteği Ö-7)
risk: HIGH
risk_reason: "Kimlik kaydına yeni alan; silme yolu değişir; yeni servis kimliği çifti ve Auth'ta ilk servis belirteci alıcısı; K2 sınıfı iki yeni komut"
branch: feature/pss/mod-0360-fu03-account-person-link (henüz açılmadı)
started: 2026-12-25
target: "belirlenecek"
form_field_count: 0
parent: MOD-0360
---

# MOD-0360-FU03 — User Account and Person Link

> **`ready-for-dev`, onay bekliyor. Bu durum kod izni vermez** (`runtime_code_allowed: false`). Kod; onay satırı ve Bölüm 18'deki başlama kapıları
> tamamlanınca yazılır. Önceki sürümlerin incelemesi bu sürüm için geçerli değildir. **[öneri]** yazan adlar onayla kesinleşir. Hiçbir şey derlenmedi, hiçbir test koşulmadı; ölçümler kod okumasıdır.
> Kod ölçümleri `5f2784028` üzerindedir. Auth'un üretim kodunda o günden `origin/main` = `fe57c3412`'ye (2026-12-30) kadar yalnız MOD-0018-FU36'nın iki dosyası
> değişti (`ExplicitGrantOnlyPermissions.cs`, `DataSeeder.cs`); bu paket ikisine de dokunmaz. Bölüm 17.3'ün satırları ve özeti `fe57c3412`'de yeniden okundu, aynıdır.
> HCM ölçümleri `fe57c3412`'dedir (PR 643, MOD-0251 DL-1 … DL-3 ana dalda; Bölüm 7.2). `79a54b9ef`'e (2026-12-30) kadar Auth ve HCM kodu değişmedi.
>
> **Biçim:** paket, istendiği için ve aynı servisteki kardeşleri gibi `module-pack-standard.md` biçimindedir; kısa standart (`kisa-v1`) kullanılmadı.

**Kimlik ve keşif (DCP-002, 2026-12-25).** Aynı işi yapan paket, Blueprint satırı ya da kayıt bulunmadı.

| Komut (`verify_module_id.py .`) | Sonuç |
|---|---|
| `--check-id MOD-0360-FU03 --name "User Account and Person Link" --parent MOD-0360` | `OK  MOD-0360-FU03: proven against Blueprint/registry.` · çıkış 0 |
| `--discover "User Account and Person Link"` | çıkış 3 (elle bakılacak): 3 Gateway yolu (hesap / kişi / kullanıcı) + 1 görev satırı `HCM-EMP-04`. Bu satır tüketicinin aynı bağ için açtığı kendi satırıdır. Rapor `ec0bcda12725…` |
| `--discover "account person link"` | çıkış 3: yalnız 2 Gateway yolu. Rapor `2da40256c65e…` |
| `--discover "PersonId user"` | çıkış 3: yalnız 1 Gateway yolu. Rapor `d92924cc8fce…` |

Keşfin göremediği: getirilmemiş dallar ve commit edilmemiş işler. Kayıt defterindeki (`module-id-registry.md`) FU03 satırı 2026-12-26'da eklendi.

## 1. Module Summary

Ayşe hesabıyla girip izin isteyince sistem "bu hesap hangi kişi?" diye sorar. Bugün kullanıcı kaydında kişi alanı yoktur.

Bu paket kullanıcı kaydına `PersonId` alanını ve kimlik servisinde, Gateway'e açılmayan **beş iç uç** ekler: bağsız hesap ara, bağla, bağı geri
al, hesaptan kişiye oku, kişiden hesaba oku. Yol şudur: hesap → kişi → çalışan. Son adım İK servisinindir.

Dayanılan üç kararı Auth sahibi 2026-12-29'da teyit etti (yön kararıdır, paket onayı değildir). Kayıt:
`docs/records/decisions/2026-12/mod0360-fu03-auth-owner-answers-01.md` (bu sürümle birlikte eklendi).

1. Bağ Auth'ta, `User.PersonId` alanında durur.
2. Bağ tek başına hiçbir rol ya da izin vermez. CT yorumu: bu yüzden kullanıcı belirtecine de yazılmaz.
3. Yazma (`link`, `unlink`) servis belirteciyle yapılır. 2026-12-30 kararıyla (OD-7) arama ve iki okuma ucu da aynı belirteçle çalışır; ortak iç anahtar beş uçta da kabul edilmez.

İki dilim vardır ve birbirini beklemez (Bölüm 22): **DL-1** bu işin tamamıdır. **DL-2** küçüktür: HCM'nin kişi dizini belirtecini alabilmesi için kapalı çift tablosuna tek satır; bugün **hazır değildir** ve bu sürümün onayı onu kapsamaz (Bölüm 7.6). Onaylayanın karar vereceği yenilikler Bölüm 20.0'dadır.

## 2. Ownership and Boundaries

| Konu | Sahip | Bu paketin payı |
|---|---|---|
| Hesap, hesabın kişi bağı, bağın tekilliği ve geçmişi | MOD-0360 (Auth) | yazar |
| Kişi kaydı (rehber) | İK tarafı | dokunmaz; kişinin var olduğunu **denetlemez** |
| Kullanıcının izni ve "kimse kendi hesabını bağlayamaz" kuralı (K5) | çağıran (İK servisi, MOD-0251) | denetlemez; isteyeni kayda "HCM bildirdi" işaretiyle yazar |
| Servis kimliği çift tablosu | MOD-0033 (aynı servis, aynı sahip) | DL-1 bir çift ekler; belirteci kabul eden alıcı da bu paketindir (Bölüm 7.2). DL-2 dizin çiftini ekler; onun alıcısı Platform'undur (Bölüm 7.6) |
| Erişim geçmişi izi ve ekranı | MOD-0360-FU02 (PR 574) | aynı ize yazar |

**Kapsam dışı**

- "Çalışan" rolünün kendiliğinden verilmesi → ayrı iş.
- Her türlü ekran → yok.
- Bağlı kişinin hesabını değiştiren yönetici işlemi → Bölüm 20.
- Var olan kullanıcıların toplu bağlanması → Bölüm 20.
- `internal/users/contacts` ve `display-names` uçlarının servis belirtecine geçişi → ayrı iş, Bölüm 20.

## 3. Owned Objects

| Nesne | Tür | Dilim |
|---|---|---|
| `User.PersonId`, `User.PersonLinkOperationKey` | `users` belgesinde iki yeni alan | DL-1 |
| `UserPersonLinkOperation` → `userPersonLinkOperations` [öneri] | işlem anahtarı kaydı (yeni koleksiyon) | DL-1 |
| `LinkUserPersonCommand`, `UnlinkUserPersonCommand` | komut | DL-1 |
| `GetUserPersonLinkCandidatesQuery`, `GetUserPersonLinksByUsersQuery`, `GetUserPersonLinksByPersonsQuery` | sorgu | DL-1 |
| `InternalUserPersonLinksController` — kök `internal/users/person-links` | iç denetleyici, beş uç | DL-1 |
| `IUserPersonLinkRepository` / `UserPersonLinkRepository` | depo | DL-1 |
| `TrustedServiceTokenAuthenticator` [öneri] | Auth'ta servis belirteci alıcısı | DL-1 |
| `TRUSTED_ACCOUNT_PERSON_LINK_CONSUMER` (OD-2) | yeni kitle + (`Diten.HCM`, kitle) çifti | DL-1 |
| `AccountPersonLink:AllowedTenants` [öneri] | Auth ayarı: açık kiracılar listesi (Bölüm 8.5.1) | DL-1 |
| `TRUSTED_ORGANIZATION_DIRECTORY_CONSUMER` | yeni kitle + (`Diten.HCM`, kitle) çifti; alıcısı Platform'dadır | DL-2 |

Değişen: `DeleteUserCommand` (var olan komut; bağı da boşaltır).

### 3.1 Uçlar

Hepsi `POST`, kök `/internal/users/person-links`. 200 gövdesi zarfsızdır; bugünkü `internal/users/*` uçları gibi.

| Uç | Kimlik | İstek | Yanıt 200 |
|---|---|---|---|
| `/search-unlinked` | servis belirteci | `{ tenantId, query, take }` (`take` 1–50; yoksa 50) | `{ items: [{ userId, displayName, email }], hasMore }` |
| `/link` | servis belirteci | `{ tenantId, operationKey, userId, personId, requestedBy, requestedByUserId }` | `{ userId, personId, changedByThisKey }` |
| `/unlink` | servis belirteci | `link` + `linkOperationKey` | `{ userId, personId, changedByThisKey }` |
| `/persons-by-users` | servis belirteci | `{ tenantId, userIds }` (1–500) | `{ items: [{ userId, personId }] }` |
| `/users-by-persons` | servis belirteci | `{ tenantId, personIds }` (1–500) | `{ items: [{ personId, userId, isActive }] }` |

- Kimlik beş uçta da aynıdır: `Diten.HCM`'in `TRUSTED_ACCOUNT_PERSON_LINK_CONSUMER` kitleli belirteci (Bölüm 8.5). Ortak iç anahtar (`X-Internal-Api-Key`) hiçbirinde geçmez.
- `requestedBy`: `user` (işi bir kişi istedi; `requestedByUserId` dolu) ya da `system` (arka plan işi; `requestedByUserId` gönderilmez).
- `changedByThisKey`: "bağı bu anahtar kurdu" (`link`) ya da "bağı bu anahtar çözdü" (`unlink`) bilgisidir.
- `isActive`: yalnız **kapalı** hesapta `false`; davetli hesapta `true` (Bölüm 8.0).
- Aramada tek sonuç dönse bile yanıt bunu işaretlemez; seçimi her zaman kullanıcı yapar. Kural çağıranın ekranındadır (MOD-0251 AC-116).
- Tek kayıt ve liste aynı toplu uçlarla okunur (1–500 kimlik).

Hata gövdesi beş uçta da `{ code, message }`; gövde okunamasa bile (Bölüm 8.6). `GET /internal/users/contacts` değişmez.

### 3.2 Hata kodları

| HTTP | Kod | Ne zaman |
|---|---|---|
| 401 | `CREDENTIAL_REQUIRED` | istekte belirteç **yok** (yalnız ortak iç anahtar gönderilmesi dahil; doğrulama ayarına bakılmaz) ya da belirteç geçersiz: imza, algoritma, yayımcı, süre, süre eşitliği, on alan, alan biçimi ya da `actor_type` yanlış (Bölüm 8.5) |
| 403 | `SERVICE_NOT_ALLOWED` | belirteç geçerli ama kitle, servis adı, istemci (`sub`) ya da kiracı yanlış; ya da kiracı açık kiracılar listesinde değil (Bölüm 8.5.1). Yanıt nedeni söylemez |
| 400 | `INVALID_REQUEST` | Bölüm 12 kurallarından biri; bozuk JSON, GUID olmayan değer ve boş gövde dahil |
| 404 | `ACCOUNT_NOT_FOUND` | hesap yok, silinmiş, başka kiracıda ya da platform hesabı (hepsi aynı gövde) |
| 409 | `ACCOUNT_NOT_LINKABLE` | hesap kapalı (Bölüm 8.0), tedarikçi ya da servis hesabı |
| 409 | `USER_ALREADY_LINKED` | hesap başka kişiye bağlı |
| 409 | `PERSON_ALREADY_LINKED` | kişi başka hesaba bağlı |
| 409 | `LINK_OPERATION_KEY_REUSED` | aynı anahtar, farklı içerik |
| 503 | `LINK_STORE_UNAVAILABLE` | veri tabanı ya da dizin yok; ya da istekte belirteç **var** ama Auth'ta doğrulama ayarı yok (Bölüm 8.5) |
| 503 | `LINK_AUDIT_UNAVAILABLE` | deneme, ret ya da sonuç satırı yazılamadı; hiçbir şey değişmedi |
| 503 | `LINK_CONTENTION` | `link` ya da `unlink`: 3 tur da eşzamanlı bir yazmaya takıldı (Bölüm 8.1, 8. adım); hiçbir şey değişmedi; **aynı anahtarla** yinelenir |
| 503 | `LINK_RESULT_UNKNOWN` | kaydetme gönderildi, sonucu doğrulanamadı; **aynı anahtarla** yeniden sorulur |

### 3.3 Tüketicinin sözleşmesinden sapmalar

Kaynak: tüketici taslağı Ö-7 (`add30eb4d`, `o7-account-person-link.md`) ve MOD-0251 **sürüm 11** (sha256 `4c30a818…`; ana dalda, `5435b5a6e`). Uç adları, sınırlar
ve dört 409 kodu **aynen** alındı.

| # | Tüketici | Bu paket | Neden |
|---|---|---|---|
| S-1 | arama: en az 3 harf (sürüm 11; Çince ad açık soru A-22) | en az **bir sözcükte** yan yana 3 harf; metin yalnız Çinceyse 2 karakter; bütün sözcükleri daha kısa olan metin yalnız **tam ad** olarak karşılaştırılır; en çok 100 karakter (Bölüm 8.4) | A-22 kapandı (OD-5); KS-1: adı kısa olan kişi de bulunabilsin. Bu kural geçerlidir, tüketicinin ekranı ve sunucusu ona uyar (KS-2, Bölüm 7.3) |
| S-2 | ad ve soyadla aranır | aynı; e-posta ile **arama yok**, yanıtta e-posta döner | OD-5 |
| S-3 | hesap yoksa geri almada 404 | aynı; ama 404 tek başına "bağ kalmadı" demek **değildir** | silme bağı zaten boşaltmıştır; sonradan platform hesabı yapılan hesapta doğru anahtar bağı boşaltır, yanlış anahtar boşaltmaz, yanıt ikisinde de 404'tür. HCM'nin doğrulaması Bölüm 8.2'dedir |
| S-4 | geri alma yalnız var olan bağı anlatır | hiç görülmemiş `linkOperationKey` için **kapatma kaydı** da yazılır | telafi, geciken bağlama isteğinden önce gelirse o istek sonradan bağ kurmamalı |
| S-5 | "ilk yanıtı verir" | yalnız **200** yanıtları anahtara yazılır; 404 / 409 yinelenince yeniden değerlendirilir | hiçbir şey değiştirmemiş ret kalıcı olursa düzelen hesap aynı istekle bağlanamaz |
| S-6 | platform hesabı "görünmez"; kodu yazılı değil | 404 | 409 yanıtı platform hesabının varlığını açığa çıkarırdı |
| S-7 | anahtarın biçimi yazılı değil | 1–128 karakter; harf, rakam, `.` `_` `:` `-` | günlükte ve dizinde sınırsız metin olmasın |
| S-8 | `requestedByUserId` içeriğin parçası mı belirsiz | değil; içerik = tür, hesap, kişi, `linkOperationKey` | arka plan yinelemesi başka kullanıcı adına çıkabilir |
| S-9 | 503 tek durum | 503 dört ayrı kod taşır | sürüm 11 bu dört kodu adıyla tanır |
| S-10 | yalnız `requestedByUserId` | `requestedBy: user / system` eklendi; `system` iken kimlik gönderilmez | arka plan işi "sistem" diye işaretlenir (OD-3b); eksik kimlik kendiliğinden "sistem" sayılmaz |
| S-11 | hesap arama ve okuma da bağ kitlesinin satırında durur ("yöntemi Ö-7 seçer") | **aynı** (sapma kalmadı): beş uç da bu kitlenin servis belirteciyle çalışır | OD-7 |

## 4. Entity Fields

`User : EntityBase` (kiracılı). Yeni alanlar:

| Alan | Tip | Zorunlu | Kural |
|---|---|---|---|
| `PersonId` | `Guid?` | hayır | bağlı kişi; boşsa bağ yok |
| `PersonLinkOperationKey` | `string?` | hayır | **bugünkü** bağı kuran işlem anahtarı; `PersonId` ile birlikte dolar ve boşalır |

İkinci alan şunun için var: K1 bağlar, bağ çözülür, K2 aynı çifti yeniden bağlar. K1'in geciken geri alması K2'nin bağını çözmemelidir.

`UserPersonLinkOperation : EntityBase`:

| Alan | Tip | Kural |
|---|---|---|
| `TenantId` | `Guid` | istekten, belirtecin kiracısıyla eşit |
| `OperationKey` | `string` | kiracı içinde tek |
| `Kind` | `link` / `unlink` | içeriğin parçası |
| `UserId`, `PersonId` | `Guid` | içeriğin parçası |
| `LinkOperationKey` | `string?` | yalnız `unlink`; içeriğin parçası |
| `RequestedBy` | `user` / `system` | bilgi; karşılaştırılmaz |
| `RequestedByUserId` | `Guid?` | bilgi; karşılaştırılmaz; `system` iken boş |
| `ChangedByThisKey` | `bool` | ilk yanıt |

Kayıt yalnız eklenir. Süreyle silinmez; silinirse geç gelen istek yeniden bağ kurar. Ad ya da e-posta taşımaz.

### 4.1 Dizinler

| Koleksiyon | Dizin [öneri] | Tanım |
|---|---|---|
| `users` | `ux_users_tenant_person_active` | `(TenantId, PersonId)` tekil, kısmi: `{ IsDeleted: false, PersonId: { $type: "binData" } }` |
| `userPersonLinkOperations` | `ux_user_person_link_operations_key` | `(TenantId, OperationKey)` tekil |

"Bir hesabın en çok bir kişisi" kuralını alanın tek değerli olması ve koşullu yazma korur; "bir kişinin en çok bir hesabı" kuralını dizin korur.

**Süzgeç neden `$type`:**

- `{ $exists: true }` **yanlıştır.** Yeni kullanıcı `PersonId: null` ile yazılır, alan "var" sayılır. Aynı kiracıda ikinci kullanıcı tekil dizine takılır ve **kullanıcı ekleme bozulur**.
- `$ne` ve `$not` kısmi dizin süzgecinde desteklenmez; dizin kurulamaz. İki dizinin varlığını ve tanımını Bölüm 8.1'deki dizin bekçisi denetler (AC-10).
- `$type` ve eşitlik desteklenir. Emsal: `ix_users_password_reset_token_hash_v2` (`$type: string`). Kimlikler ikili (Standard) yazılır, bu yüzden `binData`.
- Eski kayıtlarda alan yoktur; dizine girmezler. Geri doldurma **gerekmez**.

Planlayıcı kısmi dizini yalnız sorgu aynı koşulları taşırsa seçer. `users-by-persons` sorgusu `IsDeleted = false` ve `$type` koşulunu tekrar eder (AC-19).

## 5. Repo Scope

**Yeni** (`services/Diten.AuthService/src/`):

- `Diten.AuthService.Application/Features/UserPersonLinks/**` (Bölüm 10)
- `Diten.AuthService.Application/Common/Interfaces/IUserPersonLinkRepository.cs`, `ITrustedServiceTokenAuthenticator.cs`
- `Diten.AuthService.Domain/Entities/UserPersonLinkOperation.cs`
- `Diten.AuthService.Persistence/Repositories/UserPersonLinkRepository.cs`
- `Diten.AuthService.Infrastructure/Services/TrustedServiceTokenAuthenticator.cs`
- `Diten.AuthService.Infrastructure/Settings/AccountPersonLinkOptions.cs` [öneri] — açık kiracılar listesi ve doğrulaması (emsal: `ServiceIdentityTokenIssuerOptions.cs`). `appsettings*.json` değişmez: ayar yalnız ortamda durur, yokluğu "kapalı" demektir (AC-73)
- `Diten.AuthService.Infrastructure/Services/AccountPersonLinkStartupLog.cs` [öneri] — açılış satırını yazan `IHostedService`; `Infrastructure/DependencyInjection.cs`'te kaydedilir, `Program.cs` değişmez (emsal: `ClientAddressStartupWarning`, aynı dosyada satır 87)
- `Diten.AuthService.Api/Controllers/InternalUserPersonLinksController.cs`

**Değişen** (DL-1; DL-2 yalnız çift tablosunu ve onun testini değiştirir):

| Dosya | Değişiklik | PR 574 dokundu mu (ana dalda) |
|---|---|---|
| `Domain/Entities/User.cs` | iki alan | hayır |
| `Persistence/Repositories/UserRepository.cs`, `PlatformAccountScopedUserRepository.cs`, `IUserRepository.cs` | `SoftDeleteAsync` bağı da boşaltır, boşalan kişiyi döndürür | hayır |
| `Features/ServiceIdentityTokens/ServiceIdentityTokenAudiencePolicy.cs` | DL-1: bir kitle, bir çift. DL-2: bir kitle, bir çift | hayır (MOD-0033-FU05 dokundu, ana dalda) |
| `Features/Users/Handlers/CommandHandlers/DeleteUserCommandHandler.cs` | kişi kimliği deneme satırında; boşalan bağın sonuç satırı | **evet** |
| `Features/Users/Commands/DeleteUserCommand.cs`, `Api/Controllers/UsersController.cs` | isteğe bağlı `CorrelationId`; denetleyici isteğinkini geçirir (emsal: `UpdateUserCommand`) | ilki hayır, ikincisi **evet** |
| `Persistence/Configurations/MongoDbIndexConfigurations.cs` | iki dizin | **evet** |
| `Persistence/DependencyInjection.cs`, `Application/DependencyInjection.cs`, `Infrastructure/DependencyInjection.cs` | kayıtlar; `SessionAccessAuditWriter` kendi türüyle de kaydedilir | ilk ikisi **evet** |
| `ISessionAccessAuditWriter.cs`, `SessionAccessAuditWriter.cs`, `ISessionAccessAuditReader.cs`, `SessionAccessAuditReader.cs`, `SessionRevocationModels.cs`, `GetUserAccessHistoryQuery.cs` | işlem içinde sonuç satırı; `refusal` aşaması ve `Refused` etiketi; "bu deneme açık mı" okuması (Bölüm 8.7); silme denemesinde `personId` | **bu dosyaları 574 kurdu** |
| `tests/architecture/audit-ledger/Diten.AuthService.md`, `tests/architecture/audit-ledger/CT-DECISIONS.md` | defter notu; KS-4 kararının satırı (Bölüm 21.1) | **evet** |

**Testler:** Bölüm 17'deki yeni sınıflar.

**Bilerek değişecek testler** (kök `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/`; beklenen değişiklik Bölüm 17.3'te):

- `Operational/ProductIdentityEntitlementReconciliationCommandContractTests.cs` — kapalı yazıcı listesi (denetim yazıcısı da sayılan satırdır), tarayıcının alıcı deseni ve `AddPersistence` özeti; sayım dışı türler listesi değişmez; **sahip düzeltmesi**
- `Testing/SessionRevocationForTests.cs` — `RecordingSessionAccessAudit` sahtesine yeni üye; **sahip düzeltmesi**
- `SoftDeleteAsync` imzası için dokuz test sahtesi birer satır: `PlatformAdminSyncTests`, `PlatformMintMarkerFailureTests`, `RecipientLanguageEmailTests`,
  `AccountKindTests`, `AdminResetInvalidatesEndpointTests`, `InMemoryUserRepository`, `InternalUsersControllerTests`, `RevokeRoleCommandHandlerTests`, `UserLifecycleTests`
- `ServiceIdentityTokenAudiencePolicyTests` sabit listeleri (DL-1 ve DL-2, her biri kendi satırını ekler); `AccountKindCreationPathsGuardTests` izinli liste (Bölüm 8)

## 6. Protected Paths

- `gateway/**` ve `ocelot.json`: değişmez.
- `frontend/**`: değişmez.
- `services/Diten.HcmService/**`, `services/Diten.HumanCapitalService/**`, `services/Diten.Platform/**`: değişmez.
- `InternalUsersController.cs`: değişmez (Ö-3'ün ikinci yarısı bu dosyayı kullanır; bu yüzden ayrı denetleyici açılır).
- `DataSeeder.cs`, `ExplicitGrantOnlyPermissions.cs`: değişmez (MOD-0018-FU36'nın dosyalarıdır).
- `.antigravity/**`, `execution/registries/**`: bu dilimde yazılmaz.

## 7. Dependencies

### 7.1 Kod başlamadan main'de olması gerekenler

| Bağımlılık | Tür | Neden |
|---|---|---|
| **PR 574** (MOD-0360-FU02 DL-1) — **karşılandı**, `d53388118` | içerik — zorunlu | denetim izi `auth-oturum-erisim-gecmisi` ve okuma ucu onunla gelir; silme işleyicisini de o yeniden yazar |
| **MOD-0033-FU05 DL-1** — **karşılandı**, PR 589 (`754f99cb3`) | sıra | aynı çift tablosuna `Diten.Platform` çiftini ekledi |
| **MOD-0018-FU36** kodu (tüketicinin adıyla Ö-6: üç İK izni) — **karşılandı**, PR 642 (`b773832ca`) | sıra | üç anahtar ana dalda: `mod0251.employee.read-tenant-wide`, `mod0251.employee.cancel-any-draft`, `mod0251.employee.link-account`. Bu paket hiçbirini kullanmaz ya da değiştirmez; denetim çağırandadır (Bölüm 14) |

Bu tablo DL-1 içindir; DL-2'nin tek ön koşulu Bölüm 7.6'dadır. MOD-0017-FU02 DL-0 ve dizin servis çifti bu listede **değildir**: DL-1 ikisini de beklemez (Bölüm 7.4). Ö-3 ile sıra kuralı KS-5'tir (Auth sahibi, 2026-12-29).

### 7.2 İK servis belirteci çifti ve alıcısı — **bu paketten** (OD-1)

Ölçüm:

- `ServiceIdentityTokenAudiencePolicy` bugün beş kitle ve sekiz çift taşır (`fe57c3412`; sekizincisi FU05'in `Diten.Platform` çifti); `Diten.HCM` **yoktur**.
- Ö-3 taslağı `Diten.HCM` için üç kitle açar (rehber, iş akışı, ana veri). **Hesap bağı için çift içermez.**
- Auth servisi bugün belirteç **verir**, hiçbir uçta **kabul etmez**. Kabul eden kod yalnız Platform'dadır (`TrustedServiceTokenValidationExtensions.cs`). Alıcı da bu pakette yazılır.
- HCM ana dalda servis adını `Diten.HCM` olarak taşır ve kişi dizini için `TRUSTED_ORGANIZATION_DIRECTORY_CONSUMER` kitleli belirteç ister (`Diten.HcmService.Api/appsettings.json`, `PersonDirectoryTokenProvider.cs`). O kitlenin Auth'taki çiftini DL-2 ekler (Bölüm 7.6); DL-1 eklemez.
- HCM'de hesap bağı kodu yoktur: arama, bağlama, geri alma istemcisi ve işlem anahtarı kaydı MOD-0251 DL-8 ile gelir. HCM'in Auth'a bugünkü iki çağrısı (`contacts`, `display-names`) ortak iç anahtarladır; bu paket o iki ucu değiştirmez.

Kitleyi, çifti ve belirteci kabul eden alıcıyı bu paket ekler. Servis adı `Diten.HCM` **sabittir**: koddaki kapalı tabloda durur, ayardan değişmez. `HcmServiceName`
sabitini **önce giren dilim tanımlar, sonra giren kullanır**; iki dilim çift tablosunda aynı anda açık olmaz. "Listelenmeyen kitle reddedilir" testini de sonra giren, önce girenin çiftiyle birlikte günceller (KS-5). MOD-0033 kuralı
gereği her çift ayrı onay ister; bu sürümün onay satırı yalnız DL-1'in çifti için o onaydır (Bölüm 18). Ö-3'ün öbür çiftleri kendi onayını ister.

### 7.3 Bu paketi bekleyenler

MOD-0251 (Çalışan, sürüm 11) DL-8 ve DL-9; onların üzerinden İzin modülü. İK tarafının istemci kodu, bu paketin kitle ve istemci adını kullanır.

**MOD-0251'in bu pakete uyması gerekenler.** O paketin işidir; bu paketin onayını ve kodunu bekletmez. MOD-0251 DL-8, aşağıdakiler o paketin onaylı sürümüne girmeden başlamaz.
Çalışan ekibi 2. ve 3. satıra uyacağını, 5. ve 6. satırı kendi paketine ekleyeceğini bildirdi (2026-12-30); bağlayıcı olan, o paketin onaylı sürümüdür.

| # | Konu | Uyulacak kural | Sürüm 11'de değişecek yer |
|---|---|---|---|
| 1 | Kimlik | Arama, bağlama, geri alma ve iki okuma aynı istemcinin (`svc-hcm-account-link`) belirteciyle çağrılır. 401 ve 403 "bağ yok" diye okunmaz. 403, kiracının kapalı olduğu anlamına da gelir (Bölüm 8.5.1); HCM bekleyen işi **aynı işlem anahtarıyla** saklar, bitmiş saymaz, bağ kaydını silmez; kiracı açılınca yineler | yok; kitle tablosu zaten böyledir |
| 2 | Arama metni | Kural Bölüm 8.4'tedir. Ekran ve HCM sunucusu 2 karakterli Çince metni ve en az iki sözcüklü kısa metni (`Ng Vo`) Auth'a gönderir; ayrı bir "en az üç harf" sınırı koymaz | arama kuralı (Validation Rules), A-22, AC-116 ve sabotajı |
| 3 | Sözleşme alanları | `requestedBy` gönderilir (S-10); davetli hesap `isActive: true` döner (AC-45) | DL-8 istemcisi |
| 4 | Davetli hesabın e-postası | E-posta yalnız arama yanıtında gelir. `internal/users/contacts` yalnız `IsActive = true` hesap döndürür ve bu pakette değişmez; iş e-postasının ve bildirimin davetli hesapta nasıl yürüyeceğini o paket yazar | DL-8, hesap seçimi |
| 5 | Düzeltme yolu | Yanlış kurulmuş bağı çözen yetkili komut ve ekran. Bağlama ile düzeltme **aynı sürümde** canlıya çıkar. Kurallar ve 200 `false` / 404 sonrası doğrulama Bölüm 8.2 "Sonradan düzeltme"dedir. **Canlı koşulu** (OD-8, Bölüm 18) | DL-8 kapsam dışı satırı ("bağı profilden kaldırma") |
| 6 | Bağı kuran anahtar | **Bağı kuran anahtar ilk bağdan itibaren HCM'de saklanır**; hesap ve kişi kimliğiyle birlikte, süresiz. Sonradan eklenemez: Auth anahtarı hiçbir yanıtta geri vermez | saklanacak üç değer; onay yolunda da geçerlidir |
| 7 | Aramanın izi | HCM aramayı izinle sınırlar ve arayan kullanıcıyı **kendi** günlüğüne yazar: kullanıcı, kiracı, zaman, sonuç adedi, `correlationId`. Aranan metin yazılmaz. Aynı `X-Correlation-Id` Auth'a gönderilir; iki günlük onunla eşlenir (Bölüm 8.0.1) | DL-8 arama ucu |

### 7.4 Aynı servisteki sıra

Sıra kararı (KS-3, 2026-12-29): MOD-0018-FU36 önce (ana dalda, PR 642); MOD-0017-FU02 DL-0 **beklenmez**.

`MOD-0018-FU36 (ana dalda) → bu paket (DL-1) → MOD-0017-FU02 DL-1 → MOD-0360-FU04 DL-1 ve DL-2 → MOD-0024-FU03 DL-5`

- **Paralel gidenler:** bu paketin DL-2'si (dizin çifti; önce de sonra da girebilir) ve MOD-0017-FU02 DL-0. İkisi de DL-1'in önünde değildir; yalnız ortak dosya ve yayın kuralları işler (aşağıda ve Bölüm 7.5).
- **Onay satırının ek şartları:** MOD-0017-FU02'nin onay satırındaki (`execution/approvals/approvals.tsv`, `67243ee8…`, 2026-12-30) ek şartlar da geçerlidir: DL-0, dört modülün (Toplantı, Çalışan, İzin, Zaman Çizelgesi) Auth işleri bitmeden ana dala girmez; hazır bekleyen her Auth işi DL-0'dan önce girer. Bu paketin iki dilimi de bu kapsamdadır. Metin farkında o satır esastır.
- **Hangi metin geçerli:** sıra KS-3 ve KS-5'ten gelir; MOD-0017-FU02'nin onaylı sürümü (`67243ee8`, AY-6, AY-7, AY-15) aynısını yazar. MOD-0024-FU03'ün 7. bölümündeki sıra (PK-3) bir öneridir ve Ö-3 ile DL-0'ı bu paketin önüne koyar; bu iki yerde yukarıdaki sıra esastır, düzeltmesi o paketindir. MOD-0024-FU03 DL-5'in bu paketten sonra gelmesi iki metinde de aynıdır.
- **Belirteç alıcısı:** Auth'ta servis belirteci kabul eden sonraki işler (MOD-0017-FU02 DL-1, MOD-0024-FU03 DL-5) ikinci bir alıcı yazmak zorunda kalmasın diye alıcı, beklenen kitleyi, servis adını ve istemciyi çağıran uçtan alır; her uç yalnız kendi kitlesini kabul eder. Kullanıp kullanmamak o paketlerin kararıdır; bu paket onların ucunu ya da çiftini açmaz.

- Dizin çifti ön koşul değildir; DL-1 kodu MOD-0018-FU36'dan hemen sonra girebilir (KS-5). Ö-3 ile kurallar Bölüm 7.5'tedir.
- **İki iş aynı Auth dosyasını aynı anda değiştirmez.** İşçi başlamadan önce Bölüm 5'teki Auth dosyalarını süren öteki Auth işlerinin dosyalarıyla karşılaştırır. Ortak dosyayı yazmakta olan iş varsa onun yazımı bitene kadar başlamaz. Çift tablosu ve testi hariçtir: onlar başlarken değil, 5. adımdan önce denetlenir (Bölüm 7.5).
- **Bekleyen dal (CT yorumu):** yazımı bitmiş, yalnız birleşmeyi bekleyen dal dosyayı tutmaz; bu paket önce girer, öteki ana dalı alır. DL-0'ın birleşme koşulu kendi paketindedir.
- **İstisna** (MOD-0017-FU02 AY-15): DL-0 birleştiği andan yayınlandığı ana kadar, en çok iki gün, Auth ana dalı başka işe kapalıdır (birleşmeden önce değil). DL-0 birleşeceği sırada bu paket hazırsa önce bu paket girer. Kapalı süre içinde bu paket yazılır ve incelenir, ama birleşmez.
- MOD-0017-FU02 DL-0 ile ortak dosyalar: `MongoDbIndexConfigurations.cs`, Persistence ve Infrastructure `DependencyInjection.cs`, kapalı liste testi. JWT kütüphanesine etkisi Bölüm 8.5'tedir.
- MOD-0017-FU02 DL-1 ve ajan hesabı (MOD-0360-FU04) bu paketin önkoşulu değildir; DL-1 bu paketi bekler.
- Kodu biz yazarız; her PR'ı CT · Destek inceler, kararı Auth sahibi verir.
- Öndeki işlerin gecikmesi bu paketi **o kadar kaydırır**; geçici ikinci denetim izi yapılmaz (OD-4).

### 7.5 Ö-3 ile ortak dosyalar (KS-5)

Ö-3, tüketicinin Auth'tan istediği dört servis çiftinin adıdır. İlki (dizin) DL-2 olarak bu pakete alındı; Çalışan ekibi bunu önerdi ve çift tablosuna yazan başka işi olmadığını bildirdi (2026-12-30). Öbür üç çift, onaylayıcı adayları ve izin sorusu Ö-3'te kalır. Aşağıdaki kurallar iki dilime ve Ö-3'ün kalanına birlikte uygulanır. DL-2 kendi onayını almadan dizin çifti yazılmaz; kurallar o güne kadar da geçerlidir.

Sıra kuralları (KS-5, 2026-12-29):

1. Bu paket Ö-3'ün tarihini **kaydırmaz**.
2. Ortak çift tablosunu aynı anda yalnız biri değiştirir; sonra giren ortak testi de günceller.
3. İkisinin değiştirdiği **başka** bir Auth dosyası çıkarsa Ö-3 önce girer.

Ölçüm (`5435b5a6e`; `fe57c3412`'de tablodaki dosyalar değişmedi). Ö-3'ün ayrı paketi yoktur; dosyaları, çift ekleyen üç emsal dilimden (`918653015`, `4d8f04c40`, `754f99cb3`) ve MOD-0251'in Ö-3 satırından çıkarıldı. İşçi 5. adımdan önce yeniden ölçer. Üç emsalin üçü de aynı on dosyayı değiştirdi; üretim kodu yalnız çift tablosudur.

| Auth dosyası | Ö-3 (DL-2 yalnız ilk iki satıra dokunur) | DL-1 | Sonuç |
|---|---|---|---|
| `Features/ServiceIdentityTokens/ServiceIdentityTokenAudiencePolicy.cs` | evet | evet | **ortak tablo**; koşul 2 |
| `ServiceIdentityTokens/ServiceIdentityTokenAudiencePolicyTests.cs` (sabit servis, kitle ve çift listeleri) | evet | evet | **ortak test**; koşul 2 |
| `ServiceIdentityTokens/` altında `ServiceClientOperationalProvisioningRunnerTests.cs`, `ServiceIdentityTokenHandlerTests.cs`, `ServiceIdentityTokenIssueTests.cs`, `ServiceIdentityTokenMongoTests.cs`, `ServiceIdentityTokenSecurityContractTests.cs` | olası (emsal) | **hayır** | çakışma yok; bu paketin çifti kendi yeni test sınıflarında ölçülür |
| `Diten.AuthService.ServiceClientRegistry.Tests/` altında `ServiceClientRegistryReconcilerTests.cs`, `ServiceClientRegistryValidationTests.cs`, `ServiceIdentityTokenAuditMongoTests.cs` | olası (emsal) | **hayır** | çakışma yok |
| `InternalUsersController.cs` | olası (onaylayıcı adayları, izin sorusu) | **hayır** (Bölüm 6) | çakışma yok |
| `IUserRepository.cs`, `UserRepository.cs`; `Application/`, `Persistence/` ve `Infrastructure/DependencyInjection.cs`; `Operational/ProductIdentityEntitlementReconciliationCommandContractTests.cs` (kapalı liste testi) | bilinmiyor; dizin çifti emsale göre dokunmaz, Ö-3'ün ikinci yarısı dokunabilir | evet | Ö-3'ün paketi bunlardan birini sayarsa koşul 3: **Ö-3 önce girer** |

- `HcmServiceName` sabitini önce giren tanımlar, sonra giren kullanır (Bölüm 7.2).
- Koşul 1'in uygulanışı (CT yorumu): DL-1 çift tablosunu yazımın sonlarında değiştirir (Bölüm 19.2, 5. adım). O anda ya da DL-1 birleşmeyi beklerken DL-2 ya da Ö-3'ün başka bir çifti yazılmaya ya da birleşmeye hazırsa tablo **ona bırakılır**; DL-1 ana dalı alır ve sonra giren olur.
- İşçi kod başlamadan ve birleşmeden önce tabloyu yeniden ölçer. Ö-3'ün paketi açıldıysa onun dosya listesi esas alınır. Bu pakette listelenmeyen ortak dosya gerekirse işçi **durur ve sorar**.

### 7.6 DL-2: HCM'nin dizin çifti — **hazır değil**

**Ne yapar:** `ServiceIdentityTokenAudiencePolicy.cs`'ye `TRUSTED_ORGANIZATION_DIRECTORY_CONSUMER` kitlesini ve (`Diten.HCM`, bu kitle) çiftini ekler; `ServiceIdentityTokenAudiencePolicyTests.cs`'nin sabit listelerini günceller (AC-70). Başka dosya değişmez: uç, alıcı, ayar, istemci kaydı ve kiracı izni bu dilimde yoktur.

**DL-1'den bağımsızdır:** ondan önce, sonra ya da hiç girmeyebilir; ikisi yalnız aynı dosyada sıraya girer (Bölüm 7.5).

**Neden hazır değil** (`79a54b9ef`'te ölçüldü):

- Platform bu kitleyi kabul etmez. `TrustedServiceTokenValidationExtensions.cs` dört servis kitlesi tanır (denetim kaynağı, iş akışı, referans veri, belge deposu); dizin kitlesi aralarında yoktur. Aynı dosya bütün servis belirteçlerinde servis adını `Diten.MDM` olarak ister; `Diten.HCM` belirteci için bu denetimin de alıcı başına ayrılması gerekir.
- HCM'nin çağıracağı `/api/internal/v1/organization-directory/persons/search` ucu Platform'da yoktur; yol yalnız HCM'nin ayarında ve test sahtesinde geçer.
- Alıcı ve uç, tüketicinin Ö-4a işidir (MOD-0288, Platform). Kitlenin adı MOD-0251'de hâlâ **[öneri]**dir; alıcı yazılmadan sabitlenirse iki taraf ayrı ad kullanabilir.

**Başlama kapısı:** Ö-4a'nın alıcısı ve arama ucu ana dalda; kabul ettiği kitle ve servis adı HCM ayarındakiyle harfi harfine aynı; DL-2 için **ayrı onay satırı** var (bu sürümün onayı yalnız DL-1'i açar). Biri eksikse kod yazılmaz. Alıcının testleri kendi imzaladığı belirteçle koşar (Platform'daki öteki alıcılar gibi), yani Ö-4a bu çifti beklemez; döngü yoktur.

**Canlıda:** çift tek başına kimseye belirteç vermez. Bir istemci Auth'ta tek kitle taşır; dizin için `svc-hcm-account-link`'ten **ayrı** bir istemci kaydı, sırrı ve kiracı izni gerekir. Bunlar ortam ayarıdır. Açık kiracılar listesi yalnız bu paketin beş ucundadır, dizini kapatmaz. İstemci bildirgesi, bu çifti taşıyan Auth sürümünden önce yazılmaz.

## 8. Runtime Constraints

### 8.0 "Kapalı" ve "davetli" hesap

- **Kapalı** = var olan `User.IsDeactivatedByAdministrator()` kuralı: yönetici kapatma işareti var **ya da** hesap etkin değil ve davet beklemiyor. İkinci yarı, işaretten önce kapatılmış eski hesaplar içindir.
- **Davetli** = `User.IsInvitationPending()`: şifresini hiç kurmamış hesap. Davetle açılan hesap `IsActive = false` yazılır (`CreateUserCommandHandler.cs`, `CreateByInvitationAsync`). Bu yüzden
  "etkin" koşulu `IsActive = true` diye **yazılmaz**; yazılsaydı davetli hesap aramada çıkmaz ve bağlanamazdı (OD-5).
- Yöneticinin kapattığı davet kapalıdır. Davet bağlantısının süresinin dolması hesabı kapatmaz.
- Mongo karşılığı: `DeactivatedByAdministrator ≠ true` **ve** (`IsActive = true` **ya da** (`MustChangePassword = true`, `EmailConfirmed ≠ true`, `LastLoginAt` boş)). Eski belgede olmayan alan boş sayılır.
- **Tek yazım yeri** `UserPersonLinkability.cs` (Application): "kapalı değil" ve "bağlanabilir tür" kuralları `Expression<Func<User, bool>>` olarak yazılır. Persistence bu ifadeyi Mongo süzgecine **çevirir**, kendi kopyasını
  yazmaz; işleyici aynı ifadeyi derleyip bellekteki hesaba uygular. Arama, bağlama ve `isActive` onu kullanır. Mongo sürücüsü Application'a girmez.
- İfadede metot çağrısı olmaz (sürücü çeviremez); alanlar yazılır. Olumsuz koşul `!x.Alan` diye yazılır, `x.Alan == false` diye değil: ikincisi eski belgede olmayan alanı bulmaz.
- İfadenin `IsDeactivatedByAdministrator()` ile bütün alan birleşimlerinde aynı sonucu verdiğini AC-7'nin testi ölçer; Mongo çevirisini AC-33 ve AC-44 ham belgelerle ölçer.

### 8.0.1 Genel kurallar

1. **Kiracı.** Kiracı istek gövdesinden gelir ve **her** Mongo süzgecine açıkça yazılır. Beş uçta da belirtecin `tenant_id` değerine eşit olmalıdır; değilse 403. Tarayıcıdan gelen kiracı hiç kullanılmaz.
2. **Platform hesabı.** Yeni depo beş uçta da `PlatformAccountFilter.IsNotPlatformAccount` süzgecini kendisi koyar. Tek istisna: geri alma, anahtarı eşleşen bağı platform hesabında da boşaltır (Bölüm 8.2).
3. **Bağlanabilir tür.** Tedarikçi ve servis hesabı bağlanamaz; geri kalan her hesap bağlanabilir. Kural "tedarikçi ve servis **değil**" diye yazılır; `Unknown` ve insan eşitliğiyle **yazılmaz**. Çünkü `AccountKind` alanı eski belgelerde hiç yoktur ve eşitlik eksik alanı bulmaz (`UserListReader.cs:182`; aynı tuzak: `UserRepository.cs:234`). "`PersonId` boş" da alanın hiç olmamasını ve `null` değerini birlikte kapsar. Kural tek dosyada durur (`UserPersonLinkability.cs`). `AccountKindCreationPathsGuardTests` tür adlarını kaynak kodda yasaklar; bekçinin izinli listesine **yalnız bu salt okur dosya** eklenir ve dosyada `SetAccountKind` çağrısı olmadığı da ölçülür.
4. **İşlem.** Bağ, işlem kaydı ve denetimin sonuç satırı tek Mongo işleminde yazılır (snapshot okuma, majority yazma). Emsal: `SupplierActorBindingRepository`.
   **İşlem dışı okuma:** yazma uçlarında yanıtın dayandığı her okuma birincil düğümden, **majority** düzeyiyle yapılır ve düzey depoda açıkça verilir: işlem kaydı (3. ve 8. adım, bağlama ve geri alma), hesap (4. adım) ve açık deneme (Bölüm 8.7). İstemcinin genel ayarına dayanılmaz. Neden: kesin 200 ya da 404 yalnız kalıcı olmuş yazmaya dayanmalıdır; platform hesabında yineleme yalnız hesaba bakar. Henüz çoğunluğa ulaşmamış kayıt görünmezse tur harcanır, en kötü yanıt 503'tür. Emsal: `SupplierAccessAuditReader.cs:18-20`.
   Üç okuma ucunda majority **gerekmez**: yanıtları hiçbir anahtara yazılmaz, bir sonraki okuma düzeltir ve bağın son kararını yazma ucu kendi işleminde verir.
5. **Süre.** Okuma `maxTimeMS` 2 sn; yazma, yinelemeler dahil 2,5 sn. Tüketici 3 saniyede bırakır.
6. **Belirtece dokunulmaz.** Kullanıcı belirtecine kişi alanı eklenmez.
7. **Günlük.** Beş ucun her isteği işletim günlüğünde bir satır bırakır (AC-69). Satırda uç adı, sonuç kodu, süre ve `correlationId` hep vardır; belirteç doğrulandıysa kiracı, `callerService` (`service_name`), istemci (`sub`) ve belirtecin `jti` değeri, okuma ve aramada ayrıca adet de yazılır.
   403 satırı bunların hepsini ve kapalı kümeden bir **neden** taşır, çünkü belirteç geçerlidir: `audience`, `service`, `client`, `tenant-not-open`, `tenant-mismatch`. 401 satırında ve doğrulama ayarı yokken yalnız uç adı, kod, süre ve `correlationId` vardır: doğrulanmamış belirtecin içindeki hiçbir değer yazılmaz.
   Aranan metin, ad, e-posta, kimlik listesi ve belirtecin kendisi yazılmaz; hata ve istek günlüğü de buna dahildir (Bölüm 8.4). Aramayı yapan kullanıcı Auth'a gelmez; onu HCM kendi günlüğüne yazar (Bölüm 7.3).

### 8.1 Bağlama akışı

1. Belirteci doğrula (401 / 403), istek gövdesini doğrula (400), kiracıyı karşılaştır (403).
2. **Dizin bekçisi:** iki tekil dizin beklenen tanımla var mı? Yoksa 503. Başarı süreç boyunca hatırlanır. Emsal: `EntitlementReconciliationOperationStore.RequireIndexAsync`.
3. İşlem anahtarını oku: aynı içerik → ilk yanıt; farklı içerik → 409. İkisinde de açık kalmış deneme önce kapatılır (Bölüm 8.7).
4. Hesabı oku: canlı, bu kiracıda, platform değil. Yoksa 404 (açık kalmış deneme varsa önce kapatılır, Bölüm 8.7). Varsa **deneme satırını** yaz; kimliği kiracı + anahtar + içerikten türetilir, yineleme ikinci satır açmaz. Yazılamazsa 503, başka hiçbir şey yazılmaz.
5. Hesap zaten bu kişiye bağlıysa, **tek işlemde**:
   - kullanıcı belgesine **koşullu yaz**: canlı, platform değil, `PersonId` hâlâ aynı → yalnız `UpdatedAt` ilerler;
   - işlem kaydı (`changedByThisKey: false`) + sonuç satırı (ayrıntısında `changedByThisKey: false`; `personId` değişikliği yok). Sonra 200.
   - Koşul eşleşmezse (bağ bu arada boşaldı ya da hesap silindi) işlem bırakılır, 3. adıma dönülür.
6. Kapalı ya da uygun olmayan tür → 409. Başka kişiye bağlı → 409. Ret satırı yazılır (Bölüm 21).
7. İşlem: hesabı **koşullu** güncelle (canlı, kapalı değil, uygun tür, platform değil, `PersonId` boş) + işlem kaydı + sonuç satırı.
8. Sonuç (5. ve 7. adımın ve geri almanın işlemi için ortak; ilk satır yalnız 7. adımda olur):
   - Kişi dizini çakışması → ret satırı, 409 `PERSON_ALREADY_LINKED`.
   - Koşullu güncelleme hiçbir kaydı bulmadı (hesap bu arada değişti) → işlem bırakılır, 3. adıma dön.
   - Anahtar dizini çakışması ya da geçici çakışma (kaydetme anında gelen dahil) → 3. adıma dön.
   - **Tur sınırı:** 3. adımdan başlayan her geçiş bir turdur, ilki dahil. Nedeni ne olursa olsun en çok 3 tur koşar; üçüncüsü de 3. adıma dönmek isterse 503 `LINK_CONTENTION`.
   - Kaydetme sonucu bilinmiyor → işlem kaydını oku: varsa onun yanıtı; yoksa ya da okunamıyorsa 503 `LINK_RESULT_UNKNOWN`. Yeniden kaydetme denenmez, bu yol yeni tur açmaz.

**5. adım neden belgeye de yazar:** K1'in kurduğu bağı K2 yeniden isterken K1 geri alınabilir. Yalnız okuyan işlem bu geri almayla çakışmaz; K2 kalıcı 200 alır, hesap bağsız
kalır. Aynı belgeye yazan iki işlemden biri ise çakışır ve baştan değerlendirilir. Değeri değiştirmeyen yazma çakışma üretmeyebilir; bu yüzden `UpdatedAt` gerçekten ilerletilir.
Bağ ve bağı kuran anahtar değişmez. Geri alma K2'nin işleminden **sonra** gelirse bağı yine çözer: bağın sahibi K1'dir (AC-6).

### 8.2 Geri alma akışı

1–4. ve 8. adım aynıdır (tur sınırı ve bilinmeyen sonuç dahil). 5–7. adımın yerine **tek işlem** gelir; karar 4. adımın okumasından **verilmez**:

1. Aynı anlık görüntüden, aynı oturumla, sırayla okunur: önce hesap (`PersonId` ve bağı kuran anahtar), sonra `linkOperationKey` işlem kaydı.
2. Hesabın canlılığı, platform işareti ya da iki bağ alanı 4. adımda okunandan farklıysa işlem bırakılır, 3. adıma dönülür.
3. Anlık görüntüye göre biri yapılır; geri almanın kendi işlem kaydı ve sonuç satırı (ayrıntısında `changedByThisKey`; Bölüm 21) hep aynı işlemdedir:

| Anlık görüntü | Yanıt 200 | Yazma | Eşzamanlı bağlamaya karşı koruma |
|---|---|---|---|
| `PersonId` aynı **ve** bağı kuran anahtar = `linkOperationKey` | `changedByThisKey: true` | aynı iki koşulla iki bağ alanı boşaltılır | kullanıcı belgesine yazma çakışır |
| iki koşuldan biri tutmuyor, `linkOperationKey` kaydı **var** | `changedByThisKey: false` | başka yazma yok | gerekmez: kaydı olan anahtar yeniden bağ kuramaz; kayıt ve bağ tek işlemde yazıldığı için görüntü ikisini birlikte gösterir |
| iki koşuldan biri tutmuyor, `linkOperationKey` kaydı **yok** | `changedByThisKey: false` | **kapatma kaydı**: o anahtarla `link` kaydı (`changedByThisKey: false`) | tekil anahtar dizini çakışır |

Mongo'da yalnız okunan belge çakışma üretmez. Üçüncü satırda güvenceyi okuma değil **kapatma kaydının yazılması** verir; çakışırsa işlem düşer ve 3. adıma dönülür.

**Sıra tablosu.** K1 = bağlamanın anahtarı. "Geri alma" = K1'i gösteren `unlink`.

| # | Sıra | Geri almanın yanıtı | Bağlamanın yanıtı | Son durum |
|---|---|---|---|---|
| 1 | bağlama, geri almadan önce kaydedildi; bağ K1'in | 200 `true` | 200 `true` (verilmişti) | bağ boş |
| 2 | K1'in kaydı var ama bağ K1'in değil (çift zaten bağlıydı, bağ daha önce çözüldü ya da K2 yeniden kurdu) | 200 `false` | ilk yanıtı | bağ neyse o kalır |
| 3 | bağlama, 4. adım ile işlemin görüntüsü arasında kaydedildi | hesap farklı → 3. adım → 1. sıra: 200 `true` | 200 `true` | bağ boş |
| 4 | bağlama, görüntüden sonra ama kapatma kaydından önce kaydedildi | kapatma kaydı çakışır → 3. adım → 1. sıra: 200 `true` | 200 `true` | bağ boş |
| 5 | bağlamanın işlemi hâlâ açık | kapatma kaydı çakışır → 3. adım; işlem 3 tur içinde biterse 1. ya da 6. sıra, bitmezse 503 `LINK_CONTENTION` | kendi sonucu | 503'te geri alma ne bağı değiştirir ne işlem kaydı yazar; aynı anahtarla yinelenir |
| 6 | geri alma önce kaydedildi; bağlama 3. adımını geçmişti | 200 `false` | anahtar kaydı çakışır → 3. adımda kapatma kaydı → 200 `false` | bağ boş |
| 7 | bağlama, geri almadan **sonra** gelir (tüketicinin "anahtarı kapat" çağrısı dahil) | 200 `false` | 3. adımda kapatma kaydı → 200 `false` | bağ boş |
| 8 | bağlama hiç gelmez ya da 404 / 409 almıştı (kaydı yok) | 200 `false` | yok; sonradan yinelenirse 7. sıra | kapatma kaydı durur |
| 9 | geri alma aynı anahtarla tekrar gelir | ilk yanıtı; yeni yazma yok | değişmez | değişmez |
| 10 | hesap yok, silinmiş ya da platform hesabı | 404 | kaydı yoksa ve sonra gelirse 404 | bağ boş (platform hesabında K1'in bağını boşaltarak) |

- 3. ve 4. sırada bağlama yeni bağ kurmadıysa (çift zaten bağlıydı) sonuç 2. sıradır.
- **Hiçbir sırada** hesap, istekteki kişiye K1 ile bağlıyken geri almanın anahtarına `false` yazılmaz.
- 6. ve 7. sırada açık yok: bağlamanın 5. ve 7. adımı bağı ancak kendi anahtar kaydıyla aynı işlemde kurar. Kapatma kaydı varken bu kayıt tekil dizine takılır, bağ da geri döner. Dizin yoksa iki uç da 503 verir (2. adım).
- 10. sırada kapatma kaydı gerekmez: Auth kodunda silmeyi geri alan yol yoktur; platform işareti yalnız dolu değerle yazılır (`UserRepository.cs:346-359`, `PlatformAuthController.cs:717-721`). Böyle bir yol eklenirse bu sıra yeniden ölçülür.
- `linkOperationKey` kaydı başka içerikle varsa da "var" sayılır: kullanılmış anahtar bağ kuramaz, geç gelen bağlama 409 `LINK_OPERATION_KEY_REUSED` alır.

Hesabın durumuna göre:

- Kapalı ya da sonradan tedarikçi / servis yapılmış hesapta da çalışır: telafi engellenmez.
- **Sonradan platform hesabı yapılmış hesap:** kiracı, hesap, kişi ve anahtar eşleşiyorsa bağ boşalır; yanıt yine olmayan hesabın 404 gövdesidir. Deneme satırı önce, sonuç satırı
  boşaltmayla aynı işlemde yazılır. İşlem kaydı yazılmaz (yalnız 200 yanıtı kaydedilir); yineleme bağı boş bulur, yine 404 alır. Eşleşme yoksa hiçbir şey yazılmaz.
  Boşaltma 3 turda yazılamazsa 503 `LINK_CONTENTION`, sonucu bilinmezse 503 `LINK_RESULT_UNKNOWN` döner (okunacak işlem kaydı yoktur); aynı anahtarla yinelenir.
  - *Kiracı izolasyonu bozulmaz:* süzgeçte `TenantId` durur; başka kiracının hesabına dokunulamaz. Yalnız HCM'nin kurduğu iki bağ alanı değişir.
  - *Bilgi sızmaz:* gövde ve kod aynıdır. Boşaltma için bağı kuran anahtarı ve çifti bilmek gerekir; onu bilen, bağı kuran servistir ve hesabın neden görünmediğini öğrenmez.
    Bağ kalsaydı kişi dolu görünür, yeni bağlama açıklanamayan `PERSON_ALREADY_LINKED` alırdı.

**Sonradan düzeltme** (OD-8). Yanlış kurulmuş, kesinleşmiş bağ aynı uçla çözülür; ayrı uç yoktur:

1. HCM `unlink` çağırır: **yeni** bir `operationKey`, bağı kuran anahtar (`linkOperationKey`), hesap, kişi, `requestedBy: user` ve isteyen kullanıcı.
2. 200 `true`: bağ çözüldü. 200 `false`: bağ bu anahtarın değildir ya da zaten çözülmüştür; **bu istek hiçbir şeyi düzeltmemiştir**. 404 `ACCOUNT_NOT_FOUND`: hesap HCM'ye görünmüyor. Gönderilen üç değer doğruysa bağ kalmamıştır; anahtar yanlışsa ve hesap sonradan platform hesabı yapıldıysa bağ durur (AC-29). Yanıt bu iki hâli ayırmaz. HCM 200 `false` ve 404'ü başarı diye göstermez, aşağıdaki doğrulamayı yapar.
3. Doğru bağ, yeni bir anahtarla `link` çağrılarak kurulur. Çözülmüş bağın anahtarı yeniden kullanılmaz: ilk yanıtını döndürür, bağ kurmaz (AC-2).

**HCM'nin doğrulaması** (200 `false` ve 404'ten sonra):

| Adım | Bakılan | Sonuç |
|---|---|---|
| a | `/users-by-persons` ile o kişi | satır dönerse bağ **duruyordur**; düzeltme tamamlanmamıştır |
| b | satır dönmediyse, HCM'nin kendi kaydı: gönderilen anahtar, bu hesap ve kişi için `link` 200 `changedByThisKey: true` almış **son** anahtar mı? | evetse bağ yoktur, iş bitmiştir |
| c | b'nin yanıtı hayır ya da bilinmiyor | "doğrulanamadı" yazılır ve Auth sahibine bildirilir; okuma platform hesabını göstermediği için boş yanıt tek başına kanıt değildir |

Okuma boşken aynı kişiye yeni `link` 409 `PERSON_ALREADY_LINKED` alıyorsa bağ, HCM'nin göremediği bir hesaptadır; o da c gibi ele alınır.

- **Süre sınırı yoktur:** işlem kaydı süreyle silinmez (Bölüm 4), kural bağın yaşına bakmaz. Kapalı hesapta da çalışır.
- **HCM'nin bulabilmesi gereken üç değer:** bağı kuran anahtar, hesap kimliği, kişi. HCM bunları **ilk bağdan itibaren** kalıcı saklar (Bölüm 7.3, 6. satır). Auth bağı kuran anahtarı hiçbir yanıtta geri vermez; platform hesabı okuma uçlarında görünmediği için hesap kimliği de HCM'de durmalıdır.
- `link` 200 `false` döndüyse bağı daha önceki bir HCM işi kurmuştur; düzeltmede **o işin** anahtarı verilir (AC-6).
- Çözme ile yeni bağ iki ayrı istektir; arada hesap bağsızdır.
- Anahtarsız çözme yolu yoktur. Yetki, K5 ve gerekçe çağırandadır; Auth izinde bağın çözüldüğü, isteyen ve kişi durur (Bölüm 21).

### 8.3 Silme

- `SoftDeleteAsync` tek belge güncellemesinde `IsDeleted`, `DeletedAt` **ve** iki bağ alanını birlikte yazar. Tek belge yazması bölünmez; işlem gerekmez. Metot boşalan kişi kimliğini döndürür (`FindOneAndUpdate`, önceki hâl).
- PR 574'ün sırası korunur: deneme → açılış kaydı → silme → oturumları kapat.
- **Deneme satırı:** silmeden önce okunan hesapta bağ varsa, silmenin deneme satırının ayrıntısına `personId` konur. Bağ yoksa satır bugünkü gibidir.
- **Sonuç satırı:** silme bir kişi döndürdüyse, sonra bir `auth.user.person-unlinked` satırı yazılır. Kişi kimliği **silmenin döndürdüğü değerdir**; önceden okunan değil.
- Bu satırın aşaması `outcome`'dur (`attempt` olsaydı geçmişte "Unresolved" görünürdü). **Kendi deneme kimliğini** taşır; silmenin kimliği ayrıntıda durur. Aynı kimlik kullanılsaydı oturum kapatma başarısız olduğu halde geçmiş "başarılı" gösterirdi.
- Satır yazılamazsa: hesap silinmiştir, oturumlar kapatılır, yanıt PR 574'ün "tamamlanamadı" 503'üdür. Yönetici yinelerse 404 alır, satır sonradan tamamlanmaz; kimin bağlı olduğu deneme satırından okunur.
- Bağ, okuma ile silme arasında kurulduysa deneme satırı onu taşımaz. Sonuç satırı da yazılamazsa kişi, o bağlamanın kendi deneme ve sonuç satırında durur.
- Kapatılan (pasif) hesabın bağı kalır.

### 8.4 Arama

**Kim çıkar:** kiracı içinde, canlı, kapalı olmayan (davetli dahil), `PersonId` boş, platform olmayan, tedarikçi ve servis olmayan hesap. Tür alanı hiç olmayan eski hesap **listelenir**.

**Neye bakılır:** yalnız ad ve soyad. Metin boşluklardan sözcüklere bölünür (yalnız Çince metin hariç, aşağıda). İki yol vardır: **genel arama** (her sözcük ad ya da soyadda geçmelidir) ve **tam ad** (aşağıda). Regex özel karakterleri kaçırılır. Türkçe `i ı İ I` birbirine denktir.

**En az uzunluk** (`UserPersonLinkSearchText.cs`, tek yer):

- *Harf*: Unicode harf sınıfı (`Rune.IsLetter`; Latin, Kiril, Arap ve Çin yazısı dahil). Rakam ve noktalama harf değildir. Birleşen işaret (Unicode `M`) sayılmaz, bitişikliği de bozmaz.
- *Çince karakter*: şu aralıklardaki harf: U+3400–U+4DBF, U+4E00–U+9FFF, U+F900–U+FAFF, U+20000–U+2FA1F, U+30000–U+323AF. Sayım kod noktasıyla yapılır, UTF-16 birimiyle değil.
  Kana, Hangul, `々`, `〇` ve Çince noktalama bu kümede **değildir**. Japonca ve Korecede kullanılan aynı karakterler ayırt edilemez, onlara da Çince kuralı uygulanır.
- **Yalnız Çince:** boşluklar atılınca her karakter Çinceyse toplam 2 karakter yeter; genel arama yapılır. Boşluklar atılır ve metin sözcüklere bölünmeden **tek bitişik metin** olarak aranır: `李 伟` = `李伟`. Bu kolda **kayıtlı** ad ve soyaddaki boşluklar da atılır.
- **Öteki her metin (karışık dahil):** en az bir sözcükte yan yana 3 harf varsa genel arama yapılır (KS-1). Karışık metinde Çince karakter de harf sayılır.
- **Kısa metin:** hiçbir sözcüğünde yan yana 3 harf yoksa genel arama **yapılmaz**. En az iki sözcük ve en az bir harf varsa yalnız tam ad yolu çalışır; yoksa 400.

| Metin | Sonuç | Neden |
|---|---|---|
| `a`, `el`, `123`, `.*` | 400 | 3 harf yok |
| `ela`, `Ela 42` | arar | 3 Latin harf |
| `el bo`, `a b c` | yalnız tam ad | yan yana 3 harf yok; "Ela Bora" çıkmaz (KS-1) |
| `1 2`, `. .` | 400 | harf yok |
| `李`, `𠮷` | 400 | tek Çince karakter (ikincisi iki UTF-16 birimidir) |
| `李伟`, `李 伟`, `𠮷田` | arar | yalnız Çince, 2 karakter; ilk ikisi aynı aramadır |
| `李a`, `李伟1`, `李伟。` | 400 | karışık, tek sözcük; yan yana 3 harf yok |
| `李伟 ab`, `김 민수` | yalnız tam ad | iki sözcük; yan yana 3 harf yok |
| `李伟a` | arar | karışık; yan yana 3 harf var |
| `さと`, `김수` | 400 | tek sözcük; harf ama Çince değil, 3 harf yok |

**Çince ad ayrı alanlarda** (CT yorumu): soyad `李`, ad `伟` diye yazılmış hesap, boşluksuz `李伟` aranınca da bulunmalıdır; yoksa 2 karakter kuralı işe yaramaz. Bu yüzden yalnız Çince
metin, soyad + ad ve ad + soyad bitişik yazımında da aranır. Öteki yazılarda bu yapılmaz.

**Tam ad yolu** (KS-1): adının bütün sözcükleri 3 harften kısa olan kişi genel aramayla bulunamaz; tam adı yazılınca çıkar.

- Karşılaştırma **tam eşitliktir**; başlangıç ya da içerme değildir. Metin, `ad soyad` ya da `soyad ad` sırasındaki adın **bütününe** eşit olmalıdır. Başka sıra ve eksik sözcük bulmaz.
- Baştaki ve sondaki boşluk atılır, aradaki boşluklar tek boşluk sayılır; metinde ve kayıtlı adda aynı kural geçerlidir. Boşluk: ASCII boşluk ve sekme, U+00A0, U+3000.
- Büyük/küçük harf ve Türkçe `i ı İ I` kuralı genel aramayla **aynıdır** ve aynı yardımcıdan gelir; aksan denkliği yoktur (`is oz`, "İş Öz"ü bulmaz; AC-15).
- Yalnız bu tür kişilere yarar: eşitlik yüzünden, yan yana 3 harfli sözcüğü olan bir ad kısa metinle hiç eşleşmez.
- **Liste taranamaz:** kısa metin, adı tam olarak o olan hesaplardan başkasını döndürmez; "yaklaşan" sonuç, sayı ya da ipucu verilmez. Eşleşme yoksa yanıt boş listedir.
- Kim çıkar kuralı, kiracı sınırı, sıralama, `take`, satır alanları ve günlük kuralı genel aramayla aynıdır.
- Çince ad bu yola girmez: yalnız Çince metin 2 karakterle genel aramada bulunur (OD-5, AC-40, AC-42).

**Sorgu biçimi:** taban süzgeci (kiracı, canlılık, kapalı, bağ, tür, platform) tek yerden kurulur ve iki yolda da aynıdır. Ad koşulu, ad ve soyaddan hesaplanan **tek metne** bakan `$expr` + `$regexMatch` koşuludur:

| Yol | Hesaplanan metin | Desen |
|---|---|---|
| genel | `ad ⏎ soyad`; her sözcük için bir koşul | kaçırılmış sözcük |
| genel, yalnız Çince metin | `soyad+ad ⏎ ad+soyad`; kayıtlı ad ve soyaddaki boşluklar da atılır | boşlukları atılmış metnin tamamı, tek desen |
| tam ad | `ad boşluk soyad ⏎ soyad boşluk ad` | satır başı, isteğe bağlı boşluk, aralarında bir ya da çok boşlukla kaçırılmış sözcükler, isteğe bağlı boşluk, satır sonu (`m` seçeneği) |

- İstekten gelen değer **hiçbir `$or` içine konmaz**. Neden: aynı alana eşitlikli `$or`, önbelleğe alınan sorgu planında ilk çağrının değeriyle kalabilir; sonuç her çağrının kendi değerine bağlı olmalıdır (AC-67). Eşitlik listesi gerekirse `$in` yazılır. Taban süzgecinin değişmez değerli hazır koşulları (`PlatformAccountFilter`) kapsam dışıdır.
- Desen sabit değer olarak verilir (`$literal`): `$` ile başlayan metin alan yolu ya da ifade sayılmaz.
- `TenantId` düz eşitlik olarak `$expr` **dışında** kalır; yalnız ad koşulu `$expr` içindedir.
- Boş ad alanı boş metin sayılır (`$ifNull`). Eşleşen kayıt tek sorguda bir kez gelir; birleştirme ve tekilleştirme gerekmez.
- Dizin: iki yol da `TenantId_1` ile kiracıyı daraltır; yeni dizin eklenmez (Bölüm 19.3).

**Yanıt:** ada göre (ad, soyad, sonra kimlik) ilk `take` satır; `take + 1` satır okunur, fazlası `hasMore` olur. Satırda yalnız `userId`, `displayName`, `email` vardır; rol, son giriş, telefon ve kişi
kimliği yoktur. Toplam sayı ve sayfa yoktur. Tüketici 20 satır ister.

**Günlük:** aranan metin hiçbir düzeyde yazılmaz. Veri tabanı hatasının metni süzgeci taşıyabilir; bu yüzden istisnanın yalnız türü yazılır.

Bilinen sınırlar: adı ve soyadı boş hesap aramada çıkmaz. Kullanıcı açma ve düzenleme ad ve soyadı zorunlu tutar; yine de soyadı boş kalmış ve adı 3 harften kısa bir hesap bulunmaz (tek sözcük 400 alır). Korece ve kana adlar, adı kısaysa **boşlukla** yazılınca bulunur (`김 민수`); bitişik yazım yalnız Çincede aranır.

### 8.5 Servis belirteci alıcısı

- ASP.NET kimlik şeması değil, küçük bir doğrulayıcıdır: hazır şema yanlış kitlede 401 verir, sözleşme 403 ister.
- **Karar sırası** (beş uçta aynı, gövdeden önce; Bölüm 8.6):

| # | Durum | Yanıt |
|---|---|---|
| 1 | istekte belirteç yok: tek bir `Authorization: Bearer <metin>` başlığı bulunmuyor (başlık hiç yok, boş, birden çok ya da başka şema) | 401 `CREDENTIAL_REQUIRED`; doğrulama ayarına **bakılmaz** |
| 2 | belirteç var, Auth'ta doğrulama ayarı yok ya da okunamıyor | 503 `LINK_STORE_UNAVAILABLE`: belirtecin geçerli olup olmadığı söylenemez |
| 3 | belirteç var, ayar var, belirteç geçersiz | 401 `CREDENTIAL_REQUIRED` |
| 4 | belirteç geçerli, yetkisi yok ya da kiracı açık değil (Bölüm 8.5.1) | 403 `SERVICE_NOT_ALLOWED` |

- **401 veren denetimler** (3. satır, belirteç geçersiz): RS256 imza ve algoritma, yayımcı, süre (`JwtValidationDefaults.ClockSkew`), `iat = nbf` ve `exp = nbf + 300`, tam olarak beklenen on alan (eksik, fazla ya da yinelenen alan yok), `sub`, `tenant_id` ve `jti` boş olmayan GUID, `actor_type = service`. Emsal: `HasExactServiceClaims` (`TrustedServiceTokenValidationExtensions.cs:273-312`).
- **Beş ucun hepsi** (arama, `link`, `unlink`, iki okuma) aynı belirteci ister: tek kitle, tek istemci (OD-7).
- **403 veren denetimler** (4. satır): kitle, `service_name = Diten.HCM`, `sub = ServiceClientIdentityIds.FromClientCode("svc-hcm-account-link")` [öneri], `tenant_id` = gövdedeki `tenantId`.
- **Kitle yalnız bu beş uçta geçer.** Auth'un öteki iç uçları ve kullanıcı uçları bu belirteçle 401 verir (OD-2).
- Açık anahtar, `ServiceIdentityTokenIssuer` ayarındaki etkin anahtardan türetilir; doğrulama için yeni ayar yoktur. Bu ayar belirteç **üretimiyle** ortaktır; kapatma için kullanılmaz (Bölüm 19.5).
- Anahtar değişimi, HCM'nin bu beş uca çağrıları durdurulup verilmiş belirteçlerin ömrü dolunca yapılır: tüketici 401 alan çağrıyı yinelemez, işletime bildirir.
- **Ortak iç anahtar beş uçta da kabul edilmez.** Yalnız onu taşıyan istek, değeri doğru olsa da 401 `CREDENTIAL_REQUIRED` alır. İki kimlik birlikte gelirse karar yalnız belirtece göre verilir; anahtar okunmaz. Yeni denetleyici `IInternalEventAuthService` kullanmaz.
- **JWT kütüphanesi:** alıcı, kod başlarken ana dalda olan sürümle yazılır; bu paket kütüphaneyi yükseltmez. Yükseltmeyi MOD-0017-FU02 DL-0 yapar ve sınar: bu paket önce girdiyse AC-20, AC-46, AC-47 ve AC-59 testleri yükseltmeden sonra da yeşil kalmalıdır.

### 8.5.1 Açık kiracılar listesi (KS-6)

Bir kiracıda beş ucun çalışması için **iki** kayıt gerekir:

| | İzin listesi | Açık kiracılar listesi |
|---|---|---|
| Ayar | `ServiceClientRegistry:Clients[].Tenants[]` (var olan) | `AccountPersonLink:AllowedTenants[]` [öneri] (yeni) |
| Ne yapar | o kiracı için belirteç **alınabilir** | o kiracının belirteci beş uçta **kabul edilir** |
| Bakan yer | belirteç veren uç | beş ucun alıcısı, her istekte |
| Kapatma | izin listesinden silmek kapatmaz (runbook) | **yalnız bu listeyle** yapılır; Auth yeniden başlayınca |

Örnek (uydurma kimlik): `AccountPersonLink__AllowedTenants__0 = 11111111-1111-1111-1111-111111111111`.

- **Denetim:** belirteç geçerli bulunduktan sonra belirtecin `tenant_id` değeri listede aranır; yoksa 403. Gövde okunmadan ve veri tabanına dokunulmadan verilir: kapalı kiracıda bozuk gövde de 400 değil 403 alır. Gövdedeki `tenantId` ile eşitlik denetimi (Bölüm 8.6) ayrıca sürer.
- **Kapalı-başarısız:** liste **boş**, **eksik** ya da **bozuksa** beş uç bütün kiracılara 403 verir. Hiçbir durumda "herkese açık" anlamına gelmez; joker değer yoktur.
- **Bozuk:** ayarın kendisinde bir değer vardır (yanında öğeler olsa da); ya da bir öğe boştur, `D` biçiminde GUID değildir ya da boş GUID'dir. Tek bozuk öğe **bütün listeyi** geçersiz kılar; geçerli öğeler ayıklanıp kullanılmaz. Yinelenen kimlik hata değildir.
- **Açılış:** bozuk liste Auth'u **durdurmaz**; giriş ve öteki uçlar çalışır, yalnız bu beş uç kapalı kalır. Bilerek `ServiceClientRegistry`'den farklıdır (orada bozuk bildirge açılışı durdurur): bir ekin ayarındaki yazım hatası bütün kullanıcıların girişini kesmemelidir.
- **Yeniden başlatma gerekir:** liste açılışta bir kez okunur; çalışırken değişen ayar etki etmez. Birden çok Auth örneği varsa hepsi yeniden başlatılır.
- **Ayar kaynakları:** .NET kaynakları diziyi sıra numarasıyla birleştirir; üst kaynakta kısaltılan liste alttakinin fazla öğesini silmez. Bu yüzden liste tek bir yerde yazılır ve depodaki `appsettings*.json` dosyalarında bulunmaz (AC-73).
- **Okuma biçimi:** bölüm elle okunur: önce ayarın kendi değeri (`IConfigurationSection.Value`), sonra öğeleri (`GetChildren()`). `Get<string[]>()` **kullanılmaz**: öğelerle birlikte duran tek değeri bildirmez. Ayarın kendisinde değer varsa, boş metin de olsa, liste bozuktur. Üst kaynağa yazılan boş dizi (`[]`) alttaki diziyi silmez, kapatma yolu değildir. Böylece üst kaynağa yazılan tek değer, alttaki diziye bakılmadan herkesi kapatır (Bölüm 19.5, "hepsi"). Emsal: `ServiceClientRegistryStartup.Read`.
- **Açılış günlüğü:** her açılışta bir satır: açık kiracı sayısı ve kimlikleri. Bozuk listede hata düzeyinde bir satır: ayar adı ve öğe sırası; **değer yazılmaz**.
- **Verilmiş belirteç:** alıcı listeye her istekte baktığı için kapatma, belirtecin ömrünü (300 saniye) **beklemez**; yeniden başlayan Auth, önceden alınmış geçerli belirteci de reddeder.
- **403'ün ayırt edilmesi:** beş uçta 403'ün gövdesi her nedende aynıdır; çağıran, listede olmayan kiracıyı yanlış istemciden ayıramaz. İşletmen ayırır: günlük satırının nedeni `tenant-not-open`'dır (Bölüm 8.0.1). İzin kaydı eksikliği bu uçlara hiç gelmez: belirteç alınırken 403 döner ve denetim günlüğünde `tenant_grant_missing` olarak durur. Kullanıcının izin eksikliği HCM'dedir.
- **Kapalı kiracıda:** geri alma ve düzeltme de çalışmaz, okuma da. Acil kapatma düzeltmeyi beklemez; HCM bekleyen işi aynı anahtarla saklar ve açılınca yineler (Bölüm 7.3, 19.5). Var olan bağlar durur, silinmez; kullanıcı silme bağı yine boşaltır (Bölüm 8.3), çünkü o yol bu uçlardan geçmez.

### 8.6 Denetim sırası ve hata gövdesi

- Beş uçta da servis belirteci **gövdeden önce** denetlenir: yetkilendirme süzgecinde, model bağlamadan önce. Kimliksiz bozuk gövde 401 alır.
- Yeni denetleyici `[ApiController]` **taşımaz**. Taşısaydı bozuk JSON ya da GUID, ASP.NET'in ProblemDetails gövdesiyle 400 alırdı (Auth'ta `InvalidModelStateResponseFactory` yoktur). Denetleyici model hatasını kendisi 400 `INVALID_REQUEST` ve `{ code, message }` yapar.
- Kiracı karşılaştırması gövde ister; bu yüzden beş uçta da gövde doğrulamasından sonra, veri tabanına dokunmadan önce gelir.

### 8.7 Yarıda kalan deneme (OD-3d)

Süreç, deneme satırından sonra ve işlemden önce durabilir. O deneme geçmişte `Unresolved` görünür. Aynı istek yinelenince **aynı** deneme sonuca bağlanır:

- Deneme kimliği kiracı + anahtar + içerikten türetilir; yineleme aynı satırı bulur, ikincisini açmaz.
- Sonuç satırının kimliği deneme kimliği + `outcome`'dan türetilir; ret satırınınki deneme kimliği + ret kodundan. Aynı anda gelen iki yineleme de tek kapatan satır bırakır.
- **Açık deneme** = deneme satırı var, sonuç ve ret satırı yok. Kesin bir yanıt verilirken açık deneme kapatılır:

| Yinelemenin yanıtı | Denemeyi kapatan satır |
|---|---|
| 5. ya da 7. adım, geri alma işlemi (200) | sonuç satırı, aynı işlemde |
| 3. adımda kapatma kaydından 200 `false` | sonuç satırı, yanıttan önce |
| 409 uygunluk ve çakışma retleri | ret satırı (Bölüm 21) |
| 404 `ACCOUNT_NOT_FOUND` ya da 409 `LINK_OPERATION_KEY_REUSED` | ret satırı, yanıttan önce |
| platform hesabında bağı boşaltan 404 (AC-29) | sonuç satırı, aynı işlemde |

- Açık deneme yoksa bu yollar hiçbir satır yazmaz. Kapatan satır yazılamazsa 503 `LINK_AUDIT_UNAVAILABLE`.
- 503 kesin yanıt değildir; deneme açık kalır, yineleme bekler. Hiç yinelenmeyen deneme `Unresolved` kalır; kendiliğinden kapatılmaz.
- Denemenin isteyeni ilk yazandır. Yinelemeyi arka plan işi yaparsa sonuç satırı `system` işaretini taşır, deneme satırı değişmez.
- Okuma kiracıyla sınırlı, `_id` ile ve majority düzeyindedir (Bölüm 8.0.1, 4. madde).

## 9. Layout & Shell Contract

Ekran yok. Razor `Layout` satırı, menü, kaynak metni ve manifest değişmez.

## 10. Backend File Convention

Golden Reference klasör ve ad düzeni; `BulkDelete` yok, çünkü DataTable yok.

```text
Features/UserPersonLinks/
├── Commands/      LinkUserPersonCommand.cs, UnlinkUserPersonCommand.cs
├── Queries/       GetUserPersonLinkCandidatesQuery.cs, GetUserPersonLinksByUsersQuery.cs, GetUserPersonLinksByPersonsQuery.cs
├── Handlers/
│   ├── CommandHandlers/  LinkUserPersonHandler.cs, UnlinkUserPersonHandler.cs
│   └── QueryHandlers/    GetUserPersonLinkCandidatesHandler.cs, GetUserPersonLinksByUsersHandler.cs, GetUserPersonLinksByPersonsHandler.cs
├── Validators/    LinkUserPersonValidator.cs, UnlinkUserPersonValidator.cs, GetUserPersonLinkCandidatesValidator.cs,
│                  GetUserPersonLinksByUsersValidator.cs, GetUserPersonLinksByPersonsValidator.cs
├── UserPersonLinkability.cs
├── UserPersonLinkSearchText.cs
└── UserPersonLinksModels.cs
```

Mongo sürücüsü yalnız Persistence katmanındadır.

## 11. Frontend File Contract

Ön yüz dosyası yok.

## 12. Validation Rules

| Alan | Kural | Hata |
|---|---|---|
| `tenantId`, `userId`, `personId` | zorunlu, boş GUID değil | 400 |
| `requestedBy` | zorunlu; tam olarak `user` ya da `system` | 400 |
| `requestedByUserId` | `user` iken zorunlu, boş GUID değil; `system` iken gönderilmez | 400 |
| `operationKey`, `linkOperationKey` | `\A[A-Za-z0-9._:-]{1,128}\z` | 400 |
| `unlink`: `operationKey` ≠ `linkOperationKey` | farklı olmalı | 400 |
| `query` | denetim karakteri (Unicode `Cc`, U+0000 dahil) taşıyamaz, sekme boşluk sayılır; kırpılır; en çok 100 karakter; en az uzunluk ve kısa metin kuralı Bölüm 8.4 | 400 |
| `take` | 1–50; yoksa 50 | 400 |
| `userIds`, `personIds` | 1–500 öğe; sınır **tekrarlar elenmeden** sayılır; içinde boş GUID olamaz | 400 |

Gövde hiç okunamazsa (bozuk JSON, GUID olmayan değer, boş gövde) yanıt yine 400 `INVALID_REQUEST`'tir; kimlik denetimi önce gelir (Bölüm 8.6).

`requestedByUserId` için hesap araması yapılmaz; değer HCM'nin beyanıdır ve denetimde öyle işaretlenir (Bölüm 21).

## 13. Failure Path to Verify

| Durum | Beklenen | AC |
|---|---|---|
| iki istek aynı kişiyi ya da aynı hesabı yarışarak bağlar | biri 200, öteki 409 | AC-1, AC-32 |
| yineleme; anahtarın farklı içerikle kullanımı | ilk yanıt; 409 | AC-2, AC-3 |
| telafi, bağlama isteğinden önce gelir | geç gelen istek bağ kurmaz | AC-5 |
| telafi, süren bağlama isteğiyle yarışır | bağ dururken "değiştirmedi" yanıtı yazılmaz; Bölüm 8.2 sıra tablosu | AC-31 |
| başka kiracı, silinmiş hesap, platform hesabı | 404, aynı gövde | AC-8 |
| tekil dizin kurulamamış | iki yazma ucu 503 | AC-10 |
| süreç deneme satırından sonra durur, istek yinelenir | aynı deneme sonuca bağlanır | AC-62, AC-63 |
| silmede bağ satırı yazılamaz | 503 "tamamlanamadı"; oturumlar kapalı | AC-12 |
| veri tabanı yanıt vermiyor | 503; boş liste değil | AC-18 |
| kısa metinle liste taranmak istenir | yalnız tam ad eşleşmesi döner | AC-65 |
| belirteç yok ya da geçersiz / yanlış servis, istemci ya da kiracı (beş uç) | 401 / 403 | AC-20, AC-21, AC-46 |
| istek yalnız ortak iç anahtar taşır (beş uç) | 401 `CREDENTIAL_REQUIRED` | AC-47 |
| Auth'ta doğrulama ayarı yok: belirteçsiz istek / belirteçli istek (beş uç) | 401 / 503 | AC-30 / AC-20 |
| geri alma 404 ya da 200 `false` döner | HCM başarı saymaz, doğrular (Bölüm 8.2) | AC-4, AC-29 |
| kiracı açık kiracılar listesinde değil (gövde bozuk olsa da); liste boş, eksik ya da bozuk (beş uç) | 403; Auth'un öteki uçları çalışır | AC-71, AC-72 |
| başka servis dizin kitlesini ister (DL-2) | çift tablosu reddeder | AC-70 |
| yanlış kurulmuş bağ sonradan düzeltilir | saklanan anahtarla çözülür, doğru bağ yeni anahtarla kurulur | AC-68 |
| çakışma 3 turda bitmiyor | 503 `LINK_CONTENTION`; bağ ve işlem kaydı yazılmaz | AC-27 |
| kaydetme sonucu bilinmiyor | kayıttan okunur, yoksa 503 `LINK_RESULT_UNKNOWN` | AC-57 |
| bağlı çift yeni anahtarla istenirken bağ geri alınır ya da hesap silinir | bağsız hesap için 200 dönmez; baştan değerlendirilir | AC-28 |
| bağdan sonra platform hesabı yapılmış hesapta geri alma | 404, aynı gövde; bağ boşalır | AC-29 |
| kimliksiz bozuk gövde / kimlikli bozuk gövde | 401 / 400, `{ code, message }` | AC-30, AC-49 |

## 14. Authorization Convention

- Yeni izin anahtarı **yok**. Uçlar kullanıcıya açık değildir; `[HasPermission]` yerine beş uçta da Bölüm 8.5'teki servis kimliği kullanılır.
- Kullanıcının izni ve K5 çağıranda denetlenir. Auth bunu yeniden denetlemez ve pakette bu açıkça sınırdır.
- Beş uç ayrıca açık kiracılar listesiyle sınırlıdır; listede olmayan kiracıda geçerli belirteç de 403 alır (Bölüm 8.5.1, AC-71).
- Ortak iç anahtar hiçbir uçta geçmez (OD-7, AC-47). Aramanın sınırları Bölüm 8.4'tedir.
- Bağ, rol, izin ya da belirteç üretmez (AC-23, AC-48).

## 15. Gateway / API Routing Decision

Rota **eklenmez**. `/internal` yolu Gateway'de bugün de yoktur (`gateway/` altında arandı, sonuç boş). `integration-agent` işi yoktur. AC-56 bunu ölçer.

## 16. Acceptance Criteria

- [ ] AC-1 (zorunlu) — Aynı kişiyi iki hesaba aynı anda bağlayan iki istekten tam olarak biri 200 alır; öteki 409 `PERSON_ALREADY_LINKED` alır.
- [ ] AC-2 (zorunlu) — Aynı `operationKey` ile yinelenen `link` ve `unlink`, `changedByThisKey` dahil ilk yanıtı döndürür; ikinci bağ, ikinci işlem kaydı, ikinci deneme ve ikinci sonuç satırı oluşmaz. Bağ sonradan çözülmüş olsa da yanıt aynıdır.
- [ ] AC-3 (zorunlu) — Aynı `operationKey` farklı tür, hesap, kişi ya da `linkOperationKey` ile gelirse 409 `LINK_OPERATION_KEY_REUSED` döner ve bağ değişmez; yalnız isteyen (`requestedBy`, `requestedByUserId`) farklıysa ilk yanıt döner.
- [ ] AC-4 (zorunlu) — `unlink` yalnız `linkOperationKey` ile kurulmuş ve hâlâ aynı olan bağı boşaltır; bağı başka anahtar kurduysa 200 `changedByThisKey: false` döner ve bağ kalır. Kapalı hesapta da çalışır.
- [ ] AC-5 (zorunlu) — `unlink`, bağlama isteğinden önce gelirse, sonradan gelen `link` 200 `changedByThisKey: false` alır ve hesap bağsız kalır.
- [ ] AC-6 (zorunlu) — Zaten aynı kişiye bağlı hesap yeni anahtarla bağlanınca 200 `changedByThisKey: false` döner; bu yeni anahtarla geri alma bağı çözmez.
- [ ] AC-7 (zorunlu) — Kapalı hesap (yöneticinin kapattığı, işaretsiz eski kapalı, kapatılmış davet), tedarikçi ve servis hesabı 409 `ACCOUNT_NOT_LINKABLE` alır. Hesap 4. adım ile işlem arasında kapatılırsa da bağ kurulmaz.
- [ ] AC-8 (zorunlu) — Olmayan, silinmiş, başka kiracıdaki ve platform hesabı `link` ve `unlink` için aynı 404 gövdesini alır; açık deneme yoksa hiçbir satır yazılmaz (ayrıca AC-29).
- [ ] AC-9 (zorunlu) — Kişi alanı olmayan eski kayıt ve `PersonId: null` taşıyan yeni kayıtlar tekil dizinle çakışmaz: aynı kiracıda arka arkaya iki kullanıcı açılır.
- [ ] AC-10 (zorunlu) — İki tekil dizinden biri yoksa ya da tanımı farklıysa `link` ve `unlink` 503 `LINK_STORE_UNAVAILABLE` döner ve hiçbir şey yazılmaz.
- [ ] AC-11 (zorunlu) — Bağlı hesap silinince aynı yazmada iki bağ alanı boşalır ve aynı kişi başka hesaba bağlanır: silinmiş hesap kişiyi kilitlemez. Hesap yalnız kapatılınca bağ kalır ve kişi başka hesaba bağlanamaz.
- [ ] AC-12 (zorunlu) — Silmede bağ satırı yazılamazsa yanıt 503 "tamamlanamadı"dır; hesap silinmiş ve oturumları kapanmıştır.
- [ ] AC-13 (zorunlu) — Arama bağlı, kapalı, silinmiş, tedarikçi, servis ve platform hesaplarını döndürmez.
- [ ] AC-14 (zorunlu) — Yalnız Çince olmayan metinde en az bir sözcükte yan yana 3 harf yoksa genel arama yapılmaz. Boş, yalnız boşluk, `a`, `el`, `123`, `.*` ve `1 2` 400 alır; `el bo` ve `a b c` yalnız tam ad yoluna gider. `ela` ve `Ela 42` genel aramadır. 100 karakterden uzun metin 400 alır.
- [ ] AC-15 (zorunlu) — `ismail` ve `ISMAIL` araması "İsmail"i, `ilgin` araması "Ilgın"ı bulur; başka harf denkliği (ş / s gibi) yapılmaz.
- [ ] AC-16 (zorunlu) — Başka kiracının hesabı ve bağı beş uçta da görünmez ve değişmez: yazmada 404 alır, aramada ve toplu okumalarda yanıtta yoktur. Aynı `operationKey` iki kiracıda bağımsızdır: biri ötekinin yanıtını almaz, 409 vermez.
- [ ] AC-17 (zorunlu) — Toplu okumalar tek kimliği de 500 kimliği de tek çağrıda okur; 0 ya da 501 öğe ve boş GUID 400 alır, sınır tekrarlar elenmeden sayılır. Bağı olmayan, bilinmeyen ve silinmiş kimlik yanıtta yoktur.
- [ ] AC-18 (zorunlu) — Veri tabanı hatası ve zaman aşımı beş uçta 503 `LINK_STORE_UNAVAILABLE` döner (kaydetme gönderildikten sonrası AC-57'dir); hiçbirinde boş liste ya da 500 dönmez ve hata metni sızmaz.
- [ ] AC-19 (zorunlu) — `users-by-persons` sorgusu `ux_users_tenant_person_active` dizinini kullanır (`explain` çıktısında `IXSCAN`).
- [ ] AC-20 (zorunlu) — Beş uç da geçersiz belirteçli istekte 401 döner; nedenler ayrı ayrı ölçülür: imza, algoritma, yayımcı, süre, `iat = nbf` ve `exp = nbf + 300` eşitliği, eksik alan, fazla alan, `actor_type`. Algoritma örneği **aynı anahtarla** RS384 imzalanmış belirteçtir. Doğrulama ayarı yokken **belirteç taşıyan** istek beş uçta da 503 `LINK_STORE_UNAVAILABLE` alır, 401 değil.
- [ ] AC-21 (zorunlu) — Arama ve iki okuma ucu belirteçsiz istekte 401 `CREDENTIAL_REQUIRED`, geçerli `Diten.HCM` bağ belirteciyle 200 döner.
- [ ] AC-22 (zorunlu) — Çift tablosu `TRUSTED_ACCOUNT_PERSON_LINK_CONSUMER` kitlesini yalnız `Diten.HCM` için açar; öteki servisler bu kitleyi, `Diten.HCM` de kendisine yazılmamış kitleleri alamaz. O an ana dalda olan çiftler (girdiyse DL-2'ninki dahil) değişmez.
- [ ] AC-23 (zorunlu) — Bağ kurulunca ve çözülünce kullanıcının rolleri ve izinleri değişmez.
- [ ] AC-24 (zorunlu) — Başarılı her bağlama ve geri alma bir deneme ve bir sonuç satırı bırakır; sonuç satırı yazılamazsa bağ ve işlem kaydı da yazılmamış olur.
- [ ] AC-25 (zorunlu) — Denetim satırının ayrıntısında yalnız Bölüm 21'deki kapalı alan listesi vardır; ad, e-posta, aranan metin, belirteç ve işlem anahtarının metni yoktur. Bağ satırlarının hepsinde (deneme, sonuç, ret, silmenin bağ satırı) `correlationId` vardır ve istektekiyle aynıdır.
- [ ] AC-26 (zorunlu) — `GET /internal/users/contacts` yanıtının alanları değişmez.
- [ ] AC-27 (zorunlu) — Bağlamanın 5. ve 7. adımında ve geri almada ayrı ayrı: süren çakışmada tam 3 tur koşar, sonra 503 `LINK_CONTENTION` döner; bağ, işlem kaydı ve sonuç satırı yazılmaz. Aynı anahtarla yineleme işi bitirir.
- [ ] AC-28 (zorunlu) — Zaten aynı kişiye bağlı hesap yeni anahtarla istenirken bağ geri alınırsa ya da hesap silinirse, yeni istek boşalmış bağ için `changedByThisKey: false` ile 200 almaz: bağı kendisi kurar (`true`) ya da silinmiş hesap için 404 alır. İşlem kaydındaki yanıt da aynıdır.
- [ ] AC-29 (zorunlu) — Bağdan sonra platform hesabı yapılmış hesapta `unlink` olmayan hesabın 404 gövdesini döndürür. Anahtar ve çift eşleşiyorsa bağ boşalır, deneme ve sonuç satırı yazılır ve kişi başka hesaba bağlanır; eşleşmiyorsa bağ kalır.
- [ ] AC-30 (zorunlu) — Beş uçta da belirteç taşımayan istek 401 alır; gövdesi bozuk olsa da, Auth'ta doğrulama ayarı olmasa da.
- [ ] AC-31 (zorunlu) — `unlink`, gösterdiği anahtarın süren `link` isteğiyle yarışınca Bölüm 8.2 sıra tablosunun 3, 4, 5 ve 6. sırasındaki yanıtlar ve son durum oluşur. Hesap istekteki kişiye `linkOperationKey` ile bağlıyken `unlink` anahtarına hiçbir sırada `changedByThisKey: false` yazılmaz; yineleme de aynı yanıtı verir.
- [ ] AC-32 (zorunlu) — Aynı hesabı iki kişiye aynı anda bağlayan iki istekten tam olarak biri 200 alır; öteki 409 `USER_ALREADY_LINKED` alır.
- [ ] AC-33 (zorunlu) — Türü `Unknown` olan ve belgesinde `AccountKind` alanı **hiç olmayan** hesap aramada çıkar ve bağlanır. Ham belge olarak yazılır; `DeactivatedByAdministrator`, `MustChangePassword`, `EmailConfirmed`, `LastLoginAt` ve `PersonId` alanları da yoktur.
- [ ] AC-34 (zorunlu) — Silinen bağlı hesabın geçmişinde silme ve bağın boşalması iki ayrı kayıttır; ikisi de `Succeeded` görünür. Bağ satırında aktör silen yöneticidir; `callerService` ve `requestedBy` yoktur. Oturum kapatma başarısızsa bağ satırı silmeyi "başarılı" göstermez.
- [ ] AC-35 (zorunlu) — Bağlı hesabın silinmesinde, bağ satırı yazılamasa da kişi kimliği silmenin deneme satırında okunur.
- [ ] AC-36 (zorunlu) — Bağ, okuma ile silme arasında değiştiyse sonuç satırı silmenin döndürdüğü kişiyi taşır.
- [ ] AC-37 (zorunlu) — Aranan metindeki regex karakterleri düz metin sayılır: `Ela.*` "Elanur"u, tam ad yolunda `N. Vo` "Ng Vo"yu bulmaz. `$FirstName` ve `$a $b` düz metin olarak aranır: hata vermez, hiçbir hesabı döndürmez. U+0000 ya da satır sonu taşıyan metin 400 alır, 500 değil.
- [ ] AC-38 (zorunlu) — Arama ada göre ilk `take` satırı döndürür (en çok 50); bir fazlası varsa `hasMore: true` olur, yoksa `false`.
- [ ] AC-39 (zorunlu) — Aranan metin yalnız e-postasında geçen hesap dönmez.
- [ ] AC-40 (zorunlu) — Yalnız Çince metinde 2 karakter yeter: `李伟`, `李 伟` ve `𠮷田` arar; `李` ve `𠮷` 400 alır.
- [ ] AC-41 (zorunlu) — Karışık metin Çince istisnasından yararlanmaz: `李a`, `李伟1`, `李伟。`, `さと`, `김수` 400 alır; `李伟 ab` yalnız tam ad yoluna gider; `李伟a` arar.
- [ ] AC-42 (zorunlu) — Soyadı `李`, adı `伟` olan hesap `李伟` ve `李 伟` aranınca bulunur; **kaydı** boşluklu hesap da (soyad alanı `"李 "`, ad alanı `" 伟"`) ikisiyle bulunur. `李 伟`, `李国伟`'yi bulmaz. Aynı bitişik arama Latin adlarda yapılmaz.
- [ ] AC-43 (zorunlu) — Arama satırında yalnız `userId`, `displayName`, `email` vardır; rol, son giriş, telefon, kişi kimliği ve "önerilen seçim" alanı yoktur, tek sonuçta da.
- [ ] AC-44 (zorunlu) — Davet edilmiş ama hiç giriş yapmamış hesap (`IsActive = false`) aramada çıkar ve bağlanır; davet bağlantısının süresi dolmuş olsa da.
- [ ] AC-45 (zorunlu) — `users-by-persons` kapalı hesap için `isActive: false`, etkin ve davetli hesap için `true` döndürür.
- [ ] AC-46 (zorunlu) — Belirteç geçerli ama kitle, servis adı, istemci ya da kiracı yanlışsa beş uç da 403 `SERVICE_NOT_ALLOWED` döner; yanıtta veri yoktur, hiçbir şey yazılmaz.
- [ ] AC-47 (zorunlu) — Beş uç da yalnız ortak iç anahtar taşıyan istekte, anahtar doğru olsa da 401 `CREDENTIAL_REQUIRED` döner (belirteç yok sayılır). Doğru anahtar geçersiz belirteci kurtarmaz; yanlış anahtar geçerli belirteci bozmaz.
- [ ] AC-48 (zorunlu) — Bağ kurulduktan sonra alınan kullanıcı belirtecinin alan adları aynıdır ve kişi kimliği taşımaz.
- [ ] AC-49 (zorunlu) — Açık kiracının geçerli kimliğiyle gelen bozuk JSON, GUID olmayan değer ve boş gövde beş uçta da 400 `INVALID_REQUEST` alır; bütün hata gövdeleri `{ code, message }`'dır.
- [ ] AC-50 (zorunlu) — Deneme ya da ret satırı yazılamazsa 503 `LINK_AUDIT_UNAVAILABLE` döner ve bağ ile işlem kaydı değişmez.
- [ ] AC-51 (zorunlu) — Uygunluk ve çakışma retleri erişim geçmişinde `Refused` görünür.
- [ ] AC-52 (zorunlu) — Aynı anahtar önce iki farklı nedenle reddedilip sonra başarılı olursa iki ret satırı da durur ve geçmiş `Succeeded` gösterir.
- [ ] AC-53 (zorunlu) — Zaten bağlı çift için 200 alan bağlama da bir deneme ve bir sonuç satırı bırakır.
- [ ] AC-54 (zorunlu) — Sonuç satırı yanıttaki `changedByThisKey` değerini taşır; `false` iken `personId` değişmiş gösterilmez (bağ K2 ile dururken K1'in geri alması dahil).
- [ ] AC-55 (zorunlu) — Başarı, ret, 400 ve veri tabanı hatası yollarında günlükte ad, e-posta, aranan metin, belirteç ve kimlik listesi yoktur.
- [ ] AC-56 (zorunlu) — Gateway yapılandırmasında `/internal/users/person-links` yolu yoktur.
- [ ] AC-57 (zorunlu) — Kaydetme sonucu bilinmiyorsa yanıt işlem kaydından okunur; kayıt yoksa ya da okunamıyorsa 503 `LINK_RESULT_UNKNOWN` döner, doğrulanmamış 200 dönmez (bağlamanın 5. ve 7. adımı ve geri alma ayrı). Aynı anahtarla yineleme işi bitirir.
- [ ] AC-58 (zorunlu) — Yazma uçlarının işlem dışı işlem kaydı, hesap ve açık deneme okumaları, istemci ayarı majority değilken de `majority` düzeyiyle gider.
- [ ] AC-59 (zorunlu) — Bağ kitlesiyle alınmış geçerli belirteç Auth'un başka uçlarında (`internal/users/contacts`, `internal/users/display-names`, `api/users`) 401 alır.
- [ ] AC-60 (zorunlu) — `link` ve `unlink` satırları (deneme, sonuç, ret) isteyeni işaretler: kullanıcı işinde `requestedBy: user`, aktör = `requestedByUserId`; arka plan işinde `requestedBy: system`, aktör boş. İkisinde de `callerService: Diten.HCM` yazar.
- [ ] AC-61 (zorunlu) — `requestedBy` eksikse ya da tanınmıyorsa; `user` iken kimlik yoksa; `system` iken kimlik gelirse 400 döner ve hiçbir satır yazılmaz.
- [ ] AC-62 (zorunlu) — Süreç deneme satırından sonra durup aynı istek (arka plan işinden de) yinelenince bağ kurulur ya da çözülür; tek deneme satırı vardır, geçmişte `Unresolved` olan kayıt `Succeeded` olur.
- [ ] AC-63 (zorunlu) — Yarıda kalan denemenin yinelemesi 404, 409 `LINK_OPERATION_KEY_REUSED` ya da kapatma kaydından 200 `false` alırsa aynı deneme `Refused` ya da `Succeeded` olur. **Aynı anda** gelen iki yineleme de tek kapatan satır bırakır. Açık deneme yokken bu yollar satır yazmaz.
- [ ] AC-64 (zorunlu) — Adının hiçbir sözcüğünde yan yana 3 harf olmayan hesap tam adıyla bulunur: "Ng Vo" için `Ng Vo`, `NG vo`, `Vo Ng` ve başta, arada, sonda fazla boşluklu yazım. **Kaydı** boşluklu hesap da bulunur: ad alanı `" Ng "`, soyad alanı `"Vo "`. Aynı kural adı iki sözcüklü hesapta ("Ng Xi" + "Vo"), Kiril ("Ян Ли"), Korece (`김 민수`) ve Türkçe `i` denkliğinde ("İl Iş", `ıl iş`) geçerlidir.
- [ ] AC-65 (zorunlu) — Kısa metin liste taratmaz: `el bo` yalnız "El Bo" hesabını döndürür; "Ela Bora", "El Boz", "Sel Bo" ve "El Bo Can" dönmez, `hasMore: false` olur. `is oz`, "İş Öz"ü bulmaz. Tek kısa sözcük ve harfsiz metin 400 alır.
- [ ] AC-66 (zorunlu) — Tam ad yolu da bağlı, kapalı, silinmiş, tedarikçi, servis ve platform hesaplarını ve başka kiracının aynı adlı hesabını döndürmez.
- [ ] AC-67 (zorunlu) — Aynı sunucuda, üç sorgu biçiminin her biri (genel, yalnız Çince, tam ad) farklı adlarla ve iki kiracıyla art arda en az 12 tur koşulur; her turda yalnız o turun hesabı döner. Giden `find` süzgecinde aranan metin `$or` altında yoktur.
- [ ] AC-68 (zorunlu) — Kesinleşmiş bağ, üzerinden uzun süre geçmiş olsa da saklanan bağlama anahtarıyla, `requestedBy: user` işiyle çözülür (200 `true`). Sonra aynı hesap doğru kişiye, eski kişi başka hesaba yeni anahtarlarla bağlanır. Çözülen bağın anahtarı yeniden gönderilirse bağ kurmaz. Erişim geçmişinde çözme `Succeeded` görünür, aktörü isteyen kullanıcıdır.
- [ ] AC-69 (zorunlu) — Beş ucun her isteği işletim günlüğünde bir satır bırakır; başarı, ret, 400, 401, 403 ve 503 dahil. Belirteç doğrulandıysa satırda `callerService`, istemci (`sub`), `jti`, kiracı ve isteğin `correlationId` değeri vardır; 403'te de, orada ayrıca neden vardır. 401 satırında `correlationId` vardır, doğrulanmamış belirteçten hiçbir değer yoktur.
- [ ] AC-70 (zorunlu, **DL-2**) — Çift tablosu `TRUSTED_ORGANIZATION_DIRECTORY_CONSUMER` kitlesini yalnız `Diten.HCM` için açar; öteki servisler ve iki adın harf, boşluk ve önek sapmaları reddedilir. O an ana dalda olan kitle ve çiftler (girdiyse DL-1'inki dahil) değişmez.
- [ ] AC-71 (zorunlu) — Kiracısı açık kiracılar listesinde olmayan geçerli belirteç beş uçta da 403 `SERVICE_NOT_ALLOWED` alır; gövde öteki 403'lerle aynıdır, veri dönmez, hiçbir şey yazılmaz. Kiracı listeden çıkarılıp Auth yeniden başlayınca, **önceden alınmış** ve süresi dolmamış belirteç de 403 alır; listede kalan kiracı çalışmaya devam eder. Günlükteki neden `tenant-not-open`'dır. Kapalı kiracıda bozuk gövde de 403 alır, 400 değil. Açılış satırı açık kiracıların sayısını ve kimliklerini taşır.
- [ ] AC-72 (zorunlu) — Liste boş, eksik ya da bozuksa (liste yerine tek değer; alt ayar kaynağında dizi, üst kaynakta tek değer; boş, GUID olmayan ya da boş GUID öğe) beş uç bütün kiracılara 403 verir; bozuk öğenin yanındaki geçerli kiracı da kapalıdır. Auth yine de açılır ve başka bir ucu yanıt verir. Bozuk liste açılışta bir hata satırı bırakır; satırda değerin kendisi yoktur.
- [ ] AC-73 (zorunlu) — Auth'un depodaki hiçbir `appsettings*.json` dosyasında `AccountPersonLink` ayarı yoktur; depoya girmeyen `*.local.json` dosyaları ölçülmez.

## 17. Test Expectations

### 17.1 Ölçüt, test ve sabotaj eşlemesi

Yer: `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/`. "Mongo" = testin kendi açtığı replica set (`OwnedMongoFactAttribute`,
`DisposableAuthMongoReplicaSet`); sahte depo bu ölçütü kanıtlamaz.

- Her ölçütün **bir** testi ve **bir** sabotajı vardır; numaralar aynıdır (AC-7 ↔ SB-7).
- "Sırayla" yazan sabotaj aynı kuralın sayılan parçalarını tek tek bozar; her parçada **aynı** test kırmızı olur.
- Sabotaj üretim kodunu bozar, test kırmızıya döner, kod geri alınır. İki istisna vardır: SB-56 ve SB-73 (kopya dosya).

| AC | Test (sınıf.metot) | Tür | Sabotaj |
|---|---|---|---|
| AC-1 | `UserPersonLinkRaceTests.Two_accounts_for_one_person_have_one_winner` | Mongo | SB-1: dizin tanımından tekillik kaldırılır (bekçi aynı tanımı okur) |
| AC-2 | `UserPersonLinkReplayTests.Same_key_returns_the_first_answer_and_writes_nothing` | Mongo | SB-2: yinelemede kayıt yerine bugünkü durum döner |
| AC-3 | `UserPersonLinkReplayTests.Same_key_with_other_content_is_refused` | Mongo | SB-3: karşılaştırmadan sırayla çıkarılır: hesap; kişi; `linkOperationKey`; tür ile `linkOperationKey` birlikte (tür tek başına ölçülmez: `link` kaydında ikinci anahtar hep boştur) |
| AC-4 | `UserPersonUnlinkTests.Unlink_clears_only_the_link_its_key_made` | Mongo | SB-4: anahtar koşulu karardan (Bölüm 8.2, 3. madde) **ve** güncelleme süzgecinden birlikte kaldırılır |
| AC-5 | `UserPersonUnlinkTests.Late_link_after_compensation_changes_nothing` | Mongo | SB-5: kapatma kaydı yazılmaz |
| AC-6 | `UserPersonLinkReplayTests.Pair_linked_by_another_key_is_not_owned_by_the_new_key` | Mongo | SB-6: 5. adım bağı kuran anahtarın üzerine yazar |
| AC-7 | `UserPersonLinkEligibilityTests.Closed_supplier_and_service_accounts_are_refused` | Mongo | SB-7: sırayla: ortak kuraldan kapatma işareti, işaretsiz kapalı, tedarikçi ve servis koşulu çıkarılır; 7. adımın süzgecinden ortak kural çıkarılır |
| AC-8 | `UserPersonLinkIsolationTests.Missing_deleted_foreign_and_platform_accounts_give_the_same_404` | Mongo | SB-8: sırayla platform ve silinmiş süzgeci kaldırılır (okuma ve güncelleme süzgecinden birlikte) |
| AC-9 | `UserPersonLinkIndexTests.Accounts_without_a_person_never_collide` | Mongo | SB-9: süzgeç `$type` yerine `$exists: true` |
| AC-10 | `UserPersonLinkIndexTests.Missing_or_different_index_stops_the_link` | Mongo | SB-10: dizin bekçisi çağrısı kaldırılır |
| AC-11 | `DeleteUserPersonLinkTests.Delete_clears_the_link_and_frees_the_person_deactivation_keeps_it` | Mongo | SB-11: `SoftDeleteAsync` bağ alanlarını yazmaz (belgede alan dolu kalır) |
| AC-12 | `DeleteUserPersonLinkTests.Unwritable_release_row_answers_incomplete` | birim + Mongo | SB-12: satır hatası yutulur |
| AC-13 | `UserPersonLinkSearchTests.Search_never_lists_closed_linked_or_non_tenant_accounts` | Mongo | SB-13: altı süzgeç sırayla kaldırılır |
| AC-14 | `UserPersonLinkSearchTextTests.Text_needs_three_adjacent_letters` | birim + HTTP | SB-14: sırayla: sınır 2 yapılır; yan yana yerine toplam harf sayılır; harf yerine her karakter sayılır |
| AC-15 | `UserPersonLinkSearchTests.Turkish_i_letters_match` | Mongo | SB-15: harf denkliği kaldırılır |
| AC-16 | `UserPersonLinkIsolationTests.Foreign_tenant_is_invisible_on_every_endpoint` | Mongo | SB-16: kiracı süzgeci sırayla kaldırılır: beş uç; işlem kaydı okuması |
| AC-17 | `UserPersonLinkBatchReadTests.Batch_limits_and_absent_ids` | HTTP + Mongo | SB-17: sınır tekrarlar elendikten sonra sayılır |
| AC-18 | `UserPersonLinkUnavailableTests.Store_failure_is_503_never_an_empty_list` | HTTP | SB-18: yakalama bloğu boş liste döndürür |
| AC-19 | `UserPersonLinkIndexTests.Users_by_persons_uses_the_partial_index` | Mongo | SB-19: sorgudan `$type` koşulu kaldırılır |
| AC-20 | `UserPersonLinkServiceTokenTests.Invalid_token_is_401` | HTTP | SB-20: sayılan denetimler sırayla kaldırılır; bir denetim iki yerde yapılıyorsa (kütüphane ayarı ve kendi denetimimiz) ikisi birlikte bozulur; ayrıca ayar yokken 503 yerine 401 verilir |
| AC-21 | `UserPersonLinkServiceTokenTests.Search_and_read_endpoints_need_the_service_token` | HTTP | SB-21: üç uç sırayla belirteç denetiminin dışında bırakılır |
| AC-22 | `ServiceIdentityTokenAudiencePolicyTests.Pair_table_allows_exactly_the_expected_pairs` (var olan test; liste büyür) | birim | SB-22: yeni kitle `Diten.MDM`'e de açılır |
| AC-23 | `UserPersonLinkNoAuthorityTests.Link_changes_no_role_or_permission` | Mongo | SB-23: bağlamada rol yazılır |
| AC-24 | `UserPersonLinkAuditTests.Outcome_row_and_link_are_written_together_or_not_at_all` | Mongo | SB-24: sonuç satırı işlem dışında yazılır |
| AC-25 | `UserPersonLinkAuditTests.Rows_carry_only_the_listed_fields` | Mongo | SB-25: sırayla: ayrıntıya görünen ad eklenir; `correlationId` alanı çıkarılır |
| AC-26 | `InternalUsersControllerTests.Contacts_shape_is_unchanged` | HTTP | SB-26: yanıta kişi alanı eklenir |
| AC-27 | `UserPersonLinkCommitTests.Contention_stops_after_three_rounds` | Mongo (gerçek depo) | SB-27: tur sınırı kaldırılır (4. tur 200 verir) |
| AC-28 | `UserPersonLinkRaceTests.Existing_pair_is_never_confirmed_after_its_link_is_cleared` | Mongo | SB-28: 5. adımın koruması sırayla bozulur: belgeye yazmaz, yalnız okur; süzgeçten "`PersonId` aynı" çıkarılır |
| AC-29 | `UserPersonUnlinkTests.Platform_account_answers_404_and_its_matching_link_is_cleared` | Mongo | SB-29: bu dal sırayla bozulur: boşaltma kaldırılır; anahtar koşulu karardan ve süzgeçten birlikte kaldırılır; yanıt 200 olur |
| AC-30 | `UserPersonLinkRequestShapeTests.Identity_comes_before_the_body` | HTTP | SB-30: sırayla: kimlik, model denetiminden sonra denetlenir; ayar denetimi belirteç var mı denetiminden önce yapılır |
| AC-31 | `UserPersonLinkRaceTests.Unlink_never_records_unchanged_while_its_link_stands` | Mongo | SB-31: kararın tek anlık görüntüden verilmesi sırayla bozulur: karar 4. adımın okumasından verilir; `linkOperationKey` kaydı oturum dışında okunur; kapatma kaydı çakışınca 3. adıma dönülmez |
| AC-32 | `UserPersonLinkRaceTests.Two_persons_for_one_account_have_one_winner` | Mongo | SB-32: güncelleme süzgecinden "`PersonId` boş" kaldırılır |
| AC-33 | `UserPersonLinkEligibilityTests.Accounts_without_a_kind_are_found_and_linked` | Mongo | SB-33: ortak tür kuralı `Unknown` ve insan eşitliğiyle yazılır |
| AC-34 | `DeleteUserPersonLinkTests.Release_row_is_its_own_entry_and_never_hides_a_failed_session_close` | Mongo | SB-34: sırayla: bağ satırı silmenin deneme kimliğiyle yazılır; satıra `callerService` ve `requestedBy` eklenir |
| AC-35 | `DeleteUserPersonLinkTests.Attempt_row_carries_the_linked_person` | Mongo | SB-35: deneme satırından `personId` çıkarılır |
| AC-36 | `DeleteUserPersonLinkTests.Release_row_carries_the_person_the_delete_cleared` | Mongo | SB-36: sonuç satırına önceden okunan kişi yazılır |
| AC-37 | `UserPersonLinkSearchTests.Regex_characters_are_plain_text` | HTTP + Mongo | SB-37: sırayla: kaçış kaldırılır; denetim karakteri denetimi kaldırılır |
| AC-38 | `UserPersonLinkSearchTests.First_rows_by_name_and_has_more` | HTTP + Mongo | SB-38: sırayla: `take + 1` yerine `take` okunur; sıralama kaldırılır |
| AC-39 | `UserPersonLinkSearchTests.Email_is_never_searched` | Mongo | SB-39: süzgece e-posta eklenir |
| AC-40 | `UserPersonLinkSearchTextTests.Chinese_only_text_needs_two_characters` | birim + HTTP | SB-40: sırayla: istisna kaldırılır; kod noktası yerine UTF-16 birimi sayılır; U+20000 üstü aralıklar çıkarılır |
| AC-41 | `UserPersonLinkSearchTextTests.Mixed_text_follows_the_three_letter_rule` | birim + HTTP | SB-41: sırayla: "her karakter Çince" yerine "en az biri Çince" yazılır; aralığa kana ve Hangul eklenir |
| AC-42 | `UserPersonLinkSearchTests.Chinese_full_name_matches_across_the_two_fields` | Mongo | SB-42: sırayla: bitişik karşılaştırma kaldırılır; yalnız Çince metin boşluktan sözcüklere bölünüp ayrı ayrı aranır |
| AC-43 | `UserPersonLinkSearchTests.A_row_has_exactly_three_fields` | HTTP | SB-43: satıra son giriş alanı eklenir |
| AC-44 | `UserPersonLinkEligibilityTests.Invited_account_is_found_and_linked` | Mongo | SB-44: kapalı kuralı `IsActive = false` diye yazılır |
| AC-45 | `UserPersonLinkBatchReadTests.Is_active_is_false_only_for_closed_accounts` | Mongo | SB-45: sırayla: değer sabit `true` olur; değer ham `IsActive` alanından okunur |
| AC-46 | `UserPersonLinkServiceTokenTests.Valid_token_of_the_wrong_caller_is_403` | HTTP | SB-46: sırayla kaldırılır: kitle, servis adı ve istemci denetimi; beş ucun her birinde kiracı karşılaştırması |
| AC-47 | `UserPersonLinkServiceTokenTests.Internal_key_opens_no_endpoint` | HTTP | SB-47: ortak iç anahtar sırayla arama, iki okuma ve iki yazma ucunda da kabul edilir |
| AC-48 | `UserPersonLinkNoAuthorityTests.Token_never_carries_the_person` | Mongo | SB-48: belirteç üretimine kişi alanı eklenir |
| AC-49 | `UserPersonLinkRequestShapeTests.Unreadable_body_keeps_one_error_shape` | HTTP | SB-49: denetleyiciye `[ApiController]` eklenir |
| AC-50 | `UserPersonLinkAuditTests.Unwritable_attempt_or_refusal_row_stops_the_request` | Mongo | SB-50: sırayla: deneme hatası yutulur; ret hatası yutulur |
| AC-51 | `UserPersonLinkAuditTests.Refusals_read_as_refused` | Mongo | SB-51: ret satırı `outcome` aşamasıyla yazılır |
| AC-52 | `UserPersonLinkAuditTests.Two_refusals_then_success_reads_as_succeeded` | Mongo | SB-52: sırayla: ret satırının kimliği ret kodu olmadan türetilir; geçmişte ret, sonuçtan önce gelir |
| AC-53 | `UserPersonLinkAuditTests.Confirming_an_existing_pair_is_recorded` | Mongo | SB-53: 5. adım sonuç satırını yazmaz |
| AC-54 | `UserPersonLinkAuditTests.Unchanged_answers_never_read_as_a_change` | Mongo | SB-54: sırayla: alan 5. adımın satırından, geri almanın satırından çıkarılır; `false` geri almada `personId` (dolu → boş) yazılır |
| AC-55 | `UserPersonLinkLogTests.Searched_name_never_reaches_the_log` | HTTP + günlük yakalayıcı | SB-55: sırayla: günlüğe aranan metin eklenir; veri tabanı hatasının metni yazılır |
| AC-56 | `UserPersonLinkGatewayAbsenceTests.No_gateway_route` | dosya | SB-56: yapılandırmanın rota eklenmiş bir **kopyası** teste verilir (Gateway dosyası değişmez) |
| AC-57 | `UserPersonLinkCommitTests.Unknown_commit_is_read_back` | Mongo (gerçek depo) | SB-57: bilinmeyen sonuç "yazıldı" sayılır: sırayla işleyicinin üç yolunda ve depoda |
| AC-58 | `UserPersonLinkCommitTests.Reads_outside_the_transaction_are_majority` | Mongo (gerçek depo) | SB-58: ayar 3., 4. ve 8. adımın ve açık deneme okumasından sırayla kaldırılır |
| AC-59 | `UserPersonLinkServiceTokenTests.Link_audience_opens_no_other_endpoint` | HTTP | SB-59: `contacts` ucu bu belirteci de kabul eder |
| AC-60 | `UserPersonLinkAuditTests.Requester_is_marked_as_hcm_user_or_system` | Mongo | SB-60: işaret sabit `user` yazılır |
| AC-61 | `UserPersonLinkRequestShapeTests.Requester_is_never_guessed` | HTTP | SB-61: eksik `requestedBy`, `system` sayılır |
| AC-62 | `UserPersonLinkInterruptedTests.Repeated_request_resolves_the_same_attempt` | Mongo | SB-62: deneme kimliği rastgele üretilir |
| AC-63 | `UserPersonLinkInterruptedTests.Final_answers_close_an_open_attempt` | Mongo | SB-63: sırayla: denemeyi kapatan çağrı üç yoldan kaldırılır; sonuç satırının kimliği rastgele üretilir; ret satırının kimliği rastgele üretilir |
| AC-64 | `UserPersonLinkSearchTests.Short_name_is_found_by_its_full_name` | Mongo | SB-64: sırayla: `soyad ad` sırası çıkarılır; fazla boşluk kuralı kaldırılır; büyük/küçük harf seçeneği kaldırılır; Türkçe `i` denkliği kaldırılır |
| AC-65 | `UserPersonLinkSearchTests.Short_text_never_lists_other_names` | HTTP + Mongo | SB-65: sırayla: satır başı sınırı kaldırılır; satır sonu sınırı kaldırılır; kısa metin genel aramaya gönderilir; "en az bir harf" koşulu kaldırılır |
| AC-66 | `UserPersonLinkSearchTests.Full_name_path_uses_the_same_base_filter` | Mongo | SB-66: tam ad yolu ortak taban süzgeci olmadan kurulur |
| AC-67 | `UserPersonLinkSearchTests.Repeated_searches_return_their_own_result` | Mongo + komut yakalayıcı | SB-67: sırayla: süzgeç ilk çağrıdan sonra bellekte saklanıp yeniden kullanılır; ad koşulu `$or` ile kurulur |
| AC-68 | `UserPersonUnlinkTests.A_settled_link_is_corrected_with_its_stored_key` | Mongo | SB-68: sırayla: geri alma yalnız son 24 saatte kurulmuş bağı çözer; boşaltma `PersonId` alanını bırakır, yalnız anahtarı siler |
| AC-69 | `UserPersonLinkLogTests.Every_call_names_its_caller` | HTTP + günlük yakalayıcı | SB-69: sırayla: satırdan `callerService`, `sub`, `jti`, `correlationId`, 403 nedeni çıkarılır; 403 satırı yazılmaz; 401 satırı yazılmaz; 401 satırına doğrulanmamış `sub` yazılır |
| AC-70 | `ServiceIdentityTokenAudiencePolicyTests.Hcm_directory_audience_is_open_only_to_hcm` (var olan sınıf, yeni test; DL-2) | birim | SB-70: sırayla: kitle `Diten.MDM`'e de açılır; çift satırı kaldırılır; kitle, kabul edilen kitleler listesinden çıkarılır |
| AC-71 | `UserPersonLinkTenantGateTests.A_tenant_that_is_not_open_is_refused_even_with_a_live_token` | HTTP + günlük yakalayıcı | SB-71: sırayla: liste denetimi beş ucun her birinde kaldırılır; listeye belirtecin değil gövdenin kiracısıyla bakılır; liste denetimi gövde denetiminden sonra yapılır; açılış satırından kiracı sayısı çıkarılır; açılış satırından kiracı kimlikleri çıkarılır |
| AC-72 | `UserPersonLinkTenantGateTests.An_empty_missing_or_broken_list_closes_every_tenant` | HTTP + günlük yakalayıcı | SB-72: sırayla: boş liste "herkese açık" sayılır; eksik liste "herkese açık" sayılır; bozuk öğe atlanıp geçerliler kabul edilir; bozuk liste açılışı durdurur; hata satırına değer yazılır; liste `Get<string[]>()` ile okunur, yanındaki tek değere bakılmaz |
| AC-73 | `UserPersonLinkTenantGateSettingsTests.No_tracked_settings_file_carries_the_list` | dosya | SB-73: ayar eklenmiş bir `appsettings.json` **kopyası** teste verilir (depodaki dosya değişmez) |

AC-7, AC-27, AC-28, AC-31, AC-32, AC-57, AC-62 ve AC-63 durma noktalarını ve kaybolan yanıtı test istemcisinin komut olaylarında üretir; üretim koduna kanca eklenmez. Emsal: `MongoCommandProbe` ve
`ProductIdentityEntitlementReconciliationMongoTests` (gerçek kayıttan sonra kaybolan yanıt, kayıttan önce kesilen oturum).

- **Yazılmamış kayıt:** istisna, `commitTransaction` komutu gönderilmeden (`Before`) atılır; böylece sonuç bilinmez, kayıt da yoktur.
- **SB-27:** çakışma tam 3 kez üretilir. Doğru kod üçüncü turda 503 verir; sınır kalkınca 4. tur çakışmaz, 200 döner ve test kırmızı olur.
- **Okuma düzeyi:** `NewClient` majority ile kurulduğu için eksiği göstermez. AC-58 bu ayarı taşımayan ayrı bir istemciyle, giden `find` komutlarının `readConcern` alanını ölçer.
- **AC-31'in durma noktaları:** bağlama; 4. adım ile işlem arasında, işlemdeki iki okuma arasında, okumalar ile kapatma kaydı arasında kaydedilir. Ayrıca açık kalan bağlama işlemi ve 3. adımını geçmiş bağlamadan önce kaydedilen geri alma koşulur.
- **AC-32'nin durma noktası:** ikinci istek 4. adımı geçer (hesap henüz bağsızdır) ve işleminden önce bekletilir; birincisi kaydedilir, sonra ikincisi sürer. Bekletme olmazsa ikinci istek 6. adımda reddedilir ve SB-32 yeşil kalır. AC-7'nin kapatma yarışı aynı noktada durur.
- **AC-63'ün durma noktası:** iki yineleme de denemeyi açık okur, sonra ikisi birlikte sürer.
- **AC-57'nin üç hâli:** yazılmış ama yanıtı kaybolmuş kayıt, yazılmamış kayıt, okunamayan kayıt.
- **AC-67:** plan önbelleği hatası sunucu sürümüne bağlıdır; bu yüzden sabotajı hataya değil, süzgecin biçimine ve saklanan süzgece dayanır. Tek koşu hatayı göstermez, en az 12 tur zorunludur.
- **AC-44, AC-45:** davetli hesap testte elle kurulmaz; var olan davet komutuyla açılır. Böylece `IsActive = false` varsayım değil, ölçüm olur.
- **AC-68:** bağ var olan komutla kurulur; işlem kaydının ve hesabın zaman alanları testte iki yıl geriye alınır. Beklemeye ve saat değiştirmeye gerek yoktur.
- **AC-20, AC-30 (ayar yok):** iki test aynı ayarsız sunucuda koşar; biri belirteçli, biri belirteçsiz istek gönderir. Böylece 503 ile 401 birbirinin yerine geçemez.
- **Liste ve öteki testler:** beş ucu kullanan her HTTP testinin sunucusu, testin bütün kiracılarını açık listeye yazar. AC-16 ve AC-46'da iki kiracı da listededir; yoksa 403'ü liste verir ve kiracı karşılaştırmasının sabotajı yeşil kalır.
- **AC-71:** belirteç, kiracının açık olduğu ilk sunucudan alınır; aynı imza ayarıyla, kiracının listede olmadığı ikinci bir sunucuya gönderilir (yeniden başlatmanın karşılığı). Ayrıca gövdesinde açık kiracı, belirtecinde kapalı kiracı olan istek gönderilir ve günlükteki neden ölçülür; "gövdenin kiracısıyla bakılır" sabotajını bu yakalar.
- **AC-72:** iki ayar kaynağı gerçek `ConfigurationBuilder` ile üst üste konur; altta geçerli dizi, üstte tek değer vardır.
- **AC-70:** aynı sınıfın sabit listeleri (`KnownServices`, `Audiences`, `AllowedPairs`) DL-2'de birer satır büyür; kitle sabitinin sırası `Audiences` sırasıyla aynı olmalıdır (`Derived_audience_list_is_the_whole_accepted_list` bunu ölçer).
- **Koleksiyon sınırı:** `DisposableAuthMongoReplicaSet.ResetAsync` yalnız dokuz koleksiyon tanır; yeni koleksiyonu kullanan testler aynı sunucuda kendi veri tabanını açar ve siler. Emsal: `SoftDeleteDeletedAtMongoTests.cs:88`.

### 17.2 Koşulacak kapılar

Auth test projelerinin tamamı (`DITEN_REQUIRE_OWNED_MONGO=1`), `AuditTrailStandardTests`, `JwtClockSkewGuardTests`, `ConcreteUserRepositoryConsumersTests`,
`AccountKindCreationPathsGuardTests`, `UserAuditEventLabelGuardTests`, `ProductIdentityEntitlementReconciliationCommandContractTests`, `CompositionRootGuardTests` (yeni denetleyicinin ve deponun
kurucu bağımlılıkları gerçek kapsayıcıdan çözülür; kaydı unutulan tür burada düşer).

### 17.3 Bilerek değişecek testler: sahip düzeltmesi

Kapalı liste testi "sahip düzeltmesi olmadan yeniden üretme" der (`…CommandContractTests.cs:137`). Bu tablo o düzeltmedir; paketi onaylayan bunu da onaylar. Liste **elle, satır satır**
düzeltilir, yeniden üretilmez; test yorumuna onay kaydının yolu yazılır. Depo ve metot adları [öneri]dir.

| Yer (`5f2784028`) | Bugün | Beklenen |
|---|---|---|
| `UserRepository.cs` `Collection.FindOneAndUpdateAsync` (satır 538) | 1 | 2: silme, boşalan kişiyi döndürür |
| `UserRepository.cs` `Collection.UpdateOneAsync` (satır 539) | 6 | 5: silme bu çağrıdan çıkar |
| `SessionAccessAuditWriter.cs` `_rows.InsertOneAsync` (satır 742) | 1 | 2: işlem içi sonuç satırı |
| `LinkUserPersonHandler.cs` `_links.TryLinkAsync`, `_links.TryConfirmAsync` | yok | birer satır (7. ve 5. adım) |
| `UnlinkUserPersonHandler.cs` `_links.TryUnlinkAsync` | yok | 1 |
| `UserPersonLinkRepository.cs` `_users.UpdateOneAsync` | yok | 3: bağla, 5. adım, geri al |
| `UserPersonLinkRepository.cs` `_operations.InsertOneAsync` | yok | 1: ortak yardımcı |
| `UserPersonLinkRepository.cs` `SessionAccessAuditWriter` alıcısında `InsertOutcomeAsync` | yok | 1: **sayılan satır**; işlem içi sonuç satırı, tek ortak yardımcıdan |
| tarayıcının alıcı deseni (satır 263) | somut denetim yazıcılarından yalnız `SupplierAccessAuditWriter` | `SessionAccessAuditWriter` de tanınır; yoksa üstteki çağrı `UNCLASSIFIED` olur |
| sayım dışı türler (`NonAuthorityBindings`) | — | **değişmez**; ekleme yapılmaz |
| `AddPersistence` özeti (satır 772) | `E2D11E65…E28A` | yeni özet koddan ölçülür; fark yalnız `IUserPersonLinkRepository` kaydı ve `SessionAccessAuditWriter`'ın kendi türüyle kaydıdır |
| `Testing/SessionRevocationForTests.cs:118` `RecordingSessionAccessAudit` | iki yazma üyesi | `WriteRefusalOnceAsync` eklenir |

- **Denetim yazıcısı sayılır** (CT kararı, 2026-12-29). Emsal aynı testtedir: `SessionAccessAuditWriter.cs` satırı `SessionAccessAuditRow` türüyle sayılır (satır 726 ve 742). Böylece depodaki ikinci bir çağrı listeyi kırar ve kendi gerekçesini ister.
- Eklenen her satırın gerekçesi test yorumunda yanında durur. Denetim satırlarınınki: yalnız denetim izine satır ekler; kullanıcı, rol, yetki ve oturum yazmaz. Bağ satırlarınınki: yalnız iki bağ alanını ve işlem kaydını yazar; rol, yetki ve oturum yazmaz.
- Sınıflanmamış (`UNCLASSIFIED`) yazma kalmaz.
- **İzin listeleri değişmez.** `Authorization/permission-scope-baseline.csv` ve `AccessGovernanceManifestSeedParityTests.ApiOnlyKeys` yalnız tohumlanan **izin anahtarlarını** sayar; bu paket anahtar eklemez (Bölüm 14), beş iç uç bu listelere girmez. `EndpointAuthorizationClassificationTests` denetleyicileri elle sayar; iç uç eklenince düşmez, değişmez.
- **Taban kayar:** öndeki işler aynı listeyi ve `AddPersistence` özetini değiştirebilir. İşçi önce tabandaki sayıları yeniden ölçer; bu tablodaki **fark** aynı kalır.
- Açık deneme okuması ve deneme / ret yazması (`Write…`) listeye satır eklemez: tarayıcı bu adları yazma saymaz (`…CommandContractTests.cs:294`).
- Depo metotları `Try` ile başlar: tarayıcı `Link…` adını yazma saymaz, yazma listeden kaçardı.
- İşlem içi sonuç satırı arayüze girmez (Mongo oturumu ister); somut sınıfın `internal` metodudur. Emsal: `SupplierAccessAuditWriter.InsertOutcomeAsync`.
- Kodda sayı farklı çıkarsa ya da bu tabloda olmayan bir satır değişirse işçi **durur ve sorar**; listeyi kendisi genişletmez.

## 18. Ready-for-dev Checklist

- [x] Kimlik ön kontrolü geçti (çıkış 0); keşif yapıldı
- [x] Kapsam, sınır, hata kodları, dizin tanımı ve denetim yolu yazıldı
- [x] Her ölçütün test adı ve sabotajı var
- [x] OD-1 … OD-6 yanıtlandı (2026-12-29); ölçüt ve sabotajlar r6'da düzeltildi
- [x] OD-7 ve OD-8 karara bağlandı (2026-12-30); r16'da işlendi
- [x] KS-3 (Auth sahibi) kapandı (2026-12-29): MOD-0018-FU36 önce; MOD-0017-FU02 DL-0 beklenmez
- [x] KS-1 ve KS-5 (Auth sahibi) kapandı (2026-12-29); yanıtlar kuraldır, paket onayı değildir. Kayıt: Bölüm 1'deki karar kaydı
- [x] KS-2 kapandı (2026-12-30): arama kuralı bu paketinkidir, Çalışan ekranı uyar; Çalışan ekibi arama kuralını, `requestedBy` alanını ve davetli hesabın `isActive: true` dönmesini kabul etti. MOD-0251'e düşen işler Bölüm 7.3'tedir ve onayı bekletmez
- [x] KS-6 (erişimi kapatma yolu) CT kararıyla kural oldu (2026-12-30; Bölüm 8.5.1). Yeniliktir: paketi onaylayan bunu da onaylar (Bölüm 20.0)
- [ ] DL-2'nin başlama kapısı (Bölüm 7.6): **hazır değil**, Platform'da dizin kitlesini kabul eden uç yok
- [x] KS-4 (AUD-001 §3 farkları) CT kararıyla kapandı (2026-12-29)
- [x] Kayıt defterinde FU03 satırı var
- [ ] **Bu sürümün** bağımsız incelemesi UYGUN. Önceki turlar bu sürüm için geçerli değildir, kayıt olarak durur: tur 9 (r13) UYGUN: `docs/records/reviews/MOD-0360-FU03/2026-12-29-da251696.md`; tur 1 KOŞULLU: `docs/records/reviews/MOD-0360-FU03/2026-12-26-c5dd2cbf.md`, bulgular r3'te işlendi; tur 2 KOŞULLU: `docs/records/reviews/MOD-0360-FU03/2026-12-26-84c72ada.md`, F-10 ve F-11 r4'te işlendi; tur 3 KOŞULLU: `docs/records/reviews/MOD-0360-FU03/2026-12-26-9a2840db.md`, F-12 ve F-13 r5'te işlendi; tur 4 KOŞULLU: `docs/records/reviews/MOD-0360-FU03/2026-12-29-08e0140a.md`, F-14…F-26 r7'de işlendi; tur 5 (dar) KOŞULLU: `docs/records/reviews/MOD-0360-FU03/2026-12-29-db7979c9.md`, F-27…F-29 r8'de işlendi; tur 6 (r9) KOŞULLU: `docs/records/reviews/MOD-0360-FU03/2026-12-29-723d5ca0.md`, F-30…F-32 r10'da işlendi; tur 7 (r10 ve r11) KOŞULLU: `docs/records/reviews/MOD-0360-FU03/2026-12-29-64c2b796.md`, F-33…F-37 r12'de işlendi; tur 8 (r12, dar) KOŞULLU: `docs/records/reviews/MOD-0360-FU03/2026-12-29-53273d64.md`, F-38 ve F-39 r13'te işlendi; tur 10 (r14, künye) UYGUN: `docs/records/reviews/MOD-0360-FU03/2026-12-29-030c33f7.md`; tur 11 (r15, kısa fark) UYGUN: `docs/records/reviews/MOD-0360-FU03/2026-12-30-be9cbeaf.md`; r16 (`3536543b…`) KOŞULLU, engel yok: F-41 … F-45 r17'de işlendi; r17 incelenmedi, yerine r18 geçti; r18 (`e5344193…`) KOŞULLU, engel yok: F-46 … F-49 r19'da işlendi. O turların bulguları kapandı
- [x] Künye `ready-for-dev` (r14'ten beri; onay ya da kod izni değildir)
- [ ] **Bu sürüm** için onay satırı. Satır **yalnız DL-1'i** açar ve bunu yazar. DL-2 bu onayın dışındadır: hazır olunca (Bölüm 7.6) ayrı onay ister

**Kod başlama kapısı** (DL-1; DL-2'ninki Bölüm 7.6'dadır): yukarıdakilere ek olarak:

- ana dalda MOD-0018-FU36 kodu — **sağlandı** (PR 642, `b773832ca`);
- Bölüm 5'teki Auth dosyalarını yazmakta olan başka iş yok; çift tablosu ve testi hariç, onlar 5. adımdan önce denetlenir (Bölüm 7.5, 19.2). Yalnız birleşmeyi bekleyen dal sayılmaz (CT yorumu, Bölüm 7.4);
- Ö-3 ile ortak dosya ölçümü yenilendi (Bölüm 7.5).

**Birleştirme:** MOD-0017-FU02 DL-0 ana dalda ama yayınlanmamışsa yayını beklenir (AY-15, Bölüm 7.4). DL-2 ya da Ö-3'ün başka bir çifti o anda hazırsa önce o girer (Bölüm 7.5).

**Canlı koşulu** (OD-8; kodu ve birleştirmeyi bekletmez). Gerçek kullanıcıyla ilk bağ kurulmadan **önce** hepsi sağlanır:

- [ ] MOD-0251'in düzeltme komutu ve ekranı canlıdadır; bağlama ile **aynı sürümde** çıkmıştır, yetki ister ve iki tarafta da iz bırakır (Bölüm 7.3, 5. satır).
- [ ] Bağı kuran anahtar **ilk bağdan itibaren** HCM'de saklanıyordur; denemede kurulan bağın üç değeri HCM kaydından okunmuştur (Bölüm 7.3, 6. satır).
- [ ] O ekrandan, gerçek kullanıcısı olmayan kiracıda kurulan yanlış bağ saklanan anahtarla çözülmüş ve doğru bağ kurulmuştur; Auth erişim geçmişinde ikisi de okunur.
- [ ] Kapatma denenmiştir: gerçek kullanıcısı olmayan kiracı açık listeden çıkarılıp Auth yeniden başlatılınca araması 403 almış, geri konunca 200 almıştır (Bölüm 19.5).
- [ ] Eklenecek gerçek kiracı için `svc-hcm-account-link` izin kaydına Bölüm 19.5'teki salt okur sorguyla bakılmış, sonucu yayın kaydına yazılmıştır; kayıt varsa karar Auth sahibinden alınmıştır.

**Sıra:** gerçek kullanıcısı olan kiracı, yukarıdakilerin **hepsi** sağlanmadan iki listeye de yazılmaz. Sağlanınca önce izin listesine, **en son** açık kiracılar listesine yazılır (Bölüm 19.4, 5. adım). O kiracı ancak ikinci listeyle açılır; ona kadar arama ve bağlama 403 alır. Bütün denemeler gerçek kullanıcısı olmayan kiracıda yapılır.

## 19. Implementation Notes

### 19.1 Süre: DL-1 yaklaşık 5–9 saat ajan çalışması

Tahmindir. Süreyi kod yazımı değil, sabotaj ve test koşuları belirler.

| Kısım | Süre | Dayanak |
|---|---|---|
| kod ve testlerin yazımı, ara derlemeler | 1–1,5 saat | MOD-0251 DL-1'in yazımı yaklaşık 56 dk (işçi beyanı); burada yarış testleri ve durma noktaları vardır |
| sabotajlar: 72 sabotaj, parçalarıyla 171 bozma | 3–6 saat | bozma başına 1–2 dk: düzenle, derle, dar test, geri al (varsayım) |
| bütün Auth testleri ve kanıt | 1–1,5 saat | MOD-0033-FU04 DL-1: kanıt koşusu 13 sabotajla 56 dk |

Bu süre yalnız DL-1'indir; çift ve belirteç alıcısı dahildir. **DL-2** ayrıca 1–1,5 saattir: 1 sabotaj (3 bozma) ve iki dosya; süreyi bütün Auth testlerinin koşusu belirler. İnceleme, onay, birleştirme ve öndeki işlerin beklenmesi dahil **değildir**. İlk on bozmadan sonra gerçek hız ölçülüp bildirilir.

### 19.2 Yazma sırası

1. Alanlar, işlem kaydı, dizinler, dizin bekçisi.
2. Ortak kurallar (kapalı hesap, tür, arama metni); depo: bağla, 5. adımın teyidi, geri al (karar işlem içinde), yineleme, tur sınırı, yarış.
3. Denetim izi genişletmesi, yarıda kalan deneme, silme yolu.
4. Üç okuma.
5. Çift, belirteç alıcısı, açık kiracılar listesi, denetleyici. Çift tablosundan önce Bölüm 7.5 ölçümü yinelenir. DL-2 bu sıranın dışındadır; kendi dalında yazılır.
6. Kapalı liste ve özet düzeltmesi (Bölüm 17.3), sabotaj turu, bütün Auth testleri, defter notu.

### 19.3 Hacim

- `users-by-persons`: tekil dizin, en çok 500 anahtar.
- `persons-by-users`: `_id` ile, en çok 500 anahtar.
- Arama: bugünkü `TenantId_1` dizini kiracıyı daraltır (davetli hesap da arandığı için `IsActive` tek değer değildir), ad süzgeci kalan kayıtları tarar (iki yolda da). Yeni dizin eklenmez; baştan bağlı olmayan metin araması dizinden yararlanmaz.
- Kişi sayısı dizini büyütmez; dizin yalnız **bağlı hesapları** taşır.
- Yayından önce en büyük kiracıda arama süresi iki yolda da (genel ve tam ad) ölçülür; 1 saniyeyi aşarsa Bölüm 20'deki takip açılır.

### 19.4 Canlıya alma ve geri dönüş

1. Önce kod yayımlanır. İki dizin açılışta kurulur; varlıkları yayından sonra **elle doğrulanır**.
2. Mongo'nun replica set olduğu doğrulanır (işlem gerektirir; tedarikçi bağı da aynı şarta dayanır).
3. `ServiceIdentityTokenIssuer` ayarının dolu olduğu doğrulanır; boşsa beş uç da 503 verir.
4. **Deneme kiracısı.** `svc-hcm-account-link` istemcisi ve sırrı ortam ayarına yazılır; gerçek kullanıcısı olmayan kiracı izin listesine, sonra açık kiracılar listesine eklenir. Bildirge, çifti taşıyan Auth sürümü yayımlandıktan sonra yazılır; eski sürüm tanımadığı çifti görünce açılmaz. İstemci için yöntem: `docs/guides/operations/service-trust-chain-runbook.md`; açık liste için Bölüm 8.5.1.
5. **Gerçek kiracı.** Bölüm 18'deki canlı koşulunun hepsi sağlanınca, yani düzeltme yolu canlıdayken, her kiracı için şu sırayla:
   1. izin kaydına salt okur sorguyla bakılır (Bölüm 19.5);
   2. kiracı izin listesine yazılır, Auth yeniden başlatılır; günlükte "granted service client" satırı görülür. Arama hâlâ 403 alır;
   3. kiracı açık kiracılar listesine yazılır, Auth yeniden başlatılır; açılış satırında kiracı görülür, arama 200 döner.

Geri dönüş: önce `svc-hcm-account-link` bildirgesi ortam ayarından çıkarılır; çıkarılmazsa eski Auth sürümü, tanımadığı kitle yüzünden **açılmaz** (`ServiceClientRegistryValidator.Validate`). Açık kiracılar listesi kalabilir; eski sürüm onu okumaz. Eski sürüm bilinmeyen alanları yok sayar, kullanıcı yazmaları yalnız değişen alanı yazar; `PersonId` durur ve zarar vermez. Eski sürüm çalışırken silinen
hesapta alan dolu kalır, ama dizin silinmiş kaydı saymadığı için kişi boştadır. Veri silinmez.

### 19.5 Erişimi açma ve kapatma

**Kural:** Kapatma yalnız açık kiracılar listesiyle yapılır; izin listesinden silmek kapatmaz (`service-trust-chain-runbook.md`). Açma iki liste ister, sırası Bölüm 19.4'tedir.

**Kapatma:**

1. **Bir kiracı:** `AccountPersonLink:AllowedTenants` listesinden çıkarılır.
   **Hepsi:** ayarın kendisine, sıra numarası olmadan, en üst ayar kaynağında tek bir değer yazılır (örnek: `AccountPersonLink__AllowedTenants = kapali`). Liste başka kaynakta dursa da bozuk sayılır ve herkes kapanır.
2. Auth yeniden başlatılır; birden çok örnek varsa hepsi.
3. Doğrulanır: açılış satırında kiracı yoktur (hepsi kapatıldıysa hata satırı vardır); HCM'den yapılan arama 403 alır ve Auth günlüğünde neden `tenant-not-open`'dır. Doğrulanmadan kapatma bitmiş sayılmaz.
   **Tutmazsa** liste başka bir ayar kaynağında da yazılıdır: orada da kaldırılır, 2. adımdan yinelenir. Beklemeden kapatmak için "hepsi" yolu kullanılır.

- Belirtecin ömrü beklenmez: verilmiş belirteç de alıcıda reddedilir (Bölüm 8.5.1, AC-71).
- **Acil kapatma düzeltmeyi beklemez.** Kapalı kiracıda `link` ve `unlink` 403 alır. HCM bekleyen işi aynı işlem anahtarıyla saklar, bitmiş saymaz ve kiracı açılınca yineler. Acil olmayan kapatmada bitmemiş düzeltme önce bitirilir.
- Kapatılmış kiracı, açık listeye yeniden yazılınca açılır. Yeniden açmak Bölüm 18'in canlı koşuluna bağlıdır.

**Gerçek kiracı eklenmeden önceki denetim.** Auth veri tabanında **salt okur** sorguyla yapılır:

1. `serviceClientTenantGrants` içinde bu kiracı, bu istemci ve `TRUSTED_ACCOUNT_PERSON_LINK_CONSUMER` için kayıt aranır; durumu ne olursa olsun her kayıt sayılır.
2. Kayıt **yoksa** Bölüm 19.4'ün 5. adımı sürer.
3. Kayıt **varsa** durulur; karar Auth sahibinindir.

## 20. Follow-up Items

### 20.0 Onaylayanın karar vereceği yenilikler

Paketi onaylayan bunları da onaylar; ayrı soru sorulmaz. İstemediği varsa onaydan önce söyler, yeni sürüm yazılır.

| Yenilik | Etkisi | Yer |
|---|---|---|
| **KS-6: açık kiracılar listesi** (CT kararı, 2026-12-30) | Auth'a yeni bir ayar gelir. Bir kiracıda hesap bağının çalışması için iki liste gerekir; ikincisinden çıkarıp Auth'u yeniden başlatmak kapatır. Boş, eksik ya da bozuk liste herkesi kapatır, Auth'un açılışını durdurmaz. Kapalı kiracıda düzeltme de durur; HCM bekleyen işi saklar, kiracı açılınca yineler | Bölüm 8.5.1, 19.5; AC-71 … AC-73 |
| Beş ucun çağrı günlüğü | çağıran servis, istemci, `jti`, `correlationId` ve 403 nedeni işletim günlüğüne yazılır; aranan metin yazılmaz | Bölüm 8.0.1; AC-69 |
| Kapalı liste testinin düzeltmesi | sayılan satırlar elle değişir | Bölüm 17.3 |

**Bu onayın dışında:** DL-2 (HCM'nin dizin çifti). Hazır değildir, ayrı onay ister (Bölüm 7.6).

### 20.1 Kapanan kararlar (Auth sahibi, 2026-12-29 ve 2026-12-30)

Yön kararıdır; paketin onayı değildir. "CT yorumu" sütunu bu kararların parçası değildir; onaylayan onu bu metinle birlikte onaylar.

| # | Karar | CT yorumu | Ölçüt |
|---|---|---|---|
| OD-1 | Çifti bu paket ekler; servis belirtecini kabul eden alıcı uç da bu paketin işidir | — | AC-20, AC-22, AC-46 |
| OD-2 | Servis adı `Diten.HCM` olarak sabit; kitle başka uçta kabul edilmez | istemci kodu `svc-hcm-account-link`. Aynı satırdaki "arama ve okuma iç anahtarla kalır, bağ belirteci orada 401 alır" yorumunun **yerine OD-7 geçti** (2026-12-30) | AC-22, AC-46, AC-59 |
| OD-3 (a) | İz satırında yalnız kimlik ve sonuç kodu; ad, e-posta, arama metni yok | (b)'nin işareti ve sonucun okunması için kapalı listede sabit değerli dört alan daha var: `command`, `changedByThisKey`, `callerService`, `requestedBy`; ayrıca isteğin `correlationId` değeri (Bölüm 21) | AC-25, AC-55 |
| OD-3 (b) | İşi isteyen kişi HCM'den gelir ve öyle işaretlenir; arka plan işinde "sistem" | sözleşmeye `requestedBy` eklendi; eksik değer "sistem" sayılmaz | AC-60, AC-61 |
| OD-3 (c) | Aynı işlem anahtarı ikinci satır yazmaz; ilk yanıtı "bağı bu anahtar kurdu" bilgisiyle döndürür | bilgi `changedByThisKey` alanıdır | AC-2 |
| OD-3 (d) | Yarıda kalan deneme yinelenince sonuca bağlanır | kesin ret ve kapatma kaydı da sonuçtur (Bölüm 8.7) | AC-62, AC-63 |
| OD-4 | Geçici ikinci iz yok | önceki işler gecikirse tarih kayar | — |
| OD-5 | E-posta ile aranmaz, sonuçta görünür. En az 3 harf; yalnız Çinceyse 2 karakter. Sonuç sınırlı; tek sonuçta bile kendiliğinden seçilmez; aranan ad günlüğe yazılmaz. Rol, son giriş, telefon, kişi kimliği dönmez. Kapalı, bağlı, tedarikçi ve platform hesapları çıkmaz. Davetli hesap seçilebilir | 3 harf yan yanadır (KS-1'de teyit edildi); Çince aralık ve bitişik ad araması (Bölüm 8.4); en çok 50 satır; servis hesabı da çıkmaz; "kapalı" tanımı Bölüm 8.0 | AC-13, AC-14, AC-37 … AC-44, AC-55 |
| OD-6 | Üç karar teyit edildi | Bölüm 1 | AC-20, AC-23, AC-48 |
| OD-7 (2026-12-30) | Hesap arama ve iki okuma ucu da `Diten.HCM` servis belirteciyle çalışır; ortak iç anahtar bu uçlarda kabul edilmez | beş uçta tek kitle ve tek istemci; iki kimlik birlikte gelirse yalnız belirtece bakılır (Bölüm 8.5) | AC-20, AC-21, AC-46, AC-47 |
| OD-8 (2026-12-30) | Gerçek kullanıcıyla ilk bağ kurulmadan önce yetkili ve denetim izli düzeltme yolu canlıda olur | Auth yarısı var olan `unlink` ucudur (Bölüm 8.2); komut ve ekran MOD-0251'dedir (Bölüm 7.3); koşulu açık kiracılar listesi uygular: gerçek kiracı o listeye ancak düzeltme yolu canlıdayken, en son adımda girer (KS-6; Bölüm 18, 19.4) | AC-68, AC-71 |
| ek | Yalnız bağı kuran anahtarla geri alma; iki yönde ve liste için toplu okuma; iki yönde tekillik, silinmiş hesap kişiyi kilitlemez; her uçta kiracı sınırı, başka kiracının hesabı 404 | toplu okuma ve arama tek hesap için 404 veremez; yabancı kimlik yanıtta yer almaz, bilinmeyen kimlikle aynıdır | AC-1, AC-4, AC-11, AC-16, AC-17, AC-32 |
| KS-3 | MOD-0018-FU36 önce; MOD-0017-FU02 DL-0 beklenmez. İki iş aynı Auth dosyasını aynı anda değiştirmez | birleşmeyi bekleyen dal dosyayı tutmaz (Bölüm 7.4); alıcı ana daldaki JWT sürümüyle yazılır (Bölüm 8.5) | — (sıra) |
| KS-1 | Arama yan yana 3 harf ister; parçalı kısa arama yoktur. Adının bütün parçaları 3 harften kısa olan kişi, tam adı yazılınca bulunur | tam eşitlik, iki sıra, boşluk kuralı; Çince ad OD-5'teki 2 karakterle genel aramada kalır (Bölüm 8.4) | AC-14, AC-41, AC-64 … AC-67 |
| KS-2 (2026-12-30) | Arama kuralı bu paketinkidir: 2 karakterli Çince ad ve kısa tam ad aranır; Çalışan ekranı buna uyar | sözleşme alanları ve davetli hesabın e-postası da MOD-0251'e düşen işlerdir (Bölüm 7.3) | AC-40, AC-64 |
| KS-5 | Kod MOD-0018-FU36'dan hemen sonra girebilir. Ö-3'ün tarihi bu yüzden kaymaz; ortak tabloyu aynı anda yalnız biri değiştirir, sonra giren ortak testi de günceller; başka ortak Auth dosyası çıkarsa Ö-3 önce girer | ortak dosya ölçümü ve tablonun Ö-3'e bırakılması (Bölüm 7.5) | — (sıra) |

**CT kararları (2026-12-29; sahip kararı değildir)**

- KS-4, AUD-001 §3 farkları: korelasyon kimliği satıra eklenir; öteki farklar Bölüm 21.1'deki hâliyle kabul edildi.
- Auth'un kapalı yazıcı listesinde denetim yazıcısı sayılan satırdır; sayım dışı türler listesine ekleme yapılmaz (Bölüm 17.3).

**KS-6 — erişimi kapatma yolu (CT kararı, 2026-12-30; onaylayan bu paketle birlikte onaylar).** Kural Bölüm 8.5.1'dedir.

- **Neden bu yol:** bir ayar ve zaten yazılan alıcıda bir denetim. Ortak kayıt düzenine, veri modeline ve öteki servislere dokunmaz.
- **Neden DL-1'de:** alıcı bu dilimde ilk kez yazılıyor; sonraya kalsa aynı dosya için ikinci onay ve Auth yayını gerekirdi.

**Kalan soru:** yoktur. DL-2 için soru değil, ön koşul vardır (Bölüm 7.6).

### 20.2 Sonraki işler

- **Düzeltme komutu ve ekranı** (MOD-0251'in yeni sürümü): gerçek kullanıcıyla ilk bağdan önce canlıda olur (OD-8, Bölüm 18). Sahibi MOD-0251'dir; bu paket yalnız `unlink` ucunu ve kuralını verir.
- MOD-0251'in öteki uyum işleri: Bölüm 7.3 tablosu.
- `internal/users/contacts` ve `display-names` uçlarının servis belirtecine geçişi: ayrı iş. Bu uçları Platform (ikisini) ve CRM (`display-names`) de iç anahtarla çağırır; iç anahtar ancak hepsi geçince kapanır. Davetli hesap `contacts` yanıtında yalnız çağıran isterse dönmelidir, yoksa bugünkü e-postalar davetliye de gider.
- Platform'un dizin alıcısı ve arama ucu (MOD-0288, tüketicinin adıyla Ö-4a): DL-2'nin ön koşulu.
- Bağlı kişinin hesabını **tek adımda** değiştiren yönetici işlemi (Ayşe'nin yeni hesabı). O güne kadar çözme ve yeniden bağlama iki istektir (Bölüm 8.2).
- Var olan kullanıcıların toplu bağlanması.
- Hesap bağdan **sonra** tedarikçi, servis ya da platform hesabı yapılırsa bağ, geri alınana kadar kalır; bunu reddetme ya da uyarma kuralı. Platform hesabında bağ okumalarda görünmez, kişi dolu kalır; İK ilk bağlama anahtarıyla `unlink` çağırınca boşalır (AC-29).
- Büyük kiracıda arama yavaşsa ad için ayrı arama alanı ve dizin.
- 403 yanıtına da iz satırı (Bölüm 21.1).
- "Çalışan" rolü: ayrı iş; bu pakete eklenmez.

## 21. Audited Events

DL-2 komut eklemez, bu bölüm DL-1 içindir. İz: `auth-oturum-erisim-gecmisi` (yol **c**, PR 574). Okuma: `GET api/users/{id}/access-history`, izin `auth.users.read`. Yol c merkezi günlükte **görünmez**.

| Komut | Olay adı | Nesne (tür) | Yol | Değişen alanlar | İstisna sınıfı + gerekçe |
|---|---|---|---|---|---|
| `LinkUserPersonCommand` | `auth.user.person-linked` | User | c | `personId` (boş → dolu; yalnız `changedByThisKey: true` iken), `changedByThisKey`, sonuç kodu | istisna değil |
| `UnlinkUserPersonCommand` | `auth.user.person-unlinked` | User | c | `personId` (dolu → boş; yalnız `changedByThisKey: true` iken), `changedByThisKey`, sonuç kodu | istisna değil |
| `DeleteUserCommand` (var olan) | `auth.user.person-unlinked` (yalnız bağ boşaldıysa; kendi olayına ek; aşama `outcome`) | User | c | `personId` (dolu → boş), silme deneme kimliği | istisna değil |

- **K2 sınıfı** (kimlik verisi): deneme satırı yazılamazsa hiçbir şey yazılmaz; sonuç satırı bağla aynı işlemdedir (AC-24, AC-50).
- **İsteyen** (`link`, `unlink`): kullanıcı işinde aktör = `requestedByUserId`; arka plan işinde aktör boştur. Kimliği Auth doğrulamaz; `callerService` ve `requestedBy` değerin HCM'den geldiğini söyler.
- **Kapalı ayrıntı listesi, `link` ve `unlink` satırları:** `command`, `personId`, `resultCode`, `changedByThisKey`, `callerService` (sabit `Diten.HCM`), `requestedBy` (`user` / `system`), `correlationId`.
- **Kapalı ayrıntı listesi, silmenin bağ satırı:** `command`, `personId`, `resultCode`, `deleteAttemptId`, `correlationId`. Aktör silen yöneticidir; `callerService` ve `requestedBy` **yazılmaz**, çünkü işi HCM istememiştir.
- **`correlationId`** o isteğin `X-Correlation-Id` değeridir: ara katmanın çözdüğü `HttpContext.TraceIdentifier`, denetleyiciden komutla taşınır (emsal: `UpdateUserCommand`). İşlem içeriğinin parçası değildir; yinelemenin yazdığı satır kendi isteğininkini taşır.
- İşlem anahtarının metni hiçbir satıra yazılmaz.
- **Sonuç satırının kimliği** deneme kimliği + `outcome`'dan türetilir (Bölüm 8.7).
- **Değiştirmeyen başarı** (`changedByThisKey: false`): istenen kişi yalnız deneme satırında durur, sonuç satırı `personId` değişikliği taşımaz. Olay adı **aynı** kalır: geçmişte başlık adı, karardan önce yazılan deneme satırından gelir (`GetUserAccessHistoryQuery.cs:83-90`); ayrı ad başlığı düzeltmez, ayrımı ayrıntı yapar.
- Yineleme yeni sonuç satırı yazmaz. 400, 401, 403 ve 503 için sonuç ya da ret satırı yazılmaz; işletim günlüğünde kim olduğu bilinen alanlarla durur (Bölüm 8.0.1, 7. madde; AC-69). 404 ve `LINK_OPERATION_KEY_REUSED` yalnız **açık kalmış** bir denemeyi kapatmak için ret satırı yazar (Bölüm 8.7). AC-29'un boşaltması 404 yanıtına rağmen sonuç satırı yazar.
- **Ret satırı:** `ACCOUNT_NOT_LINKABLE`, `USER_ALREADY_LINKED` ve `PERSON_ALREADY_LINKED` için her zaman yazılır; ayrıntısı aynı kapalı listedir: ret kodu (`resultCode`) ve `correlationId` içindedir. Kimliği deneme kimliği + ret kodundan türetilir: farklı neden yeni satır açar, aynı neden açmaz.
- **Geçmişte öncelik:** sonuç satırı varsa `Succeeded`; yoksa ret satırı varsa `Refused`; ikisi de yoksa `Unresolved`. Emsal: `GetSupplierActorBindingHistoryHandler`. Bugünkü kural (`GetUserAccessHistoryQuery.cs:84`) ret aşamasını bilmez.
- **Silme:** kişi kimliği iki yerde durur: silmenin deneme satırı (önceden okunan) ve `auth.user.person-unlinked` sonuç satırı (silmenin döndürdüğü) (Bölüm 8.3).
- **Yazılmayacaklar:** ad, soyad, e-posta, aranan metin, belirteç, iç anahtar, işlem anahtarı. Arama ve iki okuma bu ize satır yazmaz (sorgudur): hangi servisin aradığı Auth'un işletim günlüğünden, hangi kullanıcının aradığı HCM'nin günlüğünden okunur; ikisini `correlationId` eşler (Bölüm 7.3, 8.0.1).
- 574'ün izine dört ek: işlem oturumunda sonuç satırı, `refusal` aşaması, geçmişte `Refused` etiketi, açık deneme okuması. İzin beş kabul koşulu değişmez: kim / ne / ne zaman / kiracı yazılır; güncelleme ve silme üyesi yoktur; kiracı okuyabilir; okuma denetlenir; yazma kapalı-başarısızdır.
- Olay adları ayrı sınıfta durur, `UserAuditEvents` içinde değil: o sınıf Web etiketi ister, bu pakette ekran yoktur.
- `AuditTrailStandardTests`: kabul edilen iz listesi değişmez; defter notu ve `CT-DECISIONS.md` satırı DL-1'de eklenir (Bölüm 21.1).

### 21.1 AUD-001 §3 ile karşılaştırma

Dayanak: `.antigravity/rules/audit-trail-standard.md:302-303`. §3'ün on alanı tek tek işaretlenir; standarttan farklar kabul edildiği hâliyle yazılır; teslim raporu standardın istediği adı kullanır. Kabul: CT, 2026-12-29 (KS-4).

| §3 alanı | Bu izde | Durum |
|---|---|---|
| 1 — kim | `ActorUserId`; arka plan işinde boş | var |
| 2 — aktörün o andaki adı | yazılmaz | kabul edilen fark; dayanağı OD-3a |
| 3 — servis kimliği, aktör türü | `callerService`, `requestedBy` | var (alan karşılığı) |
| 4 — kiracı | `TenantId` | var |
| 5 — nesne | `EntityType` + `EntityId` | var |
| 6 — eylem | olay adı + `command` | var |
| 7 — zaman (UTC) | `OccurredAt` | var |
| 8 — sonuç | aşama (`outcome` / `refusal`) + `resultCode` | var; yazılmayan yanıtlar aşağıda |
| 9 — korelasyon kimliği | `correlationId` | var |
| 10 — değişen alan | `personId` ve değeri | var; değerin yazılması kabul edildi |

**İzde satırı olmayan yanıtlar:**

| Yanıt | Neden | Durum |
|---|---|---|
| 400, 401 | istek komuta dönüşmeden reddedilir | kabul |
| 403 | işletim günlüğünde sayılır | kabul edilen fark; iz satırı sonraki iş (Bölüm 20.2) |
| açık denemesi olmayan 404 | kiracı doğrulanmıştır, bulunamayan hesaptır. Satır yazılırsa geçmiş ucu bulunmayan hesap için 404 yerine kayıt döndürür | kabul |
| açık denemesi olmayan 409 `LINK_OPERATION_KEY_REUSED` | hiçbir şey değişmez; anahtarın ilk işi kendi satırlarını taşır | kabul |

**`personId` değeri neden yazılır:** değer yalnız kimliktir. Silmede bağ boşaldığı için kişi başka yerden okunamaz. Emsal: aynı izdeki `roleId` ve `permissionId` (`SessionRevocationModels.cs`).

DL-1 bu kabulü `tests/architecture/audit-ledger/CT-DECISIONS.md` dosyasına CT kararı olarak yazar: korelasyon eklendi, kabul edilen iki fark, kabul edilen yanıtlar ve `personId`.

## 22. Teslim dilimleri

| dilim | ad | kapsadığı bölümler | gerekli kanıt seviyesi | plan yetenek kimliği | plan MVP |
|---|---|---|---|---|---|
| DL-1 | çekirdek: kişi alanı ve tekil dizin, bağla / geri al (yarış, tur sınırı ve yarıda kalan deneme dahil), silmede boşalma, arama ve iki toplu okuma, servis çifti, beş uçta belirteç alıcısı ve açık kiracılar listesi, denetim | Module Summary, Ownership and Boundaries, Owned Objects, Entity Fields, Repo Scope, Protected Paths, Dependencies, Runtime Constraints, Layout & Shell Contract, Backend File Convention, Frontend File Contract, Validation Rules, Failure Path to Verify, Authorization Convention, Gateway / API Routing Decision, Acceptance Criteria, Test Expectations, Ready-for-dev Checklist, Implementation Notes, Follow-up Items, Audited Events | E4 | plan kimliği yok | plan satırı yok |
| DL-2 | HCM'nin dizin çifti: `TRUSTED_ORGANIZATION_DIRECTORY_CONSUMER` kitlesi ve tek çift, sabit liste testleri; DL-1'den bağımsız; **hazır değil** (Platform'da alıcı yok), ayrı onay ister (Bölüm 7.6) | Owned Objects, Repo Scope, Protected Paths, Dependencies, Failure Path to Verify, Acceptance Criteria, Test Expectations, Ready-for-dev Checklist, Implementation Notes | E4 | plan kimliği yok | plan satırı yok |

Kanıt seviyesi E4: durum değiştiren iş (kalıcılık, yetki, kiracı, denetim, hata yolları). Uçtan uca İK akışı (E5) tüketicinin DL-8 işinde ölçülür.

DL-2 de E4'tür: servis yetkisi açar (emsal: MOD-0033-FU04 ve FU05). DL-2'nin ölçütü yalnız AC-70'tir; geri kalan 72 ölçüt DL-1'indir.

DL-1 bölünmez: okumalar ve yazmalar aynı alanı ve dizini kullanır; ayrı yayımlanan yarısı tüketicinin işine yaramaz. Plan satırı bu görevde verilmedi; değer uydurulmadı. Tahmini süre: Bölüm 19.1.
