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

> **Bu metin Revision 9'dur (2026-12-25; önceki metin sürüm 8, sha256 `200ee8f0…`; sürüm 8'in onayı bu metne geçmez).** Yenilikler: "bugün" şirketin saat dilimiyle bulunur (Ö-11: Ö-5, AC-41, AC-68, AC-81; Ö-5'in tahmini 0,5–1 saatten 1,5–2,5 saate çıktı);
> AC-85'in çalışan ve geçmiş HTTP koşusu DL-2'ye geçti (AC-92); yenileme komutunun denetim satırı ortak kaydın bugünkü alanlarına indi, komut canlıda koşula bağlandı (A-19); şirket saati canlı koşulu; `PATCH` ve benzer kişi kararı durum denetimi (DL-3, AC-94; ara durumlar DL-4);
> web vekili günlüğü (DL-2, AC-93). Sürüm 9'un ilk incelemesinin (`2026-12-25-91dda181.md`, KOŞULLU) bulguları F-62…F-71 ile F-60 ve F-61, ikinci incelemesinin (`2026-12-25-84faca06.md`, KOŞULLU) bulguları F-72…F-74 bu metne işlendi.
>
> Revision 8, önceki paket metni: Revision 6, git `6c7d37971` (sha256 `c6cfa1f8…`); onayı 2026-12-25'te iptal edildi, ikinci onaylayan değişiklik istedi. Revision 7 pakete hiç girmedi; içeriği (numara, işletme niyeti, kullanım sorgusu;
> AC-31, AC-45, AC-82) buraya alındı. **Yeni:** doğum tarihi, kişisel e-posta ve telefon veritabanında şifreli saklanır ("Şifreli alanlar", AC-84…AC-91). A-13 kararı buna göre değişti (sahip, 2026-12-25); taslak incelemesinin bulguları (sürüm 8, F-50…F-59) bu metne işlendi.
> Bütün dilimler bu sürümle yazılır ve kabul edilir. DL-1…DL-6 tahmini sürüm 6'daki 35,5–53,5 saatten 48,75–75,5 saate çıkar (tahmin; sürüm 8'de 46,75–72 idi, artış DL-1, DL-2 ve DL-3'tedir; DL-1 yazımının gerçekleşeni yaklaşık 72 dakika, DL-1 bölümünde). Daha eski metin: git `a1a6526d4`.
> `ready-for-dev` incelemeye hazır demektir; iki onaylayanın bu sürüme «onayla» sözü ve onay satırı olmadan kod yazılmaz. Önceki revizyonlardan taşınmayanlar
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
| `EmployeeChangeHistory` | `hcm_employee_change_history` | Yeni: yalnız eklenen, değiştirilmeyen, silinmeyen geçmiş (tek istisna anahtar yenileme, değeri değiştirmez) |
| `EmployeeExternalOperation` | `hcm_employee_external_operations` | Yeni (DL-6): çalışan üzerinde süren dış iş (dizinde pasifleştirme, hesap bağı); niyet burada durur |
| `EmployeeProtectionKeyCheck` | `hcm_employee_protection_keys` | Yeni (DL-1): her anahtar sürümünün **denetim özeti**. Alanlar: `Id` (GUID; yenileme denetim satırının `EntityId`'si), `KeyKind` (`Encryption` / `Digest`), `KeyVersion`, `CheckDigest`, `FirstSeenAtUtc`; tekil dizin (`KeyKind`, `KeyVersion`). Özet anahtarın kendisi değildir, ondan anahtar bulunamaz. Kiracı verisi taşımaz, bu yüzden `TenantId` yoktur (bilinçli istisna) |

`EmployeeStatusHistory`, `EmployeeLifecycleEvent`, `EmployeeDataQualityCase`, `EmployeeDocumentLink` tanımlarını yazan kod
bugün yoktur; bu sürüm onları kullanmaz ve silmez.

**Yazma komutları:** `CreateEmployeeDraftCommand`, `PatchEmployeeDraftCommand`, `CancelEmployeeDraftCommand`,
`DecideSimilarPersonCommand`, `SubmitEmployeeDraftCommand`, `WithdrawEmployeeDraftCommand`, `DecideEmployeeDraftCommand`,
`ApplyEmployeeDraftDecisionCommand` (sistem), `ActivateEmploymentCommand` (sistem), `CancelPendingEmploymentCommand`,
`LinkEmployeeAccountCommand`, `FinalizeEmployeeDraftSubmissionCommand` (sistem), `FinalizeEmployeeDraftWithdrawalCommand` (sistem),
`BeginEmployeeDraftDecisionCommand` (sistem), `FinalizeEmploymentCancellationCommand` (sistem), `FinalizeEmployeeAccountLinkCommand` (sistem),
`RenewEmployeeFieldProtectionCommand` (sistem; anahtar yenileme).

**Sorgular:** `SearchEmployeesQuery`, `GetEmployeeQuery`, `GetEmployeeHistoryQuery`, `GetEmployeeDraftQuery` (yalnız sahibi),
`GetEmployeeDraftSummaryQuery`, `GetEmployeeDraftHistoryQuery`, `SearchLinkableAccountsQuery` (DL-8),
`CheckEmployeeDraftQuery` (eksikler, tarih kuralları, benzer kişiler), `GetEmployeeDraftApprovalQuery`,
`GetEmployeeDraftOptionsQuery` (boş pozisyonlar, yönetici), `GetDirectoryUsageQuery` (yalnız servisler arası),
`GetEmploymentSummaryQuery` (DL-9).

**Kaldırılacak komutlar (uçlarıyla):** `ValidateDraftReferencesCommand`, `ReviewEmployeeDraftCommand` (yerine `CheckEmployeeDraftQuery`),
`ConsumeWorkflowDecisionCommand`, `EnsureEmployeeSmokeFixtureCommand`, `CleanupEmployeeSmokeFixtureCommand`.

## Entity Fields

Ortak alanlar `EntityBase`'tedir: kimlik, `TenantId`, oluşturma ve değiştirme izi, `IsDeleted`, `DeletedAt`, eşzamanlılık sürümü.
Bugün HCM'de `EntityBase` sınıfı yoktur, alanlar her varlıkta elle yazılıdır; `EmploymentRecord`'da oluşturma ve
değiştirme izi, taslakta oluşturan ile değiştiren yoktur; sınıfı DL-1 ekler. İş alanlarına `Version` adı verilmez.

**İstek — `EmployeeDraftSession`**

| Alan | Tür | Not |
|---|---|---|
| `OwnerUserId` | Guid | Taslağı açan; JWT'den; değişmez |
| `RequestStatus` | enum | `Draft`, `Submitting`, `PendingApproval`, `Withdrawing`, `Approved`, `Cancelled`; elle yazılmaz. `…ing` ara durumları ekranda "Onay bekliyor (işleniyor)" görünür |
| `SubmissionNo` | int | Her gönderim niyetinde artar; onay işini ve yineleme anahtarını ayırır |
| `SubmissionAttemptedAtUtc` | tarih? | Sahibin son başlatma ya da yineleme denemesi, çağrıdan önce yazılır; bekleme süresi bundan ölçülür |
| `UnconfirmedSubmissionNo` | int? | Taslağa dönülürken motordaki sonucu kesinleşmemiş gönderim; yeni gönderim ve iptal önce onu sorar |
| `WorkflowInstanceId`, `ApprovalTaskId`, `SubmittedAtUtc`, `CandidateUserIds` | Guid?, Guid?, tarih?, liste | O anki gönderime ait; güvenilir iptal ilk ikisini ister |
| `LegalEntityId`, `PlannedStartDate`, `WorkerType` | Guid?, gün?, kod? | Adım 1 |
| `RequestedAccountUserId` | Guid? | Adım 1 "Sistem kullanıcısı"; yalnız istekte durur, `Employee`'ye geçmez |
| `LegalFirstName`, `LegalMiddleName`, `LegalLastName`, `DateOfBirth`, `WorkEmail` | metin?, gün?, metin? | Adım 1. `DateOfBirth` **şifreli** |
| `OrganizationUnitId`, `PositionId`, `ContractType`, `ContractEndDate`, `WorkMode`, `ProbationEndDate`, `FirstHireDate` | Guid?, kod?, gün? | Adım 2 |
| `PersonalEmail`, `MobilePhone` | metin? | Adım 3; ikisi de **şifreli** |
| `Protected` | alt belge? | Üç hassas alanın veritabanındaki tek yeri: şifreli değerler, arama özetleri ve anahtar sürümleri ("Şifreli alanlar") |
| `LinkedEmployeeId`, `LinkedPersonId`, `IsOpen` | Guid?, bool | "Aynı kişi" kararı; kişinin tek açık isteği tekil dizinle korunur |
| `SimilarPersonDecision`, `SeenCandidateKeys` | enum?, liste | `SamePerson` / `DifferentPerson`; görülen adayların kimlikleri |
| `DecisionIntents` | liste | Onay sayfasından verilen karar, motora gitmeden önce: gönderim no, aktör, karar, gerekçe, zaman. Tek başına karar sayılmaz |
| `ApplyStage` | enum? | Onayın işletilme adımı: `Checking` (niyet; denetimden önce yazılır), `PersonRequested`, `AccountRequested`, `Compensating`. Yalnız kararı işletilen istekte doludur; işletme nasıl biterse bitsin **aynı yazmada boşaltılır**. Onunla birlikte `ApplyStartedAtUtc` (niyetin anı) ve `ApplyWaitReasonCode` (beklemenin nedeni, yalnız kod) yazılır ve boşalır |
| `AppliedPersonId`, `AppliedPersonPriorState`, `PersonChangedByDecision` | Guid?, enum?, bool? | Bu onayın kullandığı kişi; önceki durumu (`NotInDirectory`, `Inactive`, `Active`); kişiyi bu onayın açıp açmadığı ya da etkinleştirip etkinleştirmediği |
| `AccountLinkedByDecision`, `ReturnReasonCode` | bool?, kod? | Hesap bağını bu onayın kurup kurmadığı (DL-8); telafi başlarken yazılan dönüş nedeni |
| `ReservedEmployeeNumber` | metin? | Gönderimde ayrılır ve **motor çağrılmadan önce** yazılır (yalnız o `SubmissionNo` ve `Submitting` iken); yeni gönderim niyeti boşaltır, aynı anahtar aynı numarayı geri verir; boşken `PendingApproval` yazılmaz; onaya dek kullanıcıya gösterilmez |
| `CreateIdempotencyKeyHash` | metin | Alan ve özet hazır, ham anahtar saklanmaz; çift tıklamayı tek kayda indiren tekil dizin yok (F-16), DL-1 kurar |

**Çalışan — `Employee`:** `PersonId`, `EmployeeNumber`, `LegalFirstName`, `LegalMiddleName`, `LegalLastName`, `DateOfBirth`,
`WorkEmail`, `PersonalEmail`, `Phone`. `DateOfBirth`, `PersonalEmail` ve `Phone` yalnız `Protected` alt belgesinde, **şifreli** durur. `PreferredName` ve `NationalityCode` doldurulmaz. `EmployeeStatus`, `HireDate`,
`WorkerType`, `EmploymentType`, `TerminationDate` artık yazılmaz; durum ve tarih istihdamdan okunur.

**İstihdam — `EmploymentRecord`:** `EmployeeId`, `LegalEntityId`, `OrganizationUnitId`, `PositionId`, `StartDate`, `ContractType`,
`ProbationEndDate`, `EmploymentStatus` (`Pending`, `Active`, `Cancelled`). **Yeni:** `DraftSessionId`, `WorkerType`,
`ContractEndDate`, `WorkMode`, `FirstHireDate`, `ActivatedAtUtc`, `IsOpen` (`Pending` ya da `Active` iken `true`; tekil dizinler
buna dayanır). Var olan `EndDate` istihdamın bitişidir; bu sürümde hep boştur ve sözleşme bitişi için kullanılmaz.

**Geçmiş — `EmployeeChangeHistory`:** `DraftSessionId`, `EmployeeId?`, `EventCode`, `OccurredAtUtc`, `ActorUserId` ya da sistem
aktörü, `Changes` (alan, eski, yeni), `ReasonText?`, `ReasonCode?`, `WorkflowInstanceId?`. Bu kayıt kişisel veri taşır;
merkezi denetime kopyalanmaz. Hassas alanın eski ve yeni değeri ayrı ayrı **şifreli** yazılır; satır anahtar sürümünü taşır, arama özeti taşımaz.

**Süren dış iş — `EmployeeExternalOperation`:** `EmployeeId`, `PersonId`, `EmploymentRecordId?`, `Kind` (`PersonDeactivate`, `AccountLink`), `OperationKey`
(işin kimliğinden türetilmiş GUID), `Status` (`Pending`, `Completed`, `Skipped`, `Rejected`), `RequestedByUserId`, `TargetUserId?`, `AttemptedAtUtc?` (ilk çağrıdan önce yazılır), `ResultCode?`. `TargetUserId`
yalnız hesap bağı işinde ve yalnız iş sürerken doludur, kesinleşince silinir; kalıcı bağ yalnız kullanıcı kaydındadır.

**Dizinler (`hcm_employee_protection_keys` dışında hepsi `TenantId` ile başlar):** tekil `EmployeeNumber`; tekil (`OwnerUserId`, `CreateIdempotencyKeyHash`); tekil
kısmi (`EmployeeId`) ve (`PositionId`), `IsOpen = true` koşuluyla; istekte tekil kısmi (`LinkedPersonId`), alan doluyken ve istek açıkken
(`IsOpen`: durum `Approved` ya da `Cancelled` değil); süren dış işte tekil kısmi (`PersonId`), `Status = Pending` koşuluyla; arama için (`EmploymentStatus`, `StartDate`),
(`OrganizationUnitId`), (`RequestStatus`, `OwnerUserId`), (`WorkEmail`), (`Protected.DateOfBirthDigest`), (`Protected.PersonalEmailDigest`); anahtar sürümü için istekte ve çalışanda (`Protected.EncryptionKeyVersion`, `Protected.DigestKeyVersion`),
geçmişte (`EncryptionKeyVersion`). Doğum tarihinin açık dizini **yoktur**;
kararı işletilen istek için kısmi (`PositionId`) ve (`OrganizationUnitId`), `ApplyStage` değeri doluyken (DL-6 kurar).

**Eski kayıtlar ve kısmi dizin (karar).** Eski taslakta `OwnerUserId` alanı **yoktur**; yineleme anahtarının özeti vardır ama tekilliği korunmadığı için aynı özet iki kayıtta bulunabilir.
- *Taslağın tekil dizini* (`TenantId`, `OwnerUserId`, `CreateIdempotencyKeyHash`) **kısmidir**: yalnız `OwnerUserId` değeri metin olan kayıtlar (`$type: "string"`). Alanın varlığına bakan süzgeç
  yetmez, sürücü boş değeri `null` yazar. Kimlik alanları bugünkü eşlemedeki gibi metin saklanır. (`LinkedPersonId`) ve (`PersonId`) dizinleri de değerin tipine bakar.
- *Okuma:* sınıf eşlemesi tanımadığı eski alanları yok sayar (bugün saymaz; `ExpiresAt` ve `Steps` kalkınca okuma patlardı). Sahipsiz taslak dönüştürülmez, kimseye açılmaz (404) ve listede görünmez.
- *Çalışan numarası dizini* kısmi değildir. Yinelenen eski numara varsa dizin kurulamaz ve servis açılmaz; bu yüzden sayım dağıtımdan önce yapılır (DL-1, "Veri").
- *Açık hassas değer.* Eski çalışan kaydında, taslakta ya da geçmişte bu üç alan şifresiz ve dolu ise servis **açılmaz**; günlüğe yalnız koleksiyon adı ve sayı yazılır. Eski taslağın serbest sözlüğü (`Steps`) ise açılışta değil,
  dağıtımdan önce sayılır. İkisinde de değer sessizce çevrilmez ya da silinmez; sayı sıfır değilse sahibe sorulur.

**Form alanı sayımı:** adım 1'de 9, adım 2'de 7 (yönetici salt okunur, sayılmaz), adım 3'te 2; toplam 18 → Compact.

## Repo Scope

Bu paketle yazılabilecek yollar:

- `services/Diten.HcmService/**`
- `frontend/Diten.Web/Controllers/HCM/EmployeesController.cs`
- `frontend/Diten.Web/Models/HCM/Employees/**` (yeni; `_Form.cshtml`'in tipli modeli)
- `frontend/Diten.Web/Views/HCM/Employees/**`
- `frontend/Diten.Web/Resources/Views/HCM/Employees/**` (7 dil)
- `frontend/Diten.Web.Tests/HCM/**` (yeni; web vekili günlüğünün testi, DL-2)
- `frontend/Diten.Web/wwwroot/assets/js/HCM/Employees/**`
- `frontend/Diten.Web/tests/hcm-employee-*.test.js`
- `frontend/Diten.Web/wwwroot/assets/js/custom/required-fields-tracker.js` ve testi: yalnız DL-3'ün isteğe bağlı adım rozeti;
  ortak dosyadır, eski çağıranların davranışı değişmez
- Yalnız yeni anahtar ekleme: `frontend/Diten.Web/Resources/SharedResource.{7}.resx`, `PageHelpResource.{7}.resx`,
  `frontend/Diten.Web/Services/Help/PageHelpCatalog.cs`
- `docs/guides/operations/dev-environment.md`, `docs/guides/operations/post-deploy-steps.md`: yalnız HCM adımları (DL-1): anahtar, eski kayıt sayımı (`count-legacy.json`), anahtar değişimi ve eski sürümlü kayıt sayısı
- `tests/architecture/audit-ledger/Diten.HcmService.md`, `tests/architecture/audit-ledger/CT-DECISIONS.md` (yalnız HCM izinin karar satırı) ve
  `tests/architecture/TenantArchitecture.ArchitectureTests/AuditTrailStandardTests.cs` içinde yalnız HCM: `PinnedCounts` borcu 8'den 0'a iner ve
  `AcceptedTrails`'e **bir iz eklenir**: `hcm-merkezi-iletim`, yol b, `ICentralAuditDeclaration`. Borç yalnız azalır; iz satırı Control Tower kararıdır (kabul, 2026-12-24)
- `tests/ui-compliance-baseline.tsv` içinde yalnız `HCM/Employees` satırları: kapananın silinmesi ve "Beklenen sapmalar"daki iki yeni satır. Yeni satır
  **sahibin ayrı iznini** ister (MOD-0286 AC-19); izin gerekçe sütununa yazılır, izin yoksa satır eklenmez
- `.github/ci/service-suites.tsv` içinde yalnız `hcm-app` satırı (DL-1): `Diten.BuildingBlocks.CentralAudit`, `.CentralAudit.Abstractions`, `.CentralAudit.Core` ve `Diten.HcmService.LocalSeed`
  klasörleri eklenir, yoksa ortak iletici değişince HCM testleri seçilmez ve bunu hiçbir test söylemez. *İzin:* AGENTS §4 bu yolu saymaz, `CODEOWNERS` da `.github/workflows/`'u sayar,
  `.github/ci/`'yi saymaz; ayrı sahip izni gerekmez, bu paketin onayı yeter. Dosya ortaktır, başka satıra dokunulmaz

Başka servisteki her dosya Ö tablosundaki işin **kendi** paketi ya da XMC-001 izniyle yazılır; bu paket o izni vermez.

## Protected Paths

- `services/Diten.Platform/**`, `services/Diten.AuthService/**`, `services/Diten.MdmService/**`,
  `services/Diten.Building.Blocks/**`, `services/Diten.HumanCapitalService/**`
- `gateway/Diten.ApiGateway/ocelot.json` (yalnız `integration-agent`)
- `.antigravity/**` (kayıt kodu tablosu dahil; sahip onayı), `Views/Shared/_Layout.cshtml`, `archive/**`
- `frontend/Diten.Web/Views/MasterData/LegalEntities/**`, `wwwroot/assets/js/MasterData/LegalEntities/**` ve öteki adım adım formlar
- `frontend/Diten.Web/wwwroot/assets/js/WorkCenterNext/**`
- `frontend/Diten.Web/Views/Shared/_LayoutTenantShell.cshtml`: ortak kabuk; içindeki eski form bağlantısı bu paketle değiştirilmez (DL-1, "Yayın")

## Dependencies

"Bugün" sütunu 2026-12-24'te kod okunarak yazıldı; hiçbir şey çalıştırılmadı. Her satır XMC-001 izni ister: *modül, dosya, sorun,
neden şimdi, risk, seçenekler, öneri* ile sahibe sorulur. Süreler yazan ajanın çalışma süresidir ve **tahmindir**, ölçülmedi.

| Ö | Modül ve yer | Bugün | Gereken | Hangi dilimi bekletir | Tahmin |
|---|---|---|---|---|---|
| Ö-1 | MOD-0023-FU06, onay motoru | FU06'nın paketi, karar kaydı ve DL-1…DL-3 kodu (41 dosya) yalnız `ERP-vNext-deneme-0359` deposunda, dal `lane/mod-0023-restricted-content` @ `e604ddb08`. Bu dosyalar ortak ata `ce376a66f`'den beri ana dalda değişmedi. DL-4 ve DL-5 (19 madde) hiçbir dalda bulunmadı | Paket ve onayı ile DL-1…DL-3 **taşınır, yeniden yazılmaz**; DL-4 (kısıtlı başlatma, güvenilir iptal, kurtarma) ve DL-5 (görev eylemlerinde serbest metin reddi) yazılır; izin denetimi değişikliği (A-17, seçenek 1 kabul edildi) de buradadır ve FU06 paketine **yeni sürüm** ve onay ister | DL-4 | 11–17 saat |
| Ö-2 | MOD-0040-FU02, kayıt kodu | `POST /api/internal/record-codes/allocate` var; kapalı listelerde İK servisi ve çalışan türü yok (`TrustedRecordCodeCredentialAuthenticator.cs`, `TransactionOwnedAuditSourceServices.cs`) | Tür `EMP`, grup öneki, İK çağıran bağı, istenen izin `mod0251.employee.submit`; kural dosyası §3 satırı (A-5) | DL-4 | 1–2 saat |
| Ö-3 | MOD-0018, kimlik servisi | Kapalı servis–kitle tablosunda İK yok (`ServiceIdentityTokenAudiencePolicy.IsAllowedPair`); belirli izinleri taşıyan kullanıcıları listeleyen uç görülmedi. Etkin kullanıcının e-postası hazır (`internal/users/contacts`). Kimlik servisi istemci başına **tek** kitle verir | Dört çift, dört ayrı istemci ("Servis kitleleri", aşağıda); önce dizin çifti; onaylayıcı adayları; "bu kullanıcı şu izinleri taşıyor mu" | DL-3 (dizin çifti), DL-4, DL-5, DL-6 | 6–9 saat |
| Ö-4a | MOD-0288, sistem okuması | Uçlar yalnız kullanıcı izniyle okur. Kişi araması `platform.person.search` ister; bu anahtar tohumda ve bildirimlerde yoktur, kendiliğinden platform kapsamıyla açılır ve kiracı rolüne **verilemez** | **Kişi arama** (ad; pasifler isteğe bağlı), pozisyon, birim ve elle atamayı servis kimliğiyle okuma; pozisyon ve birim yanıtında `changeInProgress` ilk günden bulunur (Ö-4c gelene dek `false`); yalnız dizin kitlesi ve `Diten.HCM` adı | DL-3 (kişi arama), DL-5 | 3–4 saat |
| Ö-4b | MOD-0288, kişi yazma | `PersonsController` yalnız okur, arar, doğrular; arama durum verilmezse pasifleri de döndürür | Sistem adına kişi açma, etkinleştirme, pasifleştirme; yalnız dizin kitlesi ve `Diten.HCM` adı; pasifler varsayılan aramada gizli. **İşlem anahtarı:** aynı anahtar ikinci kez hiçbir şeyi değiştirmez, arada başka işlem olsa bile ilk sonucu döndürür (kişi, önceki durum, bu anahtar değiştirdi mi) | DL-5, DL-6 | 3,5–5,5 saat |
| Ö-4c | MOD-0288, kullanım koruması (X17) | Koruma yok | Aşağıdaki "Dizin koruması"; DL-6'nın sorgusunu çağırır, bu yüzden **DL-6'dan sonra** yazılır; kabulü kendi paketinde, her yol için ret ve HCM'siz kiracıda geçiş | Hiçbirini; gerçek çalışan girilmeden önce biter | 3–4 saat |
| Ö-5 | Platform saat dilimi | Saat dilimi `WorkingHoursProvider` içinde çözülüyor; servisler arası uç yok | Şirketi alan okuma ucu, takvimle aynı çözüm sırasıyla (şirket, kiracı ayarı, kiracı varsayılanı, UTC); yanıt kaynağı söyler, okunamazsa 503. Sahibi MOD-0024: sözleşme §23 (uç `GET /api/internal/tenants/{tenantId}/time-zone?legalEntityId={id}`, `X-Internal-Api-Key`; `source` değerleri orada), dilim §24 DL-1. **Önkoşul:** MOD-0280-FU01 DL-11'in şirket saat dilimi alanı | DL-3 (kabul), DL-4, DL-5, DL-6 | 1,5–2,5 saat |
| Ö-6 | MOD-0018, izinler | 14 anahtar ekili (`DataSeeder.cs:34-57`): Admin hepsini, Viewer `search`, `view`, `view_status_history` taşıyor | Üç yeni anahtarın eklenmesi ve `ExplicitGrantOnlyPermissions` listesine alınması | DL-2, DL-3, DL-8 | 1–2 saat |
| Ö-7 | Hesap bağı (K-1), MOD-0360 (A-1) | Kullanıcı kaydında kişi alanı yok | İki yönde tekil Kullanıcı ↔ Kişi bağı; bağlama, çözme, bağı olmayan kullanıcıyı arama; denetim; Ö-4b ile aynı işlem anahtarı kuralı (bağı bu anahtar mı kurdu) | DL-8, DL-9 | 3,5–5,5 saat |
| Ö-8 | MOD-0024, Görev Merkezi | Her onay satırına geri çevirme, "bilgi iste" ve not alanlı devir de üretiliyor (`WorkItemProjectionService.cs`, `BuildActionableActions`); başlığı sahibi modül çözüyor (`IApprovalSourceResolver`) | İşe giriş türü için çözücü (kişi adı döndürmez); kısıtlı türde (`restrictedContent`) geri çevirme ve "bilgi iste" üretilmez, devirde not alanı olmaz | DL-7 | 2–4 saat |
| Ö-9 | Platform, modül kaydı | `HcmEmployeeMasterManifestProvider.cs`: tek sayfa, iki izin | Sayfa ve eylemlerin güncel listesi | DL-2 | 0,5–1 saat |
| Ö-10 | MOD-0220, şirket denetimi | `lookup-validation` ucu `mdm.legal-entities.read` kullanıcı izni ister (`LegalEntitiesController.cs:50-51`); MDM tek JWT şeması kabul ediyor | Aynı denetimin servis kimliğiyle okunması | DL-5 | 1,5–3 saat |

**Tahmin gerekçesi.** Ö-1: 19 madde altı yazım noktasına dokunur, sabotaj testi ister; taşımanın kendi yeşil koşusu vardır. Ö-3, Ö-10: yeni kitle ve
iki tarafta ret testleri. Ö-4: üç ayrı iş, yeni bir yazma yolu. **Paralel gidemez:** Ö-3, Ö-6, Ö-7 (kimlik servisinin aynı dosyaları); Ö-1, Ö-2,
Ö-4a…c, Ö-5, Ö-8, Ö-9'un ortak Platform dosyalarına (bağımlılık kaydı, katalog, izin) dokunan kısımları.
**Başlama sırası.** DL-1 yanında, izinleri alınmış üç hat açılabilir: Platform (önce MOD-0280-FU01 DL-11'in ayar alanı, **sonra Ö-5** (MOD-0024 §24 DL-1), DL-3 bekler; sonra Ö-1), kimlik (Ö-3, önce dizin çifti; sonra Ö-6 ve Ö-7), MDM (Ö-10; kitle adı
Ö-3 ile baştan sabitlenir). **Ö-4a ve Ö-4b, Ö-1'in DL-1…DL-3'ü taşındıktan sonra başlar** (FU06 DL-4 ve DL-5
beklenmez): ikisi de servis belirteci kabulüne dokunur ve Ö-1
`TrustedServiceTokenValidationExtensions.cs`'yi değiştirir. **Ortak dosya riski:** `AuditTrailStandardTests.cs` bütün servislerin borç sayısını tek yerde
tutar; DL-1 HCM borcunu 8'den 0'a indirir ve bir kabul edilmiş iz ekler, aynı anda başka hat bu dosyayı değiştirirse çakışır. **DL-1 ve DL-2 hiçbir servis kimliğini beklemez;** DL-3'ün kabulü Ö-3'ün dizin çiftini,
Ö-4a'yı ve Ö-5'i bekler, yazımı sahte sunucuyla önce başlayabilir.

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
| Bağsız hesap arama; bağ yazma, çözme, okuma | AuthService | Form, karar anı, profil, DL-9 | Servis kimliği (yöntemi Ö-7 seçer); HCM ucu `create_draft` ya da `link-account` ve kiracı geneli ister | Hayır: Ö-7 |
| Çalışan numarası | MOD-0040-FU02 | İlk gönderim | İK'nın kendi kimlik bilgisi + gönderenin JWT'si; `mod0251.employee.submit` | İzin evet; tür ve bağ hayır: Ö-2 |
| Şirketin saat dilimi (girilmemişse kiracınınki) | Platform | Form denetimi, gönderim, karar anı, gün başı | Servisler arası iç anahtar; istekteki ya da istihdamdaki `LegalEntityId` gönderilir | Hayır: Ö-5 |
| Denetim iletimi | MOD-0021 | Arka plan | Servisler arası iç anahtar (ortak iletici) | Evet |
| Pozisyon ve birim kullanımı | **HCM alıcı**, Platform çağırır | Dizin değişikliği | Servis belirteci (kullanım); HCM bugün kabul etmiyor (`Program.cs:57-58`) | Hayır: DL-6, Ö-3 |
| Çalışan özeti | **HCM alıcı**, İzin çağırır | İzin talebi, hak girişi | DL-9'da | Hayır: DL-9 |

**Dizin koruması (X17, Ö-4c).** "Açık istihdam" burada kararı işletilen isteği de kapsar. Açık istihdamı olan pozisyonda arşiv, silme, durumu "açık" dışına alma, bitiş yazma, başlangıcı istihdamdan
sonraya alma ve birim değiştirme; açık istihdamı olan birimde arşiv, silme, durum değiştirme, bitiş yazma ve şirket değiştirme reddedilir ve
kullanan çalışan sayısı gösterilir. Bugünkü yazma yolları: iki denetleyicinin `PUT`, `archive` ve `DELETE` uçları.
*HCM kullanmayan kiracı:* Platform önce kiracının çalışan modülü hakkına bakar; hak yoksa HCM'e sormaz ve değişikliğe izin verir. Hak varsa ve
HCM yanıt vermezse değişiklik reddedilir. Hakkı kaldırılan kiracıda koruma kalkar.

Hazır: ortak denetim ileticisi `Diten.BuildingBlocks.CentralAudit` (örnek `InventoryCentralAuditScope.cs`); karar okuma emsali
`PlatformProductIdentityWorkflowClient.cs` ve `ProductIdentityWorkflowRecoveryWorker.cs` (MDM).

## Runtime Constraints

1. **Kiracı.** Kiracının tek kaynağı doğrulanmış JWT'dir; başlık yalnız JWT ile aynıysa kabul edilir, farklıysa 400 (BL-324). Her
   sorgu `TenantId` ile sınırlıdır; başka kiracının kaydı 404. Arka plan işi kiracıyı işlediği kayıttan alır.
2. **Veri kapsamı (SEC-002).** Modül kiracının **bütün** şirketlerinde çalışır; bu yüzden **okuyan ve yazan her kullanıcı ucu**, kendi işlev izninin yanında
   `mod0251.employee.read-tenant-wide` ister (yeni anahtar, A-4): iptal, süreç sahibinin iptali, hesap bağı ve sahibin kendi taslağındaki uçlar dahil. İzin yoksa liste boş,
   belli bir kayda giden her uç 404 ve kayıt değişmez; kaydı olmayan taslak açma 403. Tek istisna `GET /me/employment-summary`'dir (DL-9); servis uçları kullanıcı kabul etmez.
   Onaylayıcı adayı olmak da bu izni ister. Tam taslağı yalnız sahibi okur; başkası özetini görür (Layout & Shell Contract). Birime göre daraltılmış görünüm yoktur.
   Denetim uç hattında tek yerdedir, uç uç yazılmaz; koşul DL-2 ile okuma, DL-3 ile taslak uçlarına gelir ve sonraki her uç onunla doğar (AC-69).
3. **Tek işlem.** Bir komutun iş kaydı, geçmiş satırı ve denetim giden kutusu aynı Mongo işlemindedir. Biri yazılamazsa hiçbiri
   yazılmaz ve kullanıcı denetimli bir hata alır. Mongo işlemi **çoğaltma kümesi** ister: servis açılışta `hello` yanıtında `setName` (ya da `mongos`) arar, yoksa
   nedenini adres yazmadan günlüğe düşüp **açılmaz**; işlemsiz yazmaya sessizce geçmez. Koleksiyon ve dizinler aynı açılış adımında, işlem dışında kurulur.
4. **Eşzamanlılık.** Her değişiklik beklenen sürümle gelir; eski sürüm 409. Karar işletme kiracı başına sıraya girer: işlem, kiracının tek
   kilit belgesini günceller ve benzer kişi aramasını aynı işlemde yineler.
5. **Servisler arası adımlar tekrarlanabilir.** Anahtar, istek kimliği, `SubmissionNo` ve işlem adından **türetilmiş GUID**'dir (aynı
   girdi aynı GUID; `EmployeeExternalOperation`'da işin kendi kimliğinden, böylece yeni bir iş eski yanıtı almaz); düz birleşik metin kısıtlı motorda 400 alır. Sıra hep: önce niyet kaydı, sonra dış çağrı, sonra kesinleştirme. Her komutun niyeti,
   yinelemesi ve yarıda kalma maddesi Implementation Notes'taki "Dış çağrı yapan komutlar" tablosundadır. Bir kişi için aynı anda **tek** dış iş sürer.
6. **Kapalı-başarısız.** Yetki, şirket, birim, pozisyon, kişi araması, saat dilimi, aday ya da karar okunamıyorsa işlem yapılmaz; "geçerli" sayılmaz. Karar anında
   okunamazsa istek `PendingApproval` kalır ve arka plan işi yeniden dener; taslağa döndürülmez.
7. **Gün.** Tarihler gün olarak tutulur; "bugün", istekteki ya da istihdam kaydındaki **şirketin** saat dilimiyle bulunur; şirkete saat dilimi girilmemişse kiracınınki kullanılır (K16, değişti). Şirket seçilmemişse gün denetimi yapılmaz ve istek "hazır değil"dir; şirket değişince denetim yinelenir. Form denetimi, gönderim, karar anı ve gün başı işi aynı kodu ve aynı saat dilimini kullanır; sunucunun, tarayıcının ya da formu dolduran kişinin günü kullanılmaz. Gün başı işinde bir şirketin saat dilimi okunamazsa yalnız o şirketin kayıtları bekler ve sonraki koşuda yeniden denenir; öteki şirketler aktifleşir, sağlık denetimi uyarır.
8. **Kişisel veri.** *Hassas alanlar* doğum tarihi, kişisel e-posta ve cep telefonudur; iş e-postası değildir. Günlüğe, denetime, hata gövdesine, adres satırına ve onay motoruna kişisel veri yazılmaz. Üç hassas alan
   veritabanında yalnız şifreli durur (aşağıda, "Şifreli alanlar"; A-13; sahip kararı, 2026-12-25). Hassas okuma ve okuma izi kuralları da A-13'tedir (değişmedi).
9. **Dışa aktarma kapalı.** Sunucuda uç yoktur; tabloda `exportPermitted: false` açıkça verilir. İçe aktarma yoktur.
10. **Dil ve yetkisiz ekran.** Yedi dil (en, tr, fr, es, zh, ar, ru); yetkisiz kullanıcıya kabuğun içinde tek açıklama
    (`_AccessDenied`), iskelet ve yönlendirme yok (UAS-001).

### Şifreli alanlar

**Örnek.** Ayşe'nin doğum tarihi 12.03.1990'dır. Veritabanını ya da yedeği eline geçiren kişi tarih yerine anlamsız bir metin görür. İK uzmanı aynı tarihi yazınca servis arama özetini hesaplar ve Ayşe'yi yine bulur.

**Kapsam.** Doğum tarihi, kişisel e-posta ve cep telefonu; üç yerde: işe giriş isteği, çalışan kaydı, değişiklik geçmişindeki eski ve yeni değer. Ad, soyad, iş e-postası, serbest gerekçe metni ve bir alanın dolu olup olmadığı **açık kalır**;
onları disk ve yedek şifrelemesi korur (Ready-for-dev Checklist).

- **Şifreleme.** AES-256-GCM, .NET'in kendi sınıfı (`AesGcm`), 128 bit etiket; her yazmada yeni rastgele 96 bit nonce. Saklanan değer: biçim baytı (`0x01`), nonce, şifreli metin ve etiket (base64). Doğum tarihi `yyyy-MM-dd` metniyle şifrelenir.
  *Bilinen sınır:* şifreli metnin uzunluğu e-postanın ve telefonun uzunluğunu gösterir.
- **Kayıt bağı.** Ek doğrulanmış veri: `hcm.employee.field|1|{TenantId:N}|{kayıt türü}|{kayıt kimliği:N}|{alan}|{anahtar sürümü}`; geçmişte alan adına `old` ya da `new` eklenir. Şifreli metin başka kiracıya, kayda, alana ya da eski/yeni
  gözüne taşınırsa açılmaz. Değer bir kayıttan ötekine geçince (onayda taslaktan çalışana, "Aynı kişi" kararında doğum tarihi çalışandan taslağa) çözülür ve
  yeni kaydın kimliğiyle **yeniden** şifrelenir, özeti yeniden üretilir; geçmiş satırı da kendi kimliğiyle şifrelenir. Şifreli metin kopyalanmaz.
- **Arama özeti.** HMAC-SHA256, 256 bit: `hcm.employee.match|1|{TenantId:N}|{dob ya da email}|{normalleştirilmiş değer}`. Doğum tarihi ve kişisel e-posta için vardır; telefon için yoktur, aranmaz. Aynı değer iki kiracıda farklı özet verir.
  *Normalleştirme:* tarih `yyyy-MM-dd`; e-posta kırpılır, Unicode NFC yapılır, kültürden bağımsız küçük harfe çevrilir. Saklanan e-posta yazıldığı gibi kalır.
  *Bilinen sınırlar:* aynı kiracıda aynı günde doğanların özeti aynıdır; tarih değil, eşitlik görünür. Hem veritabanını okuyan hem taslak açabilen kişi, tarih deneyip özetleri karşılaştırarak anahtarsız da sonuç bulabilir.
- **Benzer kişi (K14).** Doğum tarihi özeti aynı olan kayıtlar bulunur, ad-soyad bugünkü ortak kodla karşılaştırılır. Girilen iş ya da kişisel e-posta hem `WorkEmail` alanında (açık) hem kişisel e-posta özetinde aranır. Aday bulmak için şifre çözülmez.
  *Bilinen sınır:* girilen kişisel e-posta `WorkEmail` sorgusunda açık geçer; Mongo'nun yavaş sorgu günlüğüne düşebilir.
- **İki ayrı anahtar.** Şifreleme ve özet anahtarı ayrıdır. Doğum tarihinin olası değeri azdır: özet anahtarını bilen kişi bütün tarihleri deneyerek bulabilir. Bu yüzden özet anahtarı da en az şifreleme anahtarı kadar gizlidir.

**Anahtar nerede durur.** Her ortamın gizli ayarında, 32 rastgele bayt (base64). Koda, `appsettings` dosyalarına, veritabanına, günlüğe ve veritabanı yedeğine yazılmaz. Üretimde ortam değişkeninden, var olan `ISecretsProvider` ile okunur
(`Diten.BuildingBlocks.Security.Secrets`; emsal CRM'in `SecretsVisitQrKeyRing.cs`). Okuyucu HCM'de bugün **kayıtlı değildir**; DL-1 `Program.cs`'e `AddSecretsProvider` çağrısını ekler. Anahtarı okuyan sınıf Api'de, arayüzü Application'dadır; ortak kitaplık değişmez.
Okuyucu yalnız ortam adı `Production` iken ortam değişkeninden başka kaynağa bakmaz; canlının ortam adı bu yüzden dağıtımdan önce ölçülür (Ready-for-dev Checklist):

| Ortam değişkeni | İçeriği |
|---|---|
| `Hcm__EmployeeProtection__EncryptionKeys__{sürüm}` | Şifreleme anahtarı; birden çok sürüm olabilir |
| `Hcm__EmployeeProtection__DigestKeys__{sürüm}` | Özet anahtarı; birden çok sürüm olabilir |
| `Hcm__EmployeeProtection__CurrentEncryptionKeyVersion`, `Hcm__EmployeeProtection__CurrentDigestKeyVersion` | Yeni yazmada kullanılacak sürümün adı; gizli değildir |
| `Hcm__EmployeeProtection__RenewalEnabled` | Yenileme işinin düğmesi; varsayılan kapalı, gizli değildir |

Sürüm adı yalnız küçük harf ve rakamdır (`k1`, `k2`); alt çizgi yazılmaz, ortak çevirici onu ikiye katlar. Kayıt anahtarın yalnız sürüm adını taşır. Canlı anahtarların ikinci kopyası şirketin parola kasasında, veritabanı yedeğinden **ayrı** durur (öneri, A-18).
Kodda geliştirme anahtarı ya da varsayılan yoktur (CRM emsalinden bilinçli ayrılık): geliştirici kendi yerel anahtarını ortam değişkeniyle verir, testler her koşuda rastgele üretir.

**Açılış denetimi.** Aşağıdakilerden biri varsa servis açılmaz; günlük ayarın adını yazar, değerini yazmaz:
anahtar ya da güncel sürüm yok · anahtar 32 bayt değil · aynı bayt iki yerde kullanılmış · kayıtlarda geçen bir sürüm ayarda yok · anahtarın baytı o sürümün ilk kullanımdakiyle aynı değil · şifresiz hassas değer var.
Beşinci denetim `hcm_employee_protection_keys` ile yapılır: tür ve sürüm ilk kez görülünce, türü de içeren sabit bir metnin o anahtarla HMAC-SHA256 özeti yazılır, sonraki her açılışta karşılaştırılır; şifreleme `k1` ile özet `k1` ayrı kayıttır. İki kopya aynı anda ilk kez
açılırsa tekil dizin birini yazar; ötekisi yazılmış özetle karşılaştırır, aynı değilse açılmaz. Kaydı olmayan ama verisi olan sürüm de reddedilir. Deneme aracı kayıt yazmadan önce servisin **aynı** denetimini çalıştırır.

**Çözülemeyen değer.** Alan boş gösterilmez. İşlem 500 `HCM_PROTECTED_FIELD_UNREADABLE` ile durur, hiçbir alan kısmen dönmez, kayıt değişmez; günlüğe kayıt kimliği, alan adı, anahtar sürümü ve hata türü yazılır, değer yazılmaz. `view_sensitive` olmayan
kullanıcı için, listede ve servisler arası uçlarda bu alanlar hiç çözülmez; onlar etkilenmez. Kayıt kilitli kalmaz:

- *Çıkış:* iptal, geri çekme ve geri çevirme bu alanları çözmez; bozuk kayıtta da çalışır. Taslak okumasının 500 yanıtı değer taşımaz, yalnız kodu, `RequestStatus`'ü ve `ETag`'i taşır; form iletiyi ve o durumda izinli çıkış düğmesini (iptal ya da geri çekme) gösterir.
- *Karar işletilirken:* üç alan `Checking` adımında, dış çağrıdan önce çözülür. Değer bozuksa istek bu nedenle taslağa döner (çalışan ve kişi oluşmaz). Anahtar sürümü ayarda yoksa ayar hatasıdır: istek bekler, uyarı nedeni gösterir.
- *Onarım yoktur:* sahibi isteği iptal eder, yeni taslak açar. Çalışan kaydı ve geçmiş için de bu sürümde onarım yoktur; kayıt bulununca sahibe sorulur.

**Anahtar değişimi.** Yılda bir ve sızıntı şüphesinde hemen [öneri, A-18]; canlıda 3. adım ayrıca "Audited Events"teki canlı kuralına bağlıdır, sızıntıda oradaki acil yol işler. Sıra:

1. Yeni sürüm bütün HCM kopyalarına **eklenir**, güncel sürüm değişmez; kopyalar yeniden başlatılır.
2. Güncel sürüm yenisi yapılır. Eski kayıt eski anahtarla okunur; arama, ayardaki **bütün** özet sürümleriyle yapılır.
3. **Bütün kopyalar yeni güncel sürümle yeniden başladıktan sonra** `RenewalEnabled` açılır (canlıda "Audited Events"teki canlı kuralı kalkmadan açılmaz); arka plan işi eski sürümlü kayıtları yeniler: çözer, yeni nonce ile şifreler, özeti yeniden üretir. Silinmiş kayıtlar ve geçmiş dahildir. Kayıt arada değiştiyse atlar ve sonra yeniden dener; `Version` artmaz, açık form 409 almaz. Yarıda kalırsa kaldığı yerden sürer.
   Çözemediği kaydı değiştirmeden atlar, ötekileri bitirir ve kaydın kimliğiyle uyarır; eski anahtar o kayıt durdukça ayarda kalır. İş bitince ayar kapatılır.
   *Eski sürümlü kayıt sayımı:* her açılışta, dizinlerden ve anahtar denetimlerinden sonra, şifreleme **ya da** özet sürümü güncel olmayan kayıtlar koleksiyon başına sayılır; silinmişler ve geçmiş dahildir. `RenewalEnabled` kapalıyken sayı sıfırdan büyükse tek `Warning` satırı yazılır; servis yine açılır.
   Yenileme bitince aynı sayım koleksiyon başına tek `Information` satırıyla yazılır; atlanan kayıt varsa sayı sıfırdan büyüktür. Bu satırlarda yalnız koleksiyon ve sayı vardır; kiracı, kayıt kimliği, anahtar adı ve değer yoktur.
4. Bu bitiş satırında bütün koleksiyonların sayısı sıfır olunca (ölçü budur; `post-deploy-steps.md`'de adıyla yazılır) eski anahtar ayardan çıkarılır; erken çıkarılırsa servis açılmaz. **Kasadaki kopyası silinmez:** o anahtarla alınmış bir yedek durdukça gerekir.

**Kayıp ve yedekten dönme.** Anahtar ve kasadaki kopyası birlikte kaybolursa bu üç alan **geri getirilemez**; ad, iş bilgisi ve numara kalır, üç alan kişilerden yeniden toplanır (aracı bu pakette yoktur). Eski yedeğe dönülürse o yedeğin anahtar sürümü önce ayara
konur, yoksa servis açılmaz. Yalnız yedek sızarsa üç alan okunamaz; yedek ile anahtar birlikte sızarsa okunur ve anahtar değişimi sızmış yedeği korumaz.

**Kaybedilen.** Veritabanında bu üç alana göre sıralama, aralık süzme ("yaşı 30'dan büyük") ve parça arama yapılamaz. İlk sürümde böyle bir ekran yoktur.

**Neden bu yol.** Depoda hazır alan şifrelemesi yoktur (2026-12-25, çalışılan dalda kod arandı): MOD-0289 ve MOD-0012-FU01 yalnız tasarımdır, kodları yoktur; var olan parça gizli ayar okuyucusudur (`ISecretsProvider`). Kasa modülünü beklemek ilk parçayı durdurur; kod HCM içinde kalır, başka modüle dokunulmaz.
Bileşen tek arayüzün arkasındadır; kasa gelince yalnız anahtarın okunduğu yer değişir.

## Layout & Shell Contract

- Bütün sayfalar açıkça `Layout = "_LayoutTenantShell";` yazar.
- Menü anahtarları: `Nav.Domain.HUMANCAPITAL`, `Nav.Module.HCMEMPLOYEEMASTER`, `Nav.Page.EMPLOYEEMASTER` (üçü de var).

| Adres | Sayfa | İzin |
|---|---|---|
| `/HCM/Employees` | Liste | arama + kiracı geneli |
| `/HCM/Employees/Create` | Yeni çalışan formu | taslak açma + kiracı geneli |
| `/HCM/Employees/Edit/{draftId}` | Aynı form, var olan taslak | taslak açma + kiracı geneli; taslağın sahibi |
| `/HCM/Employees/Details/{id}` | Profil | görme + kiracı geneli |
| `/HCM/Employees/Requests/{draftId}` | İstek özeti, salt okunur (başkasının taslağı, bekleyen ya da iptal edilmiş istek) | görme + kiracı geneli |
| `/HCM/Employees/Approval/{draftId}` | Onay sayfası | `approve` + kiracı geneli; karar için aday olmak |

**İstek özeti.** Alanlar: ad soyad, durum, taslağın sahibi, şirket, birim, pozisyon, yönetici, başlangıç, çalışan türü, sözleşme türü ve bitişi, çalışma
biçimi, iş e-postası, gönderim tarihi. Doğum tarihi, kişisel e-posta ve cep telefonu yalnız `view_sensitive` ile; yoksa yanıtta da yoktur. Geçmiş
bölümü `view_status_history` ister. İK süreç sahibi başkasının taslağını ve motorda açık onay görevi olmayan takılı isteği buradan, nedenle iptal eder. Gönderen kendi bekleyen isteğini kilitli formda görür.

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
| `Create.cshtml`, `Edit.cshtml` | Aynı `_Form.cshtml`'i çizer | DL-1'de kalkar, DL-3'te yeniden yazılır; yeni |
| `_Form.cshtml` + `_FormStepPerson`, `_FormStepJob`, `_FormStepContact`, `_FormStepReview` | Dört adım | Yeni |
| `Details.cshtml` + `_DetailHeader`, `_DetailLegalProfile`, `_DetailEmploymentRecords`, `_DetailContact`, `_DetailHistory` | Profil | Değişecek; son ikisi yeni |
| `Approval.cshtml`, `_ApprovalL10n.cshtml` | Onay sayfası (Compact'a ek) | Yeni |
| `Request.cshtml`, `request.js` | İstek özeti (Compact'a ek) | Yeni |
| `index.js`, `details.js`; `form.js`, `approval.js` | Betikler | Değişecek; yeni |
| `Models/HCM/Employees/EmployeeFormViewModel.cs` | `_Form.cshtml`'in `@model`'i | Yeni (DL-3) |
| `_Draft*.cshtml`, `create-draft.js`, `create-draft.l10n.js` | Teknik kimlik girişli eski form | Kaldırılır (DL-1) |

- `_CreateEditOffcanvas.cshtml` ve `_DetailsQuickView.cshtml` yoktur. Kapılar: `quality-gate-datatable` ve aşağıdaki "Beklenen sapmalar" komutları.
- Metinler yerelleştirme dosyalarından; tarih `DitenDateField`; alan `.diten-field`; sağdan sola uyum için mantıksal sınıflar.

**Liste.** Sütunlar: çalışan no, ad soyad, birim, pozisyon, yöneticisi, başlangıç, hesap, durum. Hazır görünümler: Hepsi, Taslaklarım,
Onayımı bekleyen, Yakında başlayan. Süzgeç: ad ya da no, birim, durum. Durumlar: Taslak, Onay bekliyor, Başlangıcı bekliyor,
Aktif, İptal edildi. Numara yoksa "onayla verilir". "Hesap" sütunu DL-8'e dek çizilmez. Ada tıklayınca taslak sahibine form,
adaya onay sayfası, ötekilere istek özeti, çalışan satırında profil açılır. İptal edilmiş istek yalnız "İptal edildi" süzgecinde çıkar.

**Listenin yapımı (DL-2).** Tablo `_ListShell` ile (`DataMode = "server"`, `HasSelection = false` açıkça), davranış `DitenDataTable.createList` ile (`dataMode: 'server'`,
`savedView`, `toolbar.exportPermitted: false`) kurulur; sayfa `const endpoint = '/HCM/Employees/api'` üzerinden okur. Liste yanıtı fabrikanın sözleşmesine geçer
(`items`, `total`, `filteredTotal`; istekte `start`, `length`, `search`, `orderBy`, `orderDir`). Profili açan satır eylemi Golden Compact'taki gibi `quickView` anahtarı ve
`js-quick-view` sınıfıyla **sayfaya gider**, yan panel açmaz. Süzgeç seçenekleri `headers: getAuthHeaders()` ile okunur. `_IndexL10n` toolbar anahtarlarını (`Export`, `Import` dahil) taşımayı
sürdürür: doğrulayıcı anahtarı ister, ekranda karşılığı çizilmez.

**Beklenen sapmalar.** `verify_datatable_page.py` ve `tests/ui-compliance-baseline.tsv` okunarak, yukarıdaki yapıma göre **koddan türetildi; betik koşulmadı**. Bayraklar CI'ın
kullandıklarıdır (`scripts/uic_changed_pages.py`, `ci3`). "Sapma yok" beklenmez: çıkış kodu 1'dir ve **tam olarak** şu satırlar çıkar:

| Dilim | Komut | Beklenen numaralı satırlar (kontrol adı) | Tabanda |
|---|---|---|---|
| DL-2 | `python3 .antigravity/scripts/verify_datatable_page.py . --area HCM --module Employees --api-profile proxy --format gaps` | 1) `Server mode: export declared server-side (BL-452 — CSV/Excel = every matching row, not the page)` 2) `Index.cshtml has #offcanvasDetailsPreview` | 1: **yok**, yeni satır; 2: var |
| DL-3 ve sonrası | aynı komut, `--reference compact` ile | 1) DL-2'deki birinci satır 2) `Compact _Form.cshtml matches Details.cshtml section/card map` | 1: DL-2'de eklenen; 2: **yok**, yeni satır |

- *Nedenleri:* dışa aktarma bilinçli kapalıdır (AC-15). Yan panel Compact'ta aranmaz; DL-2'de `_Form.cshtml` olmadığı için `--reference compact` verilemez, betik yan paneli o yüzden
  ister ve satır DL-3'te kapanır. Form dört adım, profil dört bölümdür ve başlıkları aynı değildir. İkinci satırın bu adla çıkması için `_Form.cshtml` adımları, `Details.cshtml` bölümleri
  kendi metninde `<section>` ve yerelleştirilmiş başlıkla taşır; parçalar yalnız alanları içerir.
- *Taban:* iki yeni satır (`CI-3`, `HCM/Employees`) **sahibin ayrı iznini** ister; izin DL-2 ve DL-3 birleştirme isteğinden önce alınır, yoksa CI "YENİ KIRMIZI" verir. Bugünkü
  `HCM/Employees` satırlarından kapananlar silinir. Betik değiştirilmez.
- *İlk ölçüm:* DL-2'nin ilk işi listeyi bu yapıma geçirip komutu koşmaktır. Çıkan liste tablodakinden farklıysa iş durur ve fark sahibe sorulur; liste sessizce uydurulmaz.
- *`quality-gate-datatable`:* toplu seçim ve işlem, silme, dışa aktarma ve içe aktarma maddeleri "uygulanmaz" diye, gerekçesiyle işaretlenir; DL-2'de form sayfası ve yeni kayıt düğmesi
  maddeleri "DL-3'te" diye. Bölüm eşliği DL-3'te bilinen sapmadır. Kalan bütün maddeler işaretlidir.
- *Ölçülmeyen:* betik adım parçalarındaki alanları görmez; zorunlu alan işareti ile model uyumunu `hcm-employee-*.test.js` ölçer.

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
| Doğum tarihi | Evet | Bugünden önce | Arama özeti dizini | Benzer kişi |
| İş e-postası | Evet | E-posta biçimi, en çok 256, küçük harfe çevrilir | Arama dizini | Benzer kişi, konu kişi |
| Birim | Evet | Şirkete ait, başlangıçta açık, bitişi yazılmamış | — | MOD-0288 |
| Pozisyon | Evet | Birime ait, açık, bitişi yazılmamış, boş | Tekil kısmi (`IsOpen`) | MOD-0288 + istihdam |
| Sözleşme türü | Evet | `indefinite`, `fixed-term` (A-10) | — | — |
| Sözleşme bitişi | Yalnız belirli süreli | Başlangıçtan ve bugünden önce olamaz; süresizde gizli ve boş | — | — |
| Çalışma biçimi | Hayır | `full-time`, `part-time` (A-10) | — | — |
| Deneme süresi bitişi | Hayır | Başlangıçtan önce olamaz | — | — |
| İlk işe giriş tarihi | Hayır | Başlangıçtan sonra olamaz; boşsa başlangıç yazılır | — | — |
| Kişisel e-posta | Hayır | E-posta biçimi, en çok 256 | Arama özeti dizini | Benzer kişi |
| Cep telefonu | Hayır | En çok 32; rakam, boşluk, `+ - ( )` | — | — |
| Gerekçe (geri çevirme, geri çekme, iptal) | Evet | Kırpılır, 3–500 karakter | — | — |

- **Benzer kişi (K14):** aynı iş ya da kişisel e-posta; **ya da** aynı doğum tarihi ile büyük-küçük harf ve Türkçe karakter farkı
  gözetilmeden aynı ad-soyad. Çalışanlarda ve açık isteklerde aranır; dizinde yalnız ada bakılır ve servis kimliğiyle sorulur
  (kullanıcıya dizin arama izni verilmez). Form, gönderim ve karar anında çalışır. **İsteğin kendi açtığı kişi (`AppliedPersonId`) dizin aramasında
  aday sayılmaz**; o kişi bu arada başka bir çalışana ya da açık isteğe bağlandıysa ve başka isteğin açtığı her kişi adaydır.
- **Aday varsa karar zorunludur:** "Aynı kişi, eski kaydı kullan" ad ve doğum tarihini kilitler, eski numarayı korur; "Farklı kişi"
  onaylayıcıya gösterilir. Karardan sonra yeni aday çıkarsa karar yeniden istenir.
- **Aday yalnız dizindeyse** (çalışan kaydı yok, çoğunlukla pasif kişi) dizinde doğum tarihi ve numara yoktur: "Aynı kişi" **yalnız adı** kilitler, girilen doğum tarihi kalır ve
  düzeltilebilir, numara yeni alınır; onayda dizindeki aynı kişi etkinleşir.
- **Aday için dönen en az bilgi:** ad soyad, çalışan no, birim, durum ve eşleşme nedeni ("aynı e-posta", "aynı ad ve doğum tarihi", "aynı ad, yalnız dizinde"). Doğum tarihi,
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
- **Şifreli alan çözülemiyor** — 500 `HCM_PROTECTED_FIELD_UNREADABLE`; alan boş gösterilmez, kayıt değişmez. İptal, geri çekme ve geri çevirme çalışır. Karar işletilirken değer bozuksa istek nedeniyle taslağa döner; anahtar sürümü ayarda yoksa bekler.
- **Şifreleme anahtarı yok, yanlış ya da eksik sürümlü** — servis açılmaz, günlükte ayarın adı yazar.
- **Geri çekilmiş isteğe gelen eski karar** — durum değişmez; yalnız geçmişe yazılır (K26).
- **Gönderirken dizin, şirket, saat dilimi ya da kimlik servisi yok** — 503; niyet kaydı açılmaz, istek `Draft` kalır.
- **Numara kesin reddedildi** (grup öneki yok ya da uyuşmuyor 409, izin yok 403, 422) — motor çağrılmaz; istek hemen nedeniyle taslağa döner.
- **Gönderme ya da geri çekme yarıda kaldı** — istek ara durumda kilitli kalır; Implementation Notes'taki sırayla kesinleştirilir.
- **Onayın işletilmesi, başlamadan iptal ya da hesap bağı yarıda kaldı** — niyet kayıttadır; arka plan işi aynı anahtarla sürdürür, kişi başına ikinci dış iş başlamaz.
- **Takılı istek, motorda açık onay görevi yok** — süreç sahibi nedenle iptal eder; açık görev varsa 409 ve "bir aday geri çevirmeli" yazar.
- **Geri çekerken karar verilmiş** — iptal reddedilir; istek kilitli bekler (DL-4, AC-53), kararı DL-5 işletir ve sahibine "karar verildi" yazar (AC-80).
- **Motor kanıtı "tutarsız"** — durum değişmez, sağlık denetimi uyarır; elle bakılır.
- **Günlük iş bir gün çalışmadı** — sonraki çalışmada günü gelmiş bütün kayıtlar aktifleşir; başlangıç tarihi değişmez.
- **Eski sürümle kayıt** — 409. **Başka kiracının kaydı, kiracı geneli izni olmayan** — okuma, iptal ve hesap bağı dahil 404; listede boş sonuç.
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
| `mod0251.employee.change_status` | Başlamamış istihdamı iptal (kiracı geneli ile) |
| `mod0251.employee.read-tenant-wide` **[yeni]** | Bütün şirketlerde çalışma; `/me` dışındaki **her** kullanıcı ucunda (okuma, taslak, gönderme, geri çekme, onay, iptal, hesap bağı) ve adaylıkta öteki iznin yanında gerekir |
| `mod0251.employee.cancel-any-draft` **[yeni]** | Başkasının taslağını ve motorda açık onay görevi olmayan takılı isteğini nedenle iptal (İK süreç sahibi), ayrı uçtan; kiracı geneli ile |
| `mod0251.employee.link-account` **[yeni]** | Profilden hesap arama ve bağlama (kiracı geneli ile) |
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
- Bir uç tek **işlev** izni ister, kiracı geneli onun üstüne uç hattında aranır; işlev izni yoksa 403, kiracı geneli yoksa Runtime Constraints 2 (HCM'de iki `[HasPermission]` "ve" demektir); "ya da" gereken yerde ayrı uç açılır. Aday, sahip ve konu kişi denetimi işleyicidedir.
- Dizin ya da şirket izni eksik kullanıcıya form "şu izin gerekli" der; boş seçim listesi göstermez.
- **Adaylık dört izin ister:** `e.approve`, `e.read-tenant-wide` ve motorun iki izni. `read-tenant-wide` hiçbir role kendiliğinden
  gitmediği için `approve` ekili gelen Admin, biri bilerek vermedikçe aday olmaz ve listeyi göremez (A-14). Viewer için de aynı kapı geçerlidir.
- **Kullanıma alma notu:** bu tablo rol yönetiminden verilmeden liste boş, form kapalıdır; canlı kontrolden önce verilir. Aynı anda gerekenler: kiracının kayıt
  kodu grup öneki (yoksa her gönderim döner), dört servis çiftinin kiracı hakkı, motorun izin listesindeki İK girdisi, HCM'in AuthService adresi ve iç anahtarı.

## Gateway / API Routing Decision

**Ocelot değişikliği gerekmez.** `gateway/Diten.ApiGateway/ocelot.json:2890-2949` dört rotayı taşır: `/employees` `GET`, `/employees/drafts` `POST`,
`/employees/drafts/{everything}` `GET, POST, PATCH`, `/employees/{everything}` `GET, POST, PATCH, DELETE`; aşağıdaki dış yolların hepsi kapsanır. Port 5060 (AGENTS §3).

Kullanıcı uçlarının hepsi, `/me` dışında, tablodaki işlev izninin yanında kiracı geneli izni ister (Runtime Constraints 2).

| Yöntem ve yol (`/api/v1/hcm/employees` altında) | İşlem | Durum |
|---|---|---|
| `GET` (kök), `GET /{id}` | Liste, profil | Değişecek |
| `GET /{id}/history` | Geçmiş | Yeni |
| `POST /drafts`, `GET /drafts/{id}`, `PATCH /drafts/{id}` | Taslak; tam okuma ve düzenleme yalnız sahibi | Değişecek |
| `GET /drafts/{id}/summary`, `GET /drafts/{id}/history` | İstek özeti (`view`); istek geçmişi (`view_status_history`) | Yeni |
| `GET /drafts/{id}/check`, `GET /drafts/{id}/options` | Eksikler ve benzer kişiler; boş pozisyonlar | Yeni |
| `POST /drafts/{id}/similar-person-decision`, `POST /drafts/{id}/cancel` | Karar (yalnız `Draft`, başka durumda 409); sahibinin iptali | Yeni |
| `POST /drafts/{id}/cancel-any` | Süreç sahibinin iptali (`cancel-any-draft`); aynı komut: taslak (DL-3), motorda açık görevi olmayan takılı istek (DL-4) | Yeni |
| `POST /drafts/{id}/submit` | Gönderme | Değişecek (bugün denetleyici komutu çağırmadan 409 döner; DL-1 komutu çağırır, yanıt 409 kalır; DL-4 açar) |
| `POST /drafts/{id}/withdraw`, `GET /drafts/{id}/approval`, `POST /drafts/{id}/decision` | Geri çekme; onay sayfası | Yeni |
| `POST /{id}/employment/cancel`, `POST /{id}/account-link` | Başlamamış istihdam iptali (`change_status`); hesap bağı (`link-account`) | Yeni |
| `GET /drafts/{id}/account-options`, `GET /{id}/account-options` | Bağsız hesap arama: formda `create_draft`, profilde `link-account` (DL-8) | Yeni |
| `GET /api/internal/hcm/directory-usage` (kök dışı) | Pozisyon ve birim için X17 sorusu; açık istihdamlar **ve kararı işletilen istekler** (`ApplyStage` dolu); önce istekler, sonra istihdamlar, ikisi de birincil sunucudan okunur; aynı istek iki kez sayılmaz; en erken başlangıca sayılan isteğin `PlannedStartDate` değeri de girer; servis kimliği ister | Yeni; Gateway'e eklenmez |
| `GET /me/employment-summary` | Oturum sahibinin özeti (DL-9) | Yeni |
| `GET /api/internal/hcm/employees/{id}/employment-summary`, `GET /api/internal/hcm/employment-summaries` (kök dışı) | İzin'in servis okumaları (DL-9) | Yeni; Gateway'e eklenmez |

## Acceptance Criteria

- [ ] AC-1 (zorunlu) — [DL-1] Verildi: JWT'si A kiracısı, başlığı B kiracısı olan istek. Yapıldı: herhangi bir uç çağrılır. Beklenen: 400; başlık yokken JWT kiracısı kullanılır; A kullanıcısı B kaydını istediğinde 404.
- [ ] AC-2 (zorunlu) — [DL-1] Verildi: bir yazma komutu. Yapıldı: denetim giden kutusu yazımı hata verir. Beklenen: iş kaydı ve geçmiş satırı da yoktur; yanıt denetimli `Response<T>` hatasıdır.
- [ ] AC-3 (zorunlu) — [DL-1] Verildi: Platform denetim servisi kapalı. Yapıldı: taslak açılır. Beklenen: komut başarılı, giden kutu satırı iletilmeyi bekler (olay adı taşıdığı için `PendingV2`); servis açılınca iletilir ve ikinci satır oluşmaz.
- [ ] AC-4 (zorunlu) — [DL-1] Verildi: doğum tarihi, e-posta, telefon ve gerekçe taşıyan komutlar. Yapıldı: başarı ve ret yolları koşar. Beklenen: merkezi denetim kaydında ve günlükte bu değerlerin hiçbiri yoktur; olay adı vardır.
- [ ] AC-5 (zorunlu) — [DL-1] Verildi: aynı yineleme anahtarlı iki eşzamanlı istek. Yapıldı: taslak açılır. Beklenen: tek kayıt; ikinci çağrı aynı kimliği alır; tek geçmiş ve tek denetim satırı vardır.
- [ ] AC-6 (zorunlu) — [DL-1] Verildi: A'nın taslağı. Yapıldı: aynı kiracıdan, taslak açma izni olan B tam taslağı okumak ve düzenlemek ister. Beklenen: reddedilir (DL-2'nin özet ucu bunu değiştirmez), kayıt değişmez; A kendi taslağını doğum tarihiyle birlikte geri okur.
- [ ] AC-7 (zorunlu) — [DL-1] Verildi: 31 gün önce açılmış taslak. Yapıldı: sahibi açar. Beklenen: taslak düzenlenebilir; süre dolumu yoktur.
- [ ] AC-8 (zorunlu) — [DL-1] Verildi: her taslak değişikliği. Yapıldı: kaydedilir. Beklenen: geçmişe eski ve yeni değerle bir satır eklenir; geçmiş satırını değiştiren ya da silen kod yolu yoktur; tek istisna anahtar yenilemesidir, o da değeri değil yalnız şifresini yeniler (AC-88).
- [ ] AC-9 (zorunlu) — [DL-1] Verildi: yayımlanan uç listesi. Yapıldı: taranır. Beklenen: her iş ucu izin ister; tek istisna gerekçeli `[LoginOnly]` listesidir ve DL-9'a dek boştur; `workflow-decisions` ve deneme verisi uçları hiçbir ortamda yoktur; eski form adresi 404, listede yeni kayıt düğmesi yoktur.
- [ ] AC-10 (zorunlu) — [DL-1] Verildi: 200 dönen ama "pasif", "bulunamadı" ya da bozuk gövdeli dış yanıt. Yapıldı: referans denetlenir. Beklenen: "geçerli" sayılmaz.
- [ ] AC-11 (zorunlu) — [DL-2] Verildi: iki birimde iki çalışan; yalnız `search` ve `view` taşıyan kullanıcı. Yapıldı: liste ve profil istenir. Beklenen: liste boş, profil 404; kiracı geneli izin eklenince ikisi de görünür.
- [ ] AC-12 (zorunlu) — [DL-2] Verildi: çalışanlar ve açık istekler. Yapıldı: hazır görünüm, süzgeç, arama, sıralama ve ikinci sayfa kullanılır. Beklenen: sonuç sunucudan, toplam sayı doğru; çalışan başına bir satır, açık istek başına bir satır.
- [ ] AC-13 (zorunlu) — [DL-2] Verildi: izinsiz kullanıcı. Yapıldı: liste ve profil adresi açılır. Beklenen: kabuk içinde 403 açıklaması; başlık, tablo ve düğme çizilmez, yönlendirme yok. Form adresi bu dilimde kapalıdır, DL-3'te ölçülür (AC-67).
- [ ] AC-14 (zorunlu) — [DL-2] Verildi: `view` olan, `view_sensitive` olmayan kullanıcı. Yapıldı: profil açılır. Beklenen: doğum tarihi, kişisel e-posta ve cep telefonu yanıt gövdesinde de, geçmiş satırlarında da yoktur; Genel ve İş ve sözleşme görünür. Ayrı koşuda kaydın şifreli alanı bozuktur: bu kullanıcıda profil yine açılır; `view_sensitive` taşıyan kullanıcı hata iletisi görür, boş alan görmez.
- [ ] AC-15 (zorunlu) — [DL-2] Verildi: çalışan listesi. Yapıldı: araç çubuğu ve sunucu uçları incelenir. Beklenen: dışa aktarma girdisi ve içe aktarma yok; dışa aktarma ucu yok.
- [ ] AC-16 (zorunlu) — [DL-2] Verildi: profil. Yapıldı: başlık ve sekmeler okunur. Beklenen: kişi kimliği, sürüm ve etiket gibi teknik değer görünmez; yönetici K13'e göre bulunur, yoksa "yöneticisi yok" yazar.
- [ ] AC-17 (zorunlu) — [DL-2] Verildi: yeni alanları olmayan eski bir çalışan kaydı. Yapıldı: listelenir ve açılır. Beklenen: hata yok; eksik alan boş görünür.
- [ ] AC-18 (zorunlu) — [DL-3] Verildi: boş form. Yapıldı: son adıma doğrudan tıklanır. Beklenen: adım açılır; eksikler bağlantıyla listelenir; gönderme kapalı, taslağı kaydetme açıktır.
- [ ] AC-19 (zorunlu) — [DL-3] Verildi: üç zorunlu alan dolu. Yapıldı: sayaç okunur, sözleşme "belirli süreli" yapılır. Beklenen: önce 3 / 10, sonra 4 / 11; "süresiz"e dönünce 4 / 10 ve bitiş alanı boşalır.
- [ ] AC-20 (zorunlu) — [DL-3] Verildi: kaydedilmiş yarım taslak. Yapıldı: tarayıcı kapatılıp taslak yeniden açılır. Beklenen: bütün alanlar aynı değerle gelir.
- [ ] AC-21 (zorunlu) — [DL-3] Verildi: `IŞIK ÖZGÜR` adlı çalışan. Yapıldı: `ışık özgür` ve aynı doğum tarihi girilir; ayrıca farklı ad ve aynı iş e-postası girilir. Üçüncü koşuda ad yalnız dizinde, pasif bir kişidedir. Beklenen: üçünde de aday çıkar ve kullanıcıda dizin arama izni yoktur; dizin araması yanıt vermezse taslak kaydedilir, gönderme kapalı kalır; karar verilmeden gönderme kapalıdır.
- [ ] AC-22 (zorunlu) — [DL-3] Verildi: aday listesi. Yapıldı: "Aynı kişi" seçilir. Beklenen: ad ve doğum tarihi kilitlenir; açık isteği ya da istihdamı olan aday seçilemez; yanıtta adayın doğum tarihi, e-postası ve telefonu yoktur. Ayrı koşuda aday yalnız dizinde, pasiftir: neden "aynı ad, yalnız dizinde" yazar, yalnız ad kilitlenir, girilen doğum tarihi kalır ve düzeltilebilir.
- [ ] AC-23 (zorunlu) — [DL-3] Verildi: seçili birim ve başlangıç tarihi. Yapıldı: pozisyon listesi açılır. Beklenen: yalnız o birimin boş ve açık pozisyonları vardır; seçince yönetici salt okunur dolar.
- [ ] AC-24 (zorunlu) — [DL-3] Verildi: başkasının taslağı. Yapıldı: istek özetinden ve doğrudan uçtan iptal istenir. Beklenen: `cancel-any-draft` izni olmayan reddedilir; izni olan nedenle iptal eder; nedensiz iptal 400; `cancel-any-draft` olup kiracı geneli izni olmayan 404 alır ve taslak değişmez.
- [ ] AC-25 (zorunlu) — [DL-3] Verildi: yedi dil. Yapıldı: form ve liste açılır. Beklenen: eksik anahtar ve yazılı kalmış metin yok; Arapçada adım çizelgesi ve sayaç doğru yönde.
- [ ] AC-26 (isteğe bağlı) — [DL-3] Verildi: eksik alanı olan adım. Yapıldı: form açılır. Beklenen: adım etiketinde dolan / toplam yazar; ortak sayacı kullanan öteki formların görünümü değişmez.
- [ ] AC-27 (zorunlu) — [DL-4] Verildi: eksiksiz taslak ve iki aday. Yapıldı: iki kez hızlı gönderilir. Beklenen: tek onay işi, tek ayrılmış numara; istek kilitlenir, "Onay bekliyor" olur: **güncel `If-Match` ve yeni yineleme anahtarıyla** gelen `PATCH` ve benzer kişi kararı 409 alır, taslak ve geçmiş değişmez; aynı koşu `Submitting` ve `Withdrawing` durumlarında yinelenir. Ayrı koşuda gönderme, `PATCH`'in okuması ile yazması arasına girer: `PATCH` 409 alır. Ayrı depo testinde kayıt sırayla `Submitting`, `PendingApproval` ve `Withdrawing` durumunda ve sürümü N iken düzenleme ve karar güncellemesi beklenen sürüm N ile çağrılır: hiçbir belge değişmez; gönderen ve kiracı geneli izni olmayan Admin adaylar arasında değildir.
- [ ] AC-28 (zorunlu) — [DL-4] Verildi: tek onaylayıcı gönderenin kendisi; ayrıca iş e-postası gönderenin hesap e-postasıyla aynı taslak. Yapıldı: gönderilir. Beklenen: ikisi de gönderilmez, neden yazar.
- [ ] AC-29 (zorunlu) — [DL-4] Verildi: şirkete ait olmayan birim, bitişi yazılmış pozisyon ve dolu pozisyon. Yapıldı: her biri gönderilir. Beklenen: 409 ve düzeltilecek alan; motorda iş açılmaz.
- [ ] AC-30 (zorunlu) — [DL-4] Verildi: onay bekleyen istek. Yapıldı: sahibi nedenle geri çeker. Beklenen: istek taslak olur, motordaki iş kapanır, neden geçmiştedir; yeniden gönderim yeni iş açar ve aynı numarayı korur.
- [ ] AC-31 (zorunlu) — [DL-4] Verildi: motor işi açtı, HCM kesinleştiremeden durdu. Yapıldı: önce düğmeyle, ayrı koşuda arka plan işiyle sürdürülür. Beklenen: bu arada taslak düzenlenemez; aynı iş bulunur, ikincisi açılmaz, istek "Onay bekliyor" olur ve ayrılmış numara iki koşuda da **dolu ve aynıdır**. Motor 409 "tamamlanmadı" derken istek bekler, süre aşımında uyarı çıkar; 404'e dönünce taslak olur. Sonradan açılan iş, sahibi taslağı iptal edince motorda kapanır. Niyetin ve kesinleşmenin birer denetim satırı vardır; yineleme ikinci satır yazmaz, arka plan satırının aktörü sistemdir.
- [ ] AC-32 (zorunlu) — [DL-4] Verildi: gönderilmiş istek. Yapıldı: motorun örnek, görev ve geçiş kayıtları okunur. Beklenen: ad, e-posta, doğum tarihi ve serbest metin yoktur.
- [ ] AC-33 (zorunlu) — [DL-5] Verildi: aday onaylayıcı. Yapıldı: onay sayfası açılır. Beklenen: başlıkta çalışanın adı; durum, başlangıç, şirket, birim ve pozisyon, yönetici, sözleşme, iş e-postası, benzer kişi kararı, kaydı giren ve varsa "pozisyonda kendi elle ataması var" görünür (sistem kullanıcısı DL-8 ile gelir); "onaydan sonra iş bilgisi ekrandan değişmez" uyarısı vardır; izinsiz kullanıcı kabuk içinde 403 açıklaması görür.
- [ ] AC-34 (zorunlu) — [DL-5] Verildi: başlangıcı gelecekte olan istek. Yapıldı: onaylanır. Beklenen: dizinde yalnız görünen adla kişi, numaralı çalışan ve "Başlangıcı bekliyor" istihdamı oluşur; onaydan önce dizinde kişi yoktur.
- [ ] AC-35 (zorunlu) — [DL-5] Verildi: başlangıcı bugün ya da geçmiş olan istek. Yapıldı: onaylanır. Beklenen: aynı işlemde aktif olur; başlangıç tarihi değişmez.
- [ ] AC-36 (zorunlu) — [DL-5] Verildi: onay bekleyen istek. Yapıldı: gerekçesiz, sonra gerekçeyle geri çevrilir. Beklenen: ilki 400; ikincide istek taslak olur, gerekçe sahibine formun başında ve geçmişte görünür, motorda yalnız sabit neden kodu vardır.
- [ ] AC-37 (zorunlu) — [DL-5] Verildi: gönderen, konu kişi ya da onay izni olmayan biri. Yapıldı: sayfadan ve doğrudan uçtan onaylar. Beklenen: 403 ve neden; işin devredildiği izinsiz kişinin motordaki onayı da işletilmez, istek taslağa döner.
- [ ] AC-38 (zorunlu) — [DL-5] Verildi: aynı pozisyon için bekleyen iki istek. Yapıldı: ikisi eşzamanlı onaylanır. Beklenen: biri işletilir; öteki neden yazılarak taslağa döner; iki açık istihdam oluşmaz.
- [ ] AC-39 (zorunlu) — [DL-5] Verildi: geri çekilip yeniden gönderilmiş istek. Yapıldı: eski onay işinin kararı gelir. Beklenen: durum değişmez, geçmişe "yok sayıldı" yazılır.
- [ ] AC-40 (zorunlu) — [DL-5] Verildi: kişi açıldı, HCM işlemi yarıda kaldı. Yapıldı: karar yeniden işlenir. Beklenen: aynı kişi, aynı numara, tek çalışan, tek geçmiş satırı.
- [ ] AC-41 (zorunlu) — [DL-6] Verildi: saat dilimi UTC olan kiracıda biri İstanbul, biri Madrid saat dilimli iki şirket; her birinde 1 Şubat başlangıçlı bir çalışan. Yapıldı: iş 31 Ocak 20:59, 21:01, 22:59 ve 23:01 UTC'de koşar. Beklenen: İstanbul'daki 20:59'da bekliyor, 21:01'de aktif; Madrid'deki 22:59'da bekliyor, 23:01'de aktif. Ayrı koşuda 23:01'de Madrid şirketinin saat dilimi okunamaz (503): onun çalışanı bekler, İstanbul'daki aktifleşir, sağlık denetimi uyarır; uç düzelince sonraki koşuda Madrid'deki de bir kez aktifleşir.
- [ ] AC-42 (zorunlu) — [DL-6] Verildi: iş üç gün kapalı kaldı, iki örnek birlikte açıldı. Yapıldı: iş koşar. Beklenen: günü gelmiş bütün kayıtlar bir kez aktifleşir; her birinin tek geçmiş satırı vardır.
- [ ] AC-43 (zorunlu) — [DL-6] Verildi: başlangıcı gelmemiş çalışan. Yapıldı: nedenle iptal edilir, sonra aynı kişi yeniden işe alınır. Beklenen: istihdam iptal, dizindeki kişi pasif ve aramada yok; yeni girişte aynı çalışan kaydı ve numara kullanılır, kişi yeniden etkinleşir.
- [ ] AC-44 (zorunlu) — [DL-6] Verildi: aktif çalışan ya da konusu kendisi olan kayıt. Yapıldı: iptal istenir; ayrı koşuda `change_status` olup kiracı geneli izni olmayan Admin, kimliğini bildiği başka şirketteki başlamamış istihdamın iptalini ister. Beklenen: 409 ya da 403, ayrı koşuda 404; istihdam ve dizindeki kişi değişmez, dış çağrı yapılmaz.
- [ ] AC-45 (zorunlu) — [DL-6] Verildi: açık istihdamı olan pozisyon ve birim. Yapıldı: kullanım ucu servis kimliğiyle, sonra kullanıcı JWT'siyle çağrılır. Beklenen: ilkinde açık istihdam sayısı ve en erken başlangıç döner, ad dönmez; ikincisi reddedilir. Ayrı koşularda: `ApplyStage` dolu istek sayılır, işletilmeyen `PendingApproval` istek sayılmaz; iki okuma arasında istihdama dönüşen istek yine bir kez sayılır. Kilit koşuları: onay işletilince yalnız istihdam sayılır, istihdam iptal edilince sayı sıfırdır; başlangıçta kural reddinden ve telafiden sonra sayı sıfırdır; dizin uzun süre yanıtsızken istek sayılır ve sağlık uyarısı çıkar, yanıt gelip iş bitince istek artık sayılmaz.
- [ ] AC-46 (zorunlu) — [DL-7] Verildi: aday onaylayıcı. Yapıldı: Görev Merkezi açılır. Beklenen: "İşe giriş onayı" ve gönderim tarihi olan bir satır; aday çalışanın adı satırda, ayrıntıda ve yanıt gövdesinde yoktur; "Aç ve incele" onay sayfasına gider.
- [ ] AC-47 (zorunlu) — [DL-7] Verildi: aynı satır. Yapıldı: "Onayla"ya basılır; geri çevirme aranır. Beklenen: onay K26 denetiminden geçip işlenir; geri çevirme ve "bilgi iste" satırda sunulmaz, devirde not alanı yoktur.
- [ ] AC-48 (zorunlu) — [DL-7] Verildi: iki aday. Yapıldı: biri karar verir ya da istek geri çekilir. Beklenen: satır ikisinden de kalkar.
- [ ] AC-49 (zorunlu) — [DL-8] Verildi: formda seçilen hesap. Yapıldı: alan değişir ve istek onaylanır. Beklenen: ad ve iş e-postası dolar ve düzeltilebilir; onay sayfası "Bağlanacak" gösterir; onayla kullanıcı kişiye bağlanır; `Employee` belgesinde kullanıcı kimliği yoktur.
- [ ] AC-50 (zorunlu) — [DL-8] Verildi: başka kişiye bağlı hesap. Yapıldı: seçilir ya da onay anında bağlanmış bulunur. Beklenen: listede çıkmaz; onay anındaysa istek taslağa döner, yarım çalışan oluşmaz.
- [ ] AC-51 (zorunlu) — [DL-8] Verildi: hesabı olmayan aktif çalışan. Yapıldı: `link-account` izinli kullanıcı profilden hesap bağlar. Beklenen: bağ kurulur, liste "Bağlı" gösterir; istek ve sonuç için birer denetim satırı, bir geçmiş satırı vardır; aynı hesap ikinci kişiye bağlanamaz. `link-account` olup kiracı geneli izni olmayan 404 alır, bağ kurulmaz. Hesap `O'Brien` adıyla formda ve profilde aranır: web günlüğünün hiçbir kategorisinde ad, adın bir parçası ya da sorgu yoktur (AC-93'teki yakalama).
- [ ] AC-52 (zorunlu) — [DL-8] Verildi: hesabı bağlı ama iş e-postası farklı çalışan. Ayrı koşularda: istekte seçilen hesabın sahibi (e-posta farklı); yalnız e-postası aynı olan hesap. Yapıldı: her biri isteği gönderir ve onaylar; bir kullanıcı profilden kendi hesabını bağlar. Beklenen: hepsi 403; konu kişi aday listesinde de yoktur.
- [ ] AC-53 (zorunlu) — [DL-4] Verildi: motor işi kapattı, HCM kesinleştiremeden durdu; ayrı koşuda, iptalden hemen önce onay verildi. Yapıldı: arka plan işi koşar. Beklenen: ilkinde istek taslağa döner, neden bir kez yazılıdır ve kesinleşmenin tek denetim satırı vardır; ikincisinde istek `Withdrawing` kalır, düzenlenemez, taslağa dönmez ve kararı bekler (kararın işletilmesi AC-80).
- [ ] AC-54 (zorunlu) — [DL-5] Verildi: aynı yeni kişi için farklı pozisyonlu iki bekleyen istek. Yapıldı: ikisi eşzamanlı onaylanır. Beklenen: biri işletilir; öteki benzer kişi nedeniyle taslağa döner; iki çalışan ve iki etkin kişi kaydı oluşmaz. Eski (bağlı) bir kişi için ikinci açık istek, eşzamanlı denense de 409 alır.
- [ ] AC-55 (zorunlu) — [DL-5] Verildi: eskiden pasif olan kişi için onay. Yapıldı: kişi etkinleştikten sonra HCM işlemi kalıcı reddedilir. Beklenen: kişi yeniden pasif olur; önceden etkin ya da açık istihdamı olan kişiye dokunulmaz. Ret yerine yazma çakışması verilirse telafi çalışmaz, işlem yinelenir ve bir kez işlenir.
- [ ] AC-56 (zorunlu) — [DL-5] Verildi: Görev Merkezi'nden gelen karar ve kullanıcısı olmayan arka plan işi. Yapıldı: karar işletilir. Beklenen: şirket, birim, pozisyon, elle atama, **benzer kişi araması** ve izin denetimi servis kimliğiyle yapılır; her biri tek tek yanıtsız bırakıldığında istek bekler, yanıt gelince bir kez işletilir.
- [ ] AC-57 (zorunlu) — [DL-3] Verildi: dizin ya da şirket okuma izni olmayan İK kullanıcısı. Yapıldı: form açılır. Beklenen: eksik izin adıyla yazar; boş liste ya da sonsuz bekleme yoktur.
- [ ] AC-58 (zorunlu) — [DL-9] Verildi: hesabı bağlı aktif çalışan, bağsız kullanıcı ve başka kiracı. Yapıldı: `/me` özeti `asOf` ile istenir. Beklenen: ilki yalnız sözleşmedeki alanları alır; ötekiler 404 alır; istekte verilen çalışan kimliği yok sayılır; doğum tarihi, e-posta, telefon ve ad dönmez.
- [ ] AC-59 (zorunlu) — [DL-9] Verildi: çalışan kimliği. Yapıldı: özet İzin'in servis kimliğiyle, kullanıcı JWT'siyle ve Gateway üzerinden istenir. Beklenen: ilki döner; ikincisi reddedilir; Gateway'de yol yoktur (404).
- [ ] AC-60 (zorunlu) — [DL-9] Verildi: gelecekte başlayacak, aktif ve iptal edilmiş istihdam. Yapıldı: başlangıçtan bir gün önce ve başlangıç günü `asOf` ile okunur. Beklenen: `activeAsOf` yalnız başlamış, iptal edilmemiş istihdamda `true`; işe giriş tarihi istihdam kaydından gelir.
- [ ] AC-61 (isteğe bağlı) — [DL-9] Verildi: `updatedSince` değeri. Yapıldı: İzin'in eşitleme işi servis kimliğiyle sayfa sayfa okur. Beklenen: değişen her çalışan bir kez döner; kullanıcı JWT'si reddedilir.
- [ ] AC-62 (zorunlu) — [DL-2] Verildi: A'nın taslağı ve iptal edilmiş bir istek; `view` ve kiracı geneli taşıyan B. Yapıldı: özet ve geçmiş `view_sensitive` olmadan, sonra onunla istenir. Beklenen: ilkinde doğum tarihi, kişisel e-posta ve cep telefonu iki yanıtta da yoktur, ikincisinde vardır; `view_status_history` yoksa geçmiş 403; kiracı geneli yoksa 404.
- [ ] AC-63 (zorunlu) — [DL-2] Verildi: DL-2 sonundaki `Views/HCM/Employees` sayfaları. Yapıldı: taranır; "Beklenen sapmalar" tablosunun DL-2 komutu ve `quality-gate-datatable` koşulur. Beklenen: her sayfada `Layout = "_LayoutTenantShell"` açıkça yazılıdır; komut çıkış 1 ile tablodaki iki satırı verir, ne eksik ne fazla; yeni satır sahibin izniyle tabandadır; kapıda "uygulanmaz" sayılmayan her madde işaretlidir; `Help.EMPLOYEEMASTER.*` anahtarları yedi dilde vardır.
- [ ] AC-64 (zorunlu) — [DL-4] Verildi: Rol başına tam izin tablosundaki İK uzmanı. Yapıldı: gönderir; sonra `submit` izni alınıp yinelenir; ayrıca motorun genel başlatma ucunu çağırır. Beklenen: ilki "Onay bekliyor" olur; ikincisi 403; üçüncüsü reddedilir (A-17).
- [ ] AC-65 (zorunlu) — [DL-4] Verildi: grup öneki tanımsız kiracı. Yapıldı: gönderilir. Beklenen: istek beklemeden taslağa döner, neden sahibine yazılıdır, motorda iş açılmaz; önek tanımlanınca gönderim geçer.
- [ ] AC-66 (zorunlu) — [DL-5] Verildi: `Diten.MDM`'in ve HCM'in iş akışı kitleli belirteçleri. Yapıldı: dizinde kişi arama, açma ve pasifleştirme çağrılır; HCM'in dizin belirteciyle de onay başlatılır. Beklenen: hepsi reddedilir, kayıt oluşmaz; yalnız `Diten.HCM` adlı dizin belirteci dizinde kabul edilir.
- [ ] AC-67 (zorunlu) — [DL-3] Verildi: taslak açma izni olmayan, ayrı koşuda kiracı geneli izni olmayan kullanıcı. Yapıldı: yeni çalışan formunun adresi açılır, taslak açma ucu çağrılır. Beklenen: kabuk içinde 403 açıklaması; form, sayaç ve düğme çizilmez, yönlendirme yok; uç 403 verir ve taslak oluşmaz.
- [ ] AC-68 (zorunlu) — [DL-3] Verildi: saat dilimi UTC olan kiracıda İstanbul ve Madrid saat dilimli iki şirket, saat 31 Ocak 21:30 UTC (İstanbul'da 1 Şubat, Madrid'de 31 Ocak). Yapıldı: her şirket için doğum tarihi 31 Ocak, sonra 1 Şubat; sözleşme bitişi 31 Ocak, sonra 1 Şubat girilir (başlangıç ocak ayında). Beklenen: İstanbul şirketinde doğum tarihinin ilki geçer, ikincisi reddedilir; bitişin ilki reddedilir, ikincisi geçer. Madrid şirketinde doğum tarihinin ikisi de reddedilir, bitişin ikisi de geçer. Aynı taslakta şirket değiştirilince sonuç yeni şirkete göre değişir. Saat dilimi okunamazsa taslak kaydedilir, denetim "hazır değil" der. Gönderim ve karar anı AC-81'de ölçülür.
- [ ] AC-69 (zorunlu) — [DL-3] Verildi: bütün işlev izinlerini taşıyan ama kiracı geneli izni olmayan kullanıcı. Yapıldı: yayımlanan uç listesi taranır ve belli bir kayda giden her kullanıcı ucu, okuyan ve yazan, var olan bir kayıtla çağrılır. Beklenen: hepsi 404, kayıt değişmez, dış çağrı yapılmaz; istisna listesi yalnız DL-9'un `/me` ucunu kabul eder. Test uç listesini koddan okur; DL-4…DL-9'un yeni uçları listeye kendiliğinden girer.
- [ ] AC-70 (zorunlu) — [DL-4] Verildi: sahibi ayrılmış, `Submitting` durumunda takılı istek; motor "tamamlanmadı" diyor ve bekleme süresi dolmuş. Yapıldı: süreç sahibi nedenle iptal eder; ayrı koşularda motorda açık onay görevi vardır, karar verilmiştir, yanıt tutarsızdır ya da süre dolmamıştır. Beklenen: ilkinde istek iptal olur, neden geçmiştedir, aynı kişi yeniden girilebilir; öteki dört koşuda 409, istek değişmez ve nedeni yazar. Sahibin aynı anda süren yinelemesi bir iş açarsa istek iptal kalır, iş sahibin oturumuyla kapatılır.
- [ ] AC-71 (zorunlu) — [DL-4] Verildi: ayrı koşularda, numara ayrıldı ama motor çağrılmadan HCM durdu; taslak iptalinde motor geç işi kapattı ama HCM taslağı iptal edemeden durdu. Yapıldı: ilkinde beş dakika sonra yeniden gönderilir, ikincisinde sahibi iptali yineler. Beklenen: ilkinde istek önce taslağa döner, yeniden gönderim aynı numarayı kullanır; ikincisinde taslak iptal olur, motorda ikinci iptal kaydı ve merkezi denetimde ikinci satır yoktur.
- [ ] AC-72 (zorunlu) — [DL-5] Verildi: gerekçeli geri çevirme niyeti yazıldı; ayrı koşularda HCM motoru çağırmadan önce ve motor kararı aldıktan sonra durdu. Yapıldı: arka plan işi koşar; ilk koşuda ardından başka bir aday onaylar. Beklenen: ilkinde niyet tek başına hiçbir şeyi değiştirmez, onay işletilir ve yazılı gerekçe kullanılmaz; ikincisinde istek o gerekçeyle taslağa döner, gerekçe bir kez yazılıdır.
- [ ] AC-73 (zorunlu) — [DL-5] Verildi: dizinde olmayan yeni kişinin onayı. Yapıldı: HCM sırayla kişi açıldıktan sonra sonuç yazılmadan, sonuç yazıldıktan sonra ve telafinin ortasında durdurulur, her seferinde sürdürülür. Beklenen: ilk ikisinde kendi açtığı kişi benzer kişi sayılmaz, istek taslağa dönmez, tek kişi ve tek çalışan oluşur; üçüncüsünde telafi tamamlanır, kişi pasif olur, istek saklanan nedenle taslağa döner ve onay yeniden denenmez. Yeniden gönderilip onaylanınca aynı kişi etkinleşir, ikincisi açılmaz; ayrı koşuda o kişi bu arada başka istekle işe alınmışsa benzer kişi olarak çıkar, onay işletilmez.
- [ ] AC-74 (zorunlu) — [DL-6] Verildi: başlamadan iptal; istihdam iptal edildi, HCM dizine pasifleştirme gitmeden, ayrı koşuda gidip yanıt dönmeden durdu. Yapıldı: arka plan işi beklemeden aynı kişi yeniden işe alınıp onaylanır; sonra ilk pasifleştirme isteği geç ulaşır. Beklenen: onay önce süren işi bitirir, sonra kişiyi etkinleştirir; geç gelen istek hiçbir şeyi değiştirmez, kişi etkin kalır. Yeniden işe alım yoksa kişi arka planda pasif olur. İptalin ve sonucun birer denetim satırı vardır.
- [ ] AC-75 (zorunlu) — [DL-8] Verildi: profilden hesap bağlama; bağ kuruldu, HCM kesinleştiremeden durdu. Ayrı koşuda onay sırasında bağ kuruldu, HCM işlemi kalıcı reddedildi; üçüncüsünde bağ onaydan önce zaten vardı. Yapıldı: arka plan işi sürdürür. Beklenen: ilkinde bağ tektir, bir geçmiş satırı ile istek ve sonuç denetim satırları vardır, süren işte kullanıcı kimliği kalmaz; ikincisinde bağ çözülür; üçüncüsünde bağa dokunulmaz.
- [ ] AC-76 (zorunlu) — [DL-3] Verildi: DL-3 sonundaki sayfalar. Yapıldı: "Beklenen sapmalar" tablosunun DL-3 komutu ve `quality-gate-datatable` koşulur. Beklenen: her yeni sayfada `Layout = "_LayoutTenantShell"` açıkça yazılıdır; komut çıkış 1 ile tablodaki iki satırı verir, ne eksik ne fazla; ikinci satır sahibin izniyle tabandadır, yan panel satırı tabandan silinmiştir. Liste ya da formu değiştiren sonraki her dilim (DL-4, DL-5, DL-6, DL-8) aynı komutu aynı sonuçla yineler.
- [ ] AC-77 (zorunlu) — [DL-1] Verildi: `submit` izinli kullanıcı ve bir taslak. Yapıldı: geçerli gönderme isteği, ayrı koşuda `If-Match` başlığı olmayan istek yollanır. Beklenen: ilkinde komut çalışır, yanıt 409'dur, taslak ve geçmiş değişmez, tek `Failed` denetim satırı `hcm.employee-draft.submission-requested` adını ve `HCM_SUBMIT_NOT_ENABLED` nedenini taşır; ikincisinde yanıt 400'dür (`Response<T>`), denetim satırı yoktur. Bir taslağı sahibi olmayan düzenlemek isteyince 404 alır ve `Denied` satırı oluşur.
- [ ] AC-78 (zorunlu) — [DL-1] Verildi: çoğaltma kümesi olmayan tek düğümlü geçici Mongo; ayrı koşuda tek üyeli çoğaltma kümesi. Yapıldı: servis başlatılır. Beklenen: ilkinde servis açılmaz, günlükte neden yazar, bağlantı adresi yazmaz ve hiçbir kayıt oluşmaz; ikincisinde açılır, koleksiyonlar ve dizinler kuruludur, ilk yazma komutu başarılıdır.
- [ ] AC-79 (zorunlu) — [DL-1] Verildi: sahip alanı olmayan, aynı yineleme özetini taşıyan iki eski biçimli taslak ve üç hassas alanı boş bir eski çalışan. Yapıldı: servis başlatılır, eski taslak okunur, sonra aynı özetle iki yeni taslak açılır. Beklenen: dizinler kurulur, servis çökmez; eski taslak herkese 404'tür ve değişmez; yeni taslak bir tanedir.
- [ ] AC-80 (zorunlu) — [DL-5] Verildi: ayrı koşularda, `Withdrawing` durumunda ve motorda onaylanmış istek; `PendingApproval` durumunda ve motorda kararsız kapanmış istek; süreç sahibinin iptal ettiği, motorda sonradan karar verilen istek. Yapıldı: kararı okuyan iş koşar. Beklenen: ilkinde karar bir kez işletilir, sahibine "karar verildi" yazar; ikincisinde istek nedeniyle taslağa döner; üçüncüsünde istek iptal kalır, geçmişe "yok sayıldı" yazılır, kişi ve çalışan oluşmaz.
- [ ] AC-81 (zorunlu) — [DL-5] Verildi: AC-68'in kiracısı, iki şirketi, saati ve tarih değerleri. Yapıldı: istek aynı değerlerle gönderilir; ayrı koşuda aynı değerleri taşıyan istek onaylanır. Beklenen: gönderimde ve karar anında her değer AC-68'deki sonucu alır; karar anında geçmeyen istek nedeniyle taslağa döner, çalışan oluşmaz.
- [ ] AC-82 (zorunlu) — [DL-5] Verildi: onaylanmış istek; ayrı koşularda pozisyon yanıtında `changeInProgress` doğru; niyetten hemen sonra pozisyon silinmiş; kişi açıldıktan sonra, son adımdan önce pozisyon kapanmış; yanıtta `changeInProgress` alanı yok; dış iş gerekmiyor ve HCM başlangıçtan sonra duruyor; benzer kişi araması üst sınırı aşıyor. Yapıldı: karar işletilir. Beklenen: ilkinde istek bekler, taslağa dönmez, işaret kalkınca bir kez işletilir; ikinci ve üçüncüde çalışan oluşmaz, istek nedeniyle taslağa döner, üçüncüde açılan kişi telafiyle pasif olur; dördüncüde istek bekler ve uyarı çıkar; beşincide tek çalışan oluşur, işletmenin başladığını yazan denetim satırı birdir; altıncıda çalışan oluşmaz, istek bekler, uyarı nedeni "arama sınırı aşıldı" gösterir ve kişi verisi taşımaz, sınır yükseltilince istek bir kez işletilir. Biten her koşuda ve ret kararında `ApplyStage` boştur. Dizin okuması her koşuda niyetten sonradır.
- [ ] AC-84 (zorunlu) — [DL-1] Verildi: üç hassas alanı dolu taslak, bu alanların değiştirildiği düzenleme ve üretim deposuyla yazılmış çalışan. Yapıldı: geçici veritabanındaki **bütün** koleksiyonların (giden kutu ve anahtar koleksiyonu dahil) **ham belgeleri** doğrudan okunur. Beklenen: hiçbir belgede ve dizin tanımında doğum tarihi, kişisel e-posta ve telefon açık değildir (tarih, sayı, metin ve base64 biçimleri aranır); geçmişteki eski ve yeni değer şifrelidir; aynı değerin iki şifreli metni farklıdır; hassas değer taşıyan her belge anahtar sürümünü taşır; sahibi taslağı doğru değerlerle geri okur.
- [ ] AC-85 (zorunlu) — [DL-1] Verildi: şifreli taslak, çalışan ve ikisinin geçmişi. Yapıldı: ham belgede şifreli metin ayrı koşularda başka kayda, başka kiracıya, başka alana ve geçmişte eskiden yeniye taşınır; anahtar sürümü ya da tek bayt değiştirilir. Her koşuda kayıt üretim deposu ve çözücüsüyle okunur; taslakta ayrıca `GET /drafts/{id}` ve `PATCH /drafts/{id}` çağrılır. Beklenen: taslak, çalışan ve geçmişte her okuma çözme hatasıyla durur; değer, kısmi kayıt ve boş alan dönmez. Taslağın HTTP yanıtı 500 `HCM_PROTECTED_FIELD_UNREADABLE`'dır ve yalnız kod, `RequestStatus` ve `ETag` taşır; düzenleme reddedilir. Hiçbir ham belge değişmez; günlükte değer ve anahtar yoktur. Çalışanın ve geçmişin HTTP yanıtı AC-92'dedir.
- [ ] AC-86 (zorunlu) — [DL-1] Verildi: ayrı koşularda şifreleme anahtarı yok, özet anahtarı yok, 31 baytlık anahtar, tanımsız güncel sürüm, iki yerde aynı anahtar, kayıtlarda geçen sürümün ayarda olmaması, aynı sürüm adıyla başka anahtar. Yapıldı: servis Development ve Production ortam adıyla başlatılır. Beklenen: hiçbirinde açılmaz; günlük ayarın adını yazar, değeri yazmaz; doğru ayarla açılır. Şifreleme `k1` ve özet `k1` birlikte çalışır, iki ayrı denetim kaydı olur; iki kopya aynı anda ilk kez açılınca kayıt yine ikidir, anahtarı farklı olan kopya açılmaz. Ham veritabanında ve depodaki `appsettings` dosyalarında anahtar yoktur (bayt, base64 ve onaltılık yazım aranır).
- [ ] AC-87 (zorunlu) — [DL-1] Verildi: iki kiracıda aynı doğum tarihi ve kişisel e-posta. Yapıldı: ham belgelerdeki özetler okunur. Beklenen: aynı kiracıda eşit, iki kiracı arasında farklıdır; ` Ali@X.com ` ile `ali@x.com` aynı özeti verir; özet, kiracısız ya da şifreleme anahtarıyla hesaplanan değere eşit değildir; özet dizinleri vardır, `DateOfBirth` dizini yoktur.
- [ ] AC-88 (zorunlu) — [DL-1] Verildi: `k1` ile yazılmış taslak, silinmiş taslak, çalışan ve geçmiş. Yapıldı: `k2` eklenip güncel yapılır; yenileme işi yarıda durdurulup sürdürülür; ayrı koşuda aynı anda sahibi taslağı düzenler. Beklenen: iş bitmeden eski kayıt okunur ve özet aramasında bulunur; iş bitince ham belgelerin hepsi `k2` taşır, özetler yenilenmiştir, değerler ve `Version` aynıdır; sahibin düzenlemesi kaybolmaz. Bir kaydın değeri bozuksa iş onu atlar, ötekileri bitirir, kaydın kimliğiyle uyarır. `RenewalEnabled` kapalıyken hiçbir kayıt yenilenmez. `k1` erken çıkarılırsa servis açılmaz, sayı sıfırken açılır. Kapalıyken açılışta tek `Warning` satırı koleksiyon başına eski sürümlü kayıt sayısını verir (silinmiş, geçmiş ve yalnız özet sürümü eski olan kayıt dahil); eski kayıt yoksa ya da ayar açıksa bu uyarı yoktur. İş bitince koleksiyon başına tek `Information` satırı sıfır yazar; bozuk kayıt atlandıysa sayı sıfırdan büyüktür. Parti başına tek denetim satırı ve aynı `CorrelationId`'li tek yapısal günlük satırı vardır; iki partinin `CorrelationId`'si farklıdır; denetim satırının `EntityId`'si, yeni anahtar sürümünün `EmployeeProtectionKeyCheck` kaydının kimliğidir (şifreleme yenilendiyse şifreleme, yalnız özet yenilendiyse özet anahtarınınki); günlük satırı koleksiyonu, kayıt sayısını, eski ve yeni anahtar sürümünü taşır; ikisi de kişi verisi taşımaz.
- [ ] AC-89 (zorunlu) — [DL-1] Verildi: ham belge olarak yazılmış, doğum tarihi açık ve dolu eski çalışan; ayrı koşularda kişisel e-posta ya da telefon doludur ve üçü de boştur. Yapıldı: servis başlatılır; `count-legacy.json` sorgusu koşar. Beklenen: dolu olanlarda servis açılmaz, günlükte yalnız koleksiyon ve sayı yazar, belge değişmez; boş olanda açılır. Sayım bilinen sayıları verir, serbest sözlüğü dolu eski taslağı da sayar; çıktıda yalnız sayı vardır, veritabanı değişmez. Canlıda koşulacak dosya budur.
- [ ] AC-90 (zorunlu) — [DL-3] Verildi: şifreli kayıtlar: kişisel e-postası, girilen iş e-postasıyla aynı olan çalışan; iş e-postası, girilen kişisel e-postayla aynı olan açık istek; aynı doğum tarihli ve adlı, `k1` özetli çalışan (güncel sürüm `k2`). Yapıldı: benzer kişi denetimi koşar ve Mongo'ya giden komutlar yakalanır. Beklenen: üçü de aday çıkar; aynı doğum günlü ama başka adlı kişi ve başka kiracıdaki aynı kişi çıkmaz; komutlarda doğum tarihi ve kişisel e-posta açık geçmez (`WorkEmail` araması dışında). Ayrı koşuda "Aynı kişi" seçilir: taslaktaki doğum tarihi çalışanınkine eşittir, şifreli metni farklıdır ve sahibi onu geri okur. Başka koşuda taslağın şifreli alanı bozuktur: form iletiyi ve yalnız iptal düğmesini gösterir, iptal tamamlanır.
- [ ] AC-91 (zorunlu) — [DL-5] Verildi: onaylanmış istek; ayrı koşularda taslağın şifreli değeri bozuk ya da anahtar sürümü ayarda yok. Yapıldı: karar işletilir; ayrıca bozuk değerli bekleyen istek geri çekilir ve geri çevrilir. Beklenen: ilkinde çalışanın ham belgesinde üç alan şifrelidir, çalışan kimliğine bağlıdır, taslaktaki şifreli metinle aynı değildir ve doğru okunur; ikincisinde çalışan ve kişi oluşmaz, istek `HCM_PROTECTED_FIELD_UNREADABLE` nedeniyle bir kez taslağa döner; üçüncüsünde istek bekler, uyarı aynı nedeni gösterir, sürüm geri gelince bir kez işletilir. Geri çekme ve geri çevirme tamamlanır.
- [ ] AC-92 (zorunlu) — [DL-2] Verildi: `view`, `view_sensitive`, `view_status_history` ve kiracı geneli izin taşıyan kullanıcı; şifreli çalışan, istek ve ikisinin geçmişi. Yapıldı: ham belge AC-85'teki her bozmayla ayrı koşularda bozulur; profil, çalışan geçmişi, istek özeti ve istek geçmişi uçları çağrılır. Beklenen: bozuk alanı açan her uç 500 `HCM_PROTECTED_FIELD_UNREADABLE` verir; değer, kısmi yanıt ve boş alan dönmez. Çalışan ve çalışan geçmişinde yanıtta yalnız kod vardır; istek özeti ve istek geçmişinde koddan başka yalnız `RequestStatus` ve `ETag` bulunabilir. Ham belge değişmez; günlükte değer ve anahtar yoktur.
- [ ] AC-93 (zorunlu) — [DL-2] Verildi: ad ve e-posta içeren arama sorgusu; adlardan biri kesme işaretlidir (`O'Brien`). Yapıldı: liste sayfasının ürettiği sorgu web vekiline gider; ayrı koşularda servis 500 döner, bağlantı kurulamaz ve süre aşılır; web uygulamasının kendi `Program`'ı açılır, bütün günlük kategorileri, kapsamlar ve özel durum metni `Information` düzeyinde yakalanır. Beklenen: üç koşuda da vekilin kendi satırında yöntem, yol ve hata türü (500'de durum kodu) vardır; hiçbir kategoride sorgu dizesi, ad, adın bir parçası ya da e-posta yoktur.
- [ ] AC-94 (zorunlu) — [DL-3] Verildi: iptal edilmiş taslak. Yapıldı: sahibi güncel `If-Match` ve yeni yineleme anahtarıyla `PATCH` ve benzer kişi kararı gönderir; ayrı koşuda iptal, her iki isteğin okuması ile yazması arasına girer. Beklenen: hepsi 409 (`HCM_CONFLICT`) alır; taslak, sürüm ve geçmiş iptalin bıraktığı gibidir. Ayrı depo testinde kayıt `Cancelled` ve sürümü N iken düzenleme ve karar güncellemesi beklenen sürüm N ile çağrılır: hiçbir belge değişmez. `Draft` durumundaki taslakta aynı iki istek kabul edilir.

## Test Expectations

- **Yer:** `services/Diten.HcmService/tests/Diten.HcmService.Application.Tests` (kendi geçici Mongo'su; işlem testleri çoğaltma
  kümesi ister; bugünkü `DisposableHcmMongo.cs` `--replSet` olmadan tek düğüm açar, DL-1 tek üyeli kümeye çevirir) ve `frontend/Diten.Web/tests/hcm-employee-*.test.js`.
- **Deneme verisi.** DL-1…DL-4 çalışanı ekrandan oluşturamaz. Veriyi yalnız test tarafındaki bir araç yazar
  (`services/Diten.HcmService/tests/Diten.HcmService.LocalSeed/`, yeni): üretim depolarını kullanır, yapay ad yazar, yalnız yerel ve geçici
  veritabanı adını kabul eder, yayın çıktısına girmez; anahtarı servis gibi ortam değişkeninden alır ve yazmadan önce servisin aynı açılış denetimini koşar. **Serviste deneme verisi ucu ya da komutu açılmaz.**
- **Üretim kodu ölçülür.** Testte kuralın kopyası yazılmaz; HTTP istemcileri gerçek sınıfla ve sahte sunucuyla, izinler gerçek
  uç hattıyla sınanır.
- **Sabotaj kanıtı** (kod bilerek bozulur, test kırmızı olur, geri alınır; iki çıktı da rapora girer):

| Koruma | Bozma | Kırmızı olması gereken |
|---|---|---|
| Kiracı | Sorgudan `TenantId` süzgecini çıkar | AC-1 |
| Tek işlem | Giden kutuyu işlem dışında yaz | AC-2 |
| Ret kaydı | Submit komutundan `ICentralAuditRegulated`'ı kaldır | AC-77 |
| Çoğaltma kümesi | Açılış denetimini kaldır | AC-78 |
| Eski kayıtlar | Kısmi süzgeci dizinden kaldır | AC-79 |
| Kişisel veri sızıntısı | Denetim bilgisine `WorkEmail` ekle | AC-4 |
| Şifreli saklama | Bir alanı açık eşle; ayrıca geçmişte eski değeri açık yaz; ayrıca nonce'u sabitle | AC-84 |
| Şifrenin kayda bağı | Ek doğrulanmış veriden sırayla kiracıyı, kayıt kimliğini, alanı ve eski/yeni gözünü çıkar; ayrıca çözme hatasını boş değere çevir; ayrıca taslak yanıtına çözülebilen alanları ekle | AC-85 |
| Çözülemeyen alanın yanıtı (çalışan, geçmiş, özet) | Ek doğrulanmış veriden eski/yeni gözünü çıkar; ayrıca dört uçta ayrı ayrı çözme hatasını boş alana çevir; ayrıca hata yanıtına çözülebilen alanları ekle | AC-92 |
| Web vekili günlüğü | Vekil satırına arama değerini adressiz yaz; ayrıca özel durumu satıra ekle ve sahte istemcinin hata metnine adresi koy; ayrıca `Program.cs`'deki `AddQueryStringRedaction` çağrısını geçici kaldır; ayrıca `index.js`'te kesme işaretini kodlamayı kaldır; ayrıca 500 satırını kaldır. (Yalnız "tam adresi yaz" bozması geçersizdir: ortak süzgeç sorguyu keser, test yeşil kalır) | AC-93 |
| Hesap aramasında günlük | Formun, ayrıca profilin hesap aramasında kesme işaretini kodlamayı kaldır | AC-51 |
| İptal edilmiş taslak | Düzenlemeden, ayrıca karardan `RequestStatus` denetimini bütünüyle kaldır; ayrıca ikisinde de yalnız güncelleme süzgecinden durum koşulunu çıkar (**depo testi** kırmızı olur; yarış koşusu yeşil kalır, çünkü araya giren iptal sürümü artırır); ayrıca süzgeçten sürüm ve durum koşulunu birlikte çıkar (yarış koşusu) | AC-94 |
| Kilitli istek | Düzenlemeden, ayrıca karardan `RequestStatus` denetimini bütünüyle kaldır; ayrıca yalnız güncelleme süzgecinden durum koşulunu çıkar (AC-27'nin **depo testi**); ayrıca süzgeçten sürüm ve durum koşulunu birlikte çıkar (AC-27'nin yarış koşusu) | AC-27, AC-31 |
| Anahtar denetimi | Açılış denetimlerini sırayla kaldır; ayrıca Development için sabit anahtar ekle; ayrıca denetim kaydından türü çıkar | AC-86 |
| Arama özeti | Özetten kiracıyı çıkar; ayrıca şifreleme anahtarını kullan; ayrıca normalleştirmeyi kaldır; ayrıca açık `DateOfBirth` dizinini geri koy | AC-87 |
| Anahtar yenileme | Aramayı yalnız güncel sürümle yap; ayrıca değişti mi denetimini kaldır; ayrıca geçmişi ya da silinmiş kaydı atla; ayrıca çözülemeyen kayıtta işi durdur; ayrıca `RenewalEnabled` denetimini kaldır; ayrıca günlük satırından dört değeri tek tek çıkar; ayrıca günlük satırına başka `CorrelationId` yaz; ayrıca bütün partilere aynı `CorrelationId`'yi ver; ayrıca `EntityId`'yi boş bırak, ayrıca eski sürümün kaydını yaz | AC-88 |
| Unutulan yenileme | Açılış uyarısını kaldır; ayrıca sayımdan geçmişi, ayrıca silinmişleri çıkar; ayrıca yalnız şifreleme sürümüne bak; ayrıca bitiş satırını kaldır; ayrıca atlanan kaydı sayma | AC-88 |
| Eski açık değer | Açılıştaki açık değer denetimini kaldır; ayrıca sayım sorgusundan bir koleksiyonu çıkar | AC-89 |
| Şifreli benzer kişi araması | E-postayı yalnız kendi alanında ara; ayrıca yalnız güncel özet sürümüyle ara; ayrıca sorguya açık doğum tarihi koy; ayrıca "Aynı kişi" kararında çalışanın şifreli metnini kopyala | AC-90 |
| Onayda yeniden şifreleme | Taslağın şifreli metnini çalışana kopyala; ayrıca çözülemeyen alanı boş yazıp sürdür; ayrıca geri çekmede alanı çözmeyi dene | AC-91 |
| Tekrarsızlık ve pozisyon tekilliği | Tekil dizini kaldır | AC-5, AC-38 |
| Yarıda kalma | Niyet kaydını atla | AC-31, AC-53, AC-72…AC-75 |
| Numaranın motordan önce yazılması | Ara yazmayı kaldır | AC-31 (arka plan koşusu) |
| Gün başı işi | Bir şirketin saat dilimi hatasında bütün işi durdur; ayrıca okunamayan şirkette UTC kullan | AC-41 |
| Aynı kişi yarışı | Kiracı kilidini kaldır | AC-54 |
| Telafi | Açık istihdam denetimini atla | AC-55 |
| Kendi açtığı kişi | `AppliedPersonId` dışlamasını kaldır | AC-73 |
| Geç pasifleştirme | Onayda süren dış iş denetimini atla | AC-74 |
| Takılı istek | Motorda açık görev denetimini atla | AC-70 |
| Niyetten sonra okuma | Dizini `Checking` yazılmadan önce oku; ayrıca `changeInProgress`'i yok say; ayrıca alan yokken "yanlış" say; ayrıca dış işi olmayan onayda ikinci başlangıç satırını yaz; ayrıca son adımda eski yanıtı kullan; ayrıca uyarıdan bekleme nedenini çıkar | AC-82 |
| Özet alanları | Yanıta `DateOfBirth` ekle | AC-58 |
| Kullanım sorgusu ve kilit | Önce istihdamı, sonra isteği oku; ayrıca istekleri hiç sayma; ayrıca `ApplyStage` boşaltmasını kesinleştirmede, kural reddinde ve telafide ayrı ayrı kaldır | AC-45 |
| Uç izinleri | Bir uçtan `[HasPermission]` kaldır | AC-9 |
| Dış yanıt | Her 2xx'i geçerli say | AC-10 |
| Veri kapsamı | Kiracı geneli denetimini atla (iki kişi, iki birim; ayrıca bir yazma ucunda) | AC-11, AC-44, AC-69 |
| Türkçe ad karşılaştırma | Kültürsüz `ToLower` kullan | AC-21 |
| Görev ayrılığı | Gönderen denetimini kaldır | AC-28, AC-37 |
| Konu kişi | Seçilen hesap denetimini kaldır | AC-52 |
| Kitle ayrımı | Dizinde iş akışı kitlesini kabul et | AC-66 |
| İstek özeti | `view_sensitive` denetimini atla | AC-62 |
| Eski karar | `WorkflowInstanceId` karşılaştırmasını kaldır; ayrıca iptal edilmiş isteği işletilebilir say | AC-39; AC-80 |
| Gün başı ve gün sınırı | Şirketin saat dilimi yerine ayrı koşularda kiracınınkini ve UTC'yi kullan | AC-41, AC-68, AC-81 |
| Aday adı | Çözücüye ad ekle | AC-46 |
| Bağ tekilliği | İki yönlü denetimi kaldır | AC-50, AC-51 |

- **Mimari denetim:** her yazma komutu denetim defterinde kayıtlı; her depo yazması aynı işlemde; HCM borç listesi 8'den 0'a iner; kabul edilmiş izlere yalnız `hcm-merkezi-iletim` eklenir.
- **Kanıt seviyesi** (Control Tower SOP §23.1): E4 = kalıcı veri + yetki ve kiracı + denetim + hata yolları, çalışan serviste; ekran şart değildir.
  E5 = ilgili öteki modüllerle birlikte.

## Teslim dilimleri

| dilim | ad | kapsadığı bölümler | gerekli kanıt seviyesi | plan yetenek kimliği | plan MVP |
|---|---|---|---|---|---|
| DL-1 | Çekirdek kayıt: model, kiracı, yetki, denetim, taslak | Owned Objects, Entity Fields, Runtime Constraints, Audited Events | E4 | plan kimliği yok | plan satırı yok |
| DL-2 | Liste ve profil | Frontend File Contract, Authorization Convention | E4 | plan kimliği yok | plan satırı yok |
| DL-3 | Yeni çalışan formu, benzer kişi, taslak iptali | Frontend File Contract, Validation Rules | E4 | plan kimliği yok | plan satırı yok |
| DL-4 | Onaya gönderme ve geri çekme | Dependencies, Validation Rules, Failure Path to Verify | E5 | plan kimliği yok | plan satırı yok |
| DL-5 | Onay sayfası ve kararın işletilmesi | Failure Path to Verify, Authorization Convention | E5 | plan kimliği yok | plan satırı yok |
| DL-6 | Aktifleşme ve başlamadan iptal | Runtime Constraints, Failure Path to Verify | E5 | plan kimliği yok | plan satırı yok |
| DL-7 | Görev Merkezi satırı | Dependencies | E5 | plan kimliği yok | plan satırı yok |
| DL-8 | Kullanıcı hesabı bağı | Ownership and Boundaries, Dependencies | E5 | plan kimliği yok | plan satırı yok |
| DL-9 | Çalışan özeti okuma (İzin için) | Dependencies, Gateway / API Routing Decision | E5 | plan kimliği yok | plan satırı yok |

Sıra yukarıdaki gibidir. DL-1, DL-2 ve DL-3 onaya göndermeyi beklemez ve her biri ayrı kabul edilir, ama **aynı yayında çıkar** (DL-1, "Yayın"); DL-3 yalnız dizinin
servis aramasını (Ö-3 dizin çifti, Ö-4a) ve şirketin saat dilimini (Ö-5) bekler. DL-2 ile DL-3 aynı anda yazılmaz ya da
ortak dosyalar (`EmployeesController.cs`, `CoreHrEmployeeMasterModels.cs`, `SharedResource`, `PageHelp*`) tek hatta kalır. DL-6 ve DL-7,
DL-5'e; DL-8, DL-6'ya dayanır (süren dış iş kaydı orada kurulur, ikisi de profili değiştirir).

**Tahminlerin dayanağı:** yazan ajanın çalışma süresi; dilimde dokunulacak dosya sayısı (yaklaşık, aşağıda), yarış ve yarıda kalma testlerinin
sayısı ve en az üç derleme-test-düzeltme turu varsayımı. HCM'in derleme ve test süresi **ölçülmedi**; hepsi **tahmindir**. Bağımsız inceleme, sahip kararı,
canlı kontrol ve merge bekleyişi dahil değildir. Her dilim kendi maddelerinin testlerini ve sabotaj satırlarını getirir. Yollar `services/Diten.HcmService/src/` ya da `frontend/Diten.Web/` altındadır.

## Dilim ve kabul maddeleri

Her madde tam bir dilime bağlıdır; aynı dilim maddenin başında köşeli ayraçla da yazılıdır. AC-83 yoktur: numarası 10 Ocak sonrasına bırakılan arama sınırı kuralına ayrılmıştır.

| Dilim | Maddeler |
|---|---|
| DL-1 | AC-1…AC-10, AC-77…AC-79, AC-84…AC-89 |
| DL-2 | AC-11…AC-17, AC-62, AC-63, AC-92, AC-93 |
| DL-3 | AC-18…AC-26, AC-57, AC-67…AC-69, AC-76, AC-90, AC-94 |
| DL-4 | AC-27…AC-32, AC-53, AC-64, AC-65, AC-70, AC-71 |
| DL-5 | AC-33…AC-40, AC-54…AC-56, AC-66, AC-72, AC-73, AC-80…AC-82, AC-91 |
| DL-6 | AC-41…AC-45, AC-74 |
| DL-7 | AC-46…AC-48 |
| DL-8 | AC-49…AC-52, AC-75 |
| DL-9 | AC-58…AC-61 |

## Dilim ayrıntıları

### DL-1 — Çekirdek kayıt

- **Ön koşul:** paket onayı; A-8; A-13 (karar, 2026-12-25); `hcm-merkezi-iletim` izinin `AcceptedTrails`'e eklenmesi için Control Tower kararı (**kabul, 2026-12-24**; aynı değişiklikte
  `CT-DECISIONS.md`'ye yazılır). Başka modül işi yok.
- **Ön koşul, ortam ölçümü:** yerel ve canlı Mongo'nun çoğaltma kümesi olup olmadığı dağıtımdan önce ölçülür; yalnız `hello` yanıtında `setName` var mı diye bakılır, adres ve parola okunup
  yazılmaz, canlı ölçüm sahibin ayrı iznini ister. **İkisi de bugün ölçülmedi.** Tek düğüm çıkarsa kod yazılabilir (test kendi kümesini açar) ama DL-1 o ortama çıkmaz: servis hiç
  açılmaz, bugün çalışan liste de durur. Kümeye çevirmek ortam işidir, bu pakette değildir.
- **Ön koşul, anahtar (canlı):** DL-1 canlıya çıkmadan önce iki anahtar ve iki güncel sürüm ayarı konur, ikinci kopyalar kasaya girer (A-18). Bu koşul kod yazımını ve yerel kabulü bekletmez. Yerelde geliştirici kendi anahtarını üretir; anahtarı olmayan bilgisayarda İK servisi açılmaz. Adım
  `docs/guides/operations/dev-environment.md` ile `post-deploy-steps.md`'ye yazılır.
- **Değişecek:** `Domain/Entities/{EmployeeDraftSession,Employee,EmploymentRecord}.cs`; `Persistence/**`;
  `Infrastructure/Middleware/TenantResolutionMiddleware.cs`; `Infrastructure/ReferenceValidation/GatewayReferenceValidationClient.cs`;
  `Controllers/Hcm/EmployeeDraftsController.cs`; Create, Patch, Get ve Submit taslak işleyicileri; `Program.cs`; klasör ayrımı.
- **Gönderme ucu.** Bugün `EmployeeDraftsController.Submit` komutu **hiç çağırmadan** sabit 409 döner; yalnız bildirim eklemek deftere göre borcu kapatır ama hiçbir satır üretmezdi. DL-1'de denetleyici
  `SubmitEmployeeDraftCommand`'ı gönderir, `SubmitEmployeeDraftHandler` yine 409 döner (metni işleyicinin sabit kodudur), kayıt değişmez, onay başlatılmaz ve ret denetime yazılır. Komutun
  doğrulayıcısı ilk kez çalışır: `If-Match` ya da yineleme anahtarı yoksa 400. Borcun 0'a inişi bu davranışa dayanır (AC-77).
- **Hata eşlemesi.** Bugün `ValidationBehavior`'ın fırlattığı `ValidationException`'ı yakalayan yoktur ve biçim hatası 500 olur. DL-1 tek yerde eşler: biçim 400, beklenmeyen hata 500, ikisi de
  `Response<T>`; gövdede ve günlükte kişisel veri ve özel durum metni yoktur.
- **Yeni:** `EntityBase`; `EmployeeChangeHistory`; çoğaltma kümesi denetimi ve dizin kurulumu; işlem birimi; oturum kullanıcısı bağlamı (bugün yalnız kiracı bağlamı var);
  alan şifreleme ve arama özeti bileşeni, anahtar okuma ve açılış denetimi, sayım sorgusu, anahtar yenileme işi ("Şifreli alanlar"; özetler ilk kayıttan başlayarak DL-1'de yazılır, DL-3 onlarla arar);
  `HcmCentralAuditScope`; olay ve neden kataloğu, ortak ret sınıflandırması; sağlık denetimi; `Diten.HcmService.LocalSeed`.
- **Kaldırılır:** "Kaldırılacak komutlar" (Owned Objects), uçları ve web'deki iki vekili (`ValidateReferences`, `ReviewDraft`); `EmployeeDraftPayloadGuard` (yineleme özeti işlevi taşınır),
  `DraftAuditService`, `GovernedHcmAuditAppendClient`; eski form (`Create` eylemi, `Create.cshtml`, `_Draft*.cshtml`, `create-draft*.js` ve testi). `index.js` DL-1'de değişmez: listede bugün de
  yeni kayıt düğmesi **yoktur** (araç çubuğunda yalnız süzgeç ve görünüm kaydetme var); düğme DL-3 ile gelir.
- **Yayın.** `_LayoutTenantShell.cshtml` içindeki elle yazılmış menü bağlantısı `/HCM/Employees/Create`'e gider. Dosya ortaktır ve bu paketin kapsamında değildir; bağlantının varlığını
  `dynamic-module-menu-never-silent.test.js` de ölçer. DL-1 bu adresi kapatır, DL-3 yeniden açar; bu yüzden **DL-1, DL-2 ve DL-3 aynı yayında çıkar**. Aradaki geliştirme sürümünde bağlantının 404 vermesi
  **kabul edilen sınırdır**; canlıya böyle çıkılmaz.
- **Veri:** eski biçimli taslak ve çalışan, yinelenen çalışan numarası ile açık hassas değer taşıyan kayıt yalnız **sayılır**. Sayım, DL-1'in yazdığı tek salt okunur sorgu dosyasıdır (`Diten.HcmService.LocalSeed/count-legacy.json`): çıktısı yalnız toplam ve kaç kiracıda olduğudur; ad, kimlik, numara ya da değer yazmaz. Deneme aracı onu yalnız geçici
  veritabanında koşar, canlıya **bağlanmaz**. Canlıda aynı dosya **sahibin ayrı izniyle** elle koşulur (bugün ölçülmedi). Varsa dönüştürme yapılmaz,
  sahibe sorulur; taslaklar "Eski kayıtlar ve kısmi dizin" kararıyla zararsızdır, yinelenen numara ve açık hassas değer dağıtımı durdurur.
- **Adı ve yolu sabit:** `TenantResolutionMiddleware.cs` içindeki çelişki koşulu ve `EmployeeDraftSessionRepositoryMongoTests.cs` mimari testlerce yoluyla aranır; taşınmaz, silinmez.
  `TenantContradictionGuardTests` içindeki "başlıksız istek kiracısızdır" testi AC-1 ile bilerek değişir.
- **Kapsam dışı:** yeni ekran; DL-3 gelene dek ekrandan taslak açılmaz. Kiracı geneli koşulu DL-2 ve DL-3 ile gelir; bu dilimde
  taslağı yalnız sahibi okur.
- **Tek başına kabul:** çalışan servise uç çağrılarıyla (E4); taslaklar uçtan açılır, 31 günlük ve eski biçimli kayıtlar deneme aracından gelir.
- **Ajan:** `backend-architect`; inceleme `security-agent`, `testing-agent`. **Tahmin:** 13–20,5 saat (yaklaşık 76 dosya; bunun 6–9,5 saati şifrelemedir: bileşen ve anahtar okuma 1–1,5, eşleme ve özetler 1–1,5, açılış denetimi ve sayım 1–1,5, yenileme işi 1–1,5, altı maddenin testleri ve tek tek bozma koşuları 2–3,5; servisin ilk
  Mongo işlemi, ilk dizinleri, ilk ileticisi ve depodaki ilk `ICentralAuditRegulated` komutları birlikte geliyor). Sürüm 9'un payı 0,5–1 saattir (tahmin): eski sürümlü kayıt sayımı ve bitiş satırı, `EntityId`, partiye özgü `CorrelationId` ve AC-88'in yeni bozma koşuları.
  **Gerçekleşen:** DL-1'in yazımı yaklaşık 72 dakika sürdü (kod sohbetinin raporu; denetim hariç, bu pakette ayrıca ölçülmedi). Yazım sürüm 9'un DL-1'e eklediği bütün şartları kapsamayabilir. Tek ölçümdür; öteki dilimlerin tahmini buna göre değiştirilmedi.

### DL-2 — Liste ve profil

- **Ön koşul:** DL-1; Ö-6 (kiracı geneli anahtar), Ö-9; A-4, A-6; birleştirme isteğinden önce taban satırı için sahibin ayrı izni ("Beklenen sapmalar"). Yönetici ve birim adı kullanıcının JWT'siyle okunur; Ö-4 beklenmez.
- **Değişecek:** `SearchEmployees*` (iki kaynaktan tek sayfalı sonuç: Mongo'da birleştirme, iki kolda da kiracı süzgeci; birim süzgeci;
  hazır görünümler); `Views/HCM/Employees/{Index,_Filter,_DataTable,Details,_Detail*}`; `index.js`; `details.js`; web denetleyicisinin 403 yolu;
  profil adresi (bugün `/HCM/Employees/{id}`, `Details/{id}` olur; eski adrese yalnız `index.js` gidiyor).
- **Yeni:** `GetEmployeeHistoryQuery`, `GetEmployeeDraftSummaryQuery`, `GetEmployeeDraftHistoryQuery`; `Request.cshtml` (iptal düğmesi DL-3'te gelir);
  `_DetailContact`, `_DetailHistory`; sayfa yardımı; çözülemeyen alanın iletisi yedi dilde.
- **Web vekili günlüğü** (AC-93). Kodda okundu, koşulmadı: `Controllers/HCM/EmployeesController.cs` hata satırına hedef adresi sorgusuyla ve özel durumu verir. Ortak süzgeç (`Services/Http/QueryStringRedactingLoggerFactory.cs`, BL-517; `Program.cs`'de bağlı) sorguyu bütün kategorilerde keser; .NET'in `HttpClient` ve gelen istek satırları da
  buna dahildir. **Kesmediği iki yer:** özel durumun metni ve adreste kodlanmamış kesme işaretinden sonrası (`O'Brien` aramasında `'Brien` kalır; `index.js` `encodeURIComponent` kullanır, o bu işareti kodlamaz). Servis 500 dönünce vekil bugün hiç satır yazmaz.
  DL-2: vekil satırı yalnız yöntem, yol (sorgusuz) ve hata türünü yazar, özel durum nesnesini vermez; servis 5xx dönünce de yöntem, yol ve durum koduyla bir satır yazar; `index.js` kesme işaretini `%27` olarak kodlar. **Kural:** adres sorgusunda ad ya da e-posta gönderen her HCM sayfası (liste, form, profil; DL-8'in hesap araması dahil) aynı kodlamayı kullanır ve AC-93'ün kesme işareti koşusunu kendi aramasında yineler. Ortak süzgece ve `Program.cs`'ye dokunulmaz, ek izin gerekmez.
- **Kapsam dışı:** dışa ve içe aktarma, toplu işlem, yöneticinin kendi ekibini görmesi, kapsam dışı sekmeler (İzin, Evrak ve ötekiler
  "yakında" diye de çizilmez).
- **Tek başına kabul:** deneme aracının yazdığı çalışanlarla (iki şirket, beş durum, eski biçimli kayıt). DL-5'ten sonra gerçek
  akıştan doğan bir çalışanla kısaca yinelenir.
- **Ajan:** `backend-architect`, `frontend-ui-ux`, `l10n-agent`. **Tahmin:** 6,25–9 saat (yaklaşık 47 dosya, 14'ü dil dosyası,
  deneme aracı dahil). Artış 1–1,5 saattir (tahmin): AC-92'nin dört uçta bozma koşuları ve AC-93'ün bütün kategorileri yakalayan web testi.

### DL-3 — Yeni çalışan formu, benzer kişi, taslak iptali

- **Ön koşul:** DL-1, DL-2 (istek özeti); Ö-6; **Ö-3'ün dizin çifti ve Ö-4a** (kişi arama); **Ö-5** (saat dilimi); A-10; birleştirme isteğinden önce ikinci taban satırı için
  sahibin ayrı izni. Birim, pozisyon, atama ve şirket kullanıcının JWT'siyle, elle
  atananın e-postası var olan iç uçtan okunur. Yazım Ö-4a'yı ve Ö-5'i beklemeden sahte sunucuyla başlar; kabul bekler. Ö-3'ün kalanı, Ö-4b ve Ö-10 beklenmez.
- **Değişecek:** `Create.cshtml` (DL-1'de kalkmıştı, aynı adreste yeniden yazılır; menü bağlantısı böylece yine çalışır), listedeki yeni kayıt düğmesi, web denetleyicisi, `EmployeeDraftCreate` dil dosyaları; `PatchEmployeeDraftHandler` (durum denetimi).
- **Durum denetimi.** İptal edilmiş taslak bu dilimle doğar; bugün `PatchEmployeeDraftHandler` `RequestStatus`'e bakmaz. `PATCH` ve benzer kişi kararı yalnız `Draft` durumunu kabul eder, başka her durumda 409 döner; taslak ve geçmiş değişmez. Denetim güncelleme koşulunun içindedir, yalnız önceden okumaya dayanmaz; sürüm koşulundan ayrı, kendi depo testiyle ölçülür (AC-94).
- **Yeni:** `Edit`, `_Form` ve dört adım parçası, `form.js`, `CheckEmployeeDraftQuery`, `GetEmployeeDraftOptionsQuery`,
  `DecideSimilarPersonCommand`, `CancelEmployeeDraftCommand`, `EmployeeDraftRules`, `SimilarPersonMatcher`, `EmployeeFormViewModel`, şirket saat dilimi istemcisi,
  taslak uçlarında kiracı geneli denetimi ve uç tarama testi; çözülemeyen taslakta ileti ve iptal düğmesi (AC-90).
- **Kapsam dışı:** "Ek iş bilgileri", adres, evrak, hassas alanlar; "Sistem kullanıcısı" alanı DL-8'e dek çizilmez; gönderme düğmesi
  DL-4'e dek çizilmez.
- **Tek başına kabul:** taslak ekrandan açılır, kaydedilir, iptal edilir; benzer kişi için çalışanlar deneme aracından gelir. "Gönderme kapalı"
  maddeleri kontrol adımının "hazır değil" sonucuyla ölçülür; düğmenin kendisi DL-4'te yeniden ölçülür.
- **Ajan:** `frontend-ui-ux`, `backend-architect`, `l10n-agent`. **Tahmin:** 6,5–10,5 saat (yaklaşık 48 dosya); isteğe bağlı rozet ayrıca
  0,5–1 saat. Artış 0,5–1 saattir (tahmin): iki uçta durum denetimi, AC-94'ün depo testi ve yarış koşuları. DL-4'ün tahmini düşürülmedi; ara durumlar ve onların yarışı orada ölçülür.

### DL-4 — Onaya gönderme ve geri çekme

- **Ön koşul:** DL-3; Ö-1, Ö-2, Ö-3 (Ö-5 DL-3 ile gelmiştir); A-2, A-5, A-14, **A-17**.
- **Kilit önce gelir.** `PATCH` ve benzer kişi kararının durum denetimi DL-3'te gelir (AC-94). Gönderme ucu bu denetim olmadan **açılmaz**. DL-4 yeni ara durumları (`Submitting`, `PendingApproval`, `Withdrawing`) iki uçta da ölçer: 409, taslak ve geçmiş değişmez (AC-27, AC-31).
- **Değişecek:** `SubmitEmployeeDraft*`; `CancelEmployeeDraftHandler` (geç açılan işi kapatma; süreç sahibinin takılı isteği iptali); `Infrastructure/Workflow/GatewayWorkflowStartClient.cs` yerine güvenilir istemci (bugünkü kayıtlı
  değil ve genel uca gidiyor).
- **Yeni:** `WithdrawEmployeeDraftCommand` ve iki sistem kesinleştirme komutu; aday ve kayıt kodu istemcileri; iş akışı belirteci; niyetleri kesinleştiren arka plan işi. FU06'nın
  kapsam dışı bıraktığı iki parça da buradadır ve MOD-0023 sahibinin XMC-001 iznini ister: `Seed/workflow-templates/product-identity-templates.json`
  içinde kısıtlı işe giriş şablonu ve `TrustedWorkflowStartAuthorization:Entries` ayarında İK girdisi (depoda geliştirme ayarı; canlı değeri ayrı işletim işidir).
- **Sabit neden kodları** (şablonda; kiracıya kapalı): `HIRE_APPROVED`, `HIRE_REJECTED`, `HIRE_WITHDRAWN` ve Görev Merkezi'nin gönderdiği
  `WORKCENTER_APPROVE`, `WORKCENTER_REJECT`, `WORKCENTER_DELEGATE`.
- **Kapsam dışı:** karar işletme (motorda verilmiş karar, DL-5 gelene dek isteği kilitli bekletir; bu yüzden DL-4, DL-5 olmadan kullanıma açılmaz); hatırlatma ve süre aşımı.
- **Ajan:** `backend-architect`; ortam ayarı adları için `integration-agent`; inceleme `security-agent`. **Tahmin:** 8,5–12,5 saat (yaklaşık 38 dosya;
  motorun dört yanıtı, geç açılan iş, takılı istek ve yarıda kalma testleri).

### DL-5 — Onay sayfası ve kararın işletilmesi

- **Ön koşul:** DL-4; Ö-4a, Ö-4b (işlem anahtarı kuralıyla), Ö-10; Ö-5 DL-3 ile gelmiştir.
- **Yeni:** `Approval.cshtml`, `approval.js`, dil dosyaları; `DecideEmployeeDraftCommand`, `BeginEmployeeDraftDecisionCommand`,
  `ApplyEmployeeDraftDecisionCommand`, `GetEmployeeDraftApprovalQuery`; kararı okuyan arka plan işi; kişi açma istemcisi; dizin ve şirket istemcilerinin servis kimliği yolu; kiracı kilidi.
- **Kapsam dışı:** motorun kendi ekranları, "bilgi iste", devir düğmesi.
- **Ajan:** `backend-architect`, `frontend-ui-ux`, `l10n-agent`; inceleme `security-agent`. **Tahmin:** 10–16 saat (yaklaşık 42 dosya;
  üç servisle telafi, dört yarış ve beş yarıda kalma senaryosu).

### DL-6 — Aktifleşme ve başlamadan iptal

- **Ön koşul:** DL-5; Ö-4b, Ö-5; A-3. Kullanılan ortamda arka plan işi açık olmalıdır. Ö-3'ün Platform → HCM çifti. Ö-4c bu dilimden **sonra** yazılır.
- **Değişecek:** onayın işletilmesi, kişinin süren dış işini önce bitirir (`BeginEmployeeDraftDecisionCommand`).
- **Yeni:** `ActivateEmploymentCommand` ve gün başı işi (şirket şirket ilerler; saati okunamayan şirket ötekileri durdurmaz, AC-41); `CancelPendingEmploymentCommand`, `FinalizeEmploymentCancellationCommand`, `EmployeeExternalOperation` ve profildeki düğme; `GetDirectoryUsageQuery` ve iç uç; HCM'in servis
  belirteci kabulü (ayrı şema, yalnız iç uçlarda).
- **Kapsam dışı:** ayrılış, "işe başlamadı", aktif kaydın düzeltilmesi (A-3), dizin korumasının kendisi (Ö-4c).
- **Ajan:** `backend-architect`, `frontend-ui-ux`, `testing-agent`. **Tahmin:** 4,5–7 saat (yaklaşık 26 dosya).

### DL-7 — Görev Merkezi satırı

- **Ön koşul:** DL-5; Ö-8 izni.
- **Değişecek / yeni (Ö-8 kapsamında, Platform):** çözücü (başlık, gönderim tarihi, "Aç ve incele" bağlantısı), kısıtlı türde eylem listesi,
  7 dilde başlık. Satırda "Onayla" ve "Aç ve incele" kalır (A-16).
- **Bu pakette yeni:** yalnız onay sayfasının doğrudan bağlantıyla açılması ve uçtan uca test.
- **Kapsam dışı:** Görev Merkezi'nde gerekçe kutusu; aday adı.
- **Ajan:** MOD-0024'ün yazarı ya da izinle `backend-architect`. **Tahmin:** HCM tarafı 0,5–1 saat; Platform tarafı Ö-8'dedir.

### DL-8 — Kullanıcı hesabı bağı

- **Ön koşul:** DL-6 (`EmployeeExternalOperation`, dizini ve "tek iş" kuralı orada gelir; DL-5 onunla birlikte); Ö-6, Ö-7; A-1. Süreç belgesinde sürüm 2'dedir; sahip isteğiyle ilk sürüme alındı.
- **Değişecek:** adım 1 (alan), onay özeti, karar işletme (bağ), liste ("Hesap" sütunu), profil, konu kişi denetimi (üç koşul,
  Validation Rules).
- **Yeni:** `LinkEmployeeAccountCommand`, `FinalizeEmployeeAccountLinkCommand`, `SearchLinkableAccountsQuery` ve iki ucu (arama sayfaları DL-2'nin kesme işareti kuralına uyar, AC-51), bağ istemcisi.
- **Kapsam dışı:** hesap açma ve kapatma, rol verme, bağı profilden kaldırma, dizindeki elle pozisyon atamasını değiştirme.
- **Ajan:** `backend-architect`, `frontend-ui-ux`; inceleme `security-agent`. **Tahmin:** 4–6 saat (yaklaşık 24 dosya).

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
| DecideEmployeeDraftCommand | hcm.employee-draft.decision-requested | EmployeeDraftSession | b | Karar kodu | — |
| BeginEmployeeDraftDecisionCommand | hcm.employee-draft.decision-apply-started | EmployeeDraftSession | b | İşletme adımı, onay işi kimliği | — |
| ApplyEmployeeDraftDecisionCommand | hcm.employee-draft.decision-applied | EmployeeDraftSession | b | Sonuç kodu (işletildi, döndü, telafiyle döndü, kararsız kapandı), onay işi kimliği, hesap bağlandı mı | — |
| ActivateEmploymentCommand | hcm.employment.activated | EmploymentRecord | b | Durum | — |
| CancelPendingEmploymentCommand | hcm.employment.cancelled | EmploymentRecord | b | Durum | — |
| FinalizeEmploymentCancellationCommand | hcm.employment.cancellation-finalized | EmploymentRecord | b | Dizin sonucu kodu (pasifleşti, gerekmedi, reddedildi) | — |
| LinkEmployeeAccountCommand | hcm.employee.account-link-requested | Employee | b | Bağ istendi; kullanıcı kimliği yazılmaz | — |
| FinalizeEmployeeAccountLinkCommand | hcm.employee.account-link-finalized | Employee | b | Sonuç kodu; kullanıcı kimliği yazılmaz | — |
| RenewEmployeeFieldProtectionCommand | hcm.employee.protection-renewed | EmployeeProtectionKeyCheck | b | Parti başına (tek kiracı, en çok 100 kayıt) bir satır; yalnız ortak kaydın bugünkü alanları (olay adı, nesne türü, nesne kimliği, işlem, sonuç, kiracı, sistem aktörü, zaman, partiye özgü `CorrelationId`). Nesne kimliği (`EntityId`) yeni anahtar sürümünün denetim kaydıdır. Koleksiyon, kayıt sayısı, eski ve yeni anahtar sürümü **yapısal günlüktedir** | AUD-001 §3 satır 10'dan gerekçeli sapma, aşağıda; canlı kuralı kalkana kadar canlıda çalıştırılmaz (A-19) |

- **Yazılmayacaklar:** ad, doğum tarihi, iş ve kişisel e-posta, telefon, uyruk, kimlik no, adres, ücret ve banka, belirteç, ham yineleme
  anahtarı, istek gövdesi, gerekçe metni, liste satırları.
- **Kapalı-başarısız:** bütün komutlar giden kutuya kendi işlemlerinde yazar; `RequireEnlistment = true`, `ICentralAuditOutsideTransaction` kullanılmaz (düzenlenmiş komutta ortak iletici reddeder).
- **Her komut iki arayüzü taşır:** `ICentralAuditRegulated` (ret kaydı, Control Tower kararı, 2026-12-24; istisnasız tablodaki 17 komut) ve `ICentralAuditEventName` (tablodaki olay adı). İkisi de
  `ICentralAuditDeclaration`'dan türer, mimari test işareti bu yoldan tanır. Ortak ileticide (`CentralAuditCommandRunner`) bunun üç sonucu vardır: başarı ancak olay işleme yazıldıysa döner; yazma yapmayan
  başarı (yineleme, kesinleşmiş durum) **açık bir işlem içinde** `DeclareNoChange` çağırır, yoksa başarı reddedilir; bilinmeyen kategori, işlem ya da olay adı komutu baştan durdurur.
- **İşlem adları** (Platform'un kapalı listesinden): `Create` taslak açma; `Update` düzenleme, benzer kişi kararı ve anahtar yenileme; `Execute` karar isteği, işletmenin başlaması, iptalin dizin sonucu;
  `Activate` aktifleşme; `Assign` iki bağ komutu; ötekiler `LifecycleTransition`.
- **Hesap bağı** (`LinkEmployeeAccountCommand`, `FinalizeEmployeeAccountLinkCommand`) ayrıca K2 sınıfındadır (kimlik); testi AC-2'nin bağ için tekrarıdır. Bağı yazan servis kendi kaydını ayrıca tutar.
- **AUD-001 §3'ten gerekçeli sapma (`PatchEmployeeDraftCommand`):** §3 satır 10 değişiklikte önce/sonra ya da değişen alan adlarını ister; bu satır alan
  adı yazmaz. *Gerekçe:* süreç K10 merkezi ize alan adı yazılmasını istemez; hangi alanın eski ve yeni değeri aynı işlemde yazılan
  `EmployeeChangeHistory`'dedir (AC-8). Komut yine denetlenir; bu bir `İ` istisnası değildir. *Kabul edilmezse:* yalnız alan adları eklenir.
- **Yenileme komutunun denetim satırı (`RenewEmployeeFieldProtectionCommand`).** Ortak kayıtta (`CentralAuditOutboxRecord`) koleksiyon, sayı ve anahtar sürümü için alan yoktur; güvenle kullanılabilecek serbest metin ya da özet alanı da **yoktur**:
  `ChangedFields` yalnız kataloglu alan **adı** alır, değer almaz; `FailureReason` yalnız ret satırındadır; `LastError` teslim hatasıdır; Platform'a giden ek bilgi (`Metadata`) kapalı listedir (`PlatformCentralAuditClient.cs`). Olay adına ya da alan adına değer gömülmez.
  *Sapma:* AUD-001 §3 satır 10 (değişiklikte ne değişti). Satır 5 (hangi nesne) karşılanır: `EntityId`, yeni sürümün `EmployeeProtectionKeyCheck` kaydının kimliğidir; parti şifrelemeyi yenilediyse şifreleme, yalnız özeti yenilediyse özet anahtarının kaydı. Böylece yeni anahtar sürümü merkezi izden bulunur.
  *Bu sürümde:* dört değer (koleksiyon, kayıt sayısı, eski ve yeni anahtar sürümü) parti başına tek yapısal günlük satırına, denetim satırıyla aynı `CorrelationId` ile yazılır; her partinin kendi `CorrelationId`'si vardır; kişi verisi, kayıt kimliği ve anahtar yazılmaz.
  *Kalan açık:* günlük merkezi iz değildir; saklama süresi ve değişmezliği bu pakette güvence altında değildir. Ortak kayda alan eklemek MOD-0021'in **ayrı işidir** (iş kimliği TBD, sahibi TBD; canlıdan önce belirlenir, A-19).
  *Canlı kuralı:* o iş bitene ya da iki onaylayan bu hâli **ayrı ayrı ve yazılı** kabul edene kadar komut canlıda çalıştırılmaz, `RenewalEnabled` kapalı kalır. O süre içinde yeni anahtar eklenip güncel yapılabilir, ama eski kayıtlar yenilenmez ve eski anahtar ayardan çıkarılamaz.
  *Yasak nasıl kalkar:* **bu paketin onayı bu kabul değildir.** İki onaylayanın her biri bu konuda ayrı söz verir; söz `execution/approvals/approvals.tsv` notunda ya da iş defterinde tarihiyle durur.
  *Anahtar sızarsa:* komut acil durumda da ancak iki onaylayanın o olay için yazılı sözüyle çalıştırılır; genel kabulün daha önce verilmiş olması beklenmez. Koşunun günlük satırları (parti satırları ve bitiş sayımı) kanıt olarak saklanır, saklandığı yer sözün yanına yazılır.
- **Okuma izi:** bu sürümde okuma satırı yoktur (A-13).
- **Reddedilenler:** işleyicinin reddini `ClassifyFailure` sınıflar; ortak tek işlev; durum koduna, özel duruma ve komutun sistem komutu olup olmadığına bakar. Nedenler kataloğa yazılır:
  - `Denied`: 403 ve 404 (`HCM_ACCESS_REFUSED`; sahip olmayan ile bulunmayan aynı yanıtı aldığı için ayrılmaz).
  - `Failed`: 409 (`HCM_CONFLICT`), 503 (`HCM_DEPENDENCY_UNAVAILABLE`), beklenmeyen hata (`HCM_UNEXPECTED`), çözülemeyen şifreli alan (`HCM_PROTECTED_FIELD_UNREADABLE`), DL-1…DL-3'te gönderme (`HCM_SUBMIT_NOT_ENABLED`).
  - Yazılmaz: 400 biçim hatası (doğrulama davranışı ileticiden önce koşar) ve arka plan işinin yeniden deneyeceği geçici hata ile bekleme; yoksa her deneme satır üretirdi.
  - *Sınırlar:* ret satırı işlemin **dışında** yazılır, yazılamazsa yanıt değişmez, günlüğe düşer; nesne kimliği taşımaz. `[HasPermission]` ve uç hattındaki kiracı geneli reddi komuta ulaşmaz,
    denetime düşmez.
- **Niyet ve kesinleşme ayrı satırdır.** Kesinleştirme komutunu düğmenin çağrısı da arka plan işi de aynı yoldan çalıştırır; aktör ilkinde kullanıcı,
  ikincisinde sistemdir. Durum zaten kesinleşmişse komut yazmaz, `DeclareNoChange` ile döner ve satır bırakmaz. Ortak iletici bir komut çalıştırmasında tek olay yazar (`CentralAuditCommandRunner`); bu yüzden niyet
  komutu yalnız niyeti yazıp biter, dış çağrıyı ve kesinleştirme komutunu ortak uygulama servisi sürer. Aradaki ilerleme işaretleri (`AppliedPersonId` gibi) ayrı satır bırakmaz.
- **Sistem adımları:** kapsam işlenen kayıttan (kiracı) ve sabit sistem aktöründen gelir; kapsam çözülemezse ortak iletici komutu **kayıtsız** çalıştırırdı, bu yüzden iş komutu hiç başlatmaz; dayandığı onay işi kimliği yazılır.
- **Defter:** `tests/architecture/audit-ledger/Diten.HcmService.md` içindeki sekiz borç komutundan beşi (doğrulama, inceleme, karar alma,
  iki deneme verisi) silinerek, üçü (Create, Patch, Submit) yola bağlanarak kapanır (Submit için ayrıca uç komutu göndermeye başlar). `## İzler`'deki aday satır (`hcm-taslak-denetimi`) dayandığı servisle birlikte kalkar, yerine
  `hcm-merkezi-iletim` (b, işaret, `ICentralAuditDeclaration`) gelir; aynı satır testteki `AcceptedTrails`'e de girer.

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
| F-3 Taslak içeriği şifresiz ve serbest sözlükte; yanıttaki karartma yalnız üst düzey anahtarlara bakıyor; sahibi kendi girdiği doğum tarihini göremiyor | `EmployeeDraftPayloadGuard.cs`, `EmployeeDraftMapper.cs` | DL-1, AC-4, AC-6, AC-84 |
| F-4 Denetim yalnız günlüğe yazılıyor, aktör boş; merkezi istemciyi kullanan yok | `DraftAuditService.cs` | DL-1, AC-2…AC-4 |
| F-6 Deneme verisi komutu silinmiş kaydı diriltebiliyor; yalnız ortam adıyla korunuyor | `EmployeeSmokeFixtureRepository.cs`, `EmployeeSmokeFixturesController.cs` | DL-1 (kaldırılır), AC-9 |
| F-13 On dört anahtar ekili, çoğunun karşılığı yok; Viewer listeyi ve gerekçeleri açan geçmişi görebiliyor | `DataSeeder.cs:34-57` (AuthService) | Ö-6, AC-11 |
| Gönderme ucu komutu çağırmadan 409 dönüyor; işleyicisi ve doğrulayıcısı hiç çalışmıyor | `EmployeeDraftsController.Submit`, `SubmitEmployeeDraftHandler.cs` | DL-1, AC-77; DL-4 |
| Biçim hatası 400 yerine 500 oluyor | `ValidationBehavior.cs`, `Program.cs` | DL-1, AC-77 |
| F-14 `workflow-decisions` ucunda izin yok (409 döner) | `EmployeeDraftsController.cs` | DL-1 (kaldırılır), AC-9 |
| F-15 Yetkisiz kullanıcıya iskelet çiziliyor | `Views/HCM/Employees/{Create,Index}.cshtml`, web denetleyicisi | DL-1 (eski form kalkar), DL-2, AC-13 |
| F-16 "Bul, yoksa ekle" yarışı; hiç dizin kurulmuyor | `CreateEmployeeDraftHandler.cs`, `Persistence/**` | DL-1, AC-5 |
| BL-324 Kiracıyı başlık belirliyor, JWT yalnız çelişkiyi yakalıyor | `TenantResolutionMiddleware.cs` | DL-1, AC-1 |
| Taslağa 30 günlük bitiş tarihi yazılıyor (hiçbir kod uygulamıyor); taslağın sahibi yok | `EmployeeDraftSession.cs` | DL-1, AC-6, AC-7 |

F-5 (onaysız yazılmış liste ve profil kodu): kod DL-2 kapsamına alınır ve orada kabul edilir.

## Open Decisions (Owner)

| No | Ne zaman gerekir | Karar | Öneri |
|---|---|---|---|
| A-13 | DL-1 öncesi | Doğum tarihi, kişisel e-posta ve telefon nasıl korunur (ayrıntı aşağıda) | **KARAR (sahip, 2026-12-25):** «önerin ok» (soru: "Üç bilgi şifreli saklansın mı?"). Üç alan veritabanında şifreli saklanır; doğum tarihi ve kişisel e-posta için anahtarlı arama özeti vardır ("Şifreli alanlar"). Sahibin 2026-12-24 kararının («ayrı izin yeterli») **yerine geçer**; isteyen ikinci onaylayandır. Kalanı değişmez: ayrı izin (`view_sensitive`) sürer, okuma reddi ve okuma izi bu sürümde yok, BL-673 verileri gelmeden ikisi de zorunlu olur, gerçek veriden önce disk şifrelemesi yine doğrulanır |
| A-18 | **DL-1 canlıya çıkmadan**; kodu ve yerel kabulü bekletmez | Canlı anahtarı kim üretir, ikinci kopyayı kim saklar, ne sıklıkta değişir | **SAHİP KARARI BEKLİYOR.** Öneri: yayın sorumlusu üretir; ikinci kopya şirketin parola kasasında, veritabanı yedeğinden ayrı, iki kişinin erişimiyle durur; yılda bir ve sızıntı şüphesinde hemen değişir |
| A-19 | **Canlıdan önce**; DL-1'in kodunu ve yerel kabulünü bekletmez | Ortak denetim kaydına koleksiyon, sayı ve anahtar sürümü alanı ekleyen MOD-0021 işinin sahibi kim; iş bitene kadar yenileme yapısal günlükle canlıda çalışsın mı | **AÇIK.** İşin sahibi ve kimliği TBD. Yasak iki onaylayanın ayrı yazılı sözüyle kalkar; paket onayı bu söz değildir ("Audited Events", canlı kuralı) |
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
| Taslak içeriği şifreli ya da karartılmış saklanır | **Karar (sahip, 2026-12-25).** Üç hassas alan taslakta, çalışanda ve geçmişte şifreli saklanır; arama anahtarlı özetle yapılır. Taslağın kalanı (ad, iş e-postası, iş bilgisi) açık kalır | Kabul edildi |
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
- [x] A-13 kararlı: üç alan şifreli saklanır (sahip, 2026-12-25); 2026-12-24 kararının yerine geçer
- [ ] A-18 kararlı; canlının iki anahtarı kondu, ikinci kopyaları kasada; DL-1 canlıya çıkmadan önce (kod yazımını bekletmez)
- [ ] Canlının ortam adı `Production`'dır; ölçüldü, DL-1 canlıya çıkmadan önce (bugün ölçülmedi)
- [x] A-8, A-4, A-6, A-10, A-1, A-2, A-5, A-12, A-14, A-15 kararlı (sahip, 2026-12-24)
- [x] A-17 kararlı (sahip, 2026-12-24)
- [ ] MOD-0023-FU06'nın yeni sürümü (A-17) incelendi ve onaylandı; Ö-1'in FU06 DL-4'ünden önce
- [ ] A-3 kararı DL-6'dan, A-16 kararı DL-7'den önce
- [x] `hcm-merkezi-iletim` izinin `AcceptedTrails`'e eklenmesi Control Tower'ca kabul edildi (2026-12-24)
- [x] Ret denetimi: bütün yazma komutları `ICentralAuditRegulated` taşır (Control Tower, 2026-12-24)
- [ ] Yerel ve canlı Mongo'nun çoğaltma kümesi (replica set) olduğu ölçüldü; canlı ölçüm iki onaylayanla birlikte, DL-1 canlıya çıkmadan önce (bugün ölçülmedi)
- [ ] Canlıda açık hassas değer taşıyan eski kayıt sayısı `count-legacy.json` ile, sahibin ayrı izniyle ölçüldü ve sıfır; DL-1 canlıya çıkmadan önce (bugün ölçülmedi)
- [ ] Yenileme komutunun denetim satırı: ortak kayda alan ekleyen iş bitti ya da iki onaylayan yapısal günlükle yetinmeyi ayrı ayrı, yazılı ve tarihli kabul etti (`approvals.tsv` notu ya da iş defteri; paket onayı yerine geçmez); ondan önce canlıda `RenewalEnabled` açılmaz, sızıntıdaki acil yol dışında
- [ ] A-19: MOD-0021 işinin sahibi ve kimliği belirlendi; canlıdan önce (bugün TBD)
- [ ] **Canlı koşulu:** canlıdaki her şirketin saat dilimi dolu (Zaman Kaydı Ayarları, MOD-0280-FU01 DL-11); ilk gerçek çalışan girilmeden önce tek tek bakılır, yeni şirkette yinelenir. Boş şirkette kod kiracının saatiyle sürer, ama CRM "bugün"ü şirketin ülkesinden bulacağı için (MOD-0155-FU11) iki ekran farklı gün gösterebilir (bugün ölçülmedi)
- [ ] DL-1, DL-2 ve DL-3 aynı yayına bağlandı (menü bağlantısı)
- [ ] `tests/ui-compliance-baseline.tsv`'ye iki yeni satır için sahibin ayrı izni: ilki DL-2, ikincisi DL-3 birleştirme isteğinden önce
- [ ] Gerçek çalışan verisinden önce canlı veritabanı ve yedek diskinin şifreli olduğu doğrulandı; alan şifrelemesi bunun yerine geçmez, ad, soyad ve iş e-postası açık kalır (bugün ölçülmedi)
- [x] Patch denetim satırındaki AUD-001 §3 sapması paket sahibince kabul edildi (2026-12-24, A-8 ile)
- [ ] Ö-1…Ö-10 için XMC-001 izinleri kayıtlı; Ö-1 taşıma yolu belli
- [ ] `EMP` satırı kayıt kodu kuralına sahip onayıyla girdi
- [ ] Süreç belgesindeki farklar süreç sahibine iletildi
- [ ] `execution/domains/human-capital-management/domain-config.md` ("yalnız P2 dilimi onaylı" cümlesi) bu pakete göre güncellendi
- [ ] `module-id-registry.md` ve `module-implementation-status.md` satırları Control Tower'ca denetlendi (MOD-0251'in kendi satırı aramada çıkmadı)
- [ ] Ara inceleme 01 bulguları kapandı (`docs/records/audits/2026-12/mod-0251-rev6-prereview-01/`); resmî bağımsız inceleme (`docs/records/reviews/MOD-0251/2026-12-24-dd8bca8e.md`, UYGUN DEĞİL) F-28…F-36 düzeltmeleriyle yinelendi; F-38…F-46 son incelemede kapandı (`2026-12-24-568b0947.md`, UYGUN); onun F-47 ve F-48'i ile dağıtım öncesi düzeltmeler sürüm 6'nın son kaydında kapandı (`2026-12-24-c6cfa1f8.md`, UYGUN); o kaydın F-49'u DL-1 birleştirme isteğinden önce kapanır; status `approved` ya da `ready-for-dev`
- [x] Sürüm 7 metninin bağımsız incelemesi UYGUN (`2026-12-25-MOD-0251-REV7-FULL-DRAFT-v2.md`, taslak incelemesi); içeriği sürüm 8'e alındı
- [x] Sürüm 8: taslak incelemesi KOŞULLU (`2026-12-25-rev8-draft-33036bf6.md`), F-50…F-59 işlendi; son kaydı UYGUN (`2026-12-25-200ee8f0.md`)
- [x] Sürüm 9'un ilk bağımsız incelemesi KOŞULLU (`2026-12-25-91dda181.md`); F-60…F-71 bu metne işlendi
- [x] Sürüm 9'un ikinci incelemesi KOŞULLU (`2026-12-25-84faca06.md`): F-60…F-71 kapandı; F-72…F-74 bu metne işlendi
- [ ] Sürüm 9'un bu metni yeniden incelendi ve F-72…F-74'ün kapandığı doğrulandı
- [ ] Son inceleme satırı `reviews.tsv`'ye onay satırıyla birlikte ya da ondan önce girdi; iki onaylayanın «onayla» sözü bu metnin özetiyle alındı

## Implementation Notes

- **Numara neden gönderimde ayrılır:** kayıt kodu servisi kullanıcının JWT'sini ister; Görev Merkezi'nden ya da arka plandan gelen kararda
  kullanıcı yoktur. Yineleme anahtarı istek kimliğidir; kişinin var olan numarası varsa yeni numara alınmaz.
- **Karar nasıl gelir:** HCM kararı çeker, motor itmez. Onay sayfası karardan hemen sonra, arka plan işi düzenli aralıkla
  `terminal-decision-evidence` ucunu okur (MDM emsali). Olay tüketicisi bu sürümde gerekmez.
- **Dış çağrı yapan komutlar.** Tablodaki yazma çağrıları dışında HCM dışarıyı yalnız okur; `ActivateEmploymentCommand` da yalnız saat dilimini okur.

| Komut | Çağrıdan önce kayıtlı niyet | Dış yazma | Kesinleştirme | Çökme ve yineleme | Denetim satırları | Madde |
|---|---|---|---|---|---|---|
| Submit | `Submitting`, `SubmissionNo`, adaylar, `SubmissionAttemptedAtUtc` | Numara (yanıtı motordan önce isteğe yazılır); motor başlatma | `FinalizeEmployeeDraftSubmissionCommand` | `start-result`; numara anahtarı istek kimliği olduğu için sonraki gönderim aynı numarayı alır | `submission-requested`, `-finalized` | AC-31, AC-65, AC-71 |
| Withdraw | `Withdrawing`, neden | Motor iptali | `FinalizeEmployeeDraftWithdrawalCommand` | Karar kanıtı belirler | `withdrawal-requested`, `-finalized` | AC-53 |
| CancelEmployeeDraft, geç iş varken | `UnconfirmedSubmissionNo` (önceden yazılı); taslak `Draft` kalır | Motor iptali | Aynı komutun tek işlemi: `Cancelled` | Yineleme işi kapanmış bulur ve sürer | Yalnız `cancelled`: öncesinde HCM durumu değişmez | AC-31, AC-71 |
| CancelEmployeeDraft, süreç sahibi | Gerekmez | Yok, motoru yalnız okur | Aynı komutun tek işlemi | Yineleme aynı sonucu bulur | `cancelled` | AC-24, AC-70 |
| Decide | `DecisionIntents` satırı | Motorda onay ya da ret, onaylayanın JWT'siyle | Begin ve Apply | Karar motordan okunur; niyet yalnız gerekçeyi taşır, aktör ve karar aynıysa kullanılır | `decision-requested` | AC-72 |
| Apply (onay) | `ApplyStage` = `Checking` (ilerleme işareti, ortak uygulama servisi yazar); sonra `BeginEmployeeDraftDecisionCommand`: `ApplyStage`, `AppliedPersonPriorState` | Kişi aç ya da etkinleştir; (DL-8) bağla; telafide çöz ve pasifleştir | `ApplyEmployeeDraftDecisionCommand` | "Onayın işletilme sırası", aşağıda | `decision-apply-started`, `decision-applied` | AC-40, AC-55, AC-73, AC-75, AC-82 |
| CancelPendingEmployment | İstihdam `Cancelled` ve `EmployeeExternalOperation` (`PersonDeactivate`), aynı işlemde | Dizinde pasifleştir | `FinalizeEmploymentCancellationCommand` | "Başlamadan iptal ve hesap bağı", aşağıda | `employment.cancelled`, `cancellation-finalized` | AC-43, AC-74 |
| LinkEmployeeAccount | `EmployeeExternalOperation` (`AccountLink`) | Hesap bağını yaz | `FinalizeEmployeeAccountLinkCommand` | Aynı bölüm | `account-link-requested`, `account-link-finalized` | AC-51, AC-75 |

- **Gönderme sırası:** (1) denetimler, sonra tek işlemde `SubmissionNo` + 1, adaylar, `SubmissionAttemptedAtUtc` ve `Submitting`; (2) numara ayırma, kesin retse hemen (3)'e; numara **isteğe yazılır**
  (ilerleme işareti: geçmiş ve denetim satırı bırakmaz), yazılamazsa motor çağrılmaz; sonra motoru türetilmiş GUID ile başlatma; (3) `FinalizeEmployeeDraftSubmissionCommand`: tek işlemde ya iki motor kimliği ve `PendingApproval` (numara doluysa), ya da neden ve `Draft`. Motor kuralla reddederse (409 dışı 4xx) taslağa döner. Yanıt belirsizse arka plan işi
  `start-result` okur:
  - *200, iş var:* kesinleştirir. Numara boşsa kesinleştirmez: `Submitting` kalır, sağlık denetimi uyarır, sahibinin yinelemesi numarayı aynı anahtarla alır.
  - *404, iş yok:* beş dakika boyunca yeniden sorar; hâlâ yoksa `UnconfirmedSubmissionNo` yazıp taslağa döndürür. Motorun yarıda bırakılmış
    sayıp kapattığı başlatma da 404 döner.
  - *409 `WORKFLOW_START_NOT_COMPLETED`:* `Submitting` kalır ve **beklenir**; motor yarım başlatmayı varsayılan 30, en az 15 dakikada kapatır
    (`WorkflowStartRecoveryOptions.cs`) ve yanıt 404'e döner. HCM süresi (öneri 45 dakika, motorun ayarından uzun olmalı) aşılırsa sağlık
    denetimi uyarır; kendiliğinden taslağa dönmez. Sahibi aynı düğmeyle aynı anahtarı yineler: motor ya tamamlar ya kesin ret verir. Motor
    "onaylayacak kimse yok" diye kapattıysa 409 kalıcıdır; çıkış bu yineleme ya da süreç sahibinin iptalidir ("Takılı istek", aşağıda).
  - *409 `WORKFLOW_START_RECOVERY_CONFLICT`:* "tutarsız" sayılır, durum değişmez.
- **Geç açılan iş:** sahibinin sonraki gönderimi **ya da taslağı iptali** önce `UnconfirmedSubmissionNo` için `start-result` sorar; iş varsa güvenilir
  iptalle kapatır, 409 ise bekletir. Motor iptali yalnız başlatanın JWT'siyle kabul eder; taslağı İK süreç sahibi iptal ederse iş motorda kalır,
  sağlık denetimi uyarır, gelen karar K26 ile yok sayılır.
- **Takılı istek (`cancel-any`).** Süreç sahibi, taslak dışındaki isteği yalnız motorda **açık onay görevi olmadığı** servis kimliğiyle okunan yanıtla görülürse iptal eder:
  - *`Submitting`:* bekleme süresi `SubmissionAttemptedAtUtc`'den dolmuş ve `start-result` 404 ya da 409 `WORKFLOW_START_NOT_COMPLETED` veriyor. Motor tamamlanmamış başlatmada karar kabul etmez
    (`WorkflowTaskTransitionSupport`, `StartIsIncomplete`). `UnconfirmedSubmissionNo` yazılı kalır.
  - *`PendingApproval`, `Withdrawing`:* karar kanıtı "kararsız kapandı" diyor. Arka plan işi böyle isteği zaten taslağa döndürür (geri çekmede DL-4'ün kesinleştirmesiyle,
    beklerken DL-5'in `ApplyEmployeeDraftDecisionCommand`'ıyla); süreç sahibi beklemeden iptal edebilir.
  - *Ötekiler reddedilir (409):* açık görev var, karar verilmiş, yanıt tutarsız ya da süre dolmamış. Yanıt yoksa 503.
  - *Yarış:* sahibin süren yinelemesi iptalden sonra iş açarsa kesinleştirme `Cancelled` görür ve işi sahibin elindeki JWT'siyle hemen kapatır; kapatamazsa iş K26'ya kalır.
  - *Kabul edilen sınır:* sahibi ayrılmış ama motorda görevi **açık** istek süreç sahibince kapatılamaz. Motor güvenilir iptali yalnız başlatanın JWT'siyle kabul eder
    (`TrustedWorkflowCancellationCoordinator.CancelAsync`, `WORKFLOW_TRUSTED_CANCEL_REQUESTER_FORBIDDEN`); servis kimliğiyle iptal ne motorda ne FU06 paketinde vardır ve burada istenmez. Çıkış:
    adaylardan biri geri çevirir, istek taslağa döner, süreç sahibi taslağı iptal eder. Hiçbir aday davranmazsa istek açık kalır ve listede görünür.
- **Geri çekme sırası:** (1) neden ve `Withdrawing`; (2) iptal ön denetimi, sonra türetilmiş GUID ve `HIRE_WITHDRAWN` ile iptal; (3) `FinalizeEmployeeDraftWithdrawalCommand`: `Draft`. Yarıda kalırsa
  karar kanıtı belirler: "kararsız kapandı" → taslak; karar verilmiş → istek kilitli bekler, kararı DL-5 işletir; hâlâ açık → sahibi yeniden
  dener (iptal onun JWT'sini ister).
- **Gerekçe:** önce HCM'de, `DecisionIntents` içinde (gönderim no, aktör ve karar ile) saklanır; sonra motora yalnız sabit neden kodu gider. Ortak bir
  ekrandan gerekçesiz geri çevirme gelirse istek yine taslağa döner ve "gerekçe girilmedi" yazılır.
- **Onayın işletilme sırası:**
  1. *Niyet:* motordaki karar onaysa, durum `PendingApproval` ya da `Withdrawing` ise ve `ApplyStage` boşsa `ApplyStage` = `Checking` yazılır; aynı yazmada önceki gönderimden kalan
     `AppliedPersonPriorState`, `PersonChangedByDecision`, `AccountLinkedByDecision` ve `ReturnReasonCode` boşaltılır (`AppliedPersonId` kalır). İlerleme işaretidir: geçmiş ve denetim satırı bırakmaz.
     Ret kararı niyet yazmaz. Dizin ancak **bundan sonra** okunur. Pozisyon ya da birim yanıtında `changeInProgress` doğruysa bu kural reddi değildir: niyet durur, istek bekler, arka plan işi
     yeniden dener. Alan yanıtta **yoksa** yanıt bozuktur, "değişiklik yok" sayılmaz; istek yine bekler ve sağlık denetimi uyarır. **Uzayan bekleme:** karar işletilirken istek hangi nedenle beklerse beklesin nedeni `ApplyWaitReasonCode` alanına yazılır; bekleme 30 dakikayı [öneri] geçince sağlık denetimi istek kimliği ve neden koduyla uyarır, kişi verisi yazmaz. Arama sınırı (`PERSON_SEARCH_LIMIT_EXCEEDED` [öneri]) ve eksik alan süre beklemeden uyarılır; çözülemeyen şifreli alan da (`HCM_PROTECTED_FIELD_UNREADABLE`).
     *Başlangıç* (`BeginEmployeeDraftDecisionCommand`, kiracı kilidi altında): yeniden denetim; kişinin süren dış işi varsa önce o bitirilir, bitirilemiyorsa istek bekler. Kural tutmuyorsa hiçbir
     dış yazma yapılmadan taslağa dönülür, aynı yazmada `ApplyStage` boşaltılır. Tutuyorsa kişinin önceki durumu yazılır ve `ApplyStage` ilk dış işin adımı olur. **Dış iş yoksa** (kişi zaten etkin,
     hesap bağı istenmemiş) `Checking` kalır; başlangıcın yapıldığı `AppliedPersonPriorState` doluluğundan anlaşılır. Yinelemede denetim yinelenir, `DeclareNoChange` ile ikinci denetim satırı yazılmaz.
  2. *Kişi:* türetilmiş anahtarla açılır ya da etkinleştirilir; `AppliedPersonId` ve `PersonChangedByDecision` yanıttan yazılır.
  3. *Hesap* (DL-8): `ApplyStage` `AccountRequested` olur, bağ yazılır; `AccountLinkedByDecision` yanıttan yazılır.
  4. *Kesinleştirme* (`ApplyEmployeeDraftDecisionCommand`): dizin **yeniden okunur** (eski yanıt kullanılmaz; `changeInProgress` doğruysa beklenir), kural denetimi yinelenir, sonra `ApplyStage`'i de boşaltan tek Mongo işleminde çalışan, istihdam, istek durumu, geçmiş ve giden kutu.
- **Çökmeden sonra:** `ApplyStage` doluysa önce o adımın çağrısı **aynı anahtarla** yinelenir ve sonucu yazılır, denetim ondan sonra koşar (`Checking`'de çağrı yoktur, doğrudan denetim koşar); böylece istek kendi açtığı kişiyi tanır ve aday saymaz.
  `Compensating` tek yönlüdür: telafi tamamlanır, onaya geri dönülmez.
- **Kalıcı ret ve telafi.** Yazma çakışması ve geçici hata kalıcı ret değildir: işlem baştan denetimle yinelenir, telafi çalışmaz. Kalıcı ret yalnız kural sonucudur: önce `Compensating` ve
  `ReturnReasonCode` yazılır; bağ yalnız `AccountLinkedByDecision` ise çözülür; kişi yalnız `PersonChangedByDecision` ise **ve** kiracı kilidi altında açık istihdamı olmadığı görülürse
  pasifleştirilir. Telafi bitmeden istek taslağa dönmez; dönen yazma `ApplyStage`'i de boşaltır. Böylece aynı kişiye ikinci istek araya giremez. Dönüşte `AppliedPersonId` kalır: sonraki onay aynı kişiyi etkinleştirir. Ad değişmişse
  ya da "Aynı kişi" ile başkası seçilmişse eski kişi pasif kalır, alan yeni kişiyle değişir.
- **Başlamadan iptal ve hesap bağı:** niyet `EmployeeExternalOperation`'dadır; düğme çağrıyı hemen yapar, yarıda kalanı arka plan işi aynı anahtarla sürdürür.
  - *Tek iş:* kişinin bekleyen işi varken yeni işe alım onayı, iptal ya da bağ önce onu kesin yanıtla bitirir. Kişi kapatılmadan hemen önce, kiracı kilidi altında, açık istihdamı ya da süren onayı
    olmadığı yeniden görülür; varsa ve hiç çağrı gönderilmemişse iş `Skipped` olur, gönderilmişse iş bekler ve sağlık denetimi uyarır (tek iş kuralı tutarken bu durum oluşmaz).
  - *Geç ulaşan istek* aynı anahtarı taşır ve hiçbir şeyi değiştirmez (Ö-4b, Ö-7). Yeniden işe alınmış kişi bu yüzden kapanmaz; bu güvence Ö-4b'nin kabul maddesidir, o olmadan DL-6 kabul edilmez.
  - *Kesin ret:* iptalde istihdam iptal kalır, iş `Rejected` olur ve sağlık denetimi uyarır; bağda (hesap başkasına bağlanmış) iş `Rejected` olur, geçmişe satır yazılmaz, kullanıcı nedeni görür.
- **Bilinen sınırlar:** dizindeki elle pozisyon ataması bu kayıttan türetilmez, ikisi ayrışabilir (BL-071); şirket sonradan kapatılırsa çalışan
  kaydı değişmez; DL-8'e dek konu kişi denetimi e-posta eşleşmesine dayanır; motor "onaylandı" gösterirken kayıt "işletilmedi" olabilir,
  neden geçmiştedir.

## Taşınmayanlar ve nedeni

Metinleri `a1a6526d4` sürümündedir.

| Eski içerik | Neden taşınmadı |
|---|---|
| K-2 olay adları; dışa olaylar | İlk sürümde tüketici yok |
| K-3 kendi özetini okuma, K-4 zamanlanmış eşitleme kimliği | DL-9'da yanıtlandı (A-12): oturum sahibi kuralı; servis belirteci |
| MOD-0314 gelene dek hassas okumanın reddi; hassas okumanın denetlenmesi | A-13 sahip kararıyla bu sürümde alınmadı (2026-12-24). Şifreli saklama sürüm 8'de geri geldi (A-13, 2026-12-25) |
| K-5 `seniorityDate`, `ftePercent`; K-6 çalışma yeri | İlki "ilk işe giriş tarihi" oldu; ötekiler kapsamda yok (BL-674) |
| K-8 onay zinciri kaynağı | Bu modül için süreç K9 ve K13 yanıtladı (istihdam kaydı); izin onayının kaynağı İzin paketinin işidir |
| K-9 gün sınırı | Süreç K16 "kiracı saat dilimi" demişti; sahip 2026-12-25'te şirketin saat dilimini istedi (girilmemişse kiracınınki) |
| F-12 `HumanCapitalService` `EmployeeProfileProjection` sınırı | Bu sürüm o servise dokunmaz; MOD-0298 paketinde karar ister |
| AE-1, AE-2, AE-3, AE-5 (iletici kilidi, ret kaydı, alan adları, numara) | İletici geldi, DL-1 bağlar ve reddi yazar; alan adı (K10) ve numara merkezi ize yazılmaz |
| OWN (İK'da modül dağılımı); HRF `origin/hr-future` kimlik çakışması | Karar verildi (`hcm-ct-ownership-01.md`); o dal alınırken ele alınır |
| MOD-0299 uzlaşması, servis yerleşimi ve port gerekçesi, P0–P4 bölümleri, kanıt ve kapanış kayıtları | Tarihçe; servis ve port kuruldu |
| Veri kalitesi kuyruğu, evrak bağı, dışa aktarma, genel durum değiştirme, işten çıkış, kimlik no belirteci | Kapsam dışı; izin anahtarları durur, uç açılmaz |
| Çalışan bağı sözleşmesi v0.3 (`docs/analysis/contracts/drafts/hcm-core-employee-link-v0.3-proposal.md`) | Eskidi; bağ ilkesi (`bag-kisi`) taşındı, okuma uçları ve farkları DL-9'da |

## Follow-up Items

- **Kapanış temizliği:** modül bitince `docs/roadmap/plans/employee-prototype-v7/` ve yerel deneme verisi kaldırılır.
- BL-670…BL-677, BL-441 ve BL-452 (Ownership and Boundaries); BL-677 gelene dek A-3.
- **Backlog önerisi (BL kimliği TBD), web günlüğünde kalan sızıntı:** 19 başka web denetleyicisi hata satırına `{TargetUrl}` ve özel durumu yazar (ör. `Platform/PersonReferencesController.cs`, `TimeEntryController.cs`, `ProfileController.cs`). Ortak süzgeç sorguyu keser; özel durum metni ve kodlanmamış kesme işaretinden sonrası kalır.
  Bu dosyalara ve ortak süzgece bu pakette dokunulmaz; XMC-001 izni istenmedi. Satırların gerçekte kişi verisi taşıyıp taşımadığı ölçülmedi.
- BL-071: dizindeki pozisyon atamasının istihdam kaydından türetilmesi.
- Yöneticinin ekibini görmesi, birime göre daraltılmış İK görünümü, hatırlatma ve bekleyen işler sayfası.
- Adım başına rozet (AC-26) bırakılırsa BL-676 ile birlikte.
