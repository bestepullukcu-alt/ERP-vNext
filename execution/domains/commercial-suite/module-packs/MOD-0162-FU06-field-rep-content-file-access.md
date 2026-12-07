---
id: MOD-0162-FU06
name: Field Rep Content File Access
parent: MOD-0162
parent_name: Knowledge Base
siblings: MOD-0162-FU01 (Knowledge Content & Subject Taxonomy) · MOD-0162-FU01A / FU04 (KnowledgePath) · MOD-0162-FU01B / FU05 (Engagement Journey) · MOD-0162-FU01C / FU03 (Concept Graph) · MOD-0162-FU02 (Knowledge Content runtime + UI)
domain: commercial-suite
service: Diten.CrmService + Diten.Platform (yalnız DL-1 iç okuma ucu, XMC — FU06-K6)
frontend: frontend/Diten.Web
shell: tenant
golden_reference: none
entity_base: EntityBase
status: draft
runtime_code_allowed: false
owner: module-pack-author
branch: feature/crm/mod-0162-fu06-field-rep-content-file-access
started: 2026-12-07
target: TBD (sahip onayı + CT-APR-02 bağımsız inceleme + ready-for-dev geçişi sonrası)
form_field_count: 25
predecessor: MOD-0162-FU02 (KnowledgeContent, FileRef, katalog sorgusu, crm.knowledge.read) · MOD-0162-FU04 / WP-KP-2 / WP-KP-3 (KnowledgePath MLR turu ve yayın) · WP-VW-W6 PLT-W6-DOC (Platform iç anahtarlı uç emsali)
consumers: mobil saha uygulamaları (iOS / Android — katalog, "Doktora göster", eğitim kataloğu) · CRM Admin → Knowledge (Web, içerik formu ve ayrıntı sayfası)
dependencies:
  - MOD-0162 (parent — Knowledge Base SoR; KnowledgeContent bu FU'da genişler, yeniden şekillenmez)
  - MOD-0162-FU02 (ZORUNLU ÖNCÜL — KnowledgeContent, FileRef, liste sorgusu, izin anahtarları)
  - MOD-0162-FU04 + WP-KP-2 / WP-KP-3 (KnowledgePath MLR turu, KnowledgePathRevision, yayın durumu — DOC-3 MLR türetmesi OKUR)
  - MOD-0029-FU01 (Platform kontrollü belge ve sürüm modeli — ÜRETİCİ; bu FU'nun DL-1'i Platform'a yalnız iç okuma ucu ekler)
  - MOD-0018 (RBAC — yeni anahtar YOK; crm.knowledge.read saha rolüne CFG adımıyla verilir, FU06-K5)
  - DEV-0001 (Golden Reference Compact — mevcut içerik formu ve ayrıntı sayfası; yeni liste yok)
---

# MOD-0162-FU06 — Saha temsilcisinin içerik dosyasına erişimi

> **⛔ TASLAK — KOD YETKİSİ YOKTUR (`runtime_code_allowed: false`).**
> Bu paket bir planlama + hazırlık belgesidir. `ready-for-dev` geçişi ve kod izni AYRI sahip kararıdır; önce CT-APR-02
> bağımsız inceleme, sonra CT-APR-01 onay satırı gerekir. `@orchestrator` bu paketle kod yazamaz.
>
> **Ne getirir (FU06-K1 — tek paket, dört istek; FU06-K7 ile beşinci parça):**
> 1. **DOC-2** — temsilci içerik dosyasını CRM üzerinden açar: `GET api/crm/knowledge/contents/{contentId}/file` (bilgi) ve
>    `.../file/download` (akış, Range + ETag — DOC-4 bu uçta karşılanır). Yalnız yayımlanmış ve geçerli içerik; sunulan
>    sürüm içerikte kayıtlı sürümdür (FU06-K2). Platform'a yalnız CRM'in servis kimliğiyle okuduğu iç uç eklenir (FU06-K6).
> 2. **DOC-1** — katalog satırında dosya bilgisi (`file { … }` ya da `null`), Platform'a satır başına çağrı olmadan.
> 3. **DOC-6** — liste süzgeçleri: çoklu ürün, sayfalama, `updatedSince` (eklemeli; eski istemci etkilenmez).
> 4. **DOC-3** — "Doktora gösterilebilir" alanı: elle işaret + MLR onaylı içerik (FU06-K3; kesin kural K-FU06-4, KARAR).
> 5. **FU06-K7 kapsam eki** — `crm.knowledge.manage` izni olmayan kullanıcıya katalog listesi ve içerik ayrıntısı yalnız
>    yayımlanmış ve geçerlilik aralığındaki içeriği döndürür (bugün temsilci taslakları da listeleyebiliyor).
>
> **Kapsam dışı:** DOC-5 küçük resim (iş planı Faz G, FU06-K1), DOC-7 açılma kaydı (şimdilik yok), DOC-8 çevrimdışı
> saklama (mobile yazılı kural; kod işi yok).
>
> Kaynak: Mobil ekibin "Mobil Backend Beklentileri" belgesi rev 16 §3.7 (DOC-1…DOC-8); sahip kararları FU06-K1…FU06-K7 ve
> paket taslağının kararları K-FU06-1…K-FU06-8 ("İkinci tur"), K-FU06-9…K-FU06-10 ("Üçüncü tur") ve K-FU06-11…K-FU06-16
> ("Dördüncü tur", inceleme 57ac11ff sonrası) — hepsi Beste, 2026-12-07 —
> `docs/records/decisions/2026-12/mod0162-fu06-owner-decisions-01.md`. Kod atıfları `origin/main` b30aa12b2'den ölçüldü
> (2026-12-07); inceleme bulgularının (F-1…F-14) kapanış atıfları `origin/main` abfc43f0f'den ölçüldü.

## 0. Kimlik Geçidi ve Ev Kararı

| Kontrol | Sonuç | Kanıt |
|---|---|---|
| `verify_module_id.py . --check-id MOD-0162-FU06 --name "Field Rep Content File Access" --parent MOD-0162` | `OK MOD-0162-FU06: proven against Blueprint/registry.` | b30aa12b2, 2026-12-07 |
| `verify_module_id.py . --discover "knowledge content file download" --resource knowledge --sor "knowledge content file"` | çıkış 3 (inceleme gerekli); rapor-sha256 `3b09c68bb02ce0ce58ae1559cf04f84e3db51d165c2d3318ea250616bd78757b` | 607 satır; özet + bulgu satırları okundu (kısmi okuma) |
| Keşif bulgusu MOD-0162-FU01 / FU01A / FU02 (paket) | **Mükerrer değil — üst ve kardeş paketler.** FU02 `FileRef`'i işaretçi olarak tanımlar ve "dosya deposu burada açılmaz" der; bu FU işaretçinin çözülmesini ve temsilciye sunulmasını ekler, depo açmaz | `execution/domains/commercial-suite/module-packs/MOD-0162-FU02-knowledge-content-runtime-ui.md` |
| Keşif — blueprint / sor / registry / gateway / görev | 0 bulgu | keşif raporu ÖZET satırı |
| Elle arama: `contents/{contentId}/file`, `hcpFacing` | başka pakette / kayıtta yok (execution/, docs/records/) | `git grep`, b30aa12b2 |
| Mobil cevaplar dalı (`docs/crm/mobile-backend-answers-2026-12-07`, fddc8bbf4) | rol tablosu `crm.knowledge.read` → "Katalog; DOC-2 uçları gelince dosya indirme" der — bu FU ile uyumlu | ROL-VE-TEST-KULLANICISI.md satır 34, 69 (o dalda) |

**Ev kararı.** İş KnowledgeContent'in (MOD-0162-FU02) okuma yüzeyini ve bir alanını genişletir, Platform'la yeni bir iç
sözleşme kurar ve kendi onay döngüsünü ister (Platform dilimi XMC). FU02 `done`'dır; ona ek değil, ayrı FU. DOC-3'ün MLR
yarısı FU04'ün yol revizyonlarını okur; FU04'e tek eklemeli yazma vardır: revizyon gönderiminde adım anlık görüntüsüne
dosya sürümü (K-FU06-5, KARAR) — bu paketin DL-2'sinde; FU04'ün sahibi de Beste.

## 1. Module Summary

**Amaç.** Temsilci, ziyarette "Doktora göster" ve eğitim kataloğunda içeriğin dosyasını açabilsin. Bugün açamıyor:

- Katalog (`GET api/crm/knowledge/contents`) satırında yalnız `FileRef` metni var
  (`services/Diten.CrmService/src/Diten.CrmService.Application/Features/Knowledge/KnowledgeDtos.cs:24`); dosya adı, türü,
  boyutu, özeti yok.
- Dosyayı açmak Platform'un kullanıcı uçlarını ister: `.../controlled-documents/{documentId}/versions/{versionId}/download`
  `platform.document-management.controlled-documents.version.view` ister ve Range olmadan döner
  (`services/Diten.Platform/src/Diten.Platform.API/Controllers/DocumentManagementControlledDocumentsController.cs:121-127`,
  `:180`). Bu izin temsilciye QMS belgelerinin geneline erişim verir — FU06-K4 bunu yasaklar.
- CRM'in Platform'dan servis kimliğiyle kontrollü belge okuma yolu yok (ölçüldü: CRM'in tek iç belge istemcisi MOD-0262
  deposunu okur, `services/Diten.CrmService/src/Diten.CrmService.Infrastructure/Commercial/PlatformPreOrderDocumentStore.cs:21-40`).

Bu FU:

- Platform'a **iç, anahtarlı, kullanıcısız** bir okuma ucu ekler: kontrollü belge **sürümünün** bilgisi ve baytları,
  kiracı sabitli (DL-1; emsal PLT-W6-DOC, FU06-K6). Kullanıcı uçları değişmez.
- İçeriğe **sabitlenmiş dosya sürümü** kaydı ekler: içerik kaydedilirken seçilen belgenin o anki sürümü, yazarın kendi
  yetkisiyle çözülür ve sürüm bilgisiyle birlikte saklanır (FU06-K2). Katalog bu kayıttan okur (DOC-1, N+1 yok).
- CRM'e iki okuma ucu ekler (DOC-2 + DOC-4): yalnız `crm.knowledge.read`, yalnız yayımlanmış ve geçerli içerik, yalnız
  sabitlenmiş sürüm, Range / ETag.
- Katalog listesine eklemeli süzgeçler (DOC-6) ve "Doktora gösterilebilir" alanı (DOC-3) ekler; içerik formuna tek alan
  (+ K-FU06-8 kararıyla bir onay kutusu) gelir — yeni ekran yok.
- Katalog listesini ve içerik ayrıntısını `crm.knowledge.manage` izni olmayan kullanıcı için yayımlanmış + geçerli içerikle
  sınırlar (FU06-K7).

**Hedef kullanıcı.** Saha temsilcisi (canlıda `CrmUser`, FU06-K5) — okuma; içerik yazarı (`crm.knowledge.manage`) — alan ve
sürüm sabitleme; mobil ekip — sözleşme.

**Kapasite özeti.**

| Parça | Bugün | Bu FU sonrası |
|---|---|---|
| Katalog satırında dosya | `FileRef` metni | `file { documentId, versionId, versionNumber, fileName, mediaType, byteSize, checksum, uploadedAt }` ya da `null` |
| Dosyayı açmak | Platform `version.view` (QMS geneli) | CRM `crm.knowledge.read`, yalnız içeriğe bağlı sürüm |
| Sunulan sürüm | Web önizlemesi belgenin **güncel** sürümünü açar (`frontend/Diten.Web/Controllers/CRM/KnowledgeController.cs:173-189`) | içerikte **sabitlenmiş** sürüm (FU06-K2) |
| Range / ETag | yok | 206 / 416, `ETag` = SHA-256, `If-None-Match` → 304 |
| Liste süzgeçleri | tek `productId`, sayfalama yok | `productIds`, `page` / `pageSize`, `updatedSince` (eklemeli) |
| Doktora gösterilebilir | yok (mobil içerik türünden çıkarıyor) | elle işaret + MLR türetmesi, kaynağıyla |
| Temsilcinin gördüğü katalog | bütün durumlar (taslak, inceleme dahil; liste durum süzmüyor) | `crm.knowledge.manage` yoksa yalnız yayımlanmış + geçerli; ayrıntı aynı kuralla 404 (FU06-K7) |

## 2. Ownership and Boundaries

**Kapsam içi (CRM — Beste):**
- KnowledgeContent'e sabitlenmiş dosya sürümü ve doktora gösterilebilir alanları (§4), yazma komutlarında sabitleme (§3.2).
- İki CRM okuma ucu, katalog satırına `file`, liste süzgeçleri (§3.2, §4.4).
- DOC-3 etkin değer hesabı (MLR türetmesi — FU04 revizyonlarını okur, gönderimde adım anlık görüntüsüne dosya sürümü
  ekler; §4.3).
- Okuma görünürlüğü: `crm.knowledge.manage` olmayan çağırana liste ve ayrıntıda yalnız yayımlanmış + geçerli içerik
  (FU06-K7; §4.5).
- Sabitlenmemiş yayımlanmış içeriklerin salt-okunur listesi (K-FU06-1; §4.4 `filePinned` süzgeci).
- KnowledgeContent yazma komutlarına merkezi denetim bildirimi (AUD-001 geçiş kuralı; §21).
- Web içerik formu ve ayrıntı sayfası (§11), 7 dil.
- Mobil sözleşme notu (§11.4).
- MOD-0149 K-11 yerleşim testinin (`AccountLookupApiTests.cs`) beklenen listesine FU06'nın iki eylemi ve `RequireTokenTenantAttribute.cs`
  yorumu — XMC-001, sahip kararı K-FU06-14 (§5).

**Kapsam içi (Platform — onay Beste, FU06-K6; XMC-001):**
- Yalnız iç okuma ucu (§3.1): yeni denetleyici, yeni servis, izin listesi, LoginOnly / iç yol bekçi listeleri ve testleri.

**Kapsam dışı:**
- Platform'un kullanıcı uçları (kontrollü belge listesi, ayrıntı, sürüm, indirme) — **değişmez** (FU06-K6).
- DOC-5 küçük resim, DOC-7 açılma kaydı, DOC-8 çevrimdışı saklama kodu (FU06-K1 ve aynı gün kararları).
- Knowledge liste ekranı (Web DataTable) — K-FU06-7 kararı: dokunulmaz.
- Rol yetkisinin canlıda verilmesi kod değildir: CFG adımı (§19; FU06-K5).
- Yayımlanmış içeriğin dosyasının değiştirilmesini engellemek (§20; K-FU06-5 bunun yerine MLR türetmesini düşürür).
- `.antigravity/**`, `ocelot.json`, MOD-0029 belge yaşam döngüsü (askıya alma, emeklilik, yasal tutma), başka domain'ler.

**SoR sınırı:** dosya baytları ve sürüm kaydı Platform'da (MOD-0029) kalır; CRM yalnız sürüm **işaretçisini** ve o sürümün
değişmez bilgisini (ad, tür, boyut, özet) saklar — bayt kopyalamaz (FU02 sınırı, `KnowledgeContract.cs` sınırlama metni).
Hangi içeriğin temsilciye açılacağına CRM karar verir; Platform'un iç ucu karar vermez, yalnız kiracı ve bağlılık sınar.

## 3. Owned Objects

### 3.1 Platform iç okuma ucu

DL-1 — Platform, XMC (FU06-K6).

| Tür | Ad | Not |
|---|---|---|
| Controller | `InternalControlledDocumentVersionsController` (`Diten.Platform.API/Controllers/Internal/`) | `[AllowAnonymous]` + iç anahtar kapısı, `InternalDocumentRepositoryController` kalıbı (`services/Diten.Platform/src/Diten.Platform.API/Controllers/Internal/InternalDocumentRepositoryController.cs:85-121`) |
| Uç (bilgi) | `GET api/internal/document-management/controlled-documents/{documentId}/versions/{versionId}?tenantId=&sourceModule=` | yanıt §4.1 alanları; `ObjectKey` / `StorageProvider` asla dönmez |
| Uç (içerik) | `GET api/internal/document-management/controlled-documents/{documentId}/versions/{versionId}/content?tenantId=&sourceModule=` | akış; `enableRangeProcessing: true` (K-FU06-2, KARAR); `Content-Length` |
| Servis | `IInternalControlledDocumentVersionReader` + uygulama (`Application/Features/DocumentManagementControlledDocuments/Internal/`) | sıra: biçim (400) → kiracı var ve etkin (404) → `sourceModule` izin listesi (404) → `TenantScope.Begin` → belge + sürüm (404) |
| İzin listesi | `InternalControlledDocumentReadAccess` (`CRM` → okuma) | açık liste; başka modül 404 (emsal `InternalDocumentRepositoryAccess`, `services/Diten.Platform/src/Diten.Platform.Application/Features/DocumentRepository/Internal/InternalDocumentRepository.cs:45-79`) |
| DTO | `InternalControlledDocumentVersionDto` | §4.1 |

### 3.2 CRM dosya uçları ve katalog

DL-2 — CRM.

| Tür | Ad | Not |
|---|---|---|
| Uç (bilgi) | `GET api/crm/knowledge/contents/{contentId}/file` | `[HasPermission("crm.knowledge.read")]` + `[RequireTokenTenant]`; yanıt `Response<KnowledgeContentFileDto>` |
| Uç (akış) | `GET api/crm/knowledge/contents/{contentId}/file/download` | aynı iki öznitelik; başarıda ikili akış (zarf yok — Platform `StreamAsync` emsali), hatada `Response<T>` zarfı |
| Controller | `KnowledgeContentFilesController` (`Diten.CrmService.Api/Controllers/CRM/`) | yalnız iki eylem; mevcut `KnowledgeContentsController` değişmez (liste parametreleri hariç, §4.4) |
| Query | `GetKnowledgeContentFileQuery` + `GetKnowledgeContentFileHandler` (QueryHandlers/) | tüketilebilirlik + sabit sürüm + Platform bilgisi + bütünlük karşılaştırması |
| Query | `OpenKnowledgeContentFileQuery` + `OpenKnowledgeContentFileHandler` (QueryHandlers/) | yukarıdakinin aynısı + Range başlığını iletir, akışı döndürür. Koşullu başlıkları **CRM değerlendirir** (iç uç ETag üretmez): `If-None-Match` ve `If-Range` `"<PinnedFile.Checksum>"` ile karşılaştırılır; `If-Range` uyuşmazsa (ya da tarih biçimindeyse) `Range` Platform'a **iletilmez** ve tam gövde 200 döner (F-13; AC-11) |
| Port | `IControlledDocumentFileReader` (Application) | `GetVersionAsync`, `OpenContentAsync(range)`; servis kimliği |
| Adaptör | `PlatformControlledDocumentFileReader` (`Infrastructure/Knowledge/`) | `PlatformService:BaseUrl`, `X-Internal-Api-Key`, `sourceModule=CRM`, kullanıcı token'ı YOK (emsal `PlatformPreOrderDocumentStore`) |
| Port | `IKnowledgeFileVersionResolver` (Application) | kayıt anında sabitleme — **yazarın token'ıyla** Platform kullanıcı uçları; görme **ve indirme** hakkı ispatlanır (§4.1; K-FU06-11) |
| Adaptör | `GatewayKnowledgeFileVersionResolver` (`Infrastructure/Knowledge/`) | Gateway üzerinden, çağıranın `Authorization` / `X-Tenant-Id`'si iletilir (`services/Diten.CrmService/src/Diten.CrmService.Infrastructure/Artifacts/DocumentRepositoryCallerContext.cs:50-70` kalıbı) |
| Liste | `ListKnowledgeContentQuery`'e `ProductIds`, `Page`, `PageSize`, `UpdatedSince`, `FilePinned` (sonda, isteğe bağlı) | §4.4; `FilePinned=false` sabitlenmemiş içeriklerin salt-okunur listesi (K-FU06-1) |
| Okuma görünürlüğü | `KnowledgeContentVisibility.ReaderSeesOnlyConsumable(ICallerScope)` (Application, tek kural yeri) — `ListKnowledgeContentHandler` ve `GetKnowledgeContentHandler` kullanır | FU06-K7; §4.5. `ICallerScope.HasPermission` (`services/Diten.CrmService/src/Diten.CrmService.Application/Common/ICallerScope.cs:16`) |
| DTO | `KnowledgeContentDto` sonuna `File`, `HcpFacing`, `HcpFacingSetting`, `HcpFacingSource`; `KnowledgeContentListDto` sonuna `Page`, `PageSize` | eklemeli kuyruk (SCMM-13 / CL-BE-6 emsali) |
| Komut değişikliği | `CreateKnowledgeContentCommand`, `UpdateKnowledgeContentCommand`, `CreateContentVariantCommand` | `HcpFacingSetting` + `RepinFileVersion` (yalnız Update) eklenir; sabitleme §4.1. `CreateContentVariantCommand` ve `MarkTranslationAssessedCommand`'ı main'de hiçbir API ucu göndermez (yalnız komut, işleyici ve test dosyalarında geçer; ölçüldü abfc43f0f) — bu FU uç açmaz, ikisi işleyici düzeyinde sınanır (F-7; AC-13, AC-20) |
| Denetim bildirimi | yukarıdaki üçü + `ArchiveKnowledgeContentCommand`, `MarkTranslationAssessedCommand` | `ICentralAuditDeclaration` (§21) |
| Depo | `IKnowledgePathRevisionRepository.ListReleasedStepFilesAsync(tenantId)` | DOC-3 MLR türetmesi; tek sorgu, `PathId` + `ReleaseState.At` + `Snapshot.Steps` içinden `ContentId` + `FileVersionId` + `FileVersionRecorded` izdüşümü. Yol durumu (K-FU06-12) ve yol durum değişim anı (K-FU06-15) için kiracının yolları tek okumayla alınır — mevcut `IKnowledgePathRepository.ListAsync(tenantId)` (`services/Diten.CrmService/src/Diten.CrmService.Domain/Repositories/IKnowledgePathRepository.cs:16`; kullanılan alanlar `Id`, `PathStatus`, `ArchivedAt`, `UpdatedAt`) — liste başına iki sorgu, satır başına sorgu yok; yol deposuna yeni yöntem gerekmez |
| Anlık görüntü eki | `KnowledgePathRevisionStep.FileVersionId` (Guid?) + `FileVersionRecorded` (bool) — gönderimde içeriğin `PinnedFile.VersionId`'sinden yazılır (`services/Diten.CrmService/src/Diten.CrmService.Application/Features/Knowledge/Path/Review/KnowledgePathReviewSubmission.cs:71-78`) | K-FU06-5 (KARAR); eklemeli, eski revizyonda alan yok |

### 3.3 Doktora gösterilebilir alanı

| Tür | Ad | Not |
|---|---|---|
| Alan | `KnowledgeContent.HcpFacingSetting` | `auto` / `yes` / `no` (§4.3; K-FU06-4, KARAR) |
| Hesap | `KnowledgeHcpFacing.Evaluate(setting, mlrMatch)` (Application, saf) | tek kural yeri; liste ve ayrıntı aynı fonksiyonu kullanır |
| Sözleşme | `GET api/crm/knowledge/contract` değerler listesine `hcpFacingSettings` | form seçenekleri koddan değil sözleşmeden |

### 3.4 Web

| Tür | Ad | Not |
|---|---|---|
| Form | `Views/CRM/Knowledge/_Form.cshtml` "İçerik işaretçileri" bölümü | "Doktora gösterilebilir" seçimi + sabitlenmiş sürüm satırı + "Kaydederken belgenin güncel sürümünü kullan" kutusu (K-FU06-8, KARAR) |
| Ayrıntı | `Views/CRM/Knowledge/Details.cshtml` | etkin değer + kaynağı + sabitlenmiş sürüm; önizleme sabitlenmiş sürümü açar |
| Controller | `frontend/Diten.Web/Controllers/CRM/KnowledgeController.cs` | yeni alanların eşlemesi; `DocumentPreview` sabit sürümü kullanır (`?versionId=`) |
| Çeviri | `Resources/Views/CRM/Knowledge/KnowledgeIndex.{en,tr,fr,es,zh,ar,ru}.resx` | §11.3 |

## 4. Entity Fields

### 4.1 Sabitlenmiş dosya sürümü

`KnowledgeContent.PinnedFile` — yeni gömülü nesne (`KnowledgeContentFilePin`), isteğe bağlı. Platform'un sürüm kaydı
değişmezdir ("an ACTIVE version is never overwritten",
`services/Diten.Platform/src/Diten.Platform.Domain/Entities/DocumentManagement/ControlledDocumentVersion.cs:6-8`); bu yüzden
sabitlenmiş sürümün bilgisi kopyalanınca bayatlamaz.

| Alan | Tip | Zorunlu | Platform kaynağı (ölçüldü) |
|---|---|---|---|
| `DocumentId` | Guid | evet | `ControlledDocumentVersion.DocumentId` |
| `VersionId` | Guid | evet | `ControlledDocumentVersion.Id` |
| `VersionNumber` | int | evet | `ControlledDocumentVersion.VersionNumber` |
| `FileName` | string | evet | `ContentRef.FileName` |
| `MediaType` | string | evet | `ContentRef.MediaType` |
| `ByteSize` | long | evet | `ContentRef.ByteSize` (`services/Diten.Platform/src/Diten.Platform.Domain/Entities/DocumentManagement/ContentRef.cs:15`) |
| `Checksum` | string | evet | `ControlledDocumentVersion.Checksum` — yerel depolama geçidinde küçük harf onaltılık SHA-256 (`services/Diten.Platform/src/Diten.Platform.Infrastructure/Services/DocumentManagement/LocalFileSystemContentStorageGateway.cs:212`); tek uygulama bu |
| `UploadedAt` | DateTimeOffset | evet | `ControlledDocumentVersion.UploadedAt` |
| `PinnedAt` | DateTimeOffset | evet | CRM saati |
| `PinnedBy` | string | evet | yazar (`_actor.ActorName`) |

Kullanıcı yüzü sürüm modeli bu alanların hepsini zaten taşır (`DocumentVersionModel` + `ContentRefModel`,
`services/Diten.Platform/src/Diten.Platform.Application/Features/DocumentManagementControlledDocuments/DocumentManagementControlledDocumentsModels.cs:74-88`);
iç uç aynı alanları + `versionStatus` + `documentStatus` döner. Ölçülemeyen alan yok.

**Sabitleme kuralı (Create / Update / CreateContentVariant):**
1. `FileRef` boş ya da GUID değil → `PinnedFile = null` (eski serbest metin kabul edilmeye devam eder, §4.2).
2. `FileRef` GUID ve (yeni kayıt | `FileRef` değişti | `PinnedFile` yok | `RepinFileVersion = true`) → `IKnowledgeFileVersionResolver`
   **yazarın token'ıyla** `GET api/v1/document-management/controlled-documents/{id}` (`currentVersionId`) ve
   `.../versions/{currentVersionId}` okur, ardından **indirme hakkını ispatlar** (K-FU06-11, KARAR (a)): aynı token'la
   `.../versions/{currentVersionId}/download` çağrılır, yanıt `HttpCompletionOption.ResponseHeadersRead` ile açılır, yalnız
   durum kodu okunur ve gövde **okunmadan** atılır (200 → hak var; 403 → hak yok). Hepsi geçerse `PinnedFile`'ı yazar.
   Gerekçe: yazarın göremediği **ya da indiremediği** bir QMS belgesi GUID'iyle bağlanıp temsilciye indirilebilir
   yapılamasın (S-12). Ölçülen: sürüm okuması (`ControlledDocumentService.GetVersionAsync`) yalnız Katman 1 okuma +
   Katman 2 View uygular (`services/Diten.Platform/src/Diten.Platform.Application/Features/DocumentManagementControlledDocuments/Services/ControlledDocumentService.cs:463-472`),
   indirme ayrıca Katman 2 `DocumentAccessMatrixAction.Download` ister (aynı dosya `:573-581`) — bu yüzden görme yetmez.
   Kullanıcı indirme ucu indirme kararını akışı açmadan önce verir; uç mevcut (`DocumentManagementControlledDocumentsController.cs:121-127`)
   ve **değişmez** → Platform değişikliği gerekmez, DL-1 kapsamı büyümez. Bedel: Platform depolama akışını açar, CRM
   başlıktan sonra bağlantıyı kapatır (yalnız sabitleme anında, yazar başına bir istek). Platform kullanıcı uçları
   değişmez, yalnız tüketilir.
3. Diğer durumlarda `PinnedFile` dokunulmaz; Platform çağrılmaz (Platform kapalıyken başlık / etiket düzenlemesi çalışır).
4. Çözülemezse kayıt yazılmaz: belge / sürüm 404 ya da 403 → 400 `knowledge_file_document_not_found`; indirme ucu 403 →
   400 `knowledge_file_download_not_permitted` (K-FU06-11); Platform erişilemez → 503 `knowledge_file_dependency_unavailable`.
5. **Yan etki (F-8, bilinçli):** sabitlenmemiş eski içerikte (GUID `FileRef`, `PinnedFile` yok) kural 2 her kayıtta
   çalışır — yalnız başlık değişse bile. Belgeyi göremeyen / indiremeyen başka bir yazarın ya da Platform kapalıyken
   yapılan kaydı 400 / 503 ile düşer ve hiçbir alan yazılmaz. Bu, K-FU06-1'in kapalı-başarısız tercihinin sonucudur:
   sabitlenmemiş içerik ilk başarılı kayıtta sabitlenir; o zamana kadar düzenleme belgeye erişimi olan yazara ve
   Platform'un açık olmasına bağlıdır (§13, AC-13).

İndeks gerekmez (alan sorgu anahtarı değil). Yeni gömülü sınıf `RegisterClassMaps`'e eklenir (FU02 Guid alt türü dersi;
`services/Diten.CrmService/src/Diten.CrmService.Persistence/DependencyInjection.cs:600`).

### 4.2 FileRef biçimi

**Ölçülen (DOC-1 "fileRef biçimi belgelensin"):** `FileRef` yalnız **belge kimliği**dir (GUID, `D` biçimi); sürüm taşımaz.
Web formu belgeyi seçici ile yazar (`frontend/Diten.Web/Views/CRM/Knowledge/_Form.cshtml:267-269`), ayrıntı sayfası onu
`Guid.TryParse` ile okur (`frontend/Diten.Web/Controllers/CRM/KnowledgeController.cs:193`); eski kayıtlarda serbest metin
olabilir (`KnowledgeController.cs:479`). Varlık yorumundaki "documentId + versionId form" ifadesi
(`services/Diten.CrmService/src/Diten.CrmService.Domain/Entities/KnowledgeContent.cs:70-71`) gerçek değerle uyuşmaz.

**Bu paketin tasarımı (İkinci tur kaydında teyitli):** `FileRef` biçimi **değişmez** (belge kimliği); sürüm ayrı alanda (`PinnedFile.VersionId`)
durur. `documentId:versionId` biçimine geçmek bugünkü Web okumasını (`Guid.TryParse`) ve eski istemcileri bozardı. Varlık
yorumu DL-2'de ölçülen biçimle düzeltilir.

**Eski kayıt (GUID `FileRef`, `PinnedFile` yok) — K-FU06-1, KARAR (kapalı-başarısız):** katalogda `file: null`, indirmede
404 `knowledge_file_version_not_pinned`; yazar içeriği bir kez kaydedince sabitlenir (kural 2). Sabitlenmemiş içeriklerin
salt-okunur listesi: `GET api/crm/knowledge/contents?filePinned=false` (`FileRef` GUID olup `PinnedFile`'ı olmayan satırlar;
§4.4). Yeni ekran açılmaz; ayrıntı sayfası "Sürüm sabitlenmemiş" uyarısını gösterir (§11.2). Toplu sabitleme komutu YOK.

### 4.3 Doktora gösterilebilir kuralı

FU06-K3: "İkisi de: içerik sahibi elle işaretleyebilir; MLR onayı almış içerik de doktora gösterilebilir sayılabilir. Kesin
kural pakette yazılır ve incelemede sahibe teyit ettirilir." Teyit: K-FU06-4 ve K-FU06-5, KARAR (İkinci tur, Beste
2026-12-07). Aşağıdaki kural bağlayıcıdır.

| Alan | Tip | Zorunlu | Kural |
|---|---|---|---|
| `HcpFacingSetting` | string | evet (varsayılan `auto`) | `auto` · `yes` · `no`; alan içi kapalı küme; eski belge alanı taşımaz → `auto` okunur (okuma anı varsayılanı, yazım yok) |

**Etkin değer (`hcpFacing`, saklanmaz — okuma anında):**

| `HcpFacingSetting` | MLR eşleşmesi var mı? (aşağıdaki tanım) | `hcpFacing` | `hcpFacingSource` |
|---|---|---|---|
| `yes` | önemsiz | `true` | `manual` |
| `no` | önemsiz | `false` | `manual` (elle "hayır" MLR'yi geçersiz kılar — K-FU06-4) |
| `auto` | evet | `true` | `mlr` |
| `auto` | hayır | `false` | `none` |

**"MLR eşleşmesi" tanımı (ölçülen modelle):** içeriğin `Id`'si, `Status = approved`
(`services/Diten.CrmService/src/Diten.CrmService.Domain/Entities/KnowledgePathRevision.cs:223-229`) ve
`ReleaseState.State = released` olan (`withdrawn` değil, `KnowledgePathRevision.cs:184-196`) bir `KnowledgePathRevision`'ın
anlık görüntü adımlarında `ContentId` olarak geçer (`KnowledgePathRevision.cs:75-77`) **ve** revizyonun yolu (`PathId`)
**bugün yayımdadır**: `PathStatus = published` ve arşivsiz (K-FU06-12, KARAR (a)). Ölçülen gerekçe: yeni sürüm yayımlanınca
önceki yol `inactive` yapılır ama revizyonunun `ReleaseState`'i `released` kalır
(`services/Diten.CrmService/src/Diten.CrmService.Application/Features/Knowledge/Path/Release/KnowledgePathReleaseHandlers.cs:372-386`, `:408`);
yol arşivi revizyona dokunmaz (`services/Diten.CrmService/src/Diten.CrmService.Application/Features/Knowledge/Path/Handlers/KnowledgePathCommandHandlers.cs:755-762`).
Yalnız revizyona bakmak pasif ya da arşivlenmiş yolun eski onayını `mlr` saydırırdı. Revizyon onayı MOD-0023 MLR turudur
(`services/Diten.CrmService/src/Diten.CrmService.Application/Features/Knowledge/Path/Review/KnowledgePathReviewCore.cs:10-14`).
İddia (claim) onayı materyal onayı sayılmaz (iddia, metnin parçasıdır; materyalin kendisi değil).

**Dosya sürümü eşleşmesi — K-FU06-5, KARAR (b):** revizyon adımı bugün içeriğin `ContentVersion` metnini saklar, dosya
sürümünü saklamaz. Bu FU'dan sonra gönderilen her revizyonda adım anlık görüntüsü `FileVersionId` = içeriğin o anki
`PinnedFile?.VersionId` ve `FileVersionRecorded = true` taşır. Eşleşme kuralı:
- `FileVersionRecorded = true` → yalnız `adım.FileVersionId == içerik.PinnedFile?.VersionId` ise eşleşir (dosyasız onay ve
  dosyasız içerik `null == null` eşleşir). MLR'den sonra dosya değişirse ya da yeniden sabitlenirse eşleşme düşer —
  yeniden MLR gerekir.
- `FileVersionRecorded = false` (bu FU'dan önceki revizyonlar; alan yok) → `ContentId` ile eşleşir (öneri metnindeki "eski
  revizyon `ContentId` ile").

**Bugünkü mobil davranış (bilgi):** mobil gösterilebilirliği içerik türünden çıkarıyor (presentation, brochure,
clinical-summary, video, pdf, assembled-presentation). K-FU06-4 kararı: sunucu bu sezgiyi kullanmaz; mobil `hcpFacing`
geldiğinde kendi sezgisini bırakır (§11.4).

### 4.4 Katalog satırı ve süzgeçler

**DOC-1 — `file` nesnesi.** `KnowledgeContentDto.File` = `PinnedFile`'dan (`documentId, versionId, versionNumber, fileName,
mediaType, byteSize, checksum, checksumAlgorithm: "sha256", uploadedAt`); `PinnedFile` yoksa `null`. Durumdan bağımsız
doldurulur (yazar listesi de aynı uçtur); baytlara erişim ayrıca §14'te sınanır.

**Çözüm yolu seçimi:** kayıtta önbellek (sabitleme anında saklanan değişmez sürüm bilgisi). Seçilmeyenler ve nedeni:
- Satır başına Platform çağrısı — N+1; DOC-1'in kabul ölçütü ("satır başına iki ek istek kalkıyor") karşılanmaz.
- Toplu Platform çağrısı (liste başına bir) — N+1 yok ama katalog Platform'a bağımlı olur (Platform kapalı → katalog
  bozulur), iç uca toplu okuma eklenir ve her liste isteği Platform'a gider. Sürüm değişmez olduğu için canlı okuma bir şey
  kazandırmaz. Canlı durum (arşiv, silinme) indirmede zaten sınanır (§13).

**DOC-6 — süzgeçler (hepsi isteğe bağlı; yokken yanıt bugünküyle aynı):**

| Parametre | Kural |
|---|---|
| `productIds` | virgüllü GUID listesi, en çok 50; mevcut `productId` ile birleşim (VEYA); geçersiz GUID → 400 |
| `updatedSince` | ISO-8601; `max(CreatedAt, UpdatedAt, ArchivedAt, MlrChangedAt) >= updatedSince` olan satırlar (eşit dahil; istemci kimlikle tekilleştirir). `MlrChangedAt` (saklanmaz, okuma anında; K-FU06-15, KARAR (a)) = içeriği adımında taşıyan revizyonların `ReleaseState.At`'inin (yayın **ve** geri çekme anı — geri çekme aynı alanı yazar, `KnowledgePathReleaseHandlers.cs:579-581`) ve bu revizyonların yollarının durum değişim anının (`UpdatedAt` — yeni sürümle pasifleşme `KnowledgePathReleaseHandlers.cs:384-386`; `ArchivedAt`) en büyüğü; böyle revizyon yoksa yok sayılır. Böylece türetilen `hcpFacing` değişikliği (yayın, geri çekme, K-FU06-12 gereği yolun pasifleşmesi / arşivi) içeriğin `UpdatedAt`'i değişmese de artımlı yanıtta görünür (fazla satır dönebilir; eksik dönmez). Zamanla geçerlilik dışına düşmek değişiklik değildir — istemci `effectiveTo`'yu kendi uygular (§11.4). Okuyucu için yayımdan çekilen / arşivlenen satır yanıtta yoktur (§4.5); sunucu kaldırılan kimlik listesi ya da silinme kaydı döndürmez — kaldırma, oturumun ilk tam eşitlemesiyle öğrenilir (K-FU06-10, KARAR (b)) |
| `filePinned` | `false` → `FileRef` GUID olup `PinnedFile`'ı olmayan satırlar (K-FU06-1 listesi); `true` → `PinnedFile`'ı olanlar; geçersiz değer → 400. Görünürlük kuralı (§4.5) bu süzgeçten önce uygulanır |
| `page`, `pageSize` | yalnız ikisi birlikte verilince sayfalama; `page` ≥ 1, `pageSize` 1–200; sıra **değişmez alanlarla**: `CreatedAt` artan, eşitlikte `Id` artan (K-FU06-13, KARAR (a)) — sayfalar alınırken güncellenen satır yerinden oynamaz, yeni oluşturulan satır sona eklenir; `total` = süzülmüş toplam (sayfadan önce); `page` / `pageSize` yanıtta yankılanır. Kalan risk: sayfalar arasında bir satırın görünmez olması (yayımdan çekilme, arşiv) sonraki satırları bir sola kaydırabilir; istemci kuralı §11.4'te (`total` değişirse tam eşitleme baştan) |

Sayfalama yokken sıra ve `total` bugünkü gibidir
(`services/Diten.CrmService/src/Diten.CrmService.Application/Features/Knowledge/Content/Handlers/KnowledgeContentQueryHandlers.cs:99-100`).
Süzme bugünkü gibi bellek içindedir (FU02 kararı, `DateTimeOffset` sıralama tuzağı); sunucu tarafı sorgu bu FU'da değil (§20).

### 4.5 Okuma görünürlüğü

FU06-K7 (KARAR, kapsam eki). Bugün `crm.knowledge.read` sahibi her kullanıcı bütün durumları listeler ve ayrıntısını okur:
liste depodan bütün kiracı satırlarını alır ve durum süzmez
(`services/Diten.CrmService/src/Diten.CrmService.Application/Features/Knowledge/Content/Handlers/KnowledgeContentQueryHandlers.cs:30`),
ayrıntı yalnız kiracı ve kimlikle okur (`KnowledgeContentQueryHandlers.cs:132-136`).

**Kural (tek yer, `KnowledgeContentVisibility`):**
- Çağıranın `crm.knowledge.manage` izni **varsa** (yazar) → bugünkü davranış, değişiklik yok.
- **Yoksa** (okuyucu; temsilci dahil) → liste yalnız `IsConsumableAt(now)` olan satırları döndürür (`published`, arşivsiz,
  `EffectiveFrom <= now <= EffectiveTo`; `KnowledgeContent.cs:152-156`). Diğerleri listeden çıkar ve `total`'a sayılmaz;
  ayrıntı (`GET api/crm/knowledge/contents/{contentId}`) aynı kuralla 404 döner (başka kiracının kaydıyla aynı yanıt;
  varlık sızmaz).
- Okuyucunun gönderdiği `contentStatus`, `includeArchived`, `effectiveAt` süzgeçleri kuralı genişletemez: daraltır ya da
  boş sonuç verir (`contentStatus=draft` → boş liste; `effectiveAt` geçmiş bir an → kural `now` ile uygulanır, sonra
  `effectiveAt` süzgeci). `filePinned` okuyucu için yalnız tüketilebilir satırlar içinde süzer.
- İzin denetimi `ICallerScope.HasPermission` ile sunucuda yapılır; istemciden gelen hiçbir değer kuralı seçemez.

**Etkilenmeyenler (ölçüldü):**
- CRM içi okuyucular depoyu doğrudan kullanır, sorguyu değil (`ListKnowledgeContentQuery` / `GetKnowledgeContentQuery`
  yalnız `KnowledgeContentsController`'dan gönderilir); Campaign bağlantı okuyucusu (`IKnowledgeContentLinkageReader`), yol
  gönderimi ve yayın kuralları değişmez.
- Web Knowledge yazar sayfaları (`/CRM/Knowledge` liste, oluştur, düzenle, ayrıntı) `crm.knowledge.manage` sahibi için
  bugünkü gibidir (AC-30).

**Etkilenen Web sayfaları (ölçüldü; `crm.knowledge.manage` OLMAYAN kullanıcı için):** Knowledge liste sayfası
(`/CRM/Knowledge`, `frontend/Diten.Web/Controllers/CRM/KnowledgeController.cs:57` — `ReadPermission` ister) ve ayrıntı sayfası
(`/CRM/Knowledge/Details/{id}`, `KnowledgeController.cs:145` — `ReadPermission`): `crm.knowledge.read` sahibi okuyucu
listede yalnız tüketilebilir içeriği görür, taslak / yayımlanmamış içeriğin ayrıntısında 404 alır (içerik okuması boş
döner → `NotFound()`, `KnowledgeController.cs:146-147`; Web'de kod değişikliği yok, F-9). Ayrıca içerik API'sini kullanıcının token'ıyla
çağıran öteki CRM yazar sayfaları — yollar (`KnowledgePathsController.cs:182` içerik seçici; `KnowledgePathsController.Review.cs:393`,
`:550`, `:634`, `:699`, `:749` revizyon inceleme görünümü; `KnowledgePathsController.Studio.cs:145`, `:325`), iddialar
(`ClaimsController.cs:31`), kavramlar (`KnowledgeConceptsController.cs:352`). Bu kullanıcılar (`crm.knowledge.path.*`,
`crm.claim.*`, `crm.knowledge.concept.*` sahibi, `crm.knowledge.manage`'siz) yayımlanmamış ya da süresi geçmiş içeriği artık
göremez: seçicide yalnız tüketilebilir içerik (yol adımı zaten yayımlanmış içerik ister), inceleme görünümünde yayımdan
düşmüş içeriğin başlığı yerine kimliği görünür. İstisna yalnız `crm.knowledge.manage`'dir; `crm.knowledge.path.manage`,
`crm.knowledge.path.publish`, `crm.claim.manage`, `crm.knowledge.concept.manage` istisna değildir — bu yan etki kabul edildi
(K-FU06-9, KARAR (a), "Üçüncü tur").

## 5. Repo Scope

**DL-1 (Platform — Beste onayı, FU06-K6):**
- `services/Diten.Platform/src/Diten.Platform.API/Controllers/Internal/InternalControlledDocumentVersionsController.cs` (yeni).
- `services/Diten.Platform/src/Diten.Platform.Application/Features/DocumentManagementControlledDocuments/Internal/**` (yeni).
- LoginOnly / iç yol bekçi listeleri (yalnız yeni denetleyicinin satırı) ve testleri.
- `services/Diten.Platform/tests/Diten.Platform.Application.Tests/**` (yeni testler).

**DL-2 (CRM):**
- `services/Diten.CrmService/src/Diten.CrmService.Api/Controllers/CRM/KnowledgeContentFilesController.cs` (yeni),
  `KnowledgeContentsController.cs` (yalnız liste parametreleri), `Models/CRM/KnowledgeRequests.cs` (iki alan).
- `services/Diten.CrmService/src/Diten.CrmService.Application/Features/Knowledge/` — `Content/**` (sorgular, komut alanları,
  sabitleme, `Handlers/KnowledgeContentQueryHandlers.cs` görünürlük kuralı — FU06-K7), `KnowledgeDtos.cs`,
  `KnowledgeMapper.cs`, `Contract/KnowledgeContract.cs`, yeni `KnowledgeHcpFacing.cs`, yeni
  `Content/KnowledgeContentVisibility.cs`, `Path/Review/KnowledgePathReviewSubmission.cs` (yalnız adım anlık görüntüsüne dosya
  sürümü — K-FU06-5).
- `services/Diten.CrmService/src/Diten.CrmService.Domain/Entities/KnowledgeContent.cs` (iki alan + gömülü sınıf + yorum
  düzeltmesi), `Entities/KnowledgePathRevision.cs` (`KnowledgePathRevisionStep`'e iki eklemeli alan),
  `Repositories/IKnowledgePathRevisionRepository.cs` (bir yöntem).
- `services/Diten.CrmService/src/Diten.CrmService.Persistence/` (class-map, revizyon depo yöntemi + gerekirse indeks).
- `services/Diten.CrmService/src/Diten.CrmService.Infrastructure/Knowledge/` (iki adaptör), `DependencyInjection.cs`.
- K-11 yerleşim kuralının FU06'nın iki eylemine genişletilmesi (K-FU06-14, KARAR (a)):
  - `services/Diten.CrmService/src/Diten.CrmService.Api/Filters/RequireTokenTenantAttribute.cs` — **yalnız XML yorumu**: izinli
    eylemler listesine `KnowledgeContentFilesController`'ın iki eylemi (MOD-0162-FU06, K-FU06-14) eklenir; "öteki uçlar BL-324"
    cümlesi kalır. Öznitelik kodu (filtre davranışı) değişmez. Bugünkü yorum yalnız MOD-0149 U-1 / U-3 / U-4'e izin veriyor
    (`RequireTokenTenantAttribute.cs:13-16`).
  - `services/Diten.CrmService/tests/Diten.CrmService.Application.Tests/AccountLookup/AccountLookupApiTests.cs` — **MOD-0149'un
    test dosyası**; yalnız K-11 yerleşim testinin beklenen eylem listesine iki satır (`AccountLookupApiTests.cs:31-33` yorumu
    ve `:193` sonrası `Assert.Equal` listesi). **XMC-001:** başka modülün dosyasıdır; dokunuş sahip kararıyla (K-FU06-14,
    Beste) ve yalnız bu iki satır + yorumla sınırlıdır. Aynı gün MOD-0155-FU08 için de aynı karar verildi (K-FU08-5 (a));
    iki dal aynı listeye satır ekler — ikinci birleşen dal listeyi birleştirir, birinin satırını silmez.
- `tests/architecture/audit-ledger/Diten.CrmService.md` — yalnız `## Bilinen borç`'tan beş satır çıkar.
- `services/Diten.CrmService/tests/**`.

**DL-3 (Web):**
- `frontend/Diten.Web/Views/CRM/Knowledge/_Form.cshtml`, `Details.cshtml`; `Controllers/CRM/KnowledgeController.cs`;
  `Models/CRM/KnowledgeViewModels.cs`; `wwwroot/assets/js/CRM/Knowledge/form.js`;
  `Resources/Views/CRM/Knowledge/KnowledgeIndex.*.resx` (7 dil); Web testleri.

## 6. Protected Paths

- `.antigravity/**` (kullanıcı onayı).
- `gateway/Diten.ApiGateway/**/ocelot.json` (yalnız integration-agent; bu FU rota gerektirmez, §15).
- `services/Diten.Platform/**` — §5 DL-1 listesi DIŞINDA; özellikle
  `Controllers/DocumentManagementControlledDocumentsController.cs` ve `ControlledDocumentService` (kullanıcı yolu, FU06-K6),
  `IContentStorageGateway` ve uygulaması, `InternalDocumentRepository*` (PLT-W6-DOC).
- `services/Diten.AuthService/**` (rol yetkisi CFG adımı, kod değil).
- FU04 / KP-2 / KP-3 kodu (`Features/Knowledge/Path/**`) — §5'teki iki dokunuş (gönderimde adım anlık görüntüsüne dosya
  sürümü, revizyon depo okuma yöntemi) DIŞINDA değişmez; MLR turu, yayın, geri çekme kuralları aynen kalır (K-FU06-5).
- Web Knowledge liste ekranı: `Views/CRM/Knowledge/Index.cshtml`, `_DataTable.cshtml`, `_Filter.cshtml`,
  `wwwroot/assets/js/CRM/Knowledge/index.js` (K-FU06-7, KARAR: eklenmez; K-FU06-16: liste küçük görseli güncel sürümde kalır).
- `wwwroot/assets/js/CRM/KnowledgePaths/form.js` (K-FU06-16, KARAR (a): yol formu önizlemesi güncel sürümde kalır).
- `AccountLookupApiTests.cs` ve `RequireTokenTenantAttribute.cs` — §5'teki K-FU06-14 dokunuşu DIŞINDA değişmez (MOD-0149).
- `_Layout.cshtml`, Archive.

## 7. Dependencies

| Bağımlılık | Ne için | Durum |
|---|---|---|
| Platform kontrollü belge ve sürüm modeli (MOD-0029-FU01) | sürüm bilgisi + bayt | var (main) |
| Platform iç anahtar (`AuthService:InternalApiKey`) + `/api/internal` kiracı çözümleme atlaması | DL-1 kapısı | var (`services/Diten.Platform.Common/src/Diten.Platform.Common/Tenancy/TenantResolutionMiddleware.cs:294`) |
| CRM `PlatformService:BaseUrl` + iç anahtar ayarı | DL-2 istemcisi | var (`PlatformPreOrderDocumentStore.cs:34-40` kullanıyor) |
| CRM merkezi denetim iletici (`crm-merkezi-iletim`, yol b) | AUD-001 | var — defterin `## İzler` tablosunda kabul edilmiş iz (`tests/architecture/audit-ledger/Diten.CrmService.md:18`) |
| KnowledgePath MLR turu + yayın (WP-KP-2 / KP-3) | DOC-3 türetmesi | var (main) |
| `crm.knowledge.read` saha rolünde (`CrmUser`) | DOC-2 kabul ölçütü | **CFG adımı** (FU06-K5); bugün yalnız yerel 97c5 Admin tohumunda (`services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/DataSeeder.cs:1502`) |
| Gateway `/api/crm/knowledge/{everything}` GET | iki yeni uç | var (`gateway/Diten.ApiGateway/ocelot.json:4128-4145`); Range / 206 geçişi ölçülmedi (§15) |

## 8. Runtime Constraints

- **Port ve yol.** CRM 5061, Platform 5057, Gateway 5000 (`AGENTS.md` §3). Mobil ve Web CRM uçlarını Gateway'den çağırır;
  CRM Platform iç ucunu `PlatformService:BaseUrl` ile **doğrudan** çağırır (iç uç Gateway yüzeyinde değil).
- **Kimlik.** CRM uçları kullanıcı JWT'si + `[RequireTokenTenant]`: token'da `tenant_id` yoksa 400 (K-11 emsali,
  `services/Diten.CrmService/src/Diten.CrmService.Api/Filters/RequireTokenTenantAttribute.cs:7-16`). Gerekçe: iç uç kiracıyı
  CRM'in verdiği `tenantId`'den alır; token'sız kiracı yolları (başlık, alt alan, geliştirme düşüşü) bu okumanın kiracısını
  seçemesin. K-11 yerleşim kuralı (yalnız eylem, denetleyici ya da genel filtre değil) bu iki eyleme genişler — K-FU06-14,
  KARAR (a); yerleşim testi MOD-0149'un `AccountLookupApiTests.cs`'inde (§5).
- **Kiracı.** CRM içerik okuması `(tenantId, contentId)`; başka kiracının içeriği 404. Platform iç ucu `TenantScope.Begin`
  ile sabitler (`InternalDocumentRepository.cs:207` emsali); başka kiracının sürümü 404 (sızıntısız).
- **Koşullu istek (F-13).** Platform iç ucu `ETag` / koşullu başlık işlemez; CRM işler. `ETag` = `"<PinnedFile.Checksum>"`.
  `If-None-Match` eşleşirse 304 (Platform içerik ucu çağrılmaz; tüketilebilirlik ve sürüm denetimi önce yapılır). `Range`
  ile birlikte `If-Range` gelirse CRM onu sabit özetle karşılaştırır: eşleşirse `Range` iç uca iletilir (206); eşleşmezse
  ya da `If-Range` tarih biçimindeyse `Range` **iletilmez**, tam gövde 200 döner.
- **Akış.** CRM baytları belleğe almaz: Platform yanıtı `ResponseHeadersRead` ile açılır ve istemciye aktarılır. Platform
  dosya sınırı varsayılan 256 MB (`services/Diten.Platform/src/Diten.Platform.Application/Contracts/DocumentRepository/ContentStorageOptions.cs:25`);
  ara belleğe almak bu boyutta kabul edilemez — K-FU06-2 (KARAR: iç uç aralığı işler, CRM aktarır).
- **Süre.** Bilgi çağrısı 5 sn + bir geçici yeniden deneme (502 / 503 / 504); içerik çağrısında yalnız başlıklar için 10 sn,
  gövde için toplam süre sınırı yok (iptal belirteci istemciye bağlı).
- **Zarf.** Bilgi ucu `Response<T>`; indirme başarıda ikili akış, hatada zarf (Platform `StreamAsync` emsali,
  `DocumentManagementControlledDocumentsController.cs:166-181`).
- **Soft delete.** Yeni saklanan alanlar `KnowledgeContent` içindedir; yeni koleksiyon yok; fiziksel silme yok.

## 9. Layout & Shell Contract

- `shell: tenant`; **yeni sayfa YOK** (ask-mockup kuralı: yalnız mevcut forma bir alan; yeni ekran açılmaz).
- Değişen görünümler mevcut atamalarını korur: `Views/CRM/Knowledge/Create.cshtml`, `Edit.cshtml`, `Details.cshtml` →
  `Layout = "_LayoutTenantShell"` (ölçüldü: `Create.cshtml:7`, `Edit.cshtml:7`, `Details.cshtml:7`). `_Form.cshtml` kısmi
  görünümdür, `Layout` atamaz.
- Yetkisiz kullanıcı: `crm.knowledge.manage` yoksa form alanı çizilmez (form zaten çizilmez); yönlendirme yok (UAS-001).
- Sayfa yardım metni: Knowledge sayfası borç defterinde (`docs/roadmap/backlog/page-help-ledger.md`, `KNOWLEDGE` satırı); bu
  FU yeni sayfa açmadığı için borcu artırmaz, kapatmaz.

## 10. Backend File Convention

Golden Reference birebir: `Commands/` + `Handlers/CommandHandlers/`, `Queries/` + `Handlers/QueryHandlers/`, ayrı dosyalar;
`Response<T>` zarfı; FluentValidation hattı. Knowledge özelliğinin mevcut düzeni (tek dosyada komut / sorgu grupları,
`Content/Commands/KnowledgeContentCommands.cs`) korunur: yeni sorgular `Content/Queries/KnowledgeContentFileQueries.cs`, yeni
işleyiciler `Content/Handlers/KnowledgeContentFileHandlers.cs`. Platform tarafı `Internal` klasör emsaline uyar. İşleyici
adlarında `Command` / `Query` soneki yok.

## 11. Frontend File Contract

`golden_reference: none` — bu FU DataTable kurmaz ve listeye dokunmaz (K-FU06-7, KARAR: sütun / süzgeç eklenmez). Değişen
yüzeyler mevcut Compact sayfalardır (DEV-0001): yeni dosya YOK. Bilgi: liste bugün
`verify_datatable_page.py . --area CRM --module Knowledge --api-profile proxy` ile **10 sapma** veriyor (veri modu
bildirilmemiş, eski iskelet, `offcanvasDetailsPreview` yok, 7 toplu işlem kontrolü — liste arşiv-yalnız olduğu için toplu
silme yok); liste dosyalarına dokunulmadığı için BL-440 protokolü işlemez.

### 11.1 İçerik formu

`_Form.cshtml` — "İçerik işaretçileri" bölümü (`_Form.cshtml:251-253`), mevcut Compact form.
- Yeni alan: "Doktora gösterilebilir" — seçim: `Otomatik (MLR onayına göre)` / `Evet` / `Hayır`; seçenekler sözleşmeden
  (`hcpFacingSettings`), sabit liste yok.
- Belge seçicinin altında salt okunur satır: "Sabitlenmiş sürüm: v{n} · {fileName} · {boyut}"; belgenin güncel sürümü daha
  yeniyse "Belgenin daha yeni bir sürümü var (v{m})" bilgi rozeti.
- Kutu: "Kaydederken belgenin güncel sürümünü kullan" (`RepinFileVersion`) — K-FU06-8, KARAR; yazar bilerek seçer, varsayılan
  işaretsiz.
- `form_field_count: 25` = bugünkü 23 alan (ölçüldü: `_Form.cshtml`'de 23 farklı `asp-for`) + 2.
- "?" yardım metni: Knowledge formu için yardım yok (borç defterinde); bu FU'nun yeni alanı için `title` ipucu 7 dilde.

### 11.2 Ayrıntı sayfası

`Details.cshtml` — mevcut sayfa.
- "Doktora gösterilebilir: Evet / Hayır" + kaynak rozeti (`Elle` / `MLR onayı` / `—`).
- "Sabitlenmiş sürüm: v{n}, SHA-256 ilk 12 hane"; sabitlenmemişse "Sürüm sabitlenmemiş — içeriği kaydedin" uyarısı.
- Önizleme (`Details.cshtml:41-45`) sabitlenmiş sürümü açar: `DocumentPreview` bugün belgenin **güncel** sürümünü çözer
  (`KnowledgeController.cs:178`); `?versionId=` ile sabit sürüm (yazarın Platform yetkisiyle — Web proxy yolu değişmez).
- **`versionId`'siz çağrı güncel sürümü açmaya devam eder (K-FU06-16, KARAR (a); F-6):** liste küçük görseli
  (`frontend/Diten.Web/wwwroot/assets/js/CRM/Knowledge/index.js:69`) ve yol formu önizlemesi / kapağı
  (`frontend/Diten.Web/wwwroot/assets/js/CRM/KnowledgePaths/form.js:111`, `:123`) `document-preview`'ı `versionId` olmadan
  çağırır ve belgenin güncel sürümünü gösterir. Bu ayrışma kabul edildi: ikisi yazar araçlarıdır; temsilciye her zaman
  sabitlenmiş sürüm sunulur (DOC-2 uçları). `index.js` ve `KnowledgePaths/form.js` değişmez; yalnız ayrıntı sayfası sabit
  sürüme geçer.

### 11.3 Çeviri

Kiracı modülü → 7 dil (en, tr, fr, es, zh, ar, ru); `KnowledgeIndex.*.resx`.
- Anahtarlar: `HcpFacing`, `HcpFacingHint`, `HcpFacingAuto`, `HcpFacingYes`, `HcpFacingNo`, `HcpFacingSourceManual`,
  `HcpFacingSourceMlr`, `HcpFacingSourceNone`, `PinnedFileVersion`, `NewerDocumentVersionAvailable`, `RepinFileVersion`,
  `FileVersionNotPinned`, `FileDocumentNotFound`, `FileDownloadNotPermitted` (K-FU06-11), `FileDependencyUnavailable`.
- CRM hata kodları (`knowledge_file_*`) Web'de bu anahtarlara eşlenir; çevrilmemiş ham kod görünmez.
- Yeni izin anahtarı yok → `Perm.Entity` satırı yok.

### 11.4 Mobil sözleşme notu

Mobil ekibe yazılı iletilecek sözleşme (DL-2 kabulünden sonra; metni bu bölümdür, ayrı belge DL-2 E2'de üretilir):

- **Katalog:** `GET api/crm/knowledge/contents?contentStatus=published&includeArchived=false&effectiveAt=…` (bugünkü çağrı) +
  isteğe bağlı `productIds=a,b`, `page`, `pageSize`, `updatedSince`, `filePinned`. Satırda yeni alanlar: `file` (nesne ya da `null`),
  `hcpFacing` (bool), `hcpFacingSource` (`manual` | `mlr` | `none`). Eski alan `fileRef` kalır (belge kimliği; sürüm değil).
- **Görünürlük (FU06-K7):** `crm.knowledge.manage` olmayan çağıran (temsilci) katalogda ve tekil okumada
  (`GET api/crm/knowledge/contents/{contentId}`) yalnız yayımlanmış ve geçerlilik penceresindeki içeriği görür; ötekiler
  listede yoktur, tekil okumada 404'tür. Gönderilen `contentStatus` / `includeArchived` kuralı genişletemez.
- **Dosya bilgisi:** `GET api/crm/knowledge/contents/{contentId}/file` → `file` nesnesi + `downloadPath`.
- **İndirme:** `GET api/crm/knowledge/contents/{contentId}/file/download`; `Range: bytes=…` → 206; `If-None-Match: "<sha256>"` →
  304; `ETag` = `"<checksum>"` (küçük harf onaltılık SHA-256); `If-Range` farklı ETag ya da tarih → `Range` yok sayılır, tam
  gövde 200 (yarım dosya yeni sürümle birleştirilmez). Platform `controlled-documents/*` uçları artık çağrılmaz. Video
  bu uçtan gelmez: Platform'un varsayılan dosya türü listesinde video uzantısı yok
  (`services/Diten.Platform/src/Diten.Platform.Application/Contracts/DocumentRepository/ContentStorageOptions.cs:27-28`),
  video içerik `url` ile bağlanır ve oynatma CRM indirme ucunu kullanmaz.
- **Hata kodları:** 404 `knowledge_file_not_available` (yayımlanmamış / süresi geçmiş / arşiv / yok — ayrım yapılmaz),
  404 `knowledge_file_version_not_pinned`, 404 `knowledge_file_unavailable` (QMS'de arşivlenmiş / silinmiş, K-FU06-3), 502
  `knowledge_file_integrity_mismatch`, 503 `knowledge_file_dependency_unavailable`, 403 izin yok, 400 token'da kiracı yok.
- **Eşitleme:** `updatedSince` zamanla geçerlilik dışına düşen satırı getirmez; çevrimdışı kopya `effectiveTo`'ya göre
  istemcide silinir (DOC-8 kuralı: en çok 30 gün, onayı biten materyal ilk eşitlemede silinir). Görünürlük kuralı nedeniyle
  yayımdan geri çekilen ya da arşivlenen satır okuyucuya `updatedSince` yanıtında **gelmez** (artık görünmez).
- **Oturumun ilk eşitlemesi tam listedir (K-FU06-10, KARAR (b)):** her oturumun ilk katalog çağrısı `updatedSince` **olmadan**
  yapılır; istemci bu tam listede olmayan her yerel kopyayı (meta veri + indirilmiş dosya) siler. Aynı oturumdaki sonraki
  eşitlemeler `updatedSince` ile artımlı olabilir. Sunucu değişmez: kaldırılan kimlik listesi ya da silinme kaydı (mezar taşı)
  yoktur, görünmeyen kimlikler sızmaz. Sayfalama kullanılıyorsa "tam liste" bütün sayfaların birleşimidir; silme son sayfa
  alındıktan sonra yapılır. Sayfa sırası değişmezdir (`createdAt` artan, sonra `id`; K-FU06-13): sayfalar alınırken güncellenen
  satır yerinden oynamaz. Sayfalar arasında `total` değişirse (bir satır görünmez oldu ya da eklendi) istemci o turu silme
  yapmadan bırakır ve tam eşitlemeyi baştan alır — yoksa kayan bir satır atlanıp hâlâ görünür içeriğin yerel kopyası silinebilir.
- **Doktora gösterilebilir:** sunucu `hcpFacing` gönderdiğinde mobil içerik türü sezgisini bırakır. `hcpFacing` değişikliği
  (MLR yayını, geri çekme, yolun pasifleşmesi / arşivi) `updatedSince` artımlı yanıtında da gelir (K-FU06-15); oturum içi
  eşitleme yeterlidir.

## 12. Validation Rules

| Girdi | Kural | Hata |
|---|---|---|
| `contentId` (yol) | GUID; çağıranın kiracısında içerik | yoksa / başka kiracınınsa 404 |
| içerik durumu | `IsConsumableAt(now)` — `published`, arşivsiz, `EffectiveFrom <= now <= EffectiveTo` (`KnowledgeContent.cs:152-156`) | 404 `knowledge_file_not_available` (bilgi ve indirme) |
| `PinnedFile` | var | 404 `knowledge_file_version_not_pinned` (K-FU06-1, KARAR (a)) |
| Platform sürüm durumu | K-FU06-3, KARAR (a): `Active` ve `Superseded` sunulur; `Draft` sürüm (`DocumentVersionStatus` `Draft` değerini de taşır, `services/Diten.Platform/src/Diten.Platform.Domain/Enums/DocumentManagement/ControlledDocumentEnums.cs:20-26`; F-12), `Archived` sürüm, arşivli ya da silinmiş belge sunulmaz — sunulan küme açık liste (`Active`, `Superseded`); bilinmeyen değer de 404. Not: üretim kodu bugün sürüme yalnız `Active` ve `Superseded` atar (ölçüldü abfc43f0f: `ControlledDocumentService.cs:154`, `:398`, `:541`; `services/Diten.Platform/src/Diten.Platform.Infrastructure/Persistence/Repositories/DocumentManagementControlledDocumentsRepositories.cs:123`) — `Draft` ve `Archived` kolları tohum veriyle sınanır (AC-19) | 404 `knowledge_file_unavailable` |
| bütünlük | Platform bilgisindeki `checksum` = `PinnedFile.Checksum` ve `versionId` / `documentId` eşleşir | 502 `knowledge_file_integrity_mismatch`; bayt gönderilmez |
| `Range` | tek aralık; geçersiz → 416 | 416 `Content-Range: bytes */{byteSize}` |
| `HcpFacingSetting` (yazma) | ∈ {`auto`, `yes`, `no`}; boş → `auto` | 400 `knowledge_hcp_facing_invalid` |
| `RepinFileVersion` (Update) | bool; `FileRef` GUID değilse yok sayılır | — |
| `FileRef` (yazma) | GUID ise yazarın token'ıyla çözülür; yazarın görme **ve** indirme hakkı ispatlanır (K-FU06-11) | 400 `knowledge_file_document_not_found` / 400 `knowledge_file_download_not_permitted` / 503 `knowledge_file_dependency_unavailable`; kayıt yazılmaz |
| `If-Range` (indirme) | CRM sabit özetle karşılaştırır (F-13) | uyuşmazlık hata değildir: `Range` iletilmez, 200 tam gövde |
| `productIds` | ≤ 50 GUID, virgüllü | 400 |
| `page` / `pageSize` | ikisi birlikte; `page` ≥ 1; `pageSize` 1–200; sıra `CreatedAt` artan + `Id` (K-FU06-13) | 400 |
| `updatedSince` | ISO-8601 | 400 |
| `filePinned` | `true` / `false` | 400 |
| okuma görünürlüğü (liste, tekil okuma) | `crm.knowledge.manage` yoksa yalnız `IsConsumableAt(now)` (FU06-K7, §4.5); istemci süzgeci genişletemez | listede yok / tekil okumada 404 (varlık sızmaz) |
| Platform iç uç `tenantId` / `sourceModule` | GUID, boş değil / izin listesinde | 400 / 404 |

## 13. Failure Path to Verify

| Senaryo | Beklenen |
|---|---|
| İzinsiz kullanıcı (`crm.knowledge.read` yok) | 403; Platform çağrılmaz |
| Token'da `tenant_id` yok | 400 (`RequireTokenTenant`); işleyici çalışmaz |
| Başka kiracının `contentId`'si | 404; aynı kimlik sahibine 200 (farklı-çift test) |
| Taslak / incelemede / onaylı / pasif / arşiv / süresi geçmiş / henüz geçerli olmayan içerik | 404 `knowledge_file_not_available` — her durum ayrı test |
| Belgesi olmayan içerik (`FileRef` boş ya da serbest metin) | bilgi ve indirme 404 `knowledge_file_not_available`; katalogda `file: null` |
| Eski kayıt, sabit sürüm yok | 404 `knowledge_file_version_not_pinned` (K-FU06-1) |
| Belgenin daha yeni sürümü var | sabitlenmiş sürüm sunulur (FU06-K2) |
| Sabit sürüm QMS'de `Draft` ya da `Archived` (tohum veriyle) / belge arşivli ya da silinmiş | 404 `knowledge_file_unavailable` (K-FU06-3; F-12) |
| `Range` + `If-Range` farklı ETag (ya da tarih) | `Range` Platform'a iletilmez; 200 tam gövde (F-13) |
| Platform kapalı (indirme) | 503 `knowledge_file_dependency_unavailable`; katalog etkilenmez |
| Platform kapalı (içerik kaydı, `FileRef` değişti) | 503; kayıt yazılmaz |
| Platform kapalı (içerik kaydı, `FileRef` değişmedi, sabit var) | kayıt başarılı; Platform çağrılmaz |
| Yazar belgeyi göremiyor (GUID'i elle verdi) | 400 `knowledge_file_document_not_found`; bağ kurulmaz |
| Yazar belgeyi görüyor ama indiremiyor (Katman 2 `Download` yok) | 400 `knowledge_file_download_not_permitted`; bağ kurulmaz; indirme ucunun gövdesi okunmaz (K-FU06-11) |
| Sabitlenmemiş eski içerik (GUID `FileRef`, `PinnedFile` yok) yalnız başlığı değiştirilerek kaydedilir — belgeyi göremeyen / indiremeyen başka bir yazar ya da Platform kapalı | 400 `knowledge_file_document_not_found` / `knowledge_file_download_not_permitted` ya da 503; hiçbir alan yazılmaz (bilinçli yan etki, §4.1 kural 5; F-8) |
| Özet uyuşmazlığı | 502; bayt yok; hata günlüğü |
| Eşzamanlılık (içerik kaydı) | mevcut 409 `knowledge_content_concurrency_conflict` (`KnowledgeReasonCodes`) |
| Okuyucu (`crm.knowledge.manage` yok) katalog ister; kiracıda taslak / incelemede / onaylı / pasif / arşiv / süresi geçmiş / henüz geçerli olmayan satırlar var | yalnız tüketilebilir satırlar; ötekiler listede yok, `total`'a sayılmaz — her durum ayrı test (FU06-K7) |
| Okuyucu taslak içeriğin tekil okumasını ister | 404 (başka kiracının kaydıyla aynı yanıt) |
| Okuyucu `contentStatus=draft` ya da `includeArchived=true` gönderir | boş liste / arşiv satırı yok; kural genişlemez |
| Yazar (`crm.knowledge.manage` var) aynı istekleri yapar | bugünkü gibi bütün durumlar; taslak ayrıntısı 200 |
| Platform iç uç: anahtar yok / yanlış | 401, hiçbir okuma yapılmadan |
| Platform iç uç: `Authorization` başlığı var | 401 |
| Platform iç uç: izinsiz `sourceModule` / bilinmeyen ya da pasif kiracı / başka kiracı / sürüm başka belgenin | 404 |

## 14. Authorization Convention

| Eylem | Anahtar | Kaynak |
|---|---|---|
| Katalog, dosya bilgisi, indirme | `crm.knowledge.read` | `services/Diten.CrmService/src/Diten.CrmService.Application/Features/Knowledge/KnowledgePermissions.cs:12`; FU06-K4 |
| `HcpFacingSetting`, sürüm sabitleme (Create / Update / Variant) | `crm.knowledge.manage` (mevcut) + yazarın Platform `controlled-documents.view` ve `.version.view` yetkisi + belge üzerinde Katman 2 `Download` eylemi (sabitleme anında; K-FU06-11) | mevcut kullanıcı uçları (detay, sürüm, indirme — indirmenin yalnız durum kodu) |
| Platform iç uç | iç anahtar + `sourceModule = CRM` izin listesi; kullanıcı izni YOK | PLT-W6-DOC emsali |
| Okuma görünürlüğü (katalog + tekil okuma) | `crm.knowledge.manage` varsa bütün durumlar; yoksa yalnız tüketilebilir (FU06-K7, §4.5) | `ICallerScope.HasPermission` (`services/Diten.CrmService/src/Diten.CrmService.Application/Common/ICallerScope.cs:16`) |
| Rol | `crm.knowledge.read` → canlı `CrmUser` (FU06-K5) | CFG adımı (§19) |

- **Yeni izin anahtarı yok** → manifest değişikliği yok, `Perm.Entity` satırı yok.
- **Temsilci QMS geneline erişemez (FU06-K4):** CRM uçları belge / sürüm kimliğini **girdi olarak almaz**; sunulan sürüm
  yalnız `contentId`'den, sunucuda saklı `PinnedFile`'dan çıkar. Platform kullanıcı uçları temsilciye açılmaz (izin
  verilmez); iç uç kullanıcı token'ı kabul etmez.
- **Platform Katman 2 (erişim politikası) iç uçta uygulanmaz** — bilinçli: karar CRM'in içerik bağındadır; yazar bağı
  kendi Katman 1 + Katman 2 **View ve Download** yetkisiyle kurar (§4.1 kural 2; K-FU06-11, KARAR (a)) — temsilci, yazarın
  indiremediği bir dosyayı indiremez. Platform tarafında ek daraltma yok (K-FU06-6, KARAR (a)).
- **DOC-7:** açılma / indirme kaydı yok (aynı gün kararı); yalnız uygulama günlüğü.

## 15. Gateway / API Routing Decision

Karar: Gateway değişikliği **gereksiz** (ölçüme bağlı tek koşulla).

- İki yeni CRM ucu mevcut `/api/crm/knowledge/{everything}` GET rotasının altında (`ocelot.json:4128-4145`, downstream 5061).
  Yeni rota yazılmaz.
- Platform iç uçları `/api/internal/*` altında; Gateway'de rotası yok ve eklenmez.
- **Ölçülmedi:** Ocelot'un `Range` / `If-None-Match` / `If-Range` başlıklarını iletip 206 / 304 / `Content-Range`'i aynen
  döndürüp döndürmediği ve büyük gövdede zaman aşımı. AC-23 bunu Gateway üzerinden sınar. Başlık düşüyor ya da yanıt
  bozuluyorsa **integration-agent görevi** açılır (`ocelot.json` yalnız onun); bu FU `ocelot.json` yazmaz.

## 16. Acceptance Criteria

- [ ] AC-1 (zorunlu) — Platform iç bilgi ucu doğru anahtar, `tenantId` ve `sourceModule=CRM` ile 200 döner: `documentId`, `versionId`, `versionNumber`, `versionStatus`, `documentStatus`, `fileName`, `mediaType`, `byteSize`, `checksum`, `checksumAlgorithm = "sha256"`, `uploadedAt`; yanıtta `objectKey` ve `storageProvider` hiç geçmez.
- [ ] AC-2 (zorunlu) — Platform iç uçları: anahtarsız ya da yanlış anahtarla 401 (hiçbir depo okuması yapılmadan); `Authorization` başlıklı çağrı 401; izin listesinde olmayan `sourceModule`, bilinmeyen ya da pasif kiracı 404.
- [ ] AC-3 (zorunlu) — Platform kiracı: A kiracısının sürümü B'nin `tenantId`'siyle istenince 404; aynı kimlik A ile 200 (farklı-çift test); sürüm başka belgenin ise 404; silinmiş sürüm / belge 404.
- [ ] AC-4 (zorunlu) — Platform iç içerik ucu istenen sürümün baytlarını döner (gövdenin SHA-256'sı = sürümün `checksum`'ı), belgenin daha yeni sürümü olsa bile; `Range: bytes=0-99` → 206 + `Content-Range` + 100 bayt; karşılanamaz aralık → 416.
- [ ] AC-5 (zorunlu) — Platform kullanıcı uçları değişmez: `DocumentManagementControlledDocumentsController.cs` ve `ControlledDocumentService` diff'siz; mevcut testleri yeşil; LoginOnly / iç yol bekçi testleri yeni denetleyiciyle yeşil.
- [ ] AC-6 (zorunlu) — Temsilci token'ı (`CrmUser`, `crm.knowledge.read` var, hiçbir `platform.document-management.*` yok) ile `GET api/crm/knowledge/contents` 200 döner.
- [ ] AC-7 (zorunlu) — Aynı temsilci token'ıyla yayımlanmış ve geçerli bir içeriğin PDF'i `GET api/crm/knowledge/contents/{contentId}/file/download` ile iner: 200, `Content-Type: application/pdf`, `Content-Length` = `byteSize`, `ETag` = `"<checksum>"`, gövdenin SHA-256'sı = `checksum`.
- [ ] AC-8 (zorunlu) — Yayımlanmamış (draft, review, approved, inactive), arşivlenmiş, süresi geçmiş ve henüz geçerli olmayan içerik için bilgi ve indirme uçları 404 `knowledge_file_not_available` döner — her durum için ayrı test.
- [ ] AC-9 (zorunlu) — Temsilci yayımlanmış içeriğe bağlı olmayan hiçbir kontrollü belgeye ulaşamaz: CRM uçlarının hiçbiri belge / sürüm kimliğini girdi olarak kabul etmez (sorgu dizesine `documentId` / `versionId` eklemek sunulan baytı değiştirmez); rastgele `contentId` 404; aynı temsilci token'ıyla Platform kullanıcı indirme ucu 403.
- [ ] AC-10 (zorunlu) — Sunulan baytlar içerikte sabitlenmiş sürümdür: belgeye yeni sürüm yüklendikten sonra indirme gövdesinin SHA-256'sı hâlâ sabitlenmiş sürümünkine eşittir ve `ETag` değişmez (sabotaj: güncel sürümü sunmak → test kırmızı, S-3).
- [ ] AC-11 (zorunlu) — CRM indirme ucu `Range: bytes=0-1023` → 206, `Content-Range: bytes 0-1023/{byteSize}`, 1024 bayt; `If-None-Match` aynı ETag → 304 ve gövde yok; `If-Range` aynı ETag + `Range` → 206; `If-Range` farklı ETag ya da tarih + `Range` → 200 tam gövde ve CRM `Range`'i Platform iç ucuna **iletmez** (çağrı kaydeden sahte istemciyle ölçülür; F-13); geçersiz aralık → 416.
- [ ] AC-12 (zorunlu) — CRM kiracı: başka kiracının `contentId`'si bilgi ve indirmede 404, aynı kimlik sahibine 200 (farklı-çift test); token'da `tenant_id` yoksa 400 ve Platform çağrılmaz; K-11 yerleşim testi (`AccountLookupApiTests.cs`) özniteliği yalnız MOD-0149'un üç eyleminde ve FU06'nın iki eyleminde bulur, genel filtre listesinde bulmaz (K-FU06-14, KARAR (a)).
- [ ] AC-13 (zorunlu) — Sabitleme: GUID `FileRef` ile Create / Update / CreateContentVariant belgenin o anki sürümünü yazarın token'ıyla çözer, yazarın indirme hakkını ispatlar ve `PinnedFile`'ı yazar (Create / Update API üzerinden; `CreateContentVariantCommand`'ın API ucu yok — işleyici düzeyinde, F-7); yazar belgeyi göremiyorsa 400 `knowledge_file_document_not_found` ve hiçbir alan yazılmaz; görme hakkı olup indirme hakkı olmayan yazar 400 `knowledge_file_download_not_permitted` alır ve hiçbir alan yazılmaz, aynı belgede indirme hakkı olan yazar sabitler (görür-ama-indiremez çifti; indirme ucunun gövdesi okunmaz — K-FU06-11, KARAR (a)); Platform kapalıysa 503 ve hiçbir alan yazılmaz; `FileRef` değişmeden ve sabit varken Platform hiç çağrılmaz; `RepinFileVersion = true` sabiti güncel sürüme taşır; sabitlenmemiş eski içerik (GUID `FileRef`, `PinnedFile` yok) yalnız başlık değiştirilerek, belgeyi göremeyen / indiremeyen yazarca kaydedilince 400, Platform kapalıyken 503 döner ve hiçbir alan yazılmaz (F-8).
- [ ] AC-14 (zorunlu) — Sabit sürümü olmayan eski kayıt katalogda `file: null`, indirmede 404 `knowledge_file_version_not_pinned` verir; yazar bir kez kaydedince sabitlenir ve indirilebilir olur; yazar `GET api/crm/knowledge/contents?filePinned=false` ile bu satırları listeler (salt okuma; toplu sabitleme komutu yok) (K-FU06-1, KARAR (a)).
- [ ] AC-15 (zorunlu) — Katalog satırında `file` nesnesi `PinnedFile`'dan dolar (`documentId, versionId, versionNumber, fileName, mediaType, byteSize, checksum, checksumAlgorithm, uploadedAt`); belgesiz, serbest metinli ve sabitsiz satırda `null`; N satırlık liste isteği Platform'a **sıfır** çağrı yapar (çağrı sayan sahte istemciyle test).
- [ ] AC-16 (zorunlu) — Liste süzgeçleri eklemeli: yeni parametresiz istek bugünkü yanıtla aynı satırları, sırayı ve `total`'ı verir (eski sorgu anlık görüntü testi); `productIds` `productId` ile birleşim; `page`+`pageSize` ile `total` süzülmüş toplamdır ve sayfalar örtüşmez; `updatedSince` yalnız o andan sonra oluşturulan / güncellenen / arşivlenen ya da MLR durumu değişen (AC-34) satırları verir (yazar için; okuyucu için AC-28); sayfa sırası AC-33; geçersiz değerler 400.
- [ ] AC-17 (zorunlu) — Doktora gösterilebilir (K-FU06-4, KARAR (a); içerik türü sezgisi yok): `yes` → `hcpFacing: true, source: manual`; `no` → `false, manual` (içerik MLR'den geçmiş yolda olsa bile); `auto` + `approved` ve `released` revizyonda adım → `true, mlr`; `auto` + yayını geri çekilmiş (`withdrawn`) ya da onaylanmamış revizyon → `false, none`; `auto` + `approved` ve `released` revizyon ama yolu bugün `inactive` (yeni sürüm yayımlandı) → `false, none`; yolu arşivlenmiş → `false, none` (K-FU06-12, KARAR (a); her biri ayrı test); alanı olmayan eski belge `auto` okunur. Liste MLR kümesini tek depo sorgusuyla hesaplar. Dosya sürümü eşleşmesi (K-FU06-5, KARAR (b)) AC-31'dedir.
- [ ] AC-18 (zorunlu) — Bütünlük: Platform bilgisindeki `checksum` sabitlenmiş özetle uyuşmazsa 502 `knowledge_file_integrity_mismatch` ve hiç bayt gönderilmez.
- [ ] AC-19 (zorunlu) — QMS durumu (K-FU06-3, KARAR (a)): sabit sürüm `Superseded` iken sunulur; `Draft` sürüm, `Archived` sürüm, arşivli ya da silinmiş belge → 404 `knowledge_file_unavailable`. Üretim kodu sürüme `Draft` / `Archived` atamadığı için bu iki kol test verisi tohumlanarak kurulur (F-12); her durum ayrı test.
- [ ] AC-20 (zorunlu) — Denetim: `CreateKnowledgeContentCommand`, `UpdateKnowledgeContentCommand`, `ArchiveKnowledgeContentCommand`, `CreateContentVariantCommand`, `MarkTranslationAssessedCommand` `ICentralAuditDeclaration` taşır; `CreateContentVariantCommand` ve `MarkTranslationAssessedCommand`'ın API ucu olmadığı için bu ikisi MediatR hattı (`CentralAuditBehavior` dahil) üzerinden işleyici düzeyinde sınanır (F-7); her başarılı komut `central_audit_outbox`'a kategori `Crm`, kaynak modül `CRM` ile tek kayıt yazar; beşi `tests/architecture/audit-ledger/Diten.CrmService.md` `## Bilinen borç`'tan çıkar ve `AuditTrailStandardTests` yeşil; bilgi ve indirme uçları denetim kaydı yazmaz (DOC-7).
- [ ] AC-21 (zorunlu) — İçerik formu (`Edit` ve `Create`): "Doktora gösterilebilir" seçimi (Otomatik / Evet / Hayır) "İçerik işaretçileri" bölümünde çizilir, kaydedilen değer yeniden açınca aynı gelir; sabitlenmiş sürüm satırı ve "güncel sürümü kullan" kutusu çizilir; seçenekler sözleşmeden gelir (Web testinde sabit liste yok).
- [ ] AC-22 (zorunlu) — Ayrıntı sayfası etkin değeri, kaynağını ve sabitlenmiş sürümü gösterir; önizleme sabitlenmiş sürümü açar (belgeye yeni sürüm yüklendikten sonra önizleme baytları değişmez). `versionId`'siz `document-preview` çağrısı bugünkü gibi güncel sürümü açar; liste küçük görseli ve yol formu önizlemesi güncel sürümde kalır, `wwwroot/assets/js/CRM/Knowledge/index.js` ve `wwwroot/assets/js/CRM/KnowledgePaths/form.js` diff'siz (K-FU06-16, KARAR (a)).
- [ ] AC-23 (zorunlu) — Gateway üzerinden (5000) temsilci token'ıyla: katalog 200, indirme 200, `Range` ile 206 + `Content-Range`, `If-None-Match` ile 304 (E4 betiği). Başlık düşerse madde karşılanmamıştır ve integration-agent görevi açılır.
- [ ] AC-24 (zorunlu) — Yeni kullanıcı metinleri 7 dilde (en, tr, fr, es, zh, ar, ru) `KnowledgeIndex.*.resx`'te; resx eşlik testi yeşil; `knowledge_file_*` kodları Web'de çevrilmiş metne eşlenir.
- [ ] AC-25 (zorunlu) — `Create.cshtml`, `Edit.cshtml`, `Details.cshtml` `Layout = "_LayoutTenantShell"` taşır; yeni görünüm dosyası yok; liste dosyaları (`Index.cshtml`, `_DataTable.cshtml`, `_Filter.cshtml`, `index.js`) diff'siz (K-FU06-7, KARAR (a)).
- [ ] AC-26 (zorunlu) — `crm.knowledge.manage` olmayan kullanıcıya form ve yeni alan çizilmez, yönlendirme yapılmaz (UAS-001).
- [ ] AC-27 (isteğe bağlı) — Canlı (CFG sonrası): `CrmUser` rolündeki test temsilcisi mobilde katalogu görür ve bir PDF'i CRM indirme ucundan açar (E4; FU06-K5). Video bu maddede yok: Platform'un varsayılan dosya türü listesinde video uzantısı yok (`ContentStorageOptions.cs:27-28`), video `url` ile bağlanır ve CRM indirme ucunu kullanmaz (F-10); Range davranışı AC-11 ve AC-23'te sınanır.
- [ ] AC-28 (zorunlu) — Okuma görünürlüğü, liste (FU06-K7): `crm.knowledge.read` olup `crm.knowledge.manage` olmayan token'la `GET api/crm/knowledge/contents` yalnız `published`, arşivsiz ve `EffectiveFrom <= now <= EffectiveTo` satırları döndürür; kiracıda bulunan taslak, incelemede, onaylı, pasif, arşivlenmiş, süresi geçmiş ve henüz geçerli olmayan satırların her biri yanıtta yoktur ve `total`'a sayılmaz (her durum ayrı test); `contentStatus=draft` → boş liste, `includeArchived=true` → arşiv satırı yok; `filePinned` ve `updatedSince` yalnız tüketilebilir satırlar içinde süzer — `updatedSince`'ten sonra yayımdan çekilen ya da arşivlenen satır okuyucuya dönmez ve yanıtta kaldırılan kimlik listesi yoktur (K-FU06-10, KARAR (b)); `crm.knowledge.path.manage`, `crm.knowledge.path.publish`, `crm.claim.manage` ya da `crm.knowledge.concept.manage` taşıyıp `crm.knowledge.manage` taşımayan token da okuyucudur (K-FU06-9, KARAR (a)).
- [ ] AC-29 (zorunlu) — Okuma görünürlüğü, tekil okuma (FU06-K7): aynı okuyucu token'ıyla `GET api/crm/knowledge/contents/{contentId}` tüketilebilir içerik için 200, yukarıdaki yedi durumun her biri için 404 (başka kiracının kaydıyla aynı gövde); aynı kimlikler `crm.knowledge.manage` sahibi token'la 200 (farklı-çift test). Web: aynı okuyucu `/CRM/Knowledge` listesinde yalnız tüketilebilir içeriği görür, taslak içeriğin `/CRM/Knowledge/Details/{id}` sayfasında 404 alır (Web kodu değişmez; F-9).
- [ ] AC-30 (zorunlu) — Yazar sayfaları değişmez: `crm.knowledge.manage` sahibi kullanıcı `/CRM/Knowledge` listesinde taslak ve arşiv dahil bütün durumları bugünkü sayı ve sırayla görür, taslak içeriğin ayrıntı ve düzenle sayfası açılır ve kaydedilir; liste ucu yazar için eski sorgu anlık görüntüsüyle aynıdır.
- [ ] AC-31 (zorunlu) — Dosya sürümü eşleşmesi (K-FU06-5, KARAR (b)): bu FU'dan sonra gönderilen revizyonun adım anlık görüntüsü içeriğin o anki `PinnedFile?.VersionId`'sini `FileVersionId` ve `FileVersionRecorded = true` ile taşır; revizyon `approved` + `released` iken `auto` içerik `true, mlr`; içerik sonra başka sürüme sabitlenince (`RepinFileVersion` ya da `FileRef` değişimi) `false, none`; `FileVersionRecorded` alanı olmayan eski revizyon `ContentId` ile eşleşir; gönderim komutunun denetim bildirimi değişmez.
- [ ] AC-32 (zorunlu) — Sabitlenmemiş liste (K-FU06-1, KARAR (a)): yazar token'ıyla `filePinned=false` yalnız `FileRef`'i GUID olup `PinnedFile`'ı olmayan satırları, `filePinned=true` yalnız `PinnedFile`'ı olanları döndürür; belgesiz ve serbest metinli satırlar ikisinde de yoktur; geçersiz değer 400.
- [ ] AC-33 (zorunlu) — Sayfalama sırası değişmez (K-FU06-13, KARAR (a)): `page`+`pageSize` ile sıra `CreatedAt` artan, eşitlikte `Id` artan; 1. sayfa alındıktan sonra 1. sayfadaki bir satır güncellenince (`UpdatedAt` değişir) 2. sayfa güncellemeden önceki 2. sayfayla aynı satırları verir ve bütün sayfaların birleşimi tam listeye eşittir (hiçbir satır atlanmaz, hiçbiri iki kez gelmez); aynı `CreatedAt`'li iki satırın sırası `Id` ile belirlenir; sayfasız istek bugünkü sırayla aynıdır (AC-16).
- [ ] AC-34 (zorunlu) — Türetilen `hcpFacing` değişikliği artımlı eşitlemede görünür (K-FU06-15, KARAR (a)): içeriğin kendisi değişmeden (`UpdatedAt` sabit) onu adımında taşıyan revizyon `updatedSince`'ten sonra yayımlanınca, yayını geri çekilince ya da revizyonun yolu yeni sürümle pasifleşince / arşivlenince satır `updatedSince` yanıtında yeni `hcpFacing` / `hcpFacingSource` ile döner — her olay ayrı test; hiçbir MLR olayı olmayan ve kendisi değişmeyen satır dönmez; okuyucu için kural yalnız tüketilebilir satırlar içinde uygulanır (AC-28).

## 17. Test Expectations

Testler üretim koduna karşı koşar, kopyaya değil (AGENTS.md Çekirdek 10). Her sabotaj `.bak` + geri alma ve md5 ile yapılır;
kırmızıya dönmeyen sabotaj test boşluğudur ve DL kanıtında adıyla yazılır.

### 17.1 Sabotaj tablosu

**Sabotaj → onu yakalayan test (her biri için, "for each"):**

| # | Sabotaj | Yakalayan test |
|---|---|---|
| S-1 | Platform iç uçta anahtar denetimini kaldırmak | `InternalControlledDocumentVersionsAuthTests.No_key_is_401_before_any_read` (AC-2) |
| S-2 | Platform iç uçta `TenantScope.Begin`'i kaldırmak ya da `tenantId`'yi yok saymak | `InternalControlledDocumentVersionsTenantTests.Foreign_tenant_version_is_404_owner_is_200` (AC-3) |
| S-3 | CRM'de sabit sürüm yerine belgenin güncel sürümünü (`currentVersionId`) sunmak | `KnowledgeContentFileTests.Serves_pinned_version_when_newer_exists` (AC-10) |
| S-4 | Tüketilebilirlik denetimini kaldırmak (durum ya da geçerlilik) | `KnowledgeContentFileTests.Not_available_for_each_non_consumable_state` (AC-8; 7 durumun her biri) |
| S-5 | `[RequireTokenTenant]`'ı iki eylemden kaldırmak ya da denetleyiciye / genel filtreye taşımak | `KnowledgeContentFilesControllerTests.Tokenless_tenant_is_400` + K-11 yerleşim testi `AccountLookupApiTests` (beklenen liste beş eylem; K-FU06-14) (AC-12) |
| S-6 | CRM içerik okumasında kiracı süzgecini kaldırmak | `KnowledgeContentFileCrossTenantTests.Foreign_content_is_404_owner_is_200` (AC-12) |
| S-7 | Range iletimini kaldırmak (CRM'de ya da Platform'da `enableRangeProcessing`) | `KnowledgeContentFileRangeTests.Range_returns_206_with_content_range` (AC-11) + `InternalControlledDocumentContentTests.Range_is_206` (AC-4) |
| S-8 | `ETag`'i özet yerine sürüm kimliğinden üretmek / `If-None-Match`'i yok saymak | `KnowledgeContentFileRangeTests.Etag_is_checksum_and_304_on_match` (AC-11) |
| S-9 | Katalog `file` nesnesini Platform'dan satır başına çözmek | `KnowledgeCatalogFileTests.List_makes_zero_platform_calls` (AC-15) |
| S-10 | Yeni parametresizken sırayı ya da `total`'ı değiştirmek | `KnowledgeCatalogFilterTests.Legacy_query_is_unchanged` (AC-16) |
| S-11 | Elle `no`'yu MLR türetmesinin altında bırakmak | `KnowledgeHcpFacingTests.Manual_no_wins_over_mlr` (AC-17) |
| S-12 | Sabitlemeyi yazarın token'ı yerine servis kimliğiyle yapmak ya da yazarın indirme hakkı denetimini kaldırmak (yalnız görme hakkı yetsin) | `KnowledgeContentPinTests.Author_without_document_access_cannot_bind` + görür-ama-indiremez çifti `Author_view_without_download_cannot_bind_download_holder_can` (aynı belge; K-FU06-11) (AC-13) |
| S-13 | Platform hatasında içeriği yine de kaydetmek | `KnowledgeContentPinTests.Platform_down_writes_nothing` (AC-13) |
| S-14 | `FileRef` değişmeden her kayıtta Platform'u çağırmak | `KnowledgeContentPinTests.Unchanged_fileref_makes_no_platform_call` (AC-13) |
| S-15 | Özet karşılaştırmasını kaldırmak | `KnowledgeContentFileTests.Checksum_mismatch_is_502_and_no_bytes` (AC-18) |
| S-16 | `Draft` ya da `Archived` sürümü sunmak / `Superseded`'ı reddetmek | `KnowledgeContentFileTests.Qms_status_for_each_version_status` (tohum veriyle `Draft` ve `Archived`; AC-19) |
| S-17 | Beş komuttan birinden `ICentralAuditDeclaration`'ı kaldırmak | `CrmCentralAuditDeclarationTests` (komut listesi) + `AuditTrailStandardTests` (AC-20) |
| S-18 | CRM uçlarına `documentId` / `versionId` sorgu girdisi eklemek | `KnowledgeContentFilesControllerTests.Endpoints_take_no_document_input` (yöntem imzası yansıması; AC-9) |
| S-19 | Platform iç uç yanıtına `ObjectKey` eklemek | `InternalControlledDocumentVersionsTests.No_object_key_in_response` (AC-1) |
| S-20 | Bir dilden `HcpFacing` anahtarını silmek | Web resx eşlik testi (AC-24) |
| S-21 | Platform kullanıcı indirme ucunu değiştirmek (ör. Range eklemek) | `git diff --exit-code` adımı DL-1 kanıtında + mevcut Platform indirme testleri (AC-5) |
| S-22 | Platform iç uç izin listesine ikinci bir modül eklemek ya da `sourceModule`'ü yok saymak | `InternalControlledDocumentVersionsAuthTests.Unlisted_module_is_404` (AC-2) |
| S-23 | Platform iç içerik ucunda güncel sürümü sunmak (istenen `versionId` yerine) | `InternalControlledDocumentContentTests.Body_hash_equals_requested_version` (AC-4) |
| S-24 | `crm.knowledge.read`'i `crm.knowledge.manage` ile değiştirmek (temsilci düşer) | `KnowledgeContentFilesControllerTests.Read_key_only` (AC-6, AC-7) |
| S-25 | İndirme yanıtında `Content-Length` / `Content-Type`'ı sabit bilgiden değil Platform'dan bağımsız üretmek ya da bırakmak | `KnowledgeContentFileTests.Pdf_download_headers_and_hash` (AC-7) |
| S-26 | Sabitsiz eski kayıtta güncel sürümü sunmak | `KnowledgeContentFileTests.Unpinned_legacy_is_404_until_saved` (AC-14) |
| S-27 | Formda seçenekleri sabit listeden çizmek | Web `knowledge-form-hcp-facing.test.js` "options come from the contract" (AC-21) |
| S-28 | Önizlemeyi yeniden güncel sürüme bağlamak | Web `KnowledgeDocumentPreviewTests.Uses_pinned_version` (AC-22) |
| S-29 | Formda `Layout` atamasını silmek / liste dosyalarına dokunmak | `views-layout` mimari testi + DL-3 `git diff --exit-code` liste dosyaları (AC-25) |
| S-30 | `crm.knowledge.manage` olmadan form alanını çizmek | Web `KnowledgeFormAuthorizationTests.No_manage_no_field` (AC-26) |
| S-31 | Liste görünürlük süzgecini kaldırmak (okuyucu taslağı görür) | `KnowledgeContentVisibilityTests.Reader_never_sees_draft` + `Reader_list_excludes_each_non_consumable_state` (AC-28) |
| S-32 | Tekil okumadan görünürlük denetimini kaldırmak | `KnowledgeContentVisibilityTests.Reader_detail_of_draft_is_404_manage_is_200` (AC-29) |
| S-33 | Okuyucunun gönderdiği `contentStatus` / `includeArchived`'ı kuralın önüne geçirmek | `KnowledgeContentVisibilityTests.Reader_filters_cannot_widen` (AC-28) |
| S-34 | Görünürlük süzgecini `crm.knowledge.manage` sahibine de uygulamak | `KnowledgeContentVisibilityTests.Manage_holder_sees_all_states` + eski sorgu anlık görüntüsü (AC-30) |
| S-35 | Gönderimde `FileVersionId`'yi yazmamak ya da eşleşmeyi yalnız `ContentId` ile yapmak | `KnowledgeHcpFacingTests.Repin_after_mlr_drops_mlr_match` + `KnowledgePathReviewSubmissionTests.Snapshot_records_file_version` (AC-31) |
| S-36 | `filePinned=false`'ta belgesiz / serbest metinli satırları döndürmek ya da `true` / `false`'u ters uygulamak | `KnowledgeCatalogFilterTests.File_pinned_filter_each_value` (AC-32) |
| S-37 | İstisnaya `crm.knowledge.manage` dışında bir anahtar eklemek (ör. `crm.knowledge.path.manage`) | `KnowledgeContentVisibilityTests.Only_manage_key_is_exempt` (her dört anahtar ayrı; AC-28) |
| S-38 | Okuyucunun `updatedSince` yanıtına yayımdan çekilen / arşivlenen satırı ya da kaldırılan kimlik listesini koymak | `KnowledgeContentVisibilityTests.Reader_delta_omits_withdrawn_and_has_no_removed_ids` (AC-28) |
| S-39 | MLR eşleşmesinde yolun bugünkü durumunu yok saymak (pasif ya da arşivli yolun released revizyonu `mlr` sayılır) | `KnowledgeHcpFacingTests.Inactive_or_archived_path_is_not_mlr` (iki durum ayrı; K-FU06-12) (AC-17) |
| S-40 | Sayfalama sırasını değişebilen alana bağlamak (`UpdatedAt` / `max(CreatedAt, UpdatedAt)`) | `KnowledgeCatalogFilterTests.Paging_order_is_stable_under_update` (K-FU06-13) (AC-33) |
| S-41 | `updatedSince` ölçütünden `MlrChangedAt`'i çıkarmak (yalnız içeriğin kendi zamanları) | `KnowledgeCatalogFilterTests.Delta_includes_each_mlr_event` (yayın, geri çekme, yol pasifleşmesi, yol arşivi ayrı; K-FU06-15) (AC-34) |
| S-42 | `If-Range` uyuşmazlığında `Range`'i yine de Platform'a iletmek | `KnowledgeContentFileRangeTests.If_range_mismatch_is_full_200_and_range_not_forwarded` (F-13) (AC-11) |
| S-43 | Liste küçük görselini ya da yol formu önizlemesini sabit sürüme çevirmek (kapsam dışı dokunuş) | DL-3 `git diff --exit-code` `index.js` + `KnowledgePaths/form.js` (K-FU06-16) (AC-22) |

### 17.2 Kabul testleri ve negatif yollar

Her AC için olumlu test + en az bir negatif yol (yukarıdaki sabotajlara ek):

| AC | Olumlu test | Negatif yol |
|---|---|---|
| AC-1 | `InternalControlledDocumentVersionsTests.Metadata_fields` | `No_object_key_in_response` (S-19) |
| AC-2 | — | anahtarsız / yanlış anahtar / `Authorization` başlığı / izinsiz modül / pasif kiracı — her biri ayrı test (S-1, S-22) |
| AC-3 | aynı kimlik sahibine 200 | başka kiracı 404, sürüm başka belgenin 404, silinmiş 404 (S-2) |
| AC-4 | gövde özeti = sürüm özeti | yeni sürüm varken eski istenen sürüm döner; 416 (S-7, S-23) |
| AC-5 | mevcut Platform indirme testleri yeşil | diff boş değilse DL-1 reddedilir (S-21) |
| AC-6 | `KnowledgeCatalogRepTests.Rep_token_lists_200` | `crm.knowledge.read`'siz token 403 (S-24) |
| AC-7 | `KnowledgeContentFileTests.Pdf_download_headers_and_hash` | `Content-Length` ≠ `byteSize` ya da özet uyuşmazlığı → kırmızı (S-25) |
| AC-8 | yayımlanmış ve geçerli içerik 200 | 7 durumun her biri 404 (S-4) |
| AC-9 | — | sorgu dizesindeki `documentId` / `versionId` sunulan baytı değiştirmez; rastgele `contentId` 404; Platform kullanıcı ucu 403 (S-18) |
| AC-10 | sabit sürüm sunulur | yeni sürüm yüklendikten sonra özet ve ETag değişmez (S-3) |
| AC-11 | 206 + `Content-Range`; `If-Range` eşleşince 206 | 416; `If-Range` uyuşmazlığında tam gövde ve `Range` iletilmez; 304'te gövde yok (S-7, S-8, S-42) |
| AC-12 | sahibe 200 | başka kiracı 404, kiracısız token 400 (S-5, S-6) |
| AC-13 | GUID `FileRef` sabitlenir; `RepinFileVersion` taşır; indirme hakkı olan yazar sabitler | yetkisiz yazar 400; görür-ama-indiremez yazar 400 `knowledge_file_download_not_permitted`; Platform kapalı 503; değişmeyen `FileRef`'te çağrı yok; sabitlenmemiş eski içerikte başlık kaydı 400 / 503 ve alan yazılmaz (S-12, S-13, S-14) |
| AC-14 | kaydedildikten sonra indirilebilir | sabitsiz eski kayıt 404 (S-26) |
| AC-15 | `file` alanları sabit bilgiden | belgesiz / serbest metin / sabitsiz → `null`; Platform çağrısı 0 (S-9) |
| AC-16 | her süzgeç ayrı | eski sorgu değişmez; geçersiz değerler 400 (S-10) |
| AC-17 | dört satırlık kural tablosu | elle `no` MLR'yi ezer; geri çekilmiş yayın sayılmaz; pasif ve arşivli yolun revizyonu sayılmaz (S-11, S-39) |
| AC-18 | — | özet uyuşmazlığı 502, bayt yok (S-15) |
| AC-19 | `Superseded` sunulur | `Draft` sürüm / `Archived` sürüm (ikisi tohum veriyle) / arşivli belge / silinmiş belge 404 (S-16) |
| AC-20 | her komut tek outbox kaydı | başarısız komut kayıt yazmaz; borç listesinden çıkan satır geri eklenirse test kırmızı (S-17) |
| AC-21 | değer gidip gelir | sabit liste kırmızı (S-27) |
| AC-22 | sabit sürüm önizlenir; `versionId`'siz çağrı güncel sürüm | yeni sürüm yüklendikten sonra önizleme değişmez; `index.js` / `KnowledgePaths/form.js` diff'i kırmızı (S-28, S-43) |
| AC-23 | Gateway üzerinden 200 / 206 / 304 (E4 betiği) | başlık düşerse kırmızı, integration-agent görevi |
| AC-24 | 7 dil eşlik | bir dilden silinen anahtar kırmızı (S-20) |
| AC-25 | üç görünüm `_LayoutTenantShell` | liste dosyası diff'i kırmızı (S-29) |
| AC-26 | yetkili kullanıcıya alan çizilir | yetkisiz kullanıcıya çizilmez, yönlendirme yok (S-30) |
| AC-27 | canlı E4 (CFG sonrası; yalnız PDF) | `CrmUser`'dan anahtar kaldırılınca katalog 403 (canlı, isteğe bağlı) |
| AC-28 | okuyucuya yalnız tüketilebilir satırlar | yedi durumun her biri listede yok ve `total` dışında; `contentStatus=draft` boş; `includeArchived=true` arşiv getirmez; dört düzenleme anahtarının her biri istisna değil; `updatedSince` yanıtında çekilen satır ve kaldırılan kimlik yok (S-31, S-33, S-37, S-38) |
| AC-29 | okuyucuya tüketilebilir içerik 200 | yedi durumun her biri 404; aynı kimlik yazara 200 (S-32) |
| AC-30 | yazar listesi eski anlık görüntüyle aynı; taslak düzenlenir | süzgeç yazara uygulanırsa kırmızı (S-34) |
| AC-31 | yeni revizyon adımı `FileVersionId` taşır; eşleşen sürümde `mlr` | yeniden sabitleme sonrası `none`; eski revizyon `ContentId` ile (S-35) |
| AC-32 | `filePinned=false` / `true` doğru satırlar | belgesiz / serbest metin iki listede de yok; geçersiz değer 400 (S-36) |
| AC-33 | sayfa sırası `CreatedAt` + `Id`; birleşim = tam liste | sayfalar arası güncelleme satırı kaydırmaz (S-40) |
| AC-34 | her MLR olayı satırı artımlı yanıta getirir | olay yokken değişmeyen satır dönmez; `MlrChangedAt` çıkarılınca kırmızı (S-41) |

### 17.3 Diğer

**Diğer:** CRM birim + API testleri (gerçek test Mongo'su; `localhost:27017` değil), Platform uygulama testleri
(`DITEN_TEST_MONGOD` + `-o` `services/Diten.Platform` içinde), Web testleri (form ve ayrıntı çizimi, sözleşmeden seçenek;
Node 16'da vitest koşmazsa nedeni yazılır), build 0 hata, mimari testler (taban sınıfları, `known_failures.py`),
`verify_datatable_page.py` gerekmez (liste dosyaları değişmiyor — K-FU06-7, KARAR (a)).

## 18. Ready-for-dev Checklist

- [x] K-FU06-1 … K-FU06-8 sahip seçimleri ve FU06-K7 kapsam eki kayda geçti (`docs/records/decisions/2026-12/mod0162-fu06-owner-decisions-01.md`, "İkinci tur", Beste 2026-12-07); AC-14, AC-17, AC-19, AC-25 seçime göre güncellendi, AC-28…AC-32 eklendi.
- [x] K-FU06-9 ve K-FU06-10 sahip seçimi kayda geçti (aynı kayıt, "Üçüncü tur", Beste 2026-12-07); AC-28, §4.4, §4.5, §11.4 seçime göre güncellendi, S-37 / S-38 eklendi.
- [x] K-FU06-11 … K-FU06-16 sahip seçimi kayda geçti (aynı kayıt, "Dördüncü tur — inceleme 57ac11ff sonrası", Beste 2026-12-07; hepsi (a)); §4.1, §4.3, §4.4, §5, §6, §8, §11.2, §11.4, §12, §13, §14 seçime göre güncellendi; AC-11, AC-12, AC-13, AC-17, AC-22 güncellendi, AC-33 / AC-34 eklendi; S-5, S-12 genişledi, S-39…S-43 eklendi.
- [x] İnceleme 57ac11ff mekanik bulguları (F-7…F-14) pakette kapatıldı: AC-13 / AC-20 işleyici düzeyi (F-7), §4.1 kural 5 + §13 + AC-13 (F-8), §4.5 + AC-29 (F-9), AC-27 yalnız PDF (F-10), §21 (F-11), §12 + AC-19 (F-12), §3.2 + §8 + §12 + §13 + AC-11 + S-42 (F-13), giriş satırı (F-14). İnceleme kaydının durum sütunu inceleyenindir; bu pakette değiştirilmedi.
- [ ] Platform dilimi (DL-1) için XMC-001 onayı Beste'den (FU06-K6) kayıtlı.
- [ ] DL-2'nin MOD-0149 dosyasına (`AccountLookupApiTests.cs`, `RequireTokenTenantAttribute.cs` yorumu) dokunuşu için XMC-001 notu: K-FU06-14 (Beste) kayıtlı; dokunuş anında MOD-0149 sahibine bildirim (MOD-0155-FU08 / K-FU08-5 ile aynı liste — birleştirme sırası notu §5).
- [x] Golden Reference: yeni DataTable yok (`golden_reference: none`); mevcut Compact form ve ayrıntı sayfası.
- [x] Frontmatter zorunlu alanları dolu (service, shell, golden_reference, entity_base).
- [x] Layout & Shell Contract: `_LayoutTenantShell` açık; yeni sayfa yok.
- [x] Backend File Convention: Golden Reference + Knowledge özelliğinin mevcut düzeni.
- [x] Validation Rules her girdi için; Failure Path ≥ 4 senaryo (missing, unauthorized, concurrency, cross-tenant + fazlası).
- [x] Authorization: anahtar listesi + aktör + Platform iç kapı.
- [x] Gateway kararı: gereksiz, tek ölçüm koşulu (AC-23) ve integration-agent yolu yazılı.
- [x] Audited Events: her yazma komutu tam bir kez, yol b.
- [ ] CT-APR-02 bağımsız inceleme (UYGUN ya da açık engel yok) + CT-APR-01 onay satırı.
- [ ] `status: ready-for-dev` + `runtime_code_allowed: true` sahip kararı.

## 19. Implementation Notes / Decisions

- **Kararlar:** FU06-K1…FU06-K6 — `docs/records/decisions/2026-12/mod0162-fu06-owner-decisions-01.md` (Beste, 2026-12-07).
  İkinci tur K-FU06-1…K-FU06-8 ve FU06-K7, Üçüncü tur K-FU06-9…K-FU06-10, Dördüncü tur K-FU06-11…K-FU06-16 (inceleme
  57ac11ff sonrası) aynı kayıtta. Bu paket o kararları uygular; yeni karar vermez. Kilitli kararlar §19.1; açık K-FU06
  kararı yok.
- **FU06-K2 ile ölçülen model arasındaki boşluk:** karar "FileRef'in işaret ettiği sürüm" der; ölçülen `FileRef` sürüm
  taşımaz (§4.2). Paket bunu sabitleme kaydıyla (§4.1) kapatır; eski kayıtlar kapalı-başarısız + salt-okunur liste (K-FU06-1, KARAR (a)).
- **FU06-K1 "DOC-4 Platform'un kendi ucunda değil":** kullanıcı yüzü Platform indirme ucu değişmez; Range sözleşmesi CRM
  ucundadır. Baytı belleğe almadan Range vermek için yeni iç uç aralığı kendisi işler ve CRM aktarır (K-FU06-2, KARAR (a)).
- **Kimlik yolu:** iç anahtar (PLT-W6-DOC emsali; FU06-K6 bunu adıyla anar). Alternatif — MOD-0262-FU01 güvenilir tüketici
  servis token'ı (`InternalTrustedDocumentRepositoryConsumerController`) — seçilmedi: kararın emsali iç anahtar, CRM'in
  bugünkü bütün Platform iç çağrıları iç anahtarla.
- **Web önizlemesi bugün güncel sürümü açıyor** (`KnowledgeController.cs:173-189`): DL-3 yalnız **ayrıntı sayfasının**
  önizlemesini sabit sürüme çevirir (`?versionId=`). Liste küçük görseli (`index.js:69`) ve yol formu önizlemesi
  (`KnowledgePaths/form.js:111`, `:123`) `versionId`'siz çağırır ve güncel sürümü göstermeye devam eder — bu ayrışma kabul
  edildi (K-FU06-16, KARAR (a)): ikisi yazar araçlarıdır, temsilciye her zaman sabitlenmiş sürüm sunulur (§11.2).
- **DOC-2 bugünkü durum (mobil belge):** "Katalog canlıda 401" — ölçülmedi (canlıya bağlanılmadı). Katalog ucunun anahtarı
  `crm.knowledge.read` (`KnowledgeContentsController.cs:28-29`); `CrmUser`'da olmaması 403 verir; 401 token sorunudur. CFG
  adımı sonrası AC-27 canlıda sınar.
- **CFG adımı (FU06-K5):** `crm.knowledge.read` → canlı `CrmUser`. Kod değil; `scripts/rbac/` altındaki `grant_*_97c5.py`
  desenindeki yeni betik (yerel 97c5) + canlı betik (W6-CFG deseni), işaretçi `manual-grant-fu06`. Yerelde `CrmUser` yoksa
  `--role-map` ile eşlenir.
- **Plan hizalaması:** `docs/roadmap/plans/**` altında MOD-0162 için plan satırı yok (2026-12-07 araması; yalnız kimlik göçü
  ve MOD-0183 kayıtlarında anılıyor) → dilim tablosunda `plan kimliği yok` / `plan satırı yok`. Master geliştirme planında
  MOD-0162 "planned / reserved, BP W-4" satırı var (`execution/portfolio/master-development-plan.md:132`); yetenek kimliği
  vermiyor.
- **form_field_count:** ölçülen 23 `asp-for` + `HcpFacingSetting` + `RepinFileVersion` = 25 (K-FU06-8, KARAR (a)).

### 19.1 Kilitli kararlar (KARAR)

Kaynak: `docs/records/decisions/2026-12/mod0162-fu06-owner-decisions-01.md`, "İkinci tur" ve "Üçüncü tur" (Beste,
2026-12-07, ikisinde de "hepsi önerin gibi"), "Dördüncü tur" (Beste, 2026-12-07, inceleme 57ac11ff F-1…F-6 için "hepsi
(a)") ve FU06-K7 kapsam eki. Bu satırlar açık soru değildir; değişikliği yeni karar kaydı ister.

| Kimlik | Konu | Seçilen | Pakette yeri |
|---|---|---|---|
| K-FU06-1 | Sabitlenmemiş eski yayımlanmış içerik | **(a)** kapalı-başarısız: `file: null`, indirme 404 `knowledge_file_version_not_pinned`; yazar kaydedince sabitlenir; salt-okunur sabitlenmemiş listesi (`filePinned=false`); toplu operatör komutu yok | §4.2, §4.4, §12, §13, AC-14, AC-32 |
| K-FU06-2 | Range yeri | **(a)** yeni iç uç `enableRangeProcessing`; CRM `Range`'i iletir, 206'yı aktarır; Platform kullanıcı uçları değişmez | §3.1, §8, AC-4, AC-11 |
| K-FU06-3 | Sabit sürümün QMS durumu | **(a)** `Superseded` sunulur; `Archived` sürüm, arşivli ya da silinmiş belge 404 `knowledge_file_unavailable` | §12, §13, AC-19 |
| K-FU06-4 | DOC-3 kesin kuralı | **(a)** üç değer `auto` / `yes` / `no`; elle `no` MLR'yi geçersiz kılar; içerik türü sezgisi yok | §3.3, §4.3, AC-17 |
| K-FU06-5 | MLR'den sonra dosya değişirse | **(b)** yeni revizyonların adım anlık görüntüsü `FileVersionId` + `FileVersionRecorded` taşır; eşleşmezse `mlr` sayılmaz; eski revizyon `ContentId` ile | §0, §3.2, §4.3, §21, AC-31 |
| K-FU06-6 | Platform'da ek daraltma | **(a)** yok — kiracı + sürüm-belge bağı + silinmemiş | §14 |
| K-FU06-7 | Web liste sütunu / süzgeci | **(a)** eklenmez; liste dosyaları diff'siz, BL-440 protokolü işlemez | §11, AC-25 |
| K-FU06-8 | Sabiti yeni sürüme taşıma | **(a)** formda "Kaydederken belgenin güncel sürümünü kullan" kutusu (`RepinFileVersion`); `form_field_count: 25` | §3.4, §11.1, AC-13, AC-21 |
| FU06-K7 | Okuyucu görünürlüğü (kapsam eki) | `crm.knowledge.manage` olmayan çağırana katalog ve tekil okuma yalnız yayımlanmış + geçerlilik penceresindeki içerik (ötekiler listede yok, tekilde 404); DL-2 | §4.5, §12, §13, §14, AC-28…AC-30 |
| K-FU06-9 | Görünürlük istisnası | **(a)** yalnız `crm.knowledge.manage`; `crm.knowledge.path.manage`, `crm.knowledge.path.publish`, `crm.claim.manage`, `crm.knowledge.concept.manage` istisna değil (Üçüncü tur) | §4.5, AC-28, S-37 |
| K-FU06-10 | Okuyucu kaldırmayı nasıl öğrenir | **(b)** her oturumun ilk eşitlemesi `updatedSince`'siz tam liste; istemci listede olmayan yerel kopyayı siler; sunucu değişmez, kaldırılan kimlik listesi / mezar taşı yok (Üçüncü tur) | §4.4, §11.4, AC-28, S-38 |
| K-FU06-11 | Sabitleme yazarın hangi hakkını ispatlar (F-1) | **(a)** görme + **indirme** (Platform Katman 2 `DocumentAccessMatrixAction.Download`): mevcut kullanıcı indirme ucu yazarın token'ıyla açılır, yalnız durum kodu okunur, gövde okunmaz; 403 → 400 `knowledge_file_download_not_permitted`. Platform değişikliği gerekmez → DL-1 büyümez (Dördüncü tur) | §3.2, §4.1, §11.3, §12, §13, §14, AC-13, S-12 |
| K-FU06-12 | MLR eşleşmesinde yolun durumu (F-2) | **(a)** yalnız bugün yayımda (`published`, arşivsiz) olan yolun released revizyonu eşleşir; pasif ve arşivli yolun eski revizyonu `mlr` sayılmaz (Dördüncü tur) | §3.2, §4.3, AC-17, S-39 |
| K-FU06-13 | Sayfalı tam eşitlemede sıra (F-3) | **(a)** sayfalama sırası değişmez alanlarla: `CreatedAt` artan, sonra `Id`; sayfasız sıra bugünkü gibi (Dördüncü tur) | §4.4, §11.4, §12, AC-33, S-40 |
| K-FU06-14 | `RequireTokenTenant` yerleşim kuralı (K-11) FU06 uçlarına (F-4) | **(a)** genişler: iki eylem; `AccountLookupApiTests.cs` (MOD-0149) DL-2 kapsamında, öznitelik yorumu güncellenir, öznitelik kodu değişmez; XMC-001 notu. MOD-0155-FU08'de aynı gün K-FU08-5 (a) ile tutarlı (Dördüncü tur) | §5, §6, §8, §18, AC-12, S-5 |
| K-FU06-15 | Türetilen `hcpFacing` değişikliği artımlı eşitlemede (F-5) | **(a)** `updatedSince` ölçütüne `MlrChangedAt` katılır: ilgili revizyonun `ReleaseState.At`'i (yayın ve geri çekme) ve K-FU06-12 gereği ilgili yolun durum değişim anı (`UpdatedAt`, `ArchivedAt`) (Dördüncü tur) | §4.4, §11.4, AC-34, S-41 |
| K-FU06-16 | `versionId`'siz önizleme (F-6) | **(a)** liste küçük görseli ve yol formu önizlemesi güncel sürümü göstermeye devam eder; kabul edildi, yazılı; `index.js` ve `KnowledgePaths/form.js` değişmez; temsilciye her zaman sabit sürüm (Dördüncü tur) | §6, §11.2, §19, AC-22, S-43 |

## 20. Follow-up Items

- Yayımlanmış içeriğin dosya değişikliğini MLR'siz engellemek (K-FU06-5'in seçilmeyen (c) seçeneği; FU02 davranışını
  değiştirir — ayrı karar). K-FU06-5 (b) ile değişiklik yalnız MLR eşleşmesini düşürür.
- MOD-0029 belge yaşam döngüsünün (askıya alma, emeklilik, yasal tutma) indirmede okunması (K-FU06-3 gerekçesindeki not).
- Katalog listesinin sunucu tarafı süzme / sayfalaması (bugün bellek içi; içerik sayısı büyürse).
- DOC-5 küçük resim (Faz G), DOC-7 açılma kaydı (ileride karar).
- Varlık yorumundaki `FileRef` biçimi (§4.2) DL-2'de düzeltilir; FU02 paketi `done` olduğu için onun metni değişmez.

## 21. Audited Events (Denetlenen Olaylar)

Servisin denetim altyapısı: var — `crm-merkezi-iletim`, yol b (`ICentralAuditDeclaration` → `CentralAuditBehavior` →
outbox → Platform `api/internal/audit/append`), defterde kabul edilmiş iz. AUD-001 geçiş kuralı: bu FU KnowledgeContent yazma
komutlarını değiştirdiği için modülün **mevcut** içerik yazma komutlarının hepsi tabloya girer.

| Komut | Olay adı | Nesne (tür) | Yol | Önceki/sonraki ya da değişen alanlar | İstisna sınıfı + gerekçe |
|---|---|---|---|---|---|
| `CreateKnowledgeContentCommand` | Create | KnowledgeContent | b | kimlik (`ContentId`); merkezi kayıt alan ayrıntısı tutmaz (AUD-001 §3) | — |
| `UpdateKnowledgeContentCommand` (`HcpFacingSetting`, sabitleme dahil) | Update | KnowledgeContent | b | kimlik; alan içi geçmiş yok — sabitlemenin izi `PinnedFile.PinnedAt / PinnedBy` | — |
| `ArchiveKnowledgeContentCommand` | LifecycleTransition | KnowledgeContent | b | kimlik; durum `→ archived` | — |
| `CreateContentVariantCommand` | Create | KnowledgeContent | b | kimlik (yeni varyant) | — |
| `MarkTranslationAssessedCommand` | Update | KnowledgeContent | b | kimlik; çeviri durumu `→ current` | — |
| `SubmitKnowledgePathReviewCommand` (FU04; K-FU06-5) | LifecycleTransition — bugünkü bildirimi değişmez (`CrmCentralAudit.Lifecycle("KnowledgePath")`) | KnowledgePath (kimlik `PathId`; `services/Diten.CrmService/src/Diten.CrmService.Application/Features/Knowledge/Path/Review/KnowledgePathReviewContracts.cs:12-15`; F-11) | b | değişmez (zaten `ICentralAuditDeclaration` taşır); anlık görüntü adımına `FileVersionId` + `FileVersionRecorded` eklenir | — |
| Platform iç uçları (DL-1) | — | — | — | — | yazma komutu değil (salt okuma); tabloya komut olarak girmez |
| `GetKnowledgeContentFileQuery`, `OpenKnowledgeContentFileQuery` | — | — | — | — | sorgu; DOC-7 kararı: açılma kaydı yok |

Kayda yazılmayanlar: dosya adı, dosya içeriği, özet değeri, içerik metni. Sınıf: K2 değil (kimlik, yetki, GxP kaydı ya da özel
nitelikli veri değiştirmez; K-AUD-2 emsali, `tests/architecture/audit-ledger/Diten.CrmService.md:33`). K-FU06-1, KARAR (a):
toplu sabitleme operatör komutu yok; yeni yazma komutu eklenmez.

## Teslim dilimleri

| dilim | ad | kapsadığı bölümler | gerekli kanıt seviyesi | plan yetenek kimliği | plan MVP |
|---|---|---|---|---|---|
| DL-1 | Platform iç sürüm okuma ucu — bilgi + akış, anahtar kapısı, kiracı, izin listesi, kullanıcı uçları değişmez (AC-1…AC-5; S-1, S-2, S-7, S-19, S-21…S-23) — çekirdek; XMC, onay Beste (FU06-K6) | Platform iç okuma ucu, Sabitlenmiş dosya sürümü, Validation Rules, Failure Path to Verify, Authorization Convention, Gateway / API Routing Decision, Acceptance Criteria, Test Expectations | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-2 | CRM dosya uçları + sabitleme + katalog `file` + süzgeçler (`filePinned` dahil) + DOC-3 alanı ve kuralı (anlık görüntüde dosya sürümü) + okuyucu görünürlüğü (FU06-K7) + denetim bildirimi + mobil sözleşme notu (AC-6…AC-20, AC-23, AC-28…AC-34; S-3…S-18, S-24…S-26, S-31…S-42) + K-11 yerleşim listesinin genişlemesi (K-FU06-14, MOD-0149 test dosyası, XMC-001); Gateway rotası yok, Range geçişi ölçülür — düşerse integration-agent | CRM dosya uçları ve katalog, Doktora gösterilebilir alanı, Sabitlenmiş dosya sürümü, FileRef biçimi, Doktora gösterilebilir kuralı, Katalog satırı ve süzgeçler, Okuma görünürlüğü, Mobil sözleşme notu, Validation Rules, Failure Path to Verify, Authorization Convention, Gateway / API Routing Decision, Acceptance Criteria, Test Expectations, Audited Events (Denetlenen Olaylar) | CT-E2 + E4 (Gateway, AC-23) | plan kimliği yok | plan satırı yok |
| DL-3 | Web: içerik formu alanı ve sabit sürüm satırı, ayrıntı sayfası ve sabit sürüm önizlemesi, 7 dil (AC-21, AC-22, AC-24…AC-26; S-20, S-27…S-30, S-43); yeni ekran yok; liste küçük görseli ve yol formu önizlemesi güncel sürümde kalır (K-FU06-16) | Web, Layout & Shell Contract, İçerik formu, Ayrıntı sayfası, Çeviri, Acceptance Criteria, Test Expectations | CT-E2 + E4 (görsel) | plan kimliği yok | plan satırı yok |

## Handoff

- **Sıradaki adım:** CT-APR-02 bağımsız inceleme (yazandan ayrı oturum) → bulguların kapanışı → CT-APR-01 onay satırı.
  K-FU06-1…K-FU06-16 ve FU06-K7 kilitli (§19.1); açık K-FU06 kararı yok. İnceleme 57ac11ff'in F-1…F-14'ü pakette
  kapatıldı (§18); ikinci bağımsız inceleme bu sürümü ölçer.
- **Beste'ye (sahip + Platform onayı):** DL-1 için XMC-001 onayı; CFG adımı (`CrmUser` ← `crm.knowledge.read`).
- **Mobil ekibe (DL-2 kabulünden sonra):** §11.4 sözleşme notu.
- **integration-agent'a (yalnız AC-23 kırmızıysa):** Gateway'de `Range` / koşullu istek başlıkları ve 206 / 304 geçişi.
- Bu paket kod, commit, push ya da dağıtım izni değildir.
