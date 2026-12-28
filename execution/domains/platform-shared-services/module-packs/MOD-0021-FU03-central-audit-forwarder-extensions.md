---
id: MOD-0021-FU03
name: Central Audit Forwarder Extensions
domain: platform-shared-services
service: Diten.Platform
shared_library: Diten.BuildingBlocks.CentralAudit
shell: none
golden_reference: none
entity_base: BaseEntity
status: ready-for-dev
status_note: "PVG DL-5 karşılaştırması (2026-12-08, CT teknik kararı, gövde değişti): F-8 kapandı (AC-39, işleme katılmadan başarı yok); tüketim sözleşmesi paragrafı (§16 G-c, K-5 / K-15 ayrımı); 6d6f10db F-1 ve F-3 kabul ölçütüne girdi (AC-40 dağıtım ve geri dönüş, AC-41 aynı EventId tek kayıt, AC-42 sızıntı); K-7 eki (izinli değerler ayrı FU, §22 K-7, §26). Düzeltme turu (2026-12-08, kontrol 3afe8b6a F-1…F-6; F-7 bilinçli): DeclareNoChange açık Mongo işlemine bağlı, kalan risk yazılı; AC-40 DL-4'e de bağlı; AC-39 sabotajları ayrı; kütüphane neden kodları katalogdan muaf. Son tur (2026-12-08, kontrol 0838be50 F-1…F-3): AC-40'ta 400 reddi yalnız DL-6; AC-40 (a) dilim başına ayrı olgular; işlemsiz DeclareNoChange reddinde satır yok, neden kodu not-enlisted. Mekanik (2026-12-08, kontrol c005e5a1 F-1, F-2): §8 Dağıtım sırası dilim başına ayrıldı; satırsız yolun dönüş kanalı CentralAuditNotEnlistedException. Bu sürüm için kısa bağımsız kontrol (CT-APR-02) gerekir. Önceki not: ready-for-dev (2026-12-08) — yalnız künye değişti (status draft → ready-for-dev, approval_status kaldırıldı; S-49: onay satırı künyesi ready-for-dev olan sürüme yazılır). Gövde (§1 ve sonrası) 6d6f10db ile aynı, tek fark Teslim dilimleri tablosunun biçimi (2026-12-08, onay aracı dilimleri okusun diye 'kapsadığı bölümler' sütununda yalnız paket başlıkları; eski sütun metni 'ad' sütununda 'kapsam ayrıntısı' olarak aynen duruyor; MOD-0023-FU05 r6c emsali); o sürümün bağımsız incelemesi KOŞULLU (docs/records/reviews/MOD-0021-FU03/2026-12-08-6d6f10db.md, 0 engel, 3 orta, 6 düşük). Kod izni yok — bu sürüm için kısa bağımsız kontrol (CT-APR-02) ve onay satırı (CT-APR-01, HIGH, yazan ≠ onaylayan, onaylayan bestepullukcu-alt) bekler. Hâlâ bağlayan kapılar: DL-6 K-14 saklama yılı (TBD); §26 kabul koşulları ve F-1…F-9 bulguları. Gövdedeki eski taslak cümleleri (§26 registry satırı, kapanış notu) bilerek değiştirilmedi. MOD-0023-FU05 r6d emsali."
risk: HIGH
owner: audit-owner
branch: feature/pss/mod-0021-fu03-central-audit-forwarder-extensions
started: 2026-12-07
target: TBD
form_field_count: 0
parent: MOD-0021
---

# MOD-0021-FU03 — Central Audit Forwarder Extensions

> **ready-for-dev (künye, 2026-12-08; gövde 6d6f10db ile aynı, yalnız dilim tablosu biçimi değişti).** Bu sürüm kod izni vermez: kısa bağımsız kontrol (CT-APR-02)
> ve onay satırı (CT-APR-01) alınmadan hiçbir dilim başlamaz. Sahip kararları (§22) kapandı (2026-12-07 / 2026-12-08; açık
> kalan tek konu K-14 saklama yılı, DL-6 kapısı; kiracı uzatma sorusu K-14 ekiyle kapandı: kiracı uzatabilir, kısaltamaz).
> Kimlik: DCP-002 ön kontrolü `verify_module_id.py . --check-id MOD-0021-FU03 --name "Central Audit Forwarder Extensions"
> --parent MOD-0021` → `OK` (2026-12-07). Registry satırı bu sürümle yazılmadı (§26).

## 1. Module Summary

Ortak merkezi denetim ileticisi (BL-501, AUD-001 K4; `services/Diten.Building.Blocks/src/Diten.BuildingBlocks.CentralAudit*`)
bugün yalnız **MediatR kullanan** bir serviste, yalnız **başarılı yazma komutunun** kaydını, yalnız **GUID kimlikli** nesne
için ve **değişen alan bilgisi olmadan** merkezi günlüğe (`audit_events`) taşır. Platform denetim modelinde **okuma** işlemi
ve **farmakovijilans** kategorisi yoktur.

Bu FU, bu altı eksiği **servis-bağımsız** ekler olarak tanımlar (§16 G-a … G-f). İlk tüketici MOD-0230 Pharmacovigilance
Case Intake & Triage'ın DL-5'idir (denetim yazımı; MOD-0230 AC-11, AC-18). PVG servis kodu bu paketin kapsamı dışındadır
(XMC-001); paket yalnız ortak kütüphaneyi, Platform denetim tarafını ve Platform denetim ekranının iki dil kaynağını kapsar.

Tasarım ilkesi: **tek davranış**. MediatR'sız yüzey ile MediatR davranışı aynı çekirdek koşucuyu çağırır; davranışı
servise kopyalamak AUD-001 §5 K4 gereği yasaktır (`audit-trail-standard.md:195`).

## 2. Ownership and Boundaries

### Kapsam

- G-a: Ortak kütüphanede MediatR'a bağlı olmayan **public** komut koşucusu (aç / işleme katıl / tamamla / vazgeç);
  MediatR davranışı bu koşucunun ince bir bağdaştırıcısına dönüşür.
- G-b: `Read` işlemi (Platform `AuditOperation` + kütüphane eşlemesi) ve okuma kaydının teslim / atomiklik modeli.
- G-c: Reddedilen / başarısız komutun kaydı (`Failed` / `Denied`), iş işleminden **bağımsız** kalıcı satırla.
- G-d: Değişen alanların **yalnız adları** (izin listesi, biçim ve boyut sınırı, değer sızıntısı kuralı).
- G-e: GUID olmayan nesne kimliğinin güvenli eşlenmesi.
- G-f: Additive `AuditCategory.Pharmacovigilance` değeri + Platform eklemede tanımsız enum reddi.
- Platform denetim ekranının (`Views/Platform/AuditLog`) en + tr kaynaklarına yeni kategori / işlem anahtarları (§20).
- `.antigravity/rules/audit-trail-standard.md` için **öneri metni** (§23) — yazılmaz.

### Kapsam dışı

- `services/Diten.PvgService/**` (PVG servis kodu, PVG komutlarının bildirimi, PVG defteri). XMC-001: PVG paket sahibinin işi.
- MOD-0230 DL-5'in kendisi (PVG'nin bu yüzeyi kullanması, AC-11 / AC-18 kanıtı) ve MOD-0230 DL-10 Mongo deposu.
- `PVG-MOD0230-AuditEvent-v1` sözleşmesinin imzası (audit-owner kararı; bu paket onun **altyapısını** tanımlar, imzalamaz).
- Mevcut komutların K2 borcu (`tests/architecture/audit-ledger/*.md` → `## K2 borcu`): hiçbir defter satırı değişmez.
- **Liste okumaları** (ör. MOD-0230 `GetIntakeDraftListQuery`): AUD-001 §7'nin üç sınıfına girmez. Okuma kaydı ve
  kapalı-başarısız kural yalnız **tekil** okumalar içindir: farmakovijilans vakasının tekil açılışında zorunlu (K-1, sahip
  kararı); İK-gizli / KVKK özel nitelikli tekil açılışta kullanım K-16 / K-16b kararıdır (2026-12-08). Bu FU yalnız mekanizmayı ölçer;
  farmakovijilans kullanımı MOD-0230 DL-5 kanıtıdır (§2 kapsam dışı), İK / KVKK kullanımı tüketici ekran paketlerinin işidir (§26).
- Mevcut tüketicilerin (CRM, SupplyChain, Procurement, Inventory) bildirimlerini yeni işaretlere taşımak.
- MDM ve Auth'un eski iletici kopyaları (FU-BL501-MIGRATE; `PlatformCentralAuditClient.cs:27-28`).
- Platform içi yol `a` (`AuditBehavior`), K1 (`ITransactionOwnedAuditCommand`) ve `audit_outbox` zaman alanları (FU02).
- Denetim ekranındaki kategori / işlem etiketlerinin yerelleştirilmiş gösterimi (bugün enum adı görünür; §20, K-13).
- MediatR sorguları için okuma işareti (`ICentralAuditReadDeclaration` benzeri pipeline işareti) — takip (§26).
- Gateway, `ocelot.json`, kimlik doğrulama, yeni HTTP ucu.

### Sahiplik

- audit-owner: denetim olay modeli, okuma kaydının yazma hatası davranışı, kategori numarası, sonuç (outcome) anlamı.
- Control Tower: AUD-001 metin değişikliği (§23), mimari testinde yeni iz biçimi (K-10).
- PVG paket sahibi: ilk tüketici; MOD-0230 DL-5'in bu dilimleri ne zaman kullanacağı.

## 3. Owned Objects

Hepsi **öneri adıdır**; ad ve imza Phase 1.5 incelemesinde dondurulur.

| Nesne | Tür | Dilim | Amaç |
|---|---|---|---|
| `Diten.BuildingBlocks.CentralAudit.Core` | yeni proje (MediatR'sız) | DL-1 | Kaydedici, depo, gönderici, istemci, seçenekler, eşleme; mevcut ad alanı korunur |
| `ICentralAuditCommandRunner` / `CentralAuditCommandRunner` | public arayüz + uygulama | DL-1 | Tek çekirdek: aç → gövde → sınıflandır → tamamla / vazgeç; `Ambient` akışını yönetir |
| `CentralAuditEnding` | public kayıt (Core) | DL-1 | Gövdenin sonucu: `Succeeded(entityId, changedFields?)` ya da `NotSucceeded`; başarısızlığın **sınıfını taşımaz** |
| `CentralAuditFailureClass` | public kayıt (**Abstractions**) | DL-2 | `Failed(reasonCode)`, `Denied(reasonCode)`, `NotRecorded` (doğrulama); işaretle aynı projede → Core'a döngü yok |
| `AddCentralAuditCore<TScope>` | DI uzantısı | DL-1 | Pipeline davranışı **kaydetmeden** çekirdeği kaydeder |
| `CentralAuditBehavior<,>` | mevcut, değişir | DL-1 | Yalnız `ICentralAuditCommandRunner.RunAsync` çağırır |
| `ICentralAuditRegulated` | public işaret (Abstractions) | DL-2 | K2 sınıfı bildirim: red kaydı zorunlu, bilinmeyen kategori gövdeden önce red |
| `CentralAuditOutboxRecord.Outcome`, `.FailureReason` | additive alan | DL-2 | Red sonucu ve sınırlı neden kodu |
| `CentralAuditOutboxStatus.PendingV2` | additive enum üyesi | DL-2 | Yeni anlamlı satırlar eski göndericiye görünmez (§8) |
| `CentralAuditOutboxStatus.AwaitingCommandV2` | additive enum üyesi | DL-2 | İşlem içi yazılan V2 satırı; onay → `PendingV2`, sahipsiz bırakma → `PendingV2` (`ConfirmedByCommand = false`), vazgeçme → `Abandoned` (§8) |
| `MongoCentralAuditOutboxStore` iç davranışı | mevcut uygulama, değişir | DL-2 | `ConfirmAsync` / `AbandonAsync` / `ReleaseOrphansAsync` / `GetDueAsync` / `GetBacklogAsync` V2 durumlarını da işler; **arayüz imzası değişmez** (§8 "Arayüz uyumu") |
| `CentralAuditChangedFields` + `ICentralAuditFieldCatalog` | public tür + işaret | DL-3 | Yalnız ad listesi; nesne türü başına koddaki izin listesi |
| `CentralAuditTransaction.EnlistAsync(session, entityId, changedFields, ct)` | yeni aşırı yükleme | DL-3 | Değişen adlar işlem içinde satıra yazılır |
| `CentralAuditOutboxRecord.ChangedFields` | additive alan | DL-3 | `List<string>?` |
| `CentralAuditOutboxRecord.EventName` | additive alan (V2) | DL-2 | `string?`; istemci `Metadata["eventName"]` olarak gönderir (`PlatformCentralAuditClient.cs:77-83` sözlüğüne bir anahtar) |
| `ICentralAuditEventName` | public isteğe bağlı işaret (Abstractions) | DL-2 | Yazma bildirimi için olay adı (`string CentralAuditEventName`); `ICentralAuditDeclaration` değişmez (`ICentralAuditDeclaration.cs:13-30`) |
| `ICentralAuditRegulated.ClassifyFailure(object? response, Exception? exception)` → `CentralAuditFailureClass` | işaretin zorunlu üyesi | DL-2 | Başarısız sonucu sınıflar; **koşucu** çağırır (MediatR ve MediatR'sız yol aynı kod); zarf servise özgüdür |
| `ICentralAuditEventCatalog` | public arayüz (Abstractions), servis DI'da kaydeder | DL-2 | Servisin olay adları kümesi (`IReadOnlySet<string>`); katalog dışı olay adı reddedilir. Ek kümeler (F-3, AC-42): `FailureReasons` (red neden kodları), `ReadRequestTypes` (tekil okuma istek türleri) |
| `CentralAuditNotEnlistedException` | public istisna (Core) | DL-2 | Düzenlenmiş komut işleme katılmadan başarılı döndüğünde atılır (F-8, AC-39); mesajda kiracı / kimlik / değer yok |
| `DeclareNoChange(IClientSessionHandle session)` — `ICentralAuditTransaction` arayüz üyesi + `CentralAuditTransaction` statik eşi (ortam üzerinden; `EnlistAsync` ile aynı iki biçim, `CentralAuditRecorder.cs:14-31`) | mevcut arayüze yeni üye (tek uygulayıcı `CentralAuditRecorder`, tüketiciler ve testler yalnız enjekte eder — repo taraması 2026-12-08) | DL-2 | Hiçbir şey yazmayan tekrar (idempotent) yolunun açık bildirimi; yalnız açık bir Mongo işleminde (`session.IsInTransaction`) kabul edilir, işlem yoksa ret; `EnlistAsync` ile aynı komutta birlikte olamaz (AC-39) |
| `ICentralAuditReadRecorder.RecordReadAsync<T>` | public arayüz | DL-4 | **Tekil** okuma mekanizması (sınıftan bağımsız): veriyi koşucu yükler, kaydı yazar, veriyi ancak sonra verir; kayıt yazılamazsa veri dönmez, seçenek yok. Kullanımı farmakovijilans vakasının tekil açılışında (K-1) ve İK-gizli / KVKK özel nitelikli tekil açılışta (K-16, K-16b) zorunlu; bu FU yalnız mekanizmayı ölçer, farmakovijilans kullanımı MOD-0230 DL-5 kanıtıdır (§2 kapsam dışı), İK / KVKK kullanımı §26 |
| `CentralAuditReadRequest` | public kayıt | DL-4 | `Metadata`, `RequestType` (zorunlu), `EventName` (isteğe bağlı), `EntityId`; **kiracı üyesi ve politika üyesi yok** |
| `CentralAuditUnavailableException` | public istisna | DL-4 | Tekil okumanın kaydı yazılamadığında (mekanizma; zorunlu olduğu sınıflar K-1, K-16 / K-16b); mesajda kiracı / kimlik / alan değeri yok |
| `AuditOperation.Read = 17` | Platform enum (additive) | DL-4 | Okuma işlemi |
| `CentralAuditEntityKey.ParsePrefixedGuid` | public statik yardımcı | DL-5 | `önek + 32 hex` → `Guid`; başka her biçim red |
| `AuditCategory.Pharmacovigilance = 20` | Platform enum (additive) | DL-6 | Farmakovijilans kategorisi |
| Platform ekleme doğrulaması: tanımsız enum reddi | `AuditService.ValidateRequest` | DL-6 | `Enum.IsDefined` (Category, Operation, Outcome, ActorType) |
| `AuditLog.Category.Pharmacovigilance`, `AuditLog.Operation.Read` | resx anahtarı (en, tr) | DL-4 / DL-6 | §20 |

Yeni HTTP ucu, izin, menü, rota, ekran, MediatR komutu ya da iş varlığı **yoktur**.

## 4. Entity Fields

### `central_audit_outbox` (servisin kendi koleksiyonu; `CentralAuditOutboxRecord.cs:13-70`) — additive

| Alan | BSON | Dilim | Kural |
|---|---|---|---|
| `Outcome` | string? | DL-2 | `null` ya da `Succeeded` = bugünkü anlam; `Failed` / `Denied` yalnız `PendingV2` satırında |
| `FailureReason` | string? | DL-2 | `^[A-Za-z0-9_.-]{1,64}$`; serbest metin, istisna mesajı, yığın izi yasak |
| `ChangedFields` | array<string>? | DL-3 | En çok 100 ad, her biri ≤ 64 karakter, `^[A-Za-z][A-Za-z0-9]*(\[\])?(\.[A-Za-z][A-Za-z0-9]*(\[\])?)*$`, tekil, ordinal sıralı (birleştirmede de, §8), katalogda var |
| `EventName` | string? | DL-2 | `^[a-z][a-z0-9-]*(\.[a-z][a-z0-9-]*)+$`, ≤ 120, **servisin `ICentralAuditEventCatalog` kümesinde**; doluysa satır V2 |
| `Status = PendingV2` / `AwaitingCommandV2` | string (enum adı) | DL-2 | §8 "Yuvarlanan dağıtım" |

Bugünkü sınıf haritası `SetIgnoreExtraElements(true)` taşır (`CentralAuditOutboxStore.cs:218`): eski sürüm yeni alanları
**sessizce yok sayar**. Bu yüzden yeni anlam taşıyan satır eski göndericinin süzgecine (`Status == Pending`,
`CentralAuditOutboxStore.cs:133-138`), onay / vazgeçme süzgecine (`Status == AwaitingCommand`, `:111-119`) ve sahipsiz
bırakma süzgecine (`:121-129`) hiç girmez (§8). Yeni dizin yoktur; `Status + NextAttemptAtUtc` sorgusu `PendingV2`'yi
de kapsayacak biçimde değişir (DL-2 DoR'da Mongo `explain` ile ölçülür).

### Platform `audit_events` / `AuditAppendRequest`

Şema değişmez. `AuditEvent.EntityId` `Guid?` kalır (`AuditEvent.cs:29`); değişen adlar `Metadata["changedFields"]`,
red nedeni `Metadata["failureReason"]` olarak gelir (`AuditAppendRequest.cs:21`, `AuditEvent.cs:34`). Yalnız enum değerleri
eklenir (`AuditEnums.cs:3-35`, `:37-59`).

## 5. Repo Scope

**Geçici, tüketici liste.** Phase 1.5 incelemesi dondurur; uygulama daha azını kullanabilir, sessizce yol ekleyemez.

### Ortak kütüphane — mevcut

- `services/Diten.Building.Blocks/src/Diten.BuildingBlocks.CentralAudit/**` (davranış, DI uzantısı, csproj; çekirdeğe taşınan türler)
- `services/Diten.Building.Blocks/src/Diten.BuildingBlocks.CentralAudit.Abstractions/ICentralAuditDeclaration.cs` (**değişmez**: mevcut `ICentralAuditDeclaration`, `CentralAuditMetadata`, `ICentralAuditOutsideTransaction` olduğu gibi kalır; yeni türler aşağıdaki ayrı dosyalarda — §10 "bir dosyada bir public tür")

### Ortak kütüphane — Abstractions, planlanan (her biri tek public tür)

- `services/Diten.Building.Blocks/src/Diten.BuildingBlocks.CentralAudit.Abstractions/ICentralAuditRegulated.cs` (DL-2)
- `services/Diten.Building.Blocks/src/Diten.BuildingBlocks.CentralAudit.Abstractions/CentralAuditFailureClass.cs` (DL-2)
- `services/Diten.Building.Blocks/src/Diten.BuildingBlocks.CentralAudit.Abstractions/ICentralAuditEventName.cs` (DL-2)
- `services/Diten.Building.Blocks/src/Diten.BuildingBlocks.CentralAudit.Abstractions/ICentralAuditEventCatalog.cs` (DL-2)
- `services/Diten.Building.Blocks/src/Diten.BuildingBlocks.CentralAudit.Abstractions/ICentralAuditFieldCatalog.cs` (DL-3)

### Ortak kütüphane — planlanan

- `services/Diten.Building.Blocks/src/Diten.BuildingBlocks.CentralAudit.Core/Diten.BuildingBlocks.CentralAudit.Core.csproj`
- `services/Diten.Building.Blocks/src/Diten.BuildingBlocks.CentralAudit.Core/*.cs` (taşınan kaydedici / depo / gönderici / istemci / seçenekler / eşleme + `CentralAuditCommandRunner.cs`, `CentralAuditEnding.cs`, `CentralAuditChangedFields.cs`, `CentralAuditReadRecorder.cs`, `CentralAuditEntityKey.cs`, `CentralAuditCoreServiceCollectionExtensions.cs`, `ICentralAuditCommandRunner.cs`, `ICentralAuditReadRecorder.cs`, `CentralAuditReadRequest.cs`, `CentralAuditUnavailableException.cs`, `CentralAuditEventCatalogGuard.cs` — olay adı katalog denetimi, DL-2; `CentralAuditNotEnlistedException.cs` — DL-2, AC-39)

### Ortak kütüphane — testler

- `services/Diten.Building.Blocks/tests/Diten.BuildingBlocks.CentralAudit.Tests/**` (proje 2026-12-14'te `services/Diten.Building.Blocks/Diten.BuildingBlocks.CentralAudit.Tests/` yolundan buraya `git mv` ile taşındı: cross-DB kapısı gerçek Mongo açan test dosyasını yalnız `/tests/` altında kabul eder; csproj'da yalnız ProjectReference göreli yolu bir düzey derinleşti, CT teknik kararı 2026-12-14; mevcut dosyalar **değişmeden** yeşil kalır; yeni: `CentralAuditCommandRunnerTests.cs`, `CentralAuditCoreAssemblyTests.cs`, `CentralAuditRefusalTests.cs`, `CentralAuditChangedFieldsTests.cs`, `CentralAuditReadRecordTests.cs`, `CentralAuditEntityKeyTests.cs`, `CentralAuditRollingDeployTests.cs`, `CentralAuditEnlistmentTests.cs` — AC-39, `CentralAuditCatalogLeakTests.cs` — AC-42)

### Platform

- `services/Diten.Platform/src/Diten.Platform.Domain/Enums/AuditEnums.cs` (yalnız additive üye)
- `services/Diten.Platform/src/Diten.Platform.Application/Features/Audit/AuditService.cs` (yalnız `ValidateRequest`, `:205-263`)
- `services/Diten.Platform/tests/Diten.Platform.Application.Tests/Audit/CentralAuditAppendMongoTests.cs` (mevcut; yeni olgular)
- `services/Diten.Platform/tests/Diten.Platform.Application.Tests/Audit/AuditAppendUndefinedEnumTests.cs` (yeni)
- `services/Diten.Platform/tests/Diten.Platform.Application.Tests/Audit/AuditOutboxNewEnumMappingTests.cs` (yeni; AC-40 (a)) ve `CentralAuditAppendMongoTests.cs` içinde `Same_event_id_sent_twice_leaves_one_central_record` (AC-41)
- `services/Diten.Platform/tests/Diten.Platform.Application.Tests/Audit/PharmacovigilanceAuditRetentionPolicySeedMongoTests.cs` (yeni; AC-28)
- K-14 + K-14 eki + CT yorumu (`MinimumRetentionDays = DefaultRetentionDays = yasal yıl` (TBD), `AllowTenantOverride = true`, `MaximumRetentionDays ≥ Minimum`; üst sınır değeri TBD (yılla birlikte belirlenir): genel üst sınır 2555 gün (`appsettings.json:82`, ~7 yıl) yasal yıldan küçükse politika `Validate`'te düşer (`AuditEventRetentionPolicy.cs:37-40`); genel değerler `appsettings.json:80-84`'te, o dosya korunan yoldur, bu yüzden farmakovijilans değeri **kodda** kategoriye özgü varsayılan olarak durur): `services/Diten.Platform/src/Diten.Platform.Infrastructure/Persistence/Configurations/AuditRetentionPolicySeed.cs`
  ve `services/Diten.Platform/src/Diten.Platform.Infrastructure/Settings/AuditRetentionSeedOptions.cs` (kategoriye özgü varsayılan).

### Ön yüz (yalnız dil kaynağı)

- `frontend/Diten.Web/Resources/Views/Platform/AuditLog/AuditLogIndex.en.resx`
- `frontend/Diten.Web/Resources/Views/Platform/AuditLog/AuditLogIndex.tr.resx`

### K-10 kararı gereği — DL-1'de (AC-38)

- `tests/architecture/TenantArchitecture.ArchitectureTests/AuditTrailStandardTests.cs` ve `AuditTrailStandard/AuditTrailMeasurement.cs`
  — `ICentralAuditCommandRunner` bugün repoda yok ve yazıcı izi üretim kodunda tanımsız `Tip.Metot`'u reddeder
  (`AuditTrailStandardTests.cs:433-436`, "iz hayalet"); ölçüm DL-1'de AC-38 ile `AuditTrailStandardTests.cs` içinde bellek içi
  `SourceType` fikstürüyle yapılır (kalıp `:940`; defter değişmez, AC-24, §6). AC-25 (DL-0) yalnız okuma tahminidir.

### CI kapıları gereği — DL-2 (#540, CT teknik kararı 2026-12-14)

- `.github/workflows/service-tests.yml`, `.github/ci/service-suites.tsv`, `scripts/run_phase1_gates.sh` — yalnız test projesinin yeni yolu (`services/Diten.Building.Blocks/tests/…`); başka satır değişmez.
- `tests/architecture/TenantArchitecture.ArchitectureTests/MongoTestDatabaseGuardTests.cs` — `KnownPerRunDatabase` listesine yalnız `services/Diten.Building.Blocks/tests/Diten.BuildingBlocks.CentralAudit.Tests/CentralAuditTestMongo.cs` tam yolu, gerekçesiyle (fikstür kendi başlattığı replica set'te çalıştırma başına veritabanı açar, paylaşılan sunucuya düşen yol yok; emsal: aynı listedeki iki sahipli-mongod fikstürü). Kural ve öteki girişler değişmez.

### Yönetişim

- Bu paket dosyası; `execution/registries/module-id-registry.md` FU03 satırı (onay işinde, §26).

## 6. Protected Paths

- `.antigravity/**` (öneri §23'tedir; bu paket yazmaz).
- `services/Diten.PvgService/**` (XMC-001; yalnız okundu).
- Tüketici servisler: `services/Diten.CrmService/**`, `services/Diten.SupplyChainService/**`,
  `services/Diten.ProcurementService/**`, `services/Diten.InventoryService/**` — kaynak ve csproj değişmez (§8 geriye uyumluluk).
- `services/Diten.MdmService/**`, `services/Diten.AuthService/**` (eski kopyalar), diğer domain servisleri.
- `tests/architecture/audit-ledger/**` — hiçbir defter satırı eklenmez / silinmez.
- Platform `AuditBehavior`, `audit_outbox`, `AuditOutboxWorker`, FU01 / FU02 dosyaları.
- `gateway/**`, `ocelot.json`, `frontend/**` (iki resx dışında), `_Layout.cshtml`, `appsettings*.json`, sırlar.
- Git dal / stage / commit / push.

## 7. Dependencies

| Bağımlılık | Durum | Etki |
|---|---|---|
| BL-501 ortak iletici (`Diten.BuildingBlocks.CentralAudit`) | `main`'de; tüketiciler CRM, SupplyChain, Procurement, Inventory (csproj taraması, 2026-12-07) | Tüm dilimlerin tabanı |
| Platform `POST /api/internal/audit/append` + `EventId` tekilleştirme | `main`'de (`AuditAppendRequest.cs:31-36`, `AuditService.cs:70-78`) | Değişmez; okuma ve red satırları aynı uçtan gider |
| MongoDB işlem (replica set) | Tüketicinin sorumluluğu | K2 yazımı için `EnlistAsync`; okuma kaydı işlem gerektirmez |
| `PVG-MOD0230-AuditEvent-v1` (audit-owner) | **İmzasız** (MOD-0230 pack `:1262`) | PVG DL-5'in ön koşulu; bu paketin değil |
| MOD-0230 DL-10 (PVG Mongo deposu) | PVG tarafı | PVG'nin `EnlistAsync` kullanabilmesi için |
| K-10 (mimari testinde koşucu izi) | Kararlandı 2026-12-08 (evet, yazıcı izi); DL-0 okuma tahmini; ölçüm DL-1 AC-38 | DL-1'in PVG tarafından ölçülebilirliği |

Servisin denetim altyapısı bugün var mı? Platform: evet (yol `a`). Ortak kütüphane: bu paket altyapının kendisidir.
PvgService: **hayır** (`tests/architecture/audit-ledger/Diten.PvgService.md` → `## İzler` boş; 13 komut bilinen borç) —
bu PVG'nin engelidir, bu paketin değil.

Lookup / reference-data kararı: yok. Enum değerleri kod-yönetimlidir; Platform lookup `audit/categories`,
`audit/operations` uçları (`PlatformLookupProvider.cs:169-186`) yeni üyeleri enum'dan kendiliğinden listeler.

## 8. Runtime Constraints

- **Kiracı izolasyonu.** Kayıt kiracısı yalnız `ICentralAuditScope.TenantId`'den gelir (imzalı jeton / çözülmüş kapsam;
  `ICentralAuditScope.cs:8-10`); istek gövdesinden asla. Çözülmemiş kapsamda kayıt yazılmaz ve hata loglanır
  (`CentralAuditRecorder.cs:84-91`). Okuma kaydı da aynı kuralla: başka kiracının kaydı açılamaz (404, PVG tarafı),
  okuma kaydı yalnız çağıranın kiracısına yazılır. `TenantId` boş satır Platform'da reddedilir (`AuditEvent.cs:49-52`).
- **Tek davranış.** `CentralAuditBehavior` kendi `Begin / Complete / Abandon` mantığını taşımaz; yalnız koşucuyu çağırır.
- **K2.** Düzenlenmiş (K2) yazma komutu için kayıt ve iş verisi aynı Mongo işlemindedir (`EnlistAsync`); bu FU bu kuralı
  değiştirmez. **İşleme katılmadan başarı yok (F-8 kapandı, CT teknik kararı 2026-12-08; AUD-001 `audit-trail-standard.md:150`,
  `module-pack-standard.md:374-376` bu sınıfta en iyi çabayı kabul etmez).** Bugün işleme katılmamış başarılı düzenlenmiş komut
  yalnız loglanır ve kayıt işlem dışı, en iyi çabayla yazılır (`CentralAuditRecorder.cs:160-176`); yeni sürümde koşucu
  (MediatR ve MediatR'sız yol aynı kod): (1) `ICentralAuditRegulated` + `ICentralAuditOutsideTransaction` birlikte taşıyan
  bildirimi gövde çalışmadan reddeder (`CentralAuditDeclarationInvalid`); (2) gövde başarılı döndüğü hâlde `EnlistAsync` hiç
  çağrılmamışsa başarıyı döndürmez, `CentralAuditNotEnlistedException` atar, hata loglar ve işlem dışı bir `Failed` satırı yazar
  (neden kodu `not-enlisted`, §16 G-c ile aynı yol). Kütüphane işlem dışında yazılmış veriyi geri alamaz; bu yüzden (2) bir
  programlama hatası yakalayıcısıdır ve sabotajlı testle ölçülür (AC-39); veri ve sürümün korunması işlem içi yazımla
  sağlanır: `EnlistAsync` içinde outbox satırı yazılamazsa işlem geri alınır ve komut başarısız olur (AC-39 ikinci olgu).
  Hiçbir şey yazmayan tekrar (idempotent) yolu bildirim açıkça bildirir: `DeclareNoChange(session)` (arayüz üyesi ve
  `CentralAuditTransaction` statik eşi, `EnlistAsync` ile aynı iki biçim) → satır yok, başarı döner. Çağrı **açık bir Mongo
  işlemine bağlıdır**: `session.IsInTransaction` yanlışsa ret. Bu yolda **satır yazılmaz**: koşucu `CentralAuditNotEnlistedException` atar, istisnanın neden kodu `not-enlisted`'dir (kütüphane kodu, katalogdan muaf) ve komut başarı dönmez. Bu, yukarıdaki (2) yolundan ayrıdır: (2)'de gövde işleme katılmadan başarılı döner ve aynı istisna atılırken işlem dışı bir `Failed` (`not-enlisted`) satırı **yazılır**; iki yol aynı kodu bilerek paylaşır, ayrım satırın varlığıdır; aynı
  komutta hem `DeclareNoChange` hem `EnlistAsync` → başarı dönmez (`CentralAuditDeclarationInvalid`). **Kalan risk (açıkça):**
  kütüphane yazım olmadığını ölçemez; aynı handler o işlemin dışında ayrıca veri yazarsa bu yakalanmaz. Sorumluluk handler'ı
  yazandadır ve tüketici paketinin kendi testindedir (bildirim yalnız işlem içindeki "değişiklik yok" kararının yerini gösterir).
  `RequireEnlistment` (`CentralAuditOptions.cs:39-46`) işaretsiz bildirimler için bugünkü gibi kalır. Sağlık denetimine sayaç
  eklenmez; takip (§26).
- **Red kaydı işlem dışıdır.** Başarısız / reddedilen komutun iş işlemi geri alınır; `Failed` / `Denied` satırı ayrı,
  işlem dışı bir eklemedir, yeni `EventId` taşır. Önceden işleme katılmış satır bugünkü gibi `Abandoned` kalır ve gönderilmez
  (`CentralAuditRecorder.cs:180-188`).
- **Doğrulama hatası kaydedilmez** (MOD-0021 parent pack, kural `:649`, matris satırı `:659`). Kütüphane doğrulama yanıtını
  genel olarak **tanıyamaz**: zarflar servise özgüdür (SupplyChain `Response<T>`: `StatusCode` + `ErrorCode`, `IsSuccessful`
  yalnız 2xx'e bakar, `Response.cs:2-7`; davranış yalnız `IsSuccessful`'u okur, `CentralAuditBehavior.cs:11-13`, `:69-84`).
  Bu yüzden `IsSuccessful = false` kendiliğinden `Failed` **yapılmaz**: `ICentralAuditRegulated` bildirimi zorunlu
  `ClassifyFailure(response, exception)` üyesiyle sonucu `Failed` / `Denied` / `NotRecorded` olarak kendisi sınıflar (servisin
  doğrulama kodlarını servis bilir). İşaretsiz bildirimde başarısız komut bugünkü gibi kayıt bırakmaz.
- **Yuvarlanan dağıtım.** `Outcome ≠ Succeeded`, `ChangedFields ≠ null`, `EventName ≠ null` ya da `Operation = Read` taşıyan satır **V2 satırıdır**.
  İşlem dışı V2 satırı `PendingV2`, işlem içi V2 satırı (`EnlistAsync`) `AwaitingCommandV2` yazılır (bugün işlem içi satır
  `AwaitingCommand` yazılır, `CentralAuditRecorder.cs:132-133`). Durum geçişleri yalnız V2 içinde kalır:

  | Olay | V1 satırı (bugün, değişmez) | V2 satırı |
  |---|---|---|
  | Komut başarılı, onay | `AwaitingCommand → Pending` (`CentralAuditOutboxStore.cs:111`, `:115-119`) | `AwaitingCommandV2 → PendingV2` |
  | Komut başarısız | `AwaitingCommand → Abandoned` (`:113`) | `AwaitingCommandV2 → Abandoned` |
  | Sahipsiz bırakma | `AwaitingCommand → Pending`, `ConfirmedByCommand = false` (`:121-129`) | `AwaitingCommandV2 → PendingV2`, `ConfirmedByCommand = false` |
  | Gönderim süzgeci | `Pending` (`:133-138`) | `Pending` + `PendingV2` (yalnız yeni sürüm) |

  Eski sürümün süzgeçleri (`Status == Pending`, `Status == AwaitingCommand`) V2 durumlarını seçmez: eski sürüm bir red ya da
  değişen-adlı satırı `Succeeded` / adsız gönderemez, V2 satırını V1 durumuna da taşıyamaz. Başarılı, değişen-adsız satır bugünkü
  gibi V1 yazılır.
- **Çok işlemli komut ve değişen adlar.** Bugün aynı komutun ikinci `EnlistAsync`'i hiçbir şey yazmaz: depo önce okur, satır
  varsa döner (`CentralAuditOutboxStore.cs:81-91`; kaydedici yorumu `CentralAuditRecorder.cs:11-12`). Değişen adlar gelince bu,
  sonraki işlemin adlarını kaybettirir. Kural: **birleştir.** Satır zaten varsa `MongoCentralAuditOutboxStore.InsertInTransactionAsync`
  aynı oturumda satırı okur, mevcut ve yeni adları birleştirir, tekilleştirir, ordinal sıralar ve tek bir `$set` ile yazar
  (`$addToSet` kullanılmaz: sıralamaz); V1 satırını `AwaitingCommandV2`'ye yükseltir. Güncelleme süzgeci `Id` **ve**
  `Status ∈ {AwaitingCommand, AwaitingCommandV2}`'dir: sahipsiz bırakılmış (`Pending` / `PendingV2`, `CentralAuditOutboxStore.cs:121-129`),
  gönderilmiş, reddedilmiş ya da `Abandoned` satır **yeniden açılmaz**. Satır bu durumlardan birindeyse (komut `OrphanAfter`'dan
  uzun sürdü) istisna o işlemin içinde atılır, o işlem ve komut başarısız olur (K2: eksik kayıtla iş verisi yazılmaz). İkinci işlem
  geri alınırsa birleştirme de geri alınır. Birleşik liste 100 adı aşarsa istisna o işlemin içinde atılır, o işlem (ve komut)
  başarısız olur. Arayüz imzası değişmez (aşağıda "Arayüz uyumu"); adsız ikinci katılım bugünkü gibi hiçbir şey yazmaz.
- **Birikim ve sağlık.** `GetBacklogAsync` (`CentralAuditOutboxStore.cs:168-178`) bugün yalnız `Pending`'i sayar ve en eski
  satırı yalnız `Pending`'ten alır; sağlık buna dayanır (`CentralAuditHealthCheck.cs:31-51`). Yeni sürümde `Pending` sayısı
  `Pending + PendingV2`'yi, en eski satır ikisinin en eskisini kapsar; `CentralAuditBacklog` biçimi değişmez.
- **Geri dönüş (rollback) kuralı.** FU03 öncesi sürüme geri dönülen serviste V2 satırları gönderilmez ve eski sağlık denetimine
  görünmez. Canlı trafik altında sayım yarışlıdır (ölçümden sonra yeni V2 satırı yazılabilir); bu yüzden **sıra zorunludur**:
  (1) servise yazma / tekil okuma trafiği kesilir (bakım modu ya da örnek sayısı 0'a değil, giriş trafiği kapatılır; gönderici
  çalışmaya devam eder); (2) `CentralAudit:OrphanAfter` süresi (varsayılan 10 dk, `CentralAuditOptions.cs:37`) + bir gönderim
  döngüsü beklenir, böylece `AwaitingCommandV2` satırları `PendingV2`'ye, `PendingV2` satırları `Delivered`'a geçer;
  (3) `db.central_audit_outbox.countDocuments({ Status: { $in: ["PendingV2", "AwaitingCommandV2"] } })` = 0 ölçülür;
  (4) ancak sonra eski sürüm dağıtılır ve trafik açılır. (3) sıfır değilse geri dönüş **durur** ya da sahip açıkça kabul eder ve
  satırlar yeniden yükseltmede gönderilir. Satır hiçbir dalda silinmez. Ayrı bir çalışma kılavuzu yoktur; kural bu maddedir.
- **Arayüz uyumu.** `ICentralAuditOutboxStore`'a üye **eklenmez** ve imzası değişmez: CRM testi bu arayüzü uygular
  (`CrmCentralAuditPipelineTests.cs:420`), Inventory testleri `DispatchProxy` ile sarar (`SourceReversalWorld.cs:68`, `:212`).
  V2 davranışı yalnız `MongoCentralAuditOutboxStore` içindedir; varsayılan arayüz üyesi de eklenmez. Yeni depo işlemi
  gerekirse ayrı bir arayüzle gelir ve tüketici testlerini kırmadığı ölçülür.
- **Dağıtım sırası.** Önce Platform (DL-4: `Read`; DL-6: `Pharmacovigilance` + tanımsız enum reddi), sonra kütüphane tüketicileri. Bugün Platform
  eklemesi yalnız `Unknown` değeri reddeder (`AuditService.cs:222-250`); tanımsız sayı (ör. 17, 20) uçta kabul edilir, kütüphane
  satırı `Delivered` yapar, sonra Platform işçisi eşlemede `Enum.IsDefined` başarısız olunca iletiyi **dead-letter** yapar
  (`AuditOutboxPayloadMapper.cs:214-231`, `AuditOutboxProcessor.cs:79-81`; bağımsız inceleme 2026-12-08-6d6f10db F-1, kod okuması,
  çalıştırılarak ölçülmedi): kayıt `audit_events`'e girmez, gönderen başarı sanır. Bu yüzden kayıt kaybı olmaması için kural:
  (1) yeni değer gönderen hiçbir tüketici, o değeri taşıyan Platform sürümü canlıda ölçülmeden dağıtılmaz; dilim başına
  (AC-40 ile aynı): **DL-4** — `Read = 17` gönderen tüketici için ölçüm yalnız `Operation = 17` ekleme → 2xx ve `audit_events`'te
  satır (DL-4, DL-6'yı ve tanımsız enum reddini beklemez); **DL-6** — `Pharmacovigilance = 20` gönderen tüketici için ölçüm
  `Category = 20` ekleme → 2xx ve `audit_events`'te satır, ayrıca tanımsız enum reddi `Category = 99` → 400 (ret DL-6'da teslim
  edilir); (2) **Platform geri dönüş kuralı:** bir değeri gönderen tüketici canlıyken Platform o değeri taşımayan sürüme
  geri dönmez (`Read` için DL-4 öncesi, `Pharmacovigilance` için DL-6 öncesi); önce o tüketiciler geri alınır (§8 "Geri dönüş"
  sırası), sonra Platform. İkisi de AC-40.
- **İç erişim.** Taşınan `internal` üyeler (`Begin`, `CompleteAsync`, `AbandonAsync`, `Ambient`, `PendingCentralAuditEvent`)
  Core projesinde de `internal` kalır; Core csproj'u `InternalsVisibleTo Diten.BuildingBlocks.CentralAudit.Tests` taşır
  (mevcut test `rec.Begin(...)` çağırır, `CentralAuditBehaviorTests.cs:201`) ve MediatR bağdaştırıcı projesine iç erişim
  vermez (bağdaştırıcı yalnız public koşucuyu kullanır).
- **Değer sızıntısı yok.** Kayda değer taşıyan alan (`object`, sözlük) yazılmaz; istek gövdesi kayda kopyalanmaz
  (bugünkü test: `The_request_body_is_not_copied_into_the_event_or_the_platform_payload`). `ClassifyFailure(object? response,
  Exception? exception)` yanıtı ve istisnayı **okur** ama kayda yalnız dönen neden kodu girer; o kod servisin
  `ICentralAuditEventCatalog.FailureReasons` kümesinde değilse satıra `invalid-reason` yazılır, ham değer hiçbir yere yazılmaz.
  Kütüphanenin kendi neden kodları (`not-enlisted`, `invalid-reason`) sabit bir kümedir ve servis kataloğundan **muaftır**; katalog
  kayıtlı değilse `FailureReasons` boş sayılır: servisin her neden kodu `invalid-reason` olarak yazılır, kütüphane kodları olduğu gibi.
  Tekil okuma isteğinin `RequestType`'ı da aynı kataloğun `ReadRequestTypes` kümesinde olmalıdır; değilse `load` çağrılmadan
  red (F-3 kapandı, 2026-12-08; AUD-001 `:110-119` ad ister, değer istemez; AC-42).
- **Portlar** (AGENTS.md §3): Platform 5057, PVG 5011, Gateway 5000, Web 5001. Kütüphane Platform'a
  `PlatformRegistration:BaseUrl` ile servis-servis gider (`CentralAuditOptions.cs:15`); tarayıcı 5057'yi çağırmaz.
- Soft delete / güncelleme yok: outbox satırı silinmez (`CentralAuditOutboxRecord.cs:8`), `audit_events` yalnız eklenir.

## 9. Layout & Shell Contract

- `shell: none`. Yeni Razor sayfası, layout, rota, menü yoktur.
- Mevcut `Views/Platform/AuditLog/*.cshtml` dosyalarına dokunulmaz; onların layout'u (`_LayoutPlatformAdmin`) değişmez.
- `_Layout.cshtml` FROZEN; dokunulmaz.

## 10. Backend File Convention

Golden Reference uygulanmaz: CRUD / DataTable / form yoktur (`golden_reference: none`, kardeş FU01 / FU02 ile aynı karar).
Kurallar:

- Bir dosyada bir public tür. Ad alanı `Diten.BuildingBlocks.CentralAudit` korunur (taşınan türler için kaynak uyumu).
- Çekirdek proje MediatR'a **referans vermez**; MediatR yalnız mevcut `Diten.BuildingBlocks.CentralAudit` projesindedir ve o
  proje çekirdeğe `ProjectReference` verir. Mevcut tüketicilerin csproj'u değişmez (geçişli referans).
- `InternalsVisibleTo` yalnız kütüphanenin kendi test projesine (bugünkü gibi, `Diten.BuildingBlocks.CentralAudit.csproj:32`).
- Yeni MediatR komutu / sorgusu / handler / validator **yoktur**; CQRS klasör düzeni uygulanmaz.
- Platform tarafında yalnız enum ve `ValidateRequest` değişir; yeni komut yoktur.

## 11. Frontend File Contract

Yeni ekran yoktur. Yalnız `AuditLogIndex.en.resx` ve `AuditLogIndex.tr.resx`'e anahtar eklenir (§20). Page Help (UXH-001)
uygulanmaz: yeni sayfa yok. `verify_datatable_page.py` gerekmez: liste ekranı dosyasına dokunulmaz.

## 12. Validation Rules

| Girdi | Zorunlu | Kural | Hata |
|---|---|---|---|
| `CentralAuditMetadata.Category` / `.Operation` | Evet | `CentralAuditPlatformValues.IsKnown` (`:72-73`) | `ICentralAuditRegulated`: gövde çalışmadan red (`CentralAuditDeclarationUnknown`); diğer: bugünkü gibi satır `Rejected` olur ve hata loglanır |
| `CentralAuditFailureClass.Failed/Denied` reason | Evet | `^[A-Za-z0-9_.-]{1,64}$` **ve** servisin `ICentralAuditEventCatalog.FailureReasons` kümesinde (F-3); kütüphane kodları `not-enlisted`, `invalid-reason` katalogdan muaf; katalog kayıtlı değilse küme boş | red satırı neden kodu `invalid-reason` ile yazılır; ham değer yazılmaz, loglanmaz |
| `ChangedFields` | Hayır | ≤ 100 ad, ad ≤ 64, biçim §4, tekil, nesne türünün kataloğunda | Gövdeden **önce** `ArgumentException` (programlama hatası; iş yazması olmaz) |
| Okuma isteği: `EntityType` + `EntityId` | Evet | `EntityType` ≤ 160 (`AuditEvent.cs:9`), `EntityId ≠ Guid.Empty` | `ArgumentException`; veri dönmez |
| Okuma isteği: `RequestType` | Evet | boş değil, ≤ 240 (`AuditService.cs:12`, `:212-220` boşu reddeder) **ve** servisin `ICentralAuditEventCatalog.ReadRequestTypes` kümesinde (F-3) | `ArgumentException` `load`'dan önce; mesaj değeri yankılamaz |
| Okuma isteği `EventName` / `ICentralAuditEventName` | Hayır | `^[a-z][a-z0-9-]*(\.[a-z][a-z0-9-]*)+$`, ≤ 120 (ör. `pvg.case-intake.viewed`, `pvg.case-intake.created`) **ve** servisin `ICentralAuditEventCatalog` kümesinde (biçim tek başına kişi adı içeren bir olay adını geçirir; katalog geçirmez) | `ArgumentException` gövdeden / `load`'dan önce; satırın `EventName` alanı → `Metadata["eventName"]` |
| `CentralAuditEntityKey.ParsePrefixedGuid(value, prefix)` | Evet | önek sabit `^[a-z][a-z0-9-]{0,31}-$`; değer tam `önek + [0-9a-f]{32}` | `FormatException`; mesaj girdi değerini **yankılamaz** |
| Platform `AuditAppendRequest` enumları | Evet | `Enum.IsDefined` ve `≠ Unknown` | 400 → kütüphane satırı `Rejected`; `Rejected > 0` sağlığı bugün de `Degraded` yapar (`CentralAuditHealthCheck.cs:53-56`) |

## 13. Failure Path to Verify

- **MediatR'sız komut, gövde istisna atar** → işleme katılmış satır işlemle gider ya da `Abandoned`; `Ambient` eski değerine
  döner; `ICentralAuditRegulated` ise koşucu `ClassifyFailure(null, istisna)`'yı çağırır ve dönen sınıfa göre `Failed` / `Denied`
  satırı yazar ya da (`NotRecorded`) yazmaz — MediatR yoluyla aynı kod.
- **Gövde başarılı, `Complete` sırasında depo yazılamaz** → komut başarılı döner (bugünkü boşluk, `CentralAuditRecorder.cs:173-176`),
  hata loglanır; işleme katılmışsa satır zaten kalıcıdır.
- **Red satırı yazılamaz** → komut zaten başarısızdır; hata loglanır (bugünkü `TryAsync`). Sağlığa yansımaz — bilinen boşluk (§26). Komutun sonucu değişmez.
- **Tekil okumanın kaydı yazılamaz** → `CentralAuditUnavailableException`; çağıran veri döndürmez (mekanizma; farmakovijilans vaka açılışında K-1, İK-gizli / KVKK özel nitelikli tekil açılışta K-16 / K-16b).
- **Çok işlemli komutun ikinci işlemi değişen ad getirir** → adlar aynı satıra birleşir; ikinci işlem geri alınırsa yalnız ilk adlar kalır.
- **Düzenlenmiş komut doğrulama yanıtı döner** → bildirim `NotRecorded` derse kayıt yok; `Failed` derse red satırı.
- **Kapsam çözülmemiş (kiracı yok)** → yazma komutu bugünkü gibi çalışır + hata logu; tekil okuma reddedilir (kayıt yazılamaz → veri yok; mekanizma, K-1, K-16 / K-16b).
- **Bulunamayan ya da başka kiracıya ait kimlikle okuma** → ikisi **aynı** işlemdir: 404, **hiçbir kayıt** (ne `Succeeded` ne
  `Denied`). Başka kiracının nesne kimliği çağıranın kiracısının günlüğüne yazılırsa varlığı sızar.
- **İşlem içi V2 satırı, commit sonrası süreç ölür** → satır `AwaitingCommandV2` kalır; yeni gönderici sahipsiz bırakmada
  `PendingV2` + `ConfirmedByCommand = false` yapar (Platform `Unconfirmed`), değişen adlar satırda durur; eski gönderici dokunmaz.
- **FU03 öncesi sürüme geri dönüş, V2 satırı var** → geri dönüş durur (§8 "Geri dönüş").
- **Tanımsız kategori numarası eski Platform'a gider** → DL-6'dan önce: uçta kabul, işçide dead-letter, kayıt kaybı (kod okuması, §8 "Dağıtım sırası"); bu yüzden yasak (AC-40); DL-6'dan sonra: 400 → `Rejected`.
- **Düzenlenmiş komut işleme katılmadan başarılı döner** → başarı dönmez: `CentralAuditNotEnlistedException` + işlem dışı `Failed` (`not-enlisted`) satırı (AC-39).
- **Düzenlenmiş komutun işlem içi outbox yazımı başarısız** → işlem geri alınır, veri ve sürüm değişmez, komut başarısız (AC-39).
- **Aynı `EventId` ikinci kez gönderilir** → merkezde tek kayıt (AC-41).
- **Değişen ad katalog dışında** → gövde çalışmaz, iş yazması olmaz.
- **İç içe işaretli komut** → her biri kendi satırını yazar (bugünkü test korunur).
- **Eski sürüm gönderici yeni satırı görür** → göremez (`PendingV2`).
- **GUID olmayan kimlik biçimi bozuk** → `FormatException`; kayıt `EntityId` olmadan yazılmaz, çağıran karar verir.

## 14. Authorization Convention

- Yeni insan HTTP yüzeyi ya da izin anahtarı yoktur.
- Platform iç ucu bugünkü gibi `X-Internal-Api-Key` ile korunur (`InternalAuditController.cs:46-49`); bu paket değiştirmez.
- Kiracı: §8. Kayıt kiracısı imzalı kapsamdan gelir; Platform `TargetTenantId`'yi yeniden denetlemez (`ICentralAuditScope.cs:8-10`)
  — bu bugünkü güven sınırıdır, değişmez.
- `Denied` sonucu yalnız reddi **veren kodun** açıkça bildirdiği yerde yazılır (`ClassifyFailure` → `CentralAuditFailureClass.Denied`); kütüphane
  bir yanıttan red çıkarmaz.
- **Kapsam sınırı (dürüst).** MediatR davranışı pipeline'ın en içindedir (`CentralAuditBehavior.cs:15-16`): dıştaki yetki
  davranışının ya da denetleyici `[HasPermission]` süzgecinin verdiği red koşucuya **ulaşmaz**. Bu yüzden DL-2, AUD-001
  `:118-119`'un "yetkisiz silme denemesi" örneğini ve MOD-0230 `:1262`'nin "denial events" beklentisini **yalnız** yetki
  kararının koşucu gövdesi içinde verildiği yerde karşılar (MediatR'sız serviste izin kapısı gövdede çağrılırsa; bu PVG'nin
  kararıdır). Yetki katmanı reddi K-15 kararıyla (2026-12-08) ayrı sonraki FU'dur (§26).

## 15. Gateway / API Routing Decision

Karar: Gateway değişikliği **gereksiz ve yasak**. Yeni uç yok; iç ekleme ucu servis-servis gider, Gateway'den geçmez.
`ocelot.json` protected path; dokunulmaz.

## 16. Eksikler ve Tasarım

Her eksik: sorun (kaynak:satır, 2026-12-07 `origin/main` 971652cb7 okuması) · tasarım · AC · test (sabotaj) · geriye uyumluluk · SAP / Oracle.

### G-a — MediatR'sız servis için public yüzey

- **Sorun.** Kütüphane MediatR 12.3.0'a bağlı (`Diten.BuildingBlocks.CentralAudit.csproj:16`). Tek giriş
  `CentralAuditBehavior<,> : IPipelineBehavior` (`CentralAuditBehavior.cs:18`), kaydı `AddCentralAudit` yapar
  (`CentralAuditServiceCollectionExtensions.cs:42`). Akış öğeleri internal: `CentralAuditRecorder.Ambient` (`:55`), `Begin`
  (`:82`), `CompleteAsync` (`:143`), `AbandonAsync` (`:180`), `PendingCentralAuditEvent` (`:218`). Public olan yalnız
  `CentralAuditTransaction.EnlistAsync` (`CentralAuditRecorder.cs:26-31`) ve `CentralAuditRecorder.EnlistAsync` (`:123`); bunlar
  açılmış bir olay olmadan hiçbir şey yazmaz (`:125-128`). PvgService MediatR kullanmaz: `services/Diten.PvgService` altında
  hiçbir csproj MediatR'a referans vermez (2026-12-07 taraması); MOD-0230 OD-PVG-4 / OD-PVG-9 (`MOD-0230 pack :721, :726`).
- **Tasarım.** (1) MediatR'sız `Diten.BuildingBlocks.CentralAudit.Core` projesi; kaydedici, depo, gönderici, istemci,
  seçenekler ve eşleme oraya taşınır (aynı ad alanı). (2) Tek çekirdek:
  `ICentralAuditCommandRunner.RunAsync<T>(ICentralAuditDeclaration, string requestType, Func<CancellationToken, Task<T>> body,
  Func<T, CentralAuditEnding> classify, CancellationToken)`. Koşucu `Begin` → `Ambient` ayarla → gövde → `finally` ile
  `Ambient` geri al → sınıflandır → `Complete` / `Abandon`. `classify` yalnız başarıyı söyler (`Succeeded` / `NotSucceeded`);
  başarısız sonucun (`NotSucceeded` ya da gövde istisnası) sınıfını **koşucu** bildirimin `ClassifyFailure`'ından alır
  (DL-2) — MediatR bağdaştırıcısı da MediatR'sız çağıran da aynı kodu koşar. Bir "tutamaç" (handle) API'si **açılmaz**: tamamlamayı unutma riski
  yok. (3) `CentralAuditBehavior` yalnız `RunAsync(declaration, typeof(TRequest).Name, _ => next(), classify)` çağırır;
  sınıflandırma bugünkü `Succeeded(response)` kuralıdır (`CentralAuditBehavior.cs:69-84`). (4) `AddCentralAuditCore<TScope>`
  çekirdeği kaydeder; `AddCentralAudit<TScope>` = çekirdek + davranış (imza aynı). (5) Core csproj'u
  `InternalsVisibleTo Diten.BuildingBlocks.CentralAudit.Tests` taşır (mevcut test iç `Begin`'i çağırır,
  `CentralAuditBehaviorTests.cs:201`); `ICentralAuditOutboxStore` arayüzü değişmez (§8 "Arayüz uyumu").
- **AC:** AC-1 … AC-5, AC-30, AC-38.
- **Test (sabotaj).** `Core_assembly_does_not_reference_MediatR` (sabotaj: çekirdek csproj'a MediatR paketi → kırmızı) ·
  `Behavior_takes_only_the_runner_and_has_no_recorder_dependency` (sabotaj: davranış kurucusuna `CentralAuditRecorder` geri →
  kırmızı) · `Runner_and_behavior_write_identical_rows_for_the_same_declaration` (sabotaj: davranışta `Begin` kopyası ile farklı
  `RequestType` → kırmızı) · `Runner_restores_ambient_when_the_body_throws` (sabotaj: `finally` kaldırılır → kırmızı) ·
  `Runner_body_enlisting_in_a_transaction_writes_the_row_in_that_transaction` (sabotaj: `Ambient` ayarlanmaz → satır yok → kırmızı) ·
  `AddCentralAuditCore_registers_no_pipeline_behavior` (sabotaj: çekirdek uzantıya davranış kaydı → kırmızı) ·
  `Outbox_store_interface_members_are_exactly_the_v1_set` (yansıma; sabotaj: arayüze bir üye eklenir → kırmızı).
- **Geriye uyumluluk.** Tüketicilerin kaynak ve csproj'u değişmez; `CentralAuditBehaviorTests`, `CentralAuditDispatcherTests`,
  `CentralAuditOutboxInitializerTests` ve dört tüketicinin merkezi denetim testleri **değiştirilmeden** yeşil kalır (AC-4).
- **SAP / Oracle.** SAP değişiklik belgeleri uygulama kodunun çağırdığı üretilmiş fonksiyon modülleriyle yazılır, UI
  çatısına bağlı değildir (genel bilgi, doğrulanmadı); Oracle Fusion'da denetim yapılandırmayla açılır (AUD-001 §11).

### G-b — Okuma (Read) işlemi ve teslim modeli

- **Sorun.** Platform `AuditOperation` 0–16, `Read` yok (`AuditEnums.cs:37-59`); K4 eşlemesi aynı (`CentralAuditPlatformValues.cs:35-53`).
  AUD-001 §7 farmakovijilans vakasının tekil açılmasını denetler, okuma kaydı her zaman merkezi günlüğe gider, bugün yapan
  modül yok (`audit-trail-standard.md:243-255`, `:251`). Okuma bir Mongo yazma işlemi değildir: `EnlistAsync`'in katılacağı işlem yoktur.
- **Tasarım.** `AuditOperation.Read = 17` (Platform + eşleme birlikte).
  `ICentralAuditReadRecorder.RecordReadAsync<T>(CentralAuditReadRequest request, Func<CancellationToken, Task<T?>> load,
  CancellationToken ct)` → `T?`. `CentralAuditReadRequest(Metadata, RequestType, EventName?, EntityId)`: `RequestType`
  **zorunlu** (Platform boşu reddeder, `AuditService.cs:212-215`; ör. `GetIntakeDraftByIdQuery`), `EventName` isteğe bağlı ve
  `Metadata["eventName"]` olarak gider (MOD-0230 AC-18 `pvg.case-intake.viewed`, MOD-0230 pack `:2547`). İstekte **kiracı
  üyesi yoktur**; kiracı yalnız `ICentralAuditScope`'tan gelir. Sıra API'de zorlanır: koşucu `load`'u çağırır, sonuç `null` ise
  (bulunamadı / başka kiracı) hiçbir kayıt yazmaz ve `null` döner; değilse satırı yazar (`PendingV2`, `Outcome = Succeeded`,
  `Operation = Read`, işlem dışı tek ekleme) ve **ancak ondan sonra** veriyi döndürür. Çağıranın veriye kayıttan önce
  ulaşmasının API'de yolu yoktur.
  - **Teslim modeli — KARARLANDI (K-1, 2026-12-07).** Önce-yaz, kapalı-başarısız: veri hazır olduktan sonra, çağırana dönmeden
    **önce** yerel outbox'a eklenir; eklenemezse veri dönmez (`CentralAuditUnavailableException`). Mekanizma sınıftan
    bağımsızdır; kullanımı farmakovijilans vakasının tekil açılışında (K-1) ve İK-gizli / KVKK özel nitelikli tekil açılışta (K-16, K-16b) zorunlu; bu FU yalnız mekanizmayı ölçer, farmakovijilans kullanımı MOD-0230 DL-5 kanıtıdır (§2 kapsam dışı), İK / KVKK kullanımı §26. Liste okumaları kapsam dışıdır (§2). API'de "en iyi çaba" politikası
    **yoktur**. Bilinen bedel: yanıt istemciye ulaşmazsa "okundu" kaydı yine vardır (fazla kayıt, eksik değil). Değerlendirilip
    bırakılan yollar (sonra-yaz en iyi çaba; Platform'a eşzamanlı HTTP) yalnız tarihçe içindir.
  - Yalnız veri **döndüğünde** kayıt yazılır. Bulunamayan ve başka kiracıya ait kimlik **aynı** işlemdir: 404, hiçbir kayıt (ne `Succeeded` ne
    `Denied`); aksi hâlde başka kiracının nesne kimliği çağıranın günlüğüne yazılır ve varlığı sızar.
- **AC:** AC-14 … AC-17, AC-29, AC-31, AC-36, AC-37, AC-40 (`Read = 17` olguları), AC-42 (okuma `RequestType` olgusu).
- **Test (sabotaj).** `Read_record_is_written_before_the_caller_receives_data` (sahte depo eklemeyi bekletir; `RecordReadAsync`
  görevi ekleme tamamlanmadan tamamlanmamalı; sabotaj: ekleme ateşle-unut yapılır → görev erken tamamlanır → kırmızı) ·
  `Read_of_missing_or_foreign_entity_writes_no_record` (`load` → `null`; sabotaj: `null`'da da satır yazılır → kırmızı) ·
  `Read_request_without_request_type_is_refused_before_load` (sabotaj: denetim kaldırılır → `load` sayacı 1 → kırmızı) ·
  `Read_event_name_reaches_the_platform_payload` (sabotaj: istemci eşlemesinden `eventName` kaldırılır → kırmızı) · `Sensitive_read_returns_no_data_when_its_record_cannot_be_written` (sabotaj: istisna yutulup veri döndürülür → kırmızı) ·
  `Read_recorder_has_no_best_effort_mode` (yansıma; sabotaj: politika üyesi / aşırı yükleme eklenir → kırmızı) · `Read_row_is_written_with_PendingV2_status`
  (sabotaj: `Pending` yazılır → kırmızı) · `Read_record_carries_no_field_value` (sabotaj: istek nesnesi `Metadata`'ya eklenir → kırmızı) ·
  `Read_request_has_no_tenant_member` (yansıma; sabotaj: `CentralAuditReadRequest`'e `TenantId` eklenir → kırmızı) ·
  `Read_record_tenant_is_the_scope_tenant` (kapsam kiracısı A; sabotaj: satır kiracısı sabit / boş GUID yazılır → kırmızı) ·
  `The_platform_enum_mirror_matches_AuditEnums_cs` (mevcut; `Read` yalnız bir tarafta → kırmızı) ·
  `Event_name_not_in_the_service_catalog_is_refused` okuma olguları (AC-37): (3) okuma, katalog dışı olay adı → `load` sayacı 0;
  (4) okuma, katalog kayıtlı değil → reddedilir, `load` sayacı 0; sabotaj: `CentralAuditEventCatalogGuard` okuma yolunda
  atlanır → iki olgu kırmızı.
- **Geriye uyumluluk.** Yeni enum üyesi additive; mevcut bildirimler `Read` kullanmaz; Platform sorgu doğrulayıcıları
  `Enum.IsDefined` ile yeni değeri kabul eder (`GetAuditEventListQueryValidator.cs:42`).
- **SAP / Oracle.** SAP Read Access Logging (RAL) seçilen hassas alanlara okuma erişimini kanal başına günlükler (genel bilgi,
  doğrulanmadı); Oracle'da okuma denetimi veritabanı düzeyinde Fine-Grained Auditing ile yapılır, Fusion uygulama denetim
  politikalarının okuma kapsamı doğrulanmadı.

### G-c — Reddedilen / başarısız komut kaydı (Failed / Denied)

- **Sorun.** K4 yalnız `Succeeded` (1) ve `Unconfirmed` (4) gönderir (`CentralAuditPlatformValues.cs:64-70`); başarısız yanıtta
  olay bırakılır (`CentralAuditBehavior.cs:49-53`, `:59-63`; kural yorumu `CentralAuditRecorder.cs:43-46`: "a failed command has
  no central record"). AUD-001 reddedilen komutun da kaydını ister (`audit-trail-standard.md:118-119`) → çelişki. Platform'da
  `Failed = 2`, `Denied = 3` zaten var (`AuditEnums.cs:61-74`) ve ekleme uçta geçer (`AuditService.cs:247-250` yalnız `Unknown` reddeder).
- **Tasarım.** `CentralAuditFailureClass.Failed(reasonCode)` / `.Denied(reasonCode)` / `.NotRecorded`. Bildirim `ICentralAuditRegulated` taşıyorsa (ya
  da K-5 + CT yorumu: `ICentralAuditRegulated` eşlemesi, bu sınıfta zorunlu, diğer bildirimlerde isteğe bağlı) koşucu, iş işlemi geri alındıktan / bırakıldıktan **sonra** ayrı bir satır yazar: yeni `EventId`,
  `Status = PendingV2`, `Outcome`, `FailureReason`, işlem dışı. Gönderici `OutcomeOf`'u genişletir: `Failed → 2`, `Denied → 3`,
  diğer → bugünkü kural. Sınıflandırma **koşucunun içindedir** (tek davranış, §1): düzenlenmiş bildirimde başarısız sonuç
  (gövde istisnası ya da `classify` → `NotSucceeded`; MediatR bağdaştırıcısında `IsSuccessful = false`) bildirimin
  `ClassifyFailure`'ına verilir; dönüş `CentralAuditFailureClass` (`Failed` / `Denied` / `NotRecorded`, Abstractions). Kütüphane
  zarftan kendisi sonuç çıkarmaz (§8). `Denied` yalnız `ClassifyFailure` öyle dönerse yazılır. Doğrulama hatası kaydedilmez (parent pack `:649`, `:659`). İstisna mesajı / yığın izi / istek
  gövdesi yazılmaz. İşlem içi V2 satırı `AwaitingCommandV2` ile yazılır, onay / sahipsiz bırakma onu `PendingV2`'ye taşır (§8).
- **Kapsam sınırı.** Davranış pipeline'ın en içindedir (`CentralAuditBehavior.cs:15-16`); dıştaki yetki katmanının reddi koşucuya
  ulaşmaz. DL-2 `Denied`'i yalnız gövde içinde verilen yetki kararı için yazar; AUD-001 `:118-119` "yetkisiz silme" ve MOD-0230
  `:1262` "denial events" yetki katmanında **kapanmaz** (§14, K-15).
- **Tüketim sözleşmesi (tüketici paketleri için).** Handler içindeki red (`Failed` / `Denied`, K-5, bu FU, DL-2) ile yetki katmanındaki
  ön red (`[HasPermission]` / işlem öncesi 403, K-15, ayrı sonraki FU) **ayrı olaylardır**: ikincisi koşucuya ulaşmaz ve bu FU onu
  kaydetmez. Bir tüketici paketi (ör. MOD-0230 `:1262` "denial events") ön redlerin kaydını bu FU ile **karşılandı saymaz**; o satırı
  K-15 FU'suna bağlı açık kalem olarak yazar.
- **AC:** AC-6 … AC-9, AC-22, AC-26, AC-27, AC-32, AC-33, AC-35, AC-39, AC-41, AC-42.
- **Eski sürüm süzgeci (B3).** DL-2'den sonra eski V1 süzgeçleri üretim kodunda yoktur; onları test kodunda kopyalayıp ölçmek
  kural değil kopya ölçer (Çekirdek 10). Bu yüzden eski sürümün V2 satırına dokunmadığı **ayrı testle iddia edilmez**; dayanak
  V2 satırlarının yalnız V2 durumlarıyla yazıldığını ölçen AC-9 ve AC-26 testleridir (eski süzgeçlerin metni `CentralAuditOutboxStore.cs:111-138`'de
  bugün okunur: hepsi tam durum eşitliğiyle süzer).
- **Test (sabotaj).** `Regulated_command_that_throws_leaves_one_failed_row_outside_the_aborted_transaction` (sabotaj: red satırı
  işlem içinde yazılır → işlemle birlikte gider → kırmızı) · `Unregulated_command_that_fails_leaves_nothing_as_today` (sabotaj:
  red satırı her bildirime → kırmızı) · `Denied_is_written_only_when_the_body_reports_it` (sabotaj: `IsSuccessful = false` →
  `Denied` eşlemesi → kırmızı) · `Regulated_validation_envelope_is_not_recorded_when_the_declaration_classifies_it_so` (SupplyChain
  biçiminde 400 + doğrulama kodu → `NotRecorded`; sabotaj: bağdaştırıcı sınıflandırıcıyı atlayıp `Failed("envelope")` yazar → kırmızı) ·
  `Regulated_marker_requires_a_failure_classifier` (yansıma; sabotaj: üye kaldırılır → kırmızı) ·
  `Runner_without_mediatr_classifies_failures_through_the_declaration` (MediatR'sız host, `NotSucceeded` ve gövde istisnası;
  sabotaj: koşucu sınıflandırıcıyı atlayıp koşulsuz `Failed` yazar → `NotRecorded` olgusu kırmızı) ·
  `Failure_class_type_lives_in_abstractions` (yansıma: `CentralAuditFailureClass` Abstractions derlemesinde; sabotaj: Core'a taşınır → kırmızı) · `Failed_row_is_sent_with_platform_outcome_2_and_denied_with_3` (sabotaj: `OutcomeOf` eski hâli → kırmızı) ·
  `Failure_reason_never_carries_exception_message_or_stack` (sabotaj: `ex.Message` yazılır → kırmızı) ·
  `Refusal_row_is_written_with_PendingV2_status` (sabotaj: red satırı `Pending` yazılır → kırmızı) · gerçek Mongo:
  `Enlisted_v2_row_is_confirmed_to_PendingV2_never_Pending` (sabotaj: `ConfirmAsync` V2'yi `Pending`'e taşır → kırmızı) ·
  `Orphaned_v2_row_is_released_to_PendingV2_unconfirmed` (sabotaj: sahipsiz bırakma V2'yi `Pending`'e taşır → kırmızı) ·
  `Write_event_name_reaches_the_platform_payload` (`ICentralAuditEventName` taşıyan bildirim; sabotaj: istemci eşlemesinden
  `eventName` anahtarı kaldırılır → kırmızı) · `Event_name_not_in_the_service_catalog_is_refused` (teori; olgular: (1) yazma, katalog dışı ad `pvg.case-intake.ahmet-yilmaz`;
  (2) katalog kayıtlı değil; sabotaj: `CentralAuditEventCatalogGuard` denetimi kaldırılır → iki olgu kırmızı; okuma
  olguları (3) ve (4) DL-4'tedir, §16 G-b / AC-37) ·
  `Backlog_counts_PendingV2_and_takes_the_oldest_of_both` (sabotaj: yalnız `Pending` sayılır → kırmızı).
- **Geriye uyumluluk.** İşaretsiz bildirimlerde davranış **aynı**: başarısız komut satır bırakmaz (mevcut test
  `A_failed_marked_command_leaves_nothing` değişmeden yeşil). Tüketiciler `ICentralAuditRegulated` eklemedikçe hiçbir şey değişmez.
- **SAP / Oracle.** SAP Security Audit Log başarısız oturum açma ve başarısız işlem başlatma girişimlerini kaydeder (genel bilgi,
  doğrulanmadı); Oracle Fusion'ın başarısız işlem denetimi doğrulanmadı.

### G-d — Değişen alan adları

- **Sorun.** Outbox kaydı önce/sonra ya da değişen alan taşımaz (`CentralAuditOutboxRecord.cs:13-70`); istemci sabit dört
  tanımlayıcılı `Metadata` gönderir (`PlatformCentralAuditClient.cs:76-83`). Platform `BeforeState / AfterState / Metadata` alır
  (`AuditAppendRequest.cs:19-21`). AUD-001: değişiklikte önce/sonra **ya da** değişen alan adları (`audit-trail-standard.md:110`);
  bir alan değiştiyse adı yazılır, değeri değil; sağlık verisi yazılmaz (`:112-116`).
- **Tasarım.** Yalnız ad listesi: `CentralAuditChangedFields` (`IEnumerable<string>` alır; değer alan aşırı yükleme **yok**).
  İzin listesi: nesne türü başına koddaki katalog (`ICentralAuditFieldCatalog`, servis kodunda; K-12). Biçim / boyut §4.
  İşlem içi yazımda adlar `EnlistAsync(session, entityId, changedFields, ct)` ile satıra girer; işlem dışında `CentralAuditEnding`
  ile. Taşıma: `Metadata["changedFields"]`. Platform tarafında değişiklik yok; `ISensitiveFieldRedactor` bugünkü gibi çalışır.
  Önce/sonra **kod değerleri** (MOD-0230 "Audited Events" taksonomi kodlarının önce/sonrasını istiyor, MOD-0230 pack `:2431-2434`)
  bu FU'da **yoktur** (K-7).
- **AC:** AC-10 … AC-12, AC-34 (DL-2'ye dayanır: V2 durumları ve gönderici).
- **Test (sabotaj).** `Changed_fields_api_has_no_value_carrying_overload` (yansıma; sabotaj: `Dictionary<string, object?>` alan
  aşırı yükleme → kırmızı) · `Changed_field_not_in_the_catalog_is_refused_before_the_body_runs` (sabotaj: katalog denetimi
  kaldırılır → gövde sayacı 1 → kırmızı) · `Changed_field_name_with_spaces_or_value_shape_is_refused` (girdi: `"Ahmet Yilmaz"`,
  `"Narrative=..."`; sabotaj: biçim düzenli ifadesi kaldırılır → kırmızı) · `Changed_fields_are_capped_at_100_names_of_64_chars`
  (sabotaj: sınır kaldırılır → kırmızı) · `Changed_names_survive_a_crash_between_commit_and_completion` (gerçek Mongo: `Begin`
  + `EnlistAsync(..., changedFields)` + commit, `Complete` yok; sahipsiz bırakmadan sonra satırda adlar var; sabotaj: adlar
  işlem içi eklemede değil `CompleteAsync`'te ayrı güncellemeyle yazılır → sahipsiz satırda ad yok → kırmızı) · AC-34 birleştirme
  testleri:
  `Second_transaction_of_one_command_adds_its_changed_names_to_the_same_row`
  (gerçek Mongo; sabotaj: oku-varsa-dön davranışı korunur → ikinci adlar yok → kırmızı) ·
  `Aborted_second_transaction_leaves_only_the_first_names` (gerçek Mongo; sabotaj: birleştirme oturumsuz yazılır → geri alınan
  işlemin adları kalır → kırmızı) · `Merged_changed_names_over_100_fail_the_second_transaction` (gerçek Mongo; sabotaj: birleşik
  sınır denetimi kaldırılır → 101 adlı satır yazılır → kırmızı) · `Merged_changed_names_are_unique_and_ordinal_sorted` (gerçek
  Mongo; iki ayrı sabotaj: sıralama kaldırılır → kırmızı; tekilleştirme kaldırılır → yinelenen ad → kırmızı) ·
  `Merge_never_reopens_a_released_delivered_or_abandoned_row` (gerçek Mongo, teori; satır durumu olguları: `Pending` (V1 sahipsiz
  bırakma, `CentralAuditOutboxStore.cs:121-129`), `PendingV2`, `Delivered`, `Rejected`, `Abandoned`; sabotaj: durum süzgeci
  kaldırılır → satır değişir → kırmızı).
- **Geriye uyumluluk.** `ChangedFields` boşsa satır bugünkü gibi V1 (`AwaitingCommand` / `Pending`) ve aynı yük; eski `EnlistAsync(session, entityId, ct)`
  imzası durur.
- **SAP / Oracle.** SAP change documents (CDHDR / CDPOS) alan adı ile eski / yeni değeri alan düzeyinde tutar (genel bilgi,
  doğrulanmadı); bu tasarım sağlık verisi nedeniyle kasten daha dardır (yalnız ad).

### G-e — GUID olmayan nesne kimliği

- **Sorun.** `EntityId` her yerde `Guid?`: outbox (`CentralAuditOutboxRecord.cs:39`), bildirim (`ICentralAuditDeclaration.cs:21`),
  istek (`AuditAppendRequest.cs:16`), olay (`AuditEvent.cs:29`). `TenantId`, `ActorId`, `CorrelationId`, `EventId` de GUID.
  PVG taslak kimliği `pvg-draft-{guid:N}` (`PvgMongoIntakeDraftStore.cs:36`, `InMemoryPvgIntakeDraftRepository.cs:128`); belge
  GUID'i ayrıca "D" biçiminde tutar (`PvgIntakeDraftDocument.cs:14`). Yalnız okundu.
- **Tasarım — KARARLANDI (K-2, 2026-12-07).** Önek ayrılır: tam biçim `pvg-draft-<32 küçük hex>` eşleşirse
  `CentralAuditEntityKey.ParsePrefixedGuid(value, "pvg-draft-")` GUID'i `EntityId`'ye verir, tür `EntityType`'a
  (`SafetyCaseIntake`) yazılır. Platform şeması değişmez, serbest metin alanı açılmaz. Biçime uymayan kimlik `FormatException` ile
  reddedilir, mesaj girdiyi yankılamaz; **kayıt uydurulmaz** (`EntityId`'siz ya da tahmini kimlikli satır yazılmaz). Bilinen bedel:
  destek ekibi görünen kimliği (`pvg-draft-…`) GUID'e çevirir. Değerlendirilip bırakılan yol (ayrı `EntityKey` dize alanı) yalnız
  tarihçe içindir.
- **AC:** AC-18, AC-19.
- **Test (sabotaj).** `Prefixed_guid_maps_to_the_same_guid_in_D_and_N_form` · `Anything_but_prefix_plus_32_hex_is_refused`
  (girdiler: büyük harf, tireli GUID, fazladan karakter, `pvg-draft-Ahmet`; sabotaj: `Guid.TryParse` ile gevşek ayrıştırma →
  kırmızı) · `Refusal_message_does_not_echo_the_input` (sabotaj: mesaja değer eklenir → kırmızı).
- **Geriye uyumluluk.** Yalnız yeni statik yardımcı; mevcut kimse kullanmaz.
- **SAP / Oracle.** SAP CDHDR nesne anahtarını karakter alanında tutar (genel bilgi, doğrulanmadı); Oracle Fusion'ın nesne
  kimliği biçimi doğrulanmadı.

### G-f — Farmakovijilans kategorisi

- **Sorun.** `AuditCategory` 1–19, farmakovijilans yok (`AuditEnums.cs:3-35`); eşleme `CentralAuditPlatformValues.cs:11-33`.
  `IsKnown` (`:72-73`) üretim kodunda çağrılmaz, yalnız tüketici testlerinde (CRM, Inventory `CentralAuditDeclarationTests.cs`,
  Procurement `SupplierCentralAuditDeclarationTests.cs`); çalışma zamanı kapısı istemcidedir: bilinmeyen ad →
  `Rejected` (`PlatformCentralAuditClient.cs:54-61`). Platform eklemesi tanımsız sayıyı reddetmez (§8; ölçülmedi). Tüm dallarda
  `AuditEnums.cs`'in 15 sürümünde `= 20` ya da işlem `= 17` yok (2026-12-07 ölçümü) → çakışma görülmedi.
- **Tasarım.** `AuditCategory.Pharmacovigilance = 20` ve eşlemede aynı satır, **aynı değişiklikte**; isim kalıbı mevcut
  alan-adlı değerlere uyar (`Finance`, `Crm`). Platform `ValidateRequest`'e `Enum.IsDefined` (Category, Operation, Outcome,
  ActorType). `ICentralAuditRegulated` bildiriminde `IsKnown` gövdeden önce denetlenir — bu kısım işareti tanımlayan DL-2'de
  teslim edilir (AC-22), DL-6'nın Platform kısmı DL-1'den bağımsız kalır.
- **Saklama.** `AuditRetentionPolicySeed` her tanımlı kategoriye kendiliğinden `Default` saklama politikası ekler — süreler ve
  `AllowTenantOverride` genel seçeneklerden gelir (`AuditRetentionPolicySeed.cs:15-29`, `:38-55`; `AuditRetentionSeedOptions.cs:7-11`).
  Yani yeni kategori, farmakovijilansa özgü bir süre kararı **olmadan** genel süreyi ve kiracı geçersiz kılma iznini alır. K-14
  kararı (2026-12-08): ayrı, uzun saklama sınıfı; K-14 eki (2026-12-08): kiracı uzatabilir, kısaltamaz → tohum `MinimumRetentionDays = DefaultRetentionDays = yasal yıl` (TBD), `AllowTenantOverride = true`, `MaximumRetentionDays ≥ Minimum`; üst sınır değeri TBD (yılla birlikte belirlenir): genel üst sınır 2555 gün (`appsettings.json:82`, ~7 yıl) yasal yıldan küçükse politika `Validate`'te düşer (`AuditEventRetentionPolicy.cs:37-40`). Kiracı tercihi `AuditRetentionPolicyResolver.cs:39-45`'te yalnız `AllowTenantOverride = true` iken okunur ve `Math.Clamp(pref, Minimum, Maximum)` ile alt sınıra çekilir (sessiz, ret yok); yıl sayısı TBD (QA + ruhsat sorumlusu, kişi: TBD,
  audit-owner belirler; DL-6 başlamadan); kabul ölçütü AC-28. Not: AUD-001 §4.1 politikaların bugün `audit_events`'e uygulanmadığını ölçmüştür
  (`audit-trail-standard.md:130-131`) — politika yine de görünür ve düzenlenebilirdir.
- **AC:** AC-20, AC-21, AC-28, AC-40 (`Pharmacovigilance = 20` olguları) (AC-22 DL-2'de).
- **Test (sabotaj).** `The_pharmacovigilance_category_is_20` (iki tarafı ayrı ayrı sabitler; `The_finance_category_is_18` kalıbı;
  sabotaj: iki taraf birlikte 21 → kırmızı) · `The_platform_enum_mirror_matches_AuditEnums_cs` (mevcut) ·
  `Append_with_an_undefined_enum_number_is_rejected_400` (teori: Category, Operation, Outcome, ActorType için ayrı olgu; sabotaj:
  dördünden herhangi birinin `IsDefined` denetimi kaldırılır → o olgu kırmızı) ·
  `Pharmacovigilance_retention_allows_tenant_extension_never_shortening` (`PpmAuditRetentionPolicySeedMongoTests` kalıbı; olgular
  AC-28 (a)–(c); sabotaj: `Math.Clamp` kaldırılır ya da pakete yazılan yıldan farklı `Minimum` → kırmızı) ·
  `Regulated_declaration_with_unknown_category_refuses_before_the_body` (sabotaj: denetim kaldırılır → kırmızı).
- **Geriye uyumluluk.** Additive. `Enum.IsDefined` bugün tanımlı değer gönderen hiçbir tüketiciyi etkilemez; MDM / Auth eski
  kopyalarının gönderdiği değerler DL-6 DoR'da ölçülür (ölçülmedi).
- **SAP / Oracle.** SAP ve Oracle denetimi sabit bir kategori listesiyle değil, nesne sınıfı / iş nesnesi ile sınıflar (genel
  bilgi, doğrulanmadı).

## 17. Acceptance Criteria

- [ ] AC-1 (zorunlu) — DL-1: `Diten.BuildingBlocks.CentralAudit.Core` MediatR'a referans vermez; test `Core_assembly_does_not_reference_MediatR`.
- [ ] AC-2 (zorunlu) — DL-1: MediatR'sız bir host `AddCentralAuditCore<TScope>` + `ICentralAuditCommandRunner.RunAsync` ile başarılı işaretli işte tam bir outbox satırı bırakır, işlem içinde `EnlistAsync` çağrılırsa satır o işlemde yazılır; testler `Runner_body_enlisting_in_a_transaction_writes_the_row_in_that_transaction`, `AddCentralAuditCore_registers_no_pipeline_behavior`.
- [ ] AC-3 (zorunlu) — DL-1: `CentralAuditBehavior` yalnız koşucuyu çağırır; testler `Behavior_takes_only_the_runner_and_has_no_recorder_dependency`, `Runner_and_behavior_write_identical_rows_for_the_same_declaration`.
- [ ] AC-4 (zorunlu) — DL-1…DL-6: mevcut kütüphane testleri ve CRM, SupplyChain, Procurement, Inventory merkezi denetim testleri **değiştirilmeden** yeşil; dört servisin kaynak ve csproj'unda değişiklik yok (`git diff` ile gösterilir).
- [ ] AC-5 (zorunlu) — DL-1: gövde istisna atınca `Ambient` eski değerine döner; test `Runner_restores_ambient_when_the_body_throws`.
- [ ] AC-6 (zorunlu) — DL-2: `ICentralAuditRegulated` bildiriminde başarısız komut, geri alınan işlemin dışında tam bir `Failed` satırı bırakır ve Platform'a `Outcome = 2` gider; testler `Regulated_command_that_throws_leaves_one_failed_row_outside_the_aborted_transaction`, `Failed_row_is_sent_with_platform_outcome_2_and_denied_with_3`.
- [ ] AC-7 (zorunlu) — DL-2: işaretsiz bildirimde başarısız komut bugünkü gibi satır bırakmaz; test `Unregulated_command_that_fails_leaves_nothing_as_today` ve mevcut `A_failed_marked_command_leaves_nothing`.
- [ ] AC-8 (zorunlu) — DL-2: `Denied` yalnız bildirimin `ClassifyFailure`'ı `Denied` dönerse; neden kodu §12 biçiminde, istisna mesajı / yığın izi yok; testler `Denied_is_written_only_when_the_body_reports_it`, `Failure_reason_never_carries_exception_message_or_stack`.
- [ ] AC-9 (zorunlu) — DL-2: red satırı `PendingV2` durumuyla yazılır (satır durumu ölçülür; eski sürüm süzgeci test kodunda kopyalanmaz, §16 G-c); test `Refusal_row_is_written_with_PendingV2_status`. Okuma satırının durumu AC-36'dadır (DL-4).
- [ ] AC-10 (zorunlu) — DL-3: değişen alanlar yalnız ad olarak taşınır, değer alan API yoktur; test `Changed_fields_api_has_no_value_carrying_overload`.
- [ ] AC-11 (zorunlu) — DL-3: katalog dışı, biçim dışı ya da sınır üstü ad gövde çalışmadan reddedilir; testler `Changed_field_not_in_the_catalog_is_refused_before_the_body_runs`, `Changed_field_name_with_spaces_or_value_shape_is_refused`, `Changed_fields_are_capped_at_100_names_of_64_chars`.
- [ ] AC-12 (zorunlu) — DL-3: işlem içi satır adları aynı işlemde taşır ve Platform'da `Metadata["changedFields"]` olarak okunur; testler `Changed_names_survive_a_crash_between_commit_and_completion` (§16 G-d; sabotajlı) ve `CentralAuditAppendMongoTests` içinde yeni olgu.
- [ ] AC-13 (zorunlu) — DL-0: §22'deki tüm sahip kararları kapalıdır ve bu pakette kayıtlıdır (K-1, K-2, K-3 2026-12-07; K-4…K-16 ve K-16b 2026-12-08). Açık kalan tek konu K-14 saklama yılıdır (karar değil, TBD); kiracı uzatma sorusu K-14 ekiyle kapandı (2026-12-08: kiracı uzatabilir, kısaltamaz). Saklama yılı DL-6'nın kapısıdır ve AC-28'de ölçülür; diğer dilimleri bekletmez. K-16 dilim kapısı **değildir** (CT süreç kararı, sahip kararı değil): DL-4 farmakovijilans için K-1 ile başlar; K-16 yalnız okuma mekanizmasını İK-gizli / KVKK özel nitelikli tekil okumalara uygulamanın kapısıdır.
- [ ] AC-14 (zorunlu) — DL-4: `AuditOperation.Read = 17` Platform'da ve eşlemede aynı değişiklikte; test `The_platform_enum_mirror_matches_AuditEnums_cs`.
- [ ] AC-15 (zorunlu) — DL-4: sıra API'de zorlanır — veri yalnız `RecordReadAsync<T>`'nin dönüşüyle verilir ve bu görev satır eklemesi tamamlanmadan tamamlanmaz; `load` `null` döndürürse (bulunamadı / başka kiracı) hiçbir kayıt yazılmaz; testler `Read_record_is_written_before_the_caller_receives_data`, `Read_of_missing_or_foreign_entity_writes_no_record`.
- [ ] AC-16 (zorunlu) — DL-4: tekil okuma mekanizmasında kayıt yazılamazsa veri dönmez ve API'de en iyi çaba modu yoktur (sınıftan bağımsız); kullanım zorunluluğu farmakovijilans vakasının tekil açılışında K-1 (2026-12-07), İK-gizli / KVKK özel nitelikli tekil açılışta K-16 / K-16b kararıdır; bu AC yalnız mekanizmayı ölçer — farmakovijilans kullanımı MOD-0230 DL-5 kanıtıdır (§2 kapsam dışı), İK / KVKK kullanımı tüketici ekran paketlerinindir (§26); liste okumaları bu yüzeyi kullanmaz; testler `Sensitive_read_returns_no_data_when_its_record_cannot_be_written`, `Read_recorder_has_no_best_effort_mode`.
- [ ] AC-17 (zorunlu) — DL-4: okuma kaydı alan değeri taşımaz; `CentralAuditReadRequest`'te kiracı üyesi yoktur ve satır kiracısı `ICentralAuditScope.TenantId`'dir; testler `Read_record_carries_no_field_value`, `Read_request_has_no_tenant_member`, `Read_record_tenant_is_the_scope_tenant`.
- [ ] AC-18 (zorunlu) — DL-5: `pvg-draft-` + 32 hex biçimi aynı `Guid`'e eşlenir; test `Prefixed_guid_maps_to_the_same_guid_in_D_and_N_form`.
- [ ] AC-19 (zorunlu) — DL-5: başka her biçim reddedilir ve hata mesajı girdiyi yankılamaz; testler `Anything_but_prefix_plus_32_hex_is_refused`, `Refusal_message_does_not_echo_the_input`.
- [ ] AC-20 (zorunlu) — DL-6: `AuditCategory.Pharmacovigilance = 20` iki tarafta; test `The_pharmacovigilance_category_is_20`.
- [ ] AC-21 (zorunlu) — DL-6: Platform eklemesi tanımsız Category, Operation, Outcome ve ActorType sayısının **her birini** 400 ile reddeder; test `Append_with_an_undefined_enum_number_is_rejected_400` (dört olgulu teori; herhangi bir enumun denetimi kaldırılınca o olgu kırmızı).
- [ ] AC-22 (zorunlu) — DL-2: `ICentralAuditRegulated` bildiriminde bilinmeyen kategori / işlem adı gövdeden önce reddedilir; test `Regulated_declaration_with_unknown_category_refuses_before_the_body`.
- [ ] AC-23 (zorunlu) — DL-4 / DL-6: `AuditLog.Category.Pharmacovigilance` ve `AuditLog.Operation.Read` `AuditLogIndex.en.resx` ve `AuditLogIndex.tr.resx`'te var (§20). Bu ölçüt **yerelleştirmenin bittiğinin kanıtı değildir**: bu anahtarları okuyan kod bugün yok (§20); ekranda dile göre görünme K-13 kararı gereği ayrı MOD-0021 takibidir.
- [ ] AC-24 (zorunlu) — tüm dilimler: `dotnet test tests/architecture/TenantArchitecture.ArchitectureTests --filter AuditTrailStandard` yeşil ve `git diff --exit-code <taban>..HEAD -- tests/architecture/audit-ledger/` çıkış 0 (bu paket defterde hiçbir satır eklemez **ve silmez**; eklenen `+- ` de silinen `-- ` satırı da yakalanır).
- [ ] AC-25 (zorunlu) — DL-0 (E1, kod yok): K-10 kararı (2026-12-08, evet) için **okuma tahmini** (komut çıktısı değil) — `ICentralAuditCommandRunner` bugün repoda yoktur ve yazıcı izi üretim kodunda tanımsız `Tip.Metot` belirtecini reddeder (`AuditTrailStandardTests.cs:433-436`); DL-0 kaydı mimari testin koşucu çağrısını yol `b` yazıcı izi olarak tanımak için hangi değişikliği isteyeceğini kod okumasıyla tahmin eder ve "ölçülmedi" diye işaretler.
- [ ] AC-26 (zorunlu) — DL-2: işlem içi V2 satırı `AwaitingCommandV2` yazılır; onay onu `PendingV2`'ye, sahipsiz bırakma `PendingV2` + `ConfirmedByCommand = false`'a taşır, hiçbir yol `Pending`'e taşımaz; gerçek-Mongo testleri `Enlisted_v2_row_is_confirmed_to_PendingV2_never_Pending`, `Orphaned_v2_row_is_released_to_PendingV2_unconfirmed` (eski sürüm süzgeçleri test kodunda kopyalanıp ölçülmez; §16 G-c).
- [ ] AC-27 (zorunlu) — DL-2: `GetBacklogAsync` `PendingV2`'yi sayar ve en eski satırı iki durumdan alır, bekleyen V2 satırı sağlığı bugünkü eşikle `Degraded` yapar; geri dönüş sırası ve sorgusu §8 "Geri dönüş" maddesindedir (ayrı kılavuz yok); test `Backlog_counts_PendingV2_and_takes_the_oldest_of_both`.
- [ ] AC-28 (zorunlu) — DL-6: `Pharmacovigilance` kategorisinin `Default` saklama politikası genel tohum değerini değil K-14 kararını ve K-14 ekini kullanır: yasal yıl alt sınırdır, kiracı yalnız uzatabilir (tohum `MinimumRetentionDays = DefaultRetentionDays = yasal yıl` (TBD), `AllowTenantOverride = true`, `MaximumRetentionDays ≥ Minimum`; üst sınır değeri TBD (yılla birlikte belirlenir): genel üst sınır 2555 gün (`appsettings.json:82`, ~7 yıl) yasal yıldan küçükse politika `Validate`'te düşer (`AuditEventRetentionPolicy.cs:37-40`)). Yıl sayısı bugün TBD'dir (QA + ruhsat sorumlusu, kişi: TBD, audit-owner belirler); DL-6 başlamadan pakete (§22 K-14) yazılır ve test bu sabit değeri doğrular; değer yazılmadan DL-6 başlamaz, bu yüzden AC-28 yıl gelmeden ölçülmez ve kapanmaz. Gerçek-Mongo testi `Pharmacovigilance_retention_allows_tenant_extension_never_shortening`: (a) tohum `Minimum` = yasal yıl ve `AllowTenantOverride = true` (sabotaj: genel tohum ya da farklı yıl → kırmızı); (b) `Minimum` altındaki kiracı tercihi etkin süreyi `Minimum` altına düşürmez (resolver; sabotaj: `Math.Clamp` kaldırılır → kırmızı); (c) `Minimum` üstündeki tercih uygulanır (sabotaj: tercih yok sayılıp `Default` döner → kırmızı). Bu FU'nun sağladığı davranış "alt sınıra çekilir"dir, "reddedilir" değil (§22 K-14 CT çıkarımı, §26).
- [ ] AC-29 (zorunlu) — DL-4: `RequestType` boş okuma isteği `load` çağrılmadan reddedilir; `EventName` verilirse satırın `EventName` alanına yazılır ve istemci yükünde `Metadata["eventName"]` olarak Platform'a ulaşır; testler `Read_request_without_request_type_is_refused_before_load`, `Read_event_name_reaches_the_platform_payload` (sabotaj: istemci eşlemesinden `eventName` kaldırılır → kırmızı) ve `CentralAuditAppendMongoTests` içinde yeni olgu.
- [ ] AC-30 (zorunlu) — DL-1: `ICentralAuditOutboxStore` üye kümesi değişmez ve Core projesi yalnız kütüphane test projesine `InternalsVisibleTo` verir; CRM ve Inventory testleri değiştirilmeden derlenir; test `Outbox_store_interface_members_are_exactly_the_v1_set`.
- [ ] AC-31 (zorunlu) — DL-4: tekil okumanın kaydı yazılamazsa (mekanizma; farmakovijilans vaka açılışı K-1, İK-gizli / KVKK özel nitelikli tekil açılış K-16 / K-16b) `CentralAuditUnavailableException` atılır, mesajında kiracı / nesne kimliği / alan değeri yoktur ve `load`'un sonucu çağırana verilmez; test `Sensitive_read_returns_no_data_when_its_record_cannot_be_written`.
- [ ] AC-32 (zorunlu) — DL-2: `ICentralAuditRegulated` zorunlu `ClassifyFailure` üyesi taşır ve `CentralAuditFailureClass` döner (Abstractions); başarısız sonucu **koşucu** onunla sınıflar (MediatR ve MediatR'sız yol), `NotRecorded` dönen doğrulama yanıtı kayıt bırakmaz; testler `Regulated_validation_envelope_is_not_recorded_when_the_declaration_classifies_it_so`, `Runner_without_mediatr_classifies_failures_through_the_declaration`, `Regulated_marker_requires_a_failure_classifier`, `Failure_class_type_lives_in_abstractions`.
- [ ] AC-33 (zorunlu) — DL-2: `ICentralAuditEventName` taşıyan yazma bildiriminin olay adı satırın `EventName` alanına ve Platform yükünde `Metadata["eventName"]`'e ulaşır; `ICentralAuditDeclaration` değişmez; test `Write_event_name_reaches_the_platform_payload`.
- [ ] AC-34 (zorunlu) — DL-3: aynı komutun ikinci işlemi değişen adlarını aynı satıra birleştirir, geri alınan ikinci işlem yalnız ilk adları bırakır, birleşik liste tekil ve ordinal sıralıdır, 100'ü aşarsa o işlem başarısız olur, `Pending` (V1 sahipsiz bırakılmış) / `PendingV2` / `Delivered` / `Rejected` / `Abandoned` satır yeniden açılmaz (o işlem başarısız olur); gerçek-Mongo testleri `Second_transaction_of_one_command_adds_its_changed_names_to_the_same_row`, `Aborted_second_transaction_leaves_only_the_first_names`, `Merged_changed_names_over_100_fail_the_second_transaction`, `Merged_changed_names_are_unique_and_ordinal_sorted`, `Merge_never_reopens_a_released_delivered_or_abandoned_row` (hepsi sabotajlı, §16 G-d).
- [ ] AC-35 (zorunlu) — DL-2: yazma bildiriminin olay adı yalnız servisin `ICentralAuditEventCatalog` kümesindeyse kabul edilir, değilse gövde çalışmadan reddedilir; katalog kayıtlı değilse olay adı taşıyan her yazma reddedilir; teori testi `Event_name_not_in_the_service_catalog_is_refused` — olgular: (1) yazma, katalog dışı ad `pvg.case-intake.ahmet-yilmaz`; (2) katalog kayıtlı değil; sabotaj: `CentralAuditEventCatalogGuard` denetimi kaldırılır → iki olgu kırmızı. Okuma olguları (3) ve (4) DL-4'tedir: AC-37.
- [ ] AC-36 (zorunlu) — DL-4: okuma satırı `PendingV2` durumuyla yazılır (satır durumu ölçülür); test `Read_row_is_written_with_PendingV2_status` (sabotaj: `Pending` yazılır → kırmızı).
- [ ] AC-37 (zorunlu) — DL-4: okuma isteğinin `EventName`'i aynı katalog denetiminden geçer, katalog dışıysa `load` çağrılmadan reddedilir; katalog kayıtlı değilse olay adı taşıyan her okuma reddedilir; AC-35 teorisinin okuma olguları `Event_name_not_in_the_service_catalog_is_refused` — (3) okuma, katalog dışı olay adı → `load` sayacı 0; (4) okuma, katalog kayıtlı değil → reddedilir, `load` sayacı 0; sabotaj: `CentralAuditEventCatalogGuard` okuma yolunda atlanır → iki olgu kırmızı.
- [ ] AC-38 (zorunlu) — DL-1 (E2): her durumda DL-1'de, `AuditTrailStandardTests.cs` içinde koşucuyu (`ICentralAuditCommandRunner.RunAsync`) çağıran bellek içi `SourceType` fikstürüyle kapanır (kalıp `:940`; defter değişmez, AC-24, §6): mimari test o çağrıyı yol `b` yazıcı izi olarak tanır; sabotajlı test (sabotaj: tanıma kaldırılır ya da fikstürden koşucu çağrısı çıkarılır → yol `b` sayılmaz → kırmızı), test adı DL-1 DoR'da yazılır.
- [ ] AC-39 (zorunlu) — DL-2: işleme katılmadan başarı yok (F-8). `ICentralAuditRegulated` bildiriminde gövde başarılı döner ama `EnlistAsync` çağrılmamışsa koşucu başarı döndürmez (`CentralAuditNotEnlistedException`) ve işlem dışı `Failed` (`not-enlisted`) satırı yazar; `ICentralAuditRegulated` + `ICentralAuditOutsideTransaction` gövdeden önce reddedilir; `DeclareNoChange` + `EnlistAsync` birlikte reddedilir; işlem içi outbox yazımı başarısızsa işlem geri alınır, iş verisi ve sürüm değişmez, komut başarısız olur. Teori testi `Regulated_command_never_succeeds_without_enlisting` (MediatR ve MediatR'sız host; gerçek Mongo) — olgular: (1) işlemsiz başarı → istisna + `Failed` satırı; (2) işaret çakışması → gövde çalışmaz; (3) `DeclareNoChange` + `EnlistAsync` → istisna; (4) açık işlemde `DeclareNoChange` tek başına → başarı, satır yok; (5) işlem içi outbox yazımı sabotajla atılır → işlem geri alınır, veri ve sürüm önceki hâlinde; (6) işlemde olmayan oturumla `DeclareNoChange` → `CentralAuditNotEnlistedException` (neden kodu `not-enlisted`), başarı dönmez, satır yazılmaz; (7) `not-enlisted` kodu servis kataloğunda olmasa da satıra `not-enlisted` olarak yazılır. Sabotajlar (her biri ayrı): koşucudaki katılım denetimi kaldırılır → (1) kırmızı; `DeclareNoChange` + `EnlistAsync` karşılıklı dışlama denetimi kaldırılır → (3) kırmızı; işaret çakışma denetimi kaldırılır → (2) kırmızı; koşucu `DeclareNoChange`'i yok sayar (katılım yok sayar) → (4) kırmızı; `EnlistAsync` içindeki outbox yazım istisnası yutulur → işlem commit olur, (5) kırmızı; `IsInTransaction` denetimi kaldırılır → (6) kırmızı; kütüphane kodlarının katalog muafiyeti kaldırılır → (7) kırmızı.
- [ ] AC-40 (zorunlu) — DL-4 (`Read = 17` olguları) ve DL-6 (`Pharmacovigilance = 20` olguları; her dilim kendi olgularıyla kabul edilir, DL-4 DL-6'yı beklemez): dağıtım ve geri dönüşte kayıt kaybı yok (6d6f10db F-1). (a) Platform işçisi yeni değeri taşıyan iletiyi dead-letter yapmaz, `audit_events`'e yazar; dilim başına ayrı olgu: DL-4 olgusu `Outbox_mapper_accepts_read_operation` (`Operation = 17`; sabotaj: `Read` enumdan kaldırılır → dead-letter → kırmızı), DL-6 olgusu `Outbox_mapper_accepts_pharmacovigilance_category` (`Category = 20`; sabotaj: `Pharmacovigilance` enumdan kaldırılır → dead-letter → kırmızı); her dilim yalnız kendi olgusuyla kabul edilir. (b) Tüketici dağıtımından önce Platform sürümü hedef ortamda ölçülür (DL-4: yalnız `Operation = 17` → 2xx ve `audit_events`'te satır; DL-6: `Category = 20` → 2xx ve `audit_events`'te satır, ayrıca tanımsız enum reddi `Category = 99` → 400 — bu ret DL-6'da teslim edilir, DL-4 kabulüne girmez) ve çıktı dilim kabul kanıtına girer; ölçüm yoksa tüketici dağıtılmaz. (c) Platform geri dönüşü §8 "Dağıtım sırası" (2) kuralına uyar: yeni değer gönderen tüketici canlıyken Platform DL-4 / DL-6 öncesine dönmez; bu kural dilim kabul kanıtında işaretlenir. (d) Kütüphane geri dönüşü §8 "Geri dönüş" sırasıyla, `PendingV2` + `AwaitingCommandV2` = 0 ölçülmeden yapılmaz (AC-27).
- [ ] AC-41 (zorunlu) — DL-2: aynı `EventId` merkezde tek kayıttır. Aynı `EventId` ile iki kez (ardışık ve eşzamanlı) gönderilen red satırı (sonuç `Failed` ya da `Denied`) ve okuma satırı (işlem `Read`) `audit_events`'te tek kayıt bırakır; dayanak `AuditService.cs:70-78` (`EventId` → tekilleştirme anahtarı) ve Platform outbox `ux_audit_outbox_idempotency_key` tekil indeksi (`PlatformSchemaManifest.AccessGovernance.cs:118-120`); gerçek-Mongo testi `Same_event_id_sent_twice_leaves_one_central_record` (sabotaj: tekilleştirme anahtarı `EventId` yerine her seferinde yeni değer üretir → iki kayıt → kırmızı).
- [ ] AC-42 (zorunlu) — DL-2 / DL-4: `RequestType` ve `FailureReason` üzerinden değer sızıntısı yok (6d6f10db F-3). Neden kodu servisin `ICentralAuditEventCatalog.FailureReasons` kümesinde değilse satıra `invalid-reason` yazılır ve ham değer ne satıra ne loga girer; okuma isteğinin `RequestType`'ı `ReadRequestTypes` kümesinde değilse `load` çağrılmadan reddedilir ve mesaj değeri yankılamaz. Teori testi `Failure_reason_and_read_request_type_outside_the_catalog_never_reach_the_record` — olgular: neden kodu `hasta-ahmet-yilmaz`, `RequestType` `GetCase-12345678901`; sabotaj: katalog denetimi kaldırılır → ham değer satırda → kırmızı.

## 18. Test Expectations

- **Birim / sözleşme (kütüphane).** §16'daki her test adı; her biri için sabotaj uygulanır, kırmızı görülür, geri alınır
  (sabotaj kopyada; commit edilmez). Mevcut `CentralAuditBehaviorTests`, `CentralAuditDispatcherTests`,
  `CentralAuditOutboxInitializerTests` değiştirilmeden yeşil (olgu sayısı DL-1 DoR'da önce / sonra kaydedilir).
- **Gerçek Mongo.** Red satırının işlem dışı kalıcılığı, işlem içi değişen adların commit-sonrası çökmede korunması,
  `AwaitingCommandV2` onay / sahipsiz bırakma geçişleri, birikim sayımı, `PendingV2` süzgeci, saklama tohumu ve dizin kullanımı
  (`explain`) yerel replica set üzerinde; bellek içi sahte / atlama yok.
- **Platform.** `CentralAuditAppendMongoTests` yeni olgular (Failed / Denied / Read / changedFields; AC-41 `Same_event_id_sent_twice_leaves_one_central_record`); `AuditAppendUndefinedEnumTests`; `AuditOutboxNewEnumMappingTests` (AC-40 (a): DL-4 ve DL-6 için ayrı olgular).
- **Kütüphane, bu sürümde eklenen.** `CentralAuditEnlistmentTests` (AC-39, gerçek Mongo), `CentralAuditCatalogLeakTests` (AC-42).
- **Tüketiciler.** CRM, SupplyChain, Procurement, Inventory test takımları; derleme ve test sayıları önce / sonra karşılaştırılır.
- **Mimari.** AC-24; AC-25 (DL-0 okuma tahmini, komut çıktısı değil; K-10 kararı); AC-38 (DL-1, her durumda bellek içi `SourceType` fikstürüyle sabotajlı test, kalıp `AuditTrailStandardTests.cs:940`).
- **Çalıştırılmış kanıt (AUD-001 §8-(3)).** Bu FU'nun kendi komutu yoktur; dev ortamında bir örnek host (kütüphane testi değil)
  ile bir `Failed`, bir `Read` ve bir `changedFields` kaydı §8 sorgusuyla gösterilir, ortam adı yazılır. PVG'nin üç kaydı
  MOD-0230 DL-5'in kanıtıdır, bu paketin değil.
- **Kalite kapıları.** `git diff --check`, son satır, gizli anahtar taraması; Release derlemesi.

## 19. Audited Events

Bu paket **yazma komutu eklemez ve değiştirmez**: MediatR komutu, Platform komutu ya da HTTP ucu yoktur. Kütüphane ve Platform
ekleme yolu denetim altyapısının kendisidir. Aşağıdaki satırlar bilgi içindir; mimari ölçümüne girmezler.

| Komut | Olay adı | Nesne (tür) | Yol | Önceki/sonraki ya da değişen alanlar | İstisna sınıfı + gerekçe |
|---|---|---|---|---|---|
| (komut değil) `CentralAuditCommandRunner` red satırı yazımı | — | — | — | — | İ3 — tüketicinin komutunun denetim kaydını yazan altyapı işlemidir; denetlenmesi sonsuz döngüdür |
| (komut değil) `ICentralAuditReadRecorder.RecordReadAsync` | — | — | — | — | İ3 — tüketicinin okuma denetim kaydını yazan altyapı işlemidir; okumanın kendisi tüketicinin satırıdır |
| (komut değil) Platform `AuditService.AppendAsync` doğrulaması | — | — | — | — | İ3 — denetim kaydını kabul eden ya da reddeden ekleme yoludur; kendi kaydını yazamaz |

Kayda yazılmayan: istisna mesajı, yığın izi, istek gövdesi, alan değeri, `X-Internal-Api-Key`, kimlik biçimi bozuk girdinin kendisi.

## 20. Yerelleştirme

Platform modülü: **2 dil (en, tr)** (domain-config "Lokalizasyon"). Ölçülen durum (2026-12-07, metin taraması):

- Denetim ekranı kategori / işlem etiketini Platform lookup'tan alır: `PlatformAuditController.cs:57-60` →
  `/api/lookups/audit/{key}` → `PlatformLookupProvider.cs:169-186`; etiket `[Display]` özniteliği ya da enum adıdır
  (`PlatformLookupProvider.cs:523-528`). `AuditEnums.cs`'te `[Display]` yok → bugün **enum adı** görünür, dile göre değişmez.
- `AuditLogIndex.en.resx` / `.tr.resx` (195 anahtar her biri) `AuditLog.Category.*` için yalnız 1–12 ve 15'i (`:135-147`),
  `AuditLog.Operation.*` için 1–16'yı (`:148-163`), `AuditLog.Outcome.*` için `Succeeded/Failed/Denied/Skipped/Duplicate`'i
  (`:100-104`) taşır; 13, 14, 16–19 ve `Unconfirmed` yok. Bu anahtarları okuyan görünüm / JS / denetleyici metin taramasında
  **bulunamadı** (çalışma zamanında ölçülmedi).

Gereksinim: DL-4 `AuditLog.Operation.Read` (en "Read", tr "Görüntüleme"), DL-6 `AuditLog.Category.Pharmacovigilance` (en
"Pharmacovigilance", tr "Farmakovijilans") **iki dosyaya birlikte** eklenir. Ekranda yerelleştirilmiş görünmesi etiket
bağlantısı ister; bu mevcut bir boşluktur ve K-13 kararıyla ayrı MOD-0021 takibidir. Anahtarların resx'te bulunması (AC-23) bu yüzden **yerelleştirme bitti kanıtı sayılmaz**. Kiracı dilleri (7 dil) uygulanmaz: denetim ekranı Platform
yönetici kabuğundadır.

## 21. Risk Sınıfı

**HIGH (öneri).** Gerekçe: (1) GxP / 21 CFR Part 11 / EU Annex 11 kapsamlı denetim kaydının anlamını değiştirir;
(2) hasta güvenliği verisine (farmakovijilans vakası) erişimin izini tanımlar; (3) ortak kütüphane dört canlı tüketiciyi
(CRM, SupplyChain, Procurement, Inventory) ve gelecekteki her K4 servisini etkiler; (4) Platform ekleme doğrulamasını
sıkılaştırır (tanımsız enum reddi). CT-APR-01 gereği onaylayıcı listesinde `high: evet` olan ve paketi yazmamış biri onaylar.

## 22. Sahip Kararları

| # | Soru | Karar ve gerekçe | Dilim |
|---|---|---|---|
| K-1 | **KARAR VERİLDİ.** Soru: "Vaka açılışının denetim kaydı yazılamazsa vaka bilgisi gösterilmesin mi?" | **Karar: "Evet, gösterilmesin"** — sahip (audit-owner), 2026-12-07; kaynak: CT · Destek sohbeti aktarımı. **Sahibin sözü** yalnız soru + yanıttır: farmakovijilans **vaka açılışı**. **CT · Destek aktarım yorumu:** yalnız tekil okumalar, liste okumaları değil. **CT çıkarımı (karar değil):** kuralın AUD-001 §7'nin tüm tekil sınıfına (İK-gizli, KVKK özel nitelikli; `audit-trail-standard.md:251`) yayılması — K-16 ve K-16b ile karara bağlandı (2026-12-08). Bu karar paketin onayı değildir. | DL-4 |
| K-2 | **KARAR VERİLDİ.** Soru: "PVG vaka numarasının önekini (pvg-draft-) ayırıp yalnız GUID kısmını kaydetmeyi onaylıyor musunuz?" | **Karar: "Evet, onaylıyorum"** — sahip (audit-owner), 2026-12-07; kaynak: CT · Destek sohbeti aktarımı. Anlamı: tam biçim `pvg-draft-<GUID>` eşleşirse GUID `EntityId`'ye, tür `EntityType`'a; Platform şeması değişmez, serbest metin alanı açılmaz; biçime uymayan kimlik reddedilir, kayıt uydurulmaz. Bu karar paketin onayı değildir. | DL-5 |
| K-3 | **KARAR VERİLDİ.** Soru: "Ortak denetim kütüphanesi PVG'ye uyacak şekilde genişletilsin mi?" | **Karar: "Evet, genişletilsin"** — sahip (audit-owner), 2026-12-07; kaynak: CT · Destek sohbeti aktarımı. Anlamı: `Diten.BuildingBlocks.CentralAudit`, MediatR kullanmayan servisler için public açma / katılma / tamamlama yüzeyiyle genişler (DL-1, G-a); PVG MediatR'a geçmez. Ölçüm notu: MediatR'sız olduğu ölçülen tek servis PVG'dir (ManagementGovernance `Application.csproj` MediatR 12.3.0'a referans verir). Bu karar paketin onayı değildir. | DL-1 |
| K-4 | **KARAR VERİLDİ.** Soru (toplu, 8 teknik karar): "MOD-0021 ek paketindeki 8 teknik kararı önerildiği gibi onaylıyor musunuz?" Bu satırın konusu: Kapsam bölünsün mü (ör. a+c+d bir FU, b+e+f ayrı)? | **Karar: "Evet, hepsini onayla"** — sahip (audit-owner), 2026-12-08; kaynak: CT · Destek sohbeti aktarımı. Karar, önerilen metinle aynen: **Tek FU, bağımsız dilimler.** Üç eksik aynı outbox satırı şemasını değiştirir (`Outcome`, `ChangedFields`, `PendingV2`); tek tasarım incelemesi çift incelemeden güvenli. Dilimler ayrı WP ile teslim edilir. Bu karar paketin onayı değildir. | Tümü |
| K-5 | **KARAR VERİLDİ.** Soru: "Reddedilen/başarısız işlemlerin kaydı yalnız hassas (GxP) işlemlerde zorunlu olsun mu?" | **Karar: "Evet, yalnız hassas"** — sahip (audit-owner), 2026-12-08; kaynak: CT · Destek sohbeti aktarımı. **Sahibin sözü** yalnız soru + yanıttır. **CT · Destek aktarım yorumu:** GxP / K2 sınıfı (`ICentralAuditRegulated`) bildirimlerde `Failed` / `Denied` kaydı zorunlu, diğer bildirimlerde isteğe bağlı (işaret eklenmedikçe bugünkü davranış). **CT çıkarımı (karar değil):** doğrulama hatası kaydedilmez (dayanak parent pack kuralı `:649` ve matrisi `:659`); AUD-001 :118-119 böylece karşılanır; yetki katmanı reddi bu kararın dışındadır (K-15). Bu karar paketin onayı değildir. | DL-2 |
| K-6 | **KARAR VERİLDİ.** Soru (toplu, 8 teknik karar): "MOD-0021 ek paketindeki 8 teknik kararı önerildiği gibi onaylıyor musunuz?" Bu satırın konusu: Yeni kategori numarası ve adı? | **Karar: "Evet, hepsini onayla"** — sahip (audit-owner), 2026-12-08; kaynak: CT · Destek sohbeti aktarımı. Karar, önerilen metinle aynen: **`Pharmacovigilance = 20`; işlem `Read = 17`.** Tüm dallardaki 15 `AuditEnums.cs` sürümünün hiçbirinde 20 ya da işlem 17 yok (2026-12-07); ad kalıbı `Finance`, `Crm` ile tutarlı. Bu karar paketin onayı değildir. | DL-4, DL-6 |
| K-7 | **KARAR VERİLDİ.** Soru (toplu, 8 teknik karar): "MOD-0021 ek paketindeki 8 teknik kararı önerildiği gibi onaylıyor musunuz?" Bu satırın konusu: Taksonomi kodlarının önce/sonra **değerleri** de taşınsın mı (MOD-0230 istiyor)? | **Karar: "Evet, hepsini onayla"** — sahip (audit-owner), 2026-12-08; kaynak: CT · Destek sohbeti aktarımı. Karar, önerilen metinle aynen: **Bu FU'da hayır, yalnız adlar.** AUD-001 :114 adı ister; kod değerleri için alan başına izin listesi ayrı tasarım ister — gerekirse takip FU. PVG DL-5 o satırları ad düzeyinde karşılar ya da beklemelidir. Bu karar paketin onayı değildir. **K-7 eki (KARAR VERİLDİ, 2026-12-08):** Soru: "PVG'nin istediği izinli değerler (kod/kimlik, önce/sonra) ayrı küçük bir pakette mi gelsin?" → **"Evet, ayrı paket"** — sahip (audit-owner), kaynak: CT · Destek sohbeti aktarımı. FU03 kapsamı değişmez (yalnız adlar); takip §26. | DL-3 |
| K-8 | **KARAR VERİLDİ.** Soru (toplu, 8 teknik karar): "MOD-0021 ek paketindeki 8 teknik kararı önerildiği gibi onaylıyor musunuz?" Bu satırın konusu: Red nedeni ne kadar ayrıntılı? | **Karar: "Evet, hepsini onayla"** — sahip (audit-owner), 2026-12-08; kaynak: CT · Destek sohbeti aktarımı. Karar, önerilen metinle aynen: **Yalnız sınırlı neden kodu ya da istisna tür adı; mesaj yok.** Parent pack "exception type + safe message" diyor; mesajın güvenli olduğu kanıtlanamaz, sağlık verisi sızabilir. Bu karar paketin onayı değildir. | DL-2 |
| K-9 | **KARAR VERİLDİ.** Soru (toplu, 8 teknik karar): "MOD-0021 ek paketindeki 8 teknik kararı önerildiği gibi onaylıyor musunuz?" Bu satırın konusu: Platform tanımsız enum'u reddetsin ve önce mi dağıtılsın? | **Karar: "Evet, hepsini onayla"** — sahip (audit-owner), 2026-12-08; kaynak: CT · Destek sohbeti aktarımı. Karar, önerilen metinle aynen: **Evet, Platform önce.** Bugün tanımsız sayı kabul edilebilir (ölçülmedi); ret görünür bir `Rejected` satırı üretir, sessiz bozuk kayıt üretmez. Bu karar paketin onayı değildir. | DL-6 |
| K-10 | **KARAR VERİLDİ.** Soru (toplu, 8 teknik karar): "MOD-0021 ek paketindeki 8 teknik kararı önerildiği gibi onaylıyor musunuz?" Bu satırın konusu: Mimari testi MediatR'sız servisin koşucu çağrısını yol `b` izi sayacak mı? (CT) | **Karar: "Evet, hepsini onayla"** — sahip (audit-owner), 2026-12-08; kaynak: CT · Destek sohbeti aktarımı. Karar, önerilen metinle aynen: **Evet, yazıcı izi biçiminde (`ICentralAuditCommandRunner.RunAsync`).** Bugün işaret izi `IPipelineBehavior` kaydı arar (`AuditTrailStandardTests.cs:452-477`); yazıcı izinin Building.Blocks türünü tanıyıp tanımadığı ölçülmedi — DL-0 ölçer. [Güncelleme 2026-12-08: DL-0 okuma tahmini; ölçüm DL-1 AC-38.] Bu karar paketin onayı değildir. | DL-0, DL-1 |
| K-11 | **KARAR VERİLDİ (onaylayan düzeltildi 2026-12-08).** Soru: "MOD-0021 ek paketini [`bestepullukcu-alt`] mi onaylasın?" (soru ve yanıtta kişi adı login ile yazıldı) · önceki soru: "K-11'de onaylayan siz olun, PVG'nin beklediği ilk parça onaydan 3 hafta, tamamı 6 hafta sonra bitsin mi?" | **Karar: "Evet, [`bestepullukcu-alt`] onaylasın"** — sahip (audit-owner), 2026-12-08; kaynak: CT · Destek sohbeti aktarımı. Onaylayan login `bestepullukcu-alt` (`execution/approvals/approvers.tsv`: K2, `high: evet`); sahip ve karar verici audit-owner (değişmez). Gerekçe: paketin commit'leri `GMG-ERP` hesabıyla atıldığı için `GMG-ERP` yazardır (CT · Destek aktarımı; ölçüm 2026-12-08: origin/main'de `GMG-ERP` adıyla atılan birleştirme commit'leri bu paketin commit'leriyle aynı e-postayı taşır, ör. `91928c808`); HIGH riskli paketi yazmamış kişi onaylar (`module-pack-standard.md:516-517`); MOD-0230 emsali (`approvals.tsv`: yazar `GMG-ERP`, onaylayan `bestepullukcu-alt`). **Önceki karar (iz):** "Evet, böyle olsun" — sahip (audit-owner), 2026-12-08; onaylayıcı login `GMG-ERP` (K3, `high: evet`) — **düzeltildi 2026-12-08** (yerine `bestepullukcu-alt`); göreli hedefler geçerlidir (CT yorumu). **Sahibin sözü** (hedef): ilk parça onaydan 3 hafta, tamamı 6 hafta (tahmin, ölçüm değil). **CT · Destek aktarım yorumu:** "ilk parça" = DL-1; "tamamı" = DL-0…DL-6. **CT çıkarımı (karar değil):** DL-6, K-14 saklama yılı kararına bağlıdır; yıl gelmeden 6 hafta hedefi DL-6 için geçerli değildir. Künyede `target: TBD` kalır: onay günü bilinmeden takvim tarihi yazılmaz. Bu karar paketin onayı değildir. | Tümü |
| K-12 | **KARAR VERİLDİ.** Soru (toplu, 8 teknik karar): "MOD-0021 ek paketindeki 8 teknik kararı önerildiği gibi onaylıyor musunuz?" Bu satırın konusu: Değişen ad kataloğu nerede tutulsun? | **Karar: "Evet, hepsini onayla"** — sahip (audit-owner), 2026-12-08; kaynak: CT · Destek sohbeti aktarımı. Karar, önerilen metinle aynen: **Tüketici servisin kodunda, nesne türü başına.** Alanları servis bilir; Platform kayıt defteri servisler arası bağımlılık ve dağıtım sırası ekler. Bu karar paketin onayı değildir. | DL-3 |
| K-13 | **KARAR VERİLDİ.** Soru (toplu, 8 teknik karar): "MOD-0021 ek paketindeki 8 teknik kararı önerildiği gibi onaylıyor musunuz?" Bu satırın konusu: Denetim ekranı kategori / işlem etiketleri yerelleştirilsin mi, bu FU'da mı? | **Karar: "Evet, hepsini onayla"** — sahip (audit-owner), 2026-12-08; kaynak: CT · Destek sohbeti aktarımı. Karar, önerilen metinle aynen: **Ayrı MOD-0021 takibi; bu FU yalnız anahtarları ekler.** Eksik 6 kategori + `Unconfirmed` mevcut boşluktur; iki yeni değeri bağlayıp diğerlerini bırakmak tutarsız olur. Bu karar paketin onayı değildir. | DL-4, DL-6 |
| K-14 | **KARAR VERİLDİ.** Soru: "PV kayıtları ayrı ve uzun süre saklansın, kiracı bu süreyi kısaltamasın mı?" | **Karar: "Evet, böyle olsun"** — sahip (audit-owner), 2026-12-08; kaynak: CT · Destek sohbeti aktarımı. **Sahibin sözü** yalnız soru + yanıttır. **CT · Destek aktarım yorumu:** farmakovijilans kategorisi genel tohum değerini kullanmaz; ayrı, uzun saklama sınıfı ve `AllowTenantOverride = false` [düzeltildi 2026-12-08, K-14 eki: `AllowTenantOverride = true`, alt sınır = yasal yıl] (genel değer `true`, `appsettings.json:84`; tohum yeni kategoriye genel süreleri kendiliğinden verirdi, `AuditRetentionPolicySeed.cs:15-29`); **yıl sayısı karar değildir: TBD** — sahibi QA + ruhsat sorumlusu (kişi: TBD, audit-owner belirler). Bilgi notu: AB PV kuralı ruhsat süresi boyunca ve sonrasında en az 10 yıl (CT · Destek aktarımı, doğrulanmadı). **CT çıkarımı (karar değil):** yıl DL-6 başlamadan pakete yazılır, yazılmadan DL-6 başlamaz (AC-28). **K-14 eki — KARAR VERİLDİ** (açık soru kapandı). Soru: "PV kayıtlarının saklama süresini kiracı uzatabilsin mi?" — **Karar: "Evet, uzatabilsin"** — sahip (audit-owner), 2026-12-08; kaynak: CT · Destek sohbeti aktarımı; önceki "kiracı süreyi kısaltamasın" aynen geçerli. **Sahibin sözü** yalnız soru + yanıttır. **CT · Destek aktarım yorumu:** yasal süre alt sınırdır; kiracı yalnız uzatabilir; alt sınırın altındaki değer kabul edilmez; yıl sayısı TBD (değişmez). **CT çıkarımı (karar değil):** tohum `MinimumRetentionDays = DefaultRetentionDays = yasal yıl` (TBD), `AllowTenantOverride = true`, `MaximumRetentionDays ≥ Minimum`; üst sınır değeri TBD (yılla birlikte belirlenir): genel üst sınır 2555 gün (`appsettings.json:82`, ~7 yıl) yasal yıldan küçükse politika `Validate`'te düşer (`AuditEventRetentionPolicy.cs:37-40`). Kiracı tercihi `AuditRetentionPolicyResolver.cs:39-45`'te `Math.Clamp` ile alt sınıra çekilir (sessiz, ret yok) — bu FU'nun sağladığı davranış budur. Ölçüm: tercih yazan komut / API yok; depo düzeyinde `TenantAuditPreferenceRepository.UpsertAsync` var (`TenantAuditPreferenceRepository.cs:37-54`), `ValidateAgainst` ile alt sınırın altını **reddeder** (`TenantAuditPreference.cs:48-51`) ama üretimde çağıranı yok (yalnız test sahtesi `AuditApplicationCoreTests.cs:469`). Komut / API eklenirse bu yoldan geçmesi takiptir (§26). Bu karar paketin onayı değildir. | DL-6 |
| K-15 | **KARAR VERİLDİ.** Soru: "Yetki katmanında reddedilen erişimlerin kaydı ayrı bir sonraki pakete kalsın mı?" | **Karar: "Evet, ayrı paket"** — sahip (audit-owner), 2026-12-08; kaynak: CT · Destek sohbeti aktarımı. **Sahibin sözü** yalnız soru + yanıttır. **CT · Destek aktarım yorumu:** yetki katmanındaki red (`[HasPermission]` süzgeci / işlem öncesi 403) kaydı FU03 dışıdır; ayrı sonraki FU'dur, kimliği ve sahibi o paket açılırken belirlenir (kimlik uydurulmadı). **CT çıkarımı (karar değil):** gövde içinde verilen hassas redler K-5 ile FU03 DL-2'dedir. Gerekçe: davranış pipeline'ın en içindedir (`CentralAuditBehavior.cs:15-16`), dış red ona ulaşmaz; yetki katmanına kayıt bağlamak her servisin güvenlik yüzeyine dokunur ve ayrı güvenlik incelemesi ister. Bu karar paketin onayı değildir. | DL-2 |
| K-16 | **KARAR VERİLDİ.** Soru: "İK gizli verisi ve KVKK özel nitelikli veri tek tek açılınca da PV'deki gibi kayıt tutulsun mu?" | **Karar: "Evet, aynı kural"** — sahip (audit-owner), 2026-12-08; kaynak: CT · Destek sohbeti aktarımı. **Sahibin sözü** yalnız soru + yanıttır. **CT · Destek aktarım yorumu:** yalnız tekil açılış `ICentralAuditReadRecorder` ile kaydedilir; liste görünümleri kaydedilmez. **CT çıkarımı (karar değil):** dayanak AUD-001 §7 (üç sınıf aynı satırda, `audit-trail-standard.md:251`); bu FU yalnız mekanizmayı ölçer; farmakovijilans kullanımı MOD-0230 DL-5 kanıtıdır (§2 kapsam dışı); İK / KVKK ekranlarına uygulanması takiptir (§26). Kayıt yazılamazsa davranış K-16b'dedir. Bu karar paketin onayı değildir. | Dilim kapısı değil (CT süreç kararı, sahip kararı değil): DL-4 farmakovijilans için K-1 ile başlar; K-16 başka tekil sınıflara uygulamanın kapısıdır (K-16 2026-12-08'de kararlandı) |
| K-16b | **KARAR VERİLDİ.** Soru: "İK gizli ya da KVKK özel veride okuma kaydı yazılamazsa veri gösterilmesin mi?" | **Karar: "Evet, gösterilmesin"** — sahip (audit-owner), 2026-12-08; kaynak: CT · Destek sohbeti aktarımı. Anlamı: kapalı-başarısız, K-1 ile aynı: kayıt yazılamazsa veri dönmez (`CentralAuditUnavailableException`). Bu karar paketin onayı değildir. | DL-4 (K-16 ile aynı not: dilim kapısı değil; DL-4 farmakovijilans için K-1 ile başlar) |

## 23. Önerilen Kural Metni Değişikliği — sahip onayı gerekir, bu paket yazmaz

`.antigravity/**` korunan yoldur. Aşağıdakiler yalnız **önerilir**; onaylanırsa ayrı bir iş `sync_adapters.py` ile yazar.

1. `audit-trail-standard.md:191-197` (K4): "O paket gelene kadar bu on serviste yeni yazma komutu = engelli" →
   "K4 paketi `main`'dedir (BL-501; tüketiciler CRM, SupplyChain, Procurement, Inventory). Bu on serviste yeni yazma komutu
   yalnız ortak iletici üzerinden denetlenir: MediatR kullanan serviste `AddCentralAudit` + `ICentralAuditDeclaration`,
   MediatR kullanmayan serviste (MOD-0021-FU03 DL-1 sonrası) `AddCentralAuditCore` + `ICentralAuditCommandRunner`. Kopya yasağı aynen."
   Aynı değişiklik `audit-trail-standard.md:173` ve `module-pack-standard.md:378` için.
2. `audit-trail-standard.md:150` (K2 durum hücresi): "Bugün hiçbir yol bunu teslim etmiyor" → "Platform dışı servislerde
   ortak iletici + `CentralAuditTransaction.EnlistAsync` (aynı Mongo işlemi) bunu teslim eder (BL-501, Inventory ölçümü);
   Platform içi yol hâlâ K1'e bağlıdır." §4.4 tablosu (`:158-162`) aynı biçimde.
3. `audit-trail-standard.md:251` (okuma denetimi "yok") → FU03 DL-4 kabul edilince: "ortak iletici okuma kaydı yolu var
   (`ICentralAuditReadRecorder`, MOD-0021-FU03); yazılamazsa veri dönmez; farmakovijilans vakasının tekil açılışında zorunlu (K-1, 2026-12-07), İK-gizli / KVKK özel nitelikli tekil açılışta da zorunlu (K-16, K-16b, 2026-12-08; uygulanması tüketici ekran paketlerinde, her paket okuma satırını Audited Events'e yazar); liste görünümleri kaydedilmez; ilk tüketici MOD-0230." ve §9 tablosunda
   "§7 Okuma denetimi — Hiçbir test" satırına kütüphane testlerinin adı.
4. `audit-trail-standard.md:118-119` sonrasına: "Ortak iletici yolunda red kaydı K2 sınıfı bildirimlerde zorunludur
   (`ICentralAuditRegulated`), iş işleminin dışında yazılır; doğrulama hatası kaydedilmez." (K-5 kararı 2026-12-08 + CT yorumu: `ICentralAuditRegulated` eşlemesi ve iş işleminin dışında yazılması + CT çıkarımı: doğrulama hatası kısmı.)

## 24. Ready-for-dev Checklist

- [x] DCP-002 ön kontrolü `OK MOD-0021-FU03` (parent MOD-0021), 2026-12-07.
- [x] Çalışma ağacında ve ilk 400 dal referansında `MOD-0021-FU03` geçmiyor (2026-12-07; 1041 referansın tamamı taranmadı).
- [x] Backend + dil kaynağı; `shell: none`, `golden_reference: none`, `form_field_count: 0`.
- [x] Kapsam dışı (PVG kodu, MOD-0230 DL-5, K2 borcu) yazıldı.
- [x] K-1 kararlandı (2026-12-07, farmakovijilans vakasının tekil açılışı kapalı-başarısız; liste okumaları kapsam dışı; İK-gizli / KVKK özel nitelikli tekil açılış K-16 / K-16b, 2026-12-08).
- [x] K-3 kararlandı (2026-12-07, ortak kütüphane MediatR'sız yüzeyle genişler; PVG MediatR'a geçmez).
- [x] K-2 kararlandı (2026-12-07, `pvg-draft-` öneki ayrılır, GUID `EntityId`'ye; biçim dışı kimlik reddedilir).
- [x] Kalan sahip kararları (K-4 … K-16, K-16b) kapandı (2026-12-08, AC-13).
- [ ] K-14 saklama yılı (TBD; QA + ruhsat sorumlusu, kişi: TBD, audit-owner belirler) — DL-6 kapısı (AC-28).
- [x] K-10 kararlandı (2026-12-08, evet).
- [ ] DL-0 okuma tahmini (K-10 yazıcı izi, AC-25); ölçüm DL-1 AC-38.
- [ ] Repo Scope dondu (Phase 1.5).
- [ ] Bağımsız inceleme (CT-APR-02) `UYGUN`.
- [ ] Onay satırı (CT-APR-01), HIGH risk onaylayıcısı `bestepullukcu-alt` (K-11, düzeltildi 2026-12-08).
- [ ] Onay günü künyede `target` takvim tarihi olarak yazılır (K-11 göreli hedeflerden).
- [ ] Registry satırı yazıldı.

## 25. Implementation Notes

- Bütün satır numaraları `origin/main` 971652cb7 üzerinde 2026-12-07 okumasıdır; CT'nin ölçtüğü olgular yeniden okundu.
  Farklar: `CentralAuditOutboxRecord` sınıfı `:13-70` (özellikler `:17-67`); `CentralAuditTransaction` statik sınıfı `:26-32`,
  yöntem `:28-31`; tüketiciler csproj taramasında CRM, SupplyChain, Procurement, Inventory (+ Platform test projesi) — MDM bu
  kütüphaneyi kullanmıyor, kendi eski kopyası var (`PlatformCentralAuditClient.cs:27-28`).
- `IsKnown` (`CentralAuditPlatformValues.cs:72-73`) üretim kodunda çağrılmıyor; yalnız tüketici testlerinde (CRM, Inventory,
  Procurement). Çalışma zamanındaki
  kapı istemcinin `TryGetValue` denetimidir (`PlatformCentralAuditClient.cs:54-61`) ve **göndermede** çalışır, komutta değil.
- Outbox `NextAttemptAtUtc` / `CreatedAtUtc` `DateTime` + UTC serileştiricidir (`CentralAuditOutboxStore.cs:213-227`); FU02'nin
  `DateTimeOffset` dizi sorunu bu koleksiyonda yoktur.
- Platform eklemesinde tanımsız enum sayısının kabul edildiği **kod okumasıdır**; JSON bağlayıcısının davranışı çalıştırılarak
  ölçülmedi (DL-6 DoR).
- Karar turu incelemesi (818e57dbb, ipucusuz): KOŞULLU — 1 YÜKSEK (onaylayan = yazar), 3 ORTA, 2 DÜŞÜK; bu turda kapatıldı
  (K-11 onaylayan `bestepullukcu-alt`; AC-25 DL-0 okuma tahmini; ölçüm DL-1 AC-38; K-16 kullanımı bu FU'da ölçülmez, §26 takip; K-5 / K-11 /
  K-14 / K-16 sahip sözü – aktarım yorumu – CT çıkarımı ayrıldı; DL-6 hedef notu; target takvim maddesi).
- Kararlar turu (2026-12-08): K-4…K-16 ve yeni K-16b kararlandı (kaynak CT · Destek sohbeti aktarımı); seçenek / öneri
  dili karara çevrildi; AC-13 "tüm kararlar kapalı"; AC-25 zorunlu (K-10); AC-28 yıl sayısı gelene kadar DL-6 kapısı. Tasarım
  kararın ötesine değiştirilmedi. Revizyon 5 (mekanik): AC / test atıfları, AC-37 olgu (4), birleştirme testleri G-d'ye.
- Revizyon 4 (tutarlılık): okuma kapsamı her yerde K-1 (farmakovijilans vaka açılışı) / K-16 (diğer tekil sınıflar) diye ayrıldı;
  K-16 dilim kapısından çıkarıldı (CT kararı); okuma parçaları DL-4'e ait AC-36 / AC-37'ye taşındı; Abstractions dosyaları ve
  katalog denetimi dosyası Repo Scope'a eklendi; birleştirme testi olguları genişledi.
- Revizyon 3 (doğrulama KOŞULLU): K-2 kararlandı; K-1 satırında sahip sözü ile CT yorumu / çıkarımı ayrıldı, yayılma K-16'ya
  açıldı; okuma isteğinden `Policy` kaldırıldı; başarısızlık sınıflandırması koşucuya taşındı (`CentralAuditFailureClass`,
  Abstractions); birleştirme oku-birleştir-sırala-`$set` ve durum süzgeçli; olay adı kataloğu (AC-35); AC-9 satır durumu testine
  dayandı.
- Revizyon 2 (doğrulama incelemesi KOŞULLU, 8 bulgu + iki sahip kararı): K-1 ve K-3 kararlandı (2026-12-07, kaynak CT · Destek
  sohbeti aktarımı); okuma yüzeyinden en iyi çaba modu kaldırıldı; olay adı alanı (`EventName`, `ICentralAuditEventName`);
  çok işlemli komutta ad birleştirme; geri dönüş sırası; doğrulama yanıtının sınıflandırılması bildirime verildi
  (`ClassifyFailure`); eski sürüm süzgecini kopya ile ölçen test kaldırıldı; saklama koşulu `AllowTenantOverride`'ı da kapsar;
  PVG DL-5 iddiası düzeltildi. `target: TBD` CT tarafından konmuştur.
- Revizyon 1 (bağımsız inceleme KOŞULLU, 13 bulgu): işlem içi V2 yolu (`AwaitingCommandV2`), birikim sayımı ve geri dönüş
  kuralı, okuma isteğinde `RequestType` / `EventName`, saklama kararı K-14, yetki katmanı reddi K-15, dilim bağımlılıkları,
  K-3 gerekçesi (ManagementGovernance MediatR kullanıyor), "sağlık `Degraded`" iddialarının mekanizmasız olanları kaldırıldı,
  AC-15 / AC-17 / AC-21 / AC-24 ölçülebilir yapıldı, DL-3 sabotajı commit-sonrası çökme senaryosuna çevrildi, arayüz uyumu ve
  `InternalsVisibleTo` yazıldı, başka kiracı = bulunamadı = kayıt yok, satır numaraları düzeltildi. Hepsi kaynakta yeniden ölçüldü.
- PVG kaynakları yalnız okundu: `PvgMongoIntakeDraftStore.cs:36`, `InMemoryPvgIntakeDraftRepository.cs:128`,
  `PvgIntakeDraftDocument.cs:14`; csproj'larda MediatR yok. PVG yerel taslağı (DRAFT-02) bu makinede yok; incelenmedi.
- MOD-0230 bağlamı: "Audited Events" `:2412`, OD-PVG-9 `:726`, AC-11 `:2540`, AC-18 `:2547`, DL-5 satırı `:3176`.
- Plan hizalaması: bu FU'nun plan satırı bana verilmedi (plan dosyası depoda değil) → dilim tablosunda `plan satırı yok`.

## 26. Follow-up Items

- PVG DL-5 karşılaştırması (2026-12-08, CT · Destek aktarımı): K-7 kapsamı (PVG AC-33) K-7 ekiyle ayrı FU'ya gitti (aşağıda); K-14 yılının sahibini kimin belirleyeceği sahibe soruluyor — bu pakette öneri yok. `PVG-MOD0230-AuditEvent-v1` sözleşmesini PVG yazar; MOD-0021 yalnız inceler.
- Registry: `MOD-0021-FU03 | Central Audit Forwarder Extensions | central-audit-forwarder-extensions | Follow-up | draft` —
  onay işinde yazılır.
- K-13 kararı (ayrı MOD-0021 takibi): denetim ekranı kategori / işlem / sonuç etiketlerinin en + tr gösterimi (mevcut 6 kategori + `Unconfirmed` boşluğu).
- K-7 eki gereği (2026-12-08, "Evet, ayrı paket"; FU03 yalnız adlar): **ayrı küçük FU** — izinli kod / kimlik değerleri ve seçili alanlarda önce / sonra değerleri. Ön koşul: PVG değerini istediği alanları tek tek listeler. Serbest metin ve sağlık verisi bu listeye giremez (AUD-001 `audit-trail-standard.md:112-116`). Sahip: audit-owner (Ali). Kimlik (MOD numarası) açılırken DCP-002 ön kontrolü koşulur.
- MediatR sorguları için okuma işareti (pipeline üzerinden `RecordReadAsync`).
- MDM / Auth eski kopyalarının ortak ileticiye taşınması (FU-BL501-MIGRATE) — ayrı.
- Yazma hatası sayacı: `TryAsync` (`CentralAuditRecorder.cs:198-215`) yalnız loglar; tamamlama / red
  yazımının başarısızlığını sağlık denetimine yansıtan süreç içi sayaç ayrı iş (bu FU iddia etmez). Tekil hassas okumada
  yazılamayan kayıt zaten veri döndürmez (mekanizma; K-1, K-16 / K-16b); sayaç yalnız tamamlama ve red yazımları içindir.
- K-16 / K-16b'nin İK ve KVKK tekil açılış ekranlarına uygulanması — sahibi: ilgili modül sahipleri (kişi TBD, audit-owner
  belirler); her yeni ekran paketi okuma satırını Audited Events'e yazar (AUD-001 §7).
- K-14 eki (CT çıkarımı, sahibi audit-owner): kiracı saklama tercihini yazan komut / API eklenirse alt sınırın altını reddetmelidir —
  depo `UpsertAsync` → `ValidateAgainst` bunu bugün yapar (`TenantAuditPreference.cs:48-51`), yeni yol onu atlamamalıdır.
- K-15 kararı (2026-12-08): yetki katmanı reddinin (`[HasPermission]` / işlem öncesi 403, `Denied`) merkezi kaydı — ayrı sonraki,
  güvenlik-incelemeli FU; kimliği ve sahibi açılırken belirlenir (kimlik uydurulmadı).
- §23 kural metni önerisi — sahip onayıyla ayrı iş.
- Kabul koşulları (r5) — her biri bir sonraki onay öncesi dar kontrolle doğrulanır (satırlar düzeltme turundan sonraki hâl): B-1
  G-b AC satırı AC-36 / AC-37 (:432) ve G-b okuma katalog olguları (:443-445); B-2 AC-37 olgu (4) (:620, G-b :444-445); B-3 G-c
  teori metni AC-35 ile aynı (:488-490, AC-35 :618); B-4 G-c AC satırı AC-35 (:469), G-d AC satırı AC-34 (:509), birleştirme
  testleri G-c'den G-d'ye (:516-526), AC-34 durum kümesi `Rejected` dahil (:617).
- Kabul koşulları (son doğrulama, 2026-12-08) — yeniden inceleme yapılmadı; bir sonraki onay öncesi dar kontrolle doğrulanır:
  (1) AC-38 ölçümü bellek içi `SourceType` fikstürüyle (§5 :184-186, AC-38 :621, §18 :633); (2) yazıcı izi hayalet reddi
  `AuditTrailStandardTests.cs:433-436` (:185, AC-25 :608); (3) "DL-0 okuma tahmini; ölçüm DL-1 AC-38" (:213, K-10 :689, :728,
  :749, DL-0 satırı :808); (4) iki açık konu, K-14 yılı ve kiracı uzatma sorusu (künye :24-25, AC-13 :596; sonra K-14 ekiyle uzatma sorusu kapandı, tek açık konu K-14 yılı); (5) G-a AC-38 (:398),
  K-11 CT yorumu etiketi ve aynı e-posta ölçümü (:690), K-16 "CT süreç kararı, sahip kararı değil" (:695, AC-13 :596).

## Teslim dilimleri

| dilim | ad | kapsadığı bölümler | gerekli kanıt seviyesi | plan yetenek kimliği | plan MVP |
|---|---|---|---|---|---|
| DL-0 | karar ve okuma kapısı (kod yok) (kapsam ayrıntısı: §22, K-10 okuma tahmini (ölçüm DL-1 AC-38), §5 dondurma, AC-13, AC-25) | Sahip Kararları, Repo Scope, Acceptance Criteria | E1 | plan satırı yok | plan satırı yok |
| DL-1 | çekirdek: MediatR'sız koşucu + ince MediatR bağdaştırıcısı (G-a) — hedef onay + 3 hafta (K-11; tahmin, ölçüm değil) (kapsam ayrıntısı: §3, §8 (arayüz uyumu, iç erişim), §10, §16 G-a, AC-1…AC-5, AC-24, AC-30, AC-38) | Owned Objects, Runtime Constraints, Backend File Convention, G-a — MediatR'sız servis için public yüzey, Acceptance Criteria | E2 | plan satırı yok | plan satırı yok |
| DL-2 | V2 satır altyapısı (`PendingV2`, `AwaitingCommandV2`, gönderici, birikim) + red kaydı Failed / Denied + olay adı (G-c) (kapsam ayrıntısı: §4, §8, §14, §16 G-c, AC-6…AC-9, AC-22, AC-26, AC-27, AC-32, AC-33, AC-35 (yazma ve kayıtsız katalog olguları), AC-39, AC-41, AC-42) | Entity Fields, Runtime Constraints, Authorization Convention, G-c — Reddedilen / başarısız komut kaydı (Failed / Denied), Acceptance Criteria | E4 | plan satırı yok | plan satırı yok |
| DL-3 | değişen alan adları (G-d) — DL-1 + DL-2'ye dayanır (kapsam ayrıntısı: §4, §8 (çok işlemli komut), §12, §16 G-d, AC-10…AC-12, AC-34) | Entity Fields, Runtime Constraints, Validation Rules, G-d — Değişen alan adları, Acceptance Criteria | E4 | plan satırı yok | plan satırı yok |
| DL-4 | okuma işlemi ve okuma kaydı (G-b) + `AuditLog.Operation.Read` — DL-1 + DL-2'ye dayanır (kapsam ayrıntısı: §16 G-b, §20, AC-14…AC-17, AC-23, AC-29, AC-31, AC-36, AC-37, AC-40 (Read = 17 olguları), AC-42 (okuma olgusu)) | G-b — Okuma (Read) işlemi ve teslim modeli, Yerelleştirme, Acceptance Criteria | E4 | plan satırı yok | plan satırı yok |
| DL-5 | GUID olmayan kimlik eşleme (G-e) — DL-1'den bağımsız (kapsam ayrıntısı: §16 G-e, AC-18, AC-19) | G-e — GUID olmayan nesne kimliği, Acceptance Criteria | E2 | plan satırı yok | plan satırı yok |
| DL-6 | farmakovijilans kategorisi + tanımsız enum reddi + saklama tohumu (G-f) — DL-1'den bağımsız; başlama kapısı: K-14 saklama yılı pakette yazılı (kapsam ayrıntısı: §16 G-f, §20, AC-20, AC-21, AC-23, AC-28, AC-40 (Pharmacovigilance = 20 olguları)) | G-f — Farmakovijilans kategorisi, Yerelleştirme, Acceptance Criteria | E4 | plan satırı yok | plan satırı yok |

Göreli hedefler (K-11 kararı, 2026-12-08; tahmin, ölçüm değil): DL-1 = onay + 3 hafta; DL-0…DL-6 tamamı = onay + 6 hafta.
DL-6, K-14 saklama yılı kararına bağlıdır; yıl gelmeden 6 hafta hedefi DL-6 için geçerli değildir.
Künyede `target: TBD` kalır (onay günü bilinmeden takvim tarihi yazılmaz).

Bağımlılıklar: DL-2 → DL-1; DL-3 → DL-1 + DL-2 (V2 durumları, gönderici); DL-4 → DL-1 + DL-2 (`PendingV2`, gönderici);
DL-5 bağımsız; DL-6 bağımsız (AC-22 işaretin sahibi DL-2'dedir). DL-4 ve DL-6'nın Platform kısmı tüketicilerden önce
dağıtılır (§8).

**PVG DL-5'i hangi dilim açar.** MOD-0230 DL-5'in yazma satırları (create / update / triage / route; olay adları
`pvg.case-intake.*`, MOD-0230 pack `:2431-2434`) DL-1 + DL-2 (olay adı alanı `ICentralAuditEventName`, AC-33) + DL-3 + DL-5 +
DL-6 ister; gövde içi "denial / failure events" (MOD-0230 pack `:1262`) DL-2 ister; tekil okuma (AC-18 MOD-0230) DL-4 ister.
Yani PVG DL-5'in bu pakete düşen kısmı **DL-1…DL-6 kabul edildiğinde** açılır. **Bu paketin dışında kalan:** yetki katmanındaki red
kayıtları (K-15 kararı, ayrı sonraki FU) ve kod değerli önce/sonra (K-7 kararı, yalnız adlar) — buna ek olarak `PVG-MOD0230-AuditEvent-v1` imzası ve MOD-0230 DL-10 gerekir
(bu paketin dışında). K-7 kararı gereği MOD-0230'un taksonomi kodu önce/sonra istekleri bu FU'da yalnız ad düzeyinde karşılanır.

> Module pack `draft` olarak hazır. Lütfen inceleyip gerekli alan/scope düzeltmelerini yapın. Geliştirme için status
> `approved` veya `ready-for-dev` olmalıdır; sonra `@orchestrator {module-pack}` çağrılır.
> Golden Reference uygulanmadı: backend + dil kaynağı paketi, DataTable / form yok (`golden_reference: none`, FU01 / FU02 ile aynı).
