---
id: MOD-0251
name: Core HR / Employee Master
domain: human-capital-management
service: Diten.HcmService
shell: tenant
golden_reference: compact
data_mode: server
entity_base: EntityBase
status: draft
owner: ali.tufanoglu
branch: feature/hr/platform-backbone-hr-source-readiness-new
started: 2026-06-17
target: 2027-01-10
form_field_count: 18
---

# MOD-0251 - Core HR / Employee Master

> Revision 6, önceki metin: git `a1a6526d4`. Taslaktır; bu metinle kod yazılmaz. Önceki revizyonlardan taşınmayanlar
> "Taşınmayanlar ve nedeni" tablosundadır.

## Module Summary

İK uzmanı yeni çalışanı adım adım bir formla taslak olarak girer, onaya gönderir; ikinci bir kişi onaylar; kayıt
numarasını alır ve başlangıç gününde kendiliğinden aktif olur. İK, çalışanları listeden bulur ve profilini görür.

- **İlk sürüm (hedef 2027-01-10):** liste; dört adımlı yeni çalışan formu; taslak; gönderme, geri çekme, onay, geri çevirme,
  iptal; başlangıç gününde aktifleşme; benzer kişi kararı; profil (Genel, İş ve sözleşme, İletişim, Geçmiş); Görev
  Merkezi'nde onay işi; kullanıcı hesabı bağı.
- **Kaynaklar:** süreç belgesi `process-hire-to-exit.md` sürüm 1 (CK, K ve X numaraları oradan gelir; depo dışındadır,
  gereken kural bu pakette de yazılıdır); ekran örneği `docs/roadmap/plans/employee-prototype-v7/`; sahibin 2026-12-24
  kararları `docs/roadmap/plans/four-modules-2027-01-10-work-ledger.md`; hesap bağı kararı
  `docs/records/decisions/2026-10/hcm-employee-user-link-owner-decision-01.md`.
- **Kimlik ön kontrolü:** `python3 .antigravity/scripts/verify_module_id.py . --check-id MOD-0251 --name "Core HR / Employee Master"`,
  2026-12-24, çıkış 0, "proven against Blueprint/registry".
- **Terimler:** *İstek* = işe giriş isteği (taslaktan karara). *İstihdam* = onaydan doğan iş kaydı. *Ö-n* = başka modülde
  bitmesi gereken ön koşul (Dependencies). *A-n* = açık sahip kararı.

## Ownership and Boundaries

**Bu modülün sahibi olduğu:** işe giriş isteği, çalışan ana kaydı, istihdam kaydı, bunların değişiklik geçmişi, çalışan
listesi, profil ve onay sayfası.

**Başkasının sahibi olduğu, buradan yalnız kullanılan:**

| Konu | Sahibi | Bu modül ne yapar |
|---|---|---|
| Kişi kaydı (görünen ad, durum), birim, pozisyon, pozisyon zinciri | MOD-0288 (Diten.Platform) | Okur; onayda kişi kaydı açtırır, iptalde pasifleştirtir |
| Şirket | MOD-0220 (Diten.MdmService) | "Başvurulabilir mi" sorar |
| Onay işi ve karar | MOD-0023 (Diten.Platform) | Güvenilir yoldan başlatır, iptal eder, kararı okur |
| Görev Merkezi satırı | MOD-0024 (Diten.Platform) | Satır başlığını çözen küçük parça orada durur |
| Kullanıcı hesabı, izinler | MOD-0360, MOD-0018 (Diten.AuthService) | Aday ve hesap okur; bağ yazdırır |
| Kayıt kodu | MOD-0040-FU02 (Diten.Platform) | Çalışan numarası ister |
| Merkezi denetim | MOD-0021 (Diten.Platform) | Ortak iletici ile kayıt bırakır |

**Hesap bağı ilkesi (karar `bag-kisi`):** Kullanıcı → Kişi (`PersonId`) → Çalışan. `Employee` üzerinde `UserId` **yoktur** ve
eklenmez; kullanıcı kimliği `PersonId` yerine kullanılamaz.

**Kapsam dışı (adıyla):**

| Konu | Blueprint modülü | Backlog |
|---|---|---|
| Ev adresi, acil durum kişisi, bakmakla yükümlü olunanlar | MOD-0251 (yasal profil) | BL-670 |
| Ayrılış ve çıkış görüşmesi | MOD-0305 (ana kayda işlenmesi MOD-0251) | BL-671 |
| Evrak; dosyanın kendisi; imza | MOD-0313; MOD-0262; MOD-0022 | BL-672 |
| Kimlik, sağlık, ücret ve banka bilgileri; izin ve sözleşme bitiş takibi | MOD-0314; MOD-0318; MOD-0316 / MOD-0279 | BL-673 |
| Ek iş bilgileri (kademe, şube, vardiya, kart no, teklif tarihi, ihbar), eğitim ve deneyim | MOD-0298; MOD-0309; MOD-0280 | BL-674 |
| Zimmet (eşya verme ve geri alma) | Yeri sahip kararı bekliyor (aday MOD-0225, MOD-0134; iade MOD-0305) | BL-675 |
| Adım adım form kalıbının ortak kurala bağlanması | MOD-0286 | BL-676 |
| Onaylanmış iş bilgisinin değiştirilmesi | MOD-0304 (ana kayda işlenmesi MOD-0251) | BL-677 |
| Dışa aktarma; içe aktarma | MOD-0251 listesi; ileride merkezi modül | BL-452; BL-441 |

- **Sonradan gelen alan eski çalışanı geçersiz kılmaz.** Yeni alan eski kayıtta boş okunur; zorunluluğu yalnız yeni girişte
  uygulanır; eski kaydı açmak, listelemek ve aktifleştirmek için doldurma istenmez.
- **Geçici yer açılmaz.** Kapsam dışı bilgi için "not", "açıklama" ya da serbest ek alan konmaz.

### Süreç belgesi ve prototipten bilinçli farklar

| Konu | Süreç v1 | Prototip 7 | Bu paket |
|---|---|---|---|
| Hesap bağı | Sürüm 2 | İlk sürüm | İlk sürüm (sahip isteği), DL-8; ilk çalışanlardan önce karar isteyen BL-071 ile uyumlu |
| Listede taslaklar | Yalnız istihdamı olanlar | Taslak ve onay bekleyen de var | Prototip gibi: çalışan başına bir satır ve açık istek başına bir satır (A-6) |
| İletişim düzeltme | Sürüm 2 | "Düzenle" düğmesi | Salt okunur (A-7) |
| İptal ve geri çekme nedeni | Zorunlu | Sorulmaz | Zorunlu |
| Taslağı kim iptal eder | Sahibi; süreç sahibi nedenle | Herkes | Süreç gibi |
| Benzer kişi ölçütü | E-posta **ya da** ad + doğum tarihi | Yalnız ad + doğum tarihi | Süreç gibi |
| Hatırlatma, "bekleyen işler" sayfası, bildirim | Var (K30) | Yok | Yok (A-9) |
| Kiracının değer listesine ekleme yapması | Var (K19) | "Liste ayardan gelir" | Yok; sabit liste (A-10) |

## Owned Objects

**Varlıklar** (`services/Diten.HcmService/src/Diten.HcmService.Domain/Entities/`):

| Varlık | Koleksiyon | Durum |
|---|---|---|
| `EmployeeDraftSession` (işe giriş isteği) | `hcm_employee_draft_sessions` | Değişecek: serbest sözlük yerine tipli alanlar, sahip, durum, süresiz |
| `Employee` | `hcm_employees` | Değişecek: durum ve işe giriş tarihi istihdama taşınır |
| `EmploymentRecord` | `hcm_employment_records` | Değişecek: yeni alanlar, tekil dizinler |
| `EmployeeChangeHistory` | `hcm_employee_change_history` | Yeni: yalnız eklenen, değiştirilmeyen, silinmeyen geçmiş |

`EmployeeStatusHistory`, `EmployeeLifecycleEvent`, `EmployeeDataQualityCase`, `EmployeeDocumentLink` tanımlarını yazan kod
bugün yoktur; bu sürüm onları kullanmaz ve silmez.

**Yazma komutları:** `CreateEmployeeDraftCommand`, `PatchEmployeeDraftCommand`, `CancelEmployeeDraftCommand`,
`DecideSimilarPersonCommand`, `SubmitEmployeeDraftCommand`, `WithdrawEmployeeDraftCommand`, `DecideEmployeeDraftCommand`,
`ApplyEmployeeDraftDecisionCommand` (sistem), `ActivateEmploymentCommand` (sistem), `CancelPendingEmploymentCommand`,
`LinkEmployeeAccountCommand`.

**Sorgular:** `SearchEmployeesQuery`, `GetEmployeeQuery`, `GetEmployeeHistoryQuery`, `GetEmployeeDraftQuery`,
`CheckEmployeeDraftQuery` (eksikler, tarih kuralları, benzer kişiler), `GetEmployeeDraftApprovalQuery`,
`GetEmployeeDraftOptionsQuery` (boş pozisyonlar, yönetici), `GetPositionUsageQuery` (yalnız servisler arası).

**Kaldırılacak komutlar:** `ValidateDraftReferencesCommand`, `ReviewEmployeeDraftCommand` (yerine `CheckEmployeeDraftQuery` ve
gönderimdeki sunucu denetimi), `ConsumeWorkflowDecisionCommand` ve ucu, `EnsureEmployeeSmokeFixtureCommand`,
`CleanupEmployeeSmokeFixtureCommand` ve denetleyicisi.

## Entity Fields

Ortak alanlar `EntityBase`'tedir: kimlik, `TenantId`, oluşturma ve değiştirme izi, `IsDeleted`, `DeletedAt`, eşzamanlılık sürümü.
Bugün HCM'de `EntityBase` sınıfı yoktur, alanlar her varlıkta elle yazılıdır ve `EmploymentRecord`'da oluşturan ile değiştiren yoktur;
sınıfı DL-1 ekler. İş alanlarına `Version` adı verilmez.

**İstek — `EmployeeDraftSession`**

| Alan | Tür | Not |
|---|---|---|
| `OwnerUserId` | Guid | Taslağı açan; JWT'den; değişmez |
| `RequestStatus` | enum | `Draft`, `PendingApproval`, `Approved`, `Cancelled`; elle yazılmaz |
| `SubmissionNo` | int | Her gönderimde artar; onay işini ve yineleme anahtarını ayırır |
| `WorkflowInstanceId`, `SubmittedAtUtc`, `CandidateUserIds` | Guid?, tarih?, liste | O anki gönderime ait |
| `LegalEntityId`, `PlannedStartDate`, `WorkerType` | Guid?, gün?, kod? | Adım 1 |
| `RequestedAccountUserId` | Guid? | Adım 1 "Sistem kullanıcısı"; yalnız istekte durur, `Employee`'ye geçmez |
| `LegalFirstName`, `LegalMiddleName`, `LegalLastName`, `DateOfBirth`, `WorkEmail` | metin?, gün?, metin? | Adım 1 |
| `OrganizationUnitId`, `PositionId`, `ContractType`, `ContractEndDate`, `WorkMode`, `ProbationEndDate`, `FirstHireDate` | Guid?, kod?, gün? | Adım 2 |
| `PersonalEmail`, `MobilePhone` | metin? | Adım 3 |
| `LinkedEmployeeId`, `LinkedPersonId` | Guid? | "Aynı kişi" kararı |
| `SimilarPersonDecision`, `SeenCandidateKeys` | enum?, liste | `SamePerson` / `DifferentPerson`; görülen adayların kimlikleri |
| `ReservedEmployeeNumber` | metin? | İlk gönderimde ayrılır; onaya dek kullanıcıya gösterilmez |
| `CreateIdempotencyKeyHash` | metin | Hazır; çift tıklamayı tek kayda indirir, ham anahtar saklanmaz |

**Çalışan — `Employee`:** `PersonId`, `EmployeeNumber`, `LegalFirstName`, `LegalMiddleName`, `LegalLastName`, `DateOfBirth`,
`WorkEmail`, `PersonalEmail`, `Phone`. `PreferredName` ve `NationalityCode` doldurulmaz. `EmployeeStatus`, `HireDate`,
`WorkerType`, `EmploymentType`, `TerminationDate` artık yazılmaz; durum ve tarih istihdamdan okunur.

**İstihdam — `EmploymentRecord`:** `EmployeeId`, `LegalEntityId`, `OrganizationUnitId`, `PositionId`, `StartDate`, `ContractType`,
`ProbationEndDate`, `EmploymentStatus` (`Pending`, `Active`, `Cancelled`). **Yeni:** `DraftSessionId`, `WorkerType`,
`ContractEndDate`, `WorkMode`, `FirstHireDate`, `ActivatedAtUtc`, `IsOpen` (`Pending` ya da `Active` iken `true`; tekil dizinler
buna dayanır). Var olan `EndDate` istihdamın bitişidir; bu sürümde hep boştur ve sözleşme bitişi için kullanılmaz.

**Geçmiş — `EmployeeChangeHistory`:** `DraftSessionId`, `EmployeeId?`, `EventCode`, `OccurredAtUtc`, `ActorUserId` ya da sistem
aktörü, `Changes` (alan, eski, yeni), `ReasonText?`, `ReasonCode?`, `WorkflowInstanceId?`. Bu kayıt kişisel veri taşır;
merkezi denetime kopyalanmaz.

**Dizinler (hepsi `TenantId` ile başlar):** tekil `EmployeeNumber`; tekil (`OwnerUserId`, `CreateIdempotencyKeyHash`); tekil
kısmi (`EmployeeId`) ve (`PositionId`), `IsOpen = true` koşuluyla; arama için (`EmploymentStatus`, `StartDate`),
(`OrganizationUnitId`), (`RequestStatus`, `OwnerUserId`), (`DateOfBirth`), (`WorkEmail`).

**Form alanı sayımı:** adım 1'de 9, adım 2'de 7 (yönetici salt okunur, sayılmaz), adım 3'te 2; toplam 18 → Compact.

## Repo Scope

Bu paketle yazılabilecek yollar:

- `services/Diten.HcmService/**`
- `frontend/Diten.Web/Controllers/HCM/EmployeesController.cs`
- `frontend/Diten.Web/Views/HCM/Employees/**`
- `frontend/Diten.Web/Resources/Views/HCM/Employees/**` (7 dil)
- `frontend/Diten.Web/wwwroot/assets/js/HCM/Employees/**`
- `frontend/Diten.Web/tests/hcm-employee-*.test.js`
- `frontend/Diten.Web/wwwroot/assets/js/custom/required-fields-tracker.js` ve testi: yalnız DL-3'ün isteğe bağlı adım rozeti;
  ortak dosyadır, eski çağıranların davranışı değişmez
- Yalnız yeni anahtar ekleme: `frontend/Diten.Web/Resources/SharedResource.{7}.resx`, `PageHelpResource.{7}.resx`,
  `frontend/Diten.Web/Services/Help/PageHelpCatalog.cs`
- `tests/architecture/audit-ledger/Diten.HcmService.md` (borç satırı yalnız azalır)

Başka servisteki her dosya Ö tablosundaki işin **kendi** paketi ya da XMC-001 izniyle yazılır; bu paket o izni vermez.

## Protected Paths

- `services/Diten.Platform/**`, `services/Diten.AuthService/**`, `services/Diten.MdmService/**`,
  `services/Diten.Building.Blocks/**`, `services/Diten.HumanCapitalService/**`
- `gateway/Diten.ApiGateway/ocelot.json` (yalnız `integration-agent`)
- `.antigravity/**` (kayıt kodu tablosu dahil; sahip onayı), `Views/Shared/_Layout.cshtml`, `archive/**`
- `frontend/Diten.Web/Views/MasterData/LegalEntities/**`, `wwwroot/assets/js/MasterData/LegalEntities/**` ve öteki adım adım formlar
- `frontend/Diten.Web/wwwroot/assets/js/WorkCenterNext/**`

## Dependencies

"Bugün" sütunu 2026-12-24'te kod okunarak yazıldı; hiçbir şey çalıştırılmadı. Her satır XMC-001 izni ister: *modül, dosya, sorun,
neden şimdi, risk, seçenekler, öneri* ile sahibe sorulur. Süreler yazan ajanın çalışma süresidir ve **tahmindir**, ölçülmedi.

| Ö | Modül ve yer | Bugün | Gereken | Hangi dilimi bekletir | Tahmin |
|---|---|---|---|---|---|
| Ö-1 | MOD-0023-FU06, onay motoru | FU06'nın DL-1…DL-3'ü yalnız `ERP-vNext-deneme-0359` deposunda, dal `lane/mod-0023-restricted-content` @ `e604ddb08`; ana depoda yok. FU06 DL-4 (kısıtlı başlatma, güvenilir iptal, kurtarma) ve DL-5 (görev eylemlerinde serbest metin reddi) hiçbir dalda bulunmadı. Ana depoda güvenilir yol tek servise kilitli (`Diten.Platform.API/Security/ConfiguredTrustedWorkflowStartAuthorizationPolicy.cs:79`) | DL-1…DL-3 **taşınır, yeniden yazılmaz**; DL-4 ve DL-5 FU06 paketine göre tamamlanır; işe giriş onay şablonu kataloğa ve izinli listeye eklenir | DL-4, DL-5 | 5–10 saat |
| Ö-2 | MOD-0040-FU02, kayıt kodu | `POST /api/internal/record-codes/allocate` var; çağıran listesinde İK servisi yok (`TrustedRecordCodeCredentialAuthenticator.cs`), çalışan türü yok | Tür (öneri `EMP`), grup öneki, İK çağıran bağı, istenen izin; kural dosyası §3 satırı (A-5) | DL-4 | 1–2 saat |
| Ö-3 | MOD-0018 / MOD-0360, kimlik servisi | Belirli izinleri taşıyan kullanıcıları listeleyen uç görülmedi; İK servisinin servis kimliği yok (belirteç ucu var: `api/internal/v1/auth/service-tokens`) | Servis kimliği; onaylayıcı adayları; hesap e-postası; "bu kullanıcı şu üç izni taşıyor mu" | DL-4, DL-5 | 3–5 saat |
| Ö-4 | MOD-0288, dizin | `PersonsController` yalnız okur, arar, doğrular; arama durum verilmezse pasifleri de döndürür (`PersonReferenceRepository.SearchAsync`); kullanım koruması yok | Sistem adına kişi açma ve pasifleştirme (istek kimliğiyle tekrarsız); pasifler varsayılan aramada gizli; pozisyon, birim ve elle atamaları sistem adına okuma; kullanılan pozisyon ve birimi kapatmayı reddetme (X17) | DL-5, DL-6 | 4–7 saat |
| Ö-5 | Platform kiracı ayarı | Saat dilimi `WorkingHoursProvider` içinde çözülüyor; servisler arası uç yok | Kiracı saat dilimi okuma ucu, aynı çözüm sırasıyla (ayar, varsayılan, UTC) | DL-5, DL-6 | 0,5–1 saat |
| Ö-6 | MOD-0018, izinler | 14 anahtar ekili (`DataSeeder.cs:34-57`); Viewer rolü `search` ve `view` taşıyor | Üç öneri anahtarın eklenmesi ve `ExplicitGrantOnlyPermissions` listesine alınması (hiçbir role kendiliğinden gitmez) | DL-2, DL-3, DL-8 | 1–2 saat |
| Ö-7 | Hesap bağı (K-1), öneri MOD-0360 | Kullanıcı kaydında kişi alanı yok | İki yönde tekil Kullanıcı ↔ Kişi bağı; bağlama, çözme, bağı olmayan kullanıcıyı arama; denetim | DL-8 | 3–5 saat |
| Ö-8 | MOD-0024, Görev Merkezi | Onay satırları motor sağlayıcısından geliyor; başlığı sahibi modül çözüyor (`IApprovalSourceResolver`); geri çevirme metni motora `comment` olarak gidiyor (`WorkflowApprovalWorkItemActionDispatcher.cs`) | İşe giriş türü için çözücü (kişi adı döndürmez) ve bu türde geri çevirmenin sunulmaması | DL-7 | 1–3 saat |
| Ö-9 | Platform, modül kaydı | `HcmEmployeeMasterManifestProvider.cs`: tek sayfa, iki izin | Sayfa ve eylemlerin güncel listesi | DL-2 | 0,5–1 saat |

Hazır ve değişiklik istemeyenler: şirket denetimi `GET …/{legalEntityId}/lookup-validation` (MOD-0220; servis kimliğini kabul edip
etmediği ölçülmedi, DL-5 başında bakılır); ortak denetim ileticisi `Diten.BuildingBlocks.CentralAudit` (örnek kapsam uyarlayıcısı
`InventoryCentralAuditScope.cs`); karar okuma emsali `PlatformProductIdentityWorkflowClient.cs` ve
`ProductIdentityWorkflowRecoveryWorker.cs` (MDM).

## Runtime Constraints

1. **Kiracı.** Kiracının tek kaynağı doğrulanmış JWT'dir; başlık yalnız JWT ile aynıysa kabul edilir, farklıysa 400 (BL-324). Her
   sorgu `TenantId` ile sınırlıdır; başka kiracının kaydı 404. Arka plan işi kiracıyı işlediği kayıttan alır.
2. **Veri kapsamı (SEC-002).** Liste, profil, geçmiş ve taslak okuması kiracının **bütün** şirketlerini açar; bu yüzden ayrı
   bir izin ister (öneri `mod0251.employee.read-tenant-wide`, A-4). İzin yoksa liste boş, tekil kayıt 404. Birime göre daraltılmış
   görünüm bu sürümde yoktur. İki istisna: taslağın sahibi kendi isteğini, onaylayıcı adayı yalnız kendisine atanmış isteğin
   onay özetini okur.
3. **Tek işlem.** Bir komutun iş kaydı, geçmiş satırı ve denetim giden kutusu aynı Mongo işlemindedir. Biri yazılamazsa hiçbiri
   yazılmaz ve kullanıcı denetimli bir hata alır.
4. **Eşzamanlılık.** Her değişiklik beklenen sürümle gelir; eski sürüm 409. Sessiz üzerine yazma yoktur.
5. **Servisler arası adımlar tekrarlanabilir.** Numara, onay başlatma, kişi açma ve hesap bağı aynı anahtarla yeniden
   çağrıldığında ikinci kayıt oluşturmaz. Anahtar istek kimliği ve gerekirse `SubmissionNo` ile kurulur.
6. **Kapalı-başarısız.** Yetki, şirket, birim, pozisyon, aday ya da karar okunamıyorsa işlem yapılmaz; "geçerli" sayılmaz.
7. **Gün.** Tarihler gün olarak tutulur; "bugün" kiracı saat dilimiyle bulunur (K16).
8. **Kişisel veri.** Günlüğe, denetime, hata gövdesine, adres satırına ve onay motoruna kişisel veri yazılmaz.
9. **Dışa aktarma kapalı.** Sunucuda uç yoktur; tabloda `exportPermitted: false` açıkça verilir. İçe aktarma yoktur.
10. **Dil ve yetkisiz ekran.** Yedi dil (en, tr, fr, es, zh, ar, ru); yetkisiz kullanıcıya kabuğun içinde tek açıklama
    (`_AccessDenied`), iskelet ve yönlendirme yok (UAS-001).

## Layout & Shell Contract

- Bütün sayfalar açıkça `Layout = "_LayoutTenantShell";` yazar.
- Menü anahtarları: `Nav.Domain.HUMANCAPITAL`, `Nav.Module.HCMEMPLOYEEMASTER`, `Nav.Page.EMPLOYEEMASTER` (üçü de var).

| Adres | Sayfa | İzin |
|---|---|---|
| `/HCM/Employees` | Liste | arama + kiracı geneli |
| `/HCM/Employees/Create` | Yeni çalışan formu | taslak açma |
| `/HCM/Employees/Edit/{draftId}` | Aynı form, var olan taslak | taslağın sahibi |
| `/HCM/Employees/Details/{id}` | Profil | görme + kiracı geneli |
| `/HCM/Employees/Approval/{draftId}` | Onay sayfası | onay izni ve atanmış olmak; gönderen salt okunur görür |

## Backend File Convention

Kök: `services/Diten.HcmService/src/Diten.HcmService.Application/Features/CoreHrEmployeeMaster/`

```text
Commands/{Verb}{…}Command.cs
Queries/{…}Query.cs
Handlers/CommandHandlers/{Verb}{…}Handler.cs     ← bugün düz Handlers/ altında; DL-1'de taşınır
Handlers/QueryHandlers/{…}Handler.cs
Validators/{Verb}{…}Validator.cs                 ← "Command" / "Query" soneki yok
CoreHrEmployeeMasterModels.cs                    ← bütün DTO'lar
```

- Ortak kurallar tek yerde: `EmployeeDraftRules` (zorunluluk, tarih, uyum) ve `SimilarPersonMatcher` (K14). Form denetimi, gönderim
  ve karar anı aynı üretim kodunu çağırır; kopya kural yazılmaz.
- Dış çağrılar Application'da arayüz, Infrastructure'da uygulamadır.
- Arka plan işleri `Diten.HcmService.Api/BackgroundJobs/` altında `BackgroundService`'tir (MDM emsali); yeni zamanlayıcı paketi eklenmez.

## Frontend File Contract

| Compact dosyası | Bu modülde | Durum |
|---|---|---|
| `Index.cshtml`, `_Filter.cshtml`, `_DataTable.cshtml`, `_IndexL10n.cshtml`, `EmployeeMasterIndex.cs` | Liste | Değişecek |
| `Create.cshtml`, `Edit.cshtml` | Aynı `_Form.cshtml`'i çizer | Değişecek; yeni |
| `_Form.cshtml` + `_FormStepPerson`, `_FormStepJob`, `_FormStepContact`, `_FormStepReview` | Dört adım | Yeni |
| `Details.cshtml` + `_DetailHeader`, `_DetailLegalProfile`, `_DetailEmploymentRecords`, `_DetailContact`, `_DetailHistory` | Profil | Değişecek; son ikisi yeni |
| `Approval.cshtml`, `_ApprovalL10n.cshtml` | Onay sayfası (Compact'a ek) | Yeni |
| `index.js`, `details.js`; `form.js`, `approval.js` | Betikler | Değişecek; yeni |
| `_Draft*.cshtml`, `create-draft.js`, `create-draft.l10n.js` | Teknik kimlik girişli eski form | Kaldırılır (DL-3) |

- `_CreateEditOffcanvas.cshtml` ve `_DetailsQuickView.cshtml` yoktur.
- Kapılar: `quality-gate-datatable` ve `python3 .antigravity/scripts/verify_datatable_page.py . --area HCM --module Employees --format gaps`.
- Metinler yerelleştirme dosyalarından; tarih `DitenDateField`; alan `.diten-field`; sağdan sola uyum için mantıksal sınıflar.

**Liste.** Sütunlar: çalışan no, ad soyad, birim, pozisyon, yöneticisi, başlangıç, hesap, durum. Hazır görünümler: Hepsi, Taslaklarım,
Onayımı bekleyen, Yakında başlayan. Süzgeç: ad ya da no, birim, durum. Durumlar: Taslak, Onay bekliyor, Başlangıcı bekliyor,
Aktif, İptal edildi. Numara yoksa "onayla verilir". "Hesap" sütunu DL-8'e dek çizilmez. Ada tıklayınca taslak sahibine form,
adaya onay sayfası, ötekilere profil açılır.

**Compact'tan bilinçli sapma: adım adım form.**

- *Gerekçe:* 18 alan üç ayrı konudadır, son adım denetim ve karar içerir; sahibin içerik ve davranış kaynağı saydığı prototip dört adımlıdır.
- *Sınır:* sapma yalnız `Create` ve `Edit` içindeki yerleşimdir. Dosya seti, `_Form` ortaklığı, alan kalıbı, kaydetme sözleşmesi ve
  liste Compact kalır. Kalıbın ortak kurala bağlanması BL-676'dır.
- *Emsal:* `Views/MasterData/LegalEntities/Wizard.cshtml` (dikey adım çizelgesi); `wizard.js` içindeki `maxReachedStep` kilidi **alınmaz**.
- *Davranış:* bütün adımlar baştan açılır; eksik adımdan çıkmak engellenmez; eksikken taslak kaydedilir, onaya gönderme kapalıdır;
  "Kalanı sonra doldur, kontrole geç" son adıma götürür; son adım eksikleri bağlantıyla listeler ve her adım için "Düzelt" sunar.
- *Sayaç:* ortak `required-fields-tracker.js` ("Zorunlu Alan: 3 / 10"); ikinci sayaç yazılmaz. Sayaç `.d-none` altındaki alanı
  saymadığı için adımlar `d-none` ile gizlenmez; koşullu "sözleşme bitişi" gizliyken sayılmaz.
- *Adım başına rozet* ortak betikte küçük ek iştir, isteğe bağlıdır ve sıkışırsa **ilk bırakılacak** parçadır.

## Validation Rules

Taslak kaydında yalnız biçim ve uzunluk denetlenir, boş alan kabul edilir. Zorunluluk ve ilişki kuralları gönderimde ve karar anında
sunucuda uygulanır. Karar anında karar gününün tarihi kullanılır.

| Field | Required (gönderimde) | Format/Rule | DB-level | Pre-check |
|---|---|---|---|---|
| Şirket | Evet | Başvurulabilir şirket | — | MOD-0220 denetimi |
| Başlangıç tarihi | Evet | Gün; geçmiş olabilir (X4) | — | — |
| Çalışan türü | Evet | `permanent`, `intern` (A-10) | — | — |
| Sistem kullanıcısı | Hayır | Aynı kiracıda, etkin, başka kişiye bağlı değil | Ö-7'de iki yönde tekil | Ö-7 okuması |
| Ad, soyad | Evet | Kırpılır, en çok 100 | — | Benzer kişi |
| İkinci ad | Hayır | En çok 100 | — | — |
| Doğum tarihi | Evet | Bugünden önce | — | Benzer kişi |
| İş e-postası | Evet | E-posta biçimi, en çok 256, küçük harfe çevrilir | Arama dizini | Benzer kişi, konu kişi |
| Birim | Evet | Şirkete ait, başlangıçta açık, bitişi yazılmamış | — | MOD-0288 |
| Pozisyon | Evet | Birime ait, açık, bitişi yazılmamış, boş | Tekil kısmi (`IsOpen`) | MOD-0288 + istihdam |
| Sözleşme türü | Evet | `indefinite`, `fixed-term` (A-10) | — | — |
| Sözleşme bitişi | Yalnız belirli süreli | Başlangıçtan ve bugünden önce olamaz; süresizde gizli ve boş | — | — |
| Çalışma biçimi | Hayır | `full-time`, `part-time` (A-10) | — | — |
| Deneme süresi bitişi | Hayır | Başlangıçtan önce olamaz | — | — |
| İlk işe giriş tarihi | Hayır | Başlangıçtan sonra olamaz; boşsa başlangıç yazılır | — | — |
| Kişisel e-posta | Hayır | E-posta biçimi, en çok 256 | — | — |
| Cep telefonu | Hayır | En çok 32; rakam, boşluk, `+ - ( )` | — | — |
| Gerekçe (geri çevirme, geri çekme, iptal) | Evet | Kırpılır, 3–500 karakter | — | — |

- **Benzer kişi (K14):** aynı iş ya da kişisel e-posta; **ya da** aynı doğum tarihi ile büyük-küçük harf ve Türkçe karakter farkı
  gözetilmeden aynı ad-soyad. Çalışanlarda ve açık isteklerde aranır; dizinde yalnız ada bakılır. Form, gönderim ve karar anında çalışır.
- **Aday varsa karar zorunludur:** "Aynı kişi, eski kaydı kullan" ad ve doğum tarihini kilitler, eski numarayı korur; "Farklı kişi"
  onaylayıcıya gösterilir. Karardan sonra yeni aday çıkarsa karar yeniden istenir.
- **Tek açık iş (K7):** kişinin aynı anda bir bekleyen ya da aktif istihdamı ve bir açık isteği olur.
- **Boş pozisyon (K9):** o tarihte ve sonrasında başka istihdam yoksa ve dizinde başkasının elle birincil ataması yoksa boştur.
- **Yönetici (K13):** pozisyon zincirinde yukarı doğru ilk aktif çalışan; hesaplanır, saklanmaz.

## Failure Path to Verify

- **Eksik zorunlu alan** — 400, eksik alan listesi; taslak `Draft` kalır, veri kaybolmaz.
- **Dolu pozisyon** — ön denetimde 409 ve pozisyondaki çalışanın adı (yalnız kiracı geneli izni olana); yarışta tekil dizin ikinciyi reddeder.
- **Aynı kişinin açık isteği ya da istihdamı** — 409; var olan kayıt gösterilir, seçilemez (X1).
- **Onaylayıcı adayı yok** — 409 `HCM_NO_APPROVER`; istek gönderilmez, gönderene neden yazılır (X3).
- **Kendi isteğini onaylama, konu kişi olma, onay izni olmama** — 403; onay düğmesi yerine neden metni.
- **Karar anında kural tutmuyor** — onay işletilmez; istek taslağa döner, neden geçmişe yazılır (X16).
- **Geri çekilmiş isteğe gelen eski karar** — durum değişmez; yalnız geçmişe yazılır (K26).
- **Onay motoru, dizin, şirket ya da kimlik servisi yok** — 503; istek ara durumda kalmaz, aynı düğmeye sonra güvenle yeniden basılır.
- **Karar motorda verildi, HCM o anda kapalı** — arka plan işi kararı sonra okur ve bir kez işler.
- **Günlük iş bir gün çalışmadı** — sonraki çalışmada günü gelmiş bütün kayıtlar aktifleşir; başlangıç tarihi değişmez.
- **Eski sürümle kayıt** — 409, "veri değişti, yenileyin".
- **Başka kiracının kaydı; kiracı geneli izni olmayan** — 404; listede boş sonuç.
- **Denetim giden kutusu yazılamadı** — iş kaydı da yazılmaz; denetimli hata, çıplak 500 değil.
- **Platform denetim servisi kapalı** — komut tamamlanır, giden kutu satırı `Pending` kalır ve sonra iletilir.

## Authorization Convention

```text
Policy:     [Authorize]                                   // shell: tenant
Permission: [HasPermission("mod0251.employee.{action}")]
Actor:      tenant_user; platform kullanıcısına ayrı kapı yok
```

Var olan anahtarlar (`services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/DataSeeder.cs:34-50`) değişmez; alt çizgili
yazım eski biçimdir, yeniden adlandırılmaz. **[öneri]** satırları var olan anahtar değildir; sahip kararıyla kesinleşir.

| Anahtar | Bu sürümde ne açar |
|---|---|
| `mod0251.employee.search` | Liste |
| `mod0251.employee.view` | Profil (Genel, İş ve sözleşme) |
| `mod0251.employee.view_sensitive` | Profilde doğum tarihi ve İletişim sekmesi |
| `mod0251.employee.view_status_history` | Geçmiş sekmesi (gerekçeler dahil) |
| `mod0251.employee.create_draft` | Taslak açma, kendi taslağını düzenleme ve iptal, benzer kişi kararı |
| `mod0251.employee.submit` | Kendi taslağını gönderme ve geri çekme |
| `mod0251.employee.approve` | Onay sayfası; motorun onaylama ve geri çevirme izinleriyle **birlikte** aday olmayı sağlar |
| `mod0251.employee.change_status` | Başlamamış istihdamı iptal |
| `mod0251.employee.read-tenant-wide` **[öneri]** | Bütün şirketlerin çalışanlarını okuma; liste, profil ve geçmiş için öteki iznin yanında gerekir |
| `mod0251.employee.cancel-any-draft` **[öneri]** | Başkasının taslağını nedenle iptal (İK süreç sahibi) |
| `mod0251.employee.link-account` **[öneri]** | Profilden hesap bağlama |
| `mod0251.employee.edit_legal`, `.edit_employment`, `.attach_evidence`, `.export`; `mod0251.data_quality.view`, `.resolve` | Bu sürümde hiçbir şey açmaz; uç bağlanmaz |

- Üç öneri anahtar yalnız açıkça verilir; Admin ve Viewer dahil hiçbir varsayılan role kendiliğinden gitmez (Ö-6). Viewer rolü bugün
  `search` ve `view` taşıdığı için kiracı geneli izin bu açığı kapatan parçadır.
- **Kullanıma alma notu:** İK kullanıcısına bu izinler rol yönetiminden verilmeden liste boş görünür; canlı kontrolden önce verilir.
- İzin denetimi sunucudadır; ekranda gizleme yetki sayılmaz.

## Gateway / API Routing Decision

**Ocelot değişikliği gerekmez.** `gateway/Diten.ApiGateway/ocelot.json:2890-2949` dört rotayı taşır; `/employees/{everything}` rotası
`GET, POST, PATCH, DELETE` kabul eder ve aşağıdaki dış yolların hepsini kapsar. Port 5060 (AGENTS §3).

| Yöntem ve yol (`/api/v1/hcm/employees` altında) | İşlem | Durum |
|---|---|---|
| `GET` (kök), `GET /{id}` | Liste, profil | Değişecek |
| `GET /{id}/history` | Geçmiş | Yeni |
| `POST /drafts`, `GET /drafts/{id}`, `PATCH /drafts/{id}` | Taslak | Değişecek |
| `GET /drafts/{id}/check`, `GET /drafts/{id}/options` | Eksikler ve benzer kişiler; boş pozisyonlar | Yeni |
| `POST /drafts/{id}/similar-person-decision`, `POST /drafts/{id}/cancel` | Karar; iptal | Yeni |
| `POST /drafts/{id}/submit` | Gönderme | Değişecek (bugün 409 döner) |
| `POST /drafts/{id}/withdraw`, `GET /drafts/{id}/approval`, `POST /drafts/{id}/decision` | Geri çekme; onay sayfası | Yeni |
| `POST /{id}/employment/cancel`, `POST /{id}/account-link` | Başlamamış istihdam iptali; hesap bağı | Yeni |
| `workflow-decisions`, `validate-references`, `review`, deneme verisi uçları | — | Kaldırılır |
| `GET /api/internal/hcm/position-usage` (kök dışı) | Dizinin X17 sorusu; servis kimliği ister | Yeni; Gateway'e eklenmez |

## Acceptance Criteria

- [ ] AC-1 (zorunlu) — [DL-1] Verildi: JWT'si A kiracısı, başlığı B kiracısı olan istek. Yapıldı: herhangi bir uç çağrılır. Beklenen: 400; başlık yokken JWT kiracısı kullanılır; A kullanıcısı B kaydını istediğinde 404.
- [ ] AC-2 (zorunlu) — [DL-1] Verildi: bir yazma komutu. Yapıldı: denetim giden kutusu yazımı hata verir. Beklenen: iş kaydı ve geçmiş satırı da yoktur; yanıt denetimli `Response<T>` hatasıdır.
- [ ] AC-3 (zorunlu) — [DL-1] Verildi: Platform denetim servisi kapalı. Yapıldı: taslak açılır. Beklenen: komut başarılı, giden kutu satırı `Pending`; servis açılınca iletilir ve ikinci satır oluşmaz.
- [ ] AC-4 (zorunlu) — [DL-1] Verildi: doğum tarihi, e-posta, telefon ve gerekçe taşıyan komutlar. Yapıldı: başarı ve ret yolları koşar. Beklenen: merkezi denetim kaydında ve günlükte bu değerlerin hiçbiri yoktur; olay adı vardır.
- [ ] AC-5 (zorunlu) — [DL-1] Verildi: aynı yineleme anahtarlı iki eşzamanlı istek. Yapıldı: taslak açılır. Beklenen: tek kayıt; ikinci çağrı aynı kimliği alır.
- [ ] AC-6 (zorunlu) — [DL-1] Verildi: A'nın taslağı. Yapıldı: okuma izni olan B düzenlemek ister. Beklenen: 403, kayıt değişmez; A kendi taslağını doğum tarihiyle birlikte geri okur.
- [ ] AC-7 (zorunlu) — [DL-1] Verildi: 31 gün önce açılmış taslak. Yapıldı: sahibi açar. Beklenen: taslak düzenlenebilir; süre dolumu yoktur.
- [ ] AC-8 (zorunlu) — [DL-1] Verildi: her taslak değişikliği. Yapıldı: kaydedilir. Beklenen: geçmişe eski ve yeni değerle bir satır eklenir; geçmiş satırını değiştiren ya da silen kod yolu yoktur.
- [ ] AC-9 (zorunlu) — [DL-1] Verildi: yayımlanan uç listesi. Yapıldı: taranır. Beklenen: her iş ucu izin ister; `workflow-decisions` ve deneme verisi uçları hiçbir ortamda yoktur.
- [ ] AC-10 (zorunlu) — [DL-1] Verildi: 200 dönen ama "pasif", "bulunamadı" ya da bozuk gövdeli dış yanıt. Yapıldı: referans denetlenir. Beklenen: "geçerli" sayılmaz.
- [ ] AC-11 (zorunlu) — [DL-2] Verildi: iki birimde iki çalışan; yalnız `search` ve `view` taşıyan kullanıcı. Yapıldı: liste ve profil istenir. Beklenen: liste boş, profil 404; kiracı geneli izin eklenince ikisi de görünür.
- [ ] AC-12 (zorunlu) — [DL-2] Verildi: çalışanlar ve açık istekler. Yapıldı: hazır görünüm, süzgeç, arama, sıralama ve ikinci sayfa kullanılır. Beklenen: sonuç sunucudan, toplam sayı doğru; çalışan başına bir satır, açık istek başına bir satır.
- [ ] AC-13 (zorunlu) — [DL-2] Verildi: izinsiz kullanıcı. Yapıldı: liste, form ve profil adresi açılır. Beklenen: kabuk içinde 403 açıklaması; başlık, tablo ve düğme çizilmez, yönlendirme yok.
- [ ] AC-14 (zorunlu) — [DL-2] Verildi: `view` olan, `view_sensitive` olmayan kullanıcı. Yapıldı: profil açılır. Beklenen: doğum tarihi ve iletişim yanıt gövdesinde de yoktur; Genel ve İş ve sözleşme görünür.
- [ ] AC-15 (zorunlu) — [DL-2] Verildi: çalışan listesi. Yapıldı: araç çubuğu ve sunucu uçları incelenir. Beklenen: dışa aktarma girdisi ve içe aktarma yok; dışa aktarma ucu yok.
- [ ] AC-16 (zorunlu) — [DL-2] Verildi: profil. Yapıldı: başlık ve sekmeler okunur. Beklenen: kişi kimliği, sürüm ve etiket gibi teknik değer görünmez; yönetici K13'e göre bulunur, yoksa "yöneticisi yok" yazar.
- [ ] AC-17 (zorunlu) — [DL-2] Verildi: yeni alanları olmayan eski bir çalışan kaydı. Yapıldı: listelenir ve açılır. Beklenen: hata yok; eksik alan boş görünür.
- [ ] AC-18 (zorunlu) — [DL-3] Verildi: boş form. Yapıldı: son adıma doğrudan tıklanır. Beklenen: adım açılır; eksikler bağlantıyla listelenir; gönderme kapalı, taslağı kaydetme açıktır.
- [ ] AC-19 (zorunlu) — [DL-3] Verildi: üç zorunlu alan dolu. Yapıldı: sayaç okunur, sözleşme "belirli süreli" yapılır. Beklenen: önce 3 / 10, sonra 4 / 11; "süresiz"e dönünce 4 / 10 ve bitiş alanı boşalır.
- [ ] AC-20 (zorunlu) — [DL-3] Verildi: kaydedilmiş yarım taslak. Yapıldı: tarayıcı kapatılıp taslak yeniden açılır. Beklenen: bütün alanlar aynı değerle gelir.
- [ ] AC-21 (zorunlu) — [DL-3] Verildi: `IŞIK ÖZGÜR` adlı çalışan. Yapıldı: `ışık özgür` ve aynı doğum tarihi girilir; ayrıca farklı ad ve aynı iş e-postası girilir. Beklenen: ikisinde de aday çıkar; karar verilmeden gönderme kapalıdır.
- [ ] AC-22 (zorunlu) — [DL-3] Verildi: aday listesi. Yapıldı: "Aynı kişi" seçilir. Beklenen: ad ve doğum tarihi kilitlenir ve eski kayıttan gelir; açık isteği ya da istihdamı olan aday seçilemez.
- [ ] AC-23 (zorunlu) — [DL-3] Verildi: seçili birim ve başlangıç tarihi. Yapıldı: pozisyon listesi açılır. Beklenen: yalnız o birimin boş ve açık pozisyonları vardır; seçince yönetici salt okunur dolar.
- [ ] AC-24 (zorunlu) — [DL-3] Verildi: başkasının taslağı. Yapıldı: iptal istenir. Beklenen: öneri izni olmayan reddedilir; izni olan nedenle iptal eder; nedensiz iptal 400.
- [ ] AC-25 (zorunlu) — [DL-3] Verildi: yedi dil. Yapıldı: form ve liste açılır. Beklenen: eksik anahtar ve yazılı kalmış metin yok; Arapçada adım çizelgesi ve sayaç doğru yönde.
- [ ] AC-26 (isteğe bağlı) — [DL-3] Verildi: eksik alanı olan adım. Yapıldı: form açılır. Beklenen: adım etiketinde dolan / toplam yazar; ortak sayacı kullanan öteki formların görünümü değişmez.
- [ ] AC-27 (zorunlu) — [DL-4] Verildi: eksiksiz taslak ve iki aday. Yapıldı: iki kez hızlı gönderilir. Beklenen: tek onay işi, tek ayrılmış numara; istek kilitlenir, "Onay bekliyor" olur; gönderen adaylar arasında değildir.
- [ ] AC-28 (zorunlu) — [DL-4] Verildi: tek onaylayıcı gönderenin kendisi; ayrıca iş e-postası gönderenin hesap e-postasıyla aynı taslak. Yapıldı: gönderilir. Beklenen: ikisi de gönderilmez, neden yazar.
- [ ] AC-29 (zorunlu) — [DL-4] Verildi: şirkete ait olmayan birim, bitişi yazılmış pozisyon ve dolu pozisyon. Yapıldı: her biri gönderilir. Beklenen: 409 ve düzeltilecek alan; motorda iş açılmaz.
- [ ] AC-30 (zorunlu) — [DL-4] Verildi: onay bekleyen istek. Yapıldı: sahibi nedenle geri çeker. Beklenen: istek taslak olur, motordaki iş kapanır, neden geçmiştedir; yeniden gönderim yeni iş açar ve aynı numarayı korur.
- [ ] AC-31 (zorunlu) — [DL-4] Verildi: motorun yanıtı kayboldu. Yapıldı: gönderme yinelenir. Beklenen: aynı iş bulunur, ikincisi açılmaz.
- [ ] AC-32 (zorunlu) — [DL-4] Verildi: gönderilmiş istek. Yapıldı: motorun örnek, görev ve geçiş kayıtları okunur. Beklenen: ad, e-posta, doğum tarihi ve serbest metin yoktur.
- [ ] AC-33 (zorunlu) — [DL-5] Verildi: aday onaylayıcı. Yapıldı: onay sayfası açılır. Beklenen: durum, başlangıç, şirket, birim ve pozisyon, yönetici, sözleşme, iş e-postası, benzer kişi kararı ve kaydı giren görünür (sistem kullanıcısı DL-8 ile gelir); "onaydan sonra iş bilgisi ekrandan değişmez" uyarısı vardır; izinsiz kullanıcı kabuk içinde 403 açıklaması görür.
- [ ] AC-34 (zorunlu) — [DL-5] Verildi: başlangıcı gelecekte olan istek. Yapıldı: onaylanır. Beklenen: dizinde yalnız görünen adla kişi, numaralı çalışan ve "Başlangıcı bekliyor" istihdamı oluşur; onaydan önce dizinde kişi yoktur.
- [ ] AC-35 (zorunlu) — [DL-5] Verildi: başlangıcı bugün ya da geçmiş olan istek. Yapıldı: onaylanır. Beklenen: aynı işlemde aktif olur; başlangıç tarihi değişmez.
- [ ] AC-36 (zorunlu) — [DL-5] Verildi: onay bekleyen istek. Yapıldı: gerekçesiz, sonra gerekçeyle geri çevrilir. Beklenen: ilki 400; ikincide istek taslak olur, gerekçe sahibine formun başında ve geçmişte görünür, motorda yalnız sabit neden kodu vardır.
- [ ] AC-37 (zorunlu) — [DL-5] Verildi: gönderen, konu kişi ya da onay izni olmayan biri. Yapıldı: sayfadan ve doğrudan uçtan onaylar. Beklenen: 403 ve neden; işin devredildiği izinsiz kişinin motordaki onayı da işletilmez, istek taslağa döner.
- [ ] AC-38 (zorunlu) — [DL-5] Verildi: aynı pozisyon için bekleyen iki istek. Yapıldı: ikisi eşzamanlı onaylanır. Beklenen: biri işletilir; öteki neden yazılarak taslağa döner; iki açık istihdam oluşmaz.
- [ ] AC-39 (zorunlu) — [DL-5] Verildi: geri çekilip yeniden gönderilmiş istek. Yapıldı: eski onay işinin kararı gelir. Beklenen: durum değişmez, geçmişe "yok sayıldı" yazılır.
- [ ] AC-40 (zorunlu) — [DL-5] Verildi: kişi açıldı, HCM işlemi yarıda kaldı. Yapıldı: karar yeniden işlenir. Beklenen: aynı kişi, aynı numara, tek çalışan, tek geçmiş satırı.
- [ ] AC-41 (zorunlu) — [DL-6] Verildi: İstanbul saat dilimli kiracı ve 1 Şubat başlangıcı. Yapıldı: iş 31 Ocak 20:59 UTC ve 21:01 UTC'de koşar. Beklenen: ilkinde bekliyor, ikincisinde aktif.
- [ ] AC-42 (zorunlu) — [DL-6] Verildi: iş üç gün kapalı kaldı, iki örnek birlikte açıldı. Yapıldı: iş koşar. Beklenen: günü gelmiş bütün kayıtlar bir kez aktifleşir; her birinin tek geçmiş satırı vardır.
- [ ] AC-43 (zorunlu) — [DL-6] Verildi: başlangıcı gelmemiş çalışan. Yapıldı: nedenle iptal edilir, sonra aynı kişi yeniden işe alınır. Beklenen: istihdam iptal, dizindeki kişi pasif ve aramada yok; yeni girişte aynı çalışan kaydı ve numara kullanılır, kişi yeniden etkinleşir.
- [ ] AC-44 (zorunlu) — [DL-6] Verildi: aktif çalışan ya da konusu kendisi olan kayıt. Yapıldı: iptal istenir. Beklenen: 409 ya da 403; kayıt değişmez.
- [ ] AC-45 (zorunlu) — [DL-6] Verildi: açık istihdamı olan pozisyon. Yapıldı: dizinden kapatılmak istenir. Beklenen: reddedilir ve kullanan çalışan sayısı yazar; kullanım sorgusu yanıt vermezse de reddedilir.
- [ ] AC-46 (zorunlu) — [DL-7] Verildi: aday onaylayıcı. Yapıldı: Görev Merkezi açılır. Beklenen: "İşe giriş onayı" ve gönderim tarihi olan bir satır; aday çalışanın adı satırda, ayrıntıda ve yanıt gövdesinde yoktur; "Aç ve incele" onay sayfasına gider.
- [ ] AC-47 (zorunlu) — [DL-7] Verildi: aynı satır. Yapıldı: "Onayla"ya basılır; geri çevirme aranır. Beklenen: onay K26 denetiminden geçip işlenir; geri çevirme satırda sunulmaz, yalnız onay sayfasındadır.
- [ ] AC-48 (zorunlu) — [DL-7] Verildi: iki aday. Yapıldı: biri karar verir ya da istek geri çekilir. Beklenen: satır ikisinden de kalkar.
- [ ] AC-49 (zorunlu) — [DL-8] Verildi: formda seçilen hesap. Yapıldı: alan değişir ve istek onaylanır. Beklenen: ad ve iş e-postası dolar ve düzeltilebilir; onay sayfası "Bağlanacak" gösterir; onayla kullanıcı kişiye bağlanır; `Employee` belgesinde kullanıcı kimliği yoktur.
- [ ] AC-50 (zorunlu) — [DL-8] Verildi: başka kişiye bağlı hesap. Yapıldı: seçilir ya da onay anında bağlanmış bulunur. Beklenen: listede çıkmaz; onay anındaysa istek taslağa döner, yarım çalışan oluşmaz.
- [ ] AC-51 (zorunlu) — [DL-8] Verildi: hesabı olmayan aktif çalışan. Yapıldı: öneri izinli kullanıcı profilden hesap bağlar. Beklenen: bağ kurulur, liste "Bağlı" gösterir, denetim ve geçmiş satırı vardır; aynı hesap ikinci kişiye bağlanamaz.
- [ ] AC-52 (zorunlu) — [DL-8] Verildi: hesabı bağlı ama iş e-postası farklı çalışan. Yapıldı: konusu kendisi olan isteği gönderir ya da onaylar. Beklenen: reddedilir; denetim e-postaya değil bağa dayanır.

## Test Expectations

- **Yer:** `services/Diten.HcmService/tests/Diten.HcmService.Application.Tests` (kendi geçici Mongo'su; işlem testleri çoğaltma
  kümesi ister, bugünkü `DisposableHcmMongo.cs` içinde görülmedi, DL-1 ekler) ve `frontend/Diten.Web/tests/hcm-employee-*.test.js`.
- **Üretim kodu ölçülür.** Testte kuralın kopyası yazılmaz; HTTP istemcileri gerçek sınıfla ve sahte sunucuyla, izinler gerçek
  uç hattıyla sınanır.
- **Sabotaj kanıtı** (kod bilerek bozulur, test kırmızı olur, geri alınır; iki çıktı da rapora girer):

| Koruma | Bozma | Kırmızı olması gereken |
|---|---|---|
| Kiracı | Sorgudan `TenantId` süzgecini çıkar | AC-1 |
| Tek işlem | Giden kutuyu işlem dışında yaz | AC-2 |
| Kişisel veri sızıntısı | Denetim bilgisine `WorkEmail` ekle | AC-4 |
| Tekrarsızlık ve pozisyon tekilliği | Tekil dizini kaldır | AC-5, AC-38 |
| Uç izinleri | Bir uçtan `[HasPermission]` kaldır | AC-9 |
| Dış yanıt | Her 2xx'i geçerli say | AC-10 |
| Veri kapsamı | Kiracı geneli denetimini atla (iki kişi, iki birim) | AC-11 |
| Türkçe ad karşılaştırma | Kültürsüz `ToLower` kullan | AC-21 |
| Görev ayrılığı | Gönderen denetimini kaldır | AC-28, AC-37 |
| Eski karar | `WorkflowInstanceId` karşılaştırmasını kaldır | AC-39 |
| Gün başı | Kiracı saat dilimi yerine UTC kullan | AC-41 |
| Aday adı | Çözücüye ad ekle | AC-46 |
| Bağ tekilliği | İki yönlü denetimi kaldır | AC-50, AC-51 |

- **Mimari denetim:** her yazma komutu denetim defterinde kayıtlı; her depo yazması aynı işlemde; HCM borç listesi yalnız azalır.
- **Kanıt seviyesi:** E4 = yerelde gerçek servis ve ekranla; E5 = ilgili öteki modüllerle uçtan uca (tanım: Control Tower SOP §23.1).

## Teslim dilimleri

| dilim | ad | kapsadığı bölümler | gerekli kanıt seviyesi | plan yetenek kimliği | plan MVP |
|---|---|---|---|---|---|
| DL-1 | Çekirdek kayıt: model, kiracı, yetki, denetim, taslak | Owned Objects, Entity Fields, Runtime Constraints, Audited Events; AC-1…AC-10 | E4 | plan kimliği yok | plan satırı yok |
| DL-2 | Liste ve profil | Frontend File Contract, Authorization Convention; AC-11…AC-17 | E4 | plan kimliği yok | plan satırı yok |
| DL-3 | Yeni çalışan formu, benzer kişi, taslak iptali | Frontend File Contract, Validation Rules; AC-18…AC-26 | E4 | plan kimliği yok | plan satırı yok |
| DL-4 | Onaya gönderme ve geri çekme | Dependencies, Validation Rules, Failure Path to Verify; AC-27…AC-32 | E5 | plan kimliği yok | plan satırı yok |
| DL-5 | Onay sayfası ve kararın işletilmesi | Failure Path to Verify, Authorization Convention; AC-33…AC-40 | E5 | plan kimliği yok | plan satırı yok |
| DL-6 | Aktifleşme ve başlamadan iptal | Runtime Constraints, Failure Path to Verify; AC-41…AC-45 | E5 | plan kimliği yok | plan satırı yok |
| DL-7 | Görev Merkezi satırı | Dependencies; AC-46…AC-48 | E5 | plan kimliği yok | plan satırı yok |
| DL-8 | Kullanıcı hesabı bağı | Ownership and Boundaries, Dependencies; AC-49…AC-52 | E5 | plan kimliği yok | plan satırı yok |

Sıra yukarıdaki gibidir. DL-2 ile DL-3, DL-1'den sonra birlikte yürüyebilir (ortak dosya yalnız `EmployeesController.cs`). DL-6,
DL-7 ve DL-8, DL-5'e dayanır; kendi aralarında bağımsızdır.

**Tahminlerin dayanağı:** yazan ajanın çalışma süresi; dilimde dokunulacak dosya sayısı (yaklaşık, aşağıda) ve en az üç
derleme-test-düzeltme turu varsayımı. HCM'in derleme ve test süresi **ölçülmedi**; hepsi **tahmindir**. Bağımsız inceleme, sahip kararı,
canlı kontrol ve merge bekleyişi dahil değildir. Kabul maddeleri ve kanıt seviyesi yukarıdaki tablodadır; her dilim kendi maddelerinin
testlerini ve ilgili sabotaj satırlarını getirir. Yollar `services/Diten.HcmService/src/` ya da `frontend/Diten.Web/` altındadır.

### DL-1 — Çekirdek kayıt

- **Ön koşul:** paket onayı; A-8. Başka modül işi yok.
- **Hazır:** servis iskeleti, port, `HasPermissionAttribute`, `Response<T>`, depo ve test altyapısı, taslak uçları.
- **Değişecek:** `Domain/Entities/{EmployeeDraftSession,Employee,EmploymentRecord}.cs`; `Persistence/**`;
  `Infrastructure/Middleware/TenantResolutionMiddleware.cs`; `Infrastructure/ReferenceValidation/GatewayReferenceValidationClient.cs`;
  `Controllers/Hcm/EmployeeDraftsController.cs`; Create, Patch ve Get taslak işleyicileri; `Program.cs`; klasör ayrımı.
- **Yeni:** `EntityBase`; `EmployeeChangeHistory`; dizin kurulumu; işlem birimi; `HcmCentralAuditScope`; olay kataloğu ve sağlık denetimi.
- **Kaldırılır:** `EmployeeDraftPayloadGuard`, `DraftAuditService`, `GovernedHcmAuditAppendClient`, deneme verisi komutları, deposu ve
  denetleyicisi, `workflow-decisions`, `validate-references`, `review` uçları.
- **Veri:** eski biçimli taslak ve çalışan var mı diye kiracı başına yalnız sayı alınır (canlıda ölçülmedi). Varsa dönüştürme yapılmaz,
  sahibe sorulur.
- **Kapsam dışı:** yeni ekran. Kaldırılan uçları çağıran eski form çalışmaz olacağı için DL-1 ile DL-3 aynı yayında çıkar.
- **Ajan:** `backend-architect`; inceleme `security-agent`, `testing-agent`. **Tahmin:** 4–7 saat (yaklaşık 45 dosya).

### DL-2 — Liste ve profil

- **Ön koşul:** DL-1; Ö-6 (kiracı geneli anahtar), Ö-9; A-4, A-6.
- **Hazır:** `EmployeesController` (liste, profil), sunucu taraflı tablo, süzgeç, üç yerelleştirme takımı (7 dil).
- **Değişecek:** `SearchEmployees*` (iki kaynaktan tek sayfalı sonuç: Mongo'da birleştirme, iki kolda da kiracı süzgeci; birim süzgeci;
  hazır görünümler); `Views/HCM/Employees/{Index,_Filter,_DataTable,Details,_Detail*}`; `index.js`; `details.js`; web denetleyicisinin 403 yolu.
- **Yeni:** `GetEmployeeHistoryQuery`; `_DetailContact`, `_DetailHistory`; sayfa yardımı.
- **Kapsam dışı:** dışa ve içe aktarma, toplu işlem, yöneticinin kendi ekibini görmesi, kapsam dışı sekmeler (İzin, Evrak ve ötekiler
  "yakında" diye de çizilmez).
- **Ajan:** `backend-architect`, `frontend-ui-ux`, `l10n-agent`. **Tahmin:** 3–5 saat (yaklaşık 35 dosya, 14'ü dil dosyası).

### DL-3 — Yeni çalışan formu, benzer kişi, taslak iptali

- **Ön koşul:** DL-1; A-10. Başkasının taslağını iptal için Ö-6; hazır değilse yalnız o düğme çizilmez.
- **Hazır:** `required-fields-tracker.js`, `DitenDateField`, adım çizelgesi emsali, birim, pozisyon ve şirket okuma uçları.
- **Değişecek:** `Create.cshtml`, web denetleyicisi, `EmployeeDraftCreate` dil dosyaları.
- **Yeni:** `Edit`, `_Form` ve dört adım parçası, `form.js`, `CheckEmployeeDraftQuery`, `GetEmployeeDraftOptionsQuery`,
  `DecideSimilarPersonCommand`, `CancelEmployeeDraftCommand`, `EmployeeDraftRules`, `SimilarPersonMatcher`.
- **Kapsam dışı:** "Ek iş bilgileri", adres, evrak, hassas alanlar; "Sistem kullanıcısı" alanı DL-8'e dek çizilmez; gönderme düğmesi
  DL-4'e dek kapalıdır.
- **Ajan:** `frontend-ui-ux`, `backend-architect`, `l10n-agent`. **Tahmin:** 4–7 saat (yaklaşık 40 dosya); isteğe bağlı rozet ayrıca
  0,5–1 saat.

### DL-4 — Onaya gönderme ve geri çekme

- **Ön koşul:** DL-3; Ö-1, Ö-2, Ö-3; A-2, A-5.
- **Hazır:** motorun güvenilir başlatma ve iptal uçları (bugün ana veri servisine kilitli); MDM istemcileri örnek olarak.
- **Değişecek:** `SubmitEmployeeDraft*`; `Infrastructure/Workflow/GatewayWorkflowStartClient.cs` yerine güvenilir istemci (bugünkü kayıtlı
  değil ve genel uca gidiyor).
- **Yeni:** `WithdrawEmployeeDraftCommand`; aday, hesap e-postası ve kayıt kodu istemcileri; servis belirteci alımı.
- **Kapsam dışı:** karar işletme; hatırlatma ve süre aşımı.
- **Ajan:** `backend-architect`; ortam ayarı adları için `integration-agent`; inceleme `security-agent`. **Tahmin:** 3–5 saat (yaklaşık 25 dosya).

### DL-5 — Onay sayfası ve kararın işletilmesi

- **Ön koşul:** DL-4; Ö-4 (kişi açma, sistem okumaları), Ö-5.
- **Hazır:** motorun karar kanıtı ucu (`terminal-decision-evidence`).
- **Değişecek:** `ConsumeWorkflowDecision*` yerine sistem komutu gelir.
- **Yeni:** `Approval.cshtml`, `approval.js`, dil dosyaları; `DecideEmployeeDraftCommand`, `ApplyEmployeeDraftDecisionCommand`,
  `GetEmployeeDraftApprovalQuery`; kararı okuyan arka plan işi; kişi açma istemcisi.
- **Kapsam dışı:** motorun kendi ekranları, "bilgi iste", devir düğmesi.
- **Ajan:** `backend-architect`, `frontend-ui-ux`, `l10n-agent`; inceleme `security-agent`. **Tahmin:** 4–7 saat (yaklaşık 35 dosya).

### DL-6 — Aktifleşme ve başlamadan iptal

- **Ön koşul:** DL-5; Ö-4 (pasifleştirme, kullanım koruması), Ö-5. Kullanılan ortamda arka plan işi açık olmalıdır.
- **Hazır:** DL-5'in arka plan işi iskeleti.
- **Değişecek:** `Program.cs`, profil başlığı (iptal düğmesi).
- **Yeni:** `ActivateEmploymentCommand` ve gün başı işi; `CancelPendingEmploymentCommand`; `GetPositionUsageQuery` ve iç uç.
- **Kapsam dışı:** ayrılış, "işe başlamadı", aktif kaydın düzeltilmesi (A-3).
- **Ajan:** `backend-architect`, `frontend-ui-ux`, `testing-agent`. **Tahmin:** 2–4 saat (yaklaşık 18 dosya).

### DL-7 — Görev Merkezi satırı

- **Ön koşul:** DL-5; Ö-8 izni.
- **Hazır:** onay işleri Görev Merkezi'ne motor sağlayıcısından gelir; "Onayla" yolu vardır.
- **Değişecek / yeni (Ö-8 kapsamında, Platform):** `IApprovalSourceResolver` uygulaması (başlık, gönderim tarihi, onay sayfası bağlantısı); bu
  türde geri çevirmenin sunulmaması; 7 dilde başlık.
- **Bu pakette yeni:** yalnız onay sayfasının doğrudan bağlantıyla açılması ve uçtan uca test.
- **Kapsam dışı:** Görev Merkezi'nde gerekçe kutusu; aday adı.
- **Ajan:** MOD-0024'ün yazarı ya da izinle `backend-architect`. **Tahmin:** HCM tarafı 0,5–1 saat; Platform tarafı Ö-8'dedir.

### DL-8 — Kullanıcı hesabı bağı

- **Ön koşul:** DL-5; Ö-6, Ö-7; A-1. Süreç belgesinde sürüm 2'dedir; sahip isteğiyle ilk sürüme alındı.
- **Hazır:** çalışan tarafında `PersonId`; bağın kendisi hiçbir yerde yok.
- **Değişecek:** adım 1 (alan), onay özeti, karar işletme (bağ), liste ("Hesap" sütunu), profil, konu kişi denetimi (e-posta yerine bağ;
  bağ yoksa e-posta).
- **Yeni:** `LinkEmployeeAccountCommand`, bağ istemcisi, hesap arama.
- **Kapsam dışı:** hesap açma ve kapatma, rol verme, bağı profilden kaldırma, dizindeki elle pozisyon atamasını değiştirme.
- **Ajan:** `backend-architect`, `frontend-ui-ux`; inceleme `security-agent`. **Tahmin:** 2–4 saat (yaklaşık 18 dosya).

## Audited Events

Yol **b**: ortak iletici `Diten.BuildingBlocks.CentralAudit`. Bugün HCM'e bağlı değildir; DL-1 bağlar ve **ondan önce yazma komutu
eklenmez**. `SourceModule` değeri `HCM-EMPLOYEE-MASTER`'dır (modül kaydıyla aynı). Kategori A-8'dedir.

| Komut | Olay adı | Nesne (tür) | Yol | Önceki/sonraki ya da değişen alanlar | İstisna sınıfı + gerekçe |
|---|---|---|---|---|---|
| CreateEmployeeDraftCommand | hcm.employee-draft.created | EmployeeDraftSession | b | Alan değeri yok | — |
| PatchEmployeeDraftCommand | hcm.employee-draft.updated | EmployeeDraftSession | b | Yalnız değişen alan adları, ileticide yeri varsa | — |
| CancelEmployeeDraftCommand | hcm.employee-draft.cancelled | EmployeeDraftSession | b | Durum | — |
| DecideSimilarPersonCommand | hcm.employee-draft.similar-person-decided | EmployeeDraftSession | b | Karar kodu | — |
| SubmitEmployeeDraftCommand | hcm.employee-draft.submitted | EmployeeDraftSession | b | Durum, onay işi kimliği | — |
| WithdrawEmployeeDraftCommand | hcm.employee-draft.withdrawn | EmployeeDraftSession | b | Durum | — |
| DecideEmployeeDraftCommand | hcm.employee-draft.decision-sent | EmployeeDraftSession | b | Karar kodu | — |
| ApplyEmployeeDraftDecisionCommand | hcm.employee-draft.decision-applied | EmployeeDraftSession | b | Sonuç kodu, onay işi kimliği | — |
| ActivateEmploymentCommand | hcm.employment.activated | EmploymentRecord | b | Durum | — |
| CancelPendingEmploymentCommand | hcm.employment.cancelled | EmploymentRecord | b | Durum | — |
| LinkEmployeeAccountCommand | hcm.employee.account-linked | Employee | b | Bağ kuruldu; kullanıcı kimliği yazılmaz | — |

- **Yazılmayacaklar:** ad, doğum tarihi, iş ve kişisel e-posta, telefon, uyruk, kimlik no, adres, ücret ve banka, belirteç, ham yineleme
  anahtarı, istek gövdesi, gerekçe metni, liste satırları.
- **Kapalı-başarısız:** bütün komutlar giden kutuya kendi işlemlerinde yazar; `ICentralAuditOutsideTransaction` kullanılmaz.
  `LinkEmployeeAccountCommand` K2 sınıfındadır (kimlik): `ICentralAuditRegulated`, `RequireEnlistment = true`; testi AC-2'nin bağ için
  tekrarıdır. Bağı yazan servis kendi kaydını ayrıca tutar.
- **Reddedilenler:** komut içindeki retler `ClassifyFailure` ile `Denied` ya da `Failed` yazılır. `[HasPermission]` 403'ü bugün komuta
  ulaşmadığı için denetime düşmez; bu bilinen ortak sınırdır.
- **Sistem adımları:** kapsam işlenen kayıttan (kiracı) ve sabit sistem aktöründen gelir; dayandığı onay işi kimliği yazılır.
- **Defter:** `tests/architecture/audit-ledger/Diten.HcmService.md` içindeki sekiz borç komutundan beşi (doğrulama, inceleme, karar alma,
  iki deneme verisi) silinerek, üçü (Create, Patch, Submit) yola bağlanarak kapanır.

## Page Help (UXH-001)

- Liste ve profil için kod `EMPLOYEEMASTER`; form ve onay sayfasının kodu yazılırken `page-help-and-keyboard` kuralına göre seçilir. Her
  kod için `Help.{KOD}.Purpose`, `.Audience`, `.Step{n}`, `.Step{n}Title`, yedi dilde.
- Tur: **tur yok** (beş akıştan biri değil).

## Known Defects

Kod 2026-12-24'te okunarak doğrulandı; çalıştırılmadı. Hepsi **duruyor**. Yollar `services/Diten.HcmService/src/` altındadır.

| Kusur | Kanıt | Kapanışı |
|---|---|---|
| F-1 Dış servisin her 2xx yanıtı "geçerli" sayılıyor; bozuk gövde de geçiyor | `GatewayReferenceValidationClient.cs` (yaklaşık 118-140) | DL-1, AC-10 |
| F-2 Doğrulama istekteki kimlikleri ölçüyor, taslaktakini değil; alan değişince sonuç eski kalıyor | `ValidateDraftReferencesHandler.cs`, `PatchEmployeeDraftHandler.cs`, `EmployeeDraftHandlerHelpers.cs` | DL-1 (komut kalkar), DL-4, AC-29 |
| F-3 Hassas alan koruması eksik ve yalnız üst düzey; sahibi kendi girdiği doğum tarihini göremiyor | `EmployeeDraftPayloadGuard.cs`, `EmployeeDraftMapper.cs` | DL-1, AC-4, AC-6 |
| F-4 Denetim yalnız günlüğe yazılıyor, aktör boş; merkezi istemciyi kullanan yok | `DraftAuditService.cs` | DL-1, AC-2…AC-4 |
| F-6 Deneme verisi komutu silinmiş kaydı diriltebiliyor; yalnız ortam adıyla korunuyor | `EmployeeSmokeFixtureRepository.cs`, `EmployeeSmokeFixturesController.cs` | DL-1 (kaldırılır), AC-9 |
| F-13 On dört anahtar ekili, çoğunun karşılığı yok; Viewer çalışan listesini görebiliyor | `DataSeeder.cs:34-57` (AuthService) | Ö-6, AC-11 |
| F-14 `workflow-decisions` ucunda izin yok (409 döner) | `EmployeeDraftsController.cs` | DL-1 (kaldırılır), AC-9 |
| F-15 Yetkisiz kullanıcıya iskelet çiziliyor | `Views/HCM/Employees/{Create,Index}.cshtml`, web denetleyicisi | DL-2, AC-13 |
| F-16 "Bul, yoksa ekle" yarışı; hiç dizin kurulmuyor | `CreateEmployeeDraftHandler.cs`, `Persistence/**` | DL-1, AC-5 |
| BL-324 Kiracıyı başlık belirliyor, JWT yalnız çelişkiyi yakalıyor | `TenantResolutionMiddleware.cs` | DL-1, AC-1 |
| Taslak 30 günde doluyor, sahibi yok | `EmployeeDraftSession.cs` | DL-1, AC-6, AC-7 |

F-5 (onaysız yazılmış liste ve profil kodu): kod DL-2 kapsamına alınır ve orada kabul edilir.

## Open Decisions (Owner)

| No | Karar | Öneri |
|---|---|---|
| A-1 | Kullanıcı ↔ kişi bağını hangi modül tutar (eski K-1); sonradan bağlama ikinci onay ister mi | MOD-0360, kullanıcı kaydında `PersonId`; Blueprint kullanıcı kimliği bağlarını orada sayar. Bağ tek başına yetki vermediği için ikinci onay istenmez; ayrı izin ve denetim yeter |
| A-2 | Onay dilimi FU06 DL-4 ve DL-5 bitmeden çıkar mı | Hayır. Onlar olmadan gerekçe ve ad onay motorunun ortak geçmişine sızabilir |
| A-3 | Yanlış onaylanmış, başlamış çalışan nasıl düzeltilir (BL-677 gelene dek) | Seçenek 1; aşağıda |
| A-4 | İK rolleri bütün şirketleri görür mü; üç yeni izin anahtarı | Evet, ayrı ve yalnız açıkça verilen izinle; üç öneri anahtar kabul |
| A-5 | Çalışan kodunun üç harfi ve öneki; numara ne zaman alınır | `EMP`, şirketten bağımsız grup öneki (`{GRUP}-EMP-000042`; kural tablosunda çakışma görülmedi). Numara ilk gönderimde ayrılır, onayda görünür; iptal edilen istek sırada boşluk bırakır |
| A-6 | Taslaklar listede görünür mü | Evet, prototipteki gibi; düzenleme yalnız sahibindedir |
| A-7 | Kişisel e-posta ve telefon profilden düzeltilsin mi | Evet: iki alan, tek komut, geçmişe yazılır. Karar gelene dek salt okunur ve dilimlerde yoktur |
| A-8 | Merkezi denetim kategorisi | Var olan `MasterData`; yeni kategori açılmaz |
| A-9 | Hatırlatma, süre aşımı ve "bekleyen işler" sayfası ilk sürüme girer mi | Hayır. Görev Merkezi satırı, "Onayımı bekleyen" görünümü ve formdaki geri çevirme gerekçesi yeter; süreç belgesine fark olarak yazılır |
| A-10 | Çalışan türü, sözleşme türü ve çalışma biçimi listesi nerede durur (eski K-7) | İlk sürümde modülde sabit; kiracının ekleme yapması MOD-0048 ile sonra |
| A-11 | İptal edilmiş taslaktaki kişisel veri ne kadar saklanır | Süre hukukça belirlenir; o güne dek silinmez, yalnız geçmiş izni olan görür |
| A-12 | İzin modülü (MOD-0280-FU02) çalışan özetini okumak ister; okuma sözleşmesi v0.3 dondurulmadı ve bu paketin dilimlerinde yoktur | İzin 10 Ocak'ta gerçek veriyle istenecekse DL-8'den sonra, iki okuma ucuyla sınırlı ayrı bir dilim onaylanır |

**A-3 seçenekleri**

1. **Hatalı kayıt kapatma (öneri).** Bir kullanıcı (`change_status`) nedenle ister, **başka** bir kullanıcı (`approve`) bu modülde doğrular;
   istihdam "İptal edildi (kayıt hatası)" olur, pozisyon boşalır. Çalışan kaydı ve numara kalır; doğrusu normal yoldan yeniden girilir
   ve başlangıç geçmişse onayla hemen aktif olur. Hiçbir alan ekrandan değiştirilmez. Sınırı: yanlış **ad ya da doğum tarihi**
   bununla düzelmez. Süreç K2 ve X5'e istisnadır. Tahmin 2–3 saat; kabul edilirse DL-6'ya kabul maddeleri ve denetim satırıyla eklenir.
2. **Elle veri düzeltme.** Kayıt başına yazılı karar, önce deneme koşusu, öncesi ve sonrası saklanır, geçmişe satır eklenir. Ekran istemez;
   ama canlı veriye elle dokunur, işletmeciye bağlıdır ve sayı artınca yürümez.

Her iki durumda da onay sayfasındaki uyarı (AC-33) hatayı baştan azaltır.

## Ready-for-dev Checklist

- [x] Front matter, layout, dosya düzeni, doğrulama, hata yolları, yetki, Gateway, denetim ve dilim bölümleri yazıldı
- [x] Kimlik ön kontrolü çıkış 0 (2026-12-24)
- [ ] A-4, A-6, A-8, A-10 kararlı (DL-1…DL-3 için)
- [ ] A-1, A-2, A-3, A-5, A-7, A-9 kararlı (DL-4 ve sonrası için)
- [ ] Ö-1…Ö-9 için XMC-001 izinleri kayıtlı; Ö-1 taşıma yolu belli
- [ ] `EMP` satırı kayıt kodu kuralına sahip onayıyla girdi
- [ ] Süreç belgesindeki farklar süreç sahibine iletildi
- [ ] `execution/domains/human-capital-management/domain-config.md` ("yalnız P2 dilimi onaylı" cümlesi) bu pakete göre güncellendi
- [ ] `module-id-registry.md` ve `module-implementation-status.md` satırları Control Tower'ca denetlendi (MOD-0251'in kendi satırı aramada çıkmadı)
- [ ] Bağımsız inceleme yapıldı; status `approved` ya da `ready-for-dev`

## Implementation Notes

- **Plan kaynağı:** plan satırı verilmedi; dilim tablosundaki değerler bu yüzden "yok"tur.
- **Numara neden gönderimde ayrılır:** kayıt kodu servisi kullanıcının JWT'sini ister; Görev Merkezi'nden ya da arka plandan gelen kararda
  kullanıcı yoktur. Yineleme anahtarı istek kimliğidir; kişinin var olan numarası varsa yeni numara alınmaz.
- **Karar nasıl gelir:** HCM kararı çeker, motor itmez. Onay sayfası karardan hemen sonra, arka plan işi düzenli aralıkla
  `terminal-decision-evidence` ucunu okur (MDM emsali). Olay tüketicisi bu sürümde gerekmez.
- **Gerekçe:** önce HCM'de, karar niyetine (istek, gönderim no, aktör) bağlı saklanır; sonra motora yalnız sabit neden kodu gider. Ortak bir
  ekrandan gerekçesiz geri çevirme gelirse istek yine taslağa döner ve "gerekçe girilmedi" yazılır.
- **Onayın işletilme sırası:** yeniden denetim → kişiyi aç ya da etkinleştir → (DL-8) hesabı bağla → tek Mongo işleminde çalışan, istihdam,
  istek durumu, geçmiş ve giden kutu. Her adım aynı anahtarla tekrarlanabilir. Son adım kalıcı reddedilirse bağ çözülür ve yeni açılmış kişi
  pasifleştirilir.
- **Bilinen sınırlar:** dizindeki elle pozisyon ataması bu kayıttan türetilmez, ikisi ayrışabilir (BL-071); şirket sonradan kapatılırsa çalışan
  kaydı değişmez; DL-8'e dek konu kişi denetimi e-posta eşleşmesine dayanır; motor "onaylandı" gösterirken kayıt "işletilmedi" olabilir,
  neden geçmiştedir.
- **Kural metni farkı:** AUD-001 2026-12-17'de ortak ileticinin geldiğini yazar; `module-pack-standard.md:378-379` eski cümleyi taşır. Bu paket
  AUD-001'e uyar.

## Taşınmayanlar ve nedeni

Metinleri `a1a6526d4` sürümündedir.

| Eski içerik | Neden taşınmadı |
|---|---|
| K-2 olay adları; dışa olaylar | İlk sürümde tüketici yok; A-12 ile birlikte ele alınır |
| K-3 kendi özetini okuma, K-4 zamanlanmış eşitleme kimliği | İzin okuma sözleşmesine ait (A-12); HCM'in kendi servis kimliği Ö-3'tedir |
| K-5 `seniorityDate`, `ftePercent` | İlki "ilk işe giriş tarihi" oldu; ikincisi kapsamda yok |
| K-6 çalışma yeri | BL-674 |
| K-8 onay zinciri kaynağı | Bu modül için süreç K9 ve K13 yanıtladı (istihdam kaydı); izin onayının kaynağı İzin paketinin işidir |
| K-9 gün sınırı | Süreç K16 yanıtladı: kiracı saat dilimi |
| F-12 `HumanCapitalService` içindeki `EmployeeProfileProjection` ile sınır | Bu sürüm o servise dokunmaz ve onu okumaz; MOD-0298 paketi açılınca karar ister |
| AE-1 iletici kilidi | İletici geldi; DL-1 bağlar |
| AE-2, AE-3, AE-5 (ret kaydı, alan adları, numara) | Ret kaydı iletici ile karşılandı; değişen alan adları için ileticide alan görülmedi, ayrıntı kendi geçmişimizde; numara merkezi ize yazılmaz |
| OWN (İK'da modül dağılımı) | Karar verildi: `hcm-ct-ownership-01.md` |
| HRF `origin/hr-future` kimlik çakışması | Ana dalı engellemez; o dal alınırken ele alınır |
| MOD-0299 uzlaşması, servis yerleşimi ve port gerekçesi, P0–P4 bölümleri, kanıt ve kapanış kayıtları | Tarihçe; servis ve port kuruldu |
| Veri kalitesi kuyruğu, evrak bağı, dışa aktarma, genel durum değiştirme, işten çıkış, kimlik no belirteci | Kapsam dışı; izin anahtarları durur, uç açılmaz |
| Çalışan bağı sözleşmesi v0.3 (`docs/analysis/contracts/drafts/hcm-core-employee-link-v0.3-proposal.md`) | Dondurulmadı; bağ ilkesi (`bag-kisi`) taşındı, okuma uçları A-12 |

## Follow-up Items

- BL-670…BL-677, BL-441 ve BL-452 (Ownership and Boundaries); BL-677 gelene dek A-3.
- BL-071: dizindeki pozisyon atamasının istihdam kaydından türetilmesi.
- Yöneticinin ekibini görmesi, birime göre daraltılmış İK görünümü, hatırlatma ve bekleyen işler sayfası.
- Adım başına rozet (AC-26) bırakılırsa BL-676 ile birlikte.
- Çalışan özetini okuma uçları (A-12).
