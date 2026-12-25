---
id: MOD-0156-FU05
name: Distributor Self-Service Price Entry
parent: MOD-0156
parent_name: Price Lists & Discount Guardrails
siblings: MOD-0156-FU04 (Distributor Price Lists — gönderimin dönüştüğü liste) · MOD-0168-FU02 (Distributor As Seller) · MOD-0156-FU03 (Destination Country And Distributor In Discount Rules)
domain: commercial-suite
service: Diten.CrmService
frontend: frontend/Diten.Web (iki yeni ekran — ikisi de mockup yanıtını bekler, S-A)
shell: tenant (iç ekran); distribütör ekranının kabuğu kararlaştırılmadı (S-D)
golden_reference: compact
data_mode: server
screens: DistributorPriceSubmissions (iç gelen kutusu, yeni) · DistributorPortal (distribütör, yeni)
entity_base: EntityBase
status: draft
runtime_code_allowed: false
owner: module-pack-author
branch: feature/crm/mod-0156-fu05-distributor-price-entry
started: 2026-12-25
target: TBD (CT-APR-02 + ready-for-dev + CT-APR-01 sonrası)
form_field_count: 10
decision_ids: [K-DF-1]
predecessor: MOD-0156 (fiyat listesi) · MOD-0156-FU04 DL-1 (listenin sahibi, `EntryOrigin`)
consumers: MOD-0156-FU04 (kabul edilen gönderim distribütör listesi taslağı olur)
dependencies:
  - MOD-0156-FU04 (DL-1 — distribütör listesi; DL-2'den önce)
  - MOD-0360 (distribütör hesabı, girişi, hesap ↔ distribütör bağı — ayrı Auth paketi, henüz yok; DL-5'ten önce)
  - MOD-0032 (Gateway rota ve aktör izin listesi; DL-5)
  - MOD-0149 (Account — distribütör ve deposu; salt okuma)
  - MOD-0290 (MDM ürün) · MOD-0048 (para birimi) — yalnız kabul adımında, bizim kullanıcının yetkisiyle
  - MOD-0023 (dört göz onayı; değişmez)
---

# MOD-0156-FU05 — Distribütörün kendi fiyatını girmesi

> **TASLAK — kod izni vermez.** Sıra: CT-APR-02 bağımsız inceleme → `ready-for-dev` sahip kararı → aynı SHA'ya CT-APR-01
> onay satırı → kod. **Risk: yüksek** (şirket dışı kullanıcı, kiracı ve satır yalıtımı, Gateway).
>
> **Ne getirir:** distribütör kendi fiyatını ekrandan ya da Excel'le girip gönderir. Bizim ekip bakar; kabul ederse gönderim
> distribütör listesi taslağı olur ve bugünkü onaydan geçer. Distribütör yalnız kendi gönderimlerini ve listelerini görür.
>
> **Sahip kararı (2026-12-25):** «ikisi paralel ilerletelim» — bizim ekibin girişi (MOD-0156-FU04) ve bu iş birlikte yürür; biri
> ötekini bekletmez. **Karar kaydı:** `docs/records/decisions/2026-12/rc4-rc5-owner-decisions-01.md`.
>
> **Kod kanıtı:** `dosya:satır` atıfları `origin/main` 911ed3a72'den ölçüldü, 2026-12-25. Ölçülmeyen yerde "ölçülmedi" yazar.
>
> **Revizyon 1 (2026-12-25):** ilk sürüm.

## 0. Kimlik Geçidi ve Ev Kararı

| Kontrol | Sonuç | Kanıt |
|---|---|---|
| `verify_module_id.py . --check-id MOD-0156-FU05 --name "Distributor Self-Service Price Entry" --parent MOD-0156` | çıkış 0, `OK  MOD-0156-FU05: proven against Blueprint/registry.` | 911ed3a72, 2026-12-25 |
| Numara boş mu | Araç bunu ölçmez. Ayrı bakıldı: en yeni 120 dal / uzak ref'te bu numara yok | `git grep`, 2026-12-25 |
| Mükerrer | `--discover`: "distributor portal" → çıkış 0, bulgu yok; "distributor self service" ve "distributor user" → çıkış 3, tek bulgu Gateway'deki `self-service` ve `users` sözcükleri (başka iş), mükerrer değil | 2026-12-25 |

**Neden ayrı paket (MOD-0156-FU04'ün dilimi değil).**
1. Şirket dışından kullanıcı getirir: hesap türü, giriş, bağ ve Gateway izni Auth güvenlik işidir ve ayrı onaylayıcı ister (Ali).
2. MOD-0156-FU04 dış kullanıcı içermeyen bir liste işidir; aynı pakette olsalar o iş bu onayı beklerdi.
3. İnceleme konuları ayrıdır: orada doğru liste seçimi, burada dış kullanıcının neyi görebildiği.

**Üç parça, üç ev.** Gönderim, kabul ve iki ekran bu pakettedir. Hesap, giriş ve bağ **MOD-0360'ın ayrı takip paketidir**; numarası
burada uydurulmadı (S-B), §7.1 yalnız ondan bekleneni yazar. Gateway kodu MOD-0032 sahibinin ve `integration-agent`'ındır.

Kayıt defteri satırı bu pakette yazılmadı; CT işidir.

## 1. Module Summary

**Amaç.** Fiyatı bilen distribütördür. Bugün dosyayı bize gönderir, biz gireriz; gecikme ve yazım hatası buradan doğar.

**Hedef kullanıcı.** Distribütörün fiyat sorumlusu (şirket dışı); fiyatı alan bizim ekip; onaylayan ikinci kişi.

**Bugün.** Dış kullanıcı yok. CRM dış aktör türü tanımaz; Gateway `tenant_user` dışındaki aktörü kiracı uçlarında 403 ile durdurur
(`TenantResolutionMiddleware.cs:229-236`). Tedarikçi kullanıcısı için hesap türü ve bağ kaydı main'dedir; tedarikçi girişi, belirteci
ve Gateway izni değildir (MOD-0360-FU01 DL-2, DL-3).

**Akış.**
1. Distribütör taslak açar: elle, son listesinden kopyalayarak ya da Excel'le. Gönderir.
2. Bizim ekip gelen kutusunda açar; sistem ürünleri ve para birimini o anda denetler.
3. "Kabul et" bir `PriceList` taslağı üretir (`EntryOrigin = seller`); "geri gönder" nedenini distribütöre gösterir.
4. Taslak bugünkü onaya gider; kabul eden kişi onaylayamaz. Yayımlanınca distribütör sonucu görür.

**Kapsam dışı (adıyla):**

| Konu | Nerede |
|---|---|
| Distribütör hesabı, giriş, parola, e-posta kodu, bağ kurma ekranı | MOD-0360 takip paketi (S-B) |
| İnternete açılma koşulları (hız sınırı, güvenilir vekil) | MOD-0032 takip işi (MOD-0360-FU01 §20 FU-A) |
| Distribütörün stok, sipariş ya da satış görmesi | yok; ayrı istek gerekir |
| Distribütörün kendi ürün kodu | MOD-0156-FU04 §20 |
| Bildirim (yeni gönderim, geri gönderme) | S-E |

## 2. Ownership and Boundaries

| Bilgi | Sahip | Bu paket |
|---|---|---|
| Gönderim ve satırları | MOD-0156 (bu paket) | yazar |
| Fiyat listesi, onay | MOD-0156 | kabul adımında taslak üretir; başka yazma yok |
| Hesap ↔ distribütör bağı, giriş, belirteç | MOD-0360 (Auth) | belirteçteki değeri okur, saklamaz |
| Hesap ↔ çalışan bağı | MOD-0360-FU03 (taslak) | ilgisiz: distribütör çalışan değildir; o paket tedarikçi hesabını reddeder, distribütör türü de o listeye girmeli |
| Distribütör ve depo | MOD-0149 | okur |

## 3. Owned Objects

| Nesne | Değişiklik | Dilim |
|---|---|---|
| `DistributorPriceSubmission`, `DistributorPriceSubmissionRow` | yeni; koleksiyonlar `commercial_distributor_price_submissions`, `…_rows` | DL-1 |
| Distribütör uçları `api/commercial/distributor-portal/**` | yeni | DL-1, DL-3 |
| Dış aktör kapısı (CRM) | yeni: `distributor_user` yalnız bu uçlara girer; bu uçlara yalnız o girer | DL-1 |
| İzin anahtarları `commercial.distributor-prices.read`, `.submit` | yeni | DL-1 |
| İç uçlar `api/commercial/distributor-price-submissions/**` | yeni | DL-2 |
| `PriceList.SourceSubmissionId` | eklemeli alan | DL-2 |
| `DistributorPriceSubmissions` ekranı | yeni | DL-4 |
| `DistributorPortal` ekranı | yeni | DL-6 |

## 4. Entity Fields

### 4.1 Gönderim

| Alan | Tür | Zorunlu | Kaynak ve kural |
|---|---|---|---|
| `TenantId`, `LegalEntityId`, `DistributorAccountId`, `BindingId` | Guid | evet | **yalnız belirteçten**; gövdede ya da başlıkta gelen değer kullanılmaz |
| `SellerAccountId` | Guid | evet | listenin kimin için olduğu: distribütörün kendisi ya da alt hesabı olan depo |
| `Currency` | string | evet | üç büyük harf; kümede olup olmadığı kabulde denetlenir |
| `ValidFrom`, `ValidTo` | DateOnly, DateOnly? | evet, hayır | bitiş başlangıçtan önce olamaz |
| `Note` | string? | hayır | en çok 500; yalnız bizim ekip görür |
| `Status` | string | sunucu | `draft`, `submitted`, `returned`, `accepted`, `discarded` |
| `SubmittedBy`, `SubmittedAt` | string?, DateTimeOffset? | sunucu | gönderen hesabın kimliği |
| `ReviewedBy`, `ReviewedAt`, `ReturnReason` | string?, DateTimeOffset?, string? | sunucu / evet | neden zorunlu, en çok 500; distribütöre gösterilir, `ReviewedBy` gösterilmez |
| `PriceListId` | Guid? | sunucu | kabulde oluşan taslak |
| `FileName`, `FileSha256` | string? | sunucu | dosyanın kendisi saklanmaz (`PriceListImport` gibi) |

**Satır:** `RowNo`, `SkuCode` (bizim ürün kodumuz), `DepotPrice`, `PharmacistPurchasePrice`, `PublicPrice`, `VatRate`.
Görünen kayıt kodu yoktur; gönderim listenin sahibi ve başlangıç tarihiyle anılır (`PriceList` gibi).

### 4.2 Neden ayrı kayıt, neden doğrudan `PriceList` taslağı değil

1. CRM ürün, para birimi ve onay çağrılarını **çağıranın belirteciyle** yapar; servis kimliği yoktur
   (`MdmPricingDirectories.cs:239-247`, `GatewayClaimWorkflowClient.cs:12-16`). Dış kullanıcının belirteci bu servislerde reddedilir ve
   reddedilmelidir. Bu yüzden denetim, kabul adımında bizim kullanıcının belirteciyle yapılır.
2. `PriceList` kaydı ve DTO'su iç bilgi taşır (`CreatedBy`, onay turları, karar notları).
3. Reddedilen dış veri fiyat kayıtlarına hiç girmez.

### 4.3 Durum

| Olay | Önce → sonra | Kim |
|---|---|---|
| düzenle, satır yaz, dosya yükle | `draft` / `returned` → aynı | distribütör |
| gönder | `draft` / `returned` → `submitted` | distribütör |
| geri çek | `submitted` → `draft` | distribütör |
| sil | `draft` / `returned` → `discarded` | distribütör |
| geri gönder | `submitted` → `returned` (neden zorunlu) | bizim ekip |
| kabul et | `submitted` → `accepted` + liste taslağı | bizim ekip |

- Aynı `SellerAccountId` için tek `submitted` gönderim olur; ikincisi 409 `distributor_submission_open` (kısmi tekil indeks).
- Geçişler sürüm denetimlidir. Geri çekme ile kabul yarışırsa biri kazanır, öteki 409 alır.
- Kabul yinelenirse ikinci liste oluşmaz; ilk listenin kimliği döner.

### 4.4 Kabul

- Denetim: her satırın ürün kodu MDM'de bulunur, ürün emekli değildir, fiyatlar `PriceListItemValidator` kuralından geçer, para birimi
  kümededir, `SellerAccountId` hâlâ geçerlidir. Bir satır bile tutmazsa kabul 400 döner ve satır listesi görünür. **Kısmi kabul yok**:
  eksik liste distribütörün fiyatı değildir.
- Oluşan taslak: `SellerAccountId`, ülke hesaptan (MOD-0156-FU04 §4.2), `Kind = company`, `EntryOrigin = seller`, `SourceSubmissionId`;
  `CreatedBy` kabul eden kullanıcıdır, yani onu onaylayamaz (`WorkflowApprovalCore.cs:78-82`).
- Liste adını sunucu üretir: hesap kodu ve başlangıç tarihi. Distribütörün yazdığı metin ada girmez, çünkü ad temsilciye döner
  (`PriceListRef.Name`).
- `EntryOrigin = seller` taslakta kalemler kilitlidir: 409 `price_list_seller_items_locked`. Yanlış fiyat geri gönderilir ya da
  taslak silinir ve MOD-0156-FU04 yoluyla kendi listemiz girilir (yazar yorumu, S-G).
- Aynı gün başlayan yayımlı liste kuralı bugünkü gibi onay anında çalışır.

### 4.5 Distribütör ne görür, ne görmez

| Görür | Görmez |
|---|---|
| kendi gönderimleri, durumu, geri gönderme nedeni | başka distribütörün ya da şirketin hiçbir kaydı |
| kendisinin ve depolarının **yayımlı** listeleri: tarih, para birimi, kalemler | onaydaki ve taslak listeler, onay turu, karar notu, bizim kullanıcıların kimliği |
| bağlı olduğu şirketimizin adı, kendi depolarının adı | şirketimizin kendi fiyat listesi, iskonto / MF kuralı, maliyet, siparişler, temsilci ve eczane adı |

Dış yanıtlar için ayrı DTO yazılır; `PriceListDto` bu uçlardan dönmez.

## 5. Repo Scope

| Yol | Dilim |
|---|---|
| `services/Diten.CrmService/src/Diten.CrmService.Domain/Entities/Commercial/DistributorPriceSubmission.cs`, `PriceList.cs` (tek alan), depo arayüzleri | DL-1, DL-2 |
| `services/Diten.CrmService/src/Diten.CrmService.Persistence/` (depo, sınıf eşlemesi, indeks) | DL-1, DL-2 |
| `services/Diten.CrmService/src/Diten.CrmService.Application/Features/Commercial/DistributorPrices/` | DL-1, DL-2, DL-3 |
| `Features/Commercial/Pricing/PriceLists/PriceListItemWriter.cs` ve liste düzenleme handler'ı (kalem kilidi) | DL-2 |
| `services/Diten.CrmService/src/Diten.CrmService.Api/Controllers/Commercial/DistributorPortalController.cs`, `DistributorPriceSubmissionsController.cs`, dış aktör kapısı, `Program.cs` (`:145-147` arasına kapı) | DL-1, DL-2 |
| `Features/Commercial/Pricing/PricingPermissions.cs` ve CRM izin bildirimi | DL-1 |
| `services/Diten.CrmService/src/Diten.CrmService.Infrastructure/` (dış belirteç bilgisi, denetim aktör türü `CrmCentralAuditScope.cs:59-64`) | DL-1, DL-5 |
| `frontend/Diten.Web/` iç ekran; distribütör ekranı | DL-4; DL-6 |
| `services/Diten.CrmService/tests/`, `tests/architecture/audit-ledger/Diten.CrmService.md` | hepsi |

## 6. Protected Paths

`gateway/**` (yalnız `integration-agent`), `services/Diten.AuthService/**` (MOD-0360), `services/Diten.Building.Blocks/**` ve
`services/Diten.Platform/**` (XMC-001 izniyle ayrı iş), `services/Diten.MdmService/**`, `Features/Commercial/PreOrders/**`,
`_Layout.cshtml`, `.antigravity/**`.

## 7. Dependencies

| Bağımlılık | Durum | Bekleyen |
|---|---|---|
| MOD-0156-FU04 DL-1 (`SellerAccountId`, `EntryOrigin`) | taslak paket | DL-2 |
| MOD-0360 distribütör hesabı paketi (§7.1) | **yok; açılmadı** | DL-5, DL-6 |
| MOD-0360-FU01 DL-2 ve DL-3 (kapı deseni, Gateway izin listesi, `actor_type`'sız belirteç açığı) | main'de değil | DL-5 (örnek alınır) |
| Denetimde dış aktör türü: `CentralAuditActorTypes` yalnız platform, ortak, kiracı kullanıcısı ve sistem tanır (`ICentralAuditScope.cs:35-40`) | Building.Blocks + Platform işi, XMC-001 | DL-5 |
| `commercial.distributor-prices.*` anahtarlarının hiçbir kiracı rolüne kendiliğinden verilmemesi (`ExplicitGrantOnlyPermissions`) | Auth işi | DL-5 |
| Distribütör ↔ depo bağı (`Account.ParentAccountId`, K-DF-4) | alan var; doluluk ölçülmedi; sahip teyidi bekliyor | DL-1 |
| Denetim izi | var, `crm-merkezi-iletim`, yol b — engel yok | — |

### 7.1 Auth paketinden beklenen (bu paket kodlamaz)

Emsal MOD-0360-FU01'dir; kararları Ali'nindir. Bu paket yalnız şu sonuca dayanır:

- Ayrı hesap türü: kiracı kapısından giremez, kiracı rolü alamaz, çalışana bağlanamaz.
- Bağ: bir hesap ↔ kiracı × tek şirketimiz × tek distribütör hesabı. Birden çok bağı olan kişi girişte seçer.
- Belirteç: `actor_type = distributor_user`, `tenant_id`, `legal_entity_id`, `distributor_account_id`, `binding_id`; izin olarak **yalnız**
  `commercial.distributor-prices.read` ve `.submit`; rol yok; ömrü kısa.
- Bağ kaldırılınca yeni belirteç verilmez.

## 8. Runtime Constraints

- CRM Service 5061; Web Gateway (5000) üzerinden.
- Kapsam **yalnız belirteçten** gelir. `tenant_id`, `legal_entity_id`, `distributor_account_id` ya da `binding_id` yoksa veya geçersizse 403.
- Distribütör ucundan MDM, BRD, onay ya da başka servise çağrı yapılmaz.
- Sınırlar MOD-0156 içe aktarmasıyla aynı: 5 MB, 10.000 satır, en çok 4 ondalık (`PricingCommon.cs:13-14`).
- DL-1…DL-4 canlıya çıksa da distribütör ucu erişilmezdir: Gateway rotası DL-5'e kadar yoktur ve kapı `tenant_user`'ı geri çevirir.
- Soft delete; kiracı süzgeci her okumada.

## 9. Layout & Shell Contract

- İç ekran: `Layout = "_LayoutTenantShell"` her görünümde açıkça yazılır. UAS-001: yetkisiz kullanıcıya iskelet çizilmez.
- Distribütör ekranı: kiracı kabuğunu **kullanmaz** (menü, kullanıcı ve şirket bilgisi taşır). Kabuk ve adres S-D yanıtını bekler; DL-6
  bu yazılmadan başlamaz.

## 10. Backend File Convention

```text
Features/Commercial/DistributorPrices/
├── Commands/                     (sealed record)
├── Queries/
├── Handlers/CommandHandlers/     Create…, Update…, Submit…, Withdraw…, Discard…, Accept…, ReturnDistributorPriceSubmissionHandler
├── Handlers/QueryHandlers/       GetDistributorPortalScopeHandler, GetDistributorPriceSubmissionListHandler, …ByIdHandler
├── Validators/
└── DistributorPriceModels.cs     (dış ve iç DTO ayrı)
```

Handler ve doğrulayıcı adında `Command` / `Query` soneki yok. `Response<T>`.

## 11. Frontend File Contract

| Ekran | Dosyalar (compact) | Dilim |
|---|---|---|
| İç gelen kutusu `Views/Commercial/DistributorPriceSubmissions/` | `Index`, `Details` (satırlar, denetim sonucu, önceki listeyle fark, kabul / geri gönder), `_Filter`, `_DataTable`, `_IndexL10n`; oluşturma formu yok, çünkü kaydı distribütör açar | DL-4 |
| Distribütör `Views/DistributorPortal/PriceSubmissions/` | `Index`, `Create`, `Edit`, `Details`, `_Form`, `_Filter`, `_DataTable`, `_IndexL10n` | DL-6 |

Form alanları 10: kimin listesi, para birimi, başlangıç, bitiş, not; satırda ürün kodu, üç fiyat, KDV. `_CreateEditOffcanvas` ve
`_DetailsQuickView` kullanılmaz. Metinler 7 dil + nötr = 8 resx. **İki ekran da yenidir: mockup sorusu S-A.**

## 12. Validation Rules

| Alan | Kural | Yanıt |
|---|---|---|
| `sellerAccountId` | belirteçteki distribütör ya da üst hesabı o olan, silinmemiş depo | 404 (başkasınınki ile olmayan aynı) |
| `currency` | üç harf; kabulde BRD kümesi | 400; kabulde 400 / 503 |
| `validFrom`, `validTo` | başlangıç zorunlu; bitiş ≥ başlangıç | 400 |
| satır sayısı | gönderimde 1–10.000 | 400 |
| `skuCode` | zorunlu, en çok 64, gönderimde tekil | 400 `distributor_submission_rows_invalid`, satır numaralarıyla |
| fiyatlar, KDV | `PriceListItemValidator` | aynı |
| `note`, `returnReason` | en çok 500; neden zorunlu | 400 |
| gövdede kiracı, şirket, distribütör, durum | yok sayılır | — |

## 13. Failure Path to Verify

| Yol | Beklenen |
|---|---|
| başka distribütörün gönderimi ya da listesi (kimliği biliniyor) | 404, olmayanla aynı gövde |
| aynı distribütörün öteki şirketimizle olan kaydı | 404; belirteç tek şirket içindir |
| `tenant_user` belirteci distribütör ucunda | 403, izni olsa da |
| `distributor_user` belirteci başka CRM ucunda (`api/crm/resources/me` dahil) | 403; o uç bugün yalnız `[Authorize]` ister |
| belirteçte `distributor_account_id` yok | 403 |
| bağ kaldırıldı, belirteç daha dolmadı | belirtecin kalan ömrü kadar yazabilir; yayımlayamaz (S-C) |
| eşleşmeyen ürün kodu | gönderim olur; kabul 400 ve satır listesi; bizim ekip geri gönderir |
| MDM ya da para birimi kümesi okunamıyor | kabul 503, durum değişmez |
| geri çekme ile kabul aynı anda | biri olur, öteki 409 |
| kabul edilen liste onayda reddedildi | liste taslağa döner (bugünkü); distribütör "inceleniyor" görür; yeni gönderim açabilir |
| depo sonradan başka distribütöre bağlandı | eski distribütör yeni kayıt açamaz ve o deponun kayıtlarını görmez |

## 14. Authorization Convention

| Uç | Anahtar | Aktör |
|---|---|---|
| distribütör okuma | `commercial.distributor-prices.read` | yalnız `distributor_user` |
| distribütör yazma, gönderme, geri çekme, dosya | `commercial.distributor-prices.submit` | yalnız `distributor_user` |
| iç liste ve ayrıntı | `commercial.price-lists.read` (mevcut) | `tenant_user` |
| kabul, geri gönderme | `commercial.price-lists.import` (mevcut) | `tenant_user` |
| onay | `commercial.price-lists.publish` (mevcut) | `tenant_user`, kabul edenden başka |

PKS-001: üç parça, küçük harf. İki yeni anahtar yalnız dış belirteç içindir. Her uç `[HasPermission]` taşır; aktör denetimi onun yerine
geçmez, ona eklenir.

## 15. Gateway / API Routing Decision

Gateway değişikliği **gerekli**; `integration-agent` görevidir, bu paket yazmaz.

| Rota | Neden | Dilim |
|---|---|---|
| `/api/commercial/distributor-price-submissions` ve `/{everything}` → CRM 5061 | iç ekran; genel `/api/commercial/{everything}` rotası yok (`ocelot.json:3637-3891`) | DL-4'ten önce |
| `/api/commercial/distributor-portal/{everything}` → CRM 5061 | distribütör ekranı | DL-5 |
| `TenantResolutionMiddleware`: `distributor_user` yalnız bu yola ve kendi oturum uçlarına geçer | bugün 403 (`:229-236`) | DL-5 |

`actor_type` taşımayan belirteç bugün kiracı kullanıcısı gibi geçer; bunu MOD-0360-FU01 DL-3 kapatır ve DL-5 ondan önce açılmaz.

## 16. Acceptance Criteria

- [ ] AC-1 (zorunlu) — Kapsam yalnız belirteçten gelir: gövde, sorgu ve başlıktaki kiracı, şirket ya da distribütör değeri sonucu değiştirmez; eksik belirteç alanı 403 (S-1).
- [ ] AC-2 (zorunlu) — Başka distribütörün, başka şirketimizin ve başka kiracının gönderimi ile listesi okumada ve her yazmada 404 alır (gerçek Mongo ile) (S-2).
- [ ] AC-3 (zorunlu) — `distributor_user` bu uçlar dışındaki bütün CRM uçlarında 403 alır (uç envanteri reflection ile); `tenant_user` ve aktör türü olmayan belirteç distribütör uçlarında 403 alır (S-3).
- [ ] AC-4 (zorunlu) — `sellerAccountId` yalnız kendisi ya da kendi deposudur (S-4).
- [ ] AC-5 (zorunlu) — Durum tablosundaki geçişler çalışır, tabloda olmayan her geçiş 409 alır ve kayıt değişmez (S-5).
- [ ] AC-6 (zorunlu) — Aynı satıcı için ikinci bekleyen gönderim, eşzamanlı istekte de 409 alır (S-6).
- [ ] AC-7 (zorunlu) — Dış yanıtların hiçbirinde iç kullanıcı kimliği, onay turu, karar notu, kural, maliyet ya da yayımlanmamış liste yoktur; izinli alanlar kapalı listeyle sınanır (S-7).
- [ ] AC-8 (zorunlu) — Distribütör ucunun hiçbiri MDM, BRD ya da onay istemcisini çağırmaz (S-8).
- [ ] AC-9 (zorunlu) — Kabul, `EntryOrigin = seller`, doğru sahip, kaynak gönderim ve sunucunun ürettiği adla tek taslak oluşturur; yineleme ikinci liste oluşturmaz (S-9).
- [ ] AC-10 (zorunlu) — Tek satırı bile tutmayan gönderim kabul edilmez, liste oluşmaz ve hatalı satırlar döner (S-10).
- [ ] AC-11 (zorunlu) — Kabul eden kullanıcı listeyi onaylayamaz (403) (S-11).
- [ ] AC-12 (zorunlu) — `seller` kaynaklı taslağın kalemleri değiştirilemez (409); `own-team` taslağında bugünkü gibi değişir (S-12).
- [ ] AC-13 (zorunlu) — Geri gönderme nedeni zorunludur, distribütöre döner; gönderim düzeltilip yeniden gönderilir (S-13).
- [ ] AC-14 (zorunlu) — Distribütör Excel dosyası elle girişle aynı satır denetiminden geçer; dosya saklanmaz; sınır aşımı 400 (S-14).
- [ ] AC-15 (zorunlu) — Son yayımlı listeden kopyalama yalnız kendi satıcısının listesinden yapılır (S-15).
- [ ] AC-16 (zorunlu) — Sekiz yazma komutu denetim izi bırakır ve AUD-001 kapısı yeşildir (S-16).
- [ ] AC-17 (zorunlu) — İç ekran `_LayoutTenantShell` taşır, yetkisize iskelet çizmez, metinleri 8 resx dosyasındadır; kabul ve geri gönderme yetkisi olmayana düğme gösterilmez (S-17).
- [ ] AC-18 (zorunlu) — Gateway: `distributor_user` yalnız iki izinli yola geçer, başka her yolda 403; öteki aktörlerin sonucu değişmez (S-18).
- [ ] AC-19 (zorunlu) — Dış kullanıcının yazması merkezi denetimde kiracı kullanıcısı olarak görünmez (S-19).
- [ ] AC-20 (zorunlu) — İki dış anahtar hiçbir kiracı rolüne kendiliğinden verilmez (S-20).
- [ ] AC-21 (zorunlu) — Distribütör ekranı kiracı menüsü, kullanıcı ya da şirket seçici göstermez; yalnız kendi kayıtlarını listeler; 8 resx (S-21).

## 17. Test Expectations

| No | Sabotaj (üretim kodunda) | Kırmızıya dönen test |
|---|---|---|
| S-1 | Sabotaj: distribütörü gövdeden oku; ayrı koşuda eksik alanda 403'ü kaldır | AC-1 |
| S-2 | Sabotaj: kiracı, şirket ve distribütör süzgecini ayrı koşularda çıkar | AC-2 |
| S-3 | Sabotaj: dış aktör kapısını kaldır; ayrı koşuda `resources/me`'yi muaf tut | AC-3 |
| S-4 | Sabotaj: üst hesap denetimini kaldır | AC-4 |
| S-5 | Sabotaj: durum denetimini kaldır | AC-5 |
| S-6 | Sabotaj: tekil indeksi kaldır | AC-6 (gerçek Mongo ile) |
| S-7 | Sabotaj: dış uçtan `PriceListDto` dön | AC-7 |
| S-8 | Sabotaj: gönderimde ürün araması yap | AC-8 |
| S-9 | Sabotaj: adı distribütörün notundan üret; ayrı koşuda yineleme denetimini kaldır | AC-9 |
| S-10 | Sabotaj: eşleşmeyen satırı atlayıp taslağı oluştur | AC-10 |
| S-11 | Sabotaj: `CreatedBy` alanına distribütör hesabını yaz | AC-11 |
| S-12 | Sabotaj: kalem kilidini kaldır; ayrı koşuda her taslakta uygula | AC-12 |
| S-13 | Sabotaj: nedeni isteğe bağlı yap | AC-13 |
| S-14 | Sabotaj: dosya yolunda satır denetimini atla | AC-14 |
| S-15 | Sabotaj: kopyalamada satıcı denetimini kaldır | AC-15 |
| S-16 | Sabotaj: bir komutta denetim yazımını sil | AC-16 |
| S-17 | Sabotaj: Arapça resx dosyasından bir anahtarı sil; ayrı koşuda düğmeyi yetkisiz göster | AC-17 (Diten.Web.Tests) |
| S-18 | Sabotaj: izin listesine `/api/commercial/*` yaz | AC-18 (Gateway testleri) |
| S-19 | Sabotaj: bilinmeyen aktörü kiracı kullanıcısına çevir (bugünkü davranış) | AC-19 |
| S-20 | Sabotaj: anahtarlardan birini açık atama listesinden çıkar | AC-20 (Auth testleri) |
| S-21 | Sabotaj: distribütör ekranına kiracı kabuğunu ver | AC-21 (Diten.Web.Tests) |

DL-5 ve DL-6 ayrıca iki ayrı distribütör hesabıyla canlı denenir. İç liste için `verify_datatable_page.py`.

## 18. Ready-for-dev Checklist

- [x] Künye, doğrulama, hata yolu, yetki, Gateway, denetim bölümleri yazılı.
- [x] Sahip kararı: distribütörün kendi girişi paralel yürür (K-DF-1, 2026-12-25).
- [ ] S-A…S-H yanıtları (dilim bazında; DL-1'i yalnız S-B'nin belirteç alan adları etkiler).
- [ ] MOD-0360 takip paketi açıldı ve onaylandı (DL-5 öncesi).
- [ ] CT-APR-02 bağımsız inceleme.
- [ ] `ready-for-dev` sahip kararı ve aynı SHA'ya CT-APR-01 onay satırı.
- [ ] Kayıt defteri satırı (CT).

### Kararlar

| Karar | Kaynak | Pakette |
|---|---|---|
| Distribütör kendi fiyatını girer; bizim ekibin girişiyle paralel yürür | sahip, 2026-12-25 («ikisi paralel ilerletelim») | §1 |
| Excel ve elle giriş, ikisi de var | sahip, 2026-12-25 («2 türlü de olsun») | AC-14 |
| Yayımlamadan önce bizim ekipten biri onaylar; distribütör kural, maliyet ve başka fiyat görmez | CT kuralı, sahip teyidi bekliyor | §4.4, §4.5 |
| Ayrı paket; doğrudan liste değil gönderim kaydı; kısmi kabul yok; kalem kilidi | yazar yorumu, sahip teyidi bekliyor | §0, §4.2, §4.4 |

### Açık sorular

| No | Soru | Kime | Öneri | Bekleyen |
|---|---|---|---|---|
| S-A | İki yeni ekran (iç gelen kutusu, distribütör ekranı) için mockup yaptırılacak mı? | sahip | distribütör ekranı için evet (dışarıya açık ilk ekran); iç ekran mevcut liste standardıyla yapılabilir | DL-4, DL-6 |
| S-B | Distribütör hesabı, girişi ve bağı hangi MOD-0360 paketinde ve kimde? Tedarikçi kapısı mı genelleşir, ayrı kapı mı açılır? | Ali | ayrı takip paketi, aynı desen | DL-5, DL-6 |
| S-C | Bağ kaldırılınca belirtecin kalan ömrü kadar yazma kabul mü? Anlık kesmek için CRM'e servis kimliği gerekir; bugün yok | Ali | kabul: dış yazma hiçbir şey yayımlamaz | DL-5 |
| S-D | Distribütör hangi adresten girer, internete ne zaman açılır, hangi kabuk? | sahip + Ali | ayrı portal adresi; önce kapalı ağda deneme | DL-6 |
| S-E | Yeni gönderimde bizim ekibe, geri göndermede distribütöre e-posta gitsin mi? | sahip | evet, ayrı dilim | — |
| S-F | Bizden bir kişi mi yeter (kabul eden aynı zamanda onaylar), iki kişi mi? | sahip | iki kişi: bugünkü dört göz kuralı kodsuz çalışır | DL-2 |
| S-G | Ekibimiz distribütörün fiyatını düzeltebilsin mi, yalnız geri mi göndersin? | sahip | yalnız geri göndersin | DL-2 |
| S-H | Distribütör bizim ürün kodlarını ilk listede nereden bilecek? | sahip | son listesinden kopyalar; ilk liste için ekibimiz kod listesini verir | DL-6 |

## 19. Implementation Notes

- **Plan satırı verilmedi.** Paket istenirken plan yetenek kimliği ve plan MVP'si iletilmedi; dilim tablosu bunu yazar.
- MOD-0156-FU04 bu paketi beklemez; `seller` değerini kabul adımı yazar. Bizim ekip `seller` kaynaklı listeden yeni sürüm açarsa sürüm
  `own-team` olur (MOD-0156-FU04 AC-25) ve kilit ona uygulanmaz.
- Dış aktör kapısı tek yerdedir (kimlik doğrulamadan sonra, uçtan önce); CRM'e sonradan eklenen her uç kendiliğinden kapalıdır.
- `IActorContext.ActorName` kullanıcı kimliğidir (`HttpActorContext.cs:32`); S-11 bunun için yazıldı.
- Distribütör dosyası var olan ayrıştırıcıyla (`IPriceListFileParser`) okunur; eşleştirme adımı kullanılmaz, çünkü MDM'e gider.
- Mimari kapı: dış ya da temsilciye dönen yanıtta kampanya ve strateji adı yok.

## 20. Follow-up Items

- Bildirimler (S-E). · Bağ değişikliğini anında denetleme (S-C). · Distribütörün stok bildirimi — ayrı istek.

## 21. Audited Events

**Servisin denetim altyapısı bugün var mı?** Evet: `tests/architecture/audit-ledger/Diten.CrmService.md` `## İzler`,
`crm-merkezi-iletim`, yol b. Sekiz **yeni** komut vardır; defterdeki sayı ve AUD-001 kapısı ilgili dilimde güncellenir. Merkezi kayda
değişen alan adı yazma yolu (PR 578) CRM'de kurulu değil (`ICentralAuditFieldCatalog.cs:9`); bu paket kurmaz.

| Komut | Olay adı | Nesne (tür) | Yol | Değişen alanlar | İstisna |
|---|---|---|---|---|---|
| `CreateDistributorPriceSubmissionCommand` | Create | DistributorPriceSubmission | b | künye | — |
| `UpdateDistributorPriceSubmissionCommand` | Update | DistributorPriceSubmission | b | künye, satır sayısı | — |
| `UploadDistributorPriceSubmissionFileCommand` | Update | DistributorPriceSubmission | b | dosya özeti, satır sayısı | — |
| `SubmitDistributorPriceSubmissionCommand` | Update | DistributorPriceSubmission | b | durum | — |
| `WithdrawDistributorPriceSubmissionCommand` | Update | DistributorPriceSubmission | b | durum | — |
| `DiscardDistributorPriceSubmissionCommand` | Delete | DistributorPriceSubmission | b | durum | — |
| `ReturnDistributorPriceSubmissionCommand` | Update | DistributorPriceSubmission | b | durum, neden | — |
| `AcceptDistributorPriceSubmissionCommand` | Create | PriceList | b | kaynak gönderim, sahip, `entryOrigin` | — |

Fiyat değerleri merkezi kayda yazılmaz.

## 22. Page Help (UXH-001)

| Sayfa kodu | Adımlar | Dilim |
|---|---|---|
| `COMDISTPRICEINBOX` (yeni) | gönderim nedir; denetim sonucu; kabul ve geri gönderme; kim onaylar | DL-4 |
| `DISTPRICEPORTAL` (yeni) | nasıl girilir; Excel; geri gelirse ne yapılır | DL-6 |

Metinler 7 dilde. Tur gerekiyor mu: iç ekranda yok; distribütör ekranında mockup yanıtıyla birlikte karar verilir.

## Mobil notu

Mobil sözleşme değişmez.

## Teslim dilimleri

| dilim | ad | kapsadığı bölümler | gerekli kanıt seviyesi | plan yetenek kimliği | plan MVP |
|---|---|---|---|---|---|
| DL-1 | Gönderim kaydı, distribütör uçları, dış aktör kapısı (AC-1…AC-8, AC-15, AC-16) | Entity Fields, Validation Rules, Failure Path to Verify, Authorization Convention, Acceptance Criteria, Test Expectations, Audited Events | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-2 | Kabul ve geri gönderme (AC-9…AC-13, AC-16) | Entity Fields, Failure Path to Verify, Acceptance Criteria, Test Expectations, Audited Events | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-3 | Distribütörün Excel dosyası (AC-14, AC-16) | Validation Rules, Acceptance Criteria, Test Expectations, Audited Events | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-4 | İç gelen kutusu ekranı (AC-17) | Layout & Shell Contract, Frontend File Contract, Page Help (UXH-001), Acceptance Criteria | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-5 | Dışa açma: Gateway izni, denetim aktör türü, dış anahtarlar (AC-18…AC-20) | Dependencies, Gateway / API Routing Decision, Acceptance Criteria, Test Expectations | E5 | plan kimliği yok | plan satırı yok |
| DL-6 | Distribütör ekranı (AC-21) | Layout & Shell Contract, Frontend File Contract, Page Help (UXH-001), Acceptance Criteria | E5 | plan kimliği yok | plan satırı yok |

### Dilim tahmini ve bağımlılık

| Dilim | Beklediği | Boyut | Kod süresi (kod ajanı) |
|---|---|---|---|
| DL-1 | **hiçbir şey** | orta (~20 dosya, ~1.300 satır) | ~2 saat |
| DL-2 | DL-1; MOD-0156-FU04 DL-1; S-F, S-G | orta (~10 dosya, ~800 satır) | ~1,5 saat |
| DL-3 | DL-1 | küçük (~6 dosya, ~350 satır) | ~45 dk |
| DL-4 | DL-2; S-A; iç Gateway rotası | orta (~22 dosya, çoğu resx) | ~1,5 saat |
| DL-5 | DL-1; MOD-0360 takip paketi (S-B, S-C); MOD-0360-FU01 DL-3; Gateway ve XMC-001 izinleri | orta; başka modüllerde | tahmin edilmedi |
| DL-6 | DL-3, DL-5; S-A, S-D, S-H | orta (~28 dosya, çoğu resx) | ~2 saat |

Bu paketin fiyat akışındaki dilimleri MOD-0156-FU04 ile yan yana yürür; ortak sıra: karar kaydı § "Dilim sırası". Süre tahmindir;
derleme ve test dahildir, inceleme, onay ve ekran denemesi dahil değildir.

## Handoff

- **Sahibe:** S-A, S-D, S-E, S-F, S-G, S-H. DL-1 bunları beklemez.
- **Ali'ye:** S-B, S-C ve §7.1; MOD-0360 takip paketi açılmadan distribütör giremez.
- **CT'ye:** kayıt defteri satırı; CT-APR-02 incelemesi; `integration-agent` görevi (§15); XMC-001 izinleri (§6).
- Bu paket kod, commit, push ya da dağıtım izni değildir.
