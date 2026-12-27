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
status: ready-for-dev
runtime_code_allowed: false
owner: module-pack-author
branch: feature/crm/mod-0162-fu06-field-rep-content-file-access
started: 2026-12-07
target: TBD (bu sürümün CT-APR-02 incelemesi + CT-APR-01 onay satırı + sahibin kod izni sonrası)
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

> **`ready-for-dev` — onay satırı bekler; tek başına kod izni vermez.** Sıra: bu sürümün CT-APR-02 incelemesi → aynı SHA'ya
> CT-APR-01 onay satırı → sahibin ayrı kod izni → kod. `runtime_code_allowed: false` bunu söyler; onaydan sonra künye değişmez.
>
> **Ne getirir (FU06-K1 — tek paket, dört istek; FU06-K7 ile beşinci parça):**
> 1. **DOC-2** — temsilci içerik dosyasını CRM üzerinden açar: `GET api/crm/knowledge/contents/{contentId}/file` (bilgi) ve
>    `.../file/download` (akış, Range + ETag — DOC-4 bu uçta karşılanır). Yalnız yayımlanmış ve geçerli içerik; sunulan
>    sürüm içerikte kayıtlı sürümdür (FU06-K2). Platform'a yalnız CRM'in servis kimliğiyle okuduğu iç uç eklenir (FU06-K6).
> 2. **DOC-1** — katalog satırında dosya bilgisi (`file { … }` ya da `null`), Platform'a satır başına çağrı olmadan.
> 3. **DOC-6** — liste süzgeçleri: çoklu ürün, sayfalama, `updatedSince` (eklemeli: `crm.knowledge.manage` sahibinin
>    eski isteği bugünkü yanıtı alır; istisna, okuyucuya satırları daraltan 5. maddedeki görünürlük kuralıdır — F-7).
> 4. **DOC-3** — "Doktora gösterilebilir" alanı: elle işaret + MLR onaylı içerik (FU06-K3; kesin kural K-FU06-4, KARAR).
> 5. **FU06-K7 kapsam eki** — `crm.knowledge.manage` izni olmayan kullanıcıya katalog listesi ve içerik ayrıntısı yalnız
>    yayımlanmış ve geçerlilik aralığındaki içeriği döndürür (bugün temsilci taslakları da listeleyebiliyor). Tek dar ek:
>    `crm.knowledge.path.read` / `crm.knowledge.path.manage` / `crm.knowledge.path.publish` sahibi (MLR inceleyicisi, yol
>    yazarı, yayımcı), geçerliliği ileride başlayan yayımlanmış içeriği de görür (lansman öncesi MLR; K-FU06-18, K-FU06-19,
>    KARAR). Yol anahtarları saha temsilcisi rolüne verilmez (§4.5).
>
> **Kapsam dışı:** DOC-5 küçük resim (iş planı Faz G, FU06-K1), DOC-7 açılma kaydı (şimdilik yok), DOC-8 çevrimdışı
> saklama (mobile yazılı kural; kod işi yok).
>
> Kaynak: Mobil ekibin "Mobil Backend Beklentileri" belgesi rev 16 §3.7 (DOC-1…DOC-8); sahip kararları FU06-K1…FU06-K7 ve
> paket taslağının kararları K-FU06-1…K-FU06-8 ("İkinci tur"), K-FU06-9…K-FU06-10 ("Üçüncü tur"), K-FU06-11…K-FU06-16
> ("Dördüncü tur", inceleme 57ac11ff sonrası), K-FU06-17…K-FU06-18 ("Beşinci tur", inceleme 7286779b sonrası) ve
> K-FU06-19…K-FU06-20 ("Altıncı tur", inceleme b477c9af sonrası) — hepsi Beste, 2026-12-07 —
> `docs/records/decisions/2026-12/mod0162-fu06-owner-decisions-01.md`; K-FU06-21 (Beste, 2026-12-09, canlıya alma adımı) —
> `docs/records/decisions/2026-12/crm-mobile-answers-2026-12-09-owner-decisions.md`. K-FU06-22 (a+) ve K-FU06-23 (a) —
> **sahip kararı, 2026-12-25** (Beste; §19.2; "Yedinci tur", inceleme a19ce1a3 sonrası). K-FU06-24 (a), K-FU06-25 (a),
> K-FU06-26 (a) ve K-FU06-27 (a) — **sahip kararı, 2026-12-26** (Beste; §19.3 "Sekizinci tur", §19.4 "Dokuzuncu tur", §19.5 "Onuncu tur"). Kod atıfları `origin/main` b30aa12b2'den ölçüldü
> (2026-12-07); inceleme bulgularının (57ac11ff F-1…F-14, 7286779b F-1…F-7) kapanış atıfları `origin/main` abfc43f0f'den
> ölçüldü (7286779b atıfları 971652cb7'de de aynı — ilgili yollarda fark yok); inceleme b477c9af F-1…F-4 kapanış atıfları
> `origin/main` 108e6137e'den ölçüldü (incelemenin tabanı 971652cb7 ile aynı satırlar).
>
> **Revizyon (2026-12-25):** inceleme a19ce1a3 F-1…F-6 işlendi (bulgu → yer tablosu §18.1). Ölçüm tabanı `origin/main`
> b0b6c0e02: atıf yapılan kod dosyalarından b30aa12b2'den bu yana satırı kayan üçü (`DataSeeder.cs`, `CrmManifestProvider.cs`,
> `ocelot.json`) yenilendi; ötekilerde atıf yapılan satırlar kaymadı.
>
> **Revizyon (2026-12-26):** inceleme 7e0fff89 F-7…F-14 işlendi (§18.2). F-8 için K-FU06-24 (a) **sahip kararı, 2026-12-26** (§19.3).
> Ölçüm tabanı `origin/main` 5f2784028.
>
> **Revizyon (2026-12-26, ikinci):** inceleme 2e763334 F-15…F-20 işlendi (§18.3). F-15 için K-FU06-25 (a), F-20 için K-FU06-26 (a)
> **sahip kararı, 2026-12-26** (§19.4). Ölçüm tabanı aynı (`origin/main` 5f2784028).
>
> **Revizyon (2026-12-26, üçüncü):** inceleme e1d9b91d F-21…F-24 işlendi (§18.4). F-24 için K-FU06-27 (a)
> **sahip kararı, 2026-12-26** (§19.5). Ölçüm tabanı aynı (`origin/main` 5f2784028).
>
> **Revizyon (2026-12-28, ikinci):** künye `ready-for-dev` oldu (sahip kararı, Beste: «geçir»). Kural, alan, dilim ve ölçüt
> değişmedi. Önceki sürümün incelemesi UYGUN'dur (`docs/records/reviews/MOD-0162-FU06/2026-12-28-ab1bc4cd.md`).
>
> **Revizyon (2026-12-28):** inceleme 869ca598 F-29…F-31 işlendi (§18.6). Yeni sahip kararı yok.
>
> **Revizyon (2026-12-26, dördüncü):** inceleme 23ce6318 F-25…F-28 işlendi (§18.5). Yeni sahip kararı yok. Ölçüm tabanı aynı
> (`origin/main` 5f2784028).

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
dosya sürümü (`FileVersionId` + `FileVersionRecorded`; K-FU06-5), `Url` (K-FU06-24) ve `FileRef` (K-FU06-26) — bu paketin
DL-2'sinde; FU04'ün sahibi de Beste.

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
  sınırlar (FU06-K7); yol anahtarı sahibi (`crm.knowledge.path.read` / `.manage` / `.publish` — MLR inceleyicisi, yol
  yazarı, yayımcı) ek olarak geçerliliği ileride başlayan yayımlanmış içeriği görür (K-FU06-18, K-FU06-19).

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
| Temsilcinin gördüğü katalog | bütün durumlar (taslak, inceleme dahil; liste durum süzmüyor) | `crm.knowledge.manage` yoksa yalnız yayımlanmış + geçerli; ayrıntı aynı kuralla 404 (FU06-K7); yol anahtarı sahibine (inceleyici dahil) ek olarak ileride geçerli yayımlanmış içerik (K-FU06-18, K-FU06-19) |

## 2. Ownership and Boundaries

**Kapsam içi (CRM — Beste):**
- KnowledgeContent'e sabitlenmiş dosya sürümü ve doktora gösterilebilir alanları (§4), yazma komutlarında sabitleme (§3.2).
- İki CRM okuma ucu, katalog satırına `file`, liste süzgeçleri (§3.2, §4.4).
- DOC-3 etkin değer hesabı (MLR türetmesi — FU04 revizyonlarını okur, gönderimde adım anlık görüntüsüne dosya sürümü,
  `Url` ve `FileRef` ekler; §4.3).
- Okuma görünürlüğü: `crm.knowledge.manage` olmayan çağırana liste ve ayrıntıda yalnız yayımlanmış + geçerli içerik
  (FU06-K7; §4.5); `crm.knowledge.path.read` / `.manage` / `.publish` sahibine ek olarak geçerliliği ileride başlayan
  yayımlanmış içerik (K-FU06-18, K-FU06-19).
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
| Okuma görünürlüğü | `KnowledgeContentVisibility.For(ICallerScope)` (Application, tek kural yeri) — üç katmandan birini döndürür: `All` (yazar), `PublishedNotExpired` (yol anahtarı sahibi — inceleyici, yazar, yayımcı; K-FU06-18, K-FU06-19), `ConsumableNow` (okuyucu); `ListKnowledgeContentHandler` ve `GetKnowledgeContentHandler` kullanır | FU06-K7, K-FU06-18; §4.5. `ICallerScope.HasPermission` (`services/Diten.CrmService/src/Diten.CrmService.Application/Common/ICallerScope.cs:16`) |
| DTO | `KnowledgeContentDto` sonuna `File`, `HcpFacing`, `HcpFacingSetting`, `HcpFacingSource`; `KnowledgeContentListDto` sonuna `Page`, `PageSize` | eklemeli kuyruk (SCMM-13 / CL-BE-6 emsali) |
| Komut değişikliği | `CreateKnowledgeContentCommand`, `UpdateKnowledgeContentCommand`, `CreateContentVariantCommand` | `HcpFacingSetting` + `RepinFileVersion` (yalnız Update) eklenir; sabitleme §4.1; Update'in yazacağı değer §4.3 yazma tablosundan (K-FU06-25). `CreateContentVariantCommand` ve `MarkTranslationAssessedCommand`'ı main'de hiçbir API ucu göndermez (yalnız komut, işleyici ve test dosyalarında geçer; ölçüldü abfc43f0f) — bu FU uç açmaz, ikisi işleyici düzeyinde sınanır (F-7; AC-13, AC-20) |
| Denetim bildirimi | yukarıdaki üçü + `ArchiveKnowledgeContentCommand`, `MarkTranslationAssessedCommand` | `ICentralAuditDeclaration` (§21) |
| Depo | `IKnowledgePathRevisionRepository.ListReleaseStateStepFilesAsync(tenantId)` | DOC-3 MLR türetmesi; tek sorgu. Süzgeç: `Status = approved` **ve** `ReleaseState` dolu — yayımlanmış (`released`) **ve** yayını geri çekilmiş (`withdrawn`) revizyonların ikisi de döner (F-1; geri çekme revizyonu silmez, `ReleaseState`'i `State = withdrawn`, `At = geri çekme anı` ile değiştirir ve yolu `inactive` yapar — `KnowledgePathReleaseHandlers.cs:570-571`, `:581`). İzdüşüm: `PathId` + `ReleaseState.State` + `ReleaseState.At` + `ReviewRound.SubmittedAt` (gönderim anı; K-FU06-22) + `Snapshot.Steps` içinden `ContentId` + `FileVersionId` + `FileVersionRecorded` + `Url` (K-FU06-24) + `FileRef` (K-FU06-26). Kullanım: MLR eşleşmesi (§4.3) yalnız `ReleaseState.State = released` satırları (+ K-FU06-12 yol koşulu); `MlrChangedAt` (§4.4) iki durumu da kullanır (yayın anı ve geri çekme anı). Yöntem adı yalnız "released" kümesini söylemez — küme bilinçli olarak geri çekilenleri de içerir. Yol durumu (K-FU06-12) ve yol durum değişim anı (K-FU06-15) için kiracının yolları tek okumayla alınır — mevcut `IKnowledgePathRepository.ListAsync(tenantId)` (`services/Diten.CrmService/src/Diten.CrmService.Domain/Repositories/IKnowledgePathRepository.cs:16`; kullanılan alanlar `Id`, `PathStatus`, `ArchivedAt`, `UpdatedAt`) — liste başına iki sorgu, satır başına sorgu yok; yol deposuna yeni yöntem gerekmez |
| İçerik alanı | `KnowledgeContent.FileRefChangedAt` (DateTimeOffset?) — `FileRef`'in bu FU'dan sonraki son değişim anı; yalnız Update yazar, API yanıtında dönmez (§4.1 kural 7) | K-FU06-22 (a+) |
| İçerik alanı | `KnowledgeContent.UrlChangedAt` (DateTimeOffset?) — `Url`'in bu FU'dan sonraki son değişim anı; aynı yazım kuralı (§4.1 kural 7) | K-FU06-24 (a) — **sahip kararı, 2026-12-26** |
| Anlık görüntü eki | `KnowledgePathRevisionStep.FileVersionId` (Guid?) + `FileVersionRecorded` (bool) — gönderimde içeriğin `PinnedFile.VersionId`'sinden yazılır (`services/Diten.CrmService/src/Diten.CrmService.Application/Features/Knowledge/Path/Review/KnowledgePathReviewSubmission.cs:71-78`) | K-FU06-5 (KARAR); eklemeli, eski revizyonda alan yok |
| Anlık görüntü eki | `KnowledgePathRevisionStep.Url` (string?) — gönderimde içeriğin `Url`'inden yazılır; bugün adım `Url` saklamaz (`KnowledgePathRevision.cs:69-83`) | K-FU06-24 (a) — **sahip kararı, 2026-12-26** |
| Anlık görüntü eki | `KnowledgePathRevisionStep.FileRef` (string?) — gönderimde içeriğin `FileRef`'inden (GUID ya da serbest metin) yazılır; bugün adım `FileRef` saklamaz (aynı satırlar) | K-FU06-26 (a) — **sahip kararı, 2026-12-26** |

### 3.3 Doktora gösterilebilir alanı

| Tür | Ad | Not |
|---|---|---|
| Alan | `KnowledgeContent.HcpFacingSetting` | `auto` / `yes` / `no` (§4.3; K-FU06-4, KARAR; materyal değişince `yes`'in düşmesi K-FU06-25) |
| Hesap | `KnowledgeHcpFacing.Evaluate(setting, mlrMatch)` (Application, saf) | tek kural yeri; liste ve ayrıntı aynı fonksiyonu kullanır |
| Sözleşme | `GET api/crm/knowledge/contract` değerler listesine `hcpFacingSettings` | form seçenekleri koddan değil sözleşmeden |

### 3.4 Web

| Tür | Ad | Not |
|---|---|---|
| Form | `Views/CRM/Knowledge/_Form.cshtml` "İçerik işaretçileri" bölümü | "Doktora gösterilebilir" seçimi + sabitlenmiş sürüm satırı + "Kaydederken belgenin güncel sürümünü kullan" kutusu (K-FU06-8, KARAR); satır ve kutu yalnız `Edit`'te (§11.1) |
| Ayrıntı | `Views/CRM/Knowledge/Details.cshtml` | etkin değer + kaynağı + sabitlenmiş sürüm; önizleme sabitlenmiş sürümü açar |
| Controller | `frontend/Diten.Web/Controllers/CRM/KnowledgeController.cs` | yeni alanların eşlemesi; `HcpFacingSetting`'in CRM'e gidişi ve başarısız kayıttan sonra yeniden çizim (§4.3 form tablosu); `DocumentPreview` sabit sürümü kullanır (`?versionId=`) |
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
   durum kodu okunur ve gövde **okunmadan** atılır. Yoklamanın durum eşlemesi kapalı listedir (F-5): **200** → hak var;
   **403** → hak yok, 400 `knowledge_file_download_not_permitted`; **404** → 400 `knowledge_file_document_not_found`
   (Platform yetkiden sonra sürüm-belge uyuşmazlığında 404 döner, `ControlledDocumentService.cs:583`; depolama nesneyi
   açamazsa onun kodunu döndürür, `DocumentManagementControlledDocumentsController.cs:166-181`); **5xx** ya da zaman aşımı
   → 503 `knowledge_file_dependency_unavailable`; listede olmayan başka her kod da kapalı-başarısızdır (503, kayıt
   yazılmaz). Hepsi geçerse `PinnedFile`'ı yazar.
   Gerekçe: yazarın göremediği **ya da indiremediği** bir QMS belgesi GUID'iyle bağlanıp temsilciye indirilebilir
   yapılamasın (S-12). Ölçülen: sürüm okuması (`ControlledDocumentService.GetVersionAsync`) yalnız Katman 1 okuma +
   Katman 2 View uygular (`services/Diten.Platform/src/Diten.Platform.Application/Features/DocumentManagementControlledDocuments/Services/ControlledDocumentService.cs:463-472`),
   indirme ayrıca Katman 2 `DocumentAccessMatrixAction.Download` ister (aynı dosya `:573-581`) — bu yüzden görme yetmez.
   Kullanıcı indirme ucu indirme kararını akışı açmadan önce verir; uç mevcut (`DocumentManagementControlledDocumentsController.cs:121-127`)
   ve **değişmez** → Platform değişikliği gerekmez, DL-1 kapsamı büyümez. Bedel: Platform depolama akışını açar, CRM
   başlıktan sonra bağlantıyı kapatır; yalnız sabitleme anında olur. Yoklama Gateway üzerinden gider (§3.2) ve CRM
   bağlantıyı kapatınca Gateway'in Platform'dan gövde çekmeyi bırakıp bırakmadığı **ölçülmedi** — bedelin "bir istek"
   olduğu iddia edilmez; AC-23'ün E4 adımında ölçülür ve kanıta yazılır (F-5). Platform kullanıcı uçları değişmez,
   yalnız tüketilir.
3. Diğer durumlarda `PinnedFile` dokunulmaz; Platform çağrılmaz (Platform kapalıyken başlık / etiket düzenlemesi çalışır).
4. Çözülemezse kayıt yazılmaz: belge / sürüm okuması 404 ya da 403 → 400 `knowledge_file_document_not_found`; indirme
   yoklaması kural 2'deki kapalı eşlemeyle (403 → 400 `knowledge_file_download_not_permitted`, K-FU06-11; 404 → 400
   `knowledge_file_document_not_found`); Platform erişilemez, 5xx, zaman aşımı ya da eşlenmemiş kod → 503
   `knowledge_file_dependency_unavailable`.
5. **Yan etki (F-8, bilinçli):** sabitlenmemiş eski içerikte (GUID `FileRef`, `PinnedFile` yok) kural 2 her kayıtta
   çalışır — yalnız başlık değişse bile. Belgeyi göremeyen / indiremeyen başka bir yazarın ya da Platform kapalıyken
   yapılan kaydı 400 / 503 ile düşer ve hiçbir alan yazılmaz. Bu, K-FU06-1'in kapalı-başarısız tercihinin sonucudur:
   sabitlenmemiş içerik ilk başarılı kayıtta sabitlenir; o zamana kadar düzenleme belgeye erişimi olan yazara ve
   Platform'un açık olmasına bağlıdır (§13, AC-13).
6. **Çeviri değerlendirmesi (K-FU06-23 (a) — sahip kararı, 2026-12-25):** kaynak dildeki içerikte Update dolu bir
   `PinnedFile.VersionId`'yi başka bir sürüme taşırsa bu **gövde değişikliği** sayılır ve aynı kümenin arşivsiz çevirileri
   bugünkü yolla `needs_assessment` olur. Bugün ölçüt yalnız beş metin alanına bakar (`FileRef` dahil;
   `KnowledgeContentCommandHandlers.cs:438`, `:493-496`, `:502-507`), `RepinFileVersion` ise dosyayı `FileRef` değişmeden
   değiştirir. **İlk sabitleme** (`PinnedFile` yok → dolu, `FileRef` aynı) ve aynı sürüme yeniden sabitleme değişiklik
   değildir — yoksa K-FU06-21'in toplu kaydı bütün çevirileri açardı (AC-38, S-51).
7. **`FileRef` değişim izi (K-FU06-22 (a+) — sahip kararı, 2026-12-25):** Update `FileRef`'i değiştirirse (ölçüt bugünkü
   `SameText`, `KnowledgeContentCommandHandlers.cs:506`, `:509-510`; boştan dolmak ve boşalmak dahil)
   `KnowledgeContent.FileRefChangedAt = now` yazılır ve bir daha silinmez — değer eski belgeye geri alınsa da. Create,
   ilk sabitleme, `RepinFileVersion` ve öteki alanların değişimi bu alana dokunmaz. Alan `PinnedFile`'da değil içeriktedir:
   `FileRef` önce boşaltılıp sonra başka belgeyle doldurulursa iz kaybolmasın. İzin tek kullanım yeri §4.3 eski revizyon
   maddesidir (AC-40, S-52); aynı `SameText` ölçütünü §4.3'teki elle `yes` kuralı da kullanır (K-FU06-25). `FileRef`'i var olan kayıtta değiştiren tek kod Update'tir (aynı dosya `:457`; ölçüldü b0b6c0e02).
   **`Url` için aynı iz (K-FU06-24 (a) — sahip kararı, 2026-12-26):** Update `Url`'i değiştirirse `KnowledgeContent.UrlChangedAt = now`
   yazılır; ölçüt, silinmeme ve dokunmayan işlemler `FileRefChangedAt` ile aynıdır (AC-42, S-54).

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
2026-12-07). Aşağıdaki kural bağlayıcıdır; eski revizyon maddesi K-FU06-22 kararıdır (2026-12-25).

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

**Elle `yes` ve değişen materyal — K-FU06-25 (a), sahip kararı, 2026-12-26 (inceleme 2e763334 F-15):** elle teyit, verildiği
materyal içindir. Açıkça gönderilen değer her zaman yazılır. Alan gönderilmezse ya da boşsa saklı değer kalır; tek istisna saklı
`yes`'tir: Update materyali değiştiriyorsa `auto` olur. Saklı `no` böyle bir istekte hiç düşmez. Girdi birleşimleri yalnız aşağıdaki
iki tablodadır; öteki bölümler onlara atıf verir (inceleme e1d9b91d F-22). Etkin değer yukarıdaki tabloyla hesaplanır.

**Yazma tablosu (sunucu, Update; AC-17, AC-43, S-53, S-56):**

| Satır | Gönderilen `HcpFacingSetting` | Saklı değer | Materyal değişti mi | Yazılan |
|---|---|---|---|---|
| Y-1 | `yes`, `no` ya da `auto` (açıkça) | hangisi olursa olsun | fark etmez | gönderilen değer |
| Y-2 | yok ya da boş | `yes` | hayır | `yes` |
| Y-3 | yok ya da boş | `yes` | evet | `auto` |
| Y-4 | yok ya da boş | `no` | fark etmez | `no` |
| Y-5 | yok ya da boş | `auto` (alanı olmayan eski belge dahil) | fark etmez | `auto` |

Create ve Variant'ta saklı değer yoktur: gönderilen değer, yok ya da boşsa `auto` yazılır. Küme dışı değer 400'dür (§12).

**Form tablosu (Web, `Edit` ve `Create`; AC-21, S-58, S-59).** "Bu açılış", sayfanın yüklenmesinden başarılı kayda kadardır;
başarısız kayıttan sonra yeniden çizilen form **aynı açılıştır** (inceleme e1d9b91d F-21):

| Satır | Yazar bu açılışta | CRM'e giden | Başarısız kayıttan sonra yeniden çizilen form |
|---|---|---|---|
| W-1 | alana dokunmadı ve seçim boşaltılmadı | boş | ilk açılışta görünen değeri taşır (saklı değer; yeni kayıtta Otomatik); hâlâ "seçilmedi" |
| W-2 | Otomatik, Evet ya da Hayır seçti (boşaltmadan sonra yeniden seçmek dahil) ve seçim ondan sonra boşaltılmadı | seçilen değer, açıkça | aynı değeri ve "yazar bu açılışta seçti" bilgisini taşır; sonraki kayıtta aynı değer yine açıkça gider |
| W-3 | form `Evet`'i boşalttı, yazar yeniden seçmedi | boş | boş seçimi ve yeniden teyit uyarısını taşır |

**Boşaltma tablosu — görünen `Evet` ne zaman boşalır.** Elle teyit, verildiği materyal içindir; `Evet`'in saklı ya da bu açılışta
seçilmiş olması fark etmez (inceleme 23ce6318 F-25). `Hayır` ve `Otomatik` hiç boşaltılmaz.

| Satır | Formdaki olay | `Evet` |
|---|---|---|
| B-1 | `FileRef` ya da `Url`'in değeri değişir: dolar, başka değer alır ya da boşalır; kaynak türü değişince boşalması dahil | boşalır |
| B-2 | "Güncel sürümü kullan" kutusunun durumu değişir: işaretlenir ya da işareti kalkar (inceleme 23ce6318 F-26) | boşalır |
| B-3 | `FileRef`, `Url` ve kutu aynı kalır: gövde ile varlık işaretçisi arasında geçiş, belge listesinin aynı değerle yeniden kurulması, yeniden çizim, öteki alanlar | kalır |

- **Ölçüt değerdir, `change` olayı değil:** kaynak türü değişince form öteki alanları olay üretmeden boşaltır
  (`frontend/Diten.Web/wwwroot/assets/js/CRM/Knowledge/form.js:242-249`, `:258-261`; inceleme e1d9b91d F-23). Sunucu da `FileRef`
  ya da `Url`'in boşalmasını materyal değişikliği sayar.
- **Boş giden seçimin sonucu (W-1, W-3):** yazma tablosunun Y-2…Y-5 satırları. Yalnız saklı `yes`, materyal gerçekten değiştiyse
  `auto` olur; saklı `no` `no` kalır.
- **Değişiklik ölçütü** (yazımdan önce, saklı kayda göre): `FileRef` ya da `Url` değişti — §4.1 kural 7'deki `SameText`,
  boştan dolmak ve boşalmak dahil — ya da dolu `PinnedFile.VersionId` başka bir sürüme taşındı (§4.1 kural 6'daki ölçüt).
  İlk sabitleme (`FileRef` aynı), aynı sürüme yeniden sabitleme ve öteki alanların değişimi değişiklik değildir.
- **Yeniden teyit:** sunucu bilinçli teyidi, saklı değeri kendiliğinden geri yollayan istemciden ayıramaz (ikisi de Y-1); bu yüzden
  form saklı `yes`'i kendiliğinden göndermez (W-1).
- **`no`:** `auto`'ya yalnız yazar, açıkça göndererek döndürür (Y-1; §18 "Yazar" maddesi, F-17).
- **"Gönderilmezse korunur" kuralıyla ilişkisi (F-11):** genel kural odur (Y-2, Y-4, Y-5); tek istisnası Y-3'tür.
- Eski dosyaya ya da adrese sonraki bir kayıtta geri dönmek `yes`'i geri getirmez (değer `auto` olarak saklanmıştır).

**"MLR eşleşmesi" tanımı (ölçülen modelle):** içeriğin `Id`'si, `Status = approved`
(`services/Diten.CrmService/src/Diten.CrmService.Domain/Entities/KnowledgePathRevision.cs:223-229`) ve
`ReleaseState.State = released` olan (`withdrawn` değil, `KnowledgePathRevision.cs:184-196`; §3.2 depo yöntemi `withdrawn`
revizyonları da döndürür — eşleşme onları atlar, yalnız `MlrChangedAt` kullanır, F-1) bir `KnowledgePathRevision`'ın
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
`PinnedFile?.VersionId`, `FileVersionRecorded = true`, içeriğin o anki `Url`'i (K-FU06-24) ve `FileRef`'i (K-FU06-26) taşır.
Bu dört alan aynı dilimde (DL-2) gelir; `FileVersionRecorded = true` olup `Url` ya da `FileRef`'i kaydedilmemiş revizyon
oluşmaz — boş değer, içerikte de boş olduğunu söyler. Eşleşme kuralı:
- `FileVersionRecorded = true` → üç koşul birden gerekir:
  - `adım.FileVersionId == içerik.PinnedFile?.VersionId`. İki taraf da `null` iken yalnız `FileRef` GUID **değilse** eşleşir;
    `FileRef` GUID ve `PinnedFile` yoksa eşleşmez — bağlı belge var ama hangi sürümün onaylandığı bilinmiyor, dosya da
    sunulmuyor (F-14).
  - `adım.FileRef` ile `içerik.FileRef` aynıdır (`SameText`; ikisi de boşsa aynıdır) — K-FU06-26 (a), sahip kararı,
    2026-12-26 (inceleme 2e763334 F-20). Böylece serbest metin `FileRef` başka metne çevrilince ya da boşaltılınca, sabitsiz
    GUID ile gönderilmiş içerikte `FileRef` boşaltılınca ya da serbest metne çevrilince de eşleşme düşer.
  - `adım.Url` ile `içerik.Url` aynıdır (`SameText`; aşağıda, K-FU06-24).

  MLR'den sonra dosya değişirse ya da yeniden sabitlenirse eşleşme düşer — yeniden MLR gerekir.
- `FileVersionRecorded = false` (bu FU'dan önceki revizyonlar; alan yok) — **K-FU06-22 (a+), sahip kararı,
  2026-12-25:** `ContentId` tek başına yetmez; MLR'den sonra dosya değişirse yeni dosya onaylı görünmesin. İlk uyan kural:
  - `UrlChangedAt` dolu → eşleşmez (K-FU06-24 (a) — **sahip kararı, 2026-12-26**).
  - `FileRefChangedAt` dolu → eşleşmez: içerik başka bir belgeye çevrilmiş; yeni belge gönderimden önce yüklenmiş olsa bile.
  - `PinnedFile` dolu → yalnız `PinnedFile.UploadedAt <= revizyon.ReviewRound.SubmittedAt` ise eşleşir (eşit dahil).
    Gönderimden sonra yüklenen sürüm eşleşmez: içerik `false, none` olur; yeni MLR turu ya da elle `yes` gerekir.
  - `PinnedFile` yok, `FileRef` GUID → eşleşmez (sürüm bilinmiyor; dosya zaten sunulmuyor, K-FU06-1); ilk sabitlemeden
    sonra üstteki satır uygulanır.
  - `FileRef` boş ya da serbest metin (ve değişmemiş) → `ContentId` ile eşleşir (sunulan dosya yok).

  Bu revizyonların adımında `FileRef` ve `Url` alanı yoktur; ikisi karşılaştırılmaz ve boş alan "farklı" sayılmaz. Serbest
  metin `FileRef`'in DL-2'den sonraki değişimini de `FileRefChangedAt` satırı düşürür (K-FU06-26; AC-40).

  Ölçüldü: gönderim anı revizyonda zaten saklı (`KnowledgePathReviewHandlers.cs:162-178`,
  `services/Diten.CrmService/src/Diten.CrmService.Domain/Entities/ClaimCountryVersion.cs:87`); Platform yeni sürümü yüklerken
  `UploadedAt`'i yazar ve onu güncel yapar (`ControlledDocumentService.cs:539-549`), bu yüzden gönderimden önce yüklenmiş
  güncel sürüm gönderim anında da günceldi.

  **Açık sınır:** `FileRef`'in MLR gönderimi ile DL-2'nin canlıya çıkışı arasında değişmiş olması izsizdir —
  `FileRefChangedAt` o gün yoktu, revizyon adımı belge kimliğini saklamıyor. Yeni belge gönderimden önce yüklenmişse içerik
  `mlr` görünür; kod bunu ayırt edemez. Aynı sınır `Url` için de geçerlidir. Kapanış, canlıya çıkışta bir kez yapılan
  yazar kontrolüdür (§18, AC-41). O kontrolün listesi GUID `FileRef`'li ve `Url`'li satırları kapsar; yalnız serbest metin
  `FileRef`'li satırlar listede yoktur (dosyaları CRM'den sunulmaz) — bu kalıntı §20'de adıyla durur.

**`Url` ile bağlı materyal — K-FU06-24 (a), sahip kararı, 2026-12-26 (inceleme 7e0fff89 F-8):** video CRM indirme ucundan
gelmez, içeriğe `url` ile bağlanır (§11.4); yalnız dosya sürümüne bakan eşleşme, MLR'den sonra başka videoya çevrilen içeriği
onaylı gösterirdi. Bu yüzden `FileVersionRecorded = true` revizyonda `adım.Url` ile `içerik.Url` de aynı olmalıdır (ölçüt
`SameText`; ikisi de boşsa aynıdır); eski revizyonda iz `UrlChangedAt`'tir.

**Adıyla sınırlar (MLR eşleşmesi ve elle `yes` için; §20'de de yazılı):**
- Aynı adresin arkasındaki dosya dış serviste değiştirilirse sistem bunu göremez; `mlr` ve elle `yes` düşmez.
- `ContentBodyRef` ve `ContentAssetRef` dışarıdadır: serbest metin işaretçilerdir, bu FU onları dosya olarak sunmaz; değişmeleri
  ne eşleşmeyi ne elle `yes`'i düşürür.
- **Yazarın görmediği sürüme teyit:** form, yazarın gördüğü dosya sürümünü sunucuya göndermez; aşağıdaki iki yolda açıkça gönderilen
  `yes` yazarın görmediği sürüme yazılır ve teyit sayılır (Y-1). Yazar bağlanan sürümü kayıttan sonra ayrıntı sayfasında görür (§11.2).
  - Form açıkken belgeye yeni sürüm yüklenir ve kayıt sabitleme yapar — K-FU06-27 (a), sahip kararı, 2026-12-26 (inceleme
    e1d9b91d F-24; §19.5).
  - Form açıkken başka bir yazar içeriğin sabit sürümünü taşır — inceleme bulgusundan gelen, CT'nin yazdığı bilinen sınır. Sahibe
    ayrıca sorulmadı; sahip kararı değildir (inceleme 23ce6318 F-28).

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

**DOC-6 — süzgeçler (hepsi isteğe bağlı; yokken `crm.knowledge.manage` sahibine yanıt bugünküyle aynı; öteki
çağıranlarda görünürlük kuralı §4.5 satırları daraltır — F-7):**

| Parametre | Kural |
|---|---|
| `productIds` | virgüllü GUID listesi, en çok 50; mevcut `productId` ile birleşim (VEYA); geçersiz GUID → 400 |
| `updatedSince` | ISO-8601; `max(CreatedAt, UpdatedAt, ArchivedAt, MlrChangedAt) >= updatedSince` olan satırlar (eşit dahil; istemci kimlikle tekilleştirir). `MlrChangedAt` (saklanmaz, okuma anında; K-FU06-15, KARAR (a)) = içeriği adımında taşıyan revizyonların — §3.2 `ListReleaseStateStepFilesAsync` kümesi: onaylı ve `ReleaseState`'i dolu, `released` **ve** `withdrawn` (F-1) — `ReleaseState.At`'inin (yayın **ve** geri çekme anı — geri çekme aynı alanı yazar, `KnowledgePathReleaseHandlers.cs:579-581`) ve bu revizyonların yollarının durum değişim anının (`UpdatedAt` — yeni sürümle pasifleşme `KnowledgePathReleaseHandlers.cs:384-386`, geri çekmede pasifleşme `:570-571`; `ArchivedAt`) en büyüğü; yalnız `released` revizyonlara bakmak geri çekilen revizyonu kümeden düşürür ve oturum içi geri çekme artımlı yanıtta görünmez (AC-34, S-41); böyle revizyon yoksa yok sayılır. Böylece türetilen `hcpFacing` değişikliği (yayın, geri çekme, K-FU06-12 gereği yolun pasifleşmesi / arşivi) içeriğin `UpdatedAt`'i değişmese de artımlı yanıtta görünür (fazla satır dönebilir; eksik dönmez). Zamanla geçerlilik dışına düşmek değişiklik değildir — istemci `effectiveTo`'yu kendi uygular (§11.4). Okuyucu için yayımdan çekilen / arşivlenen satır yanıtta yoktur (§4.5); sunucu kaldırılan kimlik listesi ya da silinme kaydı döndürmez — kaldırma, oturumun ilk tam eşitlemesiyle öğrenilir (K-FU06-10, KARAR (b)) |
| `filePinned` | `false` → `FileRef` GUID olup `PinnedFile`'ı olmayan satırlar (K-FU06-1 listesi); `true` → `PinnedFile`'ı olanlar; geçersiz değer → 400. Görünürlük kuralı (§4.5) bu süzgeçten önce uygulanır |
| `page`, `pageSize` | yalnız ikisi birlikte verilince sayfalama; `page` ≥ 1, `pageSize` 1–200; sıra **değişmez alanlarla**: `CreatedAt` artan, eşitlikte `Id` artan (K-FU06-13, KARAR (a)) — sayfalar alınırken güncellenen satır yerinden oynamaz, yeni oluşturulan satır sona eklenir; `total` = süzülmüş toplam (sayfadan önce); `page` / `pageSize` yanıtta yankılanır. Kalan risk (sunucu davranışı, beklenir): sayfalar arasında bir satırın görünmez olması (yayımdan çekilme, arşiv) sonraki satırları bir sola kaydırır; okuyucu için görünür hale gelen eski satır (yayımlanma, geçerlilik penceresine girme — `IsConsumableAt`, `KnowledgeContent.cs:152-156`) sona değil kendi `CreatedAt` yerine girer ve sonrakileri bir sağa kaydırır. İkisi aynı turda olursa `total` değişmez ve sınırdaki satır atlanabilir (F-2). İstemci kuralı §11.4'te: silme adayı tekil okumayla teyit edilir (K-FU06-17, KARAR (a)) |

Sayfalama yokken sıra ve `total` bugünkü gibidir (yazar için; öteki çağıranlarda görünürlük süzgecinden sonra aynı sıra)
(`services/Diten.CrmService/src/Diten.CrmService.Application/Features/Knowledge/Content/Handlers/KnowledgeContentQueryHandlers.cs:99-100`).
Süzme bugünkü gibi bellek içindedir (FU02 kararı, `DateTimeOffset` sıralama tuzağı); sunucu tarafı sorgu bu FU'da değil (§20).

### 4.5 Okuma görünürlüğü

FU06-K7 (KARAR, kapsam eki). Bugün `crm.knowledge.read` sahibi her kullanıcı bütün durumları listeler ve ayrıntısını okur:
liste depodan bütün kiracı satırlarını alır ve durum süzmez
(`services/Diten.CrmService/src/Diten.CrmService.Application/Features/Knowledge/Content/Handlers/KnowledgeContentQueryHandlers.cs:30`),
ayrıntı yalnız kiracı ve kimlikle okur (`KnowledgeContentQueryHandlers.cs:132-136`).

**Kural (tek yer, `KnowledgeContentVisibility`; üç katman, ilk uyan kazanır):**
- Çağıranın `crm.knowledge.manage` izni **varsa** (yazar) → `All`: bugünkü davranış, değişiklik yok.
- **Yoksa** ve `crm.knowledge.path.read`, `crm.knowledge.path.manage` **ya da** `crm.knowledge.path.publish` izninden biri
  varsa (MLR inceleyicisi / yol yazarı / yayımcı) → `PublishedNotExpired` (K-FU06-18, KARAR (a), 7286779b F-4; `.path.read`
  K-FU06-19, KARAR (a), b477c9af F-1): `published`, arşivsiz ve süresi geçmemiş (`EffectiveTo` boş ya da
  `now <= EffectiveTo`) satırlar — yani tüketilebilir içerik **artı** `EffectiveFrom`'u ileride olan yayımlanmış içerik.
  Taslak, incelemede, onaylı, pasif, arşivli ve süresi geçmiş içerik bu katmanda da görünmez. Gerekçe (ölçüldü): yol adımı
  ve gönderim yalnız yayımlanmış + arşivsiz ister, `EffectiveFrom`'a bakmaz (`KnowledgePathCommandHandlers.cs:75-88`,
  `KnowledgePathReviewSubmission.cs:57-60`, `KnowledgePathReleaseRules.cs:35-37`); lansman öncesi MLR'de içerik henüz
  geçerli değildir ve yol yazarı onu seçicide, inceleyici inceleme görünümünde görebilmelidir. İnceleyici tasarım gereği
  yalnız `crm.knowledge.path.read` taşır: CRM karar ucu "A reviewer needs only read here" der ve `Perms.Read` ister
  (`services/Diten.CrmService/src/Diten.CrmService.Api/Controllers/CRM/KnowledgePathsController.cs:195-197`); Web inceleyici
  görünümü `ReadPermission` (= `crm.knowledge.path.read`) ister (`frontend/Diten.Web/Controllers/CRM/KnowledgePathsController.Review.cs:363-365`)
  ve içerikleri inceleyicinin token'ıyla okur — başlıklar `:393`, iddia önerileri `:699`, uyum satırları `:749`. Katman
  `.path.read`'i kapsamasaydı inceleyici ileride geçerli içerikte başlık yerine kimlik görür, iddia önerisi atlanır ve uyum
  satırı içeriksiz kurulurdu (K-FU06-19 bunu kapatır). Bu katman **yalnız** katalog listesi ve tekil okumada geçerlidir;
  DOC-2 dosya uçları her çağıran için `IsConsumableAt(now)` ister (§12).
- **Saha temsilcisine yol anahtarı verilmez (K-FU06-19 kuralı):** `crm.knowledge.path.read` saha temsilcisi rolüne
  (canlıda `CrmUser`) **asla** verilmez; aynı gerekçeyle `crm.knowledge.path.manage` ve `.publish` de verilmez — üçünden
  biri temsilciye ileride geçerli (henüz lansmanı yapılmamış) yayımlanmış içeriği açar. Bugünkü temsilci rol listesinde
  yalnız `crm.knowledge.read` var (rol belgesi `execution/domains/commercial-suite/work-packs/mobile/2026-12-07-mobile-backend-answers/ROL-VE-TEST-KULLANICISI.md`
  §1 satır 35, main); temsilci bu karardan etkilenmez. Aynı belgenin §2 "Temsilciye verilmeyecek anahtarlar" tablosu üç
  yol anahtarını da taşır (satır 55, neden: ileride geçerli içeriği açar, K-FU06-19) — tamamlandı. FU06'nın CFG adımı (§19)
  yalnız `crm.knowledge.read` verir.
- **Hiçbiri yoksa** (okuyucu; temsilci dahil) → `ConsumableNow`: liste yalnız `IsConsumableAt(now)` olan satırları döndürür
  (`published`, arşivsiz, `EffectiveFrom <= now <= EffectiveTo`; `KnowledgeContent.cs:152-156`).
- Katmanın dışında kalan satırlar listeden çıkar ve `total`'a sayılmaz; ayrıntı (`GET api/crm/knowledge/contents/{contentId}`)
  aynı kuralla 404 döner (başka kiracının kaydıyla aynı yanıt; varlık sızmaz).
- `crm.knowledge.manage`'siz çağıranın gönderdiği `contentStatus`, `includeArchived`, `effectiveAt` süzgeçleri kuralı
  genişletemez: daraltır ya da boş sonuç verir (`contentStatus=draft` → boş liste; `effectiveAt` geçmiş bir an → kural
  `now` ile uygulanır, sonra `effectiveAt` süzgeci). `filePinned` ve `updatedSince` yalnız katmanın satırları içinde süzer.
- Not (ölçüldü `origin/main` b0b6c0e02; inceleme b477c9af F-2, a19ce1a3 F-5): `crm.knowledge.path.read`, `.manage` ve `.publish`
  **tohumlanmıştır** — 4231dd9d9 ile (`services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/DataSeeder.cs:1512-1514`,
  yerel 97c5 Admin rolüne), Platform manifestinde kayıtlıdır (`services/Diten.Platform/src/Diten.Platform.Application/Features/Crm/SelfRegistration/CrmManifestProvider.cs:242-245`)
  ve CRM yol uçları yedek izin olmadan bu anahtarları ister (`KnowledgePathsController.cs:11` `Perms` takma adı,
  `[HasPermission(Perms.Manage)]` / `[HasPermission(Perms.Read)]`). Orta katman bugün yol anahtarı taşıyan **her** rolde etkindir.
  Kural token'daki izne bakar; kod ortamdan ortama değişmez. "Tanımlı ama tohumlanmamış" diyen sözleşme metni
  (`services/Diten.CrmService/src/Diten.CrmService.Application/Features/Knowledge/Path/Contract/KnowledgePathContract.cs:150`;
  aynı bayat ifade `KnowledgePathsController.cs:19-20` sınıf özetinde) bayattır — düzeltmesi ayrı takiptir, bu paketin
  kapsamında değildir (§20).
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
(`ClaimsController.cs:31`), kavramlar (`KnowledgeConceptsController.cs:352`). Bu kullanıcılar (`crm.knowledge.manage`'siz)
yayımlanmamış ya da süresi geçmiş içeriği artık göremez; inceleme görünümünde yayımdan düşmüş içeriğin başlığı yerine
kimliği görünür. Tam istisna yalnız `crm.knowledge.manage`'dir (K-FU06-9, KARAR (a), "Üçüncü tur"). K-FU06-18 (KARAR (a),
"Beşinci tur") K-FU06-9'u **dar olarak genişletir**: `crm.knowledge.path.manage` ya da `crm.knowledge.path.publish` sahibi
yol seçicisinde (`KnowledgePathsController.Studio.cs:145`) ve MLR inceleme görünümünde (`KnowledgePathsController.Review.cs:393`)
geçerliliği ileride başlayan yayımlanmış içeriği de görür (lansman öncesi MLR); taslak / incelemede / onaylı / pasif /
arşivli / süresi geçmiş içeriği yine görmez. K-FU06-19 (KARAR (a), "Altıncı tur") aynı orta katmanı yalnız
`crm.knowledge.path.read` taşıyan MLR inceleyicisine de uygular: inceleme görünümünde başlıklar (`Review.cs:393`), iddia
önerileri (`:699`) ve uyum satırları (`:749`) ileride geçerli yayımlanmış içerik için de dolar; inceleyici için yan etki
yalnız yayımlanmamış ve süresi geçmiş içerikte kalır. `crm.claim.manage` ve `crm.knowledge.concept.manage` istisna
değildir — onlar için yan etki K-FU06-9'daki gibi kabul edildi.

## 5. Repo Scope

**DL-1 (Platform — Beste onayı, FU06-K6):**
- `services/Diten.Platform/src/Diten.Platform.API/Controllers/Internal/InternalControlledDocumentVersionsController.cs` (yeni); `services/Diten.Platform/src/Diten.Platform.Application/Features/DocumentManagementControlledDocuments/Internal/**` (yeni).
- LoginOnly / iç yol bekçi listeleri (yalnız yeni denetleyicinin satırı) ve testleri; `services/Diten.Platform/tests/Diten.Platform.Application.Tests/**` (yeni testler).

**DL-2 (CRM):**
- Api: `services/Diten.CrmService/src/Diten.CrmService.Api/Controllers/CRM/KnowledgeContentFilesController.cs` (yeni), `KnowledgeContentsController.cs` (yalnız liste parametreleri), `Models/CRM/KnowledgeRequests.cs` (iki alan).
- Application: `services/Diten.CrmService/src/Diten.CrmService.Application/Features/Knowledge/` — `Content/**` (sorgular, komut alanları, sabitleme, `Handlers/KnowledgeContentQueryHandlers.cs` görünürlük kuralı — FU06-K7, K-FU06-18, K-FU06-19), `KnowledgeDtos.cs`, `KnowledgeMapper.cs`, `Contract/KnowledgeContract.cs`, yeni `KnowledgeHcpFacing.cs`, yeni `Content/KnowledgeContentVisibility.cs`, `Path/Review/KnowledgePathReviewSubmission.cs` (yalnız adım anlık görüntüsüne dosya sürümü, `Url` ve `FileRef` — K-FU06-5, K-FU06-24, K-FU06-26).
- Domain: `services/Diten.CrmService/src/Diten.CrmService.Domain/Entities/KnowledgeContent.cs` (dört alan — `PinnedFile`, `HcpFacingSetting`, `FileRefChangedAt`, `UrlChangedAt` (K-FU06-24) — + gömülü sınıf + yorum düzeltmesi), `Entities/KnowledgePathRevision.cs` (`KnowledgePathRevisionStep`'e dört eklemeli alan: `FileVersionId`, `FileVersionRecorded`, `Url` — K-FU06-24, `FileRef` — K-FU06-26), `Repositories/IKnowledgePathRevisionRepository.cs` (bir yöntem: `ListReleaseStateStepFilesAsync`, §3.2).
- Persistence ve Infrastructure: `services/Diten.CrmService/src/Diten.CrmService.Persistence/` (class-map, revizyon depo yöntemi + gerekirse indeks); `services/Diten.CrmService/src/Diten.CrmService.Infrastructure/Knowledge/` (iki adaptör), `DependencyInjection.cs`.
- K-11 yerleşim kuralının FU06'nın iki eylemine genişlemesi (K-FU06-14, KARAR (a); XMC-001 — MOD-0149 dosyaları, yalnız aşağıdaki satırlar):
  - `services/Diten.CrmService/src/Diten.CrmService.Api/Filters/RequireTokenTenantAttribute.cs` — **yalnız XML yorumu** (bugün `:13-16` yalnız MOD-0149 U-1 / U-3 / U-4'ü anar): izinli eylemlere `KnowledgeContentFilesController`'ın iki eylemi eklenir; "öteki uçlar BL-324" cümlesi kalır; öznitelik kodu değişmez.
  - `services/Diten.CrmService/tests/Diten.CrmService.Application.Tests/AccountLookup/AccountLookupApiTests.cs` (MOD-0149'un test dosyası) — dosya başı yorumu (`:31-33`), K-11 testinin `<summary>`'si (`:176-179`, "and on no other endpoint") ve adı (`AC_AR_15_K11_filter_is_on_u1_u3_and_u4_only_and_never_global`, `:181`) listedeki eylemleri anacak biçimde güncellenir; `Assert.Equal` beklenen listesine (`:199-206`) iki satır eklenir (F-3).
  - Birleştirme sırası: MOD-0155-FU08 aynı listeye, yoruma ve test adına kendi iki eylemini ekler (K-FU08-5 (a)); ikinci birleşen dal listeyi, yorumu, özeti ve adı birleştirir, birinin satırını silmez.
- `tests/architecture/audit-ledger/Diten.CrmService.md` (yalnız `## Bilinen borç`'tan beş satır çıkar); `services/Diten.CrmService/tests/**`.
- `tests/architecture/TenantArchitecture.ArchitectureTests/AuditTrailStandardTests.cs` — yalnız `["Diten.CrmService"]` satırının
  `Debt` sayısı: uygulama günündeki değer **eksi 5** (5f2784028'de 167, `:68`). Sayı kesin eşitlikle karşılaştırılır; aynı
  değişiklikte düşürülmezse AC-20 yeşil olmaz (F-12). Defterin ve bu satırın birleşme sırası FU08 → FU06 → FU09 → FU10'dur
  (K-FC-16, K-FU10-7); sıra bozulursa ikinci birleşen dal sayıyı yeniden ölçer, öteki dalın satırını geri getirmez.

**DL-3 (Web):**
- `frontend/Diten.Web/Views/CRM/Knowledge/_Form.cshtml`, `Details.cshtml`; `frontend/Diten.Web/Controllers/CRM/KnowledgeController.cs`; `frontend/Diten.Web/Models/CRM/KnowledgeViewModels.cs`; `frontend/Diten.Web/wwwroot/assets/js/CRM/Knowledge/form.js`.
- `frontend/Diten.Web/Resources/Views/CRM/Knowledge/KnowledgeIndex.*.resx` (7 dil); Web testleri.

## 6. Protected Paths

- `.antigravity/**` (kullanıcı onayı).
- `gateway/Diten.ApiGateway/**/ocelot.json` (yalnız integration-agent; bu FU rota gerektirmez, §15).
- `services/Diten.Platform/**` — §5 DL-1 listesi DIŞINDA; özellikle
  `Controllers/DocumentManagementControlledDocumentsController.cs` ve `ControlledDocumentService` (kullanıcı yolu, FU06-K6),
  `IContentStorageGateway` ve uygulaması, `InternalDocumentRepository*` (PLT-W6-DOC).
- `services/Diten.AuthService/**` (rol yetkisi CFG adımı, kod değil).
- FU04 / KP-2 / KP-3 kodu (`Features/Knowledge/Path/**`) — §5'teki iki dokunuş (gönderimde adım anlık görüntüsüne dosya
  sürümü, `Url` ve `FileRef`; revizyon depo okuma yöntemi) DIŞINDA değişmez; MLR turu, yayın, geri çekme kuralları aynen kalır
  (K-FU06-5, K-FU06-24, K-FU06-26).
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
| `crm.knowledge.read` saha rolünde (`CrmUser`) | DOC-2 kabul ölçütü | **CFG adımı** (FU06-K5; canlıda AC-41'den sonra, §19); bugün yalnız yerel 97c5 Admin tohumunda (`services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/DataSeeder.cs:1508`) |
| Gateway `/api/crm/knowledge/{everything}` GET | iki yeni uç | var (`gateway/Diten.ApiGateway/ocelot.json:4143-4160`); Range / 206 geçişi ölçülmedi (§15) |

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
  yeniyse "Belgenin daha yeni bir sürümü var (v{m})" bilgi rozeti. Satırın kaynağı her çizimde saklı kayıttır: `Edit` açılışında
  okunan içerik; başarısız kayıttan sonra Web içeriği CRM'den yeniden okur (`KnowledgeController.cs:709`), çünkü gönderilen model bu
  bilgiyi taşımaz. İçerik okunamazsa satır da "sabitlenmemiş" uyarısı da çizilmez; belgenin güncel sürümü okunamazsa rozet çizilmez.
- Kutu: "Kaydederken belgenin güncel sürümünü kullan" (`RepinFileVersion`) — K-FU06-8, KARAR; yazar bilerek seçer, varsayılan
  işaretsiz. Kutu ve sabit sürüm satırı yalnız `Edit`'te çizilir: `RepinFileVersion` yalnız Update'tedir (§3.2), yeni kayıt zaten
  güncel sürümü sabitler (§4.1 kural 2). Kaynak türü belgeden çıkınca kutunun işareti kalkar; `value`'su silinmez (bugünkü `clearOthers`
  her girdinin değerini siler, `form.js:244`; boş değerin Web'de bağlama hatası vermesi beklenir, ölçülmedi). Başarısız kayıttan
  sonra kutu gönderildiği gibi, işaretliyse işaretli çizilir (inceleme 869ca598 F-29): işaret kaybolursa yeni sürüm için verilen `Evet`
  eski sabit sürüme yazılırdı.
- **Seçimin gidişi ve yeniden teyit (K-FU06-25):** kural §4.3 form ve boşaltma tablolarıdır (W-1…W-3, B-1…B-3). CRM'e değer yalnız
  yazar bu açılışta seçtiyse gider; boşaltılan seçimde form yeniden teyit uyarısını gösterir (`HcpFacingReconfirm`). Boş giden
  alanın sonucu yazma tablosundadır.
- **Başarısız kayıt (inceleme e1d9b91d F-21):** Web, kendi doğrulama hatasında ve CRM hatasında (4xx, 5xx, yanıt yok) sayfayı
  gönderilen modelle yeniden çizer (`KnowledgeController.cs:79-82`, `:95-97`, `:124-127`, `:137-139`). Tarayıcı Web'e görünen değerle
  birlikte seçim durumunu gizli bir alanda yollar; Web değeri komuta yalnız durum "seçildi" ise koyar. Gizli alan CRM'e gitmez ve
  kullanıcı alanı değildir (`form_field_count`'a girmez).
- **Sözleşme okunamazsa (inceleme 23ce6318 F-27):** Web bugün hiçbir seçenek listesini doldurmadan döner
  (`KnowledgeController.cs:413-420`). Seçeneksiz seçim kutusu taşınan değeri gösteremez ve boş yollar; içerik türü, durum, kaynak ve
  konu da zorunlu olduğu için yazar formu yeniden gönderemez. Kural: formdaki her seçim kutusunda modeldeki dolu değer listede yoksa
  o değer, ek çağrı yapılmadan, tek seçenek olarak eklenir (`FileRef` ve isteğe bağlı `TopicId`, `AudienceProfileId`, `ConceptNodeId`,
  `ProductId`, `CampaignId` dahil; onlar kaybolursa form yine geçer ve CRM'e boş yazılırdı, inceleme 869ca598 F-30). Etiket: `HcpFacingSetting`'te `HcpFacingAuto` /
  `HcpFacingYes` / `HcpFacingNo` anahtarı, öteki sözleşme değerlerinde bugünkü `CodeLabel` anahtarı (anahtar yoksa kod), başvuru
  kimliklerinde kimliğin kendisi. Bu sabit liste değildir: yalnız modeldeki değer eklenir, öteki seçenekler yine sözleşmeden gelir.
  Boş modelde (W-3) seçenek eklenmez.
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
  `HcpFacingSourceMlr`, `HcpFacingSourceNone`, `HcpFacingReconfirm` (K-FU06-25), `PinnedFileVersion`, `NewerDocumentVersionAvailable`, `RepinFileVersion`,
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
  listede yoktur, tekil okumada 404'tür. Gönderilen `contentStatus` / `includeArchived` kuralı genişletemez. (Yol anahtarı
  istisnası — K-FU06-18, K-FU06-19 — yalnız `crm.knowledge.path.read` / `.manage` / `.publish` sahibine uygulanır; bu
  anahtarlar temsilci rolüne verilmez, temsilci rolünü etkilemez — §4.5.)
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
  satır yerinden oynamaz. Ama sayfalar arasında bir satır görünmez olur, başka bir eski satır görünür hale gelirse (yayımlanma,
  geçerlilik penceresine girme — kendi `createdAt` yerine girer, sona eklenmez) `total` değişmeden sınırdaki satır atlanabilir
  (F-2). Bu yüzden **sayfalı tam eşitlemede her silme adayı tek tek teyit edilir (K-FU06-17, KARAR (a)):** tam listede
  olmayan her yerel kimlik için `GET api/crm/knowledge/contents/{contentId}` çağrılır — **404** → yerel kopya (meta veri +
  dosya) silinir; **200** → korunur. Başka her yanıtta (5xx, zaman aşımı, ağ yok) silinmez, sonraki eşitlemede yeniden
  denenir. Sayfasız tam eşitleme tek yanıttır, teyit gerekmez. Sunucu değişmez: tekil okuma görünmeyen içerik için zaten 404,
  görünen için 200 döner (FU06-K7; AC-29). Ek önlem olarak sayfalar arasında `total` değişirse istemci turu silme yapmadan
  bırakıp baştan alabilir; tek başına yetmez.
- **Kabul edilmiş kalıntı risk (K-FU06-20, KARAR (a); inceleme b477c9af F-3):** teyit yalnız silme adaylarını kapsar.
  Dengeli değişimde atlanan sınır satırı istemcide **hiç yoksa** (ör. cihaz çevrimdışıyken yayımlanmış içerik) tam
  eşitlemede gelmez, silme adayı olmadığı için teyit onu görmez ve zamanları eski olduğu için sonraki `updatedSince`
  yanıtına da girmez; satır ancak **bir sonraki oturumun** tam eşitlemesinde gelir. Bu risk bir sonraki oturuma kadar
  sınırlıdır ve kabul edildi: sunucu değişmez, sayfalı tam eşitlemeden sonra ek sayfasız doğrulama istenmez. Silinmesi
  gereken bir kopya bu yüzden tutulmaz (silme tarafı teyitle kapalıdır); yalnız yeni görünür olmuş bir içeriğin cihaza
  gelişi bir oturum gecikebilir.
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
| `HcpFacingSetting` (yazma) | ∈ {`auto`, `yes`, `no`}. Açıkça gönderilen değer her zaman yazılır. Alan gönderilmezse ya da boşsa: Create ve Variant'ta `auto`; Update'te **saklı değer korunur** (`ClaimRefs` ile aynı kural, `KnowledgeContentCommandHandlers.cs:401-408`; F-11) — tek istisna: materyal değiştiyse saklı `yes` `auto` olur (K-FU06-25). Birleşimler: §4.3 yazma tablosu; formun ne gönderdiği: §4.3 form tablosu. Otomatiğe dönmek için `auto` açıkça gönderilir | 400 `knowledge_hcp_facing_invalid` |
| `RepinFileVersion` (Update) | bool; `FileRef` GUID değilse yok sayılır | — |
| `FileRef` (yazma) | GUID ise yazarın token'ıyla çözülür; yazarın görme **ve** indirme hakkı ispatlanır (K-FU06-11); indirme yoklaması kapalı eşleme: 200 hak var, 403, 404, 5xx / zaman aşımı / eşlenmemiş kod (§4.1 kural 2; F-5) | 403 → 400 `knowledge_file_download_not_permitted`; 404 (görme ya da yoklama) → 400 `knowledge_file_document_not_found`; 5xx / zaman aşımı / eşlenmemiş kod → 503 `knowledge_file_dependency_unavailable`; kayıt yazılmaz |
| `If-Range` (indirme) | CRM sabit özetle karşılaştırır (F-13) | uyuşmazlık hata değildir: `Range` iletilmez, 200 tam gövde |
| `productIds` | ≤ 50 GUID, virgüllü | 400 |
| `page` / `pageSize` | ikisi birlikte; `page` ≥ 1; `pageSize` 1–200; sıra `CreatedAt` artan + `Id` (K-FU06-13) | 400 |
| `updatedSince` | ISO-8601 | 400 |
| `filePinned` | `true` / `false` | 400 |
| okuma görünürlüğü (liste, tekil okuma) | `crm.knowledge.manage` yoksa: `crm.knowledge.path.read` / `.manage` / `.publish` sahibine `published` + arşivsiz + süresi geçmemiş (ileride geçerli dahil; K-FU06-18, K-FU06-19), ötekine yalnız `IsConsumableAt(now)` (FU06-K7, §4.5); istemci süzgeci genişletemez; DOC-2 dosya uçları her çağıran için `IsConsumableAt(now)` | listede yok / tekil okumada 404 (varlık sızmaz) |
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
| İndirme yoklaması 404 (sürüm-belge uyuşmazlığı ya da depoda nesne yok) / 5xx / zaman aşımı / eşlenmemiş kod (ör. 401) | 400 `knowledge_file_document_not_found` / 503 `knowledge_file_dependency_unavailable`; bağ kurulmaz; gövde okunmaz (F-5) |
| Sabitlenmemiş eski içerik (GUID `FileRef`, `PinnedFile` yok) yalnız başlığı değiştirilerek kaydedilir — belgeyi göremeyen / indiremeyen başka bir yazar ya da Platform kapalı | 400 `knowledge_file_document_not_found` / `knowledge_file_download_not_permitted` ya da 503; hiçbir alan yazılmaz (bilinçli yan etki, §4.1 kural 5; F-8) |
| Özet uyuşmazlığı | 502; bayt yok; hata günlüğü |
| Eski revizyonla MLR'den geçmiş içerik, gönderimden sonra yüklenmiş sürüme sabitlenir | kayıt başarılı; `hcpFacing: false, source: none` (K-FU06-22) |
| Eski revizyonla MLR'den geçmiş içeriğin `FileRef`'i, gönderimden önce yüklenmiş başka bir belgeye çevrilir | kayıt başarılı; `hcpFacing: false, source: none` (`FileRefChangedAt` dolu; K-FU06-22) |
| MLR'den geçmiş içeriğin `Url`'i değişir | kayıt başarılı; `hcpFacing: false, source: none` (K-FU06-24 — **sahip kararı, 2026-12-26**) |
| MLR'den geçmiş içeriğin serbest metin `FileRef`'i değişir ya da boşalır | kayıt başarılı; `hcpFacing: false, source: none` (K-FU06-26) |
| Eski istemci `HcpFacingSetting` göndermeden günceller; materyal değişmez | saklı değer (`yes` ve `no`) kalır (F-11; Y-2, Y-4) |
| Saklı `yes` varken `FileRef`, `Url` ya da sabit sürüm değişir, `HcpFacingSetting` gönderilmez ya da boştur | kayıt başarılı; saklı değer `auto`, MLR eşleşmesi yoksa `hcpFacing: false, source: none` (K-FU06-25; Y-3) |
| Aynı değişiklikte saklı değer `no`, alan gönderilmez ya da boştur | `no` kalır (Y-4) |
| Aynı değişiklikte `yes` / `no` / `auto` açıkça gönderilir | gönderilen değer yazılır; saklı `yes` iken açıkça gönderilen `no`, `no` olarak yazılır (Y-1; F-22) |
| Web formunda yazar seçim yapar; kayıt Web doğrulamasıyla, CRM 4xx ya da 5xx ile düşer; yazar yeniden kaydeder | yeniden çizilen form seçimi korur; ikinci kayıtta aynı değer açıkça gider (W-2; e1d9b91d F-21) |
| Aynı akışta CRM sözleşmesi de okunamaz | taşınan seçim, `FileRef` ve öteki seçim kutularının değerleri seçenek olarak kalır; form yeniden gönderilebilir ve aynı değerler gider; içerik de okunamazsa sabit sürüm satırı çizilmez, okunursa çizilir (23ce6318 F-27, 869ca598 F-31) |
| Web formunda `Evet` görünürken belge ya da adres değişir veya boşalır (kaynak türüyle boşalması dahil), kutu işaretlenir ya da işareti kalkar | seçim boşalır, uyarı çizilir; yeniden seçilmezse alan boş gider (B-1, B-2, W-3; e1d9b91d F-23, 23ce6318 F-26) |
| Yeni kayıtta `Evet` seçiliyken kayıt düşer, yazar belgeyi değiştirip yeniden kaydeder | seçim boşalır; yeniden seçilmezse `auto` yazılır (B-1; 23ce6318 F-25) |
| Kaynak içerik `RepinFileVersion` ile yeni sürüme taşınır | arşivsiz çeviriler `needs_assessment`; ilk sabitlemede değişmez (K-FU06-23) |
| Eşzamanlılık (içerik kaydı) | mevcut 409 `knowledge_content_concurrency_conflict` (`KnowledgeReasonCodes`) |
| Okuyucu (`crm.knowledge.manage` yok) katalog ister; kiracıda taslak / incelemede / onaylı / pasif / arşiv / süresi geçmiş / henüz geçerli olmayan satırlar var | yalnız tüketilebilir satırlar; ötekiler listede yok, `total`'a sayılmaz — her durum ayrı test (FU06-K7) |
| Okuyucu taslak içeriğin tekil okumasını ister | 404 (başka kiracının kaydıyla aynı yanıt) |
| Okuyucu `contentStatus=draft` ya da `includeArchived=true` gönderir | boş liste / arşiv satırı yok; kural genişlemez |
| Yazar (`crm.knowledge.manage` var) aynı istekleri yapar | bugünkü gibi bütün durumlar; taslak ayrıntısı 200 |
| Yol anahtarı sahibi (`crm.knowledge.path.read`, `.manage` ya da `.publish` — her biri ayrı; `crm.knowledge.manage` yok) katalog / tekil okuma ister | tüketilebilir + geçerliliği ileride başlayan yayımlanmış satırlar; taslak / incelemede / onaylı / pasif / arşiv / süresi geçmiş yok, tekilde 404 — her durum ayrı test (K-FU06-18, K-FU06-19) |
| Yalnız `crm.knowledge.path.read` taşıyan MLR inceleyicisi ileride geçerli yayımlanmış içeriği okur (inceleme görünümünün başlık / iddia önerisi / uyum satırı okuması) | liste ve tekil okumada 200 (K-FU06-19) |
| Yol anahtarı sahibi ileride geçerli içeriğin dosyasını DOC-2 ucundan ister | 404 `knowledge_file_not_available` (dosya uçları katmanı kullanmaz) |
| Platform iç uç: anahtar yok / yanlış | 401, hiçbir okuma yapılmadan |
| Platform iç uç: `Authorization` başlığı var | 401 |
| Platform iç uç: izinsiz `sourceModule` / bilinmeyen ya da pasif kiracı / başka kiracı / sürüm başka belgenin | 404 |

## 14. Authorization Convention

| Eylem | Anahtar | Kaynak |
|---|---|---|
| Katalog, dosya bilgisi, indirme | `crm.knowledge.read` | `services/Diten.CrmService/src/Diten.CrmService.Application/Features/Knowledge/KnowledgePermissions.cs:12`; FU06-K4 |
| `HcpFacingSetting`, sürüm sabitleme (Create / Update / Variant) | `crm.knowledge.manage` (mevcut) + yazarın Platform `controlled-documents.view` ve `.version.view` yetkisi + belge üzerinde Katman 2 `Download` eylemi (sabitleme anında; K-FU06-11) | mevcut kullanıcı uçları (detay, sürüm, indirme — indirmenin yalnız durum kodu) |
| Platform iç uç | iç anahtar + `sourceModule = CRM` izin listesi; kullanıcı izni YOK | PLT-W6-DOC emsali |
| Okuma görünürlüğü (katalog + tekil okuma) | `crm.knowledge.manage` varsa bütün durumlar; yoksa `crm.knowledge.path.read` / `.manage` / `.publish` varsa tüketilebilir + ileride geçerli yayımlanmış (K-FU06-18, K-FU06-19); hiçbiri yoksa yalnız tüketilebilir (FU06-K7, §4.5) | `ICallerScope.HasPermission` (`services/Diten.CrmService/src/Diten.CrmService.Application/Common/ICallerScope.cs:16`) |
| Rol | `crm.knowledge.read` → canlı `CrmUser` (FU06-K5); `crm.knowledge.path.read` / `.manage` / `.publish` temsilci rolüne **verilmez** (K-FU06-19, §4.5) | CFG adımı (§19) |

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

- İki yeni CRM ucu mevcut `/api/crm/knowledge/{everything}` GET rotasının altında (`ocelot.json:4143-4160`, downstream 5061).
  Yeni rota yazılmaz.
- Platform iç uçları `/api/internal/*` altında; Gateway'de rotası yok ve eklenmez.
- **Ölçülmedi:** Ocelot'un `Range` / `If-None-Match` / `If-Range` başlıklarını iletip 206 / 304 / `Content-Range`'i aynen
  döndürüp döndürmediği ve büyük gövdede zaman aşımı; sabitleme yoklamasında (§4.1 kural 2) CRM bağlantıyı başlıktan sonra
  kapatınca Gateway'in Platform'dan gövde çekmeyi bırakıp bırakmadığı (F-5). AC-23 bunları Gateway üzerinden sınar. Başlık düşüyor ya da yanıt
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
- [ ] AC-12 (zorunlu) — CRM kiracı: başka kiracının `contentId`'si bilgi ve indirmede 404, aynı kimlik sahibine 200 (farklı-çift test); token'da `tenant_id` yoksa 400 ve Platform çağrılmaz; K-11 yerleşim testi (`AccountLookupApiTests.cs`) özniteliği yalnız şu eylemlerde bulur: MOD-0149'un eylemleri (bugün `AccountController.Lookup`, `.LookupValidation`, `.ShipTo`) + FU06'nın iki eylemi + main'e o ana kadar aynı kararla birleşmiş öteki dalların eylemleri (MOD-0155-FU08 iki eylem ekler, K-FU08-5; ikinci birleşen dal listeyi günceller); genel filtre listesinde bulmaz; testin adı ve `<summary>`'si bu listeyi anar, "yalnız U-1 / U-3 / U-4" demez (K-FU06-14, KARAR (a); F-3).
- [ ] AC-13 (zorunlu) — Sabitleme: GUID `FileRef` ile Create / Update / CreateContentVariant belgenin o anki sürümünü yazarın token'ıyla çözer, yazarın indirme hakkını ispatlar ve `PinnedFile`'ı yazar (Create / Update API üzerinden; `CreateContentVariantCommand`'ın API ucu yok — işleyici düzeyinde, F-7); yazar belgeyi göremiyorsa 400 `knowledge_file_document_not_found` ve hiçbir alan yazılmaz; görme hakkı olup indirme hakkı olmayan yazar 400 `knowledge_file_download_not_permitted` alır ve hiçbir alan yazılmaz, aynı belgede indirme hakkı olan yazar sabitler (görür-ama-indiremez çifti; indirme ucunun gövdesi okunmaz — K-FU06-11, KARAR (a)); indirme yoklamasının her durum kodu ayrı test edilir — 200 sabitler, 403 → 400 `knowledge_file_download_not_permitted`, 404 → 400 `knowledge_file_document_not_found`, 500 / 503 / zaman aşımı / eşlenmemiş kod (401) → 503 ve hiçbir alan yazılmaz — ve her birinde sahte istemci gövde akışından okunan bayt sayısının 0 olduğunu ve yanıtın elden çıkarıldığını kaydeder (F-5); Platform kapalıysa 503 ve hiçbir alan yazılmaz; `FileRef` değişmeden ve sabit varken Platform hiç çağrılmaz; `RepinFileVersion = true` sabiti güncel sürüme taşır; sabitlenmemiş eski içerik (GUID `FileRef`, `PinnedFile` yok) yalnız başlık değiştirilerek, belgeyi göremeyen / indiremeyen yazarca kaydedilince 400, Platform kapalıyken 503 döner ve hiçbir alan yazılmaz (F-8).
- [ ] AC-14 (zorunlu) — Sabit sürümü olmayan eski kayıt katalogda `file: null`, indirmede 404 `knowledge_file_version_not_pinned` verir; yazar bir kez kaydedince sabitlenir ve indirilebilir olur; yazar `GET api/crm/knowledge/contents?filePinned=false` ile bu satırları listeler (salt okuma; toplu sabitleme komutu yok) (K-FU06-1, KARAR (a)).
- [ ] AC-15 (zorunlu) — Katalog satırında `file` nesnesi `PinnedFile`'dan dolar (`documentId, versionId, versionNumber, fileName, mediaType, byteSize, checksum, checksumAlgorithm, uploadedAt`); belgesiz, serbest metinli ve sabitsiz satırda `null`; N satırlık liste isteği Platform'a **sıfır** çağrı yapar (çağrı sayan sahte istemciyle test).
- [ ] AC-16 (zorunlu) — Liste süzgeçleri eklemeli: yeni parametresiz istek **yazar token'ıyla (`crm.knowledge.manage`)** bugünkü yanıtla aynı satırları, sırayı ve `total`'ı verir (eski sorgu anlık görüntü testi; öteki token'larda görünürlük kuralı satırları daraltır — AC-28, AC-35; F-7); `productIds` `productId` ile birleşim; `page`+`pageSize` ile `total` süzülmüş toplamdır ve sayfalar örtüşmez; `updatedSince` yalnız o andan sonra oluşturulan / güncellenen / arşivlenen ya da MLR durumu değişen (AC-34) satırları verir (yazar için; okuyucu için AC-28); sayfa sırası AC-33; geçersiz değerler 400.
- [ ] AC-17 (zorunlu) — Doktora gösterilebilir (K-FU06-4, KARAR (a); içerik türü sezgisi yok): `yes` → `hcpFacing: true, source: manual`; `no` → `false, manual` (içerik MLR'den geçmiş yolda olsa bile); `auto` + `approved` ve `released` revizyonda adım → `true, mlr`; `auto` + yayını geri çekilmiş (`withdrawn`) ya da onaylanmamış revizyon → `false, none`; `auto` + `approved` ve `released` revizyon ama yolu bugün `inactive` (yeni sürüm yayımlandı) → `false, none`; yolu arşivlenmiş → `false, none` (K-FU06-12, KARAR (a); her biri ayrı test); alanı olmayan eski belge `auto` okunur. `HcpFacingSetting` göndermeyen ya da boş gönderen Update saklı `no`'yu hiç, saklı `yes`'i ise materyal (`FileRef`, `Url`, sabit sürüm) değişmiyorsa değiştirmez; açıkça gönderilen `auto` ikisini de değiştirir (§4.3 yazma tablosu; F-11, S-53); materyal değişen satırlar AC-43'tedir (K-FU06-25). Liste MLR kümesini tek depo sorgusuyla hesaplar. Dosya sürümü eşleşmesi (K-FU06-5, KARAR (b)) AC-31'dedir.
- [ ] AC-18 (zorunlu) — Bütünlük: Platform bilgisindeki `checksum` sabitlenmiş özetle uyuşmazsa 502 `knowledge_file_integrity_mismatch` ve hiç bayt gönderilmez.
- [ ] AC-19 (zorunlu) — QMS durumu (K-FU06-3, KARAR (a)): sabit sürüm `Superseded` iken sunulur; `Draft` sürüm, `Archived` sürüm, arşivli ya da silinmiş belge → 404 `knowledge_file_unavailable`. Üretim kodu sürüme `Draft` / `Archived` atamadığı için bu iki kol test verisi tohumlanarak kurulur (F-12); her durum ayrı test.
- [ ] AC-20 (zorunlu) — Denetim: `CreateKnowledgeContentCommand`, `UpdateKnowledgeContentCommand`, `ArchiveKnowledgeContentCommand`, `CreateContentVariantCommand`, `MarkTranslationAssessedCommand` `ICentralAuditDeclaration` taşır; `CreateContentVariantCommand` ve `MarkTranslationAssessedCommand`'ın API ucu olmadığı için bu ikisi MediatR hattı (`CentralAuditBehavior` dahil) üzerinden işleyici düzeyinde sınanır (F-7); her başarılı komut `central_audit_outbox`'a kategori `Crm`, kaynak modül `CRM` ile tek kayıt yazar; beşi `tests/architecture/audit-ledger/Diten.CrmService.md` `## Bilinen borç`'tan çıkar, `AuditTrailStandardTests`'teki CRM `Debt` sayısı beş azalır (§5) ve test yeşil; bilgi ve indirme uçları denetim kaydı yazmaz (DOC-7).
- [ ] AC-21 (zorunlu) — İçerik formu (`Edit` ve `Create`): "Doktora gösterilebilir" seçimi (Otomatik / Evet / Hayır) "İçerik işaretçileri" bölümünde çizilir, kaydedilen değer yeniden açınca aynı gelir; `Edit`'te sabitlenmiş sürüm satırı ve "güncel sürümü kullan" kutusu da çizilir; seçenekler sözleşmeden gelir (Web testinde sabit liste yok). Boşaltma (§4.3 B-1…B-3; K-FU06-25): `Evet` görünürken belge değişince, adres değişince, kaynak türü değişip dolu belge ya da dolu adres boşalınca, kutu işaretlenince ve kutunun işareti kalkınca seçim boşalır ve uyarı çizilir (altısı ayrı test; belge, adres ve kaynak türü `Create`'te bu açılışta seçilmiş `Evet` ile de); B-3 olayları `Evet`'i, hiçbir olay `Hayır`'ı ve `Otomatik`'i boşaltmaz; yeniden seçilmeyen `Evet` CRM'e gitmez; yazarın dokunmadığı alan boş gider. Kutu işaretliyken kaynak türü belgeden çıkınca kutunun işareti kalkar ve kayıt bağlama hatası almaz. Başarısız kayıt (W-1…W-3): `Edit`'te yazar `Hayır` (saklı `yes`), `Evet` (saklı `auto`) ya da `Otomatik` (saklı `no`) seçer, ilk kayıt CRM'den 503 alır, form aynı değerle yeniden çizilir ve ikinci kayıtta aynı değer CRM'e açıkça gider (üçü ayrı test; ayrıca Web doğrulama hatası, CRM 400 ve `Create` için birer test); boşaltılmış seçim uyarısıyla, dokunulmamış alan ilk açılıştaki değeriyle yeniden çizilir ve ikisi de yine boş gider. Kayıt 503 alır ve sözleşme de okunamazsa taşınan seçim (üç değer ayrı; etiketi çeviri anahtarından), `FileRef`, zorunlu ve isteğe bağlı seçim kutularının (`TopicId`, `AudienceProfileId`, `ConceptNodeId`, `ProductId`, `CampaignId`) değerleri seçenek olarak çizilir; ikinci kayıt Web doğrulamasını geçer ve aynı değerler CRM'e gider. Kutu işaretli ve `Evet` seçiliyken kayıt 503 alırsa form kutuyu işaretli çizer; ikinci kayıtta `RepinFileVersion: true` ile `yes` birlikte gider. Yeniden çizimde sabit sürüm satırı CRM'den yeniden okunan içerikten dolar; içerik okunamazsa ne satır ne "sabitlenmemiş" uyarısı çizilir.
- [ ] AC-22 (zorunlu) — Ayrıntı sayfası etkin değeri, kaynağını ve sabitlenmiş sürümü gösterir; önizleme sabitlenmiş sürümü açar (belgeye yeni sürüm yüklendikten sonra önizleme baytları değişmez). `versionId`'siz `document-preview` çağrısı bugünkü gibi güncel sürümü açar; liste küçük görseli ve yol formu önizlemesi güncel sürümde kalır, `wwwroot/assets/js/CRM/Knowledge/index.js` ve `wwwroot/assets/js/CRM/KnowledgePaths/form.js` diff'siz (K-FU06-16, KARAR (a)).
- [ ] AC-23 (zorunlu) — Gateway üzerinden (5000) temsilci token'ıyla: katalog 200, indirme 200, `Range` ile 206 + `Content-Range`, `If-None-Match` ile 304 (E4 betiği). Başlık düşerse madde karşılanmamıştır ve integration-agent görevi açılır. Aynı E4 adımında sabitleme yoklaması (§4.1 kural 2) büyük bir dosyayla Gateway üzerinden koşulur: CRM başlıktan sonra bağlantıyı kapatınca Gateway'in Platform'dan gövde çekmeyi bırakıp bırakmadığı (Platform tarafında okunan bayt ya da bağlantı süresi) ölçülür ve kanıta yazılır; gövdeyi sonuna kadar çekiyorsa sonuç sahibe ve integration-agent'a bildirilir (F-5).
- [ ] AC-24 (zorunlu) — Yeni kullanıcı metinleri 7 dilde (en, tr, fr, es, zh, ar, ru) `KnowledgeIndex.*.resx`'te; resx eşlik testi yeşil; `knowledge_file_*` kodları Web'de çevrilmiş metne eşlenir.
- [ ] AC-25 (zorunlu) — `Create.cshtml`, `Edit.cshtml`, `Details.cshtml` `Layout = "_LayoutTenantShell"` taşır; yeni görünüm dosyası yok; liste dosyaları (`Index.cshtml`, `_DataTable.cshtml`, `_Filter.cshtml`, `index.js`) diff'siz (K-FU06-7, KARAR (a)).
- [ ] AC-26 (zorunlu) — `crm.knowledge.manage` olmayan kullanıcıya form ve yeni alan çizilmez, yönlendirme yapılmaz (UAS-001).
- [ ] AC-27 (isteğe bağlı) — Canlı (CFG sonrası; CFG AC-41'den sonradır): `CrmUser` rolündeki test temsilcisi mobilde katalogu görür ve bir PDF'i CRM indirme ucundan açar (E4; FU06-K5). Video bu maddede yok: Platform'un varsayılan dosya türü listesinde video uzantısı yok (`ContentStorageOptions.cs:27-28`), video `url` ile bağlanır ve CRM indirme ucunu kullanmaz (F-10); Range davranışı AC-11 ve AC-23'te sınanır.
- [ ] AC-28 (zorunlu) — Okuma görünürlüğü, liste (FU06-K7): `crm.knowledge.read` olup `crm.knowledge.manage` ve hiçbir yol anahtarı (`crm.knowledge.path.*`) olmayan token'la `GET api/crm/knowledge/contents` yalnız `published`, arşivsiz ve `EffectiveFrom <= now <= EffectiveTo` satırları döndürür; kiracıda bulunan taslak, incelemede, onaylı, pasif, arşivlenmiş, süresi geçmiş ve henüz geçerli olmayan satırların her biri yanıtta yoktur ve `total`'a sayılmaz (her durum ayrı test); `contentStatus=draft` → boş liste, `includeArchived=true` → arşiv satırı yok; `filePinned` ve `updatedSince` yalnız tüketilebilir satırlar içinde süzer — `updatedSince`'ten sonra yayımdan çekilen ya da arşivlenen satır okuyucuya dönmez ve yanıtta kaldırılan kimlik listesi yoktur (K-FU06-10, KARAR (b)); `crm.claim.manage` ya da `crm.knowledge.concept.manage` taşıyıp `crm.knowledge.manage` taşımayan token da okuyucudur (K-FU06-9, KARAR (a)); `crm.knowledge.path.read` / `.manage` / `.publish` taşıyan token için AC-35 (K-FU06-18, K-FU06-19).
- [ ] AC-29 (zorunlu) — Okuma görünürlüğü, tekil okuma (FU06-K7): aynı okuyucu token'ıyla `GET api/crm/knowledge/contents/{contentId}` tüketilebilir içerik için 200, yukarıdaki yedi durumun her biri için 404 (başka kiracının kaydıyla aynı gövde); aynı kimlikler `crm.knowledge.manage` sahibi token'la 200 (farklı-çift test). Web: aynı okuyucu `/CRM/Knowledge` listesinde yalnız tüketilebilir içeriği görür, taslak içeriğin `/CRM/Knowledge/Details/{id}` sayfasında 404 alır (Web kodu değişmez; F-9).
- [ ] AC-30 (zorunlu) — Yazar sayfaları değişmez: `crm.knowledge.manage` sahibi kullanıcı `/CRM/Knowledge` listesinde taslak ve arşiv dahil bütün durumları bugünkü sayı ve sırayla görür, taslak içeriğin ayrıntı ve düzenle sayfası açılır ve kaydedilir; liste ucu yazar için eski sorgu anlık görüntüsüyle aynıdır.
- [ ] AC-31 (zorunlu) — Dosya sürümü eşleşmesi (K-FU06-5, KARAR (b)): bu FU'dan sonra gönderilen revizyonun adım anlık görüntüsü içeriğin o anki `PinnedFile?.VersionId`'sini `FileVersionId` ve `FileVersionRecorded = true` ile, o anki `FileRef`'ini de `FileRef` ile taşır (`Url` AC-42'de); revizyon `approved` + `released` iken `auto` içerik `true, mlr`; içerik sonra başka sürüme sabitlenince (`RepinFileVersion` ya da `FileRef` değişimi) `false, none`; sabitsiz GUID `FileRef`'li içerikle gönderilen revizyon onaylanıp yayımlansa da `false, none` (`null == null` yalnız `FileRef` GUID değilken eşleşir; F-14, S-55), `FileRef`'i boş ya da serbest metin içerik `true, mlr`; serbest metin `FileRef` (K-FU06-26 (a) — sahip kararı, 2026-12-26; S-57): gönderimden sonra başka metne çevrilince ya da boşaltılınca `false, none`, aynı metne geri alınınca yeniden `true, mlr`; sabitsiz GUID ile gönderilmiş içerikte `FileRef` boşaltılınca ya da serbest metne çevrilince `false, none` (her biri ayrı test); depo yöntemi adımın `FileRef`'ini döndürür (gerçek test Mongo'su); `FileVersionRecorded` alanı olmayan eski revizyon AC-37'dedir; gönderim komutunun denetim bildirimi değişmez.
- [ ] AC-32 (zorunlu) — Sabitlenmemiş liste (K-FU06-1, KARAR (a)): yazar token'ıyla `filePinned=false` yalnız `FileRef`'i GUID olup `PinnedFile`'ı olmayan satırları, `filePinned=true` yalnız `PinnedFile`'ı olanları döndürür; belgesiz ve serbest metinli satırlar ikisinde de yoktur; `contentStatus=published&includeArchived=false&filePinned=false` birleşimi arşivli ve yayımlanmamış sabitsiz satırı da döndürmez (AC-39'un ölçüm sorgusu); geçersiz değer 400.
- [ ] AC-33 (zorunlu) — Sayfalama sırası değişmez (K-FU06-13, KARAR (a)): `page`+`pageSize` ile sıra `CreatedAt` artan, eşitlikte `Id` artan; 1. sayfa alındıktan sonra 1. sayfadaki bir satır güncellenince (`UpdatedAt` değişir) 2. sayfa güncellemeden önceki 2. sayfayla aynı satırları verir ve bütün sayfaların birleşimi tam listeye eşittir (hiçbir satır atlanmaz, hiçbiri iki kez gelmez); aynı `CreatedAt`'li iki satırın sırası `Id` ile belirlenir; sayfasız istek bugünkü sırayla aynıdır (AC-16). Dengeli değişim (F-2): okuyucu token'ıyla 1. sayfa alındıktan sonra 1. sayfadaki bir satır yayımdan çekilip `CreatedAt`'i 1. sayfanın sınırından sonra olan eski bir taslak yayımlanınca (sona değil 2. sayfa aralığına girer) `total` değişmez ve sınırdaki satır atlanabilir — bu sunucu davranışıdır ve test onu belgeler (sunucu düzeltmesi beklenmez). Kapanış istemci kuralıdır (K-FU06-17, KARAR (a), §11.4): sayfalı tam eşitlemeden sonra her silme adayı `GET api/crm/knowledge/contents/{contentId}` ile teyit edilir (404 → sil, 200 → koru); sunucu dayanağı (görünmeyen içerik tekil okumada 404, görünen 200) AC-29 / S-32'de sınanır; kuralın kendisi bu FU'nun sunucu testinde değil, mobil sözleşme notunun (§11.4) kabulünde mobil ekipçe sınanır. Kabul edilmiş kalıntı (K-FU06-20, KARAR (a); inceleme b477c9af F-3): atlanan sınır satırı istemcide hiç yoksa (ör. cihaz çevrimdışıyken yayımlanmış) teyit onu görmez, sonraki `updatedSince` yanıtına da girmez; satır bir sonraki oturumun tam eşitlemesinde gelir — risk bir sonraki oturuma kadar sınırlıdır, sunucu değişmez ve ek sayfasız doğrulama istenmez; test bu durumu da belgeler (sunucu düzeltmesi beklenmez).
- [ ] AC-34 (zorunlu) — Türetilen `hcpFacing` değişikliği artımlı eşitlemede görünür (K-FU06-15, KARAR (a)): içeriğin kendisi değişmeden (`UpdatedAt` sabit) onu adımında taşıyan revizyon `updatedSince`'ten sonra yayımlanınca, yayını geri çekilince ya da revizyonun yolu yeni sürümle pasifleşince / arşivlenince satır `updatedSince` yanıtında yeni `hcpFacing` / `hcpFacingSource` ile döner — her olay ayrı test; **oturum içi geri çekme** ayrı testtir (F-1): revizyon `updatedSince`'ten önce yayımlanmış (ilk eşitleme `hcpFacing: true, source: mlr` görür), sonra geri çekilmiştir (`State = withdrawn`) → satır artımlı yanıtta `hcpFacing: false, source: none` ile döner; bu test depo yöntemini (`ListReleaseStateStepFilesAsync`) gerçek test Mongo'suna karşı koşar ve yöntemin `withdrawn` revizyonu `ReleaseState.State` ile döndürdüğünü ayrıca doğrular; hiçbir MLR olayı olmayan ve kendisi değişmeyen satır dönmez; okuyucu için kural yalnız tüketilebilir satırlar içinde uygulanır (AC-28).
- [ ] AC-35 (zorunlu) — Yol anahtarı sahibi görünürlüğü (K-FU06-18, KARAR (a), 7286779b F-4; K-FU06-19, KARAR (a), b477c9af F-1): `crm.knowledge.read` + `crm.knowledge.path.manage` (ayrı test: `crm.knowledge.path.publish`; ayrı test: **yalnız** `crm.knowledge.path.read` — MLR inceleyicisi, `.manage` / `.publish` yok) taşıyıp `crm.knowledge.manage` taşımayan token'la `GET api/crm/knowledge/contents` tüketilebilir satırları **ve** `published`, arşivsiz, `EffectiveFrom`'u ileride olan satırları döndürür; aynı kimliğin `GET api/crm/knowledge/contents/{contentId}` okuması 200; taslak, incelemede, onaylı, pasif, arşivlenmiş ve süresi geçmiş satırların her biri listede yok, `total`'a sayılmaz, tekil okumada 404 (her durum ayrı test); `contentStatus=draft` boş liste; ileride geçerli içeriğin DOC-2 bilgi ve indirme uçları aynı token'la 404 `knowledge_file_not_available` (dosya uçları yalnız tüketilebilir içerik sunar). Yalnız `crm.knowledge.path.read` taşıyan inceleyici token'ıyla Web inceleyici görünümünün okuduğu tekil içerik çağrısı (`KnowledgePathsController.Review.cs:393`, `:699`, `:749`'un kullandığı `GET api/crm/knowledge/contents/{contentId}`) ileride geçerli yayımlanmış içerik için 200 döner (K-FU06-19).
- [ ] AC-36 (zorunlu) — Temsilci etkilenmez (K-FU06-18, K-FU06-19, FU06-K7): hiçbir yol anahtarı (`crm.knowledge.path.read` / `.manage` / `.publish`) taşımayan token'lar (yalnız `crm.knowledge.read` taşıyan `CrmUser` temsilci token'ı — PR #508 rol listesi; `crm.claim.manage` ya da `crm.knowledge.concept.manage` taşıyan token) ileride geçerli yayımlanmış içeriği listede görmez, tekil okumada 404 alır — AC-35'teki aynı kayıtlarla, yalnız `crm.knowledge.path.read` eklenince 200'e dönen farklı-çift test; yalnız `IsConsumableAt(now)` satırları döner (AC-28).
- [ ] AC-37 (zorunlu) — Eski revizyonda dosya sürümü (K-FU06-22 (a+) — sahip kararı, 2026-12-25): `FileVersionRecorded` alanı olmayan `approved` + `released` revizyonla (yolu yayımda) `auto` ve `FileRefChangedAt`'i boş içerik, `PinnedFile.UploadedAt` revizyonun `ReviewRound.SubmittedAt`'inden önce ya da ona eşitse `true, mlr`; sonra ise — yükleme gönderim ile MLR kararı ya da yayın arasında olsa bile — `false, none`; `FileRef` GUID olup `PinnedFile` yoksa `false, none`, ilk kayıtla sabitlenince önceki iki kurala göre; `FileRef` boş ya da serbest metinse `true, mlr` (her durum ayrı test). Depo yöntemi `SubmittedAt`'i döndürür (gerçek test Mongo'su).
- [ ] AC-38 (zorunlu) — Sabit sürüm değişince çeviriler (K-FU06-23 (a) — sahip kararı, 2026-12-25): kaynak dildeki içerik `FileRef` değişmeden `RepinFileVersion = true` ile başka bir sürüme taşınınca aynı kümenin arşivsiz çevirileri `needs_assessment` olur ve arşivli çeviri değişmez; ilk sabitleme (`PinnedFile` yok → dolu), aynı sürüme yeniden sabitleme, yalnız başlık değişikliği ve bir çevirinin kendi sabitinin değişmesi hiçbir satırın durumunu değiştirmez (her biri ayrı test). Çeviri satırları test verisiyle kurulur (çeviri oluşturan API ucu yok, F-7).
- [ ] AC-39 (isteğe bağlı) — Canlı kabul ölçümü (K-FU06-21; DL-2 canlıya çıkıp yazar kayıtları bittikten sonra): `crm.knowledge.manage` sahibi token'la `GET api/crm/knowledge/contents?contentStatus=published&includeArchived=false&filePinned=false` kiracıda boş liste döner (E4).
- [ ] AC-40 (zorunlu) — Eski revizyonda `FileRef` değişimi (K-FU06-22 (a+) — sahip kararı, 2026-12-25): AC-37'de `true, mlr` olan içeriğin `FileRef`'i Update ile **gönderimden önce yüklenmiş** başka bir belgeye çevrilince `FileRefChangedAt` yazılır ve içerik `false, none` olur; ardından `RepinFileVersion`, yalnız başlık kaydı ya da eski belgeye geri dönüş onu yeniden `mlr` yapmaz; `FileRef` boşaltılıp sonraki kayıtta başka belgeyle doldurulunca da `false, none`; dosyasız içeriğe sonradan belge eklenince ya da serbest metin `FileRef` başka metne çevrilince `false, none` (K-FU06-26); değişiklikten sonra gönderilen yeni revizyon onaylanıp yayımlanınca AC-31'e göre `true, mlr` (her biri ayrı test). İlk sabitleme ve `FileRef` değişmeyen kayıt `FileRefChangedAt`'i yazmaz; alanı olmayan eski belge boş okunur (gerçek test Mongo'su).
- [ ] AC-41 (zorunlu) — Canlı yazar kontrolü (K-FU06-22 (a+); açık sınırın kapanışı): §18'deki liste ilk kayıttan **önce** çıkarılır, üç sayısı (toplam, kanıtla temiz, kontrol edilecek) kanıta yazılır ve "kontrol edilecek" satırların her biri için yazarın sonucu (doğru / yanlış) kayıtlıdır; sonucu yazılmamış satır kaydedilmez; yanlış satırların düzeltmesi yapılmıştır ve "Hayır" seçilenler CRM ekibinin izleme listesindedir (yeni MLR yayımlanınca `Otomatik`'e dönüş; dönüşün kendisi bu maddeyi bekletmez) (E4). Canlı adımdır: kod kabulünü bekletmez, ama bitmeden canlı CFG adımı (`CrmUser` ← `crm.knowledge.read`, §19) yapılmaz ve FU06 `done` olmaz.
- [ ] AC-42 (zorunlu) — `Url` değişimi (K-FU06-24 (a) — **sahip kararı, 2026-12-26**): yeni revizyonun adımı içeriğin o anki `Url`'ini taşır; `true, mlr` olan içeriğin `Url`'i Update ile değişince `false, none`; aynı değere geri alınınca yeni revizyonda yeniden `true, mlr`, eski revizyonda (`UrlChangedAt` dolu) `false, none` kalır; dosyalı içerikte yalnız `Url` değişse de düşer; başlık kaydı ve sabitleme düşürmez; `UrlChangedAt` yalnız `Url` değişince yazılır ve sonraki kayıtta, geri almada ya da `Url` boşalınca silinmez (S-54); değişiklikten sonra onaylanıp yayımlanan revizyonla `true, mlr` (her biri ayrı test; alanı olmayan eski belge boş okunur, gerçek test Mongo'su).
- [ ] AC-43 (zorunlu) — Elle `yes` ve değişen materyal (K-FU06-25 (a) — **sahip kararı, 2026-12-26**): saklı değeri `yes` olan ve MLR eşleşmesi bulunmayan içerikte `HcpFacingSetting` göndermeyen ya da boş gönderen Update `FileRef`'i başka belgeye çevirince, `FileRef`'i boşaltınca, yalnız `Url`'i değiştirince ya da `RepinFileVersion` ile sabiti başka sürüme taşıyınca saklı değer `auto`, etkin değer `false, none` olur; eski dosyaya ya da adrese geri dönüş `yes`'i geri getirmez; aynı istekte açıkça gönderilen değer yazılır (§4.3, Y-1): `yes` ile `true, manual` kalır; `no` ile saklı değer `no`, etkin değer `false, manual` olur ve sonraki MLR yayını onu `true` yapmaz (F-22); alan gönderilmezse ya da boşsa saklı `no` bu değişikliklerin hiçbirinde değişmez, açıkça gönderilen `auto` ise onu `auto` yapar; yalnız başlık kaydı, `ContentBodyRef` / `ContentAssetRef` değişimi, aynı sürüme yeniden sabitleme ve ilk sabitleme (test verisiyle kurulur) `yes`'i düşürmez (her biri ayrı test). Formun yeniden teyidi AC-21'dedir.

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
| S-5 | `[RequireTokenTenant]`'ı iki eylemden kaldırmak ya da denetleyiciye / genel filtreye taşımak | `KnowledgeContentFilesControllerTests.Tokenless_tenant_is_400` + K-11 yerleşim testi `AccountLookupApiTests` (beklenen liste: MOD-0149'un eylemleri + FU06'nın iki eylemi + birleşmiş öteki dalların eylemleri, ör. MOD-0155-FU08'in iki eylemi; sabit sayı yok; K-FU06-14, F-3) (AC-12) |
| S-6 | CRM içerik okumasında kiracı süzgecini kaldırmak | `KnowledgeContentFileCrossTenantTests.Foreign_content_is_404_owner_is_200` (AC-12) |
| S-7 | Range iletimini kaldırmak (CRM'de ya da Platform'da `enableRangeProcessing`) | `KnowledgeContentFileRangeTests.Range_returns_206_with_content_range` (AC-11) + `InternalControlledDocumentContentTests.Range_is_206` (AC-4) |
| S-8 | `ETag`'i özet yerine sürüm kimliğinden üretmek / `If-None-Match`'i yok saymak | `KnowledgeContentFileRangeTests.Etag_is_checksum_and_304_on_match` (AC-11) |
| S-9 | Katalog `file` nesnesini Platform'dan satır başına çözmek | `KnowledgeCatalogFileTests.List_makes_zero_platform_calls` (AC-15) |
| S-10 | Yeni parametresizken yazar (`crm.knowledge.manage`) için sırayı ya da `total`'ı değiştirmek | `KnowledgeCatalogFilterTests.Legacy_query_is_unchanged_for_manage_holder` (yalnız yazar token'ı; okuyucu satırları AC-28'de; F-7) (AC-16) |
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
| S-37 | Tam istisnaya `crm.knowledge.manage` dışında bir anahtar eklemek (ör. `crm.knowledge.path.manage` taslak görsün) ya da ileride geçerli katmanına `crm.claim.manage` / `crm.knowledge.concept.manage` eklemek | `KnowledgeContentVisibilityTests.Only_manage_key_is_exempt` (her dört anahtar ayrı; path anahtarlarında taslak yok, claim / concept anahtarlarında ileride geçerli yok; AC-28, AC-35, AC-36) |
| S-38 | Okuyucunun `updatedSince` yanıtına yayımdan çekilen / arşivlenen satırı ya da kaldırılan kimlik listesini koymak | `KnowledgeContentVisibilityTests.Reader_delta_omits_withdrawn_and_has_no_removed_ids` (AC-28) |
| S-39 | MLR eşleşmesinde yolun bugünkü durumunu yok saymak (pasif ya da arşivli yolun released revizyonu `mlr` sayılır) | `KnowledgeHcpFacingTests.Inactive_or_archived_path_is_not_mlr` (iki durum ayrı; K-FU06-12) (AC-17) |
| S-40 | Sayfalama sırasını değişebilen alana bağlamak (`UpdatedAt` / `max(CreatedAt, UpdatedAt)`) | `KnowledgeCatalogFilterTests.Paging_order_is_stable_under_update` (K-FU06-13) (AC-33) |
| S-41 | `updatedSince` ölçütünden `MlrChangedAt`'i çıkarmak (yalnız içeriğin kendi zamanları) **ya da** depo yöntemini yalnız `released` revizyonlara daraltmak (geri çekilen revizyon kümeden düşer, oturum içi geri çekme görünmez — F-1) | `KnowledgeCatalogFilterTests.Delta_includes_each_mlr_event` (yayın, geri çekme, yol pasifleşmesi, yol arşivi ayrı; K-FU06-15) + `Delta_includes_in_session_withdrawal` + depo testi `KnowledgePathRevisionRepositoryTests.Release_state_step_files_include_withdrawn_with_state` (gerçek test Mongo'su) (AC-34) |
| S-42 | `If-Range` uyuşmazlığında `Range`'i yine de Platform'a iletmek | `KnowledgeContentFileRangeTests.If_range_mismatch_is_full_200_and_range_not_forwarded` (F-13) (AC-11) |
| S-43 | Liste küçük görselini ya da yol formu önizlemesini sabit sürüme çevirmek (kapsam dışı dokunuş) | DL-3 `git diff --exit-code` `index.js` + `KnowledgePaths/form.js` (K-FU06-16) (AC-22) |
| S-44 | Yol anahtarı katmanını kaldırmak (`crm.knowledge.path.read` / `.manage` / `.publish` sahibi ileride geçerli yayımlanmış içeriği görmez) | `KnowledgeContentVisibilityTests.Path_author_sees_future_effective_published` (üç anahtar ayrı; liste + tekil okuma) (K-FU06-18, K-FU06-19) (AC-35) |
| S-45 | Yol anahtarı katmanını genişletmek (taslak / incelemede / onaylı / pasif / arşiv / süresi geçmiş satır görünür) ya da dosya uçlarına uygulamak | `KnowledgeContentVisibilityTests.Path_author_still_sees_no_draft_or_expired_each_state` (üç anahtar ayrı) + `KnowledgeContentFileTests.Future_effective_file_is_404_for_path_author` (K-FU06-18, K-FU06-19) (AC-35) |
| S-46 | İleride geçerli satırı yol anahtarı olmayan çağırana göstermek (katmanı `crm.knowledge.read`'e bağlamak) | `KnowledgeContentVisibilityTests.Rep_without_path_keys_sees_only_effective` (AC-35 ile aynı kayıtlar, farklı-çift; K-FU06-18) (AC-36) |
| S-47 | İndirme yoklamasında 200 dışındaki bir kodu (404, 5xx, 401) hak var saymak ya da gövdeyi okumak | `KnowledgeContentPinTests.Download_probe_maps_each_status_and_never_reads_body` (her kod ayrı; okunan bayt 0 kaydı; F-5) (AC-13) |
| S-48 | Orta katmanın anahtar listesinden `crm.knowledge.path.read`'i çıkarmak (katman yalnız `.manage` / `.publish`'e bağlı kalır; MLR inceleyicisi ileride geçerli içeriği göremez) | `KnowledgeContentVisibilityTests.Path_read_reviewer_sees_future_effective_published` (token'da yalnız `crm.knowledge.read` + `crm.knowledge.path.read`; liste + tekil okuma 200) (K-FU06-19) (AC-35) |
| S-49 | `crm.knowledge.path.read`'i tam istisnaya yükseltmek (inceleyici taslak / incelemede / onaylı içeriği görür) ya da orta katmanı yol anahtarı olmayan `crm.knowledge.read` sahibine açmak | `KnowledgeContentVisibilityTests.Path_read_reviewer_sees_no_draft_or_expired_each_state` + `Rep_without_path_keys_sees_only_effective` (yalnız `.path.read` farkıyla farklı-çift) (K-FU06-19) (AC-35, AC-36) |
| S-50 | Eski revizyonu yalnız `ContentId` ile eşleştirmek; yükleme anını gönderim yerine karar / yayın anıyla karşılaştırmak; ya da sabitsiz GUID `FileRef`'i eşleştirmek (üçü ayrı) | `KnowledgeHcpFacingTests.Legacy_revision_matches_only_file_uploaded_by_submission` (AC-37'nin her durumu) + depo testi `KnowledgePathRevisionRepositoryTests.Release_state_step_files_carry_submitted_at` (K-FU06-22) (AC-37) |
| S-51 | `PinnedFile.VersionId` değişimini gövde değişikliği ölçütünden çıkarmak; ya da ilk sabitlemeyi de değişiklik saymak (ikisi ayrı) | `KnowledgeContentPinTests.Repin_opens_translation_assessment` + `First_pin_does_not_open_translation_assessment` (K-FU06-23) (AC-38) |
| S-52 | Eşleşmede `FileRefChangedAt`'i yok saymak; Update'te onu yazmamak; ya da sonraki kayıtta / yeniden sabitlemede / `FileRef` boşalınca silmek (üçü ayrı) | `KnowledgeHcpFacingTests.Legacy_revision_drops_after_fileref_change_to_older_document` + `KnowledgeContentPinTests.Fileref_change_mark_is_written_and_never_cleared` (K-FU06-22) (AC-40) |
| S-53 | Materyal değişmeyen Update'te gönderilmeyen `HcpFacingSetting`'i `auto` yazmak (saklı `yes` ve `no` ayrı) | `KnowledgeHcpFacingTests.Update_without_setting_keeps_stored_value` (AC-17) |
| S-54 | Adıma `Url` yazmamak; eşleşmede `Url`'i yok saymak; eski revizyonda `UrlChangedAt`'i yok saymak; Update'te `UrlChangedAt`'i yazmamak; ya da sonraki kayıtta / değer geri alınınca / `Url` boşalınca silmek (beşi ayrı) | `KnowledgePathReviewSubmissionTests.Snapshot_records_url` + `KnowledgeHcpFacingTests.Url_change_after_mlr_drops_match` + `KnowledgeHcpFacingTests.Legacy_revision_drops_after_url_change` + `KnowledgeContentPinTests.Url_change_mark_is_written_and_never_cleared` (K-FU06-24) (AC-42) |
| S-55 | Sabitsiz GUID `FileRef`'li içeriği yeni revizyonda `null == null` ile eşleştirmek | `KnowledgeHcpFacingTests.Unpinned_document_does_not_match_new_revision` (AC-31) |
| S-56 | Update'te materyal değişirken gönderilmeyen alanda saklı `yes`'i korumak (`FileRef`, `Url`, sabit sürüm — üçü ayrı); aynı istekte açıkça gönderilen `yes`'i de düşürmek; saklı `yes` iken açıkça gönderilen `no`'yu `auto` yazmak; saklı `no`'yu da `auto` yapmak; ilk sabitlemeyi değişiklik saymak; ya da aynı sürüme yeniden sabitlemeyi değişiklik saymak (her kol ayrı) | `KnowledgeHcpFacingTests.Stored_yes_drops_when_material_changes` (üç değişiklik ayrı) + `Explicit_yes_survives_material_change` + `Explicit_no_is_written_when_material_changes` + `Stored_no_survives_material_change` + `First_pin_keeps_stored_yes` + `Same_version_repin_keeps_stored_yes` (K-FU06-25) (AC-43) |
| S-57 | Adıma `FileRef` yazmamak; depo yönteminde `FileRef`'i döndürmemek; ya da yeni revizyon eşleşmesinde `FileRef`'i yok saymak (üçü ayrı) | `KnowledgePathReviewSubmissionTests.Snapshot_records_file_ref` + depo testi `KnowledgePathRevisionRepositoryTests.Release_state_step_files_carry_file_ref` + `KnowledgeHcpFacingTests.Free_text_fileref_change_after_mlr_drops_match` (K-FU06-26) (AC-31) |
| S-58 | Formda belge ya da adres değişince `Evet`'i boşaltmamak; kaynak türü değişip belge ya da adres boşalınca boşaltmamak (yalnız `change` olayını dinlemek); kutu işaretlenince boşaltmamak; kutunun işareti kalkınca boşaltmamak; boşaltmayı yalnız `Edit`'te ya da yalnız saklı `Evet`'te işletmek; `Hayır` / `Otomatik`'i de boşaltmak; kaynak türü değişince kutunun işaretini kaldırmak yerine değerini silmek; ya da yazarın dokunmadığı alanı saklı değerle CRM'e göndermek (sekizi ayrı) | Web `knowledge-form-hcp-facing.test.js` "yes must be confirmed again after the material changes" + "yes is cleared when the source type empties the document or the url" + "yes is cleared when the repin box is checked" + "yes is cleared when the repin box is unchecked" + "yes chosen on create is cleared when the material changes" + "no and auto are never cleared" + "leaving the document source unchecks the repin box"; Web `KnowledgeFormHcpFacingTests.Untouched_setting_is_not_sent_to_crm` (K-FU06-25) (AC-21) |
| S-59 | Başarısız kayıttan sonra seçimi ya da "seçti" bilgisini taşımamak; boşaltılmış seçimin uyarısını taşımamak; sözleşme okunamayınca taşınan seçimi seçenek olarak eklememek; sözleşme okunamayınca `FileRef`'i ya da zorunlu seçim kutularının değerini eklememek; isteğe bağlı seçim kutularının değerini eklememek; kutunun işaretini taşımamak; sabit sürüm satırını yeniden okumadan boş ya da "sabitlenmemiş" çizmek (yedisi ayrı) | Web `KnowledgeFormHcpFacingTests.Failed_save_keeps_author_choice` (Otomatik, Evet, Hayır ayrı) + `Failed_save_keeps_pending_reconfirm` + `Failed_save_without_contract_keeps_author_choice` + `Failed_save_without_contract_keeps_document_and_required_selections` + `Failed_save_without_contract_keeps_optional_selections` (beş kutu ayrı) + `Failed_save_keeps_repin_box` + `Failed_save_rereads_pinned_version` (K-FU06-25) (AC-21) |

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
| AC-7 | `KnowledgeContentFileTests.Pdf_download_headers_and_hash` | `Content-Length` ≠ `byteSize` ya da özet uyuşmazlığı → kırmızı (S-25); `crm.knowledge.read`'siz token 403 (S-24) |
| AC-8 | yayımlanmış ve geçerli içerik 200 | 7 durumun her biri 404 (S-4) |
| AC-9 | — | sorgu dizesindeki `documentId` / `versionId` sunulan baytı değiştirmez; rastgele `contentId` 404; Platform kullanıcı ucu 403 (S-18) |
| AC-10 | sabit sürüm sunulur | yeni sürüm yüklendikten sonra özet ve ETag değişmez (S-3) |
| AC-11 | 206 + `Content-Range`; `If-Range` eşleşince 206 | 416; `If-Range` uyuşmazlığında tam gövde ve `Range` iletilmez; 304'te gövde yok (S-7, S-8, S-42) |
| AC-12 | sahibe 200 | başka kiracı 404, kiracısız token 400 (S-5, S-6) |
| AC-13 | GUID `FileRef` sabitlenir; `RepinFileVersion` taşır; indirme hakkı olan yazar sabitler | yetkisiz yazar 400; görür-ama-indiremez yazar 400 `knowledge_file_download_not_permitted`; yoklama 404 → 400, 5xx / zaman aşımı / eşlenmemiş kod → 503, gövde hiç okunmaz; Platform kapalı 503; değişmeyen `FileRef`'te çağrı yok; sabitlenmemiş eski içerikte başlık kaydı 400 / 503 ve alan yazılmaz (S-12, S-13, S-14, S-47) |
| AC-14 | kaydedildikten sonra indirilebilir | sabitsiz eski kayıt 404 (S-26) |
| AC-15 | `file` alanları sabit bilgiden | belgesiz / serbest metin / sabitsiz → `null`; Platform çağrısı 0 (S-9) |
| AC-16 | her süzgeç ayrı | eski sorgu yazar token'ıyla değişmez; geçersiz değerler 400 (S-10) |
| AC-17 | dört satırlık kural tablosu | elle `no` MLR'yi ezer; geri çekilmiş yayın sayılmaz; pasif ve arşivli yolun revizyonu sayılmaz; materyal değişmeyen Update'te gönderilmeyen alan saklı değeri değiştirmez (S-11, S-39, S-53) |
| AC-18 | — | özet uyuşmazlığı 502, bayt yok (S-15) |
| AC-19 | `Superseded` sunulur | `Draft` sürüm / `Archived` sürüm (ikisi tohum veriyle) / arşivli belge / silinmiş belge 404 (S-16) |
| AC-20 | her komut tek outbox kaydı | başarısız komut kayıt yazmaz; borç listesinden çıkan satır geri eklenirse test kırmızı (S-17) |
| AC-21 | değer gidip gelir; yeniden seçilen `Evet` gönderilir; başarısız kayıttan sonra, sözleşme okunamasa da, seçim yine açıkça gider | sabit liste kırmızı (S-27); materyal ya da kutu değişince teyitsiz `Evet` gönderilmez, dokunulmayan alan boş gider (S-58); yeniden çizimde seçim, uyarı, `FileRef` ve sabit sürüm satırı kaybolmaz (S-59) |
| AC-22 | sabit sürüm önizlenir; `versionId`'siz çağrı güncel sürüm | yeni sürüm yüklendikten sonra önizleme değişmez; `index.js` / `KnowledgePaths/form.js` diff'i kırmızı (S-28, S-43) |
| AC-23 | Gateway üzerinden 200 / 206 / 304 (E4 betiği) | başlık düşerse kırmızı, integration-agent görevi |
| AC-24 | 7 dil eşlik | bir dilden silinen anahtar kırmızı (S-20) |
| AC-25 | üç görünüm `_LayoutTenantShell` | liste dosyası diff'i kırmızı (S-29) |
| AC-26 | yetkili kullanıcıya alan çizilir | yetkisiz kullanıcıya çizilmez, yönlendirme yok (S-30) |
| AC-27 | canlı E4 (CFG sonrası; yalnız PDF) | `CrmUser`'dan anahtar kaldırılınca katalog 403 (canlı, isteğe bağlı) |
| AC-28 | okuyucuya yalnız tüketilebilir satırlar | yedi durumun her biri listede yok ve `total` dışında; `contentStatus=draft` boş; `includeArchived=true` arşiv getirmez; dört düzenleme anahtarının hiçbiri tam istisna değil (path anahtarları AC-35); `updatedSince` yanıtında çekilen satır ve kaldırılan kimlik yok (S-31, S-33, S-37, S-38) |
| AC-29 | okuyucuya tüketilebilir içerik 200 | yedi durumun her biri 404; aynı kimlik yazara 200 (S-32) |
| AC-30 | yazar listesi eski anlık görüntüyle aynı; taslak düzenlenir | süzgeç yazara uygulanırsa kırmızı (S-34) |
| AC-31 | yeni revizyon adımı `FileVersionId` ve `FileRef` taşır; eşleşen sürümde ve aynı `FileRef`'te `mlr` | yeniden sabitleme sonrası `none` (S-35); sabitsiz GUID `FileRef` `none` (S-55); serbest metin `FileRef` değişince ya da boşalınca `none` (S-57); eski revizyon AC-37'de |
| AC-32 | `filePinned=false` / `true` doğru satırlar | belgesiz / serbest metin iki listede de yok; geçersiz değer 400 (S-36) |
| AC-33 | sayfa sırası `CreatedAt` + `Id`; birleşim = tam liste | sayfalar arası güncelleme satırı kaydırmaz (S-40); dengeli değişimde sınır satırı atlanabilir — belgelenen sunucu davranışı, kapanış istemci teyidi (K-FU06-17; sunucu dayanağı S-32); istemcide hiç olmayan atlanmış satır bir sonraki oturuma kadar gelmez — kabul edilmiş kalıntı (K-FU06-20) |
| AC-34 | her MLR olayı satırı artımlı yanıta getirir; oturum içi geri çekme `hcpFacing: false` ile gelir | olay yokken değişmeyen satır dönmez; `MlrChangedAt` çıkarılınca ya da depo yöntemi `released`'e daraltılınca kırmızı (S-41) |
| AC-35 | yol anahtarı sahibine (yalnız `.path.read` taşıyan inceleyici dahil) ileride geçerli yayımlanmış içerik listede ve tekil okumada | taslak / incelemede / onaylı / pasif / arşiv / süresi geçmiş yok; dosya uçları 404 (S-37, S-44, S-45, S-48, S-49) |
| AC-36 | temsilciye yalnız tüketilebilir | ileride geçerli satır yol anahtarı olmayan token'a görünmez, tekilde 404 (S-37, S-46, S-49) |
| AC-37 | gönderimden önce / gönderim anında yüklenmiş sürüm ve dosyasız içerik `mlr` | gönderimden sonra yüklenmiş sürüm ve sabitsiz GUID `FileRef` `none` (S-50) |
| AC-38 | `RepinFileVersion` ile sürüm değişince çeviriler `needs_assessment` | ilk sabitleme, aynı sürüm, başlık, çevirinin kendi sabiti: değişmez; arşivli çeviri değişmez (S-51) |
| AC-39 | canlı E4 (yazar kayıtlarından sonra, isteğe bağlı) | liste boş değilse kalan satırlar §18 K-FU06-21 yoluyla kapatılır |
| AC-40 | değişiklikten sonraki yeni MLR ile yeniden `mlr` | önceden yüklenmiş başka belgeye çevirme, serbest metni değiştirme, boşaltıp doldurma, geri alma: `none`; ilk sabitleme izi yazmaz (S-52) |
| AC-41 | canlı E4 (liste ilk kayıttan önce; canlı CFG'den önce biter; zorunlu) | sonucu yazılmamış satır kalırsa adım bitmemiştir; sonucu yazılmadan kaydedilmiş satır kanıta adıyla yazılır |
| AC-42 | aynı `Url` ve değişiklikten sonraki yeni MLR ile `mlr` | `Url` değişince iki revizyon türünde de `none`; `UrlChangedAt` geri almada silinmez (S-54) |
| AC-43 | aynı istekte açıkça gönderilen `yes` ile `true, manual`, `no` ile `false, manual` | alan gönderilmezse ya da boşsa: `FileRef`, `Url` ya da sabit sürüm değişince saklı `yes` `auto` olur, saklı `no` değişmez; başlık kaydı, ilk sabitleme ve aynı sürüme yeniden sabitleme `yes`'i düşürmez (S-56) |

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
- [x] K-FU06-17 ve K-FU06-18 sahip seçimi kayda geçti (aynı kayıt, "Beşinci tur — inceleme 7286779b sonrası", Beste 2026-12-07; ikisi de (a)); §1, §2, §3.2, §4.4, §4.5, §11.4, §12, §13, §14 seçime göre güncellendi; AC-28, AC-33 güncellendi, AC-35 / AC-36 eklendi; S-37 genişledi, S-44…S-46 eklendi.
- [x] İnceleme 7286779b mekanik bulguları pakette kapatıldı: F-1 — depo yöntemi `ListReleaseStateStepFilesAsync` (`released` + `withdrawn`, `ReleaseState.State` ile), §3.2 + §4.3 + §4.4 + AC-34 + S-41; F-2 — K-FU06-17 ile §4.4 + §11.4 + AC-33; F-3 (FU06 tarafı) — AC-12 + S-5 sabit sayısız liste, §5 test adı / özeti dokunuşa dahil; F-4 — K-FU06-18 ile §4.5; F-5 — §4.1 kural 2 / 4 kapalı durum eşlemesi, §12 + §13 + §15 + AC-13 + AC-23 E4 adımı + S-47, "bir istek" bedeli iddiası kaldırıldı; F-6 — §5 Repo Scope 16 dolu satır (onay kartının 30 satır sınırı içinde DL-3 dahil); F-7 — giriş, §4.4, AC-16 ve S-10 yazar token'ıyla sınırlı. İnceleme kaydının durum sütunu inceleyenindir; değiştirilmedi.
- [x] K-FU06-19 ve K-FU06-20 sahip seçimi kayda geçti (aynı kayıt, "Altıncı tur — inceleme b477c9af sonrası", Beste 2026-12-07; ikisi de (a)); K-FU06-19 (F-1): §1, §2, §3.2, §4.5, §11.4, §12, §13, §14 güncellendi, temsilciye yol anahtarı verilmez kuralı §4.5 + §14'e yazıldı, AC-28, AC-35, AC-36 güncellendi, S-44 / S-45 üç anahtara genişledi, S-48 / S-49 eklendi; K-FU06-20 (F-3): §11.4 + AC-33 kabul edilmiş kalıntı risk, sunucu değişmez.
- [x] İnceleme b477c9af mekanik bulguları pakette kapatıldı: F-2 — §4.5 notu ölçülen duruma göre yeniden yazıldı (yol anahtarları 4231dd9d9 ile tohumlu, manifestte kayıtlı, CRM yol uçları istiyor; orta katman bugün etkin), `KnowledgePathContract.cs:150` bayatlığı §20'de ayrı takip; F-4 — karar kaydının `decision_ids` başlığı K-FU06-17…K-FU06-20'yi anıyor. Ayrıca §5 `Assert.Equal` atfı `:199-206` olarak düzeltildi. İnceleme kaydının durum sütunu inceleyenindir; değiştirilmedi.
- [x] MOD-0155-FU08 ayna notu (7286779b F-3) FU08 dalında yapıldı (`docs/crm/mod0155-fu08-pack-01` 5f7ea6383; ölçüldü 597fcc54d — FU08 AC-30 ve S-40): K-11 beklenen listesi sabit sayı taşımaz — MOD-0149'un eylemleri + FU06'nın iki eylemi + FU08'in iki eylemi (her biri main'e birleşince); **ikinci birleşen dal** listeyi, yorumu, özeti ve test adını günceller, öbürünün satırını silmez (§5, AC-12, S-5).
- [x] Rol belgesine not (K-FU06-19) — tamamlandı (PR #508, 8993d858e; main'de): `ROL-VE-TEST-KULLANICISI.md` §2 satır 55 üç yol anahtarını (`crm.knowledge.path.read`, `.manage`, `.publish`) temsilciye verilmeyecekler arasında sayar.
- [x] K-FU06-21 (Beste, 2026-12-09; mobil soru 14, 8 Aralık belgesi) — sabitlenmemiş eski içeriklerin bir kez kaydedilmesi: FU06 canlıya çıkınca kiracının içerik yazarı her içeriği bir kez kaydeder (kural 2; toplu sabitleme komutu yine YOK). Listeyi CRM ekibi `GET api/crm/knowledge/contents?filePinned=false` ile çıkarır, yazara iletir ve izler. Canlı kabul ölçümü (AC-39; inceleme a19ce1a3 F-1): `GET api/crm/knowledge/contents?contentStatus=published&includeArchived=false&filePinned=false`, `crm.knowledge.manage` sahibi token'la, kiracıda boş — yani GUID `FileRef`'li yayımlanmış içerikte sabitsiz satır kalmadı (belgesiz ve serbest metinli içerik `file: null` kalır, bu ölçüme girmez). Süzgeçsiz liste ölçüt olamaz: `includeArchived` varsayılanı `true`'dur (`KnowledgeContentsController.cs:42`) ve arşivli içerik kaydedilemez (409, `KnowledgeContentCommandHandlers.cs:357-361`). Kaydedilemeyen yayımlanmış satır için yol: konu / başlık / hedef kitle arşivliyse (409, `:84-87`, `:102-105`, `:116-119`) sınıflandırma düzeltilir; yazarın belge hakkı yoksa (400) hakkı olan yazar kaydeder; içerik artık gerekmiyorsa arşivlenir. Kayıt, içeriği taşıyan yeni MLR gönderiminden **önce** yapılır: sabitsiz gönderilen adım `FileVersionId = null` taşır ve sonraki sabitleme eşleşmeyi düşürür (§4.3). Bu bir süreç adımıdır, kod değil; kayıt `docs/records/decisions/2026-12/crm-mobile-answers-2026-12-09-owner-decisions.md`.
- [x] **K-FU06-22 (a+) ve K-FU06-23 (a) (kapalı — Beste, 2026-12-25):** eski revizyon + dosya sürümü, `FileRef` değişimi, canlı yazar kontrolü; sabit değişince çeviriler (§19.2) — AC-37, AC-38, AC-40, AC-41, S-50…S-52. Kayıt: `docs/records/decisions/2026-12/mod0162-fu06-owner-decisions-01.md`, "Yedinci tur".
- [x] **K-FU06-24 (a), K-FU06-25 (a) ve K-FU06-26 (a) (kapalı — Beste, 2026-12-26):** `Url` değişimi, materyal değişince elle `yes`, serbest metin `FileRef` değişimi (§19.3, §19.4) — AC-21, AC-31, AC-40, AC-42, AC-43, S-54, S-56…S-59. Kayıt: aynı kayıt, "Sekizinci tur" ve "Dokuzuncu tur".
- [x] **K-FU06-27 (a) (kapalı — Beste, 2026-12-26):** form açıkken belgeye yeni sürüm yüklenirse açıkça gönderilen `yes`'in yazarın görmediği sürüme yazılması adıyla bilinen sınırdır (§4.3, §19.5, §20); kod, AC ve sabotaj eklenmez. Başka bir yazarın sabiti taşıması bu kararın parçası değildir (F-28). Kayıt: aynı kayıt, "Onuncu tur".
- [x] **Karar (K-FU06-22'nin parçası; sahip kararı, 2026-12-25):** MLR'li eski içeriğin belgesini yazar bir kez kontrol eder.
- [ ] **Canlı adım (AC-41; §4.3 açık sınırı): kontrol yapıldı.** `ready-for-dev`'i bekletmez. Kural satır bazındadır (inceleme 2e763334 F-16): sonucu kayda geçmemiş içerik kaydedilmez — kayıt `UpdatedAt`'i değiştirir ve aşağıdaki ayrım o satır için kaybolur; sonucu yazılan içerik düzeltilir ya da K-FU06-21 kaydıyla kaydedilir. Listede olmayan ve "kanıtla temiz" içerik, liste ve sayıları kanıta yazıldıktan sonra kaydedilebilir.
  - **Zaman:** DL-2 ve DL-3 **aynı dağıtımda** canlıya çıkar (F-10): yanlış belge için gereken "Doktora gösterilebilir = Hayır" seçimi ve hata kodlarının çevirisi DL-3 formundadır. Liste ve yazarın bakması dağıtımdan önce yapılabilir (sorgu bugünkü uçları kullanır); **düzeltme dağıtımdan sonra** yapılır, çünkü önceki değişiklik iz bırakmaz. Betik dağıtımdan hemen sonra yeniden koşar; `updatedAt`'i yazarın kontrolünden sonra olan satır yeniden kontrol edilir.
  - **Sorgu:** tek uçla çıkmaz; bugün de var olan dört okuma ucunu birleştiren salt okunur bir betikle çıkar (yeni uç gerekmez; betik yazılmadı). Token `crm.knowledge.manage` + `crm.knowledge.read` + `crm.knowledge.path.read` taşır: (1) `GET api/crm/knowledge/paths?includeArchived=false` — **durum süzgeci yok**: MLR'deki ya da onaylı ama yayımlanmamış yol sonradan yayımlanabilir (`KnowledgePathReleaseHandlers.cs:335`, `:347-348`; F-7); (2) her yol için `GET api/crm/knowledge/paths/{pathId}/revisions`, durumu `in-review` ya da `approved` olanlar; (3) her biri için `GET api/crm/knowledge/paths/{pathId}/revisions/{revisionId}` — adımda `fileVersionRecorded` true değilse ve `release` boş ya da `released` ise `snapshot.steps[].contentId` ile `round.submittedAt` alınır (yayını geri çekilmiş revizyon yeniden yayımlanamaz, `:335`); (4) `GET api/crm/knowledge/contents?includeArchived=false` ile kesişim, **içerik durumu süzülmez** (pasif içerik Update ile yeniden yayımlanabilir, `KnowledgeContentCommandHandlers.cs:444`), `fileRef` GUID ya da `url` dolu olanlar.
  - **Sayı:** üç değer yazılır. Toplam = kesişimdeki içerik. **Kanıtla temiz** = `updatedAt` boş ya da içeriği taşıyan **en eski** `submittedAt`'ten sonra değil (`FileRef`'i ya da `Url`'i değiştiren her kayıt `UpdatedAt`'i de yazar, `KnowledgeContentCommandHandlers.cs:457-458`, `:466`) — kontrol gerekmez. **Kontrol edilecek** = kalanı. Bugünkü canlı sayı ölçülmedi.
  - **Yazar:** "kontrol edilecek" her içerikte bağlı belgenin ya da adresin MLR'ye giden olduğunu doğrular; doğruysa K-FU06-21 kaydını yapar. Yanlışsa aynı kayıtta "Doktora gösterilebilir = Hayır" seçer ya da belgeyi / adresi düzeltir (ikisinde de `mlr` düşer) ve yeni MLR başlatır. "Hayır" seçilen içerikte yeni MLR yayımlanınca yazar seçimi **Otomatik** yapar: `no` MLR'yi geçersiz kılar, dosya değişince de düşmez ve her Update'te korunur (K-FU06-4, K-FU06-25, F-11), yani bu adım atlanırsa onaylı içerik gösterilemez kalır. "Hayır" seçilen satırları ve Otomatik'e dönüşü CRM ekibi izler (F-17). Sistem eski belgeyi saklamadığı için bu kontrol yazarın beyanıdır.
  - **Pencere (F-9, F-16):** sabitsiz GUID `FileRef`'li içerik ilk kayda kadar `none`'dur, ama kural 2 yüzünden **her** başarılı kayıt — yalnız başlık değişse bile — onu sabitler ve `mlr` yapabilir. Bu yüzden dağıtımdan sonra "kontrol edilecek" listesindeki bir içerik, sonucu kayda geçmeden kaydedilmez; CRM ekibi listeyi yazarlara iletirken bunu bildirir (süreç kuralı, kod engeli yok). `Url` ile bağlı ya da dosyasız eski içerik dağıtım anından itibaren `mlr` görünür; yanlış bulunanlar bu yüzden dağıtımdan sonra **ilk** düzeltilir.
  - **Canlı CFG sonra (F-16):** `CrmUser`'a `crm.knowledge.read` veren canlı CFG adımı (§19) AC-41 bittikten sonra yapılır; temsilci yanlış içeriği düzeltmeden önce `mlr` olarak görmesin.
- [x] Platform dilimi (DL-1) için XMC-001 onayı Beste'den (FU06-K6) kayıtlı.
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
- [x] `status: ready-for-dev` — sahip kararı, 2026-12-28 (Beste: «geçir»). Kod izni ayrıdır; onay satırından sonra sahip verir, künyede `runtime_code_allowed: false` kalır.

### 18.1 İnceleme a19ce1a3 — bulgu → nerede kapandı

İnceleme kaydının durum sütunu inceleyenindir; değiştirilmedi.

| Bulgu | Nerede |
|---|---|
| F-1 | §18 K-FU06-21 maddesi (ölçüm sorgusu, parantez, kaydedilemeyen satırın yolu), AC-32, AC-39 |
| F-2 | K-FU06-22 (a+) — **sahip kararı, 2026-12-25**: §3.2, §4.1 kural 7, §4.3, §5, §13, §18 canlı adımı, §19.2, AC-31, AC-37, AC-40, AC-41, S-50, S-52 |
| F-3 | başlık bandı, §19, §19.1 K-FU06-21 satırı, Handoff, AC-39 |
| F-4 | §4.5, §18 rol belgesi maddesi, Handoff |
| F-5 | §4.5 notu, §7 (iki satır), §15; ölçüm tabanı bantta |
| F-6 | K-FU06-23 (a) — **sahip kararı, 2026-12-25**: §4.1 kural 6, §13, §19.2, §20, AC-38, S-51 |

### 18.2 İnceleme 7e0fff89 — bulgu → nerede kapandı

| Bulgu | Nerede |
|---|---|
| F-7 | §18 canlı adımın sorgusu ve "kanıtla temiz" ölçütü; AC-41 |
| F-8 | K-FU06-24 (a) — **sahip kararı, 2026-12-26**: §3.2, §4.1 kural 7, §4.3, §5, §13, §19.3, AC-42, S-54; canlı kontrol `Url`'i de kapsar |
| F-9 | §18 canlı adım, "Pencere" maddesi |
| F-10 | §18 canlı adım, "Zaman" maddesi; DL-2 ve DL-3 aynı dağıtımda (Teslim dilimleri, Handoff) |
| F-11 | §12, §13, AC-17, S-53 |
| F-12 | §5, AC-20 |
| F-13 | §18 (karar ve adım ayrı kutular), AC-41 zorunlu |
| F-14 | §4.3, AC-31, S-55 |

### 18.3 İnceleme 2e763334 — bulgu → nerede kapandı

| Bulgu | Nerede |
|---|---|
| F-15 | K-FU06-25 (a) — **sahip kararı, 2026-12-26**: §4.3 (kural ve F-11 ile ilişkisi), §11.1, §11.3, §12, §13, §19.4, AC-17, AC-21, AC-43, S-53, S-56, S-58 |
| F-16 | §18 canlı adım (satır bazlı kural, "Pencere", "Canlı CFG sonra"), §7, §19 CFG, AC-27, AC-41, Handoff |
| F-17 | §18 "Yazar" maddesi, §4.3, AC-41, Handoff |
| F-18 | S-54 (beş kol), AC-42; §17.2'nin AC-17 ve AC-31 satırları; aynı taramada eksik çıkan AC-7 (S-24), AC-35 ve AC-36 (S-37) satırları |
| F-19 | §0, §2, §3.2, §4.3, §5, §6, §19.1 K-FU06-5 satırı, §21, Teslim dilimleri DL-2 |
| F-20 | K-FU06-26 (a) — **sahip kararı, 2026-12-26**: §3.2, §4.3, §5, §13, §19.4, AC-31, AC-40, S-57 |

### 18.4 İnceleme e1d9b91d — bulgu → nerede kapandı

| Bulgu | Nerede |
|---|---|
| F-21 | §4.3 form tablosu (W-1…W-3), §3.4, §11.1 "Başarısız kayıt", §13, AC-21, S-59 |
| F-22 | §4.3 yazma tablosu (Y-1…Y-5), §3.2, §11.1, §12, §13, §19.4, AC-17, AC-43, S-56 |
| F-23 | §4.3 boşaltma tablosu (B-1), §11.1, §13, AC-21, S-58 |
| F-24 | Yeni sürüm yüklenmesi: K-FU06-27 (a) — **sahip kararı, 2026-12-26**; sabitin taşınması: CT'nin yazdığı sınır (F-28). §4.3, §18, §19.5, §20 |
| Gözlem (aynı sürüme yeniden sabitleme) | S-56'da ayrı kol; kural AC-43'te zaten vardı |

### 18.5 İnceleme 23ce6318 — bulgu → nerede kapandı

| Bulgu | Nerede |
|---|---|
| F-25 | §4.3 form ve boşaltma tabloları (`Edit` / `Create` ayrımı yok), §11.1, §13, AC-21, S-58 |
| F-26 | §4.3 B-2, §11.1, §13, AC-21, S-58 |
| F-27 | §11.1 "Sözleşme okunamazsa" ve sabit sürüm satırının kaynağı, §13, AC-21, S-59 |
| F-28 | §4.3, §18 K-FU06-27 maddesi, §18.4, §19.5, §20 — ikinci yol sahip kararı olarak yazılmaz |

### 18.6 İnceleme 869ca598 — bulgu → nerede kapandı

Kayıt: `docs/records/reviews/MOD-0162-FU06/2026-12-27-869ca598.md` (KOŞULLU, üç düşük bulgu).

| Bulgu | Nerede |
|---|---|
| F-29 | §11.1 kutu maddesi, AC-21, S-59 |
| F-30 | §11.1 sözleşme maddesi, AC-21, S-59 |
| F-31 | §13 ("CRM sözleşmesi de okunamaz" satırı) — §11.1 ile aynı sonuç |

## 19. Implementation Notes / Decisions

- **Kararlar:** FU06-K1…FU06-K6 — `docs/records/decisions/2026-12/mod0162-fu06-owner-decisions-01.md` (Beste, 2026-12-07).
  İkinci tur K-FU06-1…K-FU06-8 ve FU06-K7, Üçüncü tur K-FU06-9…K-FU06-10, Dördüncü tur K-FU06-11…K-FU06-16 (inceleme
  57ac11ff sonrası), Beşinci tur K-FU06-17…K-FU06-18 (inceleme 7286779b sonrası), Altıncı tur K-FU06-19…K-FU06-20
  (inceleme b477c9af sonrası) aynı kayıtta. Bu paket o kararları
  uygular; yeni karar vermez. Kilitli kararlar §19.1; K-FU06-22 ve K-FU06-23 (Yedinci tur, Beste, 2026-12-25) §19.2,
  K-FU06-24 (Sekizinci tur, Beste, 2026-12-26) §19.3, K-FU06-25 ve K-FU06-26 (Dokuzuncu tur, Beste, 2026-12-26) §19.4,
  K-FU06-27 (Onuncu tur, Beste, 2026-12-26) §19.5. K-FU06-21
  (Beste, 2026-12-09) yalnız canlıya alma sürecini belirler (eski içeriklerin bir kez kaydedilmesi, §18); kodu değiştirmez.
- **Kapalı eşlemelerde paket yazarının mekanik tamamlamaları (karar değil, incelemede görülsün):** sabitleme yoklamasında
  eşlenmemiş kod (ör. 401) kapalı-başarısız 503 sayılır (§4.1 kural 2; F-5 "her kod açıkça eşlensin"); K-FU06-17 teyidinde
  404 / 200 dışındaki yanıt silme yapmaz, sonraki eşitlemede yeniden denenir (§11.4) ve eski `total` değişince baştan alma
  kuralı tek başına yetmeyen ek önlem olarak kalır. K-FU06-19'un "`crm.knowledge.path.read` temsilci rolüne asla
  verilmez" kuralı aynı gerekçeyle `crm.knowledge.path.manage` ve `.publish`'e de yazıldı (üçü de orta katmanı açar; §4.5,
  §14, rol belgesi notu §18). Sahip farklı isterse yalnız bu cümleler değişir.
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
  `--role-map` ile eşlenir. Betik temsilci rolüne yalnız `crm.knowledge.read` verir; `crm.knowledge.path.*` anahtarlarını
  vermez (K-FU06-19, §4.5). Canlı betik AC-41 bittikten sonra koşar (§18, F-16); yerel betik beklemez.
- **Plan hizalaması:** `docs/roadmap/plans/**` altında MOD-0162 için plan satırı yok (2026-12-07 araması; yalnız kimlik göçü
  ve MOD-0183 kayıtlarında anılıyor) → dilim tablosunda `plan kimliği yok` / `plan satırı yok`. Master geliştirme planında
  MOD-0162 "planned / reserved, BP W-4" satırı var (`execution/portfolio/master-development-plan.md:132`); yetenek kimliği
  vermiyor.
- **form_field_count:** ölçülen 23 `asp-for` + `HcpFacingSetting` + `RepinFileVersion` = 25 (K-FU06-8, KARAR (a)).

### 19.1 Kilitli kararlar (KARAR)

Kaynak: `docs/records/decisions/2026-12/mod0162-fu06-owner-decisions-01.md`, "İkinci tur" ve "Üçüncü tur" (Beste,
2026-12-07, ikisinde de "hepsi önerin gibi"), "Dördüncü tur" (Beste, 2026-12-07, inceleme 57ac11ff F-1…F-6 için "hepsi
(a)"), "Beşinci tur" (Beste, 2026-12-07, inceleme 7286779b F-2 ve F-4 için ikisinde de (a)), "Altıncı tur" (Beste, 2026-12-07,
inceleme b477c9af F-1 ve F-3 için ikisinde de (a)) ve FU06-K7 kapsam eki. Bu
satırlar açık soru değildir; değişikliği yeni karar kaydı ister.

| Kimlik | Konu | Seçilen | Pakette yeri |
|---|---|---|---|
| K-FU06-1 | Sabitlenmemiş eski yayımlanmış içerik | **(a)** kapalı-başarısız: `file: null`, indirme 404 `knowledge_file_version_not_pinned`; yazar kaydedince sabitlenir; salt-okunur sabitlenmemiş listesi (`filePinned=false`); toplu operatör komutu yok | §4.2, §4.4, §12, §13, AC-14, AC-32 |
| K-FU06-2 | Range yeri | **(a)** yeni iç uç `enableRangeProcessing`; CRM `Range`'i iletir, 206'yı aktarır; Platform kullanıcı uçları değişmez | §3.1, §8, AC-4, AC-11 |
| K-FU06-3 | Sabit sürümün QMS durumu | **(a)** `Superseded` sunulur; `Archived` sürüm, arşivli ya da silinmiş belge 404 `knowledge_file_unavailable` | §12, §13, AC-19 |
| K-FU06-4 | DOC-3 kesin kuralı | **(a)** üç değer `auto` / `yes` / `no`; elle `no` MLR'yi geçersiz kılar; içerik türü sezgisi yok. Materyal değişince elle `yes`'in düşmesi K-FU06-25 ile (§19.4) | §3.3, §4.3, AC-17 |
| K-FU06-5 | MLR'den sonra dosya değişirse | **(b)** yeni revizyonların adım anlık görüntüsü `FileVersionId` + `FileVersionRecorded` taşır; eşleşmezse `mlr` sayılmaz. Aynı görüntüye `Url` K-FU06-24 (§19.3), `FileRef` K-FU06-26 (§19.4) ile eklendi. Eski revizyon K-FU06-22 ile (§19.2) | §0, §3.2, §4.3, §21, AC-31 |
| K-FU06-6 | Platform'da ek daraltma | **(a)** yok — kiracı + sürüm-belge bağı + silinmemiş | §14 |
| K-FU06-7 | Web liste sütunu / süzgeci | **(a)** eklenmez; liste dosyaları diff'siz, BL-440 protokolü işlemez | §11, AC-25 |
| K-FU06-8 | Sabiti yeni sürüme taşıma | **(a)** formda "Kaydederken belgenin güncel sürümünü kullan" kutusu (`RepinFileVersion`); `form_field_count: 25` | §3.4, §11.1, AC-13, AC-21 |
| FU06-K7 | Okuyucu görünürlüğü (kapsam eki) | `crm.knowledge.manage` olmayan çağırana katalog ve tekil okuma yalnız yayımlanmış + geçerlilik penceresindeki içerik (ötekiler listede yok, tekilde 404); DL-2. Yol yazarı için dar ek K-FU06-18 | §4.5, §12, §13, §14, AC-28…AC-30 |
| K-FU06-9 | Görünürlük istisnası | **(a)** yalnız `crm.knowledge.manage`; `crm.knowledge.path.manage`, `crm.knowledge.path.publish`, `crm.claim.manage`, `crm.knowledge.concept.manage` istisna değil (Üçüncü tur). K-FU06-18 bunu **dar olarak genişletir**: path anahtarları tam istisna olmaz, yalnız ileride geçerli yayımlanmış içeriği de görür; K-FU06-19 aynı dar eki `crm.knowledge.path.read`'e de uygular | §4.5, AC-28, AC-35, AC-36, S-37 |
| K-FU06-10 | Okuyucu kaldırmayı nasıl öğrenir | **(b)** her oturumun ilk eşitlemesi `updatedSince`'siz tam liste; istemci listede olmayan yerel kopyayı siler; sunucu değişmez, kaldırılan kimlik listesi / mezar taşı yok (Üçüncü tur) | §4.4, §11.4, AC-28, S-38 |
| K-FU06-11 | Sabitleme yazarın hangi hakkını ispatlar (F-1) | **(a)** görme + **indirme** (Platform Katman 2 `DocumentAccessMatrixAction.Download`): mevcut kullanıcı indirme ucu yazarın token'ıyla açılır, yalnız durum kodu okunur, gövde okunmaz; 403 → 400 `knowledge_file_download_not_permitted`. Platform değişikliği gerekmez → DL-1 büyümez (Dördüncü tur) | §3.2, §4.1, §11.3, §12, §13, §14, AC-13, S-12 |
| K-FU06-12 | MLR eşleşmesinde yolun durumu (F-2) | **(a)** yalnız bugün yayımda (`published`, arşivsiz) olan yolun released revizyonu eşleşir; pasif ve arşivli yolun eski revizyonu `mlr` sayılmaz (Dördüncü tur) | §3.2, §4.3, AC-17, S-39 |
| K-FU06-13 | Sayfalı tam eşitlemede sıra (F-3) | **(a)** sayfalama sırası değişmez alanlarla: `CreatedAt` artan, sonra `Id`; sayfasız sıra bugünkü gibi (Dördüncü tur) | §4.4, §11.4, §12, AC-33, S-40 |
| K-FU06-14 | `RequireTokenTenant` yerleşim kuralı (K-11) FU06 uçlarına (F-4) | **(a)** genişler: iki eylem; `AccountLookupApiTests.cs` (MOD-0149) DL-2 kapsamında, öznitelik yorumu güncellenir, öznitelik kodu değişmez; XMC-001 notu. MOD-0155-FU08'de aynı gün K-FU08-5 (a) ile tutarlı (Dördüncü tur) | §5, §6, §8, §18, AC-12, S-5 |
| K-FU06-15 | Türetilen `hcpFacing` değişikliği artımlı eşitlemede (F-5) | **(a)** `updatedSince` ölçütüne `MlrChangedAt` katılır: ilgili revizyonun `ReleaseState.At`'i (yayın ve geri çekme) ve K-FU06-12 gereği ilgili yolun durum değişim anı (`UpdatedAt`, `ArchivedAt`) (Dördüncü tur). Uygulama notu (inceleme 7286779b F-1, mekanik): revizyon kümesi `released` **ve** `withdrawn` revizyonları içerir (§3.2 `ListReleaseStateStepFilesAsync`) | §3.2, §4.4, §11.4, AC-34, S-41 |
| K-FU06-16 | `versionId`'siz önizleme (F-6) | **(a)** liste küçük görseli ve yol formu önizlemesi güncel sürümü göstermeye devam eder; kabul edildi, yazılı; `index.js` ve `KnowledgePaths/form.js` değişmez; temsilciye her zaman sabit sürüm (Dördüncü tur) | §6, §11.2, §19, AC-22, S-43 |
| K-FU06-17 | Sayfalı tam eşitlemede dengeli değişim (inceleme 7286779b F-2) | **(a)** sayfalı tam eşitlemeden sonra istemci her silme adayını tek `GET api/crm/knowledge/contents/{contentId}` ile teyit eder: 404 → yerel kopya silinir, 200 → korunur; sunucu değişmez (istemci kuralı; sunucu dayanağı AC-29 / S-32) (Beşinci tur) | §4.4, §11.4, AC-33 |
| K-FU06-18 | Yol yazarı ileride geçerli içeriği görür mü (inceleme 7286779b F-4) | **(a)** `crm.knowledge.manage`'siz `crm.knowledge.path.manage` ya da `crm.knowledge.path.publish` sahibi katalog listesi ve tekil okumada `published`, arşivsiz, `EffectiveFrom`'u ileride olan içeriği de görür (lansman öncesi MLR); taslak / incelemede / onaylı / pasif / arşivli / süresi geçmiş yine görünmez; DOC-2 dosya uçları değişmez; K-FU06-9'u dar olarak genişletir (Beşinci tur). K-FU06-19 (Altıncı tur) katmanı `crm.knowledge.path.read` sahibine de uygular | §1, §2, §3.2, §4.5, §12, §13, §14, AC-35, AC-36, S-37, S-44…S-46 |
| K-FU06-19 | Orta katman MLR inceleyicisini kapsar mı (inceleme b477c9af F-1) | **(a)** evet: `crm.knowledge.manage`'siz `crm.knowledge.path.read` sahibi de (`.manage` / `.publish`'e ek olarak) katalog listesi ve tekil okumada `published`, arşivsiz, `EffectiveFrom`'u ileride olan içeriği görür — inceleyici tasarım gereği yalnız `.path.read` taşır (`KnowledgePathsController.cs:195-197`; Web `KnowledgePathsController.Review.cs:363-365`, `:393`, `:699`, `:749`); taslak / incelemede / onaylı / pasif / arşivli / süresi geçmiş yine görünmez; DOC-2 dosya uçları değişmez. Kural: `crm.knowledge.path.read` saha temsilcisi rolüne **asla** verilmez (aynı gerekçeyle `.manage` / `.publish` de — paket yazarının tamamlaması, Beste teyit etti 2026-12-07); temsilci rolü (PR #508) yalnız `crm.knowledge.read` taşır ve etkilenmez (Altıncı tur) | §1, §2, §3.2, §4.5, §11.4, §12, §13, §14, §19, AC-28, AC-35, AC-36, S-44, S-45, S-48, S-49 |
| K-FU06-20 | Sayfalı tam eşitlemede istemcide hiç olmayan atlanmış sınır satırı (inceleme b477c9af F-3) | **(a)** kabul edilmiş risk, bir sonraki oturuma kadar sınırlı: satır bir sonraki oturumun tam eşitlemesinde gelir; sunucu değişmez, ek sayfasız doğrulama istenmez (Altıncı tur) | §11.4, AC-33 |
| K-FU06-21 | Sabitlenmemiş eski içerikleri kim, ne zaman kaydeder (Beste, 2026-12-09; ayrı kayıt: `docs/records/decisions/2026-12/crm-mobile-answers-2026-12-09-owner-decisions.md`) | İçeriğin yazarı, FU06 canlıya çıkınca bir kez kaydeder; toplu komut yok; listeyi CRM ekibi çıkarır, yazara iletir ve izler. Kabul ölçümünün sorgusu inceleme a19ce1a3 F-1 ile daraltıldı | §18, AC-39, Handoff |

### 19.2 Yedinci tur kararları (KARAR — Beste, 2026-12-25)

Sahibin sözleri — K-FU06-22: «Dosya değişirse eski onay düşer; yeni MLR ya da elle teyit gerekir. Yanlış dosyayı düzeltmek de
buna dahil.» K-FU06-23: «Asıl dosya değişince çeviriler yeniden kontrol edilir.» Seçilmeyen seçenekler gerekçe olarak kalır.

| Kimlik | Konu | Seçenekler ve etkisi | Karar | Pakette yeri |
|---|---|---|---|---|
| K-FU06-22 | Bu FU'dan önceki MLR revizyonu dosyayı (belge ve sürüm) saklamıyor; toplu yeniden kayıt (K-FU06-21) güncel sürümü sabitler. Amaç: MLR onayından sonra dosya değişirse yeni dosya onaylı görünmesin (inceleme a19ce1a3 F-2) | **(a)** eski revizyon yalnız `PinnedFile.UploadedAt` gönderim anından sonra değilse eşleşir. Etki: gönderimden sonra yeni sürümü yüklenmiş içerik `mlr` değerini kaybeder (yeni MLR ya da elle `yes`); gönderim ile karar arasında yüklenen sürüm de düşer; sabitlenmemiş içerik ilk kayda kadar `none`. Amacı tam karşılamaz: `FileRef` gönderimden **önce** yüklenmiş başka bir belgeye çevrilirse yeni belge `mlr` görünür. **(a+)** (a) + `FileRef`'i DL-2'den sonra değişen içerik eski revizyonla eşleşmez (`FileRefChangedAt`, bir eklemeli alan) + canlıya çıkışta tek seferlik yazar kontrolü. Etki: yanlış belge düzeltmesi ya da eski belgeye geri dönüş de yeni MLR (ya da elle `yes`) ister. **Açık sınır:** DL-2'den önceki `FileRef` değişimi izsizdir; onu yalnız §18'deki yazar kontrolü kapatır ve bu bir beyandır. **(b)** risk adıyla kabul edilir, `ContentId` yeter; yazar kayıtta sürümü MLR anındakiyle elle karşılaştırır — temsilci MLR'nin görmediği dosyayı `mlr` ile görebilir. **(c)** eski revizyon hiç eşleşmez — açık sınır da kalkar; dosyası değişmemiş içerik de yeni MLR ya da elle `yes` ister | **(a+)** | §3.2, §4.1 kural 7, §4.3, §5, §13, §18, AC-37, AC-40, AC-41, S-50, S-52 |
| K-FU06-23 | Sabitlenen sürüm `FileRef` değişmeden değişince çeviriler güncel görünmeye devam eder (inceleme a19ce1a3 F-6) | **(a)** sürüm değişimi gövde değişikliği sayılır, çeviriler `needs_assessment` olur; ilk sabitleme hariç. Etki: bugünkü `FileRef` değişimiyle aynı davranış; durumu `current`'a döndüren API ucu bugün yok (§20). **(b)** kapsam dışı, yalnız §20'ye yazılır — çeviri eski dosyaya göre kalır, uyarı yok | **(a)** | §4.1 kural 6, §13, AC-38, S-51 |

### 19.3 Sekizinci tur kararı (KARAR — Beste, 2026-12-26; inceleme 7e0fff89 sonrası)

| Kimlik | Konu | Seçenekler ve etkisi | Karar |
|---|---|---|---|
| K-FU06-24 | MLR'den sonra `Url` değişince (ör. başka video) içerik "MLR onaylı" kalıyor (F-8) | **(a)** `Url` değişimi de eşleşmeyi düşürür: yeni revizyon adımı `Url`'i saklar, eski revizyon için `UrlChangedAt` izi. Etki: adresi düzeltmek de yeni MLR ya da elle `yes` ister. **(b)** sınır adıyla kabul edilir: MLR'nin görmediği video temsilciye onaylı görünebilir | **(a)** — Beste, 2026-12-26: «düşsün» |

### 19.4 Dokuzuncu tur kararları (KARAR — Beste, 2026-12-26; inceleme 2e763334 sonrası)

Sahip iki öneriyi de kabul etti: «soruların önerilerin gibi».

| Kimlik | Konu | Seçenekler ve etkisi | Karar | Pakette yeri |
|---|---|---|---|---|
| K-FU06-25 | Elle verilmiş `yes`, dosya ya da video adresi değişince kalıyor (F-15) | **(a)** Update dosyayı, sabit sürümü ya da `Url`'i değiştirirken aynı istekte `yes` açıkça gönderilmemişse saklı `yes` `auto` olur; form yazardan yeniden teyit ister. Etki: yazar her materyal değişiminde teyidi yeniler; `no` düşmez. Netleştirme (inceleme e1d9b91d F-22): kural yalnız alan gönderilmezse ya da boşsa işler, açıkça gönderilen `no` ve `auto` da yazılır (§4.3 yazma tablosu). **(b)** sınır adıyla kabul edilir: A dosyası için verilen elle teyit, sonradan bağlanan B dosyası ya da başka video için de geçerli görünür | **(a)** | §4.3, §11.1, §12, §13, AC-17, AC-21, AC-43, S-53, S-56, S-58, S-59 |
| K-FU06-26 | MLR'den sonra serbest metin `FileRef` değişince içerik "MLR onaylı" kalıyor (F-20) | **(a)** adım `FileRef`'i de saklar ve `SameText` ile karşılaştırılır. Etki: serbest metni düzeltmek de yeni MLR ya da elle `yes` ister; alanı taşımayan eski revizyonda davranış K-FU06-22'deki gibidir (`FileRefChangedAt`). **(b)** serbest metin `FileRef` adıyla sınıra eklenir: dosya CRM'den sunulmaz, ama `fileRef` katalog yanıtında yeni değerle kalır | **(a)** | §3.2, §4.3, §5, §13, AC-31, AC-40, S-57 |

### 19.5 Onuncu tur kararı (KARAR — Beste, 2026-12-26; inceleme e1d9b91d sonrası)

| Kimlik | Konu | Seçenekler ve etkisi | Karar | Pakette yeri |
|---|---|---|---|---|
| K-FU06-27 | Form açıkken belgeye yeni sürüm yüklenirse yazarın açıkça verdiği `yes`, görmediği sürüme yazılıyor (F-24) | **(a)** adıyla bilinen sınır olarak yazılır; kod eklenmez. **(b)** sistem engeller: form gördüğü sürümün kimliğini gönderir, uyuşmazsa `yes` yazılmaz. Kabaca maliyeti: komuta bir alan ve bir yeni ret kodu; yedi kod dosyası (CRM istek modeli, komut, işleyici; Web görünüm modeli, denetleyici, `_Form.cshtml`, `form.js`), yedi dil dosyası, yeni AC ve sabotaj (DL-2 ve DL-3) | **(a)** — Beste, 2026-12-26: «bilinen sınır olarak yazalım» | §4.3, §20 |

Karar yalnız bu soruyu kapsar; başka bir yazarın sabiti taşıması sahibe sorulmadı (§4.3, §20).

## 20. Follow-up Items

- Yayımlanmış içeriğin dosya değişikliğini MLR'siz engellemek (K-FU06-5'in seçilmeyen (c) seçeneği; FU02 davranışını
  değiştirir — ayrı karar). K-FU06-5 (b) ile değişiklik yalnız MLR eşleşmesini, K-FU06-25 ile de elle `yes`'i düşürür.
- **Adıyla sınırlar (sahip görsün; §4.3):**
  - Aynı adresin arkasındaki dosya dış serviste değiştirilirse sistem bunu göremez; `mlr` ve elle `yes` kalır.
  - `ContentBodyRef` ve `ContentAssetRef` değişince ne MLR eşleşmesi ne elle `yes` düşer; bu FU onları dosya olarak sunmaz.
  - MLR gönderimi ile DL-2'nin canlıya çıkışı arasında değişmiş `FileRef` / `Url` izsizdir. GUID `FileRef` ve `Url` için kapanış
    yazar kontrolüdür (AC-41); yalnız serbest metin `FileRef`'li eski içerik o listede yoktur.
  - Form açıkken belgeye yeni sürüm yüklenir ve kayıt sabitleme yaparsa açıkça gönderilen `yes` yazarın görmediği sürüme yazılır
    (K-FU06-27 (a) — sahip kararı, 2026-12-26, §19.5).
  - Form açıkken başka bir yazar sabiti taşırsa sonuç aynıdır. Bu yol inceleme bulgusundan gelir (e1d9b91d F-24, 23ce6318 F-28); CT'nin
    yazdığı bilinen sınırdır, sahibe ayrıca sorulmadı.
- MOD-0029 belge yaşam döngüsünün (askıya alma, emeklilik, yasal tutma) indirmede okunması (K-FU06-3 gerekçesindeki not).
- Katalog listesinin sunucu tarafı süzme / sayfalaması (bugün bellek içi; içerik sayısı büyürse).
- DOC-5 küçük resim (Faz G), DOC-7 açılma kaydı (ileride karar).
- Varlık yorumundaki `FileRef` biçimi (§4.2) DL-2'de düzeltilir; FU02 paketi `done` olduğu için onun metni değişmez.
- Bayat RBAC metni (inceleme b477c9af F-2): `KnowledgePathContract.cs:150` sözleşme metni ve `KnowledgePathsController.cs:19-20`
  sınıf özeti `crm.knowledge.path.*` anahtarlarının "tanımlı ama tohumlanmamış" olduğunu ve DEV-ONLY yedekle çalışıldığını
  söylüyor; anahtarlar 4231dd9d9'dan beri tohumlu ve uçlar yedeksiz istiyor (§4.5 notu). Düzeltme FU04 kodudur (§6 korunan
  yol) — bu paketin kapsamında değil, ayrı takip.

- Çeviri durumu (K-FU06-23; ölçüldü b0b6c0e02): `CreateContentVariantCommand` ve `MarkTranslationAssessedCommand`'ın API ucu
  yok, Web'de `needs_assessment`'ı gösteren yer yok. AC-38 ile açılan (ve bugün `FileRef` değişimiyle açılan) değerlendirme
  uç gelene kadar kullanıcı tarafından kapatılamaz; durum içeriğin yayımını ya da sunulmasını engellemez. Uç ve ekran
  ayrı takiptir (WP-SCMM-13 "follow").

## 21. Audited Events (Denetlenen Olaylar)

Servisin denetim altyapısı: var — `crm-merkezi-iletim`, yol b (`ICentralAuditDeclaration` → `CentralAuditBehavior` →
outbox → Platform `api/internal/audit/append`), defterde kabul edilmiş iz. AUD-001 geçiş kuralı: bu FU KnowledgeContent yazma
komutlarını değiştirdiği için modülün **mevcut** içerik yazma komutlarının hepsi tabloya girer.

| Komut | Olay adı | Nesne (tür) | Yol | Önceki/sonraki ya da değişen alanlar | İstisna sınıfı + gerekçe |
|---|---|---|---|---|---|
| `CreateKnowledgeContentCommand` | Create | KnowledgeContent | b | kimlik (`ContentId`); merkezi kayıt alan ayrıntısı tutmaz (AUD-001 §3) | — |
| `UpdateKnowledgeContentCommand` (`HcpFacingSetting`, sabitleme ve K-FU06-25'in `yes` düşüşü dahil) | Update | KnowledgeContent | b | kimlik; alan içi geçmiş yok — sabitlemenin izi `PinnedFile.PinnedAt / PinnedBy` | — |
| `ArchiveKnowledgeContentCommand` | LifecycleTransition | KnowledgeContent | b | kimlik; durum `→ archived` | — |
| `CreateContentVariantCommand` | Create | KnowledgeContent | b | kimlik (yeni varyant) | — |
| `MarkTranslationAssessedCommand` | Update | KnowledgeContent | b | kimlik; çeviri durumu `→ current` | — |
| `SubmitKnowledgePathReviewCommand` (FU04; K-FU06-5, K-FU06-24, K-FU06-26) | LifecycleTransition — bugünkü bildirimi değişmez (`CrmCentralAudit.Lifecycle("KnowledgePath")`) | KnowledgePath (kimlik `PathId`; `services/Diten.CrmService/src/Diten.CrmService.Application/Features/Knowledge/Path/Review/KnowledgePathReviewContracts.cs:12-15`; F-11) | b | değişmez (zaten `ICentralAuditDeclaration` taşır); anlık görüntü adımına `FileVersionId` + `FileVersionRecorded` (K-FU06-5), `Url` (K-FU06-24) ve `FileRef` (K-FU06-26) eklenir | — |
| Platform iç uçları (DL-1) | — | — | — | — | yazma komutu değil (salt okuma); tabloya komut olarak girmez |
| `GetKnowledgeContentFileQuery`, `OpenKnowledgeContentFileQuery` | — | — | — | — | sorgu; DOC-7 kararı: açılma kaydı yok |

Kayda yazılmayanlar: dosya adı, dosya içeriği, özet değeri, içerik metni. Sınıf: K2 değil (kimlik, yetki, GxP kaydı ya da özel
nitelikli veri değiştirmez; K-AUD-2 emsali, `tests/architecture/audit-ledger/Diten.CrmService.md:33`). K-FU06-1, KARAR (a):
toplu sabitleme operatör komutu yok; yeni yazma komutu eklenmez.

## Teslim dilimleri

| dilim | ad | kapsadığı bölümler | gerekli kanıt seviyesi | plan yetenek kimliği | plan MVP |
|---|---|---|---|---|---|
| DL-1 | Platform iç sürüm okuma ucu — bilgi + akış, anahtar kapısı, kiracı, izin listesi, kullanıcı uçları değişmez (AC-1…AC-5; S-1, S-2, S-7, S-19, S-21…S-23) — çekirdek; XMC, onay Beste (FU06-K6) | Platform iç okuma ucu, Sabitlenmiş dosya sürümü, Validation Rules, Failure Path to Verify, Authorization Convention, Gateway / API Routing Decision, Acceptance Criteria, Test Expectations | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-2 | CRM dosya uçları + sabitleme + katalog `file` + süzgeçler (`filePinned` dahil) + DOC-3 alanı ve kuralı (anlık görüntüde dosya sürümü, `Url` ve `FileRef` — K-FU06-5, K-FU06-24, K-FU06-26; materyal değişince elle `yes`'in düşmesi — K-FU06-25) + okuyucu görünürlüğü (FU06-K7) ve yol anahtarı katmanı (K-FU06-18, K-FU06-19 — inceleyicinin `.path.read`'i dahil) + denetim bildirimi + mobil sözleşme notu + eski revizyonda dosya sürümü, `FileRef` / `Url` değişim izi ve çeviri değerlendirmesi (K-FU06-22, K-FU06-23, K-FU06-24) (AC-6…AC-20, AC-23, AC-28…AC-38, AC-40, AC-42, AC-43; canlı AC-41 zorunlu, AC-27 ve AC-39 isteğe bağlı; S-3…S-18, S-24…S-26, S-31…S-42, S-44…S-57); DL-3 ile aynı dağıtımda canlıya çıkar + K-11 yerleşim listesinin genişlemesi (K-FU06-14, MOD-0149 test dosyası, XMC-001); Gateway rotası yok, Range geçişi ölçülür — düşerse integration-agent | CRM dosya uçları ve katalog, Doktora gösterilebilir alanı, Sabitlenmiş dosya sürümü, FileRef biçimi, Doktora gösterilebilir kuralı, Katalog satırı ve süzgeçler, Okuma görünürlüğü, Mobil sözleşme notu, Validation Rules, Failure Path to Verify, Authorization Convention, Gateway / API Routing Decision, Acceptance Criteria, Test Expectations, Audited Events (Denetlenen Olaylar) | CT-E2 + E4 (Gateway, AC-23) | plan kimliği yok | plan satırı yok |
| DL-3 | Web: içerik formu alanı, yeniden teyidi, başarısız kayıtta seçimin korunması (K-FU06-25) ve sabit sürüm satırı, ayrıntı sayfası ve sabit sürüm önizlemesi, 7 dil (AC-21, AC-22, AC-24…AC-26; S-20, S-27…S-30, S-43, S-58, S-59); yeni ekran yok; liste küçük görseli ve yol formu önizlemesi güncel sürümde kalır (K-FU06-16) | Web, Layout & Shell Contract, İçerik formu, Ayrıntı sayfası, Çeviri, Acceptance Criteria, Test Expectations | CT-E2 + E4 (görsel) | plan kimliği yok | plan satırı yok |

## Handoff

- **Sıradaki adım:** bu sürümün CT-APR-02 incelemesi (yazandan ayrı oturum; önceki sürüm ab1bc4cd UYGUN) → CT-APR-01 onay satırı → sahibin kod izni.
  K-FU06-1…K-FU06-21 ve FU06-K7 kilitli (§19.1; K-FU06-21 kaydı `crm-mobile-answers-2026-12-09-owner-decisions.md`).
  K-FU06-22 ve K-FU06-23 de kilitli (Beste, 2026-12-25; §19.2). K-FU06-24…K-FU06-27 de kilitli
  (Beste, 2026-12-26; §19.3, §19.4, §19.5). İnceleme 57ac11ff'in F-1…F-14'ü, 7286779b'nin F-1…F-7'si, b477c9af'ın F-1…F-4'ü,
  a19ce1a3'ün F-1…F-6'sı, 7e0fff89'un F-7…F-14'ü, 2e763334'ün F-15…F-20'si,
  e1d9b91d'nin F-21…F-24'ü, 23ce6318'in F-25…F-28'i ve 869ca598'in F-29…F-31'i pakete işlendi (§18, §18.1…§18.6); sonraki bağımsız inceleme bu sürümü ölçer.
- **MOD-0155-FU08 sahibine (aynı sahip):** ayna düzeltmesi FU08 dalında yapıldı (5f7ea6383); iki daldan **ikinci birleşen** K-11 listesini (MOD-0149 + FU06 + FU08 eylemleri), yorumu, özeti ve test adını günceller (§5, §18).
- **CRM ekibine (K-FU06-21, FU06 canlıya çıkınca):** ilk kayıttan önce §18'deki MLR'li eski içerik listesini çıkarır
  (AC-41; K-FU06-22), yazarlara "sonucu kayda geçmemiş içeriği kaydetmeyin; sonucu yazılanı düzeltin ya da kaydedin" der;
  "Hayır" seçilen içerikleri yeni MLR yayımlanıp seçim Otomatik'e dönene kadar izler (F-17); sabitlenmemiş içerik listesini
  çıkarır, içerik yazarına iletir, kayıtları izler ve AC-39 sorgusu boşalınca kanıtı yazar (§18).
- **Beste'ye (sahip + Platform onayı):** DL-1 için XMC-001 onayı; CFG adımı (`CrmUser` ← `crm.knowledge.read`; canlıda AC-41
  bittikten sonra, §18).
- **Mobil ekibe (DL-2 kabulünden sonra):** §11.4 sözleşme notu.
- **integration-agent'a (yalnız AC-23 kırmızıysa):** Gateway'de `Range` / koşullu istek başlıkları ve 206 / 304 geçişi.
- Bu paket kod, commit, push ya da dağıtım izni değildir.
