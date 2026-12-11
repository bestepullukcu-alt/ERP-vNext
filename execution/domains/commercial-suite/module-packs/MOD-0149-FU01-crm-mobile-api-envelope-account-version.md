---
id: MOD-0149-FU01
name: CRM Mobile API Envelope and Account Version
parent: MOD-0149
parent_name: Customer 360 / Account Hierarchy
siblings: MOD-0155-FU09 (Visit Mobile Contract Alignment) · MOD-0168-FU01 (Pre-Order Mobile Hardening)
domain: commercial-suite
service: Diten.CrmService
frontend: none (Web değişmez — §11)
shell: none
golden_reference: none (ekran yok; bir yanıt gövdesi değişikliği ve servis genelinde bir yetki sonucu işleyicisi — Golden DataTable yüzeyi değil, `verify_datatable_page` gerekmez)
data_mode: n/a (liste ekranı yok)
entity_base: n/a (entity değişmez; `Account.Version` zaten var)
status: ready-for-dev
status_note: "ready-for-dev (2026-12-11, sahip kararı Beste, CT oturumunda sohbetle) — yalnız künye ve başlık uyarısı değişti (S-49). Gövde (§1 ve sonrası) 5500f53f ile bayt bayt aynı; o sürümün bağımsız incelemesi UYGUN (docs/records/reviews/MOD-0149-FU01/2026-12-10-5500f53f.md). Kod izni için bu sürümün kısa bağımsız kontrolü (CT-APR-02, tur 5) ve onay satırı (CT-APR-01, onaylayan GMG-ERP) gerekir."
runtime_code_allowed: true
owner: module-pack-author
branch: feature/crm/mod-0149-fu01-mobile-envelope-account-version
started: 2026-12-10
target: TBD (CT-APR-02 bağımsız inceleme + CT-APR-01 onay satırı + ready-for-dev sahip kararı sonrası; birleşme FU08 ve MOD-0162-FU06'dan sonra — K-FC-16)
form_field_count: 0
decision_ids: [K-FC-1, K-FC-14, K-FC-15, K-FC-16]
predecessor: MOD-0149 (WP-CRM-MOBILE-REQ CRM-ACC-EDIT — sürümlü müşteri düzenleme, `expectedVersion` zorunlu, bayat sürüme 409)
consumers: mobil uygulamalar (Android, iOS — Cihan'ın ekibi) · CRM'i Gateway üzerinden çağıran öteki istemciler (yalnız 403 gövdesi; durum kodu değişmez — §11)
dependencies:
  - MOD-0149 (parent — Account kayıt sistemi; `status: ready-for-dev`, kod main'de)
  - MOD-0149 CRM-ACCOUNT-LOOKUP 1.0.0 sözleşmesi (`docs/analysis/contracts/crm-account-lookup.md`) — 403'ü yalnız durum koduyla sınıflar; FU01 sözleşmeyi değiştirmez
---

# MOD-0149-FU01 — Müşteri güncellemesinin yeni sürümü ve CRM 403 gövdesi

> **ready-for-dev (künye, 2026-12-11; gövde 5500f53f ile aynı).** Bu sürüm tek başına kod izni vermez: kısa bağımsız
> kontrol (CT-APR-02, tur 5) ve onay satırı (CT-APR-01) alınmadan hiçbir dilim başlamaz.
>
> **Ne getirir (iki dilim, iki madde):** CRM mobil backend planının Faz C maddelerinden MOD-0149'a düşen ikisi (K-FC-1):
> başarılı müşteri güncellemesi yeni sürümü döner (iş planı FU-ACC-EDIT-RETURN-VERSION, K-FC-14) ve CRM'in `[HasPermission]`
> reddi CRM'in kendi zarfıyla `[mesaj, "permission_denied"]` döner (iş planı G8, K-FC-15).
>
> **Kaynak:** sahip kararları K-FC-1…K-FC-17 (Beste, 2026-12-07;
> `docs/records/decisions/2026-12/crm-mobile-faz-c-owner-decisions-01.md`). Bu FU K-FC-14 ve K-FC-15'in sahibidir; kapsamı
> K-FC-1 çizer; birleşme sırası K-FC-16. Bu paket için yeni sahip sorusu yoktur (§18). Tüm kod atıfları `origin/main`
> 93cd3489c'den ölçüldü (2026-12-10).
>
> **Etiket notu.** "G8" bu pakette iş planının Faz C satırıdır ("403'te zarf ve makine kodu"). Aynı etiket eski mobil
> istek listelerinde başka bir maddeyi adlandırır: `MOBILE-REQUESTS-2026-10-05-analysis.md:52` (çevrimdışı oluşturmada
> tekrar anahtarı) ve 8 Aralık mobil belgesindeki "G4 / G5 / G8" satırı (İK). O maddelerle ilgisi yoktur.

## 0. Kimlik Geçidi ve Ev Kararı

| Kontrol | Sonuç | Kanıt |
|---|---|---|
| `verify_module_id.py . --check-id MOD-0149-FU01 --name "CRM Mobile API Envelope and Account Version" --parent MOD-0149` | çıkış 0, `OK  MOD-0149-FU01: proven against Blueprint/registry.` | 93cd3489c, 2026-12-10 |
| Önceki kullanım | yalnız ad olarak: Faz C karar kaydı (`crm-mobile-faz-c-owner-decisions-01.md:5`) ve kardeş paketlerin kapsam dışı notları (`MOD-0155-FU09-…md:62`, `:105`, `:660`); hiçbir dalda paket dosyası yok | `verify_module_id.py . --discover "MOD-0149-FU01"` (604 ref; MOD-0149-FU01 paket yolu yok), 2026-12-10 |
| Mükerrer | CRM'de `IAuthorizationMiddlewareResultHandler` yok (`git grep` — yalnız Inventory `ContractAuthorizationResultHandler.cs:14` ve Planning `DemandReviewAuthorizationResultHandler.cs:9`, başka servisler); hesap güncellemesinin sürüm dönmesi için açık iş yok | 2026-12-10 |

**Ev kararı (K-FC-1).** Hesap güncellemesi MOD-0149'un komutudur (`Features/Account/`). 403 gövdesi CRM servisinin geneline
dokunur; K-FC-1 onu CRM'in çekirdek modülü olarak MOD-0149'a yerleştirdi ("G8'in MOD-0149'a yerleşmesi commercial-suite
sahibinin onayıdır" — karar kaydı `:58`). Ayrı FU, çünkü ikisi de mobil sözleşmeyi değiştirir ve ana paketi yeniden açmaz.
MOD-0155 maddeleri (MOD-0155-FU09) ve MOD-0168 maddeleri (MOD-0168-FU01) kardeş paketlerdedir ve bu paketin kapsamı DEĞİLDİR.

## 1. Module Summary

**Amaç.** Mobil uygulamanın iki genel sorununu sahip kararlarıyla kapatmak: başarılı müşteri düzenlemesinden sonra yeni
sürümü öğrenmek için kaydı yeniden okumak zorunda kalması, ve CRM'in izin reddinde diğer CRM hatalarından farklı bir gövde
alması.

**Hedef kullanıcı.** Saha temsilcisi (mobil). Web ve öteki istemciler yalnız etkilenen taraf (§11).

**Kapasite özeti.**

| Madde | Bugün | Bu FU sonrası | Karar |
|---|---|---|---|
| FU-ACC-EDIT-RETURN-VERSION | `PUT api/crm/accounts/{id}` başarıda `data: true` döner (`UpdateAccountHandler.cs:98`); yeni sürüm yalnız yeniden okumayla öğrenilir | başarıda `data: { accountId, version }`; `version` kaydın yazıldıktan sonraki sürümüdür (`expectedVersion + 1` — `AccountRepository.cs:253`) | K-FC-14 |
| G8 | `[HasPermission]` reddi gövdesi ASP.NET'in standart `application/problem+json` çıktısı (`Program.cs:98` `AddProblemDetails` + `:141` `UseStatusCodePages`); CRM zarfı ve makine kodu yok | aynı 403, gövde CRM zarfı: `{ data: null, errors: ["This needs <izin>.", "permission_denied"], statusCode: 403, isSuccessful: false }` | K-FC-15 |

**Yeni kullanıcı metni yok; bir geri düşüş var (F-8).** 403 mesajı geliştirici metnidir (bugün elle 403 yazan uçların
kalıbı: `DoctorInsightsController.cs:130` `"This needs {key}."`). Mobil kodu (`permission_denied`) okur ve kendi metnini
gösterir (mobil cevaplar soru 10). Yerelleştirme anahtarı olmayan Web ekranında bu İngilizce mesaj geri düşüş olarak
görünür (müşteri düzenleme: `AccountsController.cs:721-723`); bugün aynı yolda ham ProblemDetails JSON görünüyor (§11, §20).

## 2. Ownership and Boundaries

**Kapsam içi (CRM — Beste):**
- Hesap güncelleme komutunun yanıt türü ve handler'ın başarı dalı (§3.1).
- CRM API katmanında yeni yetki sonucu işleyicisi ve `Program.cs`'te kaydı (§3.2).

**Kapsam dışı (açıkça):**
- 401. Kimliksiz ya da geçersiz token bugünkü gibi kalır (K-FC-15).
- Gateway'in kendi 403'ü (Ocelot) — CRM'e ulaşmayan ret (K-FC-15). `ocelot.json` değişmez.
- Uçların kendi yazdığı 403'ler (ör. `VisitNotificationsController.cs:36-40` — `[HasPermission]` yerine kendi okuma kuralı;
  ön siparişte `pre_order_not_owner`). Bunlar yetki ara katmanından sonra controller ya da handler içinde üretilir; gövdeleri değişmez.
- Öteki hata durumları (400, 404, 409, 500) ve `UseStatusCodePages` / `AddProblemDetails` ayarı. Kiracı uyuşmazlığının
  400 gövdesi (`TenantContradictionGuardTests`, `AccountLookupApiTests.cs:165` `title`) değişmez.
- Öteki hesap yazma uçlarının yanıtı (`POST {id}/parent`, `PUT {id}/attributes`, ilişki ve kişi bağı uçları) — sürüm
  dönmez; mobil yalnız `PUT {id}` kullanır (§20).
- Web (§11), MOD-0155 ve MOD-0168 dosyaları (kardeş paketler), Platform ve öteki servisler (XMC-001).
- Yeni izin anahtarı; mevcut anahtarlarda değişiklik.
- `.antigravity/**`, `_Layout.cshtml`, Archive, başka domain'ler.

**SoR sınırı.** Account ve sürümü CRM'de (MOD-0149) kalır. FU01 yeni veri yazmaz; yalnız yanıt biçimini değiştirir.

## 3. Owned Objects

### 3.1 Hesap güncellemesinin yanıtı (K-FC-14)

- Yeni yanıt kaydı `AccountUpdateResult(Guid AccountId, int Version)` — `Features/Account/` altında, mevcut model
  dosyalarının düzeninde.
- `UpdateAccountCommand` (`UpdateAccountCommand.cs:14-36`): `IRequest<Response<bool>>` → `IRequest<Response<AccountUpdateResult>>`.
  Parametreler, doğrulayıcı ve denetim beyanı (`:34-35`) değişmez.
- `UpdateAccountHandler` (`UpdateAccountHandler.cs:17`, `:36`): başarı dalı `Response<bool>.Success(true)` (`:98`) yerine
  `Success(new AccountUpdateResult(account.Id, account.Version))`. `account.Version`, `ReplaceIfVersionAsync` başarıyla
  döndükten sonra okunur (depo onu `expectedVersion + 1` yapar — `AccountRepository.cs:253`; başarısızlıkta geri alır —
  `:260`). Hata dalları (`:40`, `:45`, `:51`, `:56`, `:63`, `:94`, `VersionConflict` `:101-103`) yalnız tür parametresi
  için `Fail<AccountUpdateResult>` olur; kod, mesaj ve durum kodu aynen.
- `AccountController.Update` (`AccountController.cs:130-133`) değişmez (aynı `CreateActionResultInstance`).

### 3.2 CRM 403 zarfı (K-FC-15)

- Yeni sınıf `CrmPermissionDeniedResultHandler : IAuthorizationMiddlewareResultHandler` —
  `services/Diten.CrmService/src/Diten.CrmService.Api/Authorization/` (yeni klasör). Kalıp: Inventory
  `ContractAuthorizationResultHandler.cs:14-37` (varsayılan işleyiciye düşme).
- Kayıt: `Program.cs`'te `builder.Services.AddAuthorization();` (`:96`) satırının yanına tek satır, tam nitelikli adlarla:
  `builder.Services.AddSingleton<Microsoft.AspNetCore.Authorization.IAuthorizationMiddlewareResultHandler, Diten.CrmService.Api.Authorization.CrmPermissionDeniedResultHandler>();`
  (`Program.cs:1-10`'da bu iki ad alanının `using`'i yok; tam nitelikli yazım `using` eklemeyi gereksiz kılar — F-6).
- Davranış §4.2'de.

## 4. Entity Fields

### 4.1 Hesap güncelleme yanıtı

`PUT api/crm/accounts/{id}` → 200:

| Alan | Tür | Anlam |
|---|---|---|
| `data.accountId` | Guid (`D` biçimi, küçük harf — ASP.NET varsayılanı) | güncellenen kaydın kimliği (yoldaki `{id}`) |
| `data.version` | tam sayı | kaydın yazıldıktan sonraki sürümü; sonraki düzenlemede `expectedVersion` olarak gönderilir |
| `errors` | `null` | başarıda boş (bugünkü gibi) |
| `statusCode`, `isSuccessful` | 200, `true` | bugünkü gibi |

Hata yanıtları değişmez: 400 (`account_expected_version_required`, alan kuralları), 404 `account_not_found`, 409
`account_version_conflict`; `data` hepsinde `null`.

### 4.2 403 işleyicisinin kuralı

Sıra (ilk tutan kazanır):

1. `authorizeResult.Forbidden` **değil** → varsayılan işleyici (`AuthorizationMiddlewareResultHandler`) — başarı ve
   401 (`Challenged`) bugünkü gibi.
2. `Forbidden` ama `context.User.Identity?.IsAuthenticated != true` → varsayılan işleyici (bugünkü davranış). **Savunma
   adımıdır, ara katman yolunda erişilemez (F-4):** net8 `PolicyEvaluator.AuthorizeAsync` kimliği doğrulanmamış çağrıyı
   hangi gereksinim düşerse düşsün `Challenged` döndürür; kimliği doğrulanmış kullanıcıda `DenyAnonymous` düşmez. Emsal:
   Inventory `ContractAuthorizationResultHandler.cs:20`. Adım yalnız birim testinde (AC-10) ölçülür.
3. `Forbidden` ve `authorizeResult.AuthorizationFailure?.FailedRequirements` içinde en az bir `PermissionRequirement`
   (`PermissionRequirement.cs:5`) yok → varsayılan işleyici (CRM'de bugün böyle bir politika yok; ileride gelirse bu
   paket onun gövdesini değiştirmez).
4. Aksi halde, yanıt başlamamışsa (`!context.Response.HasStarted`): durum 403, `Content-Type: application/json;
   charset=utf-8`, gövde `Response<object>.Fail([mesaj, "permission_denied"], 403)` (`Response.cs:19-20`), MVC'nin
   kendi JSON ayarlarıyla (`IOptions<Microsoft.AspNetCore.Mvc.JsonOptions>`) serileştirilir — controller'ların 403'üyle
   aynı alan adları ve null davranışı. `next` çağrılmaz. Yanıt başlamışsa varsayılan işleyici.

**Mesaj.** `"This needs " + string.Join(" and ", eksikİzinler) + "."` — `eksikİzinler` = `FailedRequirements` içindeki
`PermissionRequirement.Permission` değerleri, geliş sırasıyla, büyük/küçük harf korunarak, tekrarsız. Tek izinde bugünkü
elle yazılan 403'lerin kalıbıyla aynıdır (`DoctorInsightsController.cs:130`). Çağıranın kimliği, rolleri ya da sahip
olduğu izinler mesaja yazılmaz.

**`errors[]` sırası.** `[mesaj, kod]` — CRM'in genel sırası (`AccountErrors`, `DoctorInsightsController.cs:130`).
Ön sipariş uçlarının kendi hataları `[kod, mesaj]` sırasındadır (`PreOrderReasonCodes.cs:74`); bir ön sipariş ucunun
`[HasPermission]` reddi de bu işleyiciden geçtiği için `[mesaj, kod]` döner. Mobil kodu sıraya göre değil dizide arayarak
okur (Mobil notu madde 3).

**`UseStatusCodePages` ile ilişki.** Durum kodu sayfası yalnız gövdesi ve içerik türü boş hata yanıtlarına yazar; işleyici
içerik türünü ve gövdeyi yazdığı için ProblemDetails eklenmez (AC-7'de gövdenin tamamı ölçülür).

## 5. Repo Scope

**DL-1 — hesap güncellemesinin yeni sürümü**
- `services/Diten.CrmService/src/Diten.CrmService.Application/Features/Account/Commands/UpdateAccountCommand.cs` (yalnız `IRequest<…>` türü).
- `services/Diten.CrmService/src/Diten.CrmService.Application/Features/Account/Handlers/CommandHandlers/UpdateAccountHandler.cs`.
- Yeni `AccountUpdateResult` kaydı — `services/Diten.CrmService/src/Diten.CrmService.Application/Features/Account/` altında mevcut model dosyası düzeninde.

**DL-2 — CRM 403 zarfı (DL-1'den bağımsız)**
- Yeni `services/Diten.CrmService/src/Diten.CrmService.Api/Authorization/CrmPermissionDeniedResultHandler.cs`.
- `services/Diten.CrmService/src/Diten.CrmService.Api/Program.cs` (yalnız bir kayıt satırı).

**Testler**
- `services/Diten.CrmService/tests/Diten.CrmService.Application.Tests/AccountEditTests.cs` (E1'e yanıt iddiası; §17.2).
- Yeni `services/Diten.CrmService/tests/Diten.CrmService.Application.Tests/Fu01/AccountUpdateVersionApiTests.cs` ve
  `Fu01/CrmPermissionDeniedTests.cs` (HTTP düzeyi) ve `Fu01/CrmPermissionDeniedResultHandlerTests.cs` (işleyicinin birim
  testi). HTTP düzeni §17.1'de (F-2).

## 6. Protected Paths

- `.antigravity/**` (kullanıcı onayı).
- `gateway/Diten.ApiGateway/**/ocelot.json` (yalnız integration-agent; bu FU rota gerektirmez, §15).
- `services/Diten.CrmService/src/Diten.CrmService.Infrastructure/Authorization/**` — `HasPermissionAttribute`,
  `PermissionPolicyProvider`, `PermissionAuthorizationHandler`, `PermissionRequirement` değişmez; işleyici yalnız okur.
- `services/Diten.CrmService/src/Diten.CrmService.Api/Program.cs` — §3.2'deki tek satır DIŞINDA (ara katman sırası,
  `AddProblemDetails`, `UseStatusCodePages`, `UseTenantResolution` değişmez).
- `services/Diten.CrmService/src/Diten.CrmService.Infrastructure/Middleware/TenantResolutionMiddleware.cs` ve
  `services/Diten.CrmService/src/Diten.CrmService.Api/Filters/**` — değişmez.
- `Response<T>` (`Response.cs`) ve `CustomBaseController` — değişmez.
- CRM controller'larının kendi 403 yardımcıları (`Forbidden()` / `Forbidden(string)`) — değişmez.
- `docs/analysis/contracts/crm-account-lookup.md` ve taslakları — değişmez (403 durum koduyla sınıflanır).
- `frontend/Diten.Web/**` — değişmez (§11).
- MOD-0155 ve MOD-0168 dosyaları (kardeş paketler); öteki servisler (XMC-001).
- `_Layout.cshtml`, Archive.

## 7. Dependencies

| Bağımlılık | Ne için | Durum |
|---|---|---|
| `Account.Version` ve `ReplaceIfVersionAsync` (`AccountRepository.cs:241-262`) | DL-1 yeni sürüm | var (main; CRM-ACC-EDIT) |
| `PermissionRequirement` (`PermissionRequirement.cs:5`), `PermissionPolicyProvider.PolicyPrefix` (`PermissionPolicyProvider.cs:8`) | DL-2 izin reddini tanıma | var (main) |
| `Response<T>.Fail(IReadOnlyList<string>, int)` (`Response.cs:19-20`) | DL-2 zarf | var (main) |
| MVC JSON ayarları (`AddControllers()` — `Program.cs:97`, özel ayar yok) | DL-2 serileştirme | var (main) |
| `AccountLookupApiFactory` test düzeni (`AccountLookupApiTests.cs:343-412`) | HTTP testleri | var (main) |
| CRM merkezi denetim iletici (`crm-merkezi-iletim`, yol b — `tests/architecture/audit-ledger/Diten.CrmService.md:18`) | `UpdateAccountCommand` denetimi (değişmez) | var |

## 8. Runtime Constraints

- **Port ve çağrı yolu.** CRM Service 5061 (`AGENTS.md` §3); mobil ve Web Gateway (5000) üzerinden. Gateway rotaları
  durum kodunu ve gövdeyi olduğu gibi iletir.
- **Kiracı.** `UseTenantResolution` (`Program.cs:143`) `UseAuthorization`'dan (`:144`) önce çalışır; kiracı ret yanıtları
  (400) işleyiciye ulaşmaz ve değişmez. DL-1 başka kiracının kaydına bugünkü gibi 404 döner (AC-3).
- **Fail-closed.** İşleyici izin kararını değiştirmez: yalnız reddin gövdesini yazar. Varsayılan işleyiciye düştüğü her
  durumda davranış bugünküdür. İşleyici bir istisna atarsa genel hata yolu (`UseExceptionHandler`, `:138`) 500 döner;
  isteğin eylemi çalışmaz.
- **`errors[]` sırası.** §4.2.
- **Soft delete.** Değişmez.

## 9. Layout & Shell Contract

- `shell: none`. Razor görünümü yok; `Layout = "..."` ataması yazılacak görünüm yok. UAS-001 etkilenmez.

## 10. Backend File Convention

Hesap özelliğinin düzeni korunur: komut `Features/Account/Commands/`, handler `Features/Account/Handlers/CommandHandlers/`.
Yetki sonucu işleyicisi API katmanındadır (ara katman davranışı; Application katmanına girmez); Infrastructure'daki yetki
sınıflarına dokunmaz. `Response<T>` zarfı aynen.

## 11. Frontend File Contract

Web değişmez. Ölçülen etkiler:
- **Web müşteri düzenleme** yalnız durum koduna bakar (`frontend/Diten.Web/Controllers/CRM/AccountsController.cs:198-207`
  `IsSuccessStatusCode` → yönlendirme); `data` okunmaz → DL-1 Web'de görünmez.
- **Web'in 403 gösterimi** (bilgi; davranış değişikliği): CRM vekilleri hata gövdesini `GatewayResponse<object>` olarak
  okur, `errors` boşsa ham gövdeyi gösterir (`AccountsController.cs:1345-1363`). Bugün `[HasPermission]` reddinde ekrana
  ProblemDetails JSON'u düşer; FU01 sonrası `errors` dolu gelir. Müşteri düzenleme ekranı `[mesaj, kod]` çiftini çözer
  (`AccountGatewayErrors.Parse`, `:717-732`) ve kod için yerelleştirilmiş metin yoksa mesajı gösterir. Öteki CRM ekranları
  iki satırı da gösterebilir. UAS-001 gereği Web izni olmayana ekranı açmadığı için bu yol nadirdir; yerelleştirilmiş
  "izin yok" metni ayrı iş (§20). Web testi değişmez.
- **CRM-ACCOUNT-LOOKUP tüketicileri** (Inventory `CrmAccountLookupHttpReader.cs:128-130`) 403'ü durum koduyla sınıflar
  (sözleşme §5 `crm-account-lookup.md:237`, fikstür `F-403` §9 `:332`; sözleşme §7 `errors[]` metnini sözleşme dışı sayar);
  gövde değişikliği etkisizdir (AC-9).
- **Platform iş öğesi sağlayıcısı (MOD-0155-FU08; kodu henüz yok — F-3).** Platform gövdeyi `RemoteEnvelope` olarak çözer
  (`RemoteWorkItemGateway.cs:164-197`) ve eylem yolunda `errors[]`'u olduğu gibi iletir (`HttpWorkItemActionDispatcher.cs:145-154`).
  FU01 sonrası izinsiz eylemde Platform yanıtı `["This needs crm.planned-visit.manage.", "permission_denied"]` taşır;
  Work Center 403'e `errorNoAccess` gösterdiği için (`Tasks/api.js:448`) görünür metin değişmez. Okuma yolunda `crm-visits`
  satırının `RequiredPermission`'ı izinsiz okuyucuda sağlayıcıyı çağırmaz. FU08 paketi 403'ü yalnız durum koduyla okuyacak
  şekilde güncellendi (F-1; §17.2).

## 12. Validation Rules

Yeni girdi yok. `PUT api/crm/accounts/{id}` doğrulaması aynen (`UpdateAccountValidator.cs`; `expectedVersion` zorunlu).

| Girdi | Kural | Hata |
|---|---|---|
| `expectedVersion` | zorunlu (aynen) | 400 `account_expected_version_required` (aynen) |
| `expectedVersion` ≠ kayıttaki sürüm | — | 409 `account_version_conflict` (aynen; `data: null`) |
| izin anahtarı eksik (her `[HasPermission]` ucu) | — | 403, `errors: ["This needs <izin>.", "permission_denied"]` (YENİ gövde, aynı durum kodu) |

## 13. Failure Path to Verify

| Senaryo | Beklenen |
|---|---|
| Doğru sürümle düzenleme | 200, `data = { accountId: <id>, version: <okunan + 1> }`; ardından GET aynı sürümü döner |
| Bayat sürümle düzenleme | 409 `account_version_conflict`, `data: null`; kayıt değişmez |
| Başka kiracının kaydını düzenleme | 404 `account_not_found`, `data: null` |
| `crm.account.update` olmayan kullanıcı `PUT {id}` | 403, CRM zarfı, `errors = ["This needs crm.account.update.", "permission_denied"]`; kayıt değişmez |
| Token yok | 401; gövde bugünküyle aynı (işleyici dokunmaz) |
| İzni olmayan kullanıcı ön sipariş listesine gider | 403, CRM zarfı, `[mesaj, "permission_denied"]` (ön sipariş kendi hatalarında `[kod, mesaj]` kullansa da) |
| U-1 / U-3 arama ucu, anahtar yok | 403 (sözleşmedeki durum aynen); gövde CRM zarfı |
| Uç kendi kuralıyla 403 yazar (ör. ziyaret bildirimleri listesi, iki anahtar da yok) | o ucun bugünkü gövdesi aynen |
| İzin dışı bir gereksinim reddi (`PermissionRequirement` yok) | varsayılan işleyici: 403, bugünkü gövde |
| Kiracı uyuşmazlığı | 400, bugünkü ProblemDetails gövdesi (`title`) aynen |

## 14. Authorization Convention

Hiçbir izin anahtarı eklenmez, kaldırılmaz, değişmez. Hiçbir uç kapısı değişmez.

| Uç | Kapı | Değişen |
|---|---|---|
| `PUT api/crm/accounts/{id}` | `[HasPermission("crm.account.update")]` (`AccountController.cs:131`) | yalnız başarı gövdesi |
| CRM'deki her `[HasPermission]` ucu (main'de 493 satır `[HasPermission(`; satır içi biçimlerle ≈515) | aynen | yalnız ret gövdesi |

Aktör türü: kullanıcı (HTTP). Arka plan işi eklenmez.

## 15. Gateway / API Routing Decision

Karar: Gateway değişikliği **gereksiz**. `PUT api/crm/accounts/{id}` mevcut CRM rotasındadır (REL-1 canlı ölçümünde 401 —
uç ve rota var). İşleyici CRM içinde çalışır; Ocelot gövdeyi ve durum kodunu olduğu gibi iletir. Gateway'in kendi
403'ü kapsam dışıdır (K-FC-15). `ocelot.json` değişmez.

## 16. Acceptance Criteria

**DL-1 — hesap güncellemesinin yeni sürümü**
- [ ] AC-1 (zorunlu) — `version: 3` kayıt `expectedVersion: 3` ile düzenlenince yanıt 200 ve `data.accountId` = yoldaki kimlik, `data.version` = 4; ardından `GetAccountByIdQuery` aynı sürümü (4) döner. İkinci düzenleme dönen sürümle (`expectedVersion: 4`) 200 ve `data.version` = 5 (S-1, S-2, S-3).
- [ ] AC-2 (zorunlu) — Bayat sürüm (409 `account_version_conflict`), eksik `expectedVersion` (400), silinmiş ve başka kiracının kaydı (404) bugünkü kod ve durumla döner ve `data` hepsinde `null`'dır (S-4).
- [ ] AC-3 (zorunlu) — Kiracı: B kiracısının kaydına A'dan düzenleme 404; yanıtta B'nin sürümü ya da kimliği yok (S-4).
- [ ] AC-4 (zorunlu) — HTTP düzeyi: `PUT api/crm/accounts/{id}` 200 gövdesi tam olarak `{"data":{"accountId":"<id, D biçimi küçük harf>","version":<n>},"errors":null,"statusCode":200,"isSuccessful":true}` alanlarını taşır (alan adları camelCase; fazla alan yok) (S-5).
- [ ] AC-5 (zorunlu) — Denetim: `UpdateAccountCommand` bugünkü gibi `Update` / `Account` kaydı bırakır ve varlık kimliği komutun `Id`'sidir (`CrmCentralAuditF8bTests` yeşil) (S-6).

**DL-2 — CRM 403 zarfı**
- [ ] AC-6 (zorunlu) — Kimliği doğrulanmış ama `crm.account.update` izni olmayan kullanıcıya `PUT api/crm/accounts/{id}` 403 döner; `Content-Type` `application/json`; gövde tam olarak `{"data":null,"errors":["This needs crm.account.update.","permission_denied"],"statusCode":403,"isSuccessful":false}`; kayıt değişmez (S-7, S-8, S-9, S-10, S-11).
- [ ] AC-7 (zorunlu) — Aynı 403 biçimi en az üç ayrı özellik alanındaki uçta ölçülür: `PUT api/crm/accounts/{id}`, `GET api/commercial/pre-orders` (`commercial.pre-orders.read`), `PUT api/crm/visit-notifications/settings` (`crm.visit-notifications.settings.manage` — `VisitNotificationsController.cs:54-55`). Her birinde mesaj o ucun eksik anahtarını adlandırır; gövdede ProblemDetails alanı (`type`, `title`, `status`) yoktur (S-7, S-12).
- [ ] AC-8 (zorunlu) — Aynı üç uç izni olan kullanıcıyla 403 dönmez, gövde ProblemDetails değildir ve yanıt CRM zarfıdır (`isSuccessful` ve `statusCode` alanları var, `statusCode` = HTTP durumu) — işleyici başarı yolunda eylemi atlamaz, gövdeye dokunmaz. `PUT api/crm/visit-notifications/settings` gövdesi `{}`'dir (alanların hepsi nullable, `VisitNotifications.cs:577-578`; gövdesiz istek `[ApiController]` ile 400 döner). Hesap PUT'u için tam yanıt AC-4'te ölçülür (S-13).
- [ ] AC-9 (zorunlu) — Token'sız istek 401 döner; içerik türü `application/problem+json`, gövdede `status = 401`, `data` ve `errors` alanı yok (yapısal ölçüm; bugünkü gövde her istekte değişen `traceId` taşıdığından bayt eşitliği aranmaz — F-5). CRM-ACCOUNT-LOOKUP testleri (`AccountLookupApiTests`, `AccountShipToApiTests` — 403 durumları ve kiracı 400'ünün `title`'ı) değişmeden yeşil (S-14, S-15).
- [ ] AC-10 (zorunlu) — Birim: `PolicyAuthorizationResult.Forbid(AuthorizationFailure.Failed([izin dışı gereksinim]))` ile işleyici varsayılan işleyiciye düşer (403, gövde yazılmaz); kimliği doğrulanmamış kullanıcıyla `Forbid` da varsayılana düşer; iki `PermissionRequirement` reddinde mesaj `"This needs a and b."` (geliş sırası, tekrarsız). Varsayılan işleyici `ForbidAsync` çağırdığı için birim testi `HttpContext.RequestServices`'e `IAuthenticationService` sahtesi koyar (F-4) (S-16, S-17).
- [ ] AC-11 (zorunlu) — Uçların kendi 403'ü değişmez: `[HasPermission]` taşımayan ve kendi kuralıyla reddeden uç — `GET api/crm/visit-notifications`, iki anahtardan hiçbiri yokken (`VisitNotificationsController.cs:36-40`, `:59-63` `Forbidden()`) — bugünkü gövdesini (`["Reading the visit notifications needs crm.visit-notifications.read or .settings.manage.", "permission_denied"]`) aynen döner (S-18).
- [ ] AC-12 (zorunlu) — `Program.cs` farkı yalnız §3.2'deki tam nitelikli tek kayıt satırıdır (yeni `using` yok); `Infrastructure/Authorization/**`, `Response.cs`, `CustomBaseController.cs` ve `ocelot.json` farkı boştur (CT K13 adımı: `git diff --stat` çıktısı) (S-19).

**Ortak**
- [ ] AC-13 (zorunlu) — Build 0 hata; CRM testleri ve mimari testler (`AuditTrailStandardTests`) yeşil; CRM `Debt` ve `Exceptions` değişmez (§21).

## 17. Test Expectations

### 17.1 Sabotaj → onu yakalayan test

Yeni test dosyaları (hepsi `services/Diten.CrmService/tests/Diten.CrmService.Application.Tests/Fu01/`):
`AccountUpdateVersionApiTests.cs` (HTTP), `CrmPermissionDeniedTests.cs` (HTTP), `CrmPermissionDeniedResultHandlerTests.cs`
(birim). **HTTP düzeni (F-2):** yeni fabrika `Fu01ApiFactory : WebApplicationFactory<Program>`, `AccountLookupApiFactory`
(`AccountLookupApiTests.cs:343-412`) desenini izler (sahipli test Mongo'su, test imza anahtarı, kiracı ve izin talepleri test
token'ında) ve `ConfigureTestServices`'te **dört arayüzü** değiştirir (hesap deposu + referans verisi üçlüsü):
- `IAccountRepository` → sürümlü yazımı destekleyen bir sahte (`ReplaceIfVersionAsync`'i ezer; arayüz varsayılanı
  `NotSupportedException` atar — `IAccountRepository.cs:88-89`; `AccountEditTests`'teki `CopyingAccounts` (`:386`) private
  olduğu için eşdeğeri `Fu01/` altında yazılır). Sahte, üretim deposu gibi geçirilen nesnenin sürümünü ilerletir
  (`account.Version = expectedVersion + 1`; emsal `AccountEditTests.cs:438`, üretim `AccountRepository.cs:253`); ilerletmezse
  işleyici eski sürümü döner ve AC-1 yanlış nedenle kırmızı olur (tur 3 F-13).
- Referans verisi üçlüsü → üçünü birden uygulayan tek sahte (emsal `VisitReport/VisitWorkspaceTestDoubles.cs` `FakeVisitReasonSet`:
  `IReferenceDataValidator, IReferenceMetadataReader, IReferenceDataCatalogReader`) ya da `Territory/FakeReferenceSeams.cs`'teki
  üç sahte (`FakeReferenceValidator` :7, `FakeMetadataReader` :38, `FakeCatalogReader` :53). Kurulum (tur 3 F-13):
  `FakeVisitReasonSet.Permissive()` (`:30`; `FromCatalog()` yalnız ziyaret nedenlerini bilir → hesap türü geçersiz, 400) ya da
  `FakeReferenceValidator` üç hesap seti (account-type, account-status, account-category) yayımlanmış olarak
  (`AccountEditTests.cs:62-63`); yayımlanmamış set `SetMissing` döner. Üçü de değiştirilir: üretim
  `IReferenceMetadataReader` ve `IReferenceDataCatalogReader`'ı `IReferenceDataValidator`'dan tür dönüştürmeyle alır
  (`Infrastructure/DependencyInjection.cs:267-274`); yalnız doğrulayıcı değişirse izinli `GET api/commercial/pre-orders`
  (`PreOrderQueryHandlers.cs:29` → `PreOrderCommandHandlers.cs:27`) `InvalidCastException` ile 500 döner ve AC-8 FU01'den bağımsız
  bir nedenle kırmızı kalır (tur 2 F-9).
- **Değiştirilen dört arayüz tam listedir.** Listede olmayan bir dış çağrı test ana makinesinde 500 verirse uygulayıcı üretim
  koduna dokunmaz; durur ve CT'ye bildirir.
İki HTTP test sınıfı `DisableParallelization = true` olan kendi koleksiyonundadır (fabrika başına statik ortam kilidi —
`AccountLookupApiCollection` emsali, `AccountLookupApiTests.cs:22-23`).

| # | Sabotaj | Yakalayan |
|---|---|---|
| S-1 | Başarıda bugünkü `true`'yu bırakmak | `AccountEditTests.E1_…` (yanıt iddiası) + `AccountUpdateVersionApiTests.Put_returns_account_id_and_new_version` (AC-1, AC-4) |
| S-2 | `version` olarak `expectedVersion`'ı (yazımdan önceki sürümü) döndürmek | `AccountUpdateVersionApiTests.Returned_version_equals_the_version_read_back` (AC-1) |
| S-3 | `ReplaceIfVersionAsync` `false` iken `Success(…)` döndürmek (yarışı kaybeden de başarı ve sürüm alır). Not: başarı dalında sürümü yazımdan önce `+1` ile hesaplamak gözlemlenemez eşdeğer mutasyondur (`AccountRepository.cs:253`), sabotaj sayılmaz (tur 2 F-12) | `AccountEditTests.E4_…` genişletilmiş: kaybeden 409 ve `data: null`; kazananın sürümü okunanla aynı (AC-1, AC-2) |
| S-4 | Hata dallarında `data`'ya kayıt bilgisi koymak (ör. 409'da mevcut sürüm) | `AccountUpdateVersionApiTests.Errors_keep_null_data` — 400, 404, 409, kiracı 404 ayrı satırlar (AC-2, AC-3) |
| S-5 | Alan adlarını değiştirmek (`id`, `newVersion`, PascalCase) ya da fazladan alan eklemek | `AccountUpdateVersionApiTests.Put_body_has_exactly_the_contract_fields` (AC-4) |
| S-6 | Komut türü değişirken denetim beyanını bozmak (`CentralAuditEntityId` yanıttan kimlik okumaya çalışır) | `CrmCentralAuditF8bTests` (AC-5) |
| S-7 | İşleyiciyi kaydetmemek | `CrmPermissionDeniedTests.Missing_key_is_403_with_the_crm_envelope` (3 uç, AC-6, AC-7) |
| S-8 | Kodu `forbidden` ya da `permission-denied` yazmak | aynı test — `errors[1] == "permission_denied"` (AC-6) |
| S-9 | Sırayı `[kod, mesaj]` yapmak | aynı test — dizi tam eşitlik (AC-6) |
| S-10 | Durumu 200 / 400 yazmak | aynı test — durum 403 (AC-6) |
| S-11 | `Content-Type`'ı boş bırakmak (durum kodu sayfası ProblemDetails ekler) ya da `text/plain` yazmak | aynı test — içerik türü + gövde tam eşitlik (AC-6) |
| S-12 | Mesajda anahtarı sabit yazmak ya da çağıranın izin listesini yazmak | `CrmPermissionDeniedTests.Message_names_the_missing_key_per_endpoint` (AC-7) |
| S-13 | Başarıda `next`'i çağırmamak ya da gövdeye yazmak | `CrmPermissionDeniedTests.With_the_key_the_endpoint_behaves_as_before` (zarf alanları) ve `AccountUpdateVersionApiTests.Put_body_has_exactly_the_contract_fields` (AC-4, AC-8) |
| S-14 | 401'i de zarfa çevirmek | `CrmPermissionDeniedTests.No_token_is_401_problem_details_without_envelope` (yapısal: içerik türü, `status`, `data` / `errors` yok) (AC-9) |
| S-15 | Kiracı 400'ünü ya da arama sözleşmesinin 403 durumunu değiştirmek | `AccountLookupApiTests`, `AccountShipToApiTests` (değişmeden) (AC-9) |
| S-16 | Her `Forbidden`'ı (izin dışı gereksinim dahil) zarfa çevirmek | `CrmPermissionDeniedResultHandlerTests.Non_permission_failure_falls_back_to_default` (AC-10) |
| S-17 | Çok izinli reddi tek anahtarla yazmak ya da tekrar etmek | `CrmPermissionDeniedResultHandlerTests.Two_missing_keys_are_both_named_once` (AC-10) |
| S-18 | Uçların kendi 403'ünü de yeniden yazmak (ör. sonuç filtresiyle) | `CrmPermissionDeniedTests.Endpoint_own_403_body_is_unchanged` (AC-11) |
| S-19 | `Program.cs`'te ara katman sırasını ya da `UseStatusCodePages`'i değiştirmek; yetki sınıflarına dokunmak | CT K13 `git diff --stat` adımı + S-15 testleri (AC-12) |

### 17.2 Değişen mevcut testler ve diğer testler

- **Bilerek değişen iddia:** `AccountEditTests.E1_an_edit_with_the_version_it_read_writes_once_and_advances_the_version`
  (`AccountEditTests.cs:96-106`) — `ok.Data` artık `AccountUpdateResult`; `(ok.Data.AccountId, ok.Data.Version)` =
  `(account.Id, 4)` iddiası eklenir. `E4` (`:132`) kaybedenin `data: null` iddiasıyla genişler. Bunların dışında mevcut
  test iddiası değişmez; uygulayıcı başka kırılan iddia bulursa durur ve CT'ye bildirir.
- `AccountEditTests` içindeki derleme etkisi: `Send(Edit(...))` dönüş türü değişir; yalnız tür, iddia değil.
- Mevcut testler yeşil kalır: `AccountEditTests` (E1/E4 genişlemesi dışında), `AccountLookupApiTests`,
  `AccountShipToApiTests`, `TenantContradictionGuardTests`, `CrmCentralAuditF8bTests`, `CrmCentralAuditPipelineTests`.
- Build 0 hata; mimari testler yeşil.
- **Kardeş pakette etkilenen iddia (F-1).** MOD-0155-FU08 S-49 (`VisitWorkItemProviderControllerTests.Filter_rejections_are_problem_details_without_reason_code`),
  AC-26'nın 403 satırı ve §8 cümlesi `[HasPermission]` 403'ünü `application/problem+json` olarak sabitliyordu. K-FC-15'in
  "FU08 paketine not düşülür" maddesi FU08 paketine işlendi (dal `docs/crm/mod0155-fu08-pack-02`; 673af9d3f S-49 + §19 notu,
  ff16d86c0 AC-26 son cümlesi + §8 ilk paragrafı — tur 2 F-1; FU08 paket sha `a73dde87`): S-49, §8 ve AC-26 hizalı, FU08
  testi 403'ü yalnız durum koduyla okur (403, `reason_code` yok, eylem çalışmadı). K-FC-16 sırasıyla FU08 önce birleşir;
  testi FU01'den önce ve sonra yeşildir. FU01 uygulayıcısı FU08 testine dokunmaz; gövde biçimini sabitleyen bir iddia
  bulursa durur ve CT'ye bildirir.

## 18. Ready-for-dev Checklist

- [x] Golden Reference: ekran yok (`golden_reference: none`); backend düzeni mevcut klasörlerde (§10).
- [x] Frontmatter zorunlu alanları dolu; `status: draft`, `runtime_code_allowed: false`, `decision_ids`.
- [x] Layout & Shell Contract: görünüm yok (§9).
- [x] Validation Rules, Failure Path, Authorization, Gateway kararı yazılı.
- [x] Audited Events: dokunulan yazma komutu tabloda; yeni komut yok (§21).
- [x] Sayfa yardım metni (UXH-001): yeni sayfa yok → gerekmez.
- [x] Sahip kararları: K-FC-14, K-FC-15 kapalı (2026-12-07). Bu paket için açık sahip sorusu yok.
- [ ] CT-APR-02 bağımsız inceleme — tur 1 KOŞULLU (`2026-12-10-37124e19.md`), tur 2 KOŞULLU (`2026-12-10-312731b6.md`),
  tur 3 UYGUN (`2026-12-10-697617f1.md`; 0 engel, 0 orta, 3 düşük — F-13 ve F-15 bu sürümde işlendi, F-14 FU08'in). Sıradaki:
  tur 4 (yalnız F-13/F-15 farkının kapanış ölçümü; onay satırı incelenen sürüme bağlanır).
- [ ] CT-APR-01 onay satırı.
- [ ] `status: ready-for-dev` + `runtime_code_allowed: true` sahip kararı.

**Dış bağımlılıklar (FU01 kodu değil):**

| Bağımlılık | Sahip | Ne zaman |
|---|---|---|
| Birleşme sırası (K-FC-16) | Beste | MOD-0155-FU08 ve MOD-0162-FU06'dan sonra. FU01 denetim defterine ve `AuditTrailStandardTests.cs:65`'e DOKUNMAZ (yeni komut yok); kardeşlerle çakışma beklenmez |
| FU08 paketinde K-FC-15 notu (403 yalnız durum koduyla) | CT (FU08 paketi) | yapıldı: `docs/crm/mod0155-fu08-pack-02` 673af9d3f + ff16d86c0 (FU08 sha a73dde87; tur 1 ve tur 2 F-1); FU08 yeniden incelemesi bunu da ölçer |
| Mobilin yeni gövdeleri okuması | mobil ekip | FU01 canlıya çıktığında; o güne kadar mobil bugünkü yanıtları okur (Mobil notu) |

## 19. Implementation Notes / Decisions

- **Neden API katmanı.** İşleyici bir ASP.NET ara katman uzantısıdır ve `Response<T>` (Application) ile MVC JSON ayarlarını
  kullanır; Infrastructure'daki yetki sınıfları (politika sağlayıcı, gereksinim, handler) olduğu gibi kalır (§6). Inventory
  emsali işleyicisini Infrastructure'a koydu; CRM'de yetki sınıflarını değiştirmemek için API katmanı seçildi.
- **Neden `PermissionRequirement` şartı.** K-FC-15 "yalnız 403" ve CRM'in izin reddini hedefler. Ret, izin dışı bir
  gereksinimden geliyorsa (bugün yok) gövdesi bu paketin kararı değildir; varsayılan davranış korunur.
- **Neden MVC JSON ayarları.** Controller'ların 403'ü (`CustomBaseController.cs:18` `StatusCode(403, response)`) MVC
  serileştiricisiyle yazılır; işleyici aynı ayarı kullanmazsa alan adları ya da null davranışı ayrışır (S-5 / S-11 kalıbı).
- **Neden `version` depo sonrası okunur.** Depo, başarısız koşullu yazımda sürümü geri alır (`AccountRepository.cs:260`);
  sürümü yalnız başarı dalında okumak yarışı kaybedene yanlış sürüm vermez (S-3).
- **Canlı not.** REL-1 (9 Aralık, `a728bdab6`) sürümlü düzenlemeyi canlıya çıkardı; FU01 yalnız yanıt gövdesini değiştirir.
- **İnceleme turu 1 işlenişi (2026-12-10; kayıt `2026-12-10-37124e19.md`):** F-1 (ENGEL) FU08 S-49 / AC-26 / §8 `[HasPermission]`
  403'ünü problem+json olarak sabitliyordu → FU08 paketine K-FC-15 notu işlendi (673af9d3f; 403 yalnız durum koduyla), §17.2'de
  etkilenen iddia olarak adlandırıldı. F-2 (ORTA) HTTP düzeni: sürümlü yazımı destekleyen hesap deposu sahtesi +
  `IReferenceDataValidator` sahtesi + paralelliği kapalı koleksiyon (§17.1); AC-8 ölçülebilir yazıldı. F-3 §11 Platform satırı
  ölçüme göre (zarf çözülür, `errors[]` iletilir, görünür metin değişmez). F-4 §4.2 adım 2 savunma olarak işaretlendi; AC-10'a
  `IAuthenticationService` sahtesi. F-5 AC-9 / S-14 yapısal. F-6 kayıt satırı tam nitelikli, `using` yok (§3.2, AC-12). F-7 atıflar
  (§6 ara katman yolu, AC-11 `:59-63`, §11 sözleşme ve Inventory satırları, §14 sayı). F-8 §1 geri düşüş cümlesi + §20 resx adı.

- **İnceleme turu 2 işlenişi (2026-12-10; kayıt `2026-12-10-312731b6.md`, KOŞULLU):** tur 1'den F-2…F-8 kapandı. F-1 (ORTA'ya
  indi) FU08 AC-26 son cümlesi ve §8 ilk paragrafı hâlâ 403'ü ProblemDetails sabitliyordu → FU08 ff16d86c0 ile hizalandı;
  §17.2 iki commit'i ve FU08 sha'sını adlandırır (tur 1 işlenişindeki "AC-26 ve §8 işlendi" ifadesi o tarihte eksikti). F-9 (ORTA)
  referans üçlüsünün tamamı sahtelenir + "tam liste, dışında 500 → dur" kuralı (§17.1). F-10 AC-8 zarf alanlarını okur, ayar
  PUT gövdesi `{}`, S-13 yakalayanına AC-4 testi. F-11 resx 7 dil dosyası (nötr yok). F-12 S-3 gözlemlenebilir sabotaja çevrildi.
- **İnceleme turu 3 işlenişi (2026-12-10; kayıt `2026-12-10-697617f1.md`, UYGUN):** tur 2'nin F-1, F-9…F-12'si kapandı; geri açılan
  yok. F-13 §17.1: "dört arayüz", sahte kurulumu (`Permissive()` ya da üç hesap seti yayımlanmış doğrulayıcı) ve depo sahtesinin sürümü
  ilerletmesi yazıldı. F-15 §18 FU08 satırı iki commit'i ve FU08 sha'sını anar. F-14 FU08 paketinindir (S-49'a token'sız 401
  satırı; FU08 3cc954641, FU08 sha ea3bf112) ve FU01'i bekletmez.

## 20. Follow-up Items

- Öteki hesap yazma uçlarının (`POST {id}/parent`, `PUT {id}/attributes`, ilişki uçları) yeni sürümü dönmesi — mobil
  isterse; bugün mobil yalnız `PUT {id}` kullanır.
- Web müşteri ekranında `permission_denied` için yerelleştirilmiş "izin yok" metni: `Error.permission_denied` anahtarı
  `frontend/Diten.Web/Resources/Views/CRM/Accounts/AccountIndex.{en,tr,fr,es,zh,ar,ru}.resx`'e (7 dil dosyası; nötr dosya yok;
  `AccountGatewayErrors.ResourceKey` `"Error." + code`). Emsal: `Err_permission_denied` başka CRM ekranlarında 7 dilde var
  (PharmacyReport, PotentialThresholds, VisitNotifications, VisitEvidence). Ayrı küçük iş (F-8).
- 401 gövdesinin de CRM zarfına alınması — K-FC-15 kapsam dışı bıraktı; mobil isterse yeni sahip kararı.

## 21. Audited Events (Denetlenen Olaylar)

**Servisin denetim altyapısı bugün var mı?** Evet: `tests/architecture/audit-ledger/Diten.CrmService.md` `## İzler`
tablosunda `crm-merkezi-iletim | b | işaret | ICentralAuditDeclaration` (`:18`). Hesabın iki komutu bu izde (`:38`
"Account 2"). Engel yok.

| Komut | Olay adı | Nesne (tür) | Yol | Önceki/sonraki ya da değişen alanlar | İstisna sınıfı + gerekçe |
|---|---|---|---|---|---|
| `UpdateAccountCommand` (mevcut; yalnız yanıt türü) | Update | Account | b | değişmez; varlık kimliği komutun `Id`'si (`UpdateAccountCommand.cs:35`) | — |

**Yeni yazma komutu yok.** 403 işleyicisi bir okuma / ret yoludur; kayıt yazmaz. İzin reddinin denetimi bugün de yoktur;
FU01 bunu değiştirmez.

**K2 sınıfı değil.** Hesap güncellemesi kimlik, rol / izin, kiracı durumu, GxP kaydı ya da KVKK özel nitelikli veri
değiştirmez (emsal K-AUD-2, `CrmCentralAudit.cs:13-18`).

**Defter ve test etkisi.** `## Bilinen borç`, `## İstisnalar` ve `:38` notu değişmez; `AuditTrailStandardTests.cs:65` CRM
`Debt` ve `Exceptions` değişmez.

## Mobil notu (mobil ekip — Cihan)

> CRM'den mobil ekibe; FU01 main'e girdiğinde ve canlıya çıktığında geçerli olur. O güne kadar bugünkü yanıtlar geçerlidir.

1. **Müşteri düzenleme (FU-ACC-EDIT-RETURN-VERSION).** `PUT api/crm/accounts/{id}` başarıda
   `data: { "accountId": "<kimlik>", "version": <yeni sürüm> }` döner. Sonraki düzenlemede `expectedVersion` olarak bu
   `version`'ı gönderin; yeniden okumaya gerek yok. FU01'siz sunucu `data: true` döner: `data` nesne değilse bugünkü gibi
   kaydı yeniden okuyun.
2. **Hata yanıtları değişmez.** 400 `account_expected_version_required`, 404 `account_not_found`, 409
   `account_version_conflict`; `data` hepsinde `null`.
3. **CRM 403 (G8).** Bir CRM ucunda izin anahtarı eksikse 403 gövdesi artık CRM zarfıdır:
   `{ "data": null, "errors": ["This needs <izin>.", "permission_denied"], "statusCode": 403, "isSuccessful": false }`.
   Kodu sıraya göre değil, `errors` dizisinde `permission_denied` arayarak okuyun: ön sipariş uçlarının kendi hataları
   `[kod, mesaj]` sırasındadır, izin reddi ise `[mesaj, kod]`. Mesaj geliştirici metnidir; kullanıcıya kendi "izin yok"
   metninizi gösterin.
4. **Değişmeyenler.** 401 (token yok / geçersiz) ve Gateway'in kendi 403'ü bugünkü gibidir. Bir ucun izni geçtikten sonra
   kendi kuralıyla verdiği 403 (ör. ön siparişte `pre_order_not_owner`, `pre_order_withdraw_forbidden`) kendi gövdesini
   korur. FU01'siz sunucuda izin reddinin gövdesi ProblemDetails'tir: 403'ü durum koduyla okumaya devam edin.

## Teslim dilimleri

| dilim | ad | kapsadığı bölümler | gerekli kanıt seviyesi | plan yetenek kimliği | plan MVP |
|---|---|---|---|---|---|
| DL-1 | Hesap güncellemesinin yeni sürümü — `{ accountId, version }` (AC-1…AC-5; S-1…S-6) | Hesap güncellemesinin yanıtı (K-FC-14), Hesap güncelleme yanıtı, Validation Rules, Failure Path to Verify, Acceptance Criteria, Test Expectations, Audited Events (Denetlenen Olaylar) | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-2 | CRM 403 zarfı — DL-1'den bağımsız; yetki sonucu işleyicisi (AC-6…AC-12; S-7…S-19) | CRM 403 zarfı (K-FC-15), 403 işleyicisinin kuralı, Validation Rules, Failure Path to Verify, Authorization Convention, Gateway / API Routing Decision, Acceptance Criteria, Test Expectations | CT-E2 | plan kimliği yok | plan satırı yok |

## Handoff

- **Sıradaki adım:** CT-APR-02 tur 4 (yazandan ayrı oturum; yalnız tur 3 F-13/F-15 farkı) → CT-APR-01 onay satırı → `ready-for-dev` sahip
  kararı.
- **Beste'ye:** açık sahip sorusu yok; K-FC-14 ve K-FC-15 bu pakette uygulanıyor.
- **Mobil ekibe:** "Mobil notu" bölümü (FU01 canlıya çıkınca geçerli).
- **Birleşme sırası:** FU08 → MOD-0162-FU06 → (MOD-0155-FU09 ve MOD-0168-FU01 ile sırası serbest) → FU01 (K-FC-16).
- Bu paket kod, commit, push ya da dağıtım izni değildir.
