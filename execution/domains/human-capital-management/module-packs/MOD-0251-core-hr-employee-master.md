---
id: MOD-0251
name: Core HR / Employee Master
domain: human-capital-management
service: Diten.HcmService
shell: tenant
golden_reference: compact
data_mode: server
entity_base: EntityBase
status: ready-for-dev
owner: ali.tufanoglu
branch: feature/hr/platform-backbone-hr-source-readiness-new
started: 2026-06-17
target: 2027-01-10
form_field_count: 18
---

# MOD-0251 - Core HR / Employee Master

> Revision 6, önceki metin: git `a1a6526d4`. `ready-for-dev` incelemeye hazır demektir; sahibin bu sürüme «onayla» sözü ve onay satırı olmadan kod yazılmaz. Önceki revizyonlardan taşınmayanlar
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
| Hatırlatma, "bekleyen işler" sayfası, K30 bildirimleri | Var | Yok | Yok (A-9) |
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
`LinkEmployeeAccountCommand`, `FinalizeEmployeeDraftSubmissionCommand` (sistem), `FinalizeEmployeeDraftWithdrawalCommand` (sistem).

**Sorgular:** `SearchEmployeesQuery`, `GetEmployeeQuery`, `GetEmployeeHistoryQuery`, `GetEmployeeDraftQuery` (yalnız sahibi),
`GetEmployeeDraftSummaryQuery`, `GetEmployeeDraftHistoryQuery`, `SearchLinkableAccountsQuery` (DL-8),
`CheckEmployeeDraftQuery` (eksikler, tarih kuralları, benzer kişiler), `GetEmployeeDraftApprovalQuery`,
`GetEmployeeDraftOptionsQuery` (boş pozisyonlar, yönetici), `GetDirectoryUsageQuery` (yalnız servisler arası),
`GetEmploymentSummaryQuery` (DL-9).

**Kaldırılacak komutlar (uçlarıyla):** `ValidateDraftReferencesCommand`, `ReviewEmployeeDraftCommand` (yerine `CheckEmployeeDraftQuery`),
`ConsumeWorkflowDecisionCommand`, `EnsureEmployeeSmokeFixtureCommand`, `CleanupEmployeeSmokeFixtureCommand`.

## Entity Fields

Ortak alanlar `EntityBase`'tedir: kimlik, `TenantId`, oluşturma ve değiştirme izi, `IsDeleted`, `DeletedAt`, eşzamanlılık sürümü.
Bugün HCM'de `EntityBase` sınıfı yoktur, alanlar her varlıkta elle yazılıdır ve `EmploymentRecord`'da oluşturan ile değiştiren yoktur;
sınıfı DL-1 ekler. İş alanlarına `Version` adı verilmez.

**İstek — `EmployeeDraftSession`**

| Alan | Tür | Not |
|---|---|---|
| `OwnerUserId` | Guid | Taslağı açan; JWT'den; değişmez |
| `RequestStatus` | enum | `Draft`, `Submitting`, `PendingApproval`, `Withdrawing`, `Approved`, `Cancelled`; elle yazılmaz. `…ing` ara durumları ekranda "Onay bekliyor (işleniyor)" görünür |
| `SubmissionNo` | int | Her gönderim niyetinde artar; onay işini ve yineleme anahtarını ayırır |
| `UnconfirmedSubmissionNo` | int? | Taslağa dönülürken motordaki sonucu kesinleşmemiş gönderim; yeni gönderim ve iptal önce onu sorar |
| `WorkflowInstanceId`, `ApprovalTaskId`, `SubmittedAtUtc`, `CandidateUserIds` | Guid?, Guid?, tarih?, liste | O anki gönderime ait; güvenilir iptal ilk ikisini ister |
| `LegalEntityId`, `PlannedStartDate`, `WorkerType` | Guid?, gün?, kod? | Adım 1 |
| `RequestedAccountUserId` | Guid? | Adım 1 "Sistem kullanıcısı"; yalnız istekte durur, `Employee`'ye geçmez |
| `LegalFirstName`, `LegalMiddleName`, `LegalLastName`, `DateOfBirth`, `WorkEmail` | metin?, gün?, metin? | Adım 1 |
| `OrganizationUnitId`, `PositionId`, `ContractType`, `ContractEndDate`, `WorkMode`, `ProbationEndDate`, `FirstHireDate` | Guid?, kod?, gün? | Adım 2 |
| `PersonalEmail`, `MobilePhone` | metin? | Adım 3 |
| `LinkedEmployeeId`, `LinkedPersonId`, `IsOpen` | Guid?, bool | "Aynı kişi" kararı; kişinin tek açık isteği tekil dizinle korunur |
| `SimilarPersonDecision`, `SeenCandidateKeys` | enum?, liste | `SamePerson` / `DifferentPerson`; görülen adayların kimlikleri |
| `ReservedEmployeeNumber` | metin? | İlk gönderimde ayrılır, kesinleştirmede yazılır; onaya dek kullanıcıya gösterilmez |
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
kısmi (`EmployeeId`) ve (`PositionId`), `IsOpen = true` koşuluyla; istekte tekil kısmi (`LinkedPersonId`), alan doluyken ve istek açıkken
(`IsOpen`: durum `Approved` ya da `Cancelled` değil); arama için (`EmploymentStatus`, `StartDate`),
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
- `tests/architecture/audit-ledger/Diten.HcmService.md` ve `tests/architecture/TenantArchitecture.ArchitectureTests/AuditTrailStandardTests.cs`
  içindeki yalnız HCM satırı (borç yalnız azalır)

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
| Ö-1 | MOD-0023-FU06, onay motoru | FU06'nın paketi, karar kaydı ve DL-1…DL-3 kodu (41 dosya) yalnız `ERP-vNext-deneme-0359` deposunda, dal `lane/mod-0023-restricted-content` @ `e604ddb08`. Bu dosyalar ortak ata `ce376a66f`'den beri ana dalda değişmedi. DL-4 ve DL-5 (19 madde) hiçbir dalda bulunmadı | Paket ve onayı ile DL-1…DL-3 **taşınır, yeniden yazılmaz**; DL-4 (kısıtlı başlatma, güvenilir iptal, kurtarma) ve DL-5 (görev eylemlerinde serbest metin reddi) yazılır; izin denetimi değişikliği (A-17, seçenek 1 kabul edildi) de buradadır ve FU06 paketine **yeni sürüm** ve onay ister | DL-4 | 11–17 saat |
| Ö-2 | MOD-0040-FU02, kayıt kodu | `POST /api/internal/record-codes/allocate` var; kapalı listelerde İK servisi ve çalışan türü yok (`TrustedRecordCodeCredentialAuthenticator.cs`, `TransactionOwnedAuditSourceServices.cs`) | Tür `EMP`, grup öneki, İK çağıran bağı, istenen izin `mod0251.employee.submit`; kural dosyası §3 satırı (A-5) | DL-4 | 1–2 saat |
| Ö-3 | MOD-0018, kimlik servisi | Kapalı servis–kitle tablosunda İK yok (`ServiceIdentityTokenAudiencePolicy.IsAllowedPair`); belirli izinleri taşıyan kullanıcıları listeleyen uç görülmedi. Etkin kullanıcının e-postası hazır (`internal/users/contacts`). Kimlik servisi istemci başına **tek** kitle verir | Dört çift, dört ayrı istemci ("Servis kitleleri", aşağıda); önce dizin çifti; onaylayıcı adayları; "bu kullanıcı şu izinleri taşıyor mu" | DL-3 (dizin çifti), DL-4, DL-5, DL-6 | 6–9 saat |
| Ö-4a | MOD-0288, sistem okuması | Uçlar yalnız kullanıcı izniyle okur. Kişi araması `platform.person.search` ister; bu anahtar tohumda ve bildirimlerde yoktur, kendiliğinden platform kapsamıyla açılır ve kiracı rolüne **verilemez** | **Kişi arama** (ad; pasifler isteğe bağlı), pozisyon, birim ve elle atamayı servis kimliğiyle okuma; yalnız dizin kitlesi ve `Diten.HCM` adı | DL-3 (kişi arama), DL-5 | 3–4 saat |
| Ö-4b | MOD-0288, kişi yazma | `PersonsController` yalnız okur, arar, doğrular; arama durum verilmezse pasifleri de döndürür | Sistem adına kişi açma, etkinleştirme, pasifleştirme (istek kimliğiyle tekrarsız); yalnız dizin kitlesi ve `Diten.HCM` adı; pasifler varsayılan aramada gizli | DL-5, DL-6 | 3–5 saat |
| Ö-4c | MOD-0288, kullanım koruması (X17) | Koruma yok | Aşağıdaki "Dizin koruması"; DL-6'nın sorgusunu çağırır, bu yüzden **DL-6'dan sonra** yazılır; kabulü kendi paketinde, her yol için ret ve HCM'siz kiracıda geçiş | Hiçbirini; gerçek çalışan girilmeden önce biter | 3–4 saat |
| Ö-5 | Platform kiracı ayarı | Saat dilimi `WorkingHoursProvider` içinde çözülüyor; servisler arası uç yok | Okuma ucu, aynı çözüm sırasıyla (ayar, varsayılan, UTC) | DL-5, DL-6 | 0,5–1 saat |
| Ö-6 | MOD-0018, izinler | 14 anahtar ekili (`DataSeeder.cs:34-57`): Admin hepsini, Viewer `search`, `view`, `view_status_history` taşıyor | Üç yeni anahtarın eklenmesi ve `ExplicitGrantOnlyPermissions` listesine alınması | DL-2, DL-3, DL-8 | 1–2 saat |
| Ö-7 | Hesap bağı (K-1), MOD-0360 (A-1) | Kullanıcı kaydında kişi alanı yok | İki yönde tekil Kullanıcı ↔ Kişi bağı; bağlama, çözme, bağı olmayan kullanıcıyı arama; denetim | DL-8, DL-9 | 3–5 saat |
| Ö-8 | MOD-0024, Görev Merkezi | Her onay satırına geri çevirme, "bilgi iste" ve not alanlı devir de üretiliyor (`WorkItemProjectionService.cs`, `BuildActionableActions`); başlığı sahibi modül çözüyor (`IApprovalSourceResolver`) | İşe giriş türü için çözücü (kişi adı döndürmez); kısıtlı türde (`restrictedContent`) geri çevirme ve "bilgi iste" üretilmez, devirde not alanı olmaz | DL-7 | 2–4 saat |
| Ö-9 | Platform, modül kaydı | `HcmEmployeeMasterManifestProvider.cs`: tek sayfa, iki izin | Sayfa ve eylemlerin güncel listesi | DL-2 | 0,5–1 saat |
| Ö-10 | MOD-0220, şirket denetimi | `lookup-validation` ucu `mdm.legal-entities.read` kullanıcı izni ister (`LegalEntitiesController.cs:50-51`); MDM tek JWT şeması kabul ediyor | Aynı denetimin servis kimliğiyle okunması | DL-5 | 1,5–3 saat |

**Tahmin gerekçesi.** Ö-1: 19 madde altı yazım noktasına dokunur, sabotaj testi ister; taşımanın kendi yeşil koşusu vardır. Ö-3, Ö-10: yeni kitle ve
iki tarafta ret testleri. Ö-4: üç ayrı iş, yeni bir yazma yolu. **Paralel gidemez:** Ö-3, Ö-6, Ö-7 (kimlik servisinin aynı dosyaları); Ö-1, Ö-2,
Ö-4a…c, Ö-5, Ö-8, Ö-9'un ortak Platform dosyalarına (bağımlılık kaydı, katalog, izin) dokunan kısımları.
**Başlama sırası.** DL-1 yanında, izinleri alınmış üç hat açılabilir: Platform (Ö-1; yanında Ö-5), kimlik (Ö-3, önce dizin çifti; sonra Ö-6 ve Ö-7), MDM (Ö-10; kitle adı
Ö-3 ile baştan sabitlenir). **Ö-4a ve Ö-4b, Ö-1'in DL-1…DL-3'ü taşındıktan sonra başlar** (FU06 DL-4 ve DL-5
beklenmez): ikisi de servis belirteci kabulüne dokunur ve Ö-1
`TrustedServiceTokenValidationExtensions.cs`'yi değiştirir. **Ortak dosya riski:** `AuditTrailStandardTests.cs` bütün servislerin borç sayısını tek yerde
tutar; DL-1 HCM'i 8'den 0'a indirir, aynı anda başka hat sayı değiştirirse çakışır. **DL-1 ve DL-2 hiçbir servis kimliğini beklemez;** DL-3'ün kabulü Ö-3'ün dizin çiftini ve
Ö-4a'yı bekler, yazımı sahte sunucuyla önce başlayabilir.

**Servis kitleleri** (bir kitle, bir alıcı, bir amaç; adlar **[öneri]**, kesin ad Ö-3'te)

| İstemci → alıcı | Kitle | Ne için |
|---|---|---|
| HCM → Platform | `TRUSTED_WORKFLOW_CONSUMER` (var) | Yalnız onay motoru |
| HCM → Platform | `TRUSTED_ORGANIZATION_DIRECTORY_CONSUMER` **[öneri]** | Dizin okuma, kişi arama ve kişi yazma |
| HCM → MDM | `TRUSTED_MDM_REFERENCE_CONSUMER` (kimlik servisinde var; MDM'de kabul eden uç bulunmadı) | Şirket denetimi |
| Platform → HCM | `TRUSTED_HCM_DIRECTORY_USAGE_CONSUMER` **[öneri]** | Kullanım sorgusu; DL-9 için ayrı kitle |

Alıcı, kitle ile birlikte servis adını da denetler. İş akışı belirteci dizinde kabul edilmez: aynı kitleyi `Diten.MDM` de taşıdığı için ona kişi açma
yolu açılırdı. Her çift kiracı başına servis hakkı da ister (`service-trust-chain-runbook.md`, `Tenants[]`).

**Her dış çağrı: kim, hangi kimlik ve izinle, bugün verilebiliyor mu** (HCM çağıran, aksi yazılmadıkça)

| Çağrı | Alıcı | Ne zaman | Kimlik ve izin | Bugün verilebilir mi |
|---|---|---|---|---|
| Birim, pozisyon, elle atama okuma | MOD-0288 | Liste, form, gönderim | Kullanıcının JWT'si; üç dizin okuma izni | Evet (kiracı kapsamında ekili) |
| Kişi arama | MOD-0288 | Form, gönderim, karar anı | Servis belirteci (dizin); kullanıcıdan dizin izni **istenmez**, HCM ucu `create_draft` ve kiracı geneli ister | Hayır: Ö-3, Ö-4a |
| Birim, pozisyon, elle atama okuma | MOD-0288 | Karar anı, arka plan | Servis belirteci (dizin) | Hayır: Ö-3, Ö-4a |
| Kişi açma, etkinleştirme, pasifleştirme | MOD-0288 | Karar anı, iptal | Servis belirteci (dizin) | Hayır: Ö-3, Ö-4b |
| Şirket denetimi | MOD-0220 | Form, gönderim | Kullanıcının JWT'si; `mdm.legal-entities.read` | Evet |
| Şirket denetimi | MOD-0220 | Karar anı | Servis belirteci (MDM) | Hayır: Ö-3, Ö-10 |
| Onay başlatma | MOD-0023 | Gönderme | Servis belirteci (iş akışı) + gönderenin JWT'si; izin `mod0251.employee.submit` (A-17) | Hayır: Ö-1, Ö-3 |
| Onay iptali | MOD-0023 | Geri çekme, geç iş | Servis belirteci (iş akışı) + başlatanın JWT'si; ayrı izin aranmaz, başlatan olmak yeter | Hayır: Ö-1, Ö-3 |
| Başlatma sonucu, iptal ön denetimi, karar kanıtı | MOD-0023 | Kesinleştirme, arka plan | Servis belirteci (iş akışı) | Hayır: Ö-1, Ö-3 |
| Onaylama, geri çevirme | MOD-0023 | Onay sayfası, Görev Merkezi | Onaylayanın JWT'si; `platform.workflow.tasks.approve` / `.reject` ve motorda aday olmak | Evet; metin reddi Ö-1 |
| Hesap e-postası | AuthService | Form, gönderim, karar anı | Servisler arası iç anahtar | Uç var; HCM'in adres ve anahtar ayarı yeni |
| Onaylayıcı adayları, izin denetimi | AuthService | Gönderim, karar anı | Servisler arası iç anahtar | Hayır: Ö-3 |
| Bağsız hesap arama; bağ yazma, çözme, okuma | AuthService | Form, karar anı, profil, DL-9 | Servis kimliği (yöntemi Ö-7 seçer); HCM ucu `create_draft` ya da `link-account` ister | Hayır: Ö-7 |
| Çalışan numarası | MOD-0040-FU02 | İlk gönderim | İK'nın kendi kimlik bilgisi + gönderenin JWT'si; `mod0251.employee.submit` | İzin evet; tür ve bağ hayır: Ö-2 |
| Kiracı saat dilimi | Platform | Karar anı, gün başı | Servisler arası iç anahtar | Hayır: Ö-5 |
| Denetim iletimi | MOD-0021 | Arka plan | Servisler arası iç anahtar (ortak iletici) | Evet |
| Pozisyon ve birim kullanımı | **HCM alıcı**, Platform çağırır | Dizin değişikliği | Servis belirteci (kullanım); HCM bugün kabul etmiyor (`Program.cs:57-58`) | Hayır: DL-6, Ö-3 |
| Çalışan özeti | **HCM alıcı**, İzin çağırır | İzin talebi, hak girişi | DL-9'da | Hayır: DL-9 |

**Dizin koruması (X17, Ö-4c).** Açık istihdamı olan pozisyonda arşiv, silme, durumu "açık" dışına alma, bitiş yazma, başlangıcı istihdamdan
sonraya alma ve birim değiştirme; açık istihdamı olan birimde arşiv, silme, durum değiştirme, bitiş yazma ve şirket değiştirme reddedilir ve
kullanan çalışan sayısı gösterilir. Bugünkü yazma yolları: iki denetleyicinin `PUT`, `archive` ve `DELETE` uçları.
*HCM kullanmayan kiracı:* Platform önce kiracının çalışan modülü hakkına bakar; hak yoksa HCM'e sormaz ve değişikliğe izin verir. Hak varsa ve
HCM yanıt vermezse değişiklik reddedilir. Hakkı kaldırılan kiracıda koruma kalkar.

Hazır: ortak denetim ileticisi `Diten.BuildingBlocks.CentralAudit` (örnek `InventoryCentralAuditScope.cs`); karar okuma emsali
`PlatformProductIdentityWorkflowClient.cs` ve `ProductIdentityWorkflowRecoveryWorker.cs` (MDM).

## Runtime Constraints

1. **Kiracı.** Kiracının tek kaynağı doğrulanmış JWT'dir; başlık yalnız JWT ile aynıysa kabul edilir, farklıysa 400 (BL-324). Her
   sorgu `TenantId` ile sınırlıdır; başka kiracının kaydı 404. Arka plan işi kiracıyı işlediği kayıttan alır.
2. **Veri kapsamı (SEC-002).** Liste, profil, geçmiş ve taslak okuması kiracının **bütün** şirketlerini açar; bu yüzden ayrı
   bir izin ister (yeni anahtar `mod0251.employee.read-tenant-wide`, A-4). İzin yoksa liste boş, tekil kayıt 404. Tam taslağı yalnız sahibi okur; başkası özetini görür (Layout & Shell Contract). Taslak açma, benzer kişi
   araması ve onaylayıcı adayı olma da bu izni ister: üçü de başka çalışanların bilgisini gösterir. Birime göre daraltılmış görünüm yoktur.
3. **Tek işlem.** Bir komutun iş kaydı, geçmiş satırı ve denetim giden kutusu aynı Mongo işlemindedir. Biri yazılamazsa hiçbiri
   yazılmaz ve kullanıcı denetimli bir hata alır.
4. **Eşzamanlılık.** Her değişiklik beklenen sürümle gelir; eski sürüm 409. Karar işletme kiracı başına sıraya girer: işlem, kiracının tek
   kilit belgesini günceller ve benzer kişi aramasını aynı işlemde yineler.
5. **Servisler arası adımlar tekrarlanabilir.** Anahtar, istek kimliği, `SubmissionNo` ve işlem adından **türetilmiş GUID**'dir (aynı
   girdi aynı GUID); düz birleşik metin kısıtlı motorda 400 alır. Sıra hep: önce niyet kaydı, sonra dış çağrı, sonra kesinleştirme.
6. **Kapalı-başarısız.** Yetki, şirket, birim, pozisyon, kişi araması, aday ya da karar okunamıyorsa işlem yapılmaz; "geçerli" sayılmaz. Karar anında
   okunamazsa istek `PendingApproval` kalır ve arka plan işi yeniden dener; taslağa döndürülmez.
7. **Gün.** Tarihler gün olarak tutulur; "bugün" kiracı saat dilimiyle bulunur (K16).
8. **Kişisel veri.** *Hassas alanlar* doğum tarihi, kişisel e-posta ve cep telefonudur; iş e-postası değildir. Günlüğe, denetime, hata gövdesine, adres satırına ve onay motoruna kişisel veri yazılmaz. Saklama, hassas okuma ve
   okuma izi kuralları A-13'tedir (karar verildi, 2026-12-24).
9. **Dışa aktarma kapalı.** Sunucuda uç yoktur; tabloda `exportPermitted: false` açıkça verilir. İçe aktarma yoktur.
10. **Dil ve yetkisiz ekran.** Yedi dil (en, tr, fr, es, zh, ar, ru); yetkisiz kullanıcıya kabuğun içinde tek açıklama
    (`_AccessDenied`), iskelet ve yönlendirme yok (UAS-001).

## Layout & Shell Contract

- Bütün sayfalar açıkça `Layout = "_LayoutTenantShell";` yazar.
- Menü anahtarları: `Nav.Domain.HUMANCAPITAL`, `Nav.Module.HCMEMPLOYEEMASTER`, `Nav.Page.EMPLOYEEMASTER` (üçü de var).

| Adres | Sayfa | İzin |
|---|---|---|
| `/HCM/Employees` | Liste | arama + kiracı geneli |
| `/HCM/Employees/Create` | Yeni çalışan formu | taslak açma + kiracı geneli |
| `/HCM/Employees/Edit/{draftId}` | Aynı form, var olan taslak | taslağın sahibi |
| `/HCM/Employees/Details/{id}` | Profil | görme + kiracı geneli |
| `/HCM/Employees/Requests/{draftId}` | İstek özeti, salt okunur (başkasının taslağı, bekleyen ya da iptal edilmiş istek) | görme + kiracı geneli |
| `/HCM/Employees/Approval/{draftId}` | Onay sayfası | `approve` + kiracı geneli; karar için aday olmak |

**İstek özeti.** Alanlar: ad soyad, durum, taslağın sahibi, şirket, birim, pozisyon, yönetici, başlangıç, çalışan türü, sözleşme türü ve bitişi, çalışma
biçimi, iş e-postası, gönderim tarihi. Doğum tarihi, kişisel e-posta ve cep telefonu yalnız `view_sensitive` ile; yoksa yanıtta da yoktur. Geçmiş
bölümü `view_status_history` ister. İK süreç sahibi "Taslağı iptal et"i buradan, nedenle yapar. Gönderen kendi bekleyen isteğini kilitli formda görür.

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
| `Request.cshtml`, `request.js` | İstek özeti (Compact'a ek) | Yeni |
| `index.js`, `details.js`; `form.js`, `approval.js` | Betikler | Değişecek; yeni |
| `_Draft*.cshtml`, `create-draft.js`, `create-draft.l10n.js` | Teknik kimlik girişli eski form | Kaldırılır (DL-1) |

- `_CreateEditOffcanvas.cshtml` ve `_DetailsQuickView.cshtml` yoktur. Kapılar: `quality-gate-datatable` ve `python3 .antigravity/scripts/verify_datatable_page.py . --area HCM --module Employees --format gaps`.
- Metinler yerelleştirme dosyalarından; tarih `DitenDateField`; alan `.diten-field`; sağdan sola uyum için mantıksal sınıflar.

**Liste.** Sütunlar: çalışan no, ad soyad, birim, pozisyon, yöneticisi, başlangıç, hesap, durum. Hazır görünümler: Hepsi, Taslaklarım,
Onayımı bekleyen, Yakında başlayan. Süzgeç: ad ya da no, birim, durum. Durumlar: Taslak, Onay bekliyor, Başlangıcı bekliyor,
Aktif, İptal edildi. Numara yoksa "onayla verilir". "Hesap" sütunu DL-8'e dek çizilmez. Ada tıklayınca taslak sahibine form,
adaya onay sayfası, ötekilere istek özeti, çalışan satırında profil açılır. İptal edilmiş istek yalnız "İptal edildi" süzgecinde çıkar.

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
  gözetilmeden aynı ad-soyad. Çalışanlarda ve açık isteklerde aranır; dizinde yalnız ada bakılır ve servis kimliğiyle sorulur
  (kullanıcıya dizin arama izni verilmez). Form, gönderim ve karar anında çalışır.
- **Aday varsa karar zorunludur:** "Aynı kişi, eski kaydı kullan" ad ve doğum tarihini kilitler, eski numarayı korur; "Farklı kişi"
  onaylayıcıya gösterilir. Karardan sonra yeni aday çıkarsa karar yeniden istenir.
- **Aday için dönen en az bilgi:** ad soyad, çalışan no, birim, durum ve eşleşme nedeni ("aynı e-posta", "aynı ad ve doğum tarihi"). Doğum tarihi,
  e-posta ve telefon dönmez. Kilitlenen doğum tarihi, kullanıcı aynı tarihi yazmadıysa ve `view_sensitive` yoksa "kayıtta var" diye gösterilir.
- **Konu kişi (K5):** isteğin kişisine bağlı hesap **ya da** istekte seçilen hesap (`RequestedAccountUserId`) **ya da** iş e-postası aynı olan hesap; biri
  tutarsa kullanıcı konu kişidir. Konu kişi gönderemez, aday olamaz, onaylayamaz, iptal edemez ve kendi hesabını bağlayamaz (403). Bağ ve seçilen
  hesap DL-8 ile gelir; o güne dek yalnız e-postaya bakılır.
- **Tek açık iş (K7):** kişinin aynı anda bir bekleyen ya da aktif istihdamı ve bir açık isteği olur; ikisi de tekil dizinle korunur.
- **Boş pozisyon (K9):** o tarihte ve sonrasında başka istihdam yoksa ve dizinde başkasının elle birincil ataması yoksa boştur. Elle atanan
  hesabın e-postası taslaktaki iş e-postasıyla aynıysa pozisyon boş sayılır ve bu onaylayıcıya yazılır.
- **Yönetici (K13):** pozisyon zincirinde yukarı doğru ilk aktif çalışan; hesaplanır, saklanmaz.

## Failure Path to Verify

- **Eksik zorunlu alan** — 400, eksik alan listesi; taslak `Draft` kalır, veri kaybolmaz.
- **Dolu pozisyon** — ön denetimde 409 ve pozisyondaki çalışanın adı (yalnız kiracı geneli izni olana); yarışta tekil dizin ikinciyi reddeder.
- **Aynı kişinin açık isteği ya da istihdamı** — 409; var olan kayıt gösterilir, seçilemez (X1).
- **Onaylayıcı adayı yok** — 409 `HCM_NO_APPROVER`; istek gönderilmez, gönderene neden yazılır (X3).
- **Kendi isteğini onaylama, konu kişi olma, onay izni olmama** — 403; onay düğmesi yerine neden metni.
- **Karar anında kural tutmuyor** — onay işletilmez; istek taslağa döner, neden geçmişe yazılır (X16).
- **Geri çekilmiş isteğe gelen eski karar** — durum değişmez; yalnız geçmişe yazılır (K26).
- **Gönderirken dizin, şirket ya da kimlik servisi yok** — 503; niyet kaydı açılmaz, istek `Draft` kalır.
- **Numara kesin reddedildi** (grup öneki yok ya da uyuşmuyor 409, izin yok 403, 422) — motor çağrılmaz; istek hemen nedeniyle taslağa döner.
- **Gönderme ya da geri çekme yarıda kaldı** — istek ara durumda kilitli kalır; Implementation Notes'taki sırayla kesinleştirilir.
- **Geri çekerken karar verilmiş** — iptal reddedilir; karar işletilir, sahibine "karar verildi" yazılır.
- **Motor kanıtı "tutarsız"** — durum değişmez, sağlık denetimi uyarır; elle bakılır.
- **Günlük iş bir gün çalışmadı** — sonraki çalışmada günü gelmiş bütün kayıtlar aktifleşir; başlangıç tarihi değişmez.
- **Eski sürümle kayıt** — 409. **Başka kiracının kaydı, kiracı geneli izni olmayan** — 404; listede boş sonuç.
- **Denetim giden kutusu yazılamadı** — iş kaydı da yazılmaz. **Platform denetim servisi kapalı** — komut tamamlanır, satır sonra iletilir.

## Authorization Convention

```text
Policy:     [Authorize]                                   // shell: tenant
Permission: [HasPermission("mod0251.employee.{action}")]
Actor:      tenant_user; platform kullanıcısına ayrı kapı yok
```

Var olan anahtarlar (`services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/DataSeeder.cs:34-50`) değişmez; alt çizgili
yazım eski biçimdir, yeniden adlandırılmaz. **[yeni]** satırları bugün kodda yoktur; sahip 2026-12-24'te kabul etti (A-4), Ö-6 ile eklenir.

| Anahtar | Bu sürümde ne açar |
|---|---|
| `mod0251.employee.search` | Liste |
| `mod0251.employee.view` | Profil (Genel, İş ve sözleşme) ve istek özeti |
| `mod0251.employee.view_sensitive` | Profilde doğum tarihi ve İletişim sekmesi (MOD-0314 gelene dek geçici kural, A-13) |
| `mod0251.employee.view_status_history` | Çalışan ve istek geçmişi (gerekçeler dahil); `view_sensitive` yoksa doğum tarihi ve iletişim değerleri gizlenir |
| `mod0251.employee.create_draft` | Taslak açma, kendi taslağını düzenleme ve iptal, benzer kişi kararı |
| `mod0251.employee.submit` | Kendi taslağını gönderme ve geri çekme |
| `mod0251.employee.approve` | Onay sayfası; aday olmak için aşağıdaki öteki üç izinle **birlikte** |
| `mod0251.employee.change_status` | Başlamamış istihdamı iptal |
| `mod0251.employee.read-tenant-wide` **[yeni]** | Bütün şirketlerin çalışanlarını okuma; liste, profil, geçmiş, taslak açma ve adaylık için öteki iznin yanında gerekir |
| `mod0251.employee.cancel-any-draft` **[yeni]** | Başkasının taslağını nedenle iptal (İK süreç sahibi), ayrı uçtan |
| `mod0251.employee.link-account` **[yeni]** | Profilden hesap arama ve bağlama |
| `mod0251.employee.edit_legal`, `.edit_employment`, `.attach_evidence`, `.export`; `mod0251.data_quality.view`, `.resolve` | Bu sürümde hiçbir şey açmaz; uç bağlanmaz |

**Rol başına tam izin** (`e.` = `mod0251.employee.`; kiracı kendi rolüne verir, hazır rol açılmaz)

| İzin | İK uzmanı | İK onaylayıcısı | İK süreç sahibi |
|---|---|---|---|
| `e.search`, `e.view`, `e.view_status_history`, `e.read-tenant-wide` | Evet | Evet | Evet |
| `e.view_sensitive` | Evet | Hayır | Hayır |
| `e.create_draft`, `e.submit`, `e.change_status`, `e.link-account` | Evet | Hayır | Hayır |
| `e.approve`, `platform.workflow.tasks.approve`, `platform.workflow.tasks.reject` | Hayır | Evet | Hayır |
| `e.cancel-any-draft` | Hayır | Hayır | Evet |
| `platform.organization-units.read`, `platform.positions.read`, `platform.position-assignments.read` | Evet | Evet | Evet |
| `mdm.legal-entities.read` | Evet | Evet | Evet |
| `platform.workflow.instances.start` | **Hayır** (A-17) | Hayır | Hayır |

- `platform.person.search` tabloda **yoktur**: kiracı rolüne atanamaz, arama servis kimliğiyle yapılır (Ö-4a). Tablodaki öteki dış izinler bugün kiracı
  kapsamındadır ve atanabilir (`permission-scope-baseline.csv`).
- Bir uç tek işlev izni ister (HCM'de iki `[HasPermission]` "ve" demektir); "ya da" gereken yerde ayrı uç açılır. Aday, sahip ve konu kişi denetimi işleyicidedir.
- Dizin ya da şirket izni eksik kullanıcıya form "şu izin gerekli" der; boş seçim listesi göstermez.
- **Adaylık dört izin ister:** `e.approve`, `e.read-tenant-wide` ve motorun iki izni. `read-tenant-wide` hiçbir role kendiliğinden
  gitmediği için `approve` ekili gelen Admin, biri bilerek vermedikçe aday olmaz ve listeyi göremez (A-14). Viewer için de aynı kapı geçerlidir.
- **Kullanıma alma notu:** bu tablo rol yönetiminden verilmeden liste boş, form kapalıdır; canlı kontrolden önce verilir. Aynı anda gerekenler: kiracının kayıt
  kodu grup öneki (yoksa her gönderim döner), dört servis çiftinin kiracı hakkı, motorun izin listesindeki İK girdisi, HCM'in AuthService adresi ve iç anahtarı.

## Gateway / API Routing Decision

**Ocelot değişikliği gerekmez.** `gateway/Diten.ApiGateway/ocelot.json:2890-2949` dört rotayı taşır; `/employees/{everything}` rotası
`GET, POST, PATCH, DELETE` kabul eder ve aşağıdaki dış yolların hepsini kapsar. Port 5060 (AGENTS §3).

| Yöntem ve yol (`/api/v1/hcm/employees` altında) | İşlem | Durum |
|---|---|---|
| `GET` (kök), `GET /{id}` | Liste, profil | Değişecek |
| `GET /{id}/history` | Geçmiş | Yeni |
| `POST /drafts`, `GET /drafts/{id}`, `PATCH /drafts/{id}` | Taslak; tam okuma ve düzenleme yalnız sahibi | Değişecek |
| `GET /drafts/{id}/summary`, `GET /drafts/{id}/history` | İstek özeti (`view`); istek geçmişi (`view_status_history`); ikisi de kiracı geneli ile | Yeni |
| `GET /drafts/{id}/check`, `GET /drafts/{id}/options` | Eksikler ve benzer kişiler; boş pozisyonlar | Yeni |
| `POST /drafts/{id}/similar-person-decision`, `POST /drafts/{id}/cancel` | Karar; sahibinin iptali | Yeni |
| `POST /drafts/{id}/cancel-any` | Süreç sahibinin iptali (`cancel-any-draft`); aynı komut | Yeni |
| `POST /drafts/{id}/submit` | Gönderme | Değişecek (bugün 409 döner) |
| `POST /drafts/{id}/withdraw`, `GET /drafts/{id}/approval`, `POST /drafts/{id}/decision` | Geri çekme; onay sayfası | Yeni |
| `POST /{id}/employment/cancel`, `POST /{id}/account-link` | Başlamamış istihdam iptali; hesap bağı | Yeni |
| `GET /drafts/{id}/account-options`, `GET /{id}/account-options` | Bağsız hesap arama: formda `create_draft`, profilde `link-account` (DL-8) | Yeni |
| `GET /api/internal/hcm/directory-usage` (kök dışı) | Pozisyon ve birim için X17 sorusu; servis kimliği ister | Yeni; Gateway'e eklenmez |
| `GET /me/employment-summary` | Oturum sahibinin özeti (DL-9) | Yeni |
| `GET /api/internal/hcm/employees/{id}/employment-summary`, `GET /api/internal/hcm/employment-summaries` (kök dışı) | İzin'in servis okumaları (DL-9) | Yeni; Gateway'e eklenmez |

## Acceptance Criteria

- [ ] AC-1 (zorunlu) — [DL-1] Verildi: JWT'si A kiracısı, başlığı B kiracısı olan istek. Yapıldı: herhangi bir uç çağrılır. Beklenen: 400; başlık yokken JWT kiracısı kullanılır; A kullanıcısı B kaydını istediğinde 404.
- [ ] AC-2 (zorunlu) — [DL-1] Verildi: bir yazma komutu. Yapıldı: denetim giden kutusu yazımı hata verir. Beklenen: iş kaydı ve geçmiş satırı da yoktur; yanıt denetimli `Response<T>` hatasıdır.
- [ ] AC-3 (zorunlu) — [DL-1] Verildi: Platform denetim servisi kapalı. Yapıldı: taslak açılır. Beklenen: komut başarılı, giden kutu satırı `Pending`; servis açılınca iletilir ve ikinci satır oluşmaz.
- [ ] AC-4 (zorunlu) — [DL-1] Verildi: doğum tarihi, e-posta, telefon ve gerekçe taşıyan komutlar. Yapıldı: başarı ve ret yolları koşar. Beklenen: merkezi denetim kaydında ve günlükte bu değerlerin hiçbiri yoktur; olay adı vardır.
- [ ] AC-5 (zorunlu) — [DL-1] Verildi: aynı yineleme anahtarlı iki eşzamanlı istek. Yapıldı: taslak açılır. Beklenen: tek kayıt; ikinci çağrı aynı kimliği alır.
- [ ] AC-6 (zorunlu) — [DL-1] Verildi: A'nın taslağı. Yapıldı: aynı kiracıdan, taslak açma izni olan B tam taslağı okumak ve düzenlemek ister. Beklenen: reddedilir (DL-2'nin özet ucu bunu değiştirmez), kayıt değişmez; A kendi taslağını doğum tarihiyle birlikte geri okur.
- [ ] AC-7 (zorunlu) — [DL-1] Verildi: 31 gün önce açılmış taslak. Yapıldı: sahibi açar. Beklenen: taslak düzenlenebilir; süre dolumu yoktur.
- [ ] AC-8 (zorunlu) — [DL-1] Verildi: her taslak değişikliği. Yapıldı: kaydedilir. Beklenen: geçmişe eski ve yeni değerle bir satır eklenir; geçmiş satırını değiştiren ya da silen kod yolu yoktur.
- [ ] AC-9 (zorunlu) — [DL-1] Verildi: yayımlanan uç listesi. Yapıldı: taranır. Beklenen: her iş ucu izin ister; tek istisna gerekçeli `[LoginOnly]` listesidir ve DL-9'a dek boştur; `workflow-decisions` ve deneme verisi uçları hiçbir ortamda yoktur; eski form adresi 404, listede yeni kayıt düğmesi yoktur.
- [ ] AC-10 (zorunlu) — [DL-1] Verildi: 200 dönen ama "pasif", "bulunamadı" ya da bozuk gövdeli dış yanıt. Yapıldı: referans denetlenir. Beklenen: "geçerli" sayılmaz.
- [ ] AC-11 (zorunlu) — [DL-2] Verildi: iki birimde iki çalışan; yalnız `search` ve `view` taşıyan kullanıcı. Yapıldı: liste ve profil istenir. Beklenen: liste boş, profil 404; kiracı geneli izin eklenince ikisi de görünür.
- [ ] AC-12 (zorunlu) — [DL-2] Verildi: çalışanlar ve açık istekler. Yapıldı: hazır görünüm, süzgeç, arama, sıralama ve ikinci sayfa kullanılır. Beklenen: sonuç sunucudan, toplam sayı doğru; çalışan başına bir satır, açık istek başına bir satır.
- [ ] AC-13 (zorunlu) — [DL-2] Verildi: izinsiz kullanıcı. Yapıldı: liste, form ve profil adresi açılır. Beklenen: kabuk içinde 403 açıklaması; başlık, tablo ve düğme çizilmez, yönlendirme yok.
- [ ] AC-14 (zorunlu) — [DL-2] Verildi: `view` olan, `view_sensitive` olmayan kullanıcı. Yapıldı: profil açılır. Beklenen: doğum tarihi, kişisel e-posta ve cep telefonu yanıt gövdesinde de, geçmiş satırlarında da yoktur; Genel ve İş ve sözleşme görünür.
- [ ] AC-15 (zorunlu) — [DL-2] Verildi: çalışan listesi. Yapıldı: araç çubuğu ve sunucu uçları incelenir. Beklenen: dışa aktarma girdisi ve içe aktarma yok; dışa aktarma ucu yok.
- [ ] AC-16 (zorunlu) — [DL-2] Verildi: profil. Yapıldı: başlık ve sekmeler okunur. Beklenen: kişi kimliği, sürüm ve etiket gibi teknik değer görünmez; yönetici K13'e göre bulunur, yoksa "yöneticisi yok" yazar.
- [ ] AC-17 (zorunlu) — [DL-2] Verildi: yeni alanları olmayan eski bir çalışan kaydı. Yapıldı: listelenir ve açılır. Beklenen: hata yok; eksik alan boş görünür.
- [ ] AC-18 (zorunlu) — [DL-3] Verildi: boş form. Yapıldı: son adıma doğrudan tıklanır. Beklenen: adım açılır; eksikler bağlantıyla listelenir; gönderme kapalı, taslağı kaydetme açıktır.
- [ ] AC-19 (zorunlu) — [DL-3] Verildi: üç zorunlu alan dolu. Yapıldı: sayaç okunur, sözleşme "belirli süreli" yapılır. Beklenen: önce 3 / 10, sonra 4 / 11; "süresiz"e dönünce 4 / 10 ve bitiş alanı boşalır.
- [ ] AC-20 (zorunlu) — [DL-3] Verildi: kaydedilmiş yarım taslak. Yapıldı: tarayıcı kapatılıp taslak yeniden açılır. Beklenen: bütün alanlar aynı değerle gelir.
- [ ] AC-21 (zorunlu) — [DL-3] Verildi: `IŞIK ÖZGÜR` adlı çalışan. Yapıldı: `ışık özgür` ve aynı doğum tarihi girilir; ayrıca farklı ad ve aynı iş e-postası girilir. Üçüncü koşuda ad yalnız dizinde, pasif bir kişidedir. Beklenen: üçünde de aday çıkar ve kullanıcıda dizin arama izni yoktur; dizin araması yanıt vermezse taslak kaydedilir, gönderme kapalı kalır; karar verilmeden gönderme kapalıdır.
- [ ] AC-22 (zorunlu) — [DL-3] Verildi: aday listesi. Yapıldı: "Aynı kişi" seçilir. Beklenen: ad ve doğum tarihi kilitlenir; açık isteği ya da istihdamı olan aday seçilemez; yanıtta adayın doğum tarihi, e-postası ve telefonu yoktur.
- [ ] AC-23 (zorunlu) — [DL-3] Verildi: seçili birim ve başlangıç tarihi. Yapıldı: pozisyon listesi açılır. Beklenen: yalnız o birimin boş ve açık pozisyonları vardır; seçince yönetici salt okunur dolar.
- [ ] AC-24 (zorunlu) — [DL-3] Verildi: başkasının taslağı. Yapıldı: istek özetinden ve doğrudan uçtan iptal istenir. Beklenen: `cancel-any-draft` izni olmayan reddedilir; izni olan nedenle iptal eder; nedensiz iptal 400.
- [ ] AC-25 (zorunlu) — [DL-3] Verildi: yedi dil. Yapıldı: form ve liste açılır. Beklenen: eksik anahtar ve yazılı kalmış metin yok; Arapçada adım çizelgesi ve sayaç doğru yönde.
- [ ] AC-26 (isteğe bağlı) — [DL-3] Verildi: eksik alanı olan adım. Yapıldı: form açılır. Beklenen: adım etiketinde dolan / toplam yazar; ortak sayacı kullanan öteki formların görünümü değişmez.
- [ ] AC-27 (zorunlu) — [DL-4] Verildi: eksiksiz taslak ve iki aday. Yapıldı: iki kez hızlı gönderilir. Beklenen: tek onay işi, tek ayrılmış numara; istek kilitlenir, "Onay bekliyor" olur; gönderen ve kiracı geneli izni olmayan Admin adaylar arasında değildir.
- [ ] AC-28 (zorunlu) — [DL-4] Verildi: tek onaylayıcı gönderenin kendisi; ayrıca iş e-postası gönderenin hesap e-postasıyla aynı taslak. Yapıldı: gönderilir. Beklenen: ikisi de gönderilmez, neden yazar.
- [ ] AC-29 (zorunlu) — [DL-4] Verildi: şirkete ait olmayan birim, bitişi yazılmış pozisyon ve dolu pozisyon. Yapıldı: her biri gönderilir. Beklenen: 409 ve düzeltilecek alan; motorda iş açılmaz.
- [ ] AC-30 (zorunlu) — [DL-4] Verildi: onay bekleyen istek. Yapıldı: sahibi nedenle geri çeker. Beklenen: istek taslak olur, motordaki iş kapanır, neden geçmiştedir; yeniden gönderim yeni iş açar ve aynı numarayı korur.
- [ ] AC-31 (zorunlu) — [DL-4] Verildi: motor işi açtı, HCM kesinleştiremeden durdu. Yapıldı: önce düğmeyle, ayrı koşuda arka plan işiyle sürdürülür. Beklenen: bu arada taslak düzenlenemez; aynı iş bulunur, ikincisi açılmaz, istek "Onay bekliyor" olur. Motor 409 "tamamlanmadı" derken istek bekler, süre aşımında uyarı çıkar; 404'e dönünce taslak olur. Sonradan açılan iş, sahibi taslağı iptal edince motorda kapanır. Niyetin ve kesinleşmenin birer denetim satırı vardır; yineleme ikinci satır yazmaz, arka plan satırının aktörü sistemdir.
- [ ] AC-32 (zorunlu) — [DL-4] Verildi: gönderilmiş istek. Yapıldı: motorun örnek, görev ve geçiş kayıtları okunur. Beklenen: ad, e-posta, doğum tarihi ve serbest metin yoktur.
- [ ] AC-33 (zorunlu) — [DL-5] Verildi: aday onaylayıcı. Yapıldı: onay sayfası açılır. Beklenen: başlıkta çalışanın adı; durum, başlangıç, şirket, birim ve pozisyon, yönetici, sözleşme, iş e-postası, benzer kişi kararı, kaydı giren ve varsa "pozisyonda kendi elle ataması var" görünür (sistem kullanıcısı DL-8 ile gelir); "onaydan sonra iş bilgisi ekrandan değişmez" uyarısı vardır; izinsiz kullanıcı kabuk içinde 403 açıklaması görür.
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
- [ ] AC-45 (zorunlu) — [DL-6] Verildi: açık istihdamı olan pozisyon ve birim. Yapıldı: kullanım ucu servis kimliğiyle, sonra kullanıcı JWT'siyle çağrılır. Beklenen: ilkinde açık istihdam sayısı ve en erken başlangıç döner, ad dönmez; ikincisi reddedilir.
- [ ] AC-46 (zorunlu) — [DL-7] Verildi: aday onaylayıcı. Yapıldı: Görev Merkezi açılır. Beklenen: "İşe giriş onayı" ve gönderim tarihi olan bir satır; aday çalışanın adı satırda, ayrıntıda ve yanıt gövdesinde yoktur; "Aç ve incele" onay sayfasına gider.
- [ ] AC-47 (zorunlu) — [DL-7] Verildi: aynı satır. Yapıldı: "Onayla"ya basılır; geri çevirme aranır. Beklenen: onay K26 denetiminden geçip işlenir; geri çevirme ve "bilgi iste" satırda sunulmaz, devirde not alanı yoktur.
- [ ] AC-48 (zorunlu) — [DL-7] Verildi: iki aday. Yapıldı: biri karar verir ya da istek geri çekilir. Beklenen: satır ikisinden de kalkar.
- [ ] AC-49 (zorunlu) — [DL-8] Verildi: formda seçilen hesap. Yapıldı: alan değişir ve istek onaylanır. Beklenen: ad ve iş e-postası dolar ve düzeltilebilir; onay sayfası "Bağlanacak" gösterir; onayla kullanıcı kişiye bağlanır; `Employee` belgesinde kullanıcı kimliği yoktur.
- [ ] AC-50 (zorunlu) — [DL-8] Verildi: başka kişiye bağlı hesap. Yapıldı: seçilir ya da onay anında bağlanmış bulunur. Beklenen: listede çıkmaz; onay anındaysa istek taslağa döner, yarım çalışan oluşmaz.
- [ ] AC-51 (zorunlu) — [DL-8] Verildi: hesabı olmayan aktif çalışan. Yapıldı: `link-account` izinli kullanıcı profilden hesap bağlar. Beklenen: bağ kurulur, liste "Bağlı" gösterir, denetim ve geçmiş satırı vardır; aynı hesap ikinci kişiye bağlanamaz.
- [ ] AC-52 (zorunlu) — [DL-8] Verildi: hesabı bağlı ama iş e-postası farklı çalışan. Ayrı koşularda: istekte seçilen hesabın sahibi (e-posta farklı); yalnız e-postası aynı olan hesap. Yapıldı: her biri isteği gönderir ve onaylar; bir kullanıcı profilden kendi hesabını bağlar. Beklenen: hepsi 403; konu kişi aday listesinde de yoktur.
- [ ] AC-53 (zorunlu) — [DL-4] Verildi: motor işi kapattı, HCM kesinleştiremeden durdu; ayrı koşuda, iptalden hemen önce onay verildi. Yapıldı: arka plan işi koşar. Beklenen: ilkinde istek taslağa döner ve neden bir kez yazılıdır; ikincisinde karar işletilir, istek asılı kalmaz. Kesinleşmenin tek denetim satırı vardır.
- [ ] AC-54 (zorunlu) — [DL-5] Verildi: aynı yeni kişi için farklı pozisyonlu iki bekleyen istek. Yapıldı: ikisi eşzamanlı onaylanır. Beklenen: biri işletilir; öteki benzer kişi nedeniyle taslağa döner; iki çalışan ve iki etkin kişi kaydı oluşmaz. Eski (bağlı) bir kişi için ikinci açık istek, eşzamanlı denense de 409 alır.
- [ ] AC-55 (zorunlu) — [DL-5] Verildi: eskiden pasif olan kişi için onay. Yapıldı: kişi etkinleştikten sonra HCM işlemi kalıcı reddedilir. Beklenen: kişi yeniden pasif olur; önceden etkin ya da açık istihdamı olan kişiye dokunulmaz. Ret yerine yazma çakışması verilirse telafi çalışmaz, işlem yinelenir ve bir kez işlenir.
- [ ] AC-56 (zorunlu) — [DL-5] Verildi: Görev Merkezi'nden gelen karar ve kullanıcısı olmayan arka plan işi. Yapıldı: karar işletilir. Beklenen: şirket, birim, pozisyon, elle atama, **benzer kişi araması** ve izin denetimi servis kimliğiyle yapılır; her biri tek tek yanıtsız bırakıldığında istek bekler, yanıt gelince bir kez işletilir.
- [ ] AC-57 (zorunlu) — [DL-3] Verildi: dizin ya da şirket okuma izni olmayan İK kullanıcısı. Yapıldı: form açılır. Beklenen: eksik izin adıyla yazar; boş liste ya da sonsuz bekleme yoktur.
- [ ] AC-58 (zorunlu) — [DL-9] Verildi: hesabı bağlı aktif çalışan, bağsız kullanıcı ve başka kiracı. Yapıldı: `/me` özeti `asOf` ile istenir. Beklenen: ilki yalnız sözleşmedeki alanları alır; ötekiler 404 alır; istekte verilen çalışan kimliği yok sayılır; doğum tarihi, e-posta, telefon ve ad dönmez.
- [ ] AC-59 (zorunlu) — [DL-9] Verildi: çalışan kimliği. Yapıldı: özet İzin'in servis kimliğiyle, kullanıcı JWT'siyle ve Gateway üzerinden istenir. Beklenen: ilki döner; ikincisi reddedilir; Gateway'de yol yoktur (404).
- [ ] AC-60 (zorunlu) — [DL-9] Verildi: gelecekte başlayacak, aktif ve iptal edilmiş istihdam. Yapıldı: başlangıçtan bir gün önce ve başlangıç günü `asOf` ile okunur. Beklenen: `activeAsOf` yalnız başlamış, iptal edilmemiş istihdamda `true`; işe giriş tarihi istihdam kaydından gelir.
- [ ] AC-61 (isteğe bağlı) — [DL-9] Verildi: `updatedSince` değeri. Yapıldı: İzin'in eşitleme işi servis kimliğiyle sayfa sayfa okur. Beklenen: değişen her çalışan bir kez döner; kullanıcı JWT'si reddedilir.
- [ ] AC-62 (zorunlu) — [DL-2] Verildi: A'nın taslağı ve iptal edilmiş bir istek; `view` ve kiracı geneli taşıyan B. Yapıldı: özet ve geçmiş `view_sensitive` olmadan, sonra onunla istenir. Beklenen: ilkinde doğum tarihi, kişisel e-posta ve cep telefonu iki yanıtta da yoktur, ikincisinde vardır; `view_status_history` yoksa geçmiş 403; kiracı geneli yoksa 404.
- [ ] AC-63 (zorunlu) — [DL-2] Verildi: `Views/HCM/Employees/*.cshtml` sayfaları. Yapıldı: taranır; `verify_datatable_page.py . --area HCM --module Employees --format gaps` ve `quality-gate-datatable` koşulur. Beklenen: her sayfada `Layout = "_LayoutTenantShell"` açıkça yazılıdır; iki kapı da açık sapma vermez; `Help.EMPLOYEEMASTER.*` anahtarları yedi dilde vardır. DL-3 ve DL-5 kendi yeni sayfaları için aynı ölçümü yineler.
- [ ] AC-64 (zorunlu) — [DL-4] Verildi: Rol başına tam izin tablosundaki İK uzmanı. Yapıldı: gönderir; sonra `submit` izni alınıp yinelenir; ayrıca motorun genel başlatma ucunu çağırır. Beklenen: ilki "Onay bekliyor" olur; ikincisi 403; üçüncüsü reddedilir (A-17).
- [ ] AC-65 (zorunlu) — [DL-4] Verildi: grup öneki tanımsız kiracı. Yapıldı: gönderilir. Beklenen: istek beklemeden taslağa döner, neden sahibine yazılıdır, motorda iş açılmaz; önek tanımlanınca gönderim geçer.
- [ ] AC-66 (zorunlu) — [DL-5] Verildi: `Diten.MDM`'in ve HCM'in iş akışı kitleli belirteçleri. Yapıldı: dizinde kişi arama, açma ve pasifleştirme çağrılır; HCM'in dizin belirteciyle de onay başlatılır. Beklenen: hepsi reddedilir, kayıt oluşmaz; yalnız `Diten.HCM` adlı dizin belirteci dizinde kabul edilir.

## Test Expectations

- **Yer:** `services/Diten.HcmService/tests/Diten.HcmService.Application.Tests` (kendi geçici Mongo'su; işlem testleri çoğaltma
  kümesi ister, bugünkü `DisposableHcmMongo.cs` içinde görülmedi, DL-1 ekler) ve `frontend/Diten.Web/tests/hcm-employee-*.test.js`.
- **Deneme verisi.** DL-1…DL-4 çalışanı ekrandan oluşturamaz. Veriyi yalnız test tarafındaki bir araç yazar
  (`services/Diten.HcmService/tests/Diten.HcmService.LocalSeed/`, yeni): üretim depolarını kullanır, yapay ad yazar, yalnız yerel ve geçici
  veritabanı adını kabul eder, yayın çıktısına girmez. **Serviste deneme verisi ucu ya da komutu açılmaz.**
- **Üretim kodu ölçülür.** Testte kuralın kopyası yazılmaz; HTTP istemcileri gerçek sınıfla ve sahte sunucuyla, izinler gerçek
  uç hattıyla sınanır.
- **Sabotaj kanıtı** (kod bilerek bozulur, test kırmızı olur, geri alınır; iki çıktı da rapora girer):

| Koruma | Bozma | Kırmızı olması gereken |
|---|---|---|
| Kiracı | Sorgudan `TenantId` süzgecini çıkar | AC-1 |
| Tek işlem | Giden kutuyu işlem dışında yaz | AC-2 |
| Kişisel veri sızıntısı | Denetim bilgisine `WorkEmail` ekle | AC-4 |
| Tekrarsızlık ve pozisyon tekilliği | Tekil dizini kaldır | AC-5, AC-38 |
| Yarıda kalma | Niyet kaydını atla | AC-31, AC-53 |
| Aynı kişi yarışı | Kiracı kilidini kaldır | AC-54 |
| Telafi | Açık istihdam denetimini atla | AC-55 |
| Özet alanları | Yanıta `DateOfBirth` ekle | AC-58 |
| Uç izinleri | Bir uçtan `[HasPermission]` kaldır | AC-9 |
| Dış yanıt | Her 2xx'i geçerli say | AC-10 |
| Veri kapsamı | Kiracı geneli denetimini atla (iki kişi, iki birim) | AC-11 |
| Türkçe ad karşılaştırma | Kültürsüz `ToLower` kullan | AC-21 |
| Görev ayrılığı | Gönderen denetimini kaldır | AC-28, AC-37 |
| Konu kişi | Seçilen hesap denetimini kaldır | AC-52 |
| Kitle ayrımı | Dizinde iş akışı kitlesini kabul et | AC-66 |
| İstek özeti | `view_sensitive` denetimini atla | AC-62 |
| Eski karar | `WorkflowInstanceId` karşılaştırmasını kaldır | AC-39 |
| Gün başı | Kiracı saat dilimi yerine UTC kullan | AC-41 |
| Aday adı | Çözücüye ad ekle | AC-46 |
| Bağ tekilliği | İki yönlü denetimi kaldır | AC-50, AC-51 |

- **Mimari denetim:** her yazma komutu denetim defterinde kayıtlı; her depo yazması aynı işlemde; HCM borç listesi yalnız azalır.
- **Kanıt seviyesi** (Control Tower SOP §23.1): E4 = kalıcı veri + yetki ve kiracı + denetim + hata yolları, çalışan serviste; ekran şart değildir.
  E5 = ilgili öteki modüllerle birlikte.

## Teslim dilimleri

| dilim | ad | kapsadığı bölümler | gerekli kanıt seviyesi | plan yetenek kimliği | plan MVP |
|---|---|---|---|---|---|
| DL-1 | Çekirdek kayıt: model, kiracı, yetki, denetim, taslak | Owned Objects, Entity Fields, Runtime Constraints, Audited Events; AC-1…AC-10 | E4 | plan kimliği yok | plan satırı yok |
| DL-2 | Liste ve profil | Frontend File Contract, Authorization Convention; AC-11…AC-17, AC-62, AC-63 | E4 | plan kimliği yok | plan satırı yok |
| DL-3 | Yeni çalışan formu, benzer kişi, taslak iptali | Frontend File Contract, Validation Rules; AC-18…AC-26, AC-57 | E4 | plan kimliği yok | plan satırı yok |
| DL-4 | Onaya gönderme ve geri çekme | Dependencies, Validation Rules, Failure Path to Verify; AC-27…AC-32, AC-53, AC-64, AC-65 | E5 | plan kimliği yok | plan satırı yok |
| DL-5 | Onay sayfası ve kararın işletilmesi | Failure Path to Verify, Authorization Convention; AC-33…AC-40, AC-54…AC-56, AC-66 | E5 | plan kimliği yok | plan satırı yok |
| DL-6 | Aktifleşme ve başlamadan iptal | Runtime Constraints, Failure Path to Verify; AC-41…AC-45 | E5 | plan kimliği yok | plan satırı yok |
| DL-7 | Görev Merkezi satırı | Dependencies; AC-46…AC-48 | E5 | plan kimliği yok | plan satırı yok |
| DL-8 | Kullanıcı hesabı bağı | Ownership and Boundaries, Dependencies; AC-49…AC-52 | E5 | plan kimliği yok | plan satırı yok |
| DL-9 | Çalışan özeti okuma (İzin için) | Dependencies, Gateway / API Routing Decision; AC-58…AC-61 | E5 | plan kimliği yok | plan satırı yok |

Sıra yukarıdaki gibidir. DL-1, DL-2 ve DL-3 onaya göndermeyi beklemez ve her biri ayrı kabul edilir; DL-3 yalnız dizinin
servis aramasını (Ö-3 dizin çifti, Ö-4a) bekler. DL-2 ile DL-3 aynı anda yazılmaz ya da
ortak dosyalar (`EmployeesController.cs`, `CoreHrEmployeeMasterModels.cs`, `SharedResource`, `PageHelp*`) tek hatta kalır. DL-6, DL-7 ve
DL-8, DL-5'e dayanır; DL-6 ile DL-8 ikisi de profili değiştirdiği için sırayla gider.

**Tahminlerin dayanağı:** yazan ajanın çalışma süresi; dilimde dokunulacak dosya sayısı (yaklaşık, aşağıda), yarış ve yarıda kalma testlerinin
sayısı ve en az üç derleme-test-düzeltme turu varsayımı. HCM'in derleme ve test süresi **ölçülmedi**; hepsi **tahmindir**. Bağımsız inceleme, sahip kararı,
canlı kontrol ve merge bekleyişi dahil değildir. Her dilim kendi maddelerinin testlerini ve sabotaj satırlarını getirir. Yollar `services/Diten.HcmService/src/` ya da `frontend/Diten.Web/` altındadır.

### DL-1 — Çekirdek kayıt

- **Ön koşul:** paket onayı; A-8, A-13. Başka modül işi yok.
- **Değişecek:** `Domain/Entities/{EmployeeDraftSession,Employee,EmploymentRecord}.cs`; `Persistence/**`;
  `Infrastructure/Middleware/TenantResolutionMiddleware.cs`; `Infrastructure/ReferenceValidation/GatewayReferenceValidationClient.cs`;
  `Controllers/Hcm/EmployeeDraftsController.cs`; Create, Patch ve Get taslak işleyicileri; `Program.cs`; klasör ayrımı.
- **Yeni:** `EntityBase`; `EmployeeChangeHistory`; dizin kurulumu; işlem birimi; `HcmCentralAuditScope`; olay kataloğu ve sağlık denetimi.
- **Kaldırılır:** "Kaldırılacak komutlar" (Owned Objects) ve uçları; `EmployeeDraftPayloadGuard`, `DraftAuditService`,
  `GovernedHcmAuditAppendClient`; eski form (`_Draft*.cshtml`, `create-draft*.js`) ve listedeki yeni kayıt düğmesi.
- **Veri:** eski biçimli taslak ve çalışan var mı diye kiracı başına yalnız sayı alınır (canlıda ölçülmedi). Varsa dönüştürme yapılmaz,
  sahibe sorulur.
- **Kapsam dışı:** yeni ekran; DL-3 gelene dek ekrandan taslak açılmaz. Kiracı geneli koşulu DL-2 ve DL-3 ile gelir; bu dilimde
  taslağı yalnız sahibi okur.
- **Tek başına kabul:** çalışan servise uç çağrılarıyla (E4); taslaklar uçtan açılır, 31 günlük ve eski biçimli kayıtlar deneme aracından gelir.
- **Ajan:** `backend-architect`; inceleme `security-agent`, `testing-agent`. **Tahmin:** 6–10 saat (yaklaşık 55 dosya; servisin ilk
  Mongo işlemi, ilk dizinleri ve ilk ileticisi birlikte geliyor).

### DL-2 — Liste ve profil

- **Ön koşul:** DL-1; Ö-6 (kiracı geneli anahtar), Ö-9; A-4, A-6. Yönetici ve birim adı kullanıcının JWT'siyle okunur; Ö-4 beklenmez.
- **Değişecek:** `SearchEmployees*` (iki kaynaktan tek sayfalı sonuç: Mongo'da birleştirme, iki kolda da kiracı süzgeci; birim süzgeci;
  hazır görünümler); `Views/HCM/Employees/{Index,_Filter,_DataTable,Details,_Detail*}`; `index.js`; `details.js`; web denetleyicisinin 403 yolu.
- **Yeni:** `GetEmployeeHistoryQuery`, `GetEmployeeDraftSummaryQuery`, `GetEmployeeDraftHistoryQuery`; `Request.cshtml` (iptal düğmesi DL-3'te gelir);
  `_DetailContact`, `_DetailHistory`; sayfa yardımı.
- **Kapsam dışı:** dışa ve içe aktarma, toplu işlem, yöneticinin kendi ekibini görmesi, kapsam dışı sekmeler (İzin, Evrak ve ötekiler
  "yakında" diye de çizilmez).
- **Tek başına kabul:** deneme aracının yazdığı çalışanlarla (iki şirket, beş durum, eski biçimli kayıt). DL-5'ten sonra gerçek
  akıştan doğan bir çalışanla kısaca yinelenir.
- **Ajan:** `backend-architect`, `frontend-ui-ux`, `l10n-agent`. **Tahmin:** 5–7 saat (yaklaşık 46 dosya, 14'ü dil dosyası,
  deneme aracı dahil).

### DL-3 — Yeni çalışan formu, benzer kişi, taslak iptali

- **Ön koşul:** DL-1, DL-2 (istek özeti); Ö-6; **Ö-3'ün dizin çifti ve Ö-4a** (kişi arama); A-10. Birim, pozisyon, atama ve şirket kullanıcının JWT'siyle, elle
  atananın e-postası var olan iç uçtan okunur. Yazım Ö-4a'yı beklemeden sahte sunucuyla başlar; kabul bekler. Ö-3'ün kalanı, Ö-4b ve Ö-10 beklenmez.
- **Değişecek:** `Create.cshtml` (yeniden açılır), web denetleyicisi, `EmployeeDraftCreate` dil dosyaları.
- **Yeni:** `Edit`, `_Form` ve dört adım parçası, `form.js`, `CheckEmployeeDraftQuery`, `GetEmployeeDraftOptionsQuery`,
  `DecideSimilarPersonCommand`, `CancelEmployeeDraftCommand`, `EmployeeDraftRules`, `SimilarPersonMatcher`.
- **Kapsam dışı:** "Ek iş bilgileri", adres, evrak, hassas alanlar; "Sistem kullanıcısı" alanı DL-8'e dek çizilmez; gönderme düğmesi
  DL-4'e dek çizilmez.
- **Tek başına kabul:** taslak ekrandan açılır, kaydedilir, iptal edilir; benzer kişi için çalışanlar deneme aracından gelir. "Gönderme kapalı"
  maddeleri kontrol adımının "hazır değil" sonucuyla ölçülür; düğmenin kendisi DL-4'te yeniden ölçülür.
- **Ajan:** `frontend-ui-ux`, `backend-architect`, `l10n-agent`. **Tahmin:** 5–8 saat (yaklaşık 43 dosya); isteğe bağlı rozet ayrıca
  0,5–1 saat.

### DL-4 — Onaya gönderme ve geri çekme

- **Ön koşul:** DL-3; Ö-1, Ö-2, Ö-3; A-2, A-5, A-14, **A-17**.
- **Değişecek:** `SubmitEmployeeDraft*`; `CancelEmployeeDraftHandler` (geç açılan işi kapatma); `Infrastructure/Workflow/GatewayWorkflowStartClient.cs` yerine güvenilir istemci (bugünkü kayıtlı
  değil ve genel uca gidiyor).
- **Yeni:** `WithdrawEmployeeDraftCommand` ve iki sistem kesinleştirme komutu; aday ve kayıt kodu istemcileri; iş akışı belirteci; niyetleri kesinleştiren arka plan işi. FU06'nın
  kapsam dışı bıraktığı iki parça da buradadır ve MOD-0023 sahibinin XMC-001 iznini ister: `WorkflowTemplateCatalog.cs` içinde kısıtlı işe
  giriş şablonu ve güvenilir başlatma listesinde İK girdisi.
- **Sabit neden kodları** (şablonda; kiracıya kapalı): `HIRE_APPROVED`, `HIRE_REJECTED`, `HIRE_WITHDRAWN` ve Görev Merkezi'nin gönderdiği
  `WORKCENTER_APPROVE`, `WORKCENTER_REJECT`, `WORKCENTER_DELEGATE`.
- **Kapsam dışı:** karar işletme; hatırlatma ve süre aşımı.
- **Ajan:** `backend-architect`; ortam ayarı adları için `integration-agent`; inceleme `security-agent`. **Tahmin:** 6–9 saat (yaklaşık 36 dosya;
  motorun dört yanıtı ve geç açılan işin testleri).

### DL-5 — Onay sayfası ve kararın işletilmesi

- **Ön koşul:** DL-4; Ö-4a, Ö-4b, Ö-5, Ö-10.
- **Yeni:** `Approval.cshtml`, `approval.js`, dil dosyaları; `DecideEmployeeDraftCommand`, `ApplyEmployeeDraftDecisionCommand`,
  `GetEmployeeDraftApprovalQuery`; kararı okuyan arka plan işi; kişi açma istemcisi; dizin ve şirket istemcilerinin servis kimliği yolu; kiracı kilidi.
- **Kapsam dışı:** motorun kendi ekranları, "bilgi iste", devir düğmesi.
- **Ajan:** `backend-architect`, `frontend-ui-ux`, `l10n-agent`; inceleme `security-agent`. **Tahmin:** 6–10 saat (yaklaşık 40 dosya;
  üç servisle telafi, dört yarış senaryosu).

### DL-6 — Aktifleşme ve başlamadan iptal

- **Ön koşul:** DL-5; Ö-4b, Ö-5; A-3. Kullanılan ortamda arka plan işi açık olmalıdır. Ö-3'ün Platform → HCM çifti. Ö-4c bu dilimden **sonra** yazılır.
- **Yeni:** `ActivateEmploymentCommand` ve gün başı işi; `CancelPendingEmploymentCommand` ve profildeki düğmesi; `GetDirectoryUsageQuery` ve iç uç; HCM'in servis
  belirteci kabulü (ayrı şema, yalnız iç uçlarda).
- **Kapsam dışı:** ayrılış, "işe başlamadı", aktif kaydın düzeltilmesi (A-3), dizin korumasının kendisi (Ö-4c).
- **Ajan:** `backend-architect`, `frontend-ui-ux`, `testing-agent`. **Tahmin:** 3–5 saat (yaklaşık 22 dosya).

### DL-7 — Görev Merkezi satırı

- **Ön koşul:** DL-5; Ö-8 izni.
- **Değişecek / yeni (Ö-8 kapsamında, Platform):** çözücü (başlık, gönderim tarihi, "Aç ve incele" bağlantısı), kısıtlı türde eylem listesi,
  7 dilde başlık. Satırda "Onayla" ve "Aç ve incele" kalır (A-16).
- **Bu pakette yeni:** yalnız onay sayfasının doğrudan bağlantıyla açılması ve uçtan uca test.
- **Kapsam dışı:** Görev Merkezi'nde gerekçe kutusu; aday adı.
- **Ajan:** MOD-0024'ün yazarı ya da izinle `backend-architect`. **Tahmin:** HCM tarafı 0,5–1 saat; Platform tarafı Ö-8'dedir.

### DL-8 — Kullanıcı hesabı bağı

- **Ön koşul:** DL-5; Ö-6, Ö-7; A-1. Süreç belgesinde sürüm 2'dedir; sahip isteğiyle ilk sürüme alındı.
- **Değişecek:** adım 1 (alan), onay özeti, karar işletme (bağ), liste ("Hesap" sütunu), profil, konu kişi denetimi (üç koşul,
  Validation Rules).
- **Yeni:** `LinkEmployeeAccountCommand`, `SearchLinkableAccountsQuery` ve iki ucu, bağ istemcisi.
- **Kapsam dışı:** hesap açma ve kapatma, rol verme, bağı profilden kaldırma, dizindeki elle pozisyon atamasını değiştirme.
- **Ajan:** `backend-architect`, `frontend-ui-ux`; inceleme `security-agent`. **Tahmin:** 3–5 saat (yaklaşık 22 dosya).

### DL-9 — Çalışan özeti okuma (İzin için)

Sahip kabul etti (A-12, 2026-12-24). Aktif çalışan, hesap bağı ve bu uçlar olmadan İzin (MOD-0280-FU02) gerçek kullanımda çalışmaz:
talep gönderme ve hak girme üretimde 503 verir.

- **Ön koşul:** DL-6, DL-8; Ö-7; Ö-3 eki (İzin için Platform → HCM kitlesi, 0,5–1 saat); sözleşmenin yeni sürümünün dondurulması.
- **En az uçlar** (yalnız okuma; servis uçları Gateway'in `{everything}` rotasına girmesin diye iç yoldadır):

| Uç | Kim çağırır | Kimlik | İzin'de ne açar |
|---|---|---|---|
| `GET /api/v1/hcm/employees/me/employment-summary?asOf=` | Çalışanın oturumu | Kullanıcı JWT'si; kullanıcı → kişi → çalışan. İzin anahtarı yok, yazılı istisna (aşağıda) | Talep, bakiye |
| `GET /api/internal/hcm/employees/{employeeId}/employment-summary?asOf=` | İzin modülü | Servis belirteci; kimin girebileceğini İzin kendi izniyle denetler | Hak girişi |
| `GET /api/internal/hcm/employment-summaries?updatedSince=` (isteğe bağlı) | İzin'in eşitleme işi | Servis belirteci | İK listeleri; yoksa İzin DL-4 tam kabul edilemez |

- **`/me` izin istisnası:** `[LoginOnly("Oturum sahibinin kendi istihdam özeti; başka kişi adı verilemez.")]`. Emsal Platform'daki `LoginOnlyAttribute`:
  yanıt yalnız çağıranın kendisini anlatır ve uç kişi, çalışan ya da kiracı parametresi almaz. Öznitelik ve kapalı listesini denetleyen test
  HCM'e eklenir; listede tek uç vardır.
- **Alanlar:** `employeeId`, `personId`, `employeeNumber`, `status`, `asOf`, `activeAsOf`, `hireDate`, `firstHireDate`, `terminationDate`, `legalEntityId`,
  `employmentType`, `version`, `updatedAtUtc`. Ad dönmez; İzin adı MOD-0288'den okur.
- **Sözleşme v0.3'ten fark:** işe giriş tarihi ve durum `Employee`'den değil istihdamdan gelir; durum değerleri `pending`, `active`, `cancelled`'dır;
  `terminationDate` bu sürümde hep boştur; `seniorityDate` yerine `firstHireDate`; `employmentType` çalışma biçimidir; `ftePercent`, `workLocationId`,
  olaylar ve `by-person` ucu yoktur; iki servis ucu iç yola taşındı; `mod0251.employee.view` tek başına yetmez.
- **Kapsam dışı:** İzin tarafındaki bağdaştırıcı (İzin DL-4), olay yayını, izin onaylayanı. İzin onaylayanı dizindeki **elle** pozisyon atamasından
  bulur; atamalar ayrıca girilmelidir (BL-071).
- **Ajan:** `backend-architect`; inceleme `security-agent`. **Tahmin:** 3–5 saat (yaklaşık 16 dosya).

## Audited Events

Yol **b**: ortak iletici `Diten.BuildingBlocks.CentralAudit`. Bugün HCM'e bağlı değildir; DL-1 bağlar ve **ondan önce yazma komutu
eklenmez**. `SourceModule` değeri `HCM-EMPLOYEE-MASTER`'dır (modül kaydıyla aynı). Kategori A-8'dedir.

| Komut | Olay adı | Nesne (tür) | Yol | Önceki/sonraki ya da değişen alanlar | İstisna sınıfı + gerekçe |
|---|---|---|---|---|---|
| CreateEmployeeDraftCommand | hcm.employee-draft.created | EmployeeDraftSession | b | Alan değeri yok | — |
| PatchEmployeeDraftCommand | hcm.employee-draft.updated | EmployeeDraftSession | b | Yalnız kayıt kimliği ve sürüm; alan adı ve değeri yok | Gerekçeli sapma (AUD-001 §3), aşağıda |
| CancelEmployeeDraftCommand | hcm.employee-draft.cancelled | EmployeeDraftSession | b | Durum | — |
| DecideSimilarPersonCommand | hcm.employee-draft.similar-person-decided | EmployeeDraftSession | b | Karar kodu | — |
| SubmitEmployeeDraftCommand | hcm.employee-draft.submission-requested | EmployeeDraftSession | b | Durum (`Submitting`), gönderim no | — |
| FinalizeEmployeeDraftSubmissionCommand | hcm.employee-draft.submission-finalized | EmployeeDraftSession | b | Durum, sonuç kodu (açıldı, döndü), onay işi kimliği | — |
| WithdrawEmployeeDraftCommand | hcm.employee-draft.withdrawal-requested | EmployeeDraftSession | b | Durum (`Withdrawing`) | — |
| FinalizeEmployeeDraftWithdrawalCommand | hcm.employee-draft.withdrawal-finalized | EmployeeDraftSession | b | Durum, sonuç kodu | — |
| DecideEmployeeDraftCommand | hcm.employee-draft.decision-sent | EmployeeDraftSession | b | Karar kodu | — |
| ApplyEmployeeDraftDecisionCommand | hcm.employee-draft.decision-applied | EmployeeDraftSession | b | Sonuç kodu, onay işi kimliği, hesap bağlandı mı | — |
| ActivateEmploymentCommand | hcm.employment.activated | EmploymentRecord | b | Durum | — |
| CancelPendingEmploymentCommand | hcm.employment.cancelled | EmploymentRecord | b | Durum | — |
| LinkEmployeeAccountCommand | hcm.employee.account-linked | Employee | b | Bağ kuruldu; kullanıcı kimliği yazılmaz | — |

- **Yazılmayacaklar:** ad, doğum tarihi, iş ve kişisel e-posta, telefon, uyruk, kimlik no, adres, ücret ve banka, belirteç, ham yineleme
  anahtarı, istek gövdesi, gerekçe metni, liste satırları.
- **Kapalı-başarısız:** bütün komutlar giden kutuya kendi işlemlerinde yazar; `ICentralAuditOutsideTransaction` kullanılmaz.
  `LinkEmployeeAccountCommand` K2 sınıfındadır (kimlik): `ICentralAuditRegulated`, `RequireEnlistment = true`; testi AC-2'nin bağ için
  tekrarıdır. Bağı yazan servis kendi kaydını ayrıca tutar.
- **AUD-001 §3'ten gerekçeli sapma (`PatchEmployeeDraftCommand`):** §3 satır 10 değişiklikte önce/sonra ya da değişen alan adlarını ister; bu satır alan
  adı yazmaz. *Gerekçe:* süreç K10 merkezi ize alan adı yazılmasını istemez; hangi alanın eski ve yeni değeri aynı işlemde yazılan
  `EmployeeChangeHistory`'dedir (AC-8). Komut yine denetlenir; bu bir `İ` istisnası değildir. *Kabul edilmezse:* yalnız alan adları eklenir.
- **Okuma izi:** bu sürümde okuma satırı yoktur (A-13).
- **Reddedilenler:** komut içindeki retler `ClassifyFailure` ile `Denied` ya da `Failed` yazılır. `[HasPermission]` 403'ü bugün komuta
  ulaşmadığı için denetime düşmez; bu bilinen ortak sınırdır.
- **Niyet ve kesinleşme ayrı satırdır.** Kesinleştirme komutunu düğmenin çağrısı da arka plan işi de aynı yoldan çalıştırır; aktör ilkinde kullanıcı,
  ikincisinde sistemdir. Durum zaten kesinleşmişse komut yazmaz ve satır bırakmaz.
- **Sistem adımları:** kapsam işlenen kayıttan (kiracı) ve sabit sistem aktöründen gelir; dayandığı onay işi kimliği yazılır.
- **Defter:** `tests/architecture/audit-ledger/Diten.HcmService.md` içindeki sekiz borç komutundan beşi (doğrulama, inceleme, karar alma,
  iki deneme verisi) silinerek, üçü (Create, Patch, Submit) yola bağlanarak kapanır.

## Page Help (UXH-001)

- Liste ve profil için kod `EMPLOYEEMASTER`; form ve onay sayfasının kodu yazılırken `page-help-and-keyboard` kuralına göre seçilir. Her
  kod için `Help.{KOD}.Purpose`, `.Audience`, `.Step{n}`, `.Step{n}Title`, yedi dilde.
- Tur: **tur yok** (beş akıştan biri değil).

## Known Defects

2026-12-24'te kod okunarak doğrulandı; hepsi **duruyor**. Yollar `services/Diten.HcmService/src/` altındadır.

| Kusur | Kanıt | Kapanışı |
|---|---|---|
| F-1 Dış servisin her 2xx yanıtı "geçerli" sayılıyor; bozuk gövde de geçiyor | `GatewayReferenceValidationClient.cs` (yaklaşık 118-140) | DL-1, AC-10 |
| F-2 Doğrulama istekteki kimlikleri ölçüyor, taslaktakini değil; alan değişince sonuç eski kalıyor | `ValidateDraftReferencesHandler.cs`, `PatchEmployeeDraftHandler.cs`, `EmployeeDraftHandlerHelpers.cs` | DL-1 (komut kalkar), DL-4, AC-29 |
| F-3 Taslak içeriği şifresiz ve serbest sözlükte; hassas alan koruması eksik ve yalnız üst düzey; sahibi kendi girdiği doğum tarihini göremiyor | `EmployeeDraftPayloadGuard.cs`, `EmployeeDraftMapper.cs` | DL-1, AC-4, AC-6; şifreleme A-13 |
| F-4 Denetim yalnız günlüğe yazılıyor, aktör boş; merkezi istemciyi kullanan yok | `DraftAuditService.cs` | DL-1, AC-2…AC-4 |
| F-6 Deneme verisi komutu silinmiş kaydı diriltebiliyor; yalnız ortam adıyla korunuyor | `EmployeeSmokeFixtureRepository.cs`, `EmployeeSmokeFixturesController.cs` | DL-1 (kaldırılır), AC-9 |
| F-13 On dört anahtar ekili, çoğunun karşılığı yok; Viewer listeyi ve gerekçeleri açan geçmişi görebiliyor | `DataSeeder.cs:34-57` (AuthService) | Ö-6, AC-11 |
| F-14 `workflow-decisions` ucunda izin yok (409 döner) | `EmployeeDraftsController.cs` | DL-1 (kaldırılır), AC-9 |
| F-15 Yetkisiz kullanıcıya iskelet çiziliyor | `Views/HCM/Employees/{Create,Index}.cshtml`, web denetleyicisi | DL-2, AC-13 |
| F-16 "Bul, yoksa ekle" yarışı; hiç dizin kurulmuyor | `CreateEmployeeDraftHandler.cs`, `Persistence/**` | DL-1, AC-5 |
| BL-324 Kiracıyı başlık belirliyor, JWT yalnız çelişkiyi yakalıyor | `TenantResolutionMiddleware.cs` | DL-1, AC-1 |
| Taslak 30 günde doluyor, sahibi yok | `EmployeeDraftSession.cs` | DL-1, AC-6, AC-7 |

F-5 (onaysız yazılmış liste ve profil kodu): kod DL-2 kapsamına alınır ve orada kabul edilir.

## Open Decisions (Owner)

| No | Ne zaman gerekir | Karar | Öneri |
|---|---|---|---|
| A-13 | **DL-1 öncesi** | Doğum tarihi, kişisel e-posta ve telefon nasıl korunur (ayrıntı aşağıda) | **KARAR (sahip, 2026-12-24): ayrı izin yeterli.** Alan şifrelemesi, okuma reddi ve okuma izi bu sürümde yok; BL-673 verileri gelmeden üçü de zorunlu olur; gerçek veriden önce disk şifrelemesi doğrulanır |
| A-8 | DL-1 öncesi | Merkezi denetim kategorisi | **KARAR (sahip, 2026-12-24):** Var olan `MasterData`; yeni kategori açılmaz |
| A-4 | DL-2–3 öncesi | İK rolleri bütün şirketleri görür mü; üç yeni izin anahtarı | **KARAR (sahip, 2026-12-24):** Evet, yalnız açıkça verilen izinle. `cancel-any-draft` da kalsın: sahibi ayrılmış taslak aynı kişinin yeni girişini kilitler (X1); yükü tek izin denetimidir |
| A-6 | DL-2–3 öncesi | Taslaklar listede görünür mü | **KARAR (sahip, 2026-12-24):** Evet, prototipteki gibi; düzenleme yalnız sahibindedir |
| A-10 | DL-2–3 öncesi | Çalışan türü, sözleşme türü ve çalışma biçimi listesi nerede durur (eski K-7) | **KARAR (sahip, 2026-12-24):** İlk sürümde modülde sabit; kiracının ekleme yapması MOD-0048 ile sonra |
| A-1 | Şimdi (başka modül işi) | Kullanıcı ↔ kişi bağını hangi modül tutar (eski K-1); sonradan bağlama ikinci onay ister mi | **KARAR (sahip, 2026-12-24):** MOD-0360, kullanıcı kaydında `PersonId` (Blueprint bu bağı orada sayar). Bağ yetki vermediği için ikinci onay istenmez |
| A-2 | Şimdi (başka modül işi) | Onay dilimi FU06 DL-4 ve DL-5 bitmeden çıkar mı | **KARAR (sahip, 2026-12-24):** Hayır. Onlar olmadan gerekçe ve ad onay motorunun ortak geçmişine sızabilir |
| A-5 | Şimdi (başka modül işi) | Çalışan kodunun üç harfi ve öneki; numara ne zaman alınır | **KARAR (sahip, 2026-12-24):** `EMP`, şirketten bağımsız grup öneki (`{GRUP}-EMP-000042`; kural tablosunda çakışma görülmedi). Numara ilk gönderimde ayrılır, onayda görünür; iptal edilen istek sırada boşluk bırakır |
| A-12 | Şimdi (başka modül işi) | İzin için okuma dilimi (DL-9) yapılacak mı, kaç uçla | **KARAR (sahip, 2026-12-24):** Evet, defter İzin'i de 10 Ocak'a koyduğu için; önce iki uç, eşitleme ucu ardından |
| A-14 | Şimdi (başka modül işi) | Kiracı yöneticisi (Admin) onaylayıcı adayı olabilir mi | **KARAR (sahip, 2026-12-24):** Kendiliğinden hayır: adaylık kiracı geneli izni de ister. Kiracı bilerek verirse olur |
| A-15 | Şimdi (başka modül işi) | "Sistem kullanıcısı" formda mı kalsın, yalnız profilden mi bağlansın | **KARAR (sahip, 2026-12-24):** Formda kalır (bugünkü sahip isteği). Öteki seçeneğin kazancı: onaydaki bağlama ve geri alma adımı kalkar. Kaybı: hesap sonradan, ayrı adımla bağlanır; ad ve e-posta kendiliğinden dolmaz |
| A-17 | **Şimdi (Ö-1 için)** | İK uzmanı isteği göndersin diye ona motorun genel "onay başlat" izni mi verilsin, yoksa motor yalnız İK'nın gönderme iznine mi baksın | **KARAR (sahip, 2026-12-24):** seçenek 1, yalnız İK'nın gönderme izni; aşağıda |
| A-16 | DL-7 öncesi | Görev Merkezi satırında "Onayla" kalsın mı | Kalır (prototip). Öteki seçenek yalnız "Aç ve incele": kazancı, herkesin özeti görerek onaylaması ve tek karar yolu; kaybı, bir tık fazlası |
| A-3 | DL-6 öncesi | Yanlış onaylanmış, başlamış çalışan nasıl düzeltilir (BL-677 gelene dek) | Seçenek 1; aşağıda |
| A-11 | Gerçek veriden önce | İptal edilmiş taslaktaki kişisel veri ne kadar saklanır | Süre hukukça belirlenir; o güne dek silinmez. İstek özeti `view` ve kiracı geneli izinle, doğum tarihi ve iletişim ayrıca `view_sensitive` ile, geçmiş ve nedenler `view_status_history` ile görünür |
| A-7 | Sonra | Kişisel e-posta ve telefon profilden düzeltilsin mi | Evet: iki alan, tek komut, geçmişe yazılır. Karar gelene dek salt okunur ve dilimlerde yoktur |
| A-9 | Sonra | Hatırlatma, süre aşımı, "bekleyen işler" sayfası ve K30 bildirimleri ilk sürüme girer mi (defterde sahip kararı yok) | Hayır. Karşılığı olmayan iki bildirim: **taslağı başkasınca iptal edilen sahibine haber** ve **başlamadan iptalde İK onaylayıcılarına haber**; ikisi de yalnız listede ve geçmişte görünür |

**A-13 ayrıntısı.** Önceki paket üç şey istiyordu; süreç belgesi hiçbirini saymaz.

| Eski kural | Öneri ve gerekçe | Kabul edilmezse |
|---|---|---|
| Taslak içeriği şifreli ya da karartılmış saklanır | Alan şifrelemesi yok: ortak **kod** görülmedi, şifreli alanda benzer kişi araması ek özet alanı ister. Tasarım emsali vardır: MOD-0289 (satır 906-926; AES-256-GCM, arama için anahtarlı özet) ve MOD-0012-FU01 (zarf şifreleme); şifreleme istenirse bunlardan yürünür. Koruma tipli alan, izne göre yanıt, kiracı sınırı ve kişisel verisiz günlüktür. Veritabanı diskinin şifreli olup olmadığı **ölçülmedi**; gerçek veriden önce doğrulanır | DL-1'e şifreleme ve arama özeti girer; tahmin yeniden yapılır |
| MOD-0314 gelene dek hassas okuma reddedilir | Reddedilmez; `view_sensitive` ve kiracı geneli izin birlikte ister. Bu **geçici kuraldır**: maskeleme politikasının sahibi MOD-0314'tür (`domain-config.md`), gelince onun kuralı geçerli olur. Kimlik no, sağlık ve ücret zaten alınmaz | İletişim sekmesi ve doğum tarihi kapanır; taslak sahibi yalnız kendi girdiğini görür |
| Hassas okuma denetlenir | Denetlenmez. AUD-001 §7 özel nitelikli veriyi ve "İK-gizli kayıt (ücret, disiplin, sağlık)"ı sayar; doğum tarihi ve iletişimi **saymaz**. Parantezin kapalı liste mi örnek mi olduğu kuralda yazmaz; öneri dar okumaya dayanır | `GetEmployeeQuery` için denetim satırı eklenir |

**A-17 ayrıntısı.** Motor bugün güvenilir başlatmada da gönderenin JWT'sinde `platform.workflow.instances.start` arar, yoksa 403 verir
(`TrustedWorkflowConsumerRequestExecutor.cs:293-299`; FU06 dalında aynı). FU06 paketi bunu değiştirmez: kapsamı servis adı listesi ve kısıtlı içeriktir,
işlem tablosu bu yol için "kullanıcı izni yok" yazar ve hiçbir maddesi bu denetimi ölçmez.

1. **Yalnız İK'nın gönderme izni (kabul edildi).** İzin listesindeki girdiye istenen izin alanı eklenir; İK girdisi `mod0251.employee.submit` ister, alan boşsa
   bugünkü denetim sürer (MDM değişmez). Yalnız kısıtlı türde geçerlidir. FU06'nın onaylı kapsamını aşar: yeni sürümü ve MOD-0023 sahibinin onayı
   gerekir. Tahmin 1 saat, Ö-1'e eklendi.
2. **Genel izni vermek (seçilmedi).** Kod değişmez; İK uzmanı satırına `platform.workflow.instances.start` girer. Riski: bu izin kiracının **yayımlanmış her** onay
   tanımını, istenen nesne ve kimi tanımda istenen adaylarla başlatır. Kendi başlattığını onaylayamaz ve modüller yalnız kendi işini sayar; yani karar
   sızmaz, ama başkalarının önüne asılsız onay işi koyabilir (`SeedOwnedTenantScopeKeys.cs`).

**A-3 seçenekleri**

1. **Hatalı kayıt kapatma (öneri).** Bir kullanıcı (`change_status`) nedenle ister, **başka** bir kullanıcı (`approve`) bu modülde doğrular;
   istihdam "İptal edildi (kayıt hatası)" olur, pozisyon boşalır, çalışan kaydı ve numara kalır; doğrusu normal yoldan yeniden girilir.
   Yanlış **ad ya da doğum tarihi** bununla düzelmez. Süreç K2 ve X5'e istisnadır. Tahmin 2–3 saat; kabul edilirse DL-6'ya kabul
   maddeleri ve denetim satırıyla eklenir.
2. **Elle veri düzeltme.** Kayıt başına yazılı karar, deneme koşusu, öncesi ve sonrası saklanır, geçmişe satır eklenir. Ekran istemez; ama canlı
   veriye elle dokunur ve sayı artınca yürümez.

## Ready-for-dev Checklist

- [x] Front matter, layout, dosya düzeni, doğrulama, hata yolları, yetki, Gateway, denetim ve dilim bölümleri yazıldı
- [x] Kimlik ön kontrolü çıkış 0 (2026-12-24)
- [x] A-13 kararlı (sahip, 2026-12-24)
- [x] A-8, A-4, A-6, A-10, A-1, A-2, A-5, A-12, A-14, A-15 kararlı (sahip, 2026-12-24)
- [x] A-17 kararlı (sahip, 2026-12-24)
- [ ] MOD-0023-FU06'nın yeni sürümü (A-17) incelendi ve onaylandı; Ö-1'in FU06 DL-4'ünden önce
- [ ] A-3 kararı DL-6'dan, A-16 kararı DL-7'den önce
- [ ] Gerçek çalışan verisinden önce canlı veritabanı ve yedek diskinin şifreli olduğu doğrulandı (bugün ölçülmedi)
- [x] Patch denetim satırındaki AUD-001 §3 sapması paket sahibince kabul edildi (2026-12-24, A-8 ile)
- [ ] Ö-1…Ö-10 için XMC-001 izinleri kayıtlı; Ö-1 taşıma yolu belli
- [ ] `EMP` satırı kayıt kodu kuralına sahip onayıyla girdi
- [ ] Süreç belgesindeki farklar süreç sahibine iletildi
- [ ] `execution/domains/human-capital-management/domain-config.md` ("yalnız P2 dilimi onaylı" cümlesi) bu pakete göre güncellendi
- [ ] `module-id-registry.md` ve `module-implementation-status.md` satırları Control Tower'ca denetlendi (MOD-0251'in kendi satırı aramada çıkmadı)
- [ ] Ara inceleme 01 bulguları kapandı (`docs/records/audits/2026-12/mod-0251-rev6-prereview-01/`); resmî bağımsız inceleme (`docs/records/reviews/MOD-0251/2026-12-24-dd8bca8e.md`, UYGUN DEĞİL) F-28…F-36 düzeltmeleriyle yinelendi; status `approved` ya da `ready-for-dev`

## Implementation Notes

- **Numara neden gönderimde ayrılır:** kayıt kodu servisi kullanıcının JWT'sini ister; Görev Merkezi'nden ya da arka plandan gelen kararda
  kullanıcı yoktur. Yineleme anahtarı istek kimliğidir; kişinin var olan numarası varsa yeni numara alınmaz.
- **Karar nasıl gelir:** HCM kararı çeker, motor itmez. Onay sayfası karardan hemen sonra, arka plan işi düzenli aralıkla
  `terminal-decision-evidence` ucunu okur (MDM emsali). Olay tüketicisi bu sürümde gerekmez.
- **Gönderme sırası:** (1) denetimler, sonra tek işlemde `SubmissionNo` + 1, adaylar ve `Submitting`; (2) numara ayırma, kesin retse hemen (3)'e; motoru türetilmiş GUID ile
  başlatma; (3) `FinalizeEmployeeDraftSubmissionCommand`: tek işlemde ya numara, iki motor kimliği ve `PendingApproval`, ya da neden ve `Draft`. Motor kuralla reddederse (409 dışı 4xx) taslağa döner. Yanıt belirsizse arka plan işi
  `start-result` okur:
  - *200, iş var:* kesinleştirir.
  - *404, iş yok:* beş dakika boyunca yeniden sorar; hâlâ yoksa `UnconfirmedSubmissionNo` yazıp taslağa döndürür. Motorun yarıda bırakılmış
    sayıp kapattığı başlatma da 404 döner.
  - *409 `WORKFLOW_START_NOT_COMPLETED`:* `Submitting` kalır ve **beklenir**; motor yarım başlatmayı varsayılan 30, en az 15 dakikada kapatır
    (`WorkflowStartRecoveryOptions.cs`) ve yanıt 404'e döner. HCM süresi (öneri 45 dakika, motorun ayarından uzun olmalı) aşılırsa sağlık
    denetimi uyarır; kendiliğinden taslağa dönmez. Sahibi aynı düğmeyle aynı anahtarı yineler: motor ya tamamlar ya kesin ret verir. Motor
    "onaylayacak kimse yok" diye kapattıysa 409 kalıcıdır; tek çıkış bu yinelemedir.
  - *409 `WORKFLOW_START_RECOVERY_CONFLICT`:* "tutarsız" sayılır, durum değişmez.
- **Geç açılan iş:** sahibinin sonraki gönderimi **ya da taslağı iptali** önce `UnconfirmedSubmissionNo` için `start-result` sorar; iş varsa güvenilir
  iptalle kapatır, 409 ise bekletir. Motor iptali yalnız başlatanın JWT'siyle kabul eder; taslağı İK süreç sahibi iptal ederse iş motorda kalır,
  sağlık denetimi uyarır, gelen karar K26 ile yok sayılır.
- **Geri çekme sırası:** (1) neden ve `Withdrawing`; (2) iptal ön denetimi, sonra türetilmiş GUID ve `HIRE_WITHDRAWN` ile iptal; (3) `FinalizeEmployeeDraftWithdrawalCommand`: `Draft`. Yarıda kalırsa
  karar kanıtı belirler: "kararsız kapandı" → taslak; karar verilmiş → karar işletilir; hâlâ açık → sahibi yeniden
  dener (iptal onun JWT'sini ister).
- **Gerekçe:** önce HCM'de, karar niyetine (istek, gönderim no, aktör) bağlı saklanır; sonra motora yalnız sabit neden kodu gider. Ortak bir
  ekrandan gerekçesiz geri çevirme gelirse istek yine taslağa döner ve "gerekçe girilmedi" yazılır.
- **Onayın işletilme sırası:** yeniden denetim → kişiyi aç ya da etkinleştir → (DL-8) hesabı bağla → tek Mongo işleminde çalışan, istihdam,
  istek durumu, geçmiş ve giden kutu. **Yazma çakışması ve geçici hata kalıcı ret değildir:** işlem baştan denetimle yinelenir, telafi çalışmaz.
  Kalıcı ret yalnız kural sonucudur. O zaman bağ çözülür; kişi, ancak bu onay açtıysa ya da etkinleştirdiyse **ve** kiracı kilidi altında açık
  istihdamı olmadığı görülürse pasifleştirilir. Telafi bitmeden istek taslağa dönmez, böylece aynı kişiye ikinci istek araya giremez.
- **Bilinen sınırlar:** dizindeki elle pozisyon ataması bu kayıttan türetilmez, ikisi ayrışabilir (BL-071); şirket sonradan kapatılırsa çalışan
  kaydı değişmez; DL-8'e dek konu kişi denetimi e-posta eşleşmesine dayanır; motor "onaylandı" gösterirken kayıt "işletilmedi" olabilir,
  neden geçmiştedir.

## Taşınmayanlar ve nedeni

Metinleri `a1a6526d4` sürümündedir.

| Eski içerik | Neden taşınmadı |
|---|---|
| K-2 olay adları; dışa olaylar | İlk sürümde tüketici yok |
| K-3 kendi özetini okuma, K-4 zamanlanmış eşitleme kimliği | DL-9'da yanıtlandı (A-12): oturum sahibi kuralı; servis belirteci |
| Taslak içeriğinin şifreli ya da karartılmış saklanması; MOD-0314 gelene dek hassas okumanın reddi; hassas okumanın denetlenmesi | A-13 sahip kararıyla bu sürümde alınmadı (2026-12-24) |
| K-5 `seniorityDate`, `ftePercent`; K-6 çalışma yeri | İlki "ilk işe giriş tarihi" oldu; ötekiler kapsamda yok (BL-674) |
| K-8 onay zinciri kaynağı | Bu modül için süreç K9 ve K13 yanıtladı (istihdam kaydı); izin onayının kaynağı İzin paketinin işidir |
| K-9 gün sınırı | Süreç K16 yanıtladı: kiracı saat dilimi |
| F-12 `HumanCapitalService` `EmployeeProfileProjection` sınırı | Bu sürüm o servise dokunmaz; MOD-0298 paketinde karar ister |
| AE-1, AE-2, AE-3, AE-5 (iletici kilidi, ret kaydı, alan adları, numara) | İletici geldi, DL-1 bağlar ve reddi yazar; alan adı (K10) ve numara merkezi ize yazılmaz |
| OWN (İK'da modül dağılımı); HRF `origin/hr-future` kimlik çakışması | Karar verildi (`hcm-ct-ownership-01.md`); o dal alınırken ele alınır |
| MOD-0299 uzlaşması, servis yerleşimi ve port gerekçesi, P0–P4 bölümleri, kanıt ve kapanış kayıtları | Tarihçe; servis ve port kuruldu |
| Veri kalitesi kuyruğu, evrak bağı, dışa aktarma, genel durum değiştirme, işten çıkış, kimlik no belirteci | Kapsam dışı; izin anahtarları durur, uç açılmaz |
| Çalışan bağı sözleşmesi v0.3 (`docs/analysis/contracts/drafts/hcm-core-employee-link-v0.3-proposal.md`) | Eskidi; bağ ilkesi (`bag-kisi`) taşındı, okuma uçları ve farkları DL-9'da |

## Follow-up Items

- **Kapanış temizliği:** modül bitince `docs/roadmap/plans/employee-prototype-v7/` ve yerel deneme verisi kaldırılır.
- BL-670…BL-677, BL-441 ve BL-452 (Ownership and Boundaries); BL-677 gelene dek A-3.
- BL-071: dizindeki pozisyon atamasının istihdam kaydından türetilmesi.
- Yöneticinin ekibini görmesi, birime göre daraltılmış İK görünümü, hatırlatma ve bekleyen işler sayfası.
- Adım başına rozet (AC-26) bırakılırsa BL-676 ile birlikte.
