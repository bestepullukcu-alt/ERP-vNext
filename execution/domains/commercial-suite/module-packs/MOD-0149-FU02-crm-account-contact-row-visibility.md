---
id: MOD-0149-FU02
name: CRM Account and Contact Row Visibility
parent: MOD-0149
parent_name: Customer 360 / Account Hierarchy
siblings: MOD-0149-FU01 (CRM Mobile API Envelope and Account Version) · MOD-0168-FU01 (Pre-Order Mobile Hardening) · MOD-0155-FU09 (Visit Mobile Contract Alignment)
domain: commercial-suite
service: Diten.CrmService
frontend: frontend/Diten.Web (yalnız Hesaplar ve Kişiler listelerinde bilgi şeridi ve yerelleştirme — §11; yeni ekran yok)
shell: tenant
golden_reference: compact (mevcut ekranlar CRM/Accounts ve CRM/Contacts; form değişmez — yalnız liste üstü bilgi şeridi, §11.1)
data_mode: server
screens:
  - module: Accounts
    data_mode: server
  - module: Contacts
    data_mode: server
entity_base: n/a (yeni entity yok; `Account`, `Contact`, `AccountContactLink` aynen — EntityBase)
status: draft
runtime_code_allowed: false
risk: "HIGH — (1) güvenlik ve kiracı içi satır görünürlüğü: bugün açık olan 43 K kurum / 129 K kişi listesi daralır, yanlış kural ya veri sızdırır ya da kullanıcıyı kör eder; (2) yeni izin anahtarları ve AuthService'te açık-hibe listesi (XMC-001, OD-11); (3) Mongo sorgu şekli ve yeni indeks (43 K satırlık sunucu tarafı tablo); (4) Platform ve MDM'ye çağıranın token'ıyla iki okuma, fail-closed 503; (5) mobil uygulamaların ve CRM içi / dışı Web seçicilerinin davranışı değişir (§11.2, Mobil notu). CT-APR-01: izin + güvenlik + kiracı + şema = yüksek risk."
owner: module-pack-author
branch: feature/crm/mod-0149-fu02-account-contact-row-visibility
started: 2026-12-12
target: TBD (OD-1…OD-14 sahip cevabı + CT-APR-02 bağımsız inceleme + CT-APR-01 onay satırı + ready-for-dev sahip kararı sonrası; dağıtım MOD-0168-FU01 seçicilerinden sonra — OD-12)
form_field_count: 0
decision_ids: [K-VIS-1, K-VIS-2, K-VIS-3, K-VIS-4, K-VIS-5, K-VIS-6, K-VIS-7]
predecessor: MOD-0149 (Account kayıt sistemi, 360, hiyerarşi) · MOD-0150 FU01/FU03/FU04/FU06 (kişi, kurum-kişi bağı, kurum ilişkisi, içe / dışa aktarım) · MOD-0151 (bölge ataması ve kurum kapsaması) · WP-VW-W4 (DoctorInsightsVisibility, TeamScopeResolver)
consumers: Web CRM Hesaplar / Kişiler ekranları · CRM içindeki ve dışındaki Web seçicileri (§11.2) · mobil uygulamalar (Android CRM modülü, paylaşılan KMP istemcisi, MyPossibility; iOS — Cihan'ın ekibi)
dependencies:
  - MOD-0149 (parent — Account kayıt sistemi; `status: ready-for-dev`, kod main'de)
  - MOD-0150 (Contact, AccountContactLink, AccountRelationship — salt okuma; kayıt biçimi değişmez)
  - MOD-0151 (Territory — temsilci ataması ve kurum kapsaması; salt okuma, mevcut `RepTerritoryCoverage`, `AccountCurrentCoverageResolver`, `TeamScopeResolver`)
  - Platform organizasyon koltuğu (mevcut `GET api/platform/organization/seats/{userId}`, kendi koltuğu anahtarsız; mevcut `IOrganizationSeatReader`)
  - MDM tüzel kişilik (mevcut `GET api/legal-entities`, `mdm.legal-entities.read`, çağıranın token'ıyla — OD-13)
  - AuthService izin kataloğu ve açık-hibe listesi (iki satır; XMC-001 Auth sahibi izni — OD-11)
  - Platform `CrmManifestProvider` (iki eylem satırı; Platform bizim ekibin)
  - MOD-0168-FU01 seçici uçları (dağıtım sırası — OD-12)
---

# MOD-0149-FU02 — CRM hesap ve kişi satır görünürlüğü

> **⛔ TASLAK — KOD YETKİSİ YOKTUR (`runtime_code_allowed: false`).**
> Bu paket bir planlama + hazırlık belgesidir. `ready-for-dev` geçişi ve kod izni AYRI sahip kararıdır; önce açık
> sorular (OD-1…OD-14) cevaplanır, sonra CT-APR-02 bağımsız inceleme, sonra CT-APR-01 onay satırı (yüksek risk:
> onaylayan paketi yazmamış ve `high: evet` olan biri). `@orchestrator` bu paketle kod yazamaz.
>
> **Ne getirir (dört dilim):** CRM'in Hesaplar ve Kişiler uçlarına sunucu tarafında satır görünürlüğü. Temsilci yalnız
> güncel bölge atamalarının kapsadığı kurumları ve onlara etkin bağlı kişileri görür (ekip lideri ekibininkileri de);
> ataması olmayan hiçbir şey görmez; yeni `crm.account.read-all` / `crm.contact.read-all` sahibi şirket ağacının
> ülkelerini (ve ülkesi boş / tanınmayan kurumları) görür, Platform'da görev yeri tanımlı değilse bütün kiracıyı görür
> (OD-1 / OD-2, sahip kararı 2026-12-15); kapsam dışı kayıt 404 döner.
>
> **Kaynak:** canlı bulgu (2026-12-12): AZ temsilcisi Elmir `/CRM/Accounts`'ta UZ kurumlarını görüyor. Sahip kararları
> K-VIS-1…K-VIS-7 (Beste, 2026-12-12) ve açık sorular OD-1…OD-14:
> `docs/records/decisions/2026-12/mod0149-fu02-owner-decisions-01.md`. Tüm kod atıfları `origin/main` 0bbb6eb33'ten
> ölçüldü (2026-12-12). Mobil atıflar salt okunur mobil kaynak kopyasından (`DitenMultiApp-master`, depoda değil).

## 0. Kimlik Geçidi ve Ev Kararı

| Kontrol | Sonuç | Kanıt |
|---|---|---|
| `verify_module_id.py . --check-id MOD-0149-FU02 --name "CRM Account and Contact Row Visibility" --parent MOD-0149` | çıkış 0, `OK  MOD-0149-FU02: proven against Blueprint/registry.` | 0bbb6eb33, 2026-12-12 (CT ve paket yazarı ayrı ayrı koşturdu) |
| `verify_module_id.py . --discover "account visibility territory scope"` | çıkış 3 ("inceleme gerekli"); bulgular: blueprint 0 · registry 0 · paket 0 · görev 0 · **gateway 1** (`'account' → servis port(lar)ı 5057`); rapor-sha256 `c181fccc…` | 0bbb6eb33, 622 ref, 2026-12-12 |
| Gateway bulgusunun kararı | **Çakışma değil.** 5057'ye giden rota `/api/platform/account` ve `/api/platform/account/{everything}` — Platform'un kendi hesap uçları (`AGENTS.md` §3: Platform Service 5057). CRM'in kurum rotası `/api/crm/accounts` ve `/{everything}` CRM Service 5061'e gider (`gateway/Diten.ApiGateway/ocelot.json:3053-3058`). CT özetinde bu bulgu CRM rotasına bağlanmıştı; düzeltildi | ocelot.json okuması, 2026-12-12 |
| Mükerrer | CRM'de satır görünürlüğü yalnız üç yerde var ve hiçbiri Hesaplar / Kişiler uçlarında değil: `DoctorInsightsVisibility` (hekim içgörüsü), `GetMyAccountsQuery` (benim kurumlarım), ön sipariş görünürlüğü (`PreOrderVisibility`). Açık paket ya da görev yok | `git grep`, 2026-12-12 |

**Ev kararı.** Kurum (Account) ve onun 360 / hiyerarşi okumaları MOD-0149'undur; kişi, kurum-kişi bağı ve kurum ilişkisi
MOD-0150'nin kodudur ama Hesaplar ve Kişiler ekranı tek bir görünürlük kuralı ister: kişi görünürlüğü kurum
görünürlüğünden türetilir (K-VIS-1). Kural tek yerde (MOD-0149'un `Features/Account/Visibility/` klasörü) yaşar ve MOD-0150
okuma uçları onu tüketir. Ayrı FU, çünkü izin modeli, mobil sözleşme ve 43 K satırlık liste sorgusu değişir ve ana
paket yeniden açılmaz. Kardeş FU'lar (MOD-0149-FU01, MOD-0168-FU01, MOD-0155-FU09) bu paketin kapsamı DEĞİLDİR.

## 1. Module Summary

**Amaç.** `GET api/crm/accounts` ve kardeş uçlar bugün `crm.account.read` taşıyan herkese kiracının bütün kurumlarını
verir (`AccountController.cs:24-43`); bölge ve ülke çipleri yalnız isteğe bağlı süzgeçtir (`GetAccountListHandler.cs:59-63`,
`:119-159`). Kişiler de aynı (`ContactController.cs:25-37`). Bu FU satır görünürlüğünü sunucuya koyar: kural her uçta
aynı çözücüden geçer, Mongo sorgusuna girer ve kapsam dışı kayıt "yok" (404) gibi davranır.

**Hedef kullanıcı.** Saha temsilcisi (mobil ve Web), ekip lideri, yönetici / pazarlama / öteki bölüm kullanıcıları
(read-all sahibi). Servisler arası tüketiciler (Treasury, Inventory, SupplyChain) etkilenmez (K-VIS-6).

**Kapasite özeti.**

| Madde | Bugün | Bu FU sonrası | Karar |
|---|---|---|---|
| Temsilcinin kurum listesi ve ayrıntısı | kiracının bütün kurumları | güncel atamalarının kapsadığı kurumlar (alt ağaç dahil); kapsam dışı ayrıntı 404 | K-VIS-1 |
| Temsilcinin kişi listesi ve ayrıntısı | kiracının bütün kişileri | görünür kurumlara etkin bağlı kişiler | K-VIS-1 |
| Ataması olmayan temsilci | her şey | hiçbir şey (liste boş, `visibility.territoryStatus = unassigned`; ayrıntı 404) | K-VIS-2 |
| Ekip lideri | her şey | ekibinin (alt ağaç atamasının) kurumları | K-VIS-3 |
| Yönetici / pazarlama / tedarik zinciri | her şey | `crm.account.read-all` / `crm.contact.read-all` ile şirket ağacının ülkeleri; anahtarsız ve bölgesiz → hiçbir şey | K-VIS-4, K-VIS-5 |
| Görünmeyen kayda yazma (düzenle, sil, bağla, ilişki) | yapılır | o ucun "kayıt yok" 404'ü (CT varsayılanı) | K-VIS-6 |
| Dışa aktarım (kişi CSV / xlsx, bağ CSV, ilişki CSV, şablonun kurum sayfası) | bütün kiracı | aynı görünürlükle süzülür | K-VIS-6, OD-10 |
| Servisler arası uçlar (`lookup`, `lookup-validation`, `ship-to`) | anahtarla bütün kiracı | **değişmez** | K-VIS-6 |
| Mobil | bütün kiracı | sunucu kuralıyla kendiliğinden daralır; 404'te nötr yer tutucu | K-VIS-7 |

**Yeni kullanıcı metni.** Web Hesaplar ve Kişiler listelerinde iki bilgi şeridi (bölge ataması yok; şirket bağı yok) —
kiracı modülü kuralıyla 7 dilde (en, tr, fr, es, zh, ar, ru) (§11.1, AC-31). Sunucu yanıtındaki mesajlar geliştirici
metnidir; mobil kodları okur ve kendi metnini gösterir.

## 2. Ownership and Boundaries

**Kapsam içi uçlar (K-VIS-6).** Satır numaraları `origin/main` 0bbb6eb33'te yeniden ölçüldü.

| Uç | Kapı (değişmez) | Yer | FU02 davranışı |
|---|---|---|---|
| `GET api/crm/accounts` (liste) | `crm.account.read` | `AccountController.cs:24-43` | kapsam Mongo sorgusunda; toplamlar kapsamlı; `visibility` bloğu |
| `GET api/crm/accounts/related` (≤ 100 kurumun ilişkili kurumları) | `crm.account.read` | `AccountController.cs:58-64` | görünmeyen istek kimliği "yok" sayılır; görünmeyen ilişkili kurum satırı yok (OD-4) |
| `GET api/crm/accounts/{id}` | `crm.account.read` | `AccountController.cs:99-102` | görünmezse 404 (eksik kayıtla aynı gövde) |
| `GET api/crm/accounts/{id}/overview` | `crm.account.overview.read` | `AccountController.cs:104-107` | görünmezse 404; çocuk listesi görünürle süzülür |
| `GET api/crm/accounts/{id}/hierarchy` | `crm.account.read` | `AccountController.cs:109-112` | kök görünmezse 404; görünmeyen çocuğun dalı budanır (OD-4) |
| `GET api/crm/accounts/{accountId}/contacts`, `/related-contacts`, `/contacts/{linkId}` | `crm.account-contact.read` | `AccountContactController.cs:28`, `:34`, `:39` | kurum görünmezse 404; kişisi görünmeyen satır yok |
| `GET api/crm/contacts/{contactId}/accounts`, `/linked-accounts` | `crm.account-contact.read` | `AccountContactController.cs:65`, `:71` | kişi görünmezse 404; kurumu görünmeyen satır yok |
| `GET api/crm/accounts/{accountId}/relationships`, `/related-accounts`, `/relationships/{relationshipId}` | `crm.account-relationship.read` | `AccountRelationshipController.cs:26`, `:32`, `:37` | kaynak kurum görünmezse 404; öteki tarafı görünmeyen satır yok |
| `GET api/crm/contacts` (liste) | `crm.contact.read` | `ContactController.cs:25-37` | kapsam Mongo sorgusunda; toplamlar kapsamlı; `visibility` bloğu |
| `GET api/crm/contacts/search` | `crm.contact.read` | `ContactController.cs:39-42` | kapsamlı |
| `GET api/crm/contacts/{id}` | `crm.contact.read` | `ContactController.cs:44-47` | görünmezse 404 |
| `GET api/crm/contacts/{id}/overview` | `crm.contact.overview.read` | `ContactController.cs:49-59` | görünmezse 404; bağlı kurum ve bölge kapsaması görünür kurumlardan |
| `GET api/crm/contacts/export` (CSV ve xlsx; `includeLinks`, `includeAccounts`) | `crm.contact.export` | `ImportExportController.cs:50-84` | yalnız görünür kişiler, görünür bağlar, görünür kurum sayfası |
| `GET api/crm/contacts/import-template?format=xlsx&includeAccounts=true` | `crm.contact.import` | `ImportExportController.cs:88-104` | kurum sayfası görünürle süzülür (CT eklemesi — OD-10) |
| `GET api/crm/accounts/contact-links/export` | `crm.account-contact.read` | `ImportExportController.cs:164-167` | iki tarafı da görünür bağlar |
| `GET api/crm/accounts/relationships/export` | `crm.account-relationship.read` | `ImportExportController.cs:181-184` | iki tarafı da görünür ilişkiler |
| Yazma: `PUT`/`DELETE api/crm/accounts/{id}`, `DELETE …/bulk`, `POST`/`DELETE …/{id}/parent`, `PUT …/{id}/attributes` | mevcut anahtarlar | `AccountController.cs:130-158` | yoldaki kurum görünmezse o ucun 404'ü; toplu silmede "yok" gibi atlanır (CT varsayılanı) |
| Yazma: `POST`/`PUT`/`DELETE api/crm/accounts/{accountId}/contacts…` | `crm.account-contact.manage` | `AccountContactController.cs:44-61` | yoldaki kurum görünmezse 404 (OD-5: gövdedeki kişi denetlenmez) |
| Yazma: `POST`/`PUT`/`DELETE api/crm/accounts/{accountId}/relationships…` | `crm.account-relationship.manage` | `AccountRelationshipController.cs:42-59` | yoldaki kaynak kurum görünmezse 404 (OD-5) |
| Yazma: `PUT`/`DELETE api/crm/contacts/{id}` | `crm.contact.update` / `.delete` | `ContactController.cs:66-74` | kişi görünmezse 404 |

**Kurum dışa aktarımı yok.** CRM'de kurum listesini dışa aktaran bir uç yoktur; dışa aktarım uçları yalnız kişi, kurum-kişi
bağı ve kurum ilişkisi içindir (`ImportExportController.cs:50`, `:164`, `:181`). Kurum satırları yalnız kişi xlsx'inin ve
şablonun kurum sayfasında çıkar (`ImportExportController.cs:74`, `:98-103`) — o sayfa kapsamdadır (OD-10).

**Değişmeyen, bilinçli bırakılan uçlar:**
- `GET api/crm/accounts/filter-options` (`AccountController.cs:48-53`) — `scope = mine` varsayılanı temsilcinin
  atamalarını, atamasızken bütün kiracı seçeneklerini, `scope = all` bütün kiracıyı döndürür
  (`GetAccountFilterOptionsQuery.cs:90-112`). Yanıt kurum satırı değil, düğüm adı ve tür kodu taşır. Tutarlılık notu:
  ataması olmayan temsilci çip seçeneklerini görür ama liste boştur; çip listeyi ancak kapsam içinde daraltır (AC-11).
  Hizalama OD-6'dadır.
- `GET api/crm/visit-plan/my-accounts` — K-5 (atamasız ⇒ bütün kiracı, `GetMyAccountsQuery.cs:129-136`) aynen (K-VIS-2
  notu, OD-6). Mobil ziyaret planlamadaki "kurum ekle" akışı bu ucu kullanır (`WeekPlanningUseCase.kt:119`).
- `POST api/crm/accounts`, `POST api/crm/contacts` — oluşturma görünürlüğe bağlanmaz (OD-7).
- **Servisler arası uçlar (K-VIS-6):** `GET api/crm/accounts/lookup` (`AccountController.cs:69-79`),
  `GET …/{accountId}/lookup-validation` (`:83-87`), `GET …/{accountId}/ship-to` (`:93-97`) — Treasury, Inventory
  (`CrmAccountLookupHttpReader.cs:117`), SupplyChain sözleşmeleri; FU02 bu üç ucun handler'larına ve depo okumalarına
  DOKUNMAZ (AC-13).

**Kapsam dışı — bilinen yan kapılar (sonraki FU, §20):** izin / tercih uçları (`crm.territory.read` yedeği), segment ve
kampanya hedefleri, kişi uygunluğu (`ContactAvailabilityController.cs:42-94`, `ContactContractController.cs:25`), bölge
hazırlığı, bölge modelinin kurum atamaları ve `accounts/{id}/territory-assignments` / `territory-coverage-summary`
(`AccountController.cs:114-123`, `crm.territory.model.read`), ziyaret QR, rota önizlemesi,
`visit-plan/my-accounts/{id}/doctors` bölge dışı işareti, ön sipariş oluşturmada eczane denetimi, kişi içe aktarımının
önizlemesi (`ImportExportController.cs:113-128` — eşleşen kaydın varlığını maskeli adla söyler; içe aktarım operatör
işidir, temsilcide `crm.contact.import` yok) ve JSON / bağ / ilişki içe aktarımları (`:39`, `:159`, `:176`).

**Kapsam dışı (genel):** Gateway / `ocelot.json` (§15); MOD-0151 atama kuralları; MDM ve Platform kodu (yalnız mevcut
uçları okur); `.antigravity/**`, `_Layout.cshtml`, Archive, başka domain'ler.

**SoR sınırı.** Kurum, kişi, bağ ve ilişki CRM'dedir (MOD-0149 / MOD-0150); bölge ataması MOD-0151'de; koltuk Platform'da;
tüzel kişilik ağacı MDM'de (MOD-0220). FU02 hiçbirini yazmaz; yalnız okur ve süzer.

## 3. Owned Objects

### 3.1 Görünürlük çözücüsü

Yeni klasör `services/Diten.CrmService/src/Diten.CrmService.Application/Features/Account/Visibility/`. Şablon
`DoctorInsightsVisibility` (`DoctorInsightsVisibility.cs:72-137`: `ScopeAsync` `:96-105`, `ContactIdsAsync`
`:107-118`, `CanSeeAsync` `:120-136`) ve `TeamScopeResolver` (`:16-45`); kod kopyalanmaz, aynı yardımcılar çağrılır.

- `AccountVisibilityPermissions` — `AccountReadAll = "crm.account.read-all"`, `ContactReadAll = "crm.contact.read-all"`.
- `AccountRowScope` (kayıt) — `IReadOnlySet<Guid> TerritoryAccountIds` (bölge kısmı), `IReadOnlyList<string>
  AccountCountries` (yalnız `crm.account.read-all` ile dolu; normalleştirilmiş, büyük harf), `IReadOnlyList<string>
  ContactCountries` (yalnız `crm.contact.read-all` ile dolu), `string TerritoryStatus` (`assigned` | `unassigned`),
  `bool AccountTenantWide` / `bool ContactTenantWide` (OD-1: ilgili read-all var ama şirket kaydı yok → o liste kiracı
  geneli), `string CompanyScope` (`none` | `resolved` | `tenant_wide`). `IsEmptyForAccounts` / `IsEmptyForContacts`.
- `IAccountVisibility` + `AccountVisibility` (sealed) — tek giriş noktası:
  - `Task<VisibilityOutcome> ScopeAsync(Guid tenantId, CancellationToken ct)` → kapsam ya da 503
    (`crm_visibility_company_unavailable`). Bölge kısmı: `TeamScopeResolver.CurrentAsync` +
    `RepTerritoryCoverage.CoveredNodesAsync` (`RepTerritoryCoverage.cs:39-54`; exact ⇒ düğüm, subtree ⇒ düğüm + etkin
    alt düğümler — K-VIS-1, K-VIS-3) + `AccountCurrentCoverageResolver.ResolveCoveredAccountIdsByNodesAsync`
    (`AccountCurrentCoverageResolver.cs:56`). Şirket kısmı: yalnız çağıran bir read-all anahtarı taşıyorsa §3.5 okunur.
    Bir istekte bir kez hesaplanır (istek kapsamlı önbellek; istekler arası önbellek YOK).
  - `Task<bool> CanSeeAccountAsync(Guid tenantId, AccountRowScope scope, Account account, CancellationToken ct)` —
    bölge kümesinde ya da `CountryCodes.Normalize(account.CountryRef)` ∈ `AccountCountries`.
  - `Task<IReadOnlySet<Guid>> VisibleAccountIdsAsync(Guid tenantId, AccountRowScope scope, IReadOnlyCollection<Guid>
    candidates, CancellationToken ct)` — projeksiyonlar ve toplu uçlar için.
  - `Task<IReadOnlySet<Guid>> ContactIdsAsync(Guid tenantId, AccountRowScope scope, CancellationToken ct)` — görünür
    kurumlara **etkin** bağlı kişiler (`RelationshipLifecycle.IsActiveLink`, `RelationshipLifecycle.cs:35`; kişi kuralı
    kendi ülke kümesini kullanır: bölge kurumları ∪ `ContactCountries`'teki kurumlar).
  - `Task<bool> CanSeeContactAsync(Guid tenantId, AccountRowScope scope, Guid contactId, CancellationToken ct)`.
- `CountryCodes` (statik) — §4.2 normalleştirmesi; tek kopya.
- `ICompanyCountryReader` (Application portu) — §3.5.
- `AccountVisibilityErrors` — `CompanyUnavailable = "crm_visibility_company_unavailable"`.
- DI: `services/Diten.CrmService/src/Diten.CrmService.Application/DependencyInjection.cs`'e (`:145`, `:147`
  `TeamScopeResolver` / `DoctorInsightsVisibility` kayıtlarının yanına) `AddScoped<IAccountVisibility, AccountVisibility>()`.

### 3.2 Hesap ve kişi okuma uçlarında kapsam

Değişen okuma handler'ları (sorgular aynen; yalnız handler `IAccountVisibility` alır):

| Handler | Dosya | Değişiklik |
|---|---|---|
| `GetAccountListHandler` | `Features/Account/Handlers/QueryHandlers/GetAccountListHandler.cs` | kapsam repo sorgusuna (§4.3); çipler ve `hasActiveContacts` kapsamın İÇİNDE AND (`:62-77`); `Visibility` dolu |
| `GetAccountByIdHandler`, `GetAccountOverviewHandler`, `GetAccountHierarchyHandler` | aynı klasör | görünmezse handler'ın kendi 404'ü (`GetAccountByIdHandler.cs:38`, `GetAccountOverviewHandler.cs:38`, `GetAccountHierarchyHandler.cs:32`); 360 çocukları süzülür; hiyerarşi dalı budanır |
| `ListRelatedAccountsBulkQueryHandler` | `Features/AccountRelationship/Queries/ListRelatedAccountsBulkQuery.cs:38` | görünmeyen istek kimliği eksik gibi; görünmeyen ilişkili kurum yok |
| `ListContactsForAccountHandler`, `ListAccountsForContactHandler`, `GetAccountContactLinkByIdHandler` | `Features/AccountContact/Handlers/AccountContactQueryHandlers.cs:9`, `:68`, `:111` | yol kaydı görünmezse 404; öteki tarafı görünmeyen satır yok |
| `ListRelationshipsForAccountHandler`, `GetAccountRelationshipByIdHandler` | `Features/AccountRelationship/Handlers/AccountRelationshipQueryHandlers.cs:10`, `:67` | aynı |
| `ListContactsHandler`, `SearchContactsHandler`, `GetContactByIdHandler`, `GetContactOverviewHandler` | `Features/Contact/Handlers/QueryHandlers/ContactQueryHandlers.cs:151`, `:261`, `:13`, `:46` | liste ve arama kapsamlı (§4.3); ayrıntı 404 (`:36`, `:86`); 360'ın bağlı kurumları ve bölge kapsaması görünür kurumlardan (`:98`, `:133`); listenin bölge sütunu görünür kurumlardan (`:223`) |
| `ExportContactsHandler`, `ExportContactsWorkbookHandler`, `BuildContactTemplateWorkbookHandler` | `Features/ImportExport/Handlers/ContactImportExportHandlers.cs:175`, `ContactWorkbookHandlers.cs:111`, `:60` | kişi, bağ ve kurum sayfası görünürle süzülür (`ContactImportExportHandlers.cs:195`; `ContactWorkbookHandlers.cs:40`, `:150`, `:171`, `:232`) |
| `ExportAccountContactsHandler`, `ExportAccountRelationshipsHandler` | `AccountContactImportExportHandlers.cs:173`, `AccountRelationshipImportExportHandlers.cs:167` | iki tarafı görünür satırlar (`:193`, `:187`) |

### 3.3 Yazma uçlarında 404 kapısı (K-VIS-6 CT varsayılanı)

Komut kayıtları (`record`) DEĞİŞMEZ; denetim beyanları aynen. Handler'ın mevcut "kayıt yüklendi mi" adımı görünürlüğü de
sorar: `if (account is null || !await _visibility.CanSeeAccountAsync(...)) return <handler'ın bugünkü 404'ü>`. Böylece
görünmeyen kayıt, aynı ucun eksik kayıt yanıtını bayt bayt aynı verir (AC-26) ve hiçbir yazım ya da denetim kaydı
oluşmaz (ortak iletici yalnız başarılı komutu yazar).

| Komut (handler) | Yoldaki kayıt |
|---|---|
| `UpdateAccountCommand` (`UpdateAccountHandler.cs`), `DeleteAccountCommand` (`DeleteAccountHandler.cs:32`), `LinkParentAccountCommand` (`LinkParentAccountHandler.cs:37`), `UnlinkParentAccountCommand` (`UnlinkParentAccountHandler.cs:32`), `UpsertAccountAttributeCommand` (`UpsertAccountAttributeHandler.cs`) | `{id}` kurumu |
| `BulkDeleteAccountCommand` (`BulkDeleteAccountHandler.cs:30-44`) | her kimlik; görünmeyen, eksik gibi atlanır (`continue`), sayıya girmez |
| `LinkContactToAccountCommand`, `UpdateAccountContactLinkCommand`, `DeleteAccountContactLinkCommand` (`AccountContactCommandHandlers.cs:102`, `:206`, `:291`) | `{accountId}` kurumu (OD-5) |
| `CreateAccountRelationshipCommand`, `UpdateAccountRelationshipCommand`, `DeleteAccountRelationshipCommand` (`AccountRelationshipCommandHandlers.cs:40`, `:147`, `:226`) | `{accountId}` kaynak kurumu (OD-5) |
| `UpdateContactCommand`, `DeleteContactCommand` (`UpdateContactHandler.cs`, `DeleteContactHandler.cs`) | `{id}` kişisi |

### 3.4 Tümünü okuma izinleri (K-VIS-4)

- **Auth (XMC-001, OD-11):** `services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/DataSeeder.cs`'e iki
  katalog satırı, mevcut `crm.account.read` (`:521`) ve `crm.contact.read` (`:533`) satırlarının yanına, aynı modül
  kodlarıyla (`crm-account`, `crm-contact`), İngilizce açıklama ve "explicit grant only; never granted automatically"
  ibaresiyle (emsal `:617`). `ExplicitGrantOnlyPermissions.cs`'e iki sabit (`AccountReadAll`, `ContactReadAll`) ve
  `Keys` kümesine ekleme (`:124-130`; emsal `:73`, `:79`, `:87`).
- **Platform manifest:** `CrmManifestProvider.cs` `ACCOUNTS` sayfasına (`:102-106`) `new ModuleManifestAction("READ_ALL",
  "Read All Accounts (Company Countries)", "crm.account.read-all", "Toolbar", 30, false, true, false)`, `CONTACTS`
  sayfasına (`:107-113`) `crm.contact.read-all` için eşi (sıra 50). Emsal `:193` (`crm.visit-plan.read-all`).
- **Operatör betiği:** yeni `scripts/rbac/grant_crm_account_contact_read_all.py` — `grant_visit_planning_read_all_97c5.py`
  kalıbı (GUID alt tür 4, tarih alanları yerel bir satırdan aynen kopya, rol ve izin oluşturmaz, tekrar çalıştırılabilir,
  işaret `manual-grant-crm-account-contact-read-all`, geri alma komutu belgede) ama **kiracı kimliği parametre**
  (`--tenant <guid>` zorunlu; o betiğin `:31`'deki sabit kiracı kimliği kalıbı ALINMAZ), `--role` zorunlu, `--keys`
  (varsayılan ikisi), `--apply` olmadan kuru çalıştırma. Rolde `mdm.legal-entities.read` yoksa uyarı basar, vermez
  (OD-13). Depoda kiracı kimliği yok (AC-16).
- **MDM okuma izni ön koşuldur.** CRM, MDM'yi çağıranın kendi token'ıyla çağırır (servis kimliği yok; `LegalEntitiesController.cs:26-28`
  `mdm.legal-entities.read` ister). Bu yüzden read-all verilen her rol `mdm.legal-entities.read`'i de taşımalıdır; yoksa
  o kullanıcı her listede 503 alır (OD-13). Hibe sırası: önce `mdm.legal-entities.read`, sonra read-all; ikisi de canlı
  dağıtımdan önce. Betik bu durumu kuru çalıştırmada rol rol listeler.

### 3.5 Şirket ağacı ve ülke kümesi (K-VIS-5)

- Port `ICompanyCountryReader.ReadAsync(Guid callerId, CancellationToken ct)` →
  `CompanyCountries(Outcome, IReadOnlyList<string> Countries)`; `Outcome` = `Resolved` | `NoCompany` | `Unavailable`.
- Uygulama `services/Diten.CrmService/src/Diten.CrmService.Infrastructure/Account/MdmCompanyCountryReader.cs` (yeni):
  1. Koltuk: mevcut `IOrganizationSeatReader.GetAsync(callerId)` (`VisitEvidenceLayers.cs:76-83`); kendi koltuğu
     anahtarsızdır (`OrganizationSeatsController.cs:12-15`). `Available = false` → `Unavailable`;
     `Primary?.LegalEntityId` yok / boş → `NoCompany` (OD-1: kiracı geneli). Ön siparişteki sıra
     (`PreOrderContext.cs:143-176`).
  2. Tüzel kişilikler: MDM `GET api/legal-entities` (Gateway üzerinden, çağıranın token'ıyla —
     `LegalEntitiesController.cs:26-28`; kiracının silinmemiş bütün kayıtları, `GetLegalEntitiesHandler.cs:18`),
     `MdmPreOrderDirectory` HTTP kalıbı (`PreOrderClients.cs:24-66`; 10 sn zaman aşımı). 2xx dışı (403 dahil — OD-13),
     zaman aşımı, ayrıştırılamayan gövde → `Unavailable`.
  3. Ağaç: koltuk tüzel kişiliği + `parentLegalEntityId` ile ona bağlanan bütün torunlar (çok düzey; ziyaret kümesiyle
     döngü korumalı — AC-25). Koltuk tüzel kişiliği listede yoksa → `NoCompany` (OD-1). Durum süzgeci yok (OD-8).
  4. Ülkeler: her düğümün `countryCode`'u `CountryCodes.Normalize`'dan geçer; geçmeyen atlanır; küme boşsa → `NoCompany` (OD-1).
- **`NoCompany` ≠ `Unavailable` (OD-1, sahip kararı 2026-12-15).** `NoCompany` = soru cevaplandı, kayıt yok (koltuk yok,
  koltukta tüzel kişilik yok, tüzel kişilik MDM listesinde yok, ağaçta geçerli ülke yok) → o read-all anahtarının listesi
  **kiracı geneli** (`companyScope = tenant_wide`). `Unavailable` = soru cevaplanamadı (Platform `Available = false`, MDM
  2xx dışı / 403 / zaman aşımı / ayrıştırılamayan gövde) → **503**; kiracı geneline asla düşülmez (AC-22, S-12).
- Rep yolu bu portu ÇAĞIRMAZ: çağıranda read-all anahtarı yoksa Platform / MDM'ye istek gitmez (AC-5, S-14).

### 3.6 Liste yanıtına görünürlük bloğu

`PagedResult<T>` (`AccountModels.cs:5`) sonuna eklemeli, isteğe bağlı parametre: `ListVisibilityDto? Visibility = null`.
Bugün yalnız iki kullanıcısı var (`GetAccountListHandler`, `ListContactsHandler`), ikisi de doldurur. Alanlar §4.4.

## 4. Entity Fields

### 4.1 Görünürlük kuralı (karar tablosu)

Çağıran = token'daki kullanıcı (`ICallerScope.CallerResourceId`, `ICallerScope.cs:14`). Kiracı süzgeci her sorguda önce
gelir; başka kiracının kaydı bugünkü gibi 404'tür.

| Çağıran | Kurum görünür mü? | Kişi görünür mü? |
|---|---|---|
| kimliksiz (`CallerResourceId` yok) ve read-all yok | hayır | hayır |
| güncel bölge ataması var | güncel kapsaması atamaların kapsadığı düğümlerden birinde olan kurum (exact ⇒ düğüm; subtree ⇒ düğüm + etkin alt düğümler; atama ve model kapıları `RepTerritoryCoverage.cs:16-36`) | o kurumlardan birine **etkin** bağı olan kişi |
| güncel ataması yok, read-all yok | hiçbiri (K-VIS-2) | hiçbiri |
| `crm.account.read-all` | + `Normalize(CountryRef)` ∈ şirket ağacının ülkeleri olan kurum | (değişmez — kişi kuralı kendi anahtarına bakar) |
| `crm.contact.read-all` | (değişmez) | + `Normalize(CountryRef)` ∈ şirket ağacının ülkeleri olan bir kuruma etkin bağlı kişi |
| read-all + bölge ataması | birleşim (K-VIS-5) | birleşim |
| read-all, koltuk / tüzel kişilik / ülke kaydı yok (`NoCompany`) | **bütün kiracı** (OD-1, sahip kararı 2026-12-15); `companyScope = tenant_wide` | aynı (kendi anahtarıyla) |
| read-all, Platform ya da MDM sorulamadı | **503** `crm_visibility_company_unavailable` — liste ve ayrıntı; kiracı geneline düşülmez | aynı |
| `CountryRef`'i boş ya da tanınmayan kurum (§4.2) | **her read-all sahibine** (`resolved` ya da `tenant_wide`) görünür (OD-2, sahip kararı 2026-12-15); read-all'u olmayana yalnız bölge kapsamıyla | read-all kişi sahibine: böyle bir kuruma etkin bağlı kişi görünür |
| hiçbir kuruma etkin bağı olmayan kişi | — | kimseye (OD-3) |

**Eksik veri kararı — OD-1 ve OD-2 (sahip kararı, Beste, 2026-12-15).** Sahip iki soruyu da "görsün" diye cevapladı:
"görev yeri tanımlı olmayan ama tümünü görme izni olan kullanıcı tüm kiracıyı görsün"; "ülkesi boş müşterileri tümünü
görme yetkisi olanlar görsün". Bu karar K-VIS-5'in "koltuk / tüzel kişilik yoksa görünür kayıt yok" cümlesini değiştirir
(karar kaydı, "Karar — OD-1 / OD-2").

| Durum | Sonuç |
|---|---|
| OD-1: read-all sahibinin birincil koltuğu / koltukta tüzel kişiliği / ağaçta geçerli ülkesi yok | o anahtarın listesi ve ayrıntısı **kiracı geneli** (FU02 öncesi satırlarla aynı); `companyScope = tenant_wide`; Web'de `VisibilityTenantWide` şeridi |
| OD-2: `CountryRef`'i boş ya da tanınmayan kurum (§4.2) | her read-all sahibine görünür (`resolved` kapsamda ayrı bir dal); read-all'u olmayana yalnız bölge kapsamıyla |

**Sahibin kabul ettiği risk (2026-12-15).** Eksik veri erişimi genişletir: Platform'da koltuğu silinmiş ya da hiç girilmemiş
bir read-all sahibi UZ dahil bütün şirketleri görür; ülkesi boş ya da hatalı yazılmış bir kurum (ör. UZ'deki) her şirketin
read-all sahibine açılır. Azaltım: E-0 (§17.3) koltuksuz read-all sahiplerini ve tanınmayan ülkeli kurum sayısını dağıtımdan
önce sahibe raporlar; koltuk ve ülke verisinin tamamlanması kiracı yöneticisinindir (§18); Web şeridi kiracı geneli
gördüğünü kullanıcıya söyler (`VisibilityTenantWide`).

**Değişmeyen:** read-all sahibi için Platform ya da MDM **sorulamazsa** (5xx, zaman aşımı, 403,
ayrıştırılamayan gövde, `Available = false`) cevap 503 `crm_visibility_company_unavailable`'dır; kiracı geneline asla
düşülmez (AC-22, S-12). "Kayıt yok" ile "sorulamadı" ayrı durumlardır: OD-1 yalnız birincisini kapsar.

### 4.2 Ülke kodu normalleştirmesi

**Ölçülen sözlük farkı.** `Account.CountryRef` serbest metindir (`Account.cs:27`); oluşturma ve güncelleme yalnız kırpar
(`CreateAccountHandler.cs:108`, `UpdateAccountHandler.cs:70`); hesap doğrulayıcılarında ülke kuralı yok
(`Features/Account/Validators/` — `git grep Country` boş). Web formunun seçenekleri kiracının `country` setinden gelir
(`frontend/Diten.Web/Controllers/CRM/AccountsController.cs:56`, `:533`); CT'nin yerel ölçümünde (2026-08-28, depoda
kayıt yok) bu set küçük harfli ISO-2 kodları + `other` taşıyordu, Global `COUNTRY_CODES` seti ise büyük harfli. Testler
iki biçimi de yazar (`ContactLocationPiiHardeningTests.cs:221` `"TR"`, `ContactWorkbookImportTests.cs:591` `"us"`,
`AccountShipToApiTests.cs:310` `" tr "`). `LegalEntity.CountryCode` zorunlu, en çok 3 karakter, yalnız kırpılır
(`LegalEntity.cs:27`, `LegalEntityWriteRequestValidator.cs:25`, `LegalEntityModels.cs:181`); ön siparişin MDM okuyucusu
onu büyük harfe çevirir (`PreOrderClients.cs:65`).

**Kural (`CountryCodes.Normalize`).** `Trim()` → `ToUpperInvariant()` → yalnız `^[A-Z]{2}$` kabul; değilse `null`
(eşleşmez). `other`, `AZE`, `Azerbaijan`, boş → `null`. İki taraf da aynı işlevden geçer.

**Mongo'da eşleşme.** Saklanan değer değiştirilmez (göç yok). Saklanan `CountryRef` iki sınıfa ayrılır:
- **Kanonik:** tam olarak `^[A-Z]{2}$` ya da `^[a-z]{2}$` (boşluksuz). Sorgu her şirket ülkesi için iki biçimi arar:
  `CountryRef $in ["AZ", "az", "TR", "tr", …]` (yeni indeksle).
- **Tanınmayan (OD-2):** kanonik olmayan her değer — alan yok, `null`, boş, boşluklu (`" tr "`), karışık harf (`"Az"`),
  2 harf dışı (`"AZE"`, `"other"`, `"Azerbaijan"`). Dal: `{ CountryRef: { $not: /^([A-Z]{2}|[a-z]{2})$/ } }` (alanı
  olmayanı ve `null`'u da yakalar). Bu kurumlar her `resolved` read-all sahibine görünür.

Kanonik ama şirket ağacında olmayan kod (`"UZ"`, var olmayan `"XX"`) read-all'a görünmez. Bellek içi `CanSeeAccountAsync`
aynı iki sınıfı `CountryCodes.IsCanonicalStored` ile ayırır — liste ve ayrıntı aynı kararı verir (AC-19). E-0 tanınmayan
değerleri sayar ve veri sahibine normal düzenleme / içe aktarma ile düzeltilmek üzere listeler (FU02 veri yazmaz).

### 4.3 Mongo sorgusu ve toplamlar ile indeks

- **Kurumlar.** `IAccountRepository`'e yeni ek parametreli `ListAsync` aşırı yüklemesi: mevcut imza
  (`IAccountRepository.cs:46-53`) + `AccountRowFilter rowFilter` (`Ids`, `CountryVariants`). Mongo uygulaması
  (`AccountRepository.cs:90-157`) süzgeci kiracı süzgecinin hemen ardına ekler:
  `{ $or: [ { _id: { $in: Ids } }, { CountryRef: { $in: CountryVariants } }, <tanınmayan dalı §4.2> ] }` (ülke ve
  tanınmayan dalı yalnız `resolved` read-all ile yazılır; boş dal yazılmaz; hiç dal yoksa sorgu atılmaz — sıfır satır,
  `UnfilteredTotal = 0`). `tenant_wide` kapsamda satır süzgeci yazılmaz (yalnız kiracı süzgeci — FU02 öncesi sorgu). Arama, çipler, `hasActiveContacts` dışlaması ve sıralama bu süzgecin
  İÇİNDE AND olur. **`UnfilteredTotal` kapsamlı sayıdır** (kiracı + satır süzgeci; arama ve çipler hariç). Bugün depo, kimlik kapsamı
  boş olsa bile kiracının bütün kurum sayısını döndürür (`AccountRepository.cs:101-107` kısa devresi "UnfilteredTotal still
  reports tenant-wide"; `:145-149`). Bu, satır görünürlüğü altında kiracı büyüklüğünü sızdırır: bu uçlarda kullanılmaz; aksi halde Web "43 374 kayıttan süzüldü" der
  (`wwwroot/assets/js/CRM/Accounts/index.js:631`, `Contacts/index.js:709`). Arayüz varsayılanı `NotSupportedException`
  atar (dışlama emsali `IAccountRepository.cs:51-53`).
- **Bölge dalı** bugünkü Bölge Düğümü çipinin sorgu biçimiyle aynıdır (`AccountRepository.cs:108-111` `_id $in`) — 43 K
  satırlık tabloda bugün kullanılan şekil.
- **Ülke dalı** için yeni indeks `ix_accounts_tenant_country` = `{ TenantId: 1, CountryRef: 1 }`, mevcut hesap
  indekslerinin yanına (`services/Diten.CrmService/src/Diten.CrmService.Persistence/DependencyInjection.cs:1604-1622`).
- **Kişiler.** `IContactRepository`'e ek parametreli `ListAsync` (`IContactRepository.cs:18-20` + `IReadOnlyCollection<Guid>
  contactIdScope`): `_id $in` kiracı süzgecine AND; boş küme → sorgu yok. Aynı `UnfilteredTotal` kuralı.
- **read-all kişi kümesi** için yeni projeksiyon `IAccountRepository.ListIdsByCountryVariantsAsync(tenantId, variants)`
  (yalnız `_id`, yeni indeksten), ardından bağlar `IAccountContactLinkRepository.ListByAccountIdsAsync` ile
  (`ix_account_contact_links_tenant_account`).
- **Sonradan süzme YASAK:** sayfa Mongo'dan döndükten sonra satır atmak toplamı ve sayfalamayı bozar (S-5).
- **Başarım (OD-9, CT varsayılanı).** Kanıt: yerel 97c5 verisinde temsilci, ekip lideri (ülke alt ağacı) ve read-all
  sahibi için ilk sayfa p95 ≤ 1,5 sn (20 ardışık çağrı), `explain("executionStats")` her dalda `IXSCAN`, `COLLSCAN` yok.
  Bilinen risk: ekip liderinin ülke alt ağacı tüm kurumları kapsarsa `$in` kümesi 43 K kimliğe çıkar (≈ 1 MB sorgu
  gövdesi) ve kişi kümesi daha büyüktür; eşik tutmazsa DL-1 durur ve CT'ye bildirilir (kendiliğinden önbellek eklenmez).

### 4.4 Liste yanıtının visibility alanı

`GET api/crm/accounts` ve `GET api/crm/contacts` → `data.visibility` (eklemeli; öteki alanlar aynen):

| Alan | Tür | Anlam |
|---|---|---|
| `territoryStatus` | `assigned` \| `unassigned` | çağıranın güncel bölge ataması var mı (my-accounts `territoryStatus` ile aynı değerler — `GetMyAccountsQuery.cs:44-48`) |
| `companyScope` | `none` \| `resolved` \| `tenant_wide` | `none` = o listenin read-all anahtarı yok; `resolved` = şirket ülkeleri (+ tanınmayan ülkeli kurumlar, OD-2) uygulandı; `tenant_wide` = anahtar var ama koltuk / tüzel kişilik / ülke kaydı yok, bütün kiracı (OD-1) |
| `countries` | dizi (büyük harf ISO-2) | yalnız `resolved` iken; uygulanan ülkeler |

503 yanıtında `visibility` yoktur (`data: null`).

## 5. Repo Scope

**DL-1 — bölge görünürlüğü ve okuma uçları (çekirdek)**
- Yeni `services/Diten.CrmService/src/Diten.CrmService.Application/Features/Account/Visibility/` (çözücü, kayıtlar,
  `CountryCodes`, izin ve hata sabitleri; şirket kısmı DL-2'ye kadar `none`).
- `services/Diten.CrmService/src/Diten.CrmService.Application/DependencyInjection.cs` (tek kayıt satırı).
- `Features/Account/AccountModels.cs` (`PagedResult` eki + `ListVisibilityDto`).
- §3.2 tablosundaki okuma handler'ları (dışa aktarım handler'ları hariç — DL-3).
- `services/Diten.CrmService/src/Diten.CrmService.Domain/Repositories/IAccountRepository.cs`,
  `IContactRepository.cs` (ek aşırı yüklemeler, arayüz varsayılanları) ve
  `services/Diten.CrmService/src/Diten.CrmService.Persistence/Repositories/AccountRepository.cs`, `ContactRepository.cs`.
- Testlerde aşırı yüklemeyi uygulaması gereken sahte depolar (yalnız yeni üye; iddia değişmez).

**DL-2 — read-all ve şirket ağacı**
- `services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/DataSeeder.cs` (iki satır) ve
  `services/Diten.AuthService/src/Diten.AuthService.Domain/Authorization/ExplicitGrantOnlyPermissions.cs` — OD-11 izni gelmeden dokunulmaz.
- `services/Diten.Platform/src/Diten.Platform.Application/Features/Crm/SelfRegistration/CrmManifestProvider.cs` (iki eylem).
- Yeni `services/Diten.CrmService/src/Diten.CrmService.Infrastructure/Account/MdmCompanyCountryReader.cs` ve
  `services/Diten.CrmService/src/Diten.CrmService.Infrastructure/DependencyInjection.cs`'te HttpClient kaydı (ön sipariş
  MDM istemcisinin kaydı kalıbı).
- `services/Diten.CrmService/src/Diten.CrmService.Persistence/DependencyInjection.cs` (yeni indeks) ve
  `AccountRepository.cs` (`ListIdsByCountryVariantsAsync`).
- Yeni `scripts/rbac/grant_crm_account_contact_read_all.py` (+ `scripts/tests/` altında betik testi).

**DL-3 — yazma 404'ü ve dışa aktarım**
- §3.3 tablosundaki yazma handler'ları (yalnız yükleme adımındaki koşul).
- §3.2 tablosundaki dışa aktarım handler'ları.

**DL-4 — Web ve yerelleştirme**
- `frontend/Diten.Web/wwwroot/assets/js/CRM/Accounts/index.js`, `frontend/Diten.Web/wwwroot/assets/js/CRM/Contacts/index.js`
  (yanıttaki `visibility`'yi okuyup şeridi gösterir).
- `frontend/Diten.Web/Views/CRM/Accounts/Index.cshtml`, `_IndexL10n.cshtml`; `frontend/Diten.Web/Views/CRM/Contacts/Index.cshtml`,
  `_IndexL10n.cshtml` (şerit yeri ve metin köprüsü).
- `frontend/Diten.Web/Resources/Views/CRM/Accounts/AccountIndex.{en,tr,fr,es,zh,ar,ru}.resx` ve
  `frontend/Diten.Web/Resources/Views/CRM/Contacts/ContactIndex.{en,tr,fr,es,zh,ar,ru}.resx` (nötr dosya yok).
- Yeni mobil not `execution/domains/commercial-suite/work-packs/mobile/2026-12-12-account-contact-visibility/MOBILE-NOTE-MOD-0149-FU02-row-visibility.md`
  (bu paketle birlikte yazıldı; kod değil).

**Testler:** yeni `services/Diten.CrmService/tests/Diten.CrmService.Application.Tests/AccountVisibility/` (dosyalar §17.1);
`services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Authorization/AccountContactReadAllPermissionSeedTests.cs`
(emsal `DoctorInsightsPermissionSeedTests.cs`); Platform manifest testi; `frontend/Diten.Web.Tests/` altında iki Web testi.

## 6. Protected Paths

- `.antigravity/**` (kullanıcı onayı).
- `gateway/Diten.ApiGateway/**/ocelot.json` (yalnız integration-agent; bu FU rota gerektirmez, §15).
- Servisler arası uçların handler'ları ve depo okumaları: `GetAccountLookupValidationHandler.cs`,
  `SearchAccountLookupHandler.cs`, `GetAccountShipToHandler.cs`, `IAccountRepository.SearchLookupAsync` ve
  `docs/analysis/contracts/crm-account-lookup.md` — değişmez (K-VIS-6).
- `GetMyAccountsQuery.cs`, `GetAccountFilterOptionsQuery.cs`, `RepTerritoryCoverage.cs`, `AccountCurrentCoverageResolver.cs`,
  `DoctorInsightsVisibility.cs` — değişmez (çağrılır, kopyalanmaz).
- Komut kayıtları (`Features/*/Commands/*.cs`) ve denetim beyanları — değişmez (§21).
- `IAccountRepository.ListAsync`'in MEVCUT iki imzası ve davranışı (servisler ve öteki özellikler kullanıyor:
  `ListByIdsAsync` `:17-27`, MOD-0168 seçicileri, segment / kampanya) — yalnız yeni aşırı yükleme eklenir.
- MDM (`services/Diten.MdmService/**`), Platform koltuk kodu (`OrganizationSeatsController.cs` ve okuyucusu) — değişmez.
- AuthService'te §5 DL-2'deki iki dosyanın DIŞI; OD-11 izni gelene kadar o ikisi de.
- `frontend/Diten.Web/Views/CRM/Accounts/_Form.cshtml`, `Details.cshtml`, `Contacts/_Form.cshtml`, `Details.cshtml` — değişmez.
- MOD-0151, MOD-0168, MOD-0155 dosyaları (XMC-001); `_Layout.cshtml`, Archive.

## 7. Dependencies

| Bağımlılık | Ne için | Durum |
|---|---|---|
| `RepTerritoryCoverage.CurrentAssignmentsAsync` / `CoveredNodesAsync` (`RepTerritoryCoverage.cs:16-54`) | bölge kısmı (K-VIS-1, K-VIS-3) | var (main) |
| `AccountCurrentCoverageResolver.ResolveCoveredAccountIdsByNodesAsync` / `ResolveAsync` | kapsanan kurumlar | var (main) |
| `TeamScopeResolver` (`DoctorInsightsVisibility.cs:16-45`) | güncel atamalar | var (main; DI `Application/DependencyInjection.cs:145`) |
| `RelationshipLifecycle.IsActiveLink` (`RelationshipLifecycle.cs:35`) | etkin bağ | var (main) |
| `IOrganizationSeatReader` (`VisitEvidenceLayers.cs:76-83`) ve Platform `seats/{userId}` (kendi koltuğu anahtarsız) | koltuk → tüzel kişilik | var (main) |
| MDM `GET api/legal-entities` (`LegalEntitiesController.cs:26-28`) + `mdm.legal-entities.read` çağıranda | şirket ağacı | uç var; anahtar read-all rollerinde **elle verilmeli** (OD-13; emsal F-MDM-PERM, `MOD-0165-FU07-cycle-period-scope-enrichment.md:105`) |
| AuthService katalog + açık-hibe listesi | iki anahtar | **XMC-001 Auth sahibi izni bekleniyor (OD-11)** |
| Platform `CrmManifestProvider` | anahtarların rol ekranında görünmesi | var; iki satır eklenir |
| MOD-0168-FU01 seçici uçları (`pickers/pharmacies`, `pickers/depots`) | mobil ön sipariş akışının `api/crm/accounts` geri düşüşünden kurtulması | **paket aşamasında, main'de kod yok** (`git grep "pickers/"` boş). Dağıtım sırası OD-12 |
| CRM merkezi denetim iletici (`crm-merkezi-iletim`, yol b — `tests/architecture/audit-ledger/Diten.CrmService.md:18`) | `UpdateAccountCommand` denetimi (değişmez) | var |
| Gerçek Mongo test düzeni (`DisposableCrmMongod`, `AccountLookupMongoFixture`) | depo süzgeci ve `explain` testleri | var (main) |

## 8. Runtime Constraints

- **Port ve çağrı yolu.** CRM Service 5061, Platform Service 5057, MDM 5059 (`AGENTS.md` §3); CRM, Platform ve MDM'yi
  Gateway (5000) üzerinden çağıranın token'ıyla okur (ön sipariş istemcisi kalıbı). Web ve mobil Gateway üzerinden gelir.
- **Kiracı.** Her depo sorgusu `TenantId` ile başlar; başka kiracının kaydı bugünkü gibi 404 (AC-9). Platform ve MDM
  okumaları çağıranın kiracısındadır. Sabit ya da varsayılan kiracı yok; betik kiracıyı parametre alır.
- **Fail-closed.** Kapsam hesaplanamıyorsa (read-all sahibi ve Platform / MDM sorulamadı) 503; kiracı geneline asla
  düşülmez (S-12). read-all anahtarı olmayan çağıranın yolu Platform / MDM'ye bağımlı değildir.
- **404 eşitliği.** Görünmeyen kayıt, aynı ucun eksik kayıt yanıtıyla aynı durum kodunu ve gövdeyi döner (varlık
  sızdırmaz); 403 kullanılmaz (403 izin anahtarı eksikliğidir — MOD-0149-FU01 G8).
- **Soft delete.** Değişmez; silinmiş kayıt bugünkü gibi yok sayılır.
- **Hata sırası.** CRM genel sırası `[mesaj, kod]`: `["The company scope (Platform seat / MDM legal entities) could not be
  asked; try again.", "crm_visibility_company_unavailable"]`, 503.
- **GlobalEntity yok.**

## 9. Layout & Shell Contract

- `shell: tenant`. Dokunulan görünümler `frontend/Diten.Web/Views/CRM/Accounts/Index.cshtml` ve
  `frontend/Diten.Web/Views/CRM/Contacts/Index.cshtml`; ikisinde de `Layout = "_LayoutTenantShell";` bugün AÇIKÇA
  yazılı (`Index.cshtml:8`) ve öyle kalır (AC-33). Yeni görünüm yok. UAS-001: yetkisiz kullanıcıya sayfa iskeleti
  çizilmez kuralı değişmez (sayfa kapısı `crm.account.read` / `crm.contact.read`).

## 10. Backend File Convention

Mevcut CQRS düzeni korunur: sorgu / komut kayıtları ve handler klasörleri aynen (`Handlers/QueryHandlers/`,
`Handlers/CommandHandlers/`); FU02 yeni komut ya da sorgu yazmaz. Görünürlük çözücüsü özellik klasöründe bir servis
sınıfıdır (`Features/Account/Visibility/`, `DoctorInsightsVisibility` emsali), MediatR handler'ı değildir. Altyapı
okuyucusu `Infrastructure/Account/`'ta, port Application'da. `Response<T>` zarfı aynen.

## 11. Frontend File Contract

### 11.1 Web Hesaplar ve Kişiler ekranları

- Liste ekranları sunucu tarafı tablodur (Golden Compact; `index.js:583` ve `Contacts/index.js:665` doğrudan Gateway'e
  gider) — sunucu kuralı onları kendiliğinden kapsar. Toplam: `recordsTotal` `unfilteredTotal`'dan okunur
  (`Accounts/index.js:631`, `Contacts/index.js:709`); FU02 sonrası kapsamlı sayıdır (AC-32).
- **Bilgi şeridi** (tablonun üstünde, mevcut uyarı bileşeniyle; birincil renk düzenden — sabit renk yok):
  `visibility.territoryStatus = unassigned` ve `companyScope = none` → `VisibilityNoTerritory`;
  `companyScope = tenant_wide` → `VisibilityTenantWide`. 503 → mevcut genel hata yolu.
- Yeni resx anahtarları (7 dil, iki ekranın kendi dosyasında; tr ve en metni):

  | Anahtar | en | tr |
  |---|---|---|
  | `VisibilityNoTerritory` | You have no current territory assignment, so no records are shown. Ask your manager to assign you a territory. | Güncel bölge atamanız olmadığı için kayıt gösterilmiyor. Yöneticinizden size bölge atamasını isteyin. |
  | `VisibilityTenantWide` | Your user is not linked to a company (primary seat), so all records of the tenant are shown. Ask your administrator to define your position. | Kullanıcınız bir şirkete (birincil koltuk) bağlı olmadığı için kiracının tüm kayıtları gösteriliyor. Yöneticinizden görev yerinizi tanımlamasını isteyin. |

  fr, es, zh, ar, ru çevirileri DL-4'te yazılır; eksik dil = iş bitmemiş (AC-31).
- Ayrıntı ekranı: görünmeyen kurum için Web bugün silinmiş kurumdaki gibi listeye döner ve genel hata iletisini gösterir
  (`frontend/Diten.Web/Controllers/CRM/AccountsController.cs:231-235`) — değişmez.
- **Liste ekranı dokunma protokolü (BL-440).** `index.js` ve `Index.cshtml` dokunulduğu için uygulayıcı
  `verify_datatable_page.py . --area CRM --module Accounts --format gaps` (ve `Contacts`) koşturur. Paket yazımında ölçülen
  taban (0bbb6eb33): ikisinde de 4 sapma — (1) `data-dt-data-mode` bildirimi yok, (2) `_TableSkeleton` yerine eski
  iskelet, (3) `#offcanvasDetailsPreview` yok, (4) ortak `personalization-client.js` kiracı başlığı kontrolü. Uygulayıcı
  numaralı listeyi sahibe sorar; düzeltme ayrı commit, düzeltilmezse "bilinen sapma" (AC-34).

### 11.2 CRM dışındaki ve öteki CRM ekranlarındaki seçiciler (etki)

Bu ekranlar `api/crm/accounts` / `api/crm/contacts`'ı seçici ya da ad okuyucusu olarak kullanır; kod değişmez, sonuç
çağıranın görünürlüğüyle daralır. Bölgesi olmayan kullanıcıya read-all verilmezse seçici boş kalır (RBAC notu, §14):

| Ekran | Çağrı | Etki |
|---|---|---|
| Ön sipariş (Web) eczane / depo seçici | `frontend/Diten.Web/Controllers/Commercial/PreOrdersController.cs:585` | temsilci: bölgesi; yönetici: read-all ister |
| Sevkiyat müşteri seçici ve adres | `frontend/Diten.Web/Controllers/SupplyChainShipmentsController.cs:24`, `:206-219`, `:222-232` | tedarik zinciri kullanıcısı read-all ister; görünmeyen müşteri 404 → `CrmFailure` |
| İade müşteri adı | `frontend/Diten.Web/Controllers/SupplyChainReturnsController.cs:477-478` | görünmeyen müşteri `notFound` durumu gösterir |
| Bölge yönetimi kurum listesi | `frontend/Diten.Web/Controllers/CRM/TerritoryManagementController.cs:1651` | atama yapan yönetici read-all ister; ülkesi boş / tanınmayan kurum her read-all sahibine görünür (OD-2) |
| Kampanya, segment, ziyaret sıklık politikası seçicileri | `CampaignsController.cs:261`, `:269`; `SegmentsController.cs:295`, `:301`; `VisitFrequencyPoliciesController.cs:147`, `:151` | pazarlama read-all ister |
| İzin / tercih oluşturma seçicisi | `ConsentPreferencesController.cs:345-346`, `:372` | aynı |
| Planlı ziyaret, ziyaret planlama, çalışma alanı seçicileri | `PlannedVisitsController.cs:230`, `:234`; `VisitPlanningController.cs:201`, `:206`, `:210`; `VisitWorkspaceController.cs:121`, `:127` | temsilci bölgesini görür (beklenen) |
| Eczane raporu, kanıt işaretleri, ziyaret QR adları | `PharmacyReportController.cs:129`, `:152-153`, `:194`; `VisitEvidenceFlagsController.cs:417`; `VisitQrCodesController.cs:80`, `:84` | görünmeyen kurum / kişi adı gelmez (sayfa bugünkü "bulunamadı" yolunu izler) |

E4'te en az ön sipariş (Web), sevkiyat müşteri seçicisi ve bölge yönetimi read-all'lu bir kullanıcıyla denenir (§17.3).

## 12. Validation Rules

Yeni kullanıcı girdisi yok. Mevcut doğrulamalar aynen (`hasActiveContacts`, `pageSize` 1–200, sıralama alanları).

| Girdi | Kural | Hata |
|---|---|---|
| `GET api/crm/accounts?territoryNodeId=<kapsam dışı düğüm>` | çip kapsamın içinde AND | 200, boş liste (kapsam sızmaz) |
| `GET api/crm/accounts/related?accountIds=<görünmeyen>` | görünmeyen kimlik eksik gibi | 200, o kimlik için satır yok |
| `DELETE api/crm/accounts/bulk` gövdesinde görünmeyen kimlik | eksik gibi atlanır | 200, `data` = silinen görünür sayısı |
| Görünmeyen kayda yazma | — | o ucun bugünkü eksik kayıt yanıtı (404) |
| read-all sahibi, Platform / MDM sorulamadı | — | 503 `crm_visibility_company_unavailable` |

## 13. Failure Path to Verify

| Senaryo | Beklenen |
|---|---|
| AZ temsilcisi UZ kurumunun kimliğiyle `GET api/crm/accounts/{id}` | 404; gövde rastgele bir kimlikteki 404 ile aynı |
| Aynı temsilci UZ kurumuna `PUT api/crm/accounts/{id}` (doğru `expectedVersion`) | 404 `account_not_found`; kayıt ve sürüm değişmez; denetim kaydı yok |
| Ataması olmayan temsilci listesi | 200, `items = []`, `total = 0`, `unfilteredTotal = 0`, `visibility.territoryStatus = unassigned`; Platform / MDM'ye istek yok |
| Süresi geçmiş atama / pasif model | atama sayılmaz → ataması yok gibi |
| Başka kiracının kurumu | 404 (bugünkü gibi) |
| read-all sahibi, MDM 503 / zaman aşımı / 403 | 503 `crm_visibility_company_unavailable`; kiracı geneli liste YOK |
| read-all sahibi, Platform koltuk okuması sorulamadı | 503 aynı kod |
| read-all sahibi, birincil koltuğu yok (Platform cevap verdi) | 200, kiracı geneli, `companyScope = tenant_wide` (OD-1) |
| read-all sahibi, koltuk tüzel kişiliği MDM listesinde yok (MDM 200) | 200, kiracı geneli, `companyScope = tenant_wide` (OD-1) |
| Tüzel kişilik ağacında döngü (A→B→A) | sonlanır; her kayıt bir kez |
| Eşzamanlı düzenleme (sürüm çakışması) görünür kurumda | 409 `account_version_conflict` (bugünkü gibi; FU02 sırayı değiştirmez: önce görünürlük, sonra sürüm) |
| Toplu silme: 2 görünür + 1 görünmeyen + 1 yok kimlik | `data = 2`; görünmeyen ve yok kayıt değişmez |
| Lookup / ship-to anahtarlı servis çağrısı, görünmeyen kurum | bugünkü 200 (değişmez) |

## 14. Authorization Convention

- **Yeni anahtarlar (K-VIS-4):** `crm.account.read-all`, `crm.contact.read-all` — kiracı kapsamlı (`crm-account`,
  `crm-contact` modül kodları), **yalnız açık hibe** (`ExplicitGrantOnlyPermissions.Keys`); modül yetkilendirme eşitlemesi,
  SuperAdmin tam katalog yolu ve varsayılan rol şablonu VERMEZ. Uç kapısı değildir: kapı yine `crm.account.read` /
  `crm.contact.read` (ve öteki uç anahtarları); read-all yalnız satır kapsamını genişletir. read-all tek başına uç açmaz.
- **Hiçbir uç kapısı değişmez** (§2 tablosu). Platform anahtar biçimi (`Platform.*`) kullanılmaz; CRM kiracı modülüdür.
- **Aktör:** kullanıcı (HTTP). Arka plan işi yok. Servis kimliğiyle gelen çağrılar yalnız servisler arası uçlara gider
  (değişmez).
- **RBAC notu (canlı uygulama, kod değil):** FU02 canlıya çıkmadan ÖNCE read-all, bölgesi olmayan ve kurum / kişi
  listesine ihtiyacı olan rollere verilir: kiracı yönetici rolü, bölüm yöneticisi, pazarlama, tedarik zinciri sevkiyat /
  iade kullanıcıları, Web ön sipariş operasyonu. Aynı rollerde `mdm.legal-entities.read` **zorunludur**: CRM, MDM'yi çağıranın token'ıyla okur; anahtar yoksa read-all sahibi 503 alır (§3.4, OD-13). Temsilci rolüne
  (`CrmUser`) read-all VERİLMEZ (`ROL-VE-TEST-KULLANICISI.md:50`'deki öteki read-all anahtarlarının gerekçesiyle aynı);
  rol belgesine satır eklenir (DL-4 belge adımı).

## 15. Gateway / API Routing Decision

Karar: Gateway değişikliği **gereksiz**. Yeni uç yok; bütün kapsam içi uçlar mevcut `/api/crm/accounts`,
`/api/crm/accounts/{everything}`, `/api/crm/contacts`, `/api/crm/contacts/{everything}` rotalarındadır
(`gateway/Diten.ApiGateway/ocelot.json:3053-3121`, CRM 5061). CRM'in Platform (`/api/platform/organization/seats/…`) ve MDM
(`/api/legal-entities`) okumaları mevcut rotalardan geçer (ön sipariş bugün aynı yolları kullanıyor). `ocelot.json`
değişmez; gerekirse yalnız integration-agent dokunur.

## 16. Acceptance Criteria

**DL-1 — bölge görünürlüğü ve okuma uçları**
- [ ] AC-1 (zorunlu) — K-VIS-1: AZ-BAKU (exact) ve AZ (subtree) atamalı temsilci `GET api/crm/accounts` ile yalnız bu düğümlerin güncel kapsamındaki kurumları alır; UZ kurumu (UZ düğümünde kapsanan) yoktur; `total` ve `unfilteredTotal` kapsamlı kurum sayısına eşittir (kiracı sayısı değil) (S-1, S-2, S-5).
- [ ] AC-2 (zorunlu) — K-VIS-1: kapsam dışı kurum için `GET {id}`, `/overview`, `/hierarchy` 404 döner ve her birinin gövdesi aynı ucun var olmayan rastgele bir kimlikteki gövdesine bayt bayt eşittir; overview'ün çocuk listesinde ve hiyerarşide görünmeyen kurum yoktur (S-3, S-6, S-7).
- [ ] AC-3 (zorunlu) — K-VIS-1: `GET api/crm/contacts`, `/search`, `/{id}`, `/{id}/overview` yalnız görünür kurumlara **etkin** bağlı kişileri verir; bağı biten (`ended`) ya da yalnız görünmeyen kuruma bağlı kişi listede yoktur ve ayrıntısı 404'tür (gövde eşitliği AC-2 gibi); 360'ın bağlı kurumları ve bölge kapsaması yalnız görünür kurumlardandır (S-4, S-8).
- [ ] AC-4 (zorunlu) — K-VIS-1: `accounts/{id}/contacts`, `/related-contacts`, `/contacts/{linkId}`, `contacts/{id}/accounts`, `/linked-accounts`, `accounts/{id}/relationships`, `/related-accounts`, `/relationships/{rid}` yol kaydı görünmezse 404; görünürse öteki tarafı görünmeyen satır yanıtta yoktur; `accounts/related?accountIds=` görünmeyen kimliği eksik gibi işler (S-9).
- [ ] AC-5 (zorunlu) — K-VIS-2: güncel ataması olmayan, read-all'u olmayan temsilci iki listede 200, `items = []`, `total = 0`, `unfilteredTotal = 0`, `visibility.territoryStatus = unassigned`, `companyScope = none` alır; her ayrıntı ucu 404; test Platform ve MDM sahtelerinin hiç çağrılmadığını ölçer (S-10, S-14).
- [ ] AC-6 (zorunlu) — K-VIS-2: kimliksiz çağıran (`CallerResourceId` boş) ataması olmayanla aynı sonucu alır (S-10).
- [ ] AC-7 (zorunlu) — K-VIS-3: düğüm N'de subtree ataması olan ekip lideri N'nin etkin alt düğümlerinde kapsanan kurumları görür; yalnız exact ataması olan kullanıcı alt düğümdeki kurumu GÖRMEZ (S-11).
- [ ] AC-8 (zorunlu) — süresi geçmiş (`ValidTo < now`), gelecek (`ValidFrom > now`), `inactive` ya da modeli işletimde olmayan atama sayılmaz; aynı kural `RepTerritoryCoverage` testlerinde de yeşil (S-11).
- [ ] AC-9 (zorunlu) — kiracı yalıtımı: B kiracısının kurum / kişi kimliği A kiracısından 404 (eksikle aynı gövde); A'nın listesi aynı ülke kodu ve aynı adlı düğüm olsa da B'nin satırını içermez (S-13).
- [ ] AC-10 (zorunlu) — sunucu tarafı sayfalama: gerçek Mongo depo testi, kapsam süzgecinin `Find` / `CountDocuments` sorgusunda olduğunu (sayfa 2'de doğru satırlar, `total` = kapsam içi sayı, `pageSize = 25`'te 60 kapsam içi satırda 3 sayfa) ve `explain` çıktısında `COLLSCAN` olmadığını ölçer; yerel 97c5 ölçümü (OD-9) kanıt dosyasına yazılır (S-5).
- [ ] AC-11 (zorunlu) — `territoryNodeId`, `countryScope`, `hasActiveContacts` ve `search` kapsamın İÇİNDE AND olur: kapsam dışı bir düğüm çipi 0 satır verir, kapsam içi çip yalnız kesişimi verir (S-2).
- [ ] AC-12 (zorunlu) — iki liste yanıtı `data.visibility` taşır (§4.4 alanları, camelCase); öteki alanlar ve sıraları bugünkü gibidir (mevcut liste testleri değişmeden yeşil) (S-15).
- [ ] AC-13 (zorunlu) — K-VIS-6: bölge ataması olmayan ve read-all'u olmayan, `crm.account.lookup-validation` / `crm.account-ship-to.read` taşıyan çağıran `lookup`, `{id}/lookup-validation`, `{id}/ship-to` uçlarından bugünkü yanıtı alır; `AccountLookupApiTests`, `AccountShipToApiTests`, `AccountLookupRepositoryTests`, `AccountShipToRepositoryTests` değişmeden yeşil (S-16).
- [ ] AC-14 (zorunlu) — K-VIS-2 notu: ataması olmayan temsilciye `GET api/crm/visit-plan/my-accounts` bugünkü gibi bütün kiracı + `territoryStatus = unassigned` döner; `filter-options` yanıtı değişmez (mevcut testler yeşil) (S-17).

**DL-2 — read-all ve şirket ağacı**
- [ ] AC-15 (zorunlu) — K-VIS-4: iki anahtar Auth kanonik tohumunda (İngilizce açıklama, kiracı kapsamı), `ExplicitGrantOnlyPermissions.Keys`'te ve hiçbir varsayılan rol şablonunda; Platform manifestinde `ACCOUNTS` ve `CONTACTS` sayfalarının eylemi olarak (S-18).
- [ ] AC-16 (zorunlu) — K-VIS-4: hibe betiği `--tenant` ve `--role` olmadan çalışmaz, `--apply` olmadan yazmaz, rol / izin oluşturmaz, tekrar çalıştırmada ikinci satır yazmaz, rolde `mdm.legal-entities.read` yoksa uyarı basar; betik ve testi depoda hiçbir kiracı kimliği (GUID biçimli kiracı sabiti) taşımaz (S-19).
- [ ] AC-17 (zorunlu) — K-VIS-5: `crm.account.read-all` sahibinin birincil koltuğu TR tüzel kişiliğinde; TR'nin çocuğu AZ, AZ'nin çocuğu GE (torun); kiracıda TR, AZ, GE, UZ kurumları. Liste TR, AZ, GE kurumlarını verir, UZ'yi vermez; `visibility.companyScope = resolved`, `countries = ["AZ","GE","TR"]` (sıralı) (S-20, S-21).
- [ ] AC-18 (zorunlu) — K-VIS-5: yalnız çocuk şirketin ülkesinde olan kurum (AZ) görünür; çocuk listeden çıkarılırsa (MDM sahtesi) aynı kurum görünmez (S-21).
- [ ] AC-19 (zorunlu) — §4.2 / OD-2: ağacı yalnız AZ olan read-all sahibine `CountryRef` = `"AZ"` ve `"az"` görünür, `"UZ"` ve `"uz"` görünmez; tanınmayan `" tr "`, `"Az"`, `"AZE"`, `"other"`, `""`, `null` ve alanı olmayan kurum görünür (ağacı yalnız UZ olan read-all sahibine de); read-all'u olmayan, bölgesi bu kurumları kapsamayan temsilciye hiçbiri görünmez; liste ve ayrıntı aynı kararı verir; tüzel kişilik `countryCode = "az"` olsa da aynı sonuç (S-22).
- [ ] AC-20 (zorunlu) — K-VIS-5 birleşim: read-all (yalnız AZ) + UZ-TASHKENT ataması olan kullanıcı AZ ∪ TASHKENT kurumlarını görür; iki kümede de olan kurum bir kez sayılır (`total` tekrarsız) (S-23).
- [ ] AC-21 (zorunlu) — OD-1 (sahip kararı 2026-12-15): `crm.account.read-all` sahibinin (a) birincil koltuğu yok, (b) koltukta tüzel kişilik yok, (c) koltuk tüzel kişiliği MDM listesinde yok, (d) ağaçta geçerli ülke yok → dört durumun her birinde kurum listesi 200, kiracının bütün kurumları (FU02 öncesi `total` ile aynı), `companyScope = tenant_wide`, ayrıntı her kiracı kurumunda 200; başka kiracının kurumu yine 404. Aynı durumda yalnız `crm.contact.read-all` taşıyanın kurum listesi kiracı geneli DEĞİLDİR (anahtar başına) ve read-all'u olmayan temsilcinin yanıtı değişmez (S-24).
- [ ] AC-22 (zorunlu) — K-VIS-5 fail-closed: read-all sahibi için Platform koltuk okuması `Available = false`, MDM 5xx, MDM 403, zaman aşımı ya da ayrıştırılamayan gövde → liste ve ayrıntı 503, `errors = [mesaj, "crm_visibility_company_unavailable"]`, `data = null`; hiçbir durumda kiracı geneli satır dönmez; read-all'u olmayan temsilcinin yanıtı aynı arızada değişmez (S-12, S-14).
- [ ] AC-23 (zorunlu) — K-VIS-4: yalnız `crm.account.read-all` taşıyan kullanıcı kişi listesinde şirket ülkesi genişlemesi almaz; yalnız `crm.contact.read-all` taşıyan kurum listesinde almaz; kişi listesinde şirket ülkelerindeki kurumlara etkin bağlı kişiler görünür (S-25).
- [ ] AC-24 (zorunlu) — K-VIS-5 read-all kiracı geneli değildir: ağacı yalnız AZ olan (koltuğu ve ülkesi tanımlı) read-all sahibi `CountryRef = "UZ"` kurumunu listede görmez ve ayrıntısı 404'tür (canlı hatanın sınama karşılığı); kiracı geneli yalnız AC-21'in dört "kayıt yok" durumunda açılır (S-20, S-26).
- [ ] AC-25 (zorunlu) — tüzel kişilik ağacında döngü (A.parent = B, B.parent = A) ya da kendine ebeveyn sonsuz döngüye girmez; her ülke bir kez (S-27).

**DL-3 — yazma 404'ü ve dışa aktarım**
- [ ] AC-26 (zorunlu) — K-VIS-6 CT varsayılanı: §3.3 tablosundaki her komutun ucu görünmeyen yol kaydında, aynı ucun var olmayan rastgele kimlikteki yanıtıyla aynı durum kodunu ve gövdeyi döner; kayıt, sürüm ve bağlar değişmez; merkezi denetimde kayıt yoktur (her uç ayrı test satırı) (S-28).
- [ ] AC-27 (zorunlu) — toplu silme: 2 görünür + 1 görünmeyen + 1 olmayan kimlikte `data = 2`; görünmeyen kurum silinmez (S-29).
- [ ] AC-28 (zorunlu) — OD-5 / OD-7 CT varsayılanı: `POST api/crm/accounts` ve `POST api/crm/contacts` bugünkü gibi çalışır; görünür kuruma, görünmeyen bir kişiyi bağlama 200'dür ve kişi bundan sonra görünür olur (S-30).
- [ ] AC-29 (zorunlu) — K-VIS-6 / OD-10: `contacts/export` (CSV; xlsx `includeLinks` + `includeAccounts`), `contacts/import-template?format=xlsx&includeAccounts=true`, `accounts/contact-links/export`, `accounts/relationships/export` yalnız çağıranın görünür satırlarını taşır; ataması olmayan temsilcide yalnız başlık satırı; read-all sahibinde şirket ülkeleri (S-31).
- [ ] AC-30 (zorunlu) — read-all sahibi şirket ülkesindeki (bölgesi dışındaki) kurumu düzenleyebilir (200, sürüm ilerler) (S-28).

**DL-4 — Web, yerelleştirme ve mobil not**
- [ ] AC-31 (zorunlu) — `VisibilityNoTerritory` ve `VisibilityTenantWide` anahtarları `AccountIndex.*.resx` ve `ContactIndex.*.resx`'in 7 dilinde dolu; Web testi şeridin `visibility` değerine göre görünüp gizlendiğini ölçer; görünümde ve JS'de sabit metin yok; resx eşlik testi yeşil (S-32).
- [ ] AC-32 (zorunlu) — Web listesinin "toplam" sayısı kapsamlı `unfilteredTotal`'dır (Web testi: sahte yanıtta `unfilteredTotal = 12` → `recordsTotal = 12`) (S-5).
- [ ] AC-33 (zorunlu) — `Views/CRM/Accounts/Index.cshtml` ve `Views/CRM/Contacts/Index.cshtml` `Layout = "_LayoutTenantShell"` satırını AÇIKÇA taşımaya devam eder.
- [ ] AC-34 (zorunlu) — `verify_datatable_page.py` iki ekranda koşturuldu; sapma listesi sahibe soruldu; cevap ve sonuç uygulama raporunda (BL-440).
- [ ] AC-35 (zorunlu) — K-VIS-7: bu dalda yeni yazılan mobil not dosyası (`execution/domains/commercial-suite/work-packs/mobile/2026-12-12-account-contact-visibility/MOBILE-NOTE-MOD-0149-FU02-row-visibility.md`) paketin "Mobil notu" bölümüyle aynı içeriği taşır ve iletim sahibin kararıdır; FU02 canlıya çıkmadan mobil ekibe iletilmiş olur.

**Ortak**
- [ ] AC-36 (zorunlu) — Build 0 hata; CRM, Auth, Platform ve Web testleri ile mimari testler (`AuditTrailStandardTests`) yeşil; CRM `Debt` (167) ve `Exceptions` (0) değişmez (`AuditTrailStandardTests.cs:65`); denetim defterinde fark yok (S-33).
- [ ] AC-37 (zorunlu) — Canlı kabul (E4, §17.3): Elmir `/CRM/Accounts` ve `/CRM/Contacts`'ta yalnız AZ kayıtları görür, UZ kurumunun adresi (`/CRM/Accounts/Details/{uzId}`) bulunamadı yoluna düşer, mobil uygulamada müşteri ve kişi listesi AZ ile sınırlıdır; read-all'lu yönetici şirket ağacının ülkelerini görür.

## 17. Test Expectations

### 17.1 Sabotaj → onu yakalayan test

Yeni test dosyaları `services/Diten.CrmService/tests/Diten.CrmService.Application.Tests/AccountVisibility/`:
`AccountVisibilityResolverTests.cs` (birim: kural tablosu §4.1), `AccountListVisibilityTests.cs`,
`ContactVisibilityTests.cs`, `AccountProjectionVisibilityTests.cs`, `AccountVisibilityWriteTests.cs`,
`AccountVisibilityExportTests.cs`, `CompanyCountryScopeTests.cs` (MDM / Platform sahteleri), `CountryCodesTests.cs`,
`AccountVisibilityApiTests.cs` (HTTP; 404 gövde eşitliği ve 503 zarfı — `AccountLookupApiFactory` düzeni,
`AccountLookupApiTests.cs:343-412`; kendi koleksiyonunda, paralellik kapalı), `AccountVisibilityRepositoryTests.cs`
(gerçek Mongo: `AccountLookupMongoFixture` / `DisposableCrmMongod`; `explain` ve toplamlar). Sahte koltuk okuyucusu ve
MDM okuyucusu her çağrıyı sayar (S-14).

| # | Sabotaj (üretim kodunda) | Yakalayan |
|---|---|---|
| S-1 | Liste sorgusundan satır süzgecini kaldırmak | `AccountListVisibilityTests.Rep_sees_only_covered_accounts` + `AccountVisibilityRepositoryTests.Row_filter_is_in_the_query` (AC-1) |
| S-2 | Satır süzgecini çiplerle VEYA'lamak ya da çip verilince kapsamı atlamak | `AccountListVisibilityTests.Chips_intersect_the_scope` (AC-1, AC-11) |
| S-3 | Ayrıntıdan (`GetAccountByIdHandler`) kapsamı kaldırmak | `AccountListVisibilityTests.Out_of_scope_detail_is_404` + `AccountVisibilityApiTests.Out_of_scope_404_equals_missing_404` (AC-2) |
| S-4 | Kişi listesinde / ayrıntısında kapsamı kaldırmak ya da bitmiş bağı etkin saymak | `ContactVisibilityTests.Only_actively_linked_contacts_are_visible` (AC-3) |
| S-5 | Sayfayı Mongo'dan aldıktan sonra süzmek ya da `UnfilteredTotal`'ı kiracı geneli bırakmak | `AccountVisibilityRepositoryTests.Totals_and_paging_are_scoped` + Web `AccountsIndexTotalsTests` (AC-1, AC-10, AC-32) |
| S-6 | 404'te farklı mesaj / kod yazmak (varlık sızdırır) | `AccountVisibilityApiTests.Out_of_scope_404_equals_missing_404` (AC-2) |
| S-7 | Overview çocuklarını ya da hiyerarşiyi süzmemek | `AccountProjectionVisibilityTests.Overview_children_and_hierarchy_are_pruned` (AC-2) |
| S-8 | Kişi 360'ında bağlı kurumları / bölge kapsamını bütün bağlardan hesaplamak | `ContactVisibilityTests.Contact_overview_uses_visible_accounts_only` (AC-3) |
| S-9 | Projeksiyonda öteki tarafı görünmeyen satırı bırakmak ya da yol kaydını denetlememek | `AccountProjectionVisibilityTests` — sekiz uç ayrı satır (AC-4) |
| S-10 | Ataması olmayan / kimliksiz çağırana bütün kiracıyı vermek (my-accounts K-5'i kopyalamak) | `AccountListVisibilityTests.Unassigned_rep_sees_nothing` + `Caller_without_identity_sees_nothing` (AC-5, AC-6) |
| S-11 | Alt ağacı yok saymak, exact atamayı alt ağaç gibi açmak, süresi geçmiş atamayı saymak | `AccountVisibilityResolverTests.Subtree_exact_and_window_rules` (AC-7, AC-8) |
| S-12 | Platform / MDM arızasında kiracı geneline ya da yalnız bölge kısmına düşmek | `CompanyCountryScopeTests.Unavailable_is_503_never_tenant_wide` (beş arıza satırı) (AC-22) |
| S-13 | Depo sorgusundan `TenantId`'yi kaldırmak ya da ülke dalını kiracısız yazmak | `AccountVisibilityRepositoryTests.Other_tenant_rows_never_match` (AC-9) |
| S-14 | read-all'u olmayan çağıran için de Platform / MDM'yi çağırmak | `AccountListVisibilityTests.Rep_path_never_calls_platform_or_mdm` (çağrı sayacı 0) (AC-5, AC-22) |
| S-15 | `visibility` alanını kaldırmak ya da öteki alan adlarını değiştirmek | `AccountVisibilityApiTests.List_body_carries_visibility_additively` (AC-12) |
| S-16 | Satır süzgecini depo katmanında `ListAsync`'in mevcut imzasına ya da lookup / ship-to handler'larına koymak | `AccountLookupApiTests`, `AccountShipToApiTests` + `AccountVisibilityApiTests.Service_routes_ignore_row_visibility` (AC-13) |
| S-17 | my-accounts ya da filter-options'ı da daraltmak | mevcut `VisitPlanning` my-accounts testleri + `AccountListVisibilityTests.My_accounts_K5_unchanged` (AC-14) |
| S-18 | read-all anahtarını açık-hibe listesine eklememek ya da varsayılan role vermek | `AccountContactReadAllPermissionSeedTests` + `DefaultRolePermissionTemplateTests` (AC-15) |
| S-19 | Betikte kiracıyı sabitlemek ya da kuru çalıştırmayı varsayılan yapmamak | `scripts/tests/test_grant_crm_account_contact_read_all.py` (AC-16) |
| S-20 | read-all'u kiracı geneli saymak | `CompanyCountryScopeTests.Read_all_is_company_countries_not_tenant` (AC-17, AC-24) |
| S-21 | Alt şirketleri (ya da torunları) yok saymak | `CompanyCountryScopeTests.Descendant_companies_add_their_countries` (AC-17, AC-18) |
| S-22 | Normalleştirmeyi bir tarafta atlamak, büyük / küçük biçimin birini aramamak, tanınmayan dalını atlamak ya da kanonik başka ülke kodunu (`"UZ"`) tanınmayan saymak | `CountryCodesTests` + `AccountVisibilityRepositoryTests.Both_stored_cases_match` + `AccountVisibilityRepositoryTests.Unrecognized_country_visible_to_every_read_all` (AC-19) |
| S-23 | Birleşim yerine kesişim ya da read-all varken bölgeyi atlamak | `CompanyCountryScopeTests.Read_all_and_territory_union` (AC-20) |
| S-24 | Koltuksuz read-all sahibine boş / yalnız bölge listesi ya da 422 / 503 vermek; kiracı genelini öteki anahtarın listesine ya da read-all'u olmayana açmak | `CompanyCountryScopeTests.No_company_is_tenant_wide_per_key` (dört "kayıt yok" satırı) (AC-21) |
| S-25 | Kişi kuralında hesap anahtarına bakmak (ya da tersi) | `ContactVisibilityTests.Each_read_all_key_widens_its_own_list` (AC-23) |
| S-26 | Ayrıntıda read-all'u kiracı geneli kabul etmek | `CompanyCountryScopeTests.Read_all_detail_outside_company_is_404` (AC-24) |
| S-27 | Ağaç yürüyüşünde ziyaret kümesini kaldırmak | `CompanyCountryScopeTests.Parent_cycle_terminates` (zaman aşımlı) (AC-25) |
| S-28 | Bir yazma handler'ında görünürlük koşulunu atlamak | `AccountVisibilityWriteTests` — 14 komut ayrı satır, kayıt / sürüm / denetim değişmez (AC-26, AC-30) |
| S-29 | Toplu silmede görünmeyeni silmek ya da sayıya katmak | `AccountVisibilityWriteTests.Bulk_delete_skips_invisible` (AC-27) |
| S-30 | Oluşturmayı ya da gövdedeki kişiyi görünürlüğe bağlamak | `AccountVisibilityWriteTests.Create_and_link_body_are_not_scoped` (AC-28) |
| S-31 | Dışa aktarımda `ListAllAsync`'i süzmeden bırakmak | `AccountVisibilityExportTests` — beş çıktı ayrı satır (AC-29) |
| S-32 | Şerit metnini sabit yazmak ya da bir dili eksik bırakmak | Web `AccountsVisibilityBannerTests` + resx eşlik testi (AC-31) |
| S-33 | Bir komutun denetim beyanını değiştirmek / defteri büyütmek | `AuditTrailStandardTests`, `CrmCentralAuditF8bTests` (AC-36) |

### 17.2 Değişen mevcut testler ve diğer testler

- Bilerek değişen iddia **yok**. Liste testleri `visibility` alanını yok sayar; kapsamlı `UnfilteredTotal` yalnız yeni
  testlerde ölçülür. Mevcut bir liste testi bugün kiracı geneli `UnfilteredTotal`'ı sabitliyorsa ve test çağıranı kapsam
  dışında kalıyorsa: uygulayıcı durur ve CT'ye bildirir (iddia değiştirmez).
- Derleme etkisi: `IAccountRepository` / `IContactRepository` sahteleri yeni aşırı yüklemeyi uygular (yalnız üye).
  Mevcut handler testleri `IAccountVisibility` için "her şeyi gören" bir test çiftine ihtiyaç duyarsa bu çift
  `AccountVisibility/TestDoubles.cs`'te yazılır ve yalnız eski testlerde kullanılır; yeni testler gerçek çözücüyle koşar.
- Yeşil kalması gerekenler: `AccountEditTests`, `AccountFoundationTests`, `ContactFoundationTests`,
  `AccountContactLinkTests`, `AccountRelationshipTests`, `ImportExportTests`, `ContactWorkbookExportTests`,
  `ContactWorkbookImportTests`, `ContactLocationPiiHardeningTests`, `AccountLookup/*`, `VisitPlanning/*`,
  `VisitWorkspace/VwW4DoctorInsightsTests.cs`, `CentralAudit/*`; Auth `DefaultRolePermissionTemplateTests`; Platform
  manifest testleri; Web `CrmPageHelpSync144WebTests`.
- Build 0 hata (CRM, Auth, Platform, Web); RESX eşliği; mimari testler.
- **Kanıt adımı olan AC'ler (sabotaj sütunu yok):** AC-33 — Web `AccountsVisibilityBannerTests` iki `Index.cshtml`'de
  `Layout = "_LayoutTenantShell"` satırını okur (negatif: satırı silmek testi kırmızı yapar; emsal `PreOrdersWebTests.cs`
  düzen iddiası). AC-34 — `verify_datatable_page.py` çıktısı ve sahibin cevabı uygulama raporunda (süreç kanıtı). AC-35 —
  mobil not dosyasının paket bölümüyle aynı olduğu CT K13 adımında `diff` ile ölçülür. AC-37 — §17.3 E4 adımları
  (canlı kabul; sınama kodu değil).

### 17.3 Canlı E4 denetimi

**E-0 (DL-2'den önce, salt okuma, CT ya da kiracı yöneticisi):** canlı ve yerel 97c5'te (a) `accounts` koleksiyonunda
`CountryRef`'in farklı değerleri ve sayıları (boş, küçük, büyük, karışık, boşluklu, 2 harf dışı), (b) hiçbir etkin bağı
olmayan kişi sayısı, (c) read-all verilecek rollerin `mdm.legal-entities.read` durumu, (d) tüzel kişilik ağacı (kodlar,
ülke, ebeveyn), (e) read-all verilecek kullanıcılardan birincil koltuğu olmayanların sayısı (OD-1 gereği kiracı geneli
görecekler). Tanınmayan ülkeli kurum sayısı (OD-2 gereği her read-all sahibine açılır) ve (e) sahibe raporlanır; (b) ve (c)
OD-3 ve OD-13'e eklenir. Kişisel veri yazılmaz; yalnız sayılar.

**E4 (dağıtımdan sonra, sahip ya da CT; ayrı tarayıcı sekmesi):**
1. Elmir (AZ temsilcisi) Web `/CRM/Accounts`: listede UZ kurumu yok; toplam AZ kapsam sayısı; UZ çipi seçilirse boş.
2. Elmir Web `/CRM/Accounts/Details/{bilinen UZ kurum kimliği}` → genel hata ve listeye dönüş (silinmiş kurumla aynı).
3. Elmir Web `/CRM/Contacts`: yalnız AZ kurumlarına bağlı kişiler.
4. Elmir mobil (Android): müşteri listesi ve kişi araması AZ ile sınırlı; ziyaret satırında bölge dışı kurum adı
   istenirse uygulama çökmez, nötr yer tutucu gösterir.
5. Bölge ataması olmayan bir test temsilcisi: iki liste boş, `VisibilityNoTerritory` şeridi (tr ve en).
6. read-all'lu yönetici: şirket ağacının ülkeleri görünür, ağaç dışı ülke görünmez; `visibility.countries` tarayıcı
   ağ sekmesinde okunur.
7. Tedarik zinciri kullanıcısı (read-all'lu): sevkiyat müşteri seçicisi dolu; read-all'suz bir kopya kullanıcıda boş
   (RBAC notunun doğrulaması).
8. Web ön sipariş eczane seçicisi temsilcide bölgesiyle sınırlı.

## 18. Ready-for-dev Checklist

- [x] Golden Reference: mevcut Compact ekranlar; form değişmez; dokunulan dosyalar §11.1 (BL-440 protokolü yazılı).
- [x] Frontmatter zorunlu alanları dolu (`service`, `shell`, `golden_reference`, `data_mode`, `screens`, `entity_base`); `status: draft`, `runtime_code_allowed: false`, `risk: HIGH`.
- [x] Layout & Shell Contract: `_LayoutTenantShell` açık (§9, AC-33).
- [x] Backend File Convention: mevcut düzen; yeni komut / sorgu yok (§10).
- [x] Frontend File Contract: §11 (yeni ekran yok; şerit + 7 dil).
- [x] Validation Rules, Failure Path (≥ 4 senaryo: yok, yetkisiz, kapsam dışı, eşzamanlılık, arıza), Authorization, Gateway kararı yazılı.
- [x] Lookup & Reference Data Decision: yeni lookup yok; ülke karşılaştırması mevcut alanlar üzerinde (§4.2); sabit geri düşüş listesi yok.
- [x] Audited Events: dokunulan her yazma komutu tabloda (§21).
- [x] Sayfa yardım metni (UXH-001): yeni sayfa yok (Page Help bölümü).
- [x] Tur: gerekmez (beş akıştan biri değil).
- [x] Açık sorular OD-1…OD-14 sahip cevabı (karar kaydı `docs/records/decisions/2026-12/mod0149-fu02-owner-decisions-01.md`: OD-1/OD-2 B; OD-3…OD-14 CT önerisi aynen, 2026-12-15).
- [ ] OD-11: Auth sahibinin XMC-001 izni (DL-2 için).
- [ ] CT-APR-02 bağımsız inceleme (yazandan ayrı oturum).
- [ ] CT-APR-01 onay satırı (yüksek risk).
- [ ] `status: ready-for-dev` + `runtime_code_allowed: true` sahip kararı.

**Dış bağımlılıklar (FU02 kodu değil):**

| Bağımlılık | Sahip | Ne zaman |
|---|---|---|
| read-all ve `mdm.legal-entities.read` hibeleri (yönetici, pazarlama, tedarik zinciri, ön sipariş operasyonu) | kiracı yöneticisi (canlı) | FU02 dağıtımından ÖNCE; yoksa bu kullanıcılar boş liste görür |
| MOD-0168-FU01 seçicilerinin canlıda olması | Beste | FU02 dağıtımından önce ya da aynı sürümde (OD-12) |
| Mobil notun iletilmesi | Beste | FU02 dağıtımından önce |
| iOS kaynağı (bu kopyada yok) | mobil ekip | etki analizi mobil ekibindir |

## 19. Implementation Notes / Decisions

- **Neden handler'da, depo katmanında değil.** `IAccountRepository.ListAsync` servisler arası uçlar, MOD-0168 seçicileri,
  segment ve kampanya okumaları tarafından da kullanılır; görünürlük depoya gömülürse K-VIS-6'nın "değişmez" uçları da
  daralır (S-16). Kural yalnız kapsam içi handler'larda çağrılır; depo yalnız verilen süzgeci uygular.
- **Neden 404, 403 değil.** K-VIS-1: kapsam dışı = yok. 403 varlığı açığa çıkarır ve MOD-0149-FU01'in G8 zarfıyla
  (`permission_denied`) karışır.
- **Neden yazma da 404.** K-VIS-6 CT varsayılanı: okuyamadığın kaydı kimliğiyle düzenleyebilmek, kimliği tahmin eden için
  bir varlık kâhinidir. Yazma okuma kuralını izler (OD-14).
- **Neden read-all yalnız ülke.** K-VIS-5; aynı ülkedeki iki şirketin ikisinin de o ülkeyi görmesi kabul edilmiş sınırdır.
- **Neden saklanan ülkeyi göç ettirmiyoruz.** Göç bir veri yazımıdır (ayrı onay, geri alma planı); iki biçimli `$in`
  bugünkü veriyi okur. E-0 sayımı veri düzeltmesini sahibe bırakır.
- **Neden kişi görünürlüğü yalnız etkin bağdan.** `DoctorInsightsVisibility.ContactIdsAsync` (`:107-118`) aynı kuralı
  kullanır; iki ekran aynı hekimi görür.
- **Bilinçli ayrılık (K-VIS-2).** Hekim içgörüsü ve FU02 atamasızı fail-closed tutar; my-accounts ve ön sipariş eczane
  seçicisi (MOD-0168-FU01 K-PO-2) atamasıza bütün kiracıyı verir. Hizalama OD-6.
- **HCM tüzel kişilik ağacı önbelleği yeniden kullanılmaz (risk).** `LegalEntityHierarchyCache` (HumanCapital) iki hata
  taşır: (1) MDM listesini `ParentId` adıyla okur (`MdmLegalEntityHierarchyClient.cs:81`) ama MDM alanı
  `ParentLegalEntityId`'dir (`LegalEntityModels.cs:71`); alan hep boş gelir, alt şirketler hiç bulunmaz; (2) önbellek
  anahtarı kiracısızdır (`LegalEntityHierarchyCache.cs:14` `"hcm:legal-entity:hierarchy:children-adjacency"`), bir kiracının
  ağacı TTL boyunca öteki kiracıya döner; ayrıca MDM arızasında boş ağacı önbelleğe yazar (`:87-88`). FU02 bu sınıfı ve
  TalentEcosystem'deki eşini kopyalamaz, çağırmaz; kendi okuyucusu istek kapsamlıdır ve önbellek tutmaz (§3.5). HCM
  hatası bu FU'nun kapsamı değildir (XMC-001); HCM sahibine bildirilmek üzere §20'ye yazıldı.
- **Mobil oluşturma.** OD-7: oluşturulan kurum bölge ataması gelene kadar oluşturana görünmez.
- **Plan hizalaması.** Plan satırı bu oturumda verilmedi (plan dosyası depoda değil): teslim dilimlerinde
  `plan kimliği yok` / `plan satırı yok` yazıldı; değer uydurulmadı.

## 20. Follow-up Items

- **Yan kapılar FU'su (K-VIS-6):** izin / tercih, segment ve kampanya hedefleri, kişi uygunluğu ve sözleşmesi, bölge
  hazırlığı, bölge modelinin kurum atamaları ve hesap altı bölge uçları, ziyaret QR, rota önizlemesi, `my-accounts/{id}/doctors`
  bölge dışı işareti, ön sipariş oluşturmada eczane denetimi, kişi içe aktarım önizlemesi. Her biri aynı
  `IAccountVisibility`'yi tüketir. Kimlik: DCP-002 ön kontrolüyle yeni FU (`--parent MOD-0149`).
- OD-6 kabul edilirse my-accounts / filter-options hizalaması (ziyaret planlama ve mobil "bölge dışı ekle" etkisiyle).
- HCM / TalentEcosystem `LegalEntityHierarchyCache` hataları (`ParentId` alan adı, kiracısız anahtar) — HCM sahibine bildirim (XMC-001; FU02 dokunmaz).
- Ülke verisi düzeltmesi (E-0 listesi) — veri sahibinin işi; FU02 yazmaz.
- Kapsam hesabının istekler arası önbelleği — yalnız OD-9 eşiği tutmazsa ve sahip onaylarsa.
- Hesaplar ve Kişiler ekranlarının UXH-001 yardım metni (bugün yok; yazıldığında görünürlük kuralı bir adım olur).

## 21. Audited Events (Denetlenen Olaylar)

**Servisin denetim altyapısı bugün var mı?** Evet: `tests/architecture/audit-ledger/Diten.CrmService.md` `## İzler`
tablosunda `crm-merkezi-iletim | b | işaret | ICentralAuditDeclaration` (`:18`). Engel yok.

**FU02 yeni yazma komutu eklemez ve hiçbir komutun kaydını, alanını ya da denetim beyanını değiştirmez.** Dokunulan
komutların handler'larına yalnız "kayıt yok" dalına görünürlük koşulu eklenir; o dal bugün de yazmaz ve denetim kaydı
üretmez (ortak iletici yalnız başarılı komutu yazar). Komutlar ve bugünkü denetim durumları:

| Komut | Olay adı | Nesne (tür) | Yol | Önceki/sonraki ya da değişen alanlar | İstisna sınıfı + gerekçe |
|---|---|---|---|---|---|
| `UpdateAccountCommand` | Update | Account | b | değişmez (`UpdateAccountCommand.cs:32` `ICentralAuditDeclaration`) | — |
| `DeleteAccountCommand` | — | Account | — (defter `## Bilinen borç` `:145`) | değişmez | — ; FU02 denetim davranışını değiştirmez, borç satırı aynen |
| `BulkDeleteAccountCommand` | — | Account | — (borç `:95`) | değişmez | aynı |
| `LinkParentAccountCommand` | — | Account | — (borç `:159`) | değişmez | aynı |
| `UnlinkParentAccountCommand` | — | Account | — (borç `:182`) | değişmez | aynı |
| `UpsertAccountAttributeCommand` | — | Account | — (borç `:219`) | değişmez | aynı |
| `LinkContactToAccountCommand` | — | AccountContactLink | — (borç `:158`) | değişmez | aynı |
| `UpdateAccountContactLinkCommand` | — | AccountContactLink | — (borç `:183`) | değişmez | aynı |
| `DeleteAccountContactLinkCommand` | — | AccountContactLink | — (borç `:146`) | değişmez | aynı |
| `CreateAccountRelationshipCommand` | — | AccountRelationship | — (borç `:100`) | değişmez | aynı |
| `UpdateAccountRelationshipCommand` | — | AccountRelationship | — (borç `:184`) | değişmez | aynı |
| `DeleteAccountRelationshipCommand` | — | AccountRelationship | — (borç `:147`) | değişmez | aynı |
| `UpdateContactCommand` | — | Contact | — (borç `:197`) | değişmez | aynı |
| `DeleteContactCommand` | — | Contact | — (borç `:148`) | değişmez | aynı |

**Borçtaki komutlar.** On üç komut bugün defterin `## Bilinen borç` bölümündedir (eski yayıncılar yalnız uygulama
günlüğüne yazar). FU02 onları borçtan çıkarmaz (kapsamı görünürlüktür) ve borca satır eklemez; `AuditTrailStandardTests.cs:65`
CRM `Debt: 167`, `Exceptions: 0` değişmez (AC-36). Bunların denetime alınması ayrı iştir (AUD-001 borç yalnız küçülür).

**Okumalar.** Görünürlük ve dışa aktarım okumadır; AUD-001 okuma denetimi istemez. Kişisel veri içeren dışa aktarımın
okuma günlüğü bugün yok ve FU02 eklemez (§20'ye aday değil — ayrı KVKK kararı).

**K2 sınıfı değil.** Hiçbir komut kimlik, rol / izin, kiracı durumu, GxP kaydı ya da KVKK özel nitelikli veri
değiştirmez. İzin hibesi betikle yapılır; Auth'un rol-izin denetimi o yolun kendi konusudur (betik `CreatedBy` işaretli
satır yazar, geri alma komutu belgede).

## Page Help (UXH-001)

Yeni sayfa yok. Hesaplar (`ACCOUNTS`) ve Kişiler (`CONTACTS`) sayfalarının bugün `Help.{KOD}.*` metni yok
(`frontend/Diten.Web/Resources/PageHelpResource.en.resx`'te iki kod için `Purpose` anahtarı yok); FU02 bu borcu
değiştirmez. Görünürlük kuralı kullanıcıya bilgi şeridiyle anlatılır (§11.1). Tur yok.

## Açık kararlar (OD)

Ayrıntı, gerekçe ve CT önerisi bu dalda yeni yazılan karar kaydındadır (`docs/records/decisions/2026-12/mod0149-fu02-owner-decisions-01.md`).
OD-1 ve OD-2 sahip kararıyla B seçeneğindedir; OD-3…OD-14 sahip kararıyla CT önerisi aynen (2026-12-15). OD-11'in yürütmesi (Auth sahibinin XMC-001 izni) açıktır.

| Kimlik | Konu | CT varsayılanı | Pakette |
|---|---|---|---|
| OD-1 | Koltuksuz / tüzel kişiliksiz read-all sahibi — **KARAR (sahip, 2026-12-15)** | bütün kiracı, `companyScope = tenant_wide`; sorulamazsa yine 503 | §3.5, §4.1, AC-21 |
| OD-2 | Ülkesiz / tanınmayan ülkeli kurum — **KARAR (sahip, 2026-12-15)** | her read-all sahibine görünür | §4.1, §4.2, AC-19 |
| OD-3 | Yetim kişi | kimseye görünmez | §4.1 |
| OD-4 | Öteki tarafı görünmeyen projeksiyon satırı | gösterilmez; hiyerarşi budanır | §2, AC-4 |
| OD-5 | Yazmada gövdedeki kayıt | denetlenmez (yalnız yol kaydı) | §3.3, AC-28 |
| OD-6 | my-accounts / filter-options K-5 hizalaması | bu FU'da yok | §2, AC-14 |
| OD-7 | Oluşturana görünmeyen yeni kurum | kabul | AC-28, Mobil notu |
| OD-8 | Ağaca giren tüzel kişilikler | silinmemiş hepsi, durumdan bağımsız | §3.5 |
| OD-9 | Başarım eşiği | p95 ≤ 1,5 sn, `COLLSCAN` yok | §4.3, AC-10 |
| OD-10 | Şablon / dışa aktarım kurum sayfası | kapsama girer | §2, AC-29 |
| OD-11 | Auth XMC-001 izni | DL-2 izin gelmeden başlamaz | §3.4, §5 |
| OD-12 | Dağıtım sırası (MOD-0168-FU01 seçicileri) | FU02 sonra ya da aynı sürüm | §7, Mobil notu |
| OD-13 | read-all sahibinde MDM okuma izni yok | 503; betik uyarır | §3.5, AC-22 |
| OD-14 | Ayrı yazma görünürlüğü | yok; yazma okumayı izler | §3.3 |

## Mobil notu (mobil ekip — Cihan)

> CRM'den mobil ekibe; FU02 main'e girip canlıya çıktığında geçerli olur. O güne kadar bugünkü yanıtlar geçerlidir.
> Ayrı dosya: `execution/domains/commercial-suite/work-packs/mobile/2026-12-12-account-contact-visibility/MOBILE-NOTE-MOD-0149-FU02-row-visibility.md`
> (bu bölümün kopyası; tek doğru kaynak bu pakettir). Atıflar salt okunur mobil kaynak kopyasından; iOS kaynağı kopyada
> yok — iOS etkisini mobil ekip ölçer.

1. **Kural sunucuda.** Temsilci yalnız güncel bölge atamalarının kapsadığı müşterileri ve onlara etkin bağlı kişileri
   alır; ekip lideri ekibininkileri de; ataması olmayan hiçbir şey almaz; `crm.account.read-all` / `crm.contact.read-all`
   sahibi şirket ağacının ülkelerini alır. Uygulamada süzgeç yazmayın; sunucunun döndürdüğünü gösterin.
2. **Davranışı değişen çağrılar.**
   - Android CRM modülü (`CRM/src/main/java/com/diten/crm/lookup/data/api/`): `CrmLookupApi.kt:48` (müşteri listesi),
     `:67` (müşteri ayrıntısı), `:71` (hiyerarşi), `:74` (müşterinin kişileri), `:78` (kişi arama), `:89` (kişi ayrıntısı),
     `:99` (kişi listesi), `:115` (kişi 360), `:122` (kişinin müşterileri).
   - Paylaşılan KMP istemcisi (`shared/src/commonMain/kotlin/com/diten/shared/network/`): `ErpCrmLookupClient.kt:59`,
     `:72`, `:75`, `:78`, `:81`, `:87`, `:97`, `:108`, `:111` — aynı dokuz çağrı.
   - MyPossibility: `PreOrderApi.kt:105` (`pickers/*` yokken eczane / depo seçicisinin geri düşüşü — `PreOrderWrite.kt:72`,
     `:114`); `TargetNameApi.kt:17`, `:20`, `:24` (ziyaret satırındaki müşteri / kişi adı ve kişi araması).
   - **Değişmeyen:** `api/crm/visit-plan/my-accounts` ve `api/crm/accounts/filter-options` (ziyaret planlamada
     "müşteri ekle" bugünkü gibi çalışır).
3. **Kapsam dışı kayıt = 404.** Müşteri / kişi ayrıntısı, hiyerarşi, 360 ve bağ uçları kapsam dışı kayıt için silinmiş
   kayıttaki 404'ün aynısını döner. Uygulama çökmez; ziyaret satırında ad yerine nötr yer tutucu ("Bilinmeyen müşteri"
   gibi kendi metniniz) gösterir, ayrıntıya gitmez. Yazma uçları da (müşteri düzenle) kapsam dışı kayıtta 404 döner.
4. **Ön sipariş geri düşüşü.** Sunucuda `pickers/*` yokken eczane ve depo listesi `api/crm/accounts?accountType=…`'den
   gelir; FU02 sonrası bu liste temsilcinin bölgesiyle daralır ve bölgesi olmayan depolar listeden düşer. CRM, FU02'yi
   MOD-0168-FU01 seçicileri canlıdayken dağıtır (OD-12); uygulamanın `pickers/*` yolunu kullanması yeterlidir.
5. **Boş liste ve neden.** Liste yanıtı eklemeli `data.visibility` taşır: `territoryStatus` (`assigned` | `unassigned` —
   `my-accounts`'taki değerlerle aynı), `companyScope` (`none` | `resolved` | `tenant_wide`), `countries`. Boş listede
   `territoryStatus = unassigned` ise "bölge atamanız yok" metninizi gösterin. `companyScope = tenant_wide`: read-all
   sahibinin Platform'da görev yeri (birincil koltuk / şirket) tanımlı değil, sunucu bütün kiracıyı döndürdü (OD-1);
   isterseniz "görev yeriniz tanımlı değil" bilgisini gösterin. Ülkesi boş ya da tanınmayan müşteri her read-all sahibine
   görünür (OD-2). Alan yoksa (eski sunucu) bugünkü gibi davranın.
6. **503 `crm_visibility_company_unavailable`.** Yalnız read-all sahiplerinde, Platform / MDM sorulamadığında; "tekrar
   deneyin" gösterin. Temsilci bu kodu almaz.
7. **Yeni müşteri.** Bölge ataması gelmeden oluşturulan müşteri oluşturana görünmez (OD-7): oluşturmadan sonra ayrıntıya
   gitmeyin; "oluşturuldu, bölgeye atanınca listede görünür" deyin.
8. **iOS.** Aynı uçları çağırıyorsa aynı maddeler geçerlidir; kaynak bu kopyada olmadığı için CRM ölçemedi.

## Teslim dilimleri

| dilim | ad | kapsadığı bölümler | gerekli kanıt seviyesi | plan yetenek kimliği | plan MVP |
|---|---|---|---|---|---|
| DL-1 | Bölge görünürlüğü ve okuma uçları — çekirdek (K-VIS-1/2/3; AC-1…AC-14; S-1…S-17) | Görünürlük çözücüsü, Hesap ve kişi okuma uçlarında kapsam, Liste yanıtına görünürlük bloğu, Görünürlük kuralı (karar tablosu), Mongo sorgusu ve toplamlar ile indeks, Liste yanıtının visibility alanı, Validation Rules, Failure Path to Verify, Acceptance Criteria, Test Expectations | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-2 | read-all ve şirket ağacı (K-VIS-4/5; AC-15…AC-25; S-18…S-27) — DL-1'e dayanır; OD-11 izni gelmeden başlamaz | Tümünü okuma izinleri (K-VIS-4), Şirket ağacı ve ülke kümesi (K-VIS-5), Ülke kodu normalleştirmesi, Authorization Convention, Gateway / API Routing Decision, Acceptance Criteria, Test Expectations | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-3 | Yazma 404'ü ve dışa aktarım (K-VIS-6; AC-26…AC-30; S-28…S-31) — DL-1'e dayanır | Yazma uçlarında 404 kapısı (K-VIS-6 CT varsayılanı), Hesap ve kişi okuma uçlarında kapsam, Audited Events (Denetlenen Olaylar), Acceptance Criteria, Test Expectations | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-4 | Web şeridi, yerelleştirme ve mobil not (K-VIS-7; AC-31…AC-35; S-32) — DL-1'e dayanır | Web Hesaplar ve Kişiler ekranları, CRM dışındaki ve öteki CRM ekranlarındaki seçiciler (etki), Layout & Shell Contract, Mobil notu (mobil ekip — Cihan), Acceptance Criteria | CT-E2 | plan kimliği yok | plan satırı yok |

Dağıtım kuralı: dört dilim ayrı iş paketleri olabilir ama **canlıya birlikte** çıkar (DL-1 tek başına çıkarsa bölgesi
olmayan yöneticiler boş liste görür). AC-36 ve AC-37 dört dilimin ortak kapanışıdır.

## Handoff

- **Sıradaki adım:** OD-1…OD-14 karara bağlandı (2026-12-15) → OD-11 için Auth sahibinden XMC-001 izni (DL-2'den önce) →
  CT-APR-02 bağımsız inceleme (yazandan ayrı oturum) → CT-APR-01 onay satırı (yüksek risk) → `ready-for-dev` sahip kararı.
- **E-0 ön ölçümü** (salt okuma, §17.3) OD-3 ve OD-13 cevabından önce yapılırsa sahip sayıları görerek karar verir;
  OD-1 / OD-2 sayıları (koltuksuz read-all sahibi, tanınmayan ülkeli kurum) dağıtımdan önce sahibe raporlanır.
- **Mobil ekibe:** "Mobil notu" bölümü / ayrı not dosyası (iletim sahibin kararı; FU02 dağıtımından önce).
- **Dağıtım:** MOD-0168-FU01 seçicilerinden sonra (OD-12); read-all hibeleri dağıtımdan önce (§18).
- Bu paket kod, commit, push ya da dağıtım izni değildir.
