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
owner: human-capital-management / control-tower
branch: feature/hr/platform-backbone-hr-source-readiness-new
started: 2026-06-17
target: 2027-01-10
form_field_count: 18
---

# MOD-0251 - Core HR / Employee Master

> **Revision 11 (2026-12-29).** Bu metnin onayı yalnız `execution/approvals/approvals.tsv` satırıyla geçerlidir; satır bu dosyanın özetini taşır. Önceki sürümlerin onayı bu metne geçmez. Sürüm 6–10 ana dala girmedi, içerikleri buradadır; ana daldaki önceki metin sürüm 5'tir (sha256 `619ec85b…`).
> Sürüm 9'a göre yenilikler:
> (1) arama özeti duran, şifreli metni silinmiş alan boş gösterilmez, yenileme de kaydı atlar (AC-95; ilk gerçek veriden ve yenileme komutunun herhangi bir gerçek veride koşmasından önce kapanır);
> (2) e-postası okunamayan onaylayıcı adayı listeden çıkar (AC-96); (3) çalışan başına tek açık istek dizini (AC-97); (4) eksik izinde ekran "Görme yetkiniz yok" yazar, izin adı ve kodu göstermez (AC-98; AC-57 de buna göre değişti);
> (5) beş arama dizini (AC-99); (6) eski menü bağı kalkar, menü `read-tenant-wide` iznine bakar (AC-100); (7) dört kural sapması gerekçesiyle yazıldı: arama sınırı, güncelleme yanıtının gövdesi, sözleşme dosyaları, özel depolar;
> (8) konuşulan bütün alanların yeri formda ve profilde deneme ortamında kapalı durur, canlıda gizlidir; form yedi adımdır (ilk yayında canlıda dört), adım rozeti zorunludur (AC-26, AC-102, AC-103; ayrı dilim DL-10).
> Sahip 2026-12-29'da altı karar verdi: hesap aramasında e-posta görünür; davetli hesap seçilebilir; iptal edilen işe girişin ayrıntısı yalnız Çalışan Geçmişi'ndedir; formdaki şirket aramasını yalnız çalışan ekleme yetkisi olan kullanır; 5.000 çalışanlı liste en çok 2 saniyede açılır; kayıtlı doğum tarihi okunamazsa hata verilir ve taslağın tamamı düzenlemeye kapanır, yalnız iptal edilebilir.
> Aynı gün iki karar daha verdi: "İş e-postası yok" seçeneği gönderme açılmadan önce gelir (DL-12); işten ayrılış (BL-671) onay kısmı bittikten hemen sonra yapılır. İkisi de 10 Ocak kapsamında değildir.
> Aynı gün dokuz öneriyi daha kabul etti ("Hepsini kabul ediyorum"): AC-104, AC-106, AC-108, AC-109, AC-111, AC-114, AC-116, AC-117 ve yerleri. Taslak silmeyi 2026-12-28'de kabul etmişti (A-21, AC-104).
> Yetkiyi, kişisel veriyi ya da silmeyi değiştiren kararlar "Yetki ve kişisel veri değişiklikleri" listesindedir. İki onaylayan onları bu metnin tek onayında görür; ondan önce hiçbiri kodlanmaz. Hesap aramasında Çince ad sorusu DL-8'e kadar açıktır (A-22).
> (9) Bağımsız çizim denetiminin sonucu (2026-12-29): değer kuralları (AC-106), benzer kişi zaten çalışıyorsa (AC-107), listede şirket (AC-108), kararda bakılan kayıtlar (AC-109), eskimiş onay sayfası (AC-110). Sunucu parçası yeni dilim DL-11'dir.
> Çizime sonradan eklenen 7.1–7.12'yi sahip 2026-12-29'da kabul etti. 7.13'ü ortak ekranlar tasarımına uyması koşuluyla kabul etti; CT · 4Modul uyduğunu bildirdi.
> **10 Ocak hedefi küçük sürümdür (sahip, 2026-12-29):** taslak açma ve kaydetme, liste, benzer kişi, AC-106…AC-108 ve AC-109'un özet bölümü; onaya gönderme kapalıdır. DL-4, DL-5 ve DL-6 sonra gelir. A-3 ve "Gelmedi" gerçek kullanımdan önce karara bağlanır.
> AC-95, AC-99, AC-100 ve AC-104, DL-1…DL-3 PR'ından ayrı teslim edilebilir; kodları bu metin onaylanmadan yazılmaz. AC-95 ve AC-99 ilk gerçek veriden, AC-100 yayından önce biter. AC-97 DL-3 kodundadır.
> Taslak silme (AC-104) küçük sürümde yoktur ve DL-3 kabulünü bekletmez; DL-3'ün ardından ayrı parça olarak yazılır, en geç DL-12'den önce biter. O güne dek taslak yalnız gerekçeyle iptal edilir ve form silmeyi önermez.
>
> Sürüm 5'ten sonra gelen başlıca yenilikler: "bugün" şirketin saat dilimiyle bulunur (Ö-5, AC-41, AC-68, AC-81); çalışan ve geçmiş HTTP koşusu DL-2'dedir (AC-92); `PATCH` ve benzer kişi kararı durum denetimi (AC-94); web vekili günlüğü (AC-93);
> doğum tarihi, kişisel e-posta ve telefon veritabanında şifreli saklanır ("Şifreli alanlar", AC-84…AC-91; A-13, sahip, 2026-12-25); numara, işletme niyeti ve kullanım sorgusu (AC-31, AC-45, AC-82).
> Bütün dilimler bu sürümle yazılır ve kabul edilir. DL-1…DL-6 tahmini sürüm 6'daki 35,5–53,5 saatten 77,25–124,5 saate çıkar (tahmin; 9,5–16 saati DL-10, 6,5–11 saati DL-11, 6,5–11 saati DL-12'dir; sürüm 10'da 49,25–76,5; sürüm 8'de 46,75–72, sürüm 9'da 48,75–75,5 idi, öteki artış DL-1…DL-5'tedir; DL-1 yazımının gerçekleşeni yaklaşık 72 dakika, DL-1 bölümünde). Daha eski metin: git `a1a6526d4`.
> `ready-for-dev` incelemeye hazır demektir; iki onaylayanın bu sürüme «onayla» sözü ve onay satırı olmadan kod yazılmaz. Önceki revizyonlardan taşınmayanlar
> "Taşınmayanlar ve nedeni" tablosundadır.

## Module Summary

İK uzmanı yeni çalışanı adım adım bir formla taslak olarak girer, onaya gönderir; ikinci bir kişi onaylar; kayıt
numarasını alır ve başlangıç gününde kendiliğinden aktif olur. İK, çalışanları listeden bulur ve profilini görür.

- **İlk sürüm** (10 Ocak'ta yalnız küçük sürüm, yukarıda)**:** liste; adım adım yeni çalışan formu; taslak; gönderme, geri çekme, onay, geri çevirme,
  iptal; başlangıç gününde aktifleşme; benzer kişi kararı; profil (Genel, İş ve sözleşme, İletişim, Geçmiş; DL-10'dan sonra Kişisel, İş ve sözleşme, Geçmiş); Görev
  Merkezi'nde onay işi; kullanıcı hesabı bağı.
- **Kaynaklar:** süreç belgesi `process-hire-to-exit.md` sürüm 1 (CK, K ve X numaraları oradan gelir; depo dışındadır,
  gereken kural bu pakette de yazılıdır); ekran çizimi (depo dışındadır, Control Tower'dadır); sahibin 2026-12-24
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
- **Yer ile iş ayrıdır (sahip isteği, 2026-12-27).** Yukarıdaki alanların çalışması kapsam dışıdır; yeri ise formda ve profilde kapalı durur ("Bütün alanların yeri", DL-10).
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

**Yazma komutları:** `CreateEmployeeDraftCommand`, `PatchEmployeeDraftCommand`, `CancelEmployeeDraftCommand`, `DeleteEmployeeDraftCommand`,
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
| `SimilarPersonDecision`, `SeenCandidateKeys` | enum?, liste | `SamePerson` / `DifferentPerson`; DL-11 ile ayrıca `SamePersonAlreadyEmployed` ve `SamePersonOpenRequest` (AC-107); görülen adayların kimlikleri |
| `SimilarPersonCandidateKey` | Guid? | DL-11. Son iki kararda seçilen adayın kimliği; bağ değildir, `LinkedEmployeeId` ve `LinkedPersonId` boş kalır |
| `SeenDirectoryCandidates` | liste | DL-11. Kararda bakılan ve yalnız dizinde bulunan adayın o andaki adı, numarası (varsa) ve durumu; doğum tarihi ve iletişim bilgisi yoktur. **Açık koşul:** saklama süresi gerçek veriden önce belirlenir |
| `EnteredFirstName`, `EnteredMiddleName`, `EnteredLastName` | metin? | DL-11. "Aynı kişi" adı kopyalamadan önce kullanıcının yazdığı ad; "Farklı kişi"ye dönünce geri yazılır ve boşaltılır (AC-111) |
| `EnteredDateOfBirth` | gün? | DL-11. Aynı amaçla önce yazılan doğum tarihi; yalnız `Protected` içinde, **şifreli**; arama özeti yoktur, geri yazılınca boşaltılır. Anahtar yenilemesi onu da kapsar |
| `HasNoWorkEmail` | bool | DL-12, varsayılan yanlış; onayla `Employee`'ye de geçer |
| `DecisionIntents` | liste | Onay sayfasından verilen karar, motora gitmeden önce: gönderim no, aktör, karar, gerekçe, zaman. Tek başına karar sayılmaz |
| `ApplyStage` | enum? | Onayın işletilme adımı: `Checking` (niyet; denetimden önce yazılır), `PersonRequested`, `AccountRequested`, `Compensating`. Yalnız kararı işletilen istekte doludur; işletme nasıl biterse bitsin **aynı yazmada boşaltılır**. Onunla birlikte `ApplyStartedAtUtc` (niyetin anı) ve `ApplyWaitReasonCode` (beklemenin nedeni, yalnız kod) yazılır ve boşalır |
| `AppliedPersonId`, `AppliedPersonPriorState`, `PersonChangedByDecision` | Guid?, enum?, bool? | Bu onayın kullandığı kişi; önceki durumu (`NotInDirectory`, `Inactive`, `Active`); kişiyi bu onayın açıp açmadığı ya da etkinleştirip etkinleştirmediği |
| `AccountLinkedByDecision`, `ReturnReasonCode` | bool?, kod? | Hesap bağını bu onayın kurup kurmadığı (DL-8); telafi başlarken yazılan dönüş nedeni |
| `ReservedEmployeeNumber` | metin? | Gönderimde ayrılır ve **motor çağrılmadan önce** yazılır (yalnız o `SubmissionNo` ve `Submitting` iken); yeni gönderim niyeti boşaltır, aynı anahtar aynı numarayı geri verir; boşken `PendingApproval` yazılmaz; onaya dek kullanıcıya gösterilmez |
| `CreateIdempotencyKeyHash` | metin | Alan ve özet hazır, ham anahtar saklanmaz; çift tıklamayı tek kayda indiren tekil dizini DL-1 kurar |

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
kısmi (`EmployeeId`) ve (`PositionId`), `IsOpen = true` koşuluyla; istekte tekil kısmi (`LinkedPersonId`) ve (`LinkedEmployeeId`; `ux_draft_open_employee`), alan doluyken ve istek açıkken
(`IsOpen`: durum `Approved` ya da `Cancelled` değil ve taslak silinmemiş; silme aynı yazmada `IsOpen=false` yapar); süren dış işte tekil kısmi (`PersonId`), `Status = Pending` koşuluyla; arama için (`EmploymentStatus`, `StartDate`),
(`OrganizationUnitId`), (`RequestStatus`, `OwnerUserId`), (`WorkEmail`), (`Protected.DateOfBirthDigest`), (`Protected.PersonalEmailDigest`); anahtar sürümü için istekte ve çalışanda (`Protected.EncryptionKeyVersion`, `Protected.DigestKeyVersion`),
geçmişte (`EncryptionKeyVersion`). Doğum tarihinin açık dizini **yoktur**;
kararı işletilen istek için kısmi (`PositionId`) ve (`OrganizationUnitId`), `ApplyStage` değeri doluyken (DL-6 kurar).

**Arama dizinleri (AC-99; DL-3 kurar).** Yukarıdaki tekil dizinler yalnız açık kayıtları kapsar; aşağıdaki sorgular kapalı ve eski kayıtları da okur. Hiçbiri tekil ya da koşullu değildir:

| Koleksiyon | Ad | Alan sırası |
|---|---|---|
| `hcm_employment_records` | `ix_employment_employee` | `TenantId`, `EmployeeId`, `IsDeleted` |
| `hcm_employment_records` | `ix_employment_position` | `TenantId`, `PositionId`, `IsDeleted` |
| `hcm_employees` | `ix_employee_person` | `TenantId`, `PersonId`, `IsDeleted` |
| `hcm_employee_draft_sessions` | `ix_draft_linked_employee` | `TenantId`, `LinkedEmployeeId`, `IsDeleted` |
| `hcm_employee_draft_sessions` | `ix_draft_linked_person` | `TenantId`, `LinkedPersonId`, `IsDeleted` |

İstekte iki dizin de gerekir: sorgu iki alanı "ya da" ile arar. Türkçe sıralama için üç dizin daha vardır: `ix_employee_list_tr`, `ix_employment_list_tr`, `ix_draft_list_tr` (`TenantId`, `IsDeleted`; `tr` harmanlaması).

**Eski kayıtlar ve kısmi dizin (karar).** Eski taslakta `OwnerUserId` alanı **yoktur**; yineleme anahtarının özeti vardır ama tekilliği korunmadığı için aynı özet iki kayıtta bulunabilir.
- *Taslağın tekil dizini* (`TenantId`, `OwnerUserId`, `CreateIdempotencyKeyHash`) **kısmidir**: yalnız `OwnerUserId` değeri metin olan kayıtlar (`$type: "string"`). Alanın varlığına bakan süzgeç
  yetmez, sürücü boş değeri `null` yazar. Kimlik alanları bugünkü eşlemedeki gibi metin saklanır. (`LinkedPersonId`), (`LinkedEmployeeId`) ve (`PersonId`) dizinleri de değerin tipine bakar.
- *Okuma:* sınıf eşlemesi tanımadığı eski alanları yok sayar (`ExpiresAt` ve `Steps` kalkınca okuma bozulmasın diye). Sahipsiz taslak dönüştürülmez, kimseye açılmaz (404) ve listede görünmez.
- *Çalışan numarası dizini* kısmi değildir. Yinelenen eski numara varsa dizin kurulamaz ve servis açılmaz; bu yüzden sayım dağıtımdan önce yapılır (DL-1, "Veri").
- *Açık hassas değer.* Eski çalışan kaydında, taslakta ya da geçmişte bu üç alan şifresiz ve dolu ise servis **açılmaz**; günlüğe yalnız koleksiyon adı ve sayı yazılır. Eski taslağın serbest sözlüğü (`Steps`) ise açılışta değil,
  dağıtımdan önce sayılır. İkisinde de değer sessizce çevrilmez ya da silinmez; sayı sıfır değilse sahibe sorulur.

**Form alanı sayımı:** adım 1'de 9, adım 2'de 7 (yönetici salt okunur, sayılmaz), adım 3'te 2; toplam 18 → Compact. Bu sayım çalışan alanlarındır; DL-12'nin "İş e-postası yok" kutusuyla 19 olur, Compact değişmez; DL-10'nin kapalı alanları veri modeline girmez ve sayılmaz.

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
- `frontend/Diten.Web/wwwroot/assets/js/custom/required-fields-tracker.js` ve testi: yalnız DL-10'nin adım rozeti;
  ortak dosyadır, eski çağıranların davranışı değişmez
- Yeni, yalnız DL-10: `frontend/Diten.Web/Views/Shared/Components/Wizard/_StepList.cshtml` (ortak adım listesi), `frontend/Diten.Web/Views/Shared/Components/PreviewField/**` (ortak salt okunur alan ve kartı),
  tipli modelleri `frontend/Diten.Web/Models/Wizard/**` ve `frontend/Diten.Web/Models/PreviewField/**`, testleriyle. Ortak parçadır, sahibi MOD-0286'dır; MOD-0286 "Owned Objects" bölümüne sonraki revizyonda eklenir.
  **Sahibin ortak dosya izni** (XMC-001) olmadan yazılmaz. Öteki dört adımlı ekranın geçişi BL-676'dadır
- Bu paketle **yazılmaz**, beklenir: `frontend/Diten.Web/Views/Shared/_GlobalConfirmation.cshtml` ("işlem bitene kadar açık kal" seçeneği; ortak dosya, CT · Destek)
- Yalnız yeni anahtar ekleme: `frontend/Diten.Web/Resources/SharedResource.{7}.resx`, `PageHelpResource.{7}.resx`,
  `frontend/Diten.Web/Services/Help/PageHelpCatalog.cs`
- `docs/guides/operations/dev-environment.md`, `docs/guides/operations/post-deploy-steps.md`: yalnız HCM adımları. DL-10: alan ve izin tablosu. DL-1: anahtar, eski kayıt sayımı (`count-legacy.json`), anahtar değişimi ve eski sürümlü kayıt sayısı
- `tests/architecture/audit-ledger/Diten.HcmService.md`, `tests/architecture/audit-ledger/CT-DECISIONS.md` (yalnız HCM izinin karar satırı) ve
  `tests/architecture/TenantArchitecture.ArchitectureTests/AuditTrailStandardTests.cs` içinde yalnız HCM: `PinnedCounts` borcu 8'den 0'a iner ve
  `AcceptedTrails`'e **bir iz eklenir**: `hcm-merkezi-iletim`, yol b, `ICentralAuditDeclaration`. Borç yalnız azalır; iz satırı Control Tower kararıdır (kabul, 2026-12-24)
- `tests/ui-compliance-baseline.tsv` içinde yalnız `HCM/Employees` satırları: kapananın silinmesi ve "Beklenen sapmalar"daki iki yeni satır. Yeni satır
  **sahibin ayrı iznini** ister (MOD-0286 AC-19); izin gerekçe sütununa yazılır, izin yoksa satır eklenmez
- `.github/ci/service-suites.tsv` içinde yalnız `hcm-app` satırı (DL-1): `Diten.BuildingBlocks.CentralAudit`, `.CentralAudit.Abstractions`, `.CentralAudit.Core` ve `Diten.HcmService.LocalSeed`
  klasörleri eklenir, yoksa ortak iletici değişince HCM testleri seçilmez ve bunu hiçbir test söylemez. *İzin:* AGENTS §4 bu yolu saymaz, `CODEOWNERS` da `.github/workflows/`'u sayar,
  `.github/ci/`'yi saymaz; ayrı sahip izni gerekmez, bu paketin onayı yeter. Dosya ortaktır, başka satıra dokunulmaz
- `frontend/Diten.Web/Views/Shared/_LayoutTenantShell.cshtml` ve `frontend/Diten.Web/tests/dynamic-module-menu-never-silent.test.js`: yalnız elle yazılmış Çalışan bağının kaldırılması ("Yayın"); sahibin ayrı dosya izniyle

Başka servisteki her dosya Ö tablosundaki işin **kendi** paketi ya da XMC-001 izniyle yazılır; bu paket o izni vermez.

## Protected Paths

- `services/Diten.Platform/**`, `services/Diten.AuthService/**`, `services/Diten.MdmService/**`,
  `services/Diten.Building.Blocks/**`, `services/Diten.HumanCapitalService/**`
- `gateway/Diten.ApiGateway/ocelot.json` (yalnız `integration-agent`)
- `.antigravity/**` (kayıt kodu tablosu dahil; sahip onayı), `Views/Shared/_Layout.cshtml`, `archive/**`
- `frontend/Diten.Web/Views/MasterData/LegalEntities/**`, `wwwroot/assets/js/MasterData/LegalEntities/**` ve öteki adım adım formlar
- `frontend/Diten.Web/wwwroot/assets/js/WorkCenterNext/**`
- `frontend/Diten.Web/Views/Shared/_LayoutTenantShell.cshtml`: ortak kabuk; tek istisna, elle yazılmış Çalışan başlığı ve bağının kaldırılmasıdır (sahibin ayrı dosya izniyle; "Yayın")

## Dependencies

"Bugün" sütunu 2026-12-24'te kod okunarak yazıldı; hiçbir şey çalıştırılmadı. Her satır XMC-001 izni ister: *modül, dosya, sorun,
neden şimdi, risk, seçenekler, öneri* ile sahibe sorulur. Süreler yazan ajanın çalışma süresidir ve **tahmindir**, ölçülmedi.

| Ö | Modül ve yer | Bugün | Gereken | Hangi dilimi bekletir | Tahmin |
|---|---|---|---|---|---|
| Ö-1 | MOD-0023-FU06, onay motoru | FU06'nın paketi, karar kaydı ve DL-1…DL-3 kodu (41 dosya) yazıldı, ana dala girmedi (yeri Control Tower kaydındadır); DL-4 ve DL-5 (19 madde) yazılmadı | Paket ve onayı ile DL-1…DL-3 **taşınır, yeniden yazılmaz**; DL-4 (kısıtlı başlatma, güvenilir iptal, kurtarma) ve DL-5 (görev eylemlerinde serbest metin reddi) yazılır; izin denetimi değişikliği (A-17, seçenek 1 kabul edildi) de buradadır ve FU06 paketine **yeni sürüm** ve onay ister | DL-4 | 11–17 saat |
| Ö-2 | MOD-0040-FU02, kayıt kodu | `POST /api/internal/record-codes/allocate` var; kapalı listelerde İK servisi ve çalışan türü yok (`TrustedRecordCodeCredentialAuthenticator.cs`, `TransactionOwnedAuditSourceServices.cs`) | Tür `EMP`, grup öneki, İK çağıran bağı, istenen izin `mod0251.employee.submit`; kural dosyası §3 satırı (A-5) | DL-4 | 1–2 saat |
| Ö-3 | MOD-0018, kimlik servisi | Kapalı servis–kitle tablosunda İK yok (`ServiceIdentityTokenAudiencePolicy.IsAllowedPair`); belirli izinleri taşıyan kullanıcıları listeleyen uç görülmedi. Etkin kullanıcının e-postası hazır (`internal/users/contacts`). Kimlik servisi istemci başına **tek** kitle verir | Dört çift, dört ayrı istemci ("Servis kitleleri", aşağıda); önce dizin çifti; onaylayıcı adayları; "bu kullanıcı şu izinleri taşıyor mu" | DL-3 (dizin çifti), DL-4, DL-5, DL-6 | 6–9 saat |
| Ö-4a | MOD-0288, sistem okuması | Uçlar yalnız kullanıcı izniyle okur. Kişi araması `platform.person.search` ister; bu anahtar tohumda ve bildirimlerde yoktur, kendiliğinden platform kapsamıyla açılır ve kiracı rolüne **verilemez** | **Kişi arama** (ad; pasifler isteğe bağlı), pozisyon, birim ve elle atamayı servis kimliğiyle okuma; pozisyon ve birim yanıtında `changeInProgress` ilk günden bulunur (Ö-4c gelene dek `false`); yalnız dizin kitlesi ve `Diten.HCM` adı | DL-3 (kişi arama), DL-5 | 4,5–6,5 saat |
| Ö-4b | MOD-0288, kişi yazma | `PersonsController` yalnız okur, arar, doğrular; arama durum verilmezse pasifleri de döndürür | Sistem adına kişi açma, etkinleştirme, pasifleştirme; yalnız dizin kitlesi ve `Diten.HCM` adı; pasifler varsayılan aramada gizli. **İşlem anahtarı:** aynı anahtar ikinci kez hiçbir şeyi değiştirmez, arada başka işlem olsa bile ilk sonucu döndürür (kişi, önceki durum, bu anahtar değiştirdi mi) | DL-5, DL-6 | 3,5–5,5 saat |
| Ö-4c | MOD-0288, kullanım koruması (X17) | Yazılmadı | Aşağıdaki "Dizin koruması"; DL-6'nın sorgusunu çağırır, bu yüzden **DL-6'dan sonra** yazılır; kabulü kendi paketinde, her yol için ret ve HCM'siz kiracıda geçiş | Hiçbirini; gerçek çalışan girilmeden önce biter | 3–4 saat |
| Ö-5 | Platform saat dilimi | Saat dilimi `WorkingHoursProvider` içinde çözülüyor; servisler arası uç yok | Şirketi alan okuma ucu, takvimle aynı çözüm sırasıyla (şirket, kiracı ayarı, kiracı varsayılanı, UTC); yanıt kaynağı söyler, okunamazsa 503. Sahibi MOD-0024: sözleşme §23 (uç `GET /api/internal/tenants/{tenantId}/time-zone?legalEntityId={id}`, `X-Internal-Api-Key`; `source` değerleri orada), dilim §24 DL-1. **Önkoşul:** MOD-0280-FU01 DL-11'in şirket saat dilimi alanı | DL-3 (kabul), DL-4, DL-5, DL-6 | 1,5–2,5 saat |
| Ö-6 | MOD-0018, izinler | 14 anahtar ekili (`DataSeeder.cs`) | Üç yeni anahtarın eklenmesi ve `ExplicitGrantOnlyPermissions` listesine alınması | DL-2, DL-3, DL-8 | 1–2 saat |
| Ö-7 | Hesap bağı (K-1), MOD-0360 (A-1) | Kullanıcı kaydında kişi alanı yok | İki yönde tekil Kullanıcı ↔ Kişi bağı; bağlama, çözme, bağı olmayan kullanıcıyı arama; denetim; Ö-4b ile aynı işlem anahtarı kuralı (bağı bu anahtar mı kurdu); çözme, kapatılacak bağlamanın anahtarını alır; o anahtarla kayıt yoksa anahtarı kapatır ve geç gelen bağlama bağ kuramaz; hesap yoksa `ACCOUNT_NOT_FOUND` döner | DL-8, DL-9 | 3,5–5,5 saat |
| Ö-8 | MOD-0024, Görev Merkezi | Her onay satırına geri çevirme, "bilgi iste" ve not alanlı devir de üretiliyor (`WorkItemProjectionService.cs`, `BuildActionableActions`); başlığı sahibi modül çözüyor (`IApprovalSourceResolver`) | İşe giriş türü için çözücü (kişi adı döndürmez); kısıtlı türde (`restrictedContent`) geri çevirme ve "bilgi iste" üretilmez, devirde not alanı olmaz | DL-7 | 2–4 saat |
| Ö-9 | Platform, modül kaydı | `HcmEmployeeMasterManifestProvider.cs`: tek sayfa, izni `view`; eylem `create_draft` | Sayfa izni `read-tenant-wide`; `search`, `view` ve `create_draft` eylem olarak bildirilir; adresi `/Create` ile biten sayfa yazılmaz. **Ön koşul: Ö-6 (MOD-0018-FU36) her ortamda Ö-9'dan önce kurulu** | Yayın (DL-2'nin kodunu ve PR'ını bekletmez) | 2–2,5 saat (eski bağın kaldırılmasıyla) |
| Ö-10 | MOD-0220, şirket denetimi | `lookup-validation` ucu `mdm.legal-entities.read` kullanıcı izni ister (`LegalEntitiesController.cs:50-51`); MDM tek JWT şeması kabul ediyor | Aynı denetimin servis kimliğiyle okunması | DL-5 | 1,5–3 saat |

**Tahmin gerekçesi.** Ö-1: 19 madde altı yazım noktasına dokunur, sabotaj testi ister; taşımanın kendi yeşil koşusu vardır. Ö-3, Ö-10: yeni kitle ve
iki tarafta ret testleri. Ö-4: üç ayrı iş, yeni bir yazma yolu; Ö-4a harf eşlemesi, ad alanı ve dizini, eski kayıtların doldurulması ve sayfalama ister. **Paralel gidemez:** Ö-3, Ö-6, Ö-7 (kimlik servisinin aynı dosyaları); Ö-1, Ö-2,
Ö-4a…c, Ö-5, Ö-8, Ö-9'un ortak Platform dosyalarına (bağımlılık kaydı, katalog, izin) dokunan kısımları.
**Başlama sırası.** DL-1 yanında, izinleri alınmış üç hat açılabilir: Platform (önce MOD-0280-FU01 DL-11'in ayar alanı, **sonra Ö-5** (MOD-0024 §24 DL-1), DL-3 bekler; sonra Ö-1), kimlik (Ö-3, önce dizin çifti; sonra Ö-6 ve Ö-7), MDM (Ö-10; kitle adı
Ö-3 ile baştan sabitlenir). Ö-9, Ö-6 ana dala girdikten sonra başlar. **Ö-4a, Ö-1'in taşınmasını beklemez; ikisi aynı anda yazılmaz ve sonra giren ortak dosyayı
(`TrustedServiceTokenValidationExtensions.cs`) birleştirir. Ö-4b, Ö-1'in DL-1…DL-3'ü taşındıktan sonra başlar** (FU06 DL-4 ve DL-5 beklenmez).
Ö-3'ün dizin çifti ve Ö-4a yetki ve servis kimliği işidir: ikinci onaylayan kod başlamadan onaylar. **Ortak dosya riski:** `AuditTrailStandardTests.cs` bütün servislerin borç sayısını tek yerde
tutar; DL-1 HCM borcunu 8'den 0'a indirir ve bir kabul edilmiş iz ekler, aynı anda başka hat bu dosyayı değiştirirse çakışır. **DL-1 ve DL-2 hiçbir servis kimliğini beklemez;** DL-3'ün kabulü Ö-3'ün dizin çiftini,
Ö-4a'yı ve Ö-5'i bekler, yazımı sahte sunucuyla önce başlayabilir.

**Servis kitleleri** (bir kitle, bir alıcı, bir amaç; adlar **[öneri]**, kesin ad Ö-3'te; hesap bağınınki Ö-7'de)

| İstemci → alıcı | Kitle | Ne için |
|---|---|---|
| HCM → Platform | `TRUSTED_WORKFLOW_CONSUMER` (var) | Yalnız onay motoru |
| HCM → Platform | `TRUSTED_ORGANIZATION_DIRECTORY_CONSUMER` **[öneri]** | Dizin okuma, kişi arama ve kişi yazma |
| HCM → MDM | `TRUSTED_MDM_REFERENCE_CONSUMER` (kimlik servisinde var; MDM'de kabul eden uç bulunmadı) | Şirket denetimi |
| HCM → kimlik servisi | `TRUSTED_ACCOUNT_PERSON_LINK_CONSUMER` **[öneri]** | Hesap arama, bağ yazma, çözme ve okuma (DL-8, DL-9). Çifti ve alıcı tarafını Ö-7 ekler |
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
   **Kapsam cümlesi (SEC-002 §4).** Kiracının tamamını görme izni `mod0251.employee.read-tenant-wide`'dır (A-4). `mod0251.employee.read-tenant-wide`, `mod0251.employee.cancel-any-draft` ve `mod0251.employee.link-account` hiçbir role kendiliğinden verilmez, yalnız elle atanır. Bu sürümde satır daraltan alan
   yoktur ve `IDataScopeResolver`'ın hiçbir kapsam türü (`OrgUnit`, `Position`, `ManagerChain`, `LegalEntity`) çevrilmez: izin varsa kiracının bütün satırları, yoksa hiçbiri görünür.
   **Kanıt testi:** SEC-002 §4'ün "herkes kendi birimini görür" koşusu burada uygulanmaz, çünkü birime göre daraltma yoktur. Yerine AC-11 iki birimdeki iki çalışanla izinsiz boş listeyi ve
   404'ü, izinle ikisinin de göründüğünü; AC-69 belli bir kayda giden bütün uçları ölçer. Sabotajı "Veri kapsamı" satırındadır. Daha dar görünümler açık karardır (A-20) ve bu sürümde hak vermez.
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
   "Aday okunamıyor": kimlik servisinin yanıt vermemesi, hata ya da bozuk yanıt dönmesi ya da sorulan parçalardan birinin okunamamasıdır. Başarılı yanıtta eksik ya da e-postasız dönen aday listeden çıkar (Validation Rules); kalan adaylarla gönderilir.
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
- **Dördüncü şifreli değer:** `EnteredDateOfBirth` (yalnız istekte, DL-11) aynı kurallarla şifrelenir; kayıt bağında alan adı `entered-dob`'dur. Arama özeti yoktur, yenileme onu kapsar, hiçbir yanıtta dönmez. Bozuksa çözülemeyen değerdir. *Bilinen sınır:* silinmiş metni boş alandan ayırt edilemez.
- **Arama özeti.** HMAC-SHA256, 256 bit: `hcm.employee.match|1|{TenantId:N}|{dob ya da email}|{normalleştirilmiş değer}`. Doğum tarihi ve kişisel e-posta için vardır; telefon için yoktur, aranmaz. Aynı değer iki kiracıda farklı özet verir.
  *Normalleştirme:* tarih `yyyy-MM-dd`; e-posta kırpılır, Unicode NFC yapılır, kültürden bağımsız küçük harfe çevrilir. Saklanan e-posta yazıldığı gibi kalır.
  *Bilinen sınır:* aynı kiracıda aynı günde doğanların özeti aynıdır; tarih değil, eşitlik görünür.
- **Benzer kişi (K14).** Doğum tarihi özeti aynı olan kayıtlar bulunur, ad-soyad bugünkü ortak kodla karşılaştırılır. Girilen iş ya da kişisel e-posta hem `WorkEmail` alanında (açık) hem kişisel e-posta özetinde aranır. Aday bulmak için şifre çözülmez.
  Girilen e-posta `WorkEmail` sorgusunda açık geçer.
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

Sürüm adı yalnız küçük harf ve rakamdır (`k1`, `k2`); alt çizgi yazılmaz, ortak çevirici onu ikiye katlar. Kayıt anahtarın yalnız sürüm adını taşır. Canlı anahtarların ikinci kopyası veritabanı yedeğinden **ayrı** durur; yeri ve sorumlusu A-18'de.
Kodda geliştirme anahtarı ya da varsayılan yoktur (CRM emsalinden bilinçli ayrılık): geliştirici kendi yerel anahtarını ortam değişkeniyle verir, testler her koşuda rastgele üretir.

**Açılış denetimi.** Aşağıdakilerden biri varsa servis açılmaz; günlük ayarın adını yazar, değerini yazmaz:
anahtar ya da güncel sürüm yok · anahtar 32 bayt değil · aynı bayt iki yerde kullanılmış · kayıtlarda geçen bir sürüm ayarda yok · anahtarın baytı o sürümün ilk kullanımdakiyle aynı değil · şifresiz hassas değer var.
Beşinci denetim `hcm_employee_protection_keys` ile yapılır: tür ve sürüm ilk kez görülünce, türü de içeren sabit bir metnin o anahtarla HMAC-SHA256 özeti yazılır, sonraki her açılışta karşılaştırılır; şifreleme `k1` ile özet `k1` ayrı kayıttır. İki kopya aynı anda ilk kez
açılırsa tekil dizin birini yazar; ötekisi yazılmış özetle karşılaştırır, aynı değilse açılmaz. Kaydı olmayan ama verisi olan sürüm de reddedilir. Deneme aracı kayıt yazmadan önce servisin **aynı** denetimini çalıştırır.

**Çözülemeyen değer.** Alan boş gösterilmez. İşlem 500 `HCM_PROTECTED_FIELD_UNREADABLE` ile durur, hiçbir alan kısmen dönmez, kayıt değişmez; günlüğe kayıt kimliği, alan adı, anahtar sürümü ve hata türü yazılır, değer yazılmaz. `view_sensitive` olmayan
kullanıcı için, listede ve servisler arası uçlarda bu alanlar hiç çözülmez; onlar etkilenmez. Kayıt kilitli kalmaz:

- *Çıkış:* iptal, geri çekme ve geri çevirme bu alanları çözmez; bozuk kayıtta da çalışır. Taslak okumasının 500 yanıtı değer taşımaz, yalnız kodu, `RequestStatus`'ü ve `ETag`'i taşır; form iletiyi ve o durumda izinli çıkış düğmesini (iptal ya da geri çekme) gösterir.
- *Karar işletilirken:* üç alan `Checking` adımında, dış çağrıdan önce çözülür. Değer bozuksa istek bu nedenle taslağa döner (çalışan ve kişi oluşmaz). Anahtar sürümü ayarda yoksa ayar hatasıdır: istek bekler, uyarı nedeni gösterir.
- *İleti (çizim 7.13):* ortak hata kalıbıdır, ayrı kart yazılmaz: sarı `bx-error-circle`, başlık, iki cümle, `btn-primary` "Listeye Dön" ve onay penceresi açan `btn-label-danger` "Taslağı İptal Et"; kart `role="alert"` taşır. Bekleyen istekte ikinci düğme "Geri Çek"tir (DL-4; çizimde yoktur). Metinde ne olduğu, taslağın neden kapatıldığı ve ne yapılacağı yazar; değer ve ad göstermez, hangi alan olduğunu ayırmaz (yanıt onu taşımaz).
- *Onarım yoktur:* sahibi isteği iptal eder (hiç gönderilmemiş taslakta da silme değil iptal), yeni taslak açar. Çalışan kaydı ve geçmiş için de bu sürümde onarım yoktur; kayıt bulununca sahibe sorulur.

**Özeti duran, metni silinmiş alan.** Doğum tarihinin ya da kişisel e-postanın arama özeti duruyor ama şifreli metni yoksa (`null` ya da belgede alan yok; boş metin yokluk değil, bozuk değerdir) bu meşru boşluk değil, çözülemeyen değerdir: alan boş gösterilmez; yanıt, günlük ve çıkışlar yukarıdaki gibidir.
Kaydın öteki alanları sağlam olsa da, hiç şifreli metni kalmamış olsa da kural aynıdır. Özet de metin de yoksa alan meşru olarak boştur, etkilenmez. Özeti duran alan her yerde **dolu** sayılır: kayıttaki doğum tarihine bağlı taslak kilidi özet durdukça açılmaz.
*Bilinen sınır:* telefonun arama özeti yoktur; silinmiş telefon metni boş alandan ayırt edilemez. Geçmişte arama özeti hiç yoktur: üç alanın silinmiş eski ya da yeni değeri boş okunur ve yenileme o satırı bitmiş sayar.

**Anahtar değişimi.** Yılda bir ve sızıntı şüphesinde hemen [öneri, A-18]; canlıda 3. adım ayrıca "Audited Events"teki canlı kuralına bağlıdır, sızıntıda oradaki acil yol işler. 3. adım AC-95 kapanmadan gerçek veride açılmaz, acil yol dahil. Sıra:

1. Yeni sürüm bütün HCM kopyalarına **eklenir**, güncel sürüm değişmez; kopyalar yeniden başlatılır.
2. Güncel sürüm yenisi yapılır. Eski kayıt eski anahtarla okunur; arama, ayardaki **bütün** özet sürümleriyle yapılır.
3. **Bütün kopyalar yeni güncel sürümle yeniden başladıktan sonra** `RenewalEnabled` açılır (canlıda "Audited Events"teki canlı kuralı kalkmadan açılmaz; AC-95 kapanmadan gerçek veride açılmaz, acil yol dahil); arka plan işi eski sürümlü kayıtları yeniler: çözer, yeni nonce ile şifreler, özeti yeniden üretir. Silinmiş kayıtlar ve geçmiş dahildir. Kayıt arada değiştiyse atlar ve sonra yeniden dener; `Version` artmaz, açık form 409 almaz. Yarıda kalırsa kaldığı yerden sürer.
   Çözemediği kaydı değiştirmeden atlar, ötekileri bitirir ve kaydın kimliğiyle uyarır; eski anahtar o kayıt durdukça ayarda kalır. İş bitince ayar kapatılır.
   Özeti duran, metni silinmiş alanı olan kayıt da böyledir: iş onu atlar, özetine ve öteki alanlarına dokunmaz; atlananların sayısı aşağıdaki bitiş satırında koleksiyon başına görünür.
   *Eski sürümlü kayıt sayımı:* her açılışta, dizinlerden ve anahtar denetimlerinden sonra, şifreleme **ya da** özet sürümü güncel olmayan kayıtlar koleksiyon başına sayılır; silinmişler ve geçmiş dahildir. `RenewalEnabled` kapalıyken sayı sıfırdan büyükse tek `Warning` satırı yazılır; servis yine açılır.
   Yenileme bitince aynı sayım koleksiyon başına tek `Information` satırıyla yazılır; atlanan kayıt varsa sayı sıfırdan büyüktür. Bu satırlarda yalnız koleksiyon ve sayı vardır; kiracı, kayıt kimliği, anahtar adı ve değer yoktur.
4. Bu bitiş satırında bütün koleksiyonların sayısı sıfır olunca (ölçü budur; `post-deploy-steps.md`'de adıyla yazılır) eski anahtar ayardan çıkarılır; erken çıkarılırsa servis açılmaz. **İkinci kopyası silinmez:** o anahtarla alınmış bir yedek durdukça gerekir.

**Kayıp ve yedekten dönme.** Anahtar ve ikinci kopyası birlikte kaybolursa bu üç alan **geri getirilemez**; ad, iş bilgisi ve numara kalır, üç alan kişilerden yeniden toplanır (aracı bu pakette yoktur). Eski yedeğe dönülürse o yedeğin anahtar sürümü önce ayara
konur, yoksa servis açılmaz. Yalnız yedek sızarsa üç alan okunamaz; yedek ile anahtar birlikte sızarsa okunur ve anahtar değişimi sızmış yedeği korumaz.

**Kaybedilen.** Veritabanında bu üç alana göre sıralama, aralık süzme ("yaşı 30'dan büyük") ve parça arama yapılamaz. İlk sürümde böyle bir ekran yoktur.

**Neden bu yol.** Ortak alan şifreleme parçası (MOD-0289, MOD-0012-FU01) tasarım aşamasındadır; hazır olan ortak parça gizli ayar okuyucusudur (`ISecretsProvider`). Kasa modülünü beklemek ilk parçayı durdurur; kod HCM içinde kalır, başka modüle dokunulmaz.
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
CoreHrEmployeeMasterModels.cs                    ← taslak istek ve yanıtları
EmployeeDraftFormContracts.cs                    ← form seçenekleri, denetim yanıtı
EmployeeMasterContracts.cs                       ← liste, profil, istek özeti, geçmiş
EmployeeMasterValidationContracts.cs
EmployeeReferenceDataContracts.cs
EmployeeWorkflowIntegrationContracts.cs
FieldProtectionRenewalResponse.cs
```

- Ortak kurallar tek yerde: `EmployeeDraftRules` (zorunluluk, tarih, uyum) ve `SimilarPersonMatcher` (K14). Form denetimi, gönderim
  ve karar anı aynı üretim kodunu çağırır; kopya kural yazılmaz.
- **Sözleşme dosyaları** (`erp-architecture` ve `module-pack-standard`'daki tek `{Module}Models.cs` kuralından gerekçeli sapma): modülün sözleşmeleri tek dosyada okunamayacak kadar çoktur. Yeni DTO konusunun dosyasına yazılır; dış çağrıların türleri arayüzünün, kural sonuçları kuralın dosyasında durur. Yalnız kendi doğrulayıcısında ve testinde geçen türler DL-4'te doğrulayıcılarıyla birlikte kaldırılır; boş kalan dosya silinir.
- **Güncelleme yanıtı** (`handler-design`'daki `Response<NoContent>` için gerekçeli sapma): `PATCH` güncel taslağı döner. Benzer kişi kararı güncel taslağı, aday listesi değiştiyse yeni adayları döner. İptal yalnız taslak kimliğini, durumu, sürümü ve `ETag`'i döner. Silme gövdesiz 204 döner. Gönderim kendi sonucunu döner (`DraftSubmitResponse`). Gerekçe: ekran yeni sürümü ve sonucu ikinci bir okuma yapmadan bilmelidir.
- **Özel depo** (`repository-standard`, "Specific Repository İstisnası"): bu paket dört özel depoyu açıkça seçer: `IEmployeeRepository`, `IEmployeeDraftSessionRepository`, `IEmployeeChangeHistoryRepository`, `IEmployeeProtectionRenewalRepository`. Gerekçe: şifreli alanlar, sürüm koşullu yazma, birleşik liste ve kayıtla geçmişin aynı işlemde yazılması. İlk üçünde her okuma ve yazma `TenantId` ile sınırlıdır; çalışan, istihdam ve istek sorguları `IsDeleted=false` ister. Dördüncüsü tek istisnadır: yalnız anahtar yenileme kullanır (arka plan işi `EmployeeProtectionRenewalService`, onun gönderdiği `RenewEmployeeFieldProtectionCommand` ve açılışta da çalışan sayım `ProtectionRenewalStatus`). Bütün kiracıları ve silinmiş kayıtları okur, yalnız şifreli değerleri ve anahtar sürümü adlarını değiştirir, kullanıcı ucuna bağlanmaz. İlk üç arayüze kiracı güvencesini anlatan not eklenir.
- Dış çağrılar Application'da arayüz, Infrastructure'da uygulamadır.
- Arka plan işleri `Diten.HcmService.Api/BackgroundJobs/` altında `BackgroundService`'tir (MDM emsali); yeni zamanlayıcı paketi eklenmez.

## Frontend File Contract

| Compact dosyası | Bu modülde | Durum |
|---|---|---|
| `Index.cshtml`, `_Filter.cshtml`, `_DataTable.cshtml`, `_IndexL10n.cshtml`, `EmployeeMasterIndex.cs` | Liste | Değişecek |
| `Create.cshtml`, `Edit.cshtml` | Aynı `_Form.cshtml`'i çizer | DL-1'de kalkar, DL-3'te yeniden yazılır; yeni |
| `_Form.cshtml` + `_FormStepPerson`, `_FormStepJob`, `_FormStepContact`, `_FormStepReview` | Dört adım; DL-10'de üç adım daha (`_FormStepPersonal`, `_FormStepBackground`, `_FormStepDocuments`) | Yeni |
| `Details.cshtml` + `_DetailHeader`, `_DetailLegalProfile`, `_DetailEmploymentRecords`, `_DetailContact`, `_DetailHistory` | Profil | Değişecek; son ikisi yeni |
| `Approval.cshtml`, `_ApprovalL10n.cshtml` | Onay sayfası (Compact'a ek) | Yeni |
| `Request.cshtml`, `request.js` | İstek özeti (Compact'a ek) | Yeni |
| `index.js`, `details.js`; `form.js`, `approval.js` | Betikler | Değişecek; yeni |
| `Models/HCM/Employees/EmployeeFormViewModel.cs` | `_Form.cshtml`'in `@model`'i | Yeni (DL-3) |
| `_Draft*.cshtml`, `create-draft.js`, `create-draft.l10n.js` | Teknik kimlik girişli eski form | Kaldırılır (DL-1) |

- `_CreateEditOffcanvas.cshtml` ve `_DetailsQuickView.cshtml` yoktur. Kapılar: `quality-gate-datatable` ve aşağıdaki "Beklenen sapmalar" komutları.
- Metinler yerelleştirme dosyalarından; tarih `DitenDateField`; alan `.diten-field`; sağdan sola uyum için mantıksal sınıflar.

**Liste.** Sütunlar: çalışan no, ad soyad, şirket, birim, pozisyon, yöneticisi, başlangıç, hesap, durum. Hazır görünümler: Hepsi, Taslaklarım,
Onayımı bekleyen, Yakında başlayan. Süzgeç: ad ya da no, şirket, birim, durum. Şirket sütunu ve süzgeci DL-11 ile gelir (AC-108); kapsamı daraltmaz, yalnız görünen kayıtları süzer. Durumlar: Taslak, Onay bekliyor, Başlangıcı bekliyor,
Aktif, İptal edildi. Numara yoksa "—" yazar, ipucu ve ekran okuyucu "Numara onaylanınca görünür" der. Düzeltme istenmiş taslağın durumu "Düzeltme istendi"dir (DL-5; ayrı durum değildir, dönüş gerekçesinden türetilir). "Hesap" sütunu DL-10'de yerini alır, başta gizlidir ve DL-8'e dek "—" gösterir. Ada tıklayınca taslak sahibine form,
adaya onay sayfası, ötekilere istek özeti, çalışan satırında profil açılır. İptal edilmiş istek yalnız "İptal edildi" süzgecinde çıkar.

**Listenin yapımı (DL-2).** Tablo `_ListShell` ile (`DataMode = "server"`, `HasSelection = false` açıkça), davranış `DitenDataTable.createList` ile (`dataMode: 'server'`,
`savedView`, `toolbar.exportPermitted: false`) kurulur; sayfa `const endpoint = '/HCM/Employees/api'` üzerinden okur. Liste yanıtı fabrikanın sözleşmesine geçer
(`items`, `total`, `filteredTotal`; istekte `start`, `length`, `search`, `orderBy`, `orderDir`). Profili açan satır eylemi Golden Compact'taki gibi `quickView` anahtarı ve
`js-quick-view` sınıfıyla **sayfaya gider**, yan panel açmaz. Süzgeç seçenekleri `headers: getAuthHeaders()` ile okunur. `_IndexL10n` toolbar anahtarlarını (`Export`, `Import` dahil) taşımayı
sürdürür: doğrulayıcı anahtarı ister, ekranda karşılığı çizilmez.

**Liste ve arama sınırı** (`mongo-indexing` kuralından gerekçeli sapma). Liste çalışanı, istihdamı ve isteği birleştirip sıralar; bu yüzden her istek, arama olmasa da, kiracının bu üç koleksiyondaki silinmemiş kayıtlarını okur. Arama ad ya da numaranın içinde geçen metni arar (en çok 100 karakter, özel karakterler etkisiz). Dizinden yararlanmaz, ama kiracı süzgecinden sonra çalışır ve başka kiracının kaydını okumaz. Gerekçe: İK kullanıcısı soyadının ya da numaranın bir parçasıyla arar.
Kabul edilen süre (sahip, 2026-12-29): 5.000 çalışanı olan kiracıda liste en çok 2 saniyede açılır (AC-112). Kiracı başına çalışan + istihdam + istek sınırı ölçümle yazılır. Ölçüm gerçek veri girişinden önce yapay kayıtla ve artan boyutlarda, aramalı ve aramasız yapılır; ölçüm yazılmadan gerçek veri girilmez. Kiracı sınıra yaklaşırsa liste ayrı bir okuma modeline ya da önekli aramaya geçirilir; bu ayrı karardır.

**Beklenen sapmalar.** `verify_datatable_page.py` ve `tests/ui-compliance-baseline.tsv` okunarak, yukarıdaki yapıma göre **koddan türetildi; betik koşulmadı**. Bayraklar CI'ın
kullandıklarıdır (`scripts/uic_changed_pages.py`, `ci3`). "Sapma yok" beklenmez: çıkış kodu 1'dir ve **tam olarak** şu satırlar çıkar:

| Dilim | Komut | Beklenen numaralı satırlar (kontrol adı) | Tabanda |
|---|---|---|---|
| DL-2 | `python3 .antigravity/scripts/verify_datatable_page.py . --area HCM --module Employees --api-profile proxy --format gaps` | 1) `Server mode: export declared server-side (BL-452 — CSV/Excel = every matching row, not the page)` 2) `Index.cshtml has #offcanvasDetailsPreview` | 1: **yok**, yeni satır; 2: var |
| DL-3 ve sonrası | aynı komut, `--reference compact` ile | 1) DL-2'deki birinci satır 2) `Compact _Form.cshtml matches Details.cshtml section/card map` | 1: DL-2'de eklenen; 2: **yok**, yeni satır |

- *Nedenleri:* dışa aktarma bilinçli kapalıdır (AC-15). Yan panel Compact'ta aranmaz; DL-2'de `_Form.cshtml` olmadığı için `--reference compact` verilemez, betik yan paneli o yüzden
  ister ve satır DL-3'te kapanır. Form ile profilin bölümleri aynı değildir (form dört adım, profil dört bölüm; DL-10'de yedi adım, altı sekme). İkinci satırın bu adla çıkması için `_Form.cshtml` adımları, `Details.cshtml` bölümleri
  kendi metninde `<section>` ve yerelleştirilmiş başlıkla taşır; parçalar yalnız alanları içerir.
- *Taban:* iki yeni satır (`CI-3`, `HCM/Employees`) **sahibin ayrı iznini** ister; izin DL-2 ve DL-3 birleştirme isteğinden önce alınır, yoksa CI "YENİ KIRMIZI" verir. Bugünkü
  `HCM/Employees` satırlarından kapananlar silinir. Betik değiştirilmez.
- *İlk ölçüm:* DL-2'nin ilk işi listeyi bu yapıma geçirip komutu koşmaktır. Çıkan liste tablodakinden farklıysa iş durur ve fark sahibe sorulur; liste sessizce uydurulmaz.
- *`quality-gate-datatable`:* toplu seçim ve işlem, silme, dışa aktarma ve içe aktarma maddeleri "uygulanmaz" diye, gerekçesiyle işaretlenir; DL-2'de form sayfası ve yeni kayıt düğmesi
  maddeleri "DL-3'te" diye. Bölüm eşliği DL-3'te bilinen sapmadır. Kalan bütün maddeler işaretlidir.
- *Ölçülmeyen:* betik adım parçalarındaki alanları görmez; zorunlu alan işareti ile model uyumunu `hcm-employee-*.test.js` ölçer.

**Compact'tan bilinçli sapma: adım adım form.**

- *Gerekçe:* 18 alan üç ayrı konudadır, son adım denetim ve karar içerir; sahibin içerik ve davranış kaynağı saydığı prototip adım adımdır.
- *Sınır:* sapma yalnız `Create` ve `Edit` içindeki yerleşimdir. Dosya seti, `_Form` ortaklığı, alan kalıbı, kaydetme sözleşmesi ve
  liste Compact kalır. Kalıbın ortak kurala bağlanması BL-676'dır.
- *Emsal:* `Views/MasterData/LegalEntities/Wizard.cshtml` (dikey adım çizelgesi); `wizard.js` içindeki `maxReachedStep` kilidi **alınmaz**.
- *Davranış:* bütün adımlar baştan açılır; eksik adımdan çıkmak engellenmez; eksikken taslak kaydedilir, onaya gönderme kapalıdır;
  "Kalanı sonra doldur, kontrole geç" son adıma götürür; son adım eksikleri bağlantıyla listeler ve her adım için "Düzelt" sunar.
- *Sayaç:* ortak `required-fields-tracker.js` ("Zorunlu Alan: 3 / 10"); ikinci sayaç yazılmaz. Sayaç `.d-none` altındaki alanı
  saymadığı için adımlar `d-none` ile gizlenmez; koşullu "sözleşme bitişi" gizliyken sayılmaz.
- *Adım başına rozet* (sahip isteği, 2026-12-27) zorunludur ve DL-10'dedir; ortak betikte küçük ek iştir.

**Bütün alanların yeri (DL-10, sahip isteği 2026-12-27).** Amaç yerleşimi şimdi görmek ve alanlar çalışmaya başlayınca düzeni bozmamaktır. Çizim depo dışındadır; görünüm için esastır ve DL-10 yazarına Control Tower verir. Kural için bu metin yeter.
**Çizim 8 onaylı (sahip, 2026-12-28).** Dosya özeti sha256 `76566cb15059c2a6913be5723d89c3e2e70086d1902a5438eb3e9ddbfd8e57b2`. Soru: "6.1 ve 6.2 dahil çizim 8'in tamamını onaylıyor musunuz?"; 6.1 ve 6.2 kalan son iki maddeydi, sonraki yanıt: «6.1 okey. .2 de okey.» Öteki maddeler aynı gün tek tek uygun bulundu. Onay görünüm içindir; kod, yetki, saklama ve silme kuralı onayı değildir. Metin ile çizim ayrışırsa kural için bu metin, görünüm için çizim geçerlidir.
**Çizime sonradan eklenen 12 yer** (aynı çizimde, 7.1–7.12): listede şirket; hatalı değer iletileri; uyuşmayan tarihler; alışılmadık tarih uyarısı; zaten çalışan benzer kişi; kilitli ad; kararda bakılan kayıtlar; bağlanacak hesap; onay penceresinde şirket, birim, pozisyon ve başlangıç; telefonda onay sayfasında önce bilgiler; geçmişte saat, eski ve yeni değer; görme yetkisi olmayanın gördüğü. Yukarıdaki onay bunları kapsamaz; sahip 2026-12-29'da on ikisini de kabul etti. 7.5 ve 7.9 onun yorumuyla yeniden çizildi; 7.9 için sözü "7.9 tamam, doğru", uyarı kutusu isteğiyle küçük olana çevrildi. 7.13'ü (okunamayan gizli bilgi) "o sohbetteki tasarımlara bu uygunsa bana da uygun" diye kabul etti; CT · 4Modul aynı gün uygun buldu, simge ve düğmeler ortak kalıba çevrildi. Dosya özeti sha256 `569c27fa9e8cf0257dc8397931e50517f58b957d4c6c32c5c0ee169daa5a33a2`.

| Adım (profilde aynı adlı bölüm) | Bugün çalışan | Kapalı duran | Çalışacağı iş |
|---|---|---|---|
| 1. Şirket ve kişi | Şirket, başlangıç, tür, ad, ikinci ad, soyad, doğum tarihi, iş e-postası | Sistem kullanıcısı (kişi bölümünün ilk alanı) | DL-8, Ö-7, BL-682 |
| 2. İş ve sözleşme | Birim, pozisyon, yönetici, sözleşme türü ve bitişi, çalışma biçimi, deneme bitişi, ilk işe giriş | Teklif tarihi, ihbar süresi, kademe, şube ya da çalışma yeri, vardiya, kart okuyucu numarası | BL-674 |
| 3. İletişim ve adres | Kişisel e-posta, cep telefonu | Ülke, il, ilçe, posta kodu, açık adres; acil durum kişisi (ad soyad, yakınlık, telefon) | BL-670 |
| 4. Kişisel ve hassas | — | Hitap, tercih edilen ad, uyruk, cinsiyet, medeni hâl; kimlik, pasaport, çalışma izni; sağlık; ücret ve banka | BL-673 (ilk beşi için iş kaydı TBD) |
| 4. Kişisel ve hassas | — | Bakmakla yükümlü olunanlar | BL-670 |
| 5. Eğitim ve deneyim | — | Kısa özgeçmiş, eğitim, önceki işler; beceriler, yabancı diller, sertifikalar | BL-674; beceri MOD-0307, eğitim ve sertifika MOD-0309 (burada yalnız görünür) |
| 6. Evraklar | — | Dosya listesi, belge türü, geçerlilik bitişi | BL-672 |
| 7. Kontrol | Bugünkü son adım | — | — |

**Kapalı alanların tam listesi** (AC-102 bunu sayar: formda 53, yalnız profilde 15 alan; ayrıca listedeki "Hesap" sütunu). Kaynağı çizimdir; "seçim" alanının değer listesi yoktur.

| Adım ya da bölüm | Kart | Alanlar |
|---|---|---|
| 1. Şirket ve kişi | Kişi | Sistem kullanıcısı (seçim) |
| 2. İş ve sözleşme | Ek iş bilgileri | Teklif tarihi (tarih), İhbar süresi, gün (metin), Kademe (seçim), Şube ya da çalışma yeri (seçim), Vardiya (seçim), Kart okuyucu numarası (metin) |
| 3. İletişim ve adres | Adres | Ülke (seçim), İl, İlçe, Posta kodu (metin), Açık adres (uzun metin) |
| 3. İletişim ve adres | Acil durum kişisi | Ad soyad (metin), Yakınlık (seçim), Telefon (metin) |
| 4. Kişisel ve hassas | Kişisel | Hitap (seçim), Tercih edilen ad (metin), Uyruk, Cinsiyet, Medeni hâl (seçim) |
| 4. Kişisel ve hassas | Kimlik, pasaport ve çalışma izni | Kimlik numarası, Pasaport numarası (metin), Pasaport bitişi (tarih), Çalışma izni numarası (metin), Çalışma izni bitişi (tarih) |
| 4. Kişisel ve hassas | Sağlık | Kan grubu (seçim), Sağlık sigortası (metin) |
| 4. Kişisel ve hassas | Ücret ve banka | Ücret (metin), Para birimi, Ödeme şekli (seçim), Banka adı, IBAN, Masraf merkezi (metin) |
| 4. Kişisel ve hassas | Bakmakla yükümlü olunanlar | Ad soyad (metin), Yakınlık (seçim), Doğum tarihi (tarih); "Kişi Ekle" |
| 5. Eğitim ve deneyim | Hakkında | Kısa özgeçmiş (uzun metin) |
| 5. Eğitim ve deneyim | Eğitim | Okul, Bölüm, Mezuniyet yılı (metin); "Okul Ekle" |
| 5. Eğitim ve deneyim | Önceki işler | Şirket, Görevi (metin), Başlangıç, Bitiş (tarih); "İş Ekle" |
| 5. Eğitim ve deneyim | Beceriler | Beceri, Seviye (seçim); "Beceri Ekle" |
| 5. Eğitim ve deneyim | Yabancı diller | Dil, Seviye (seçim); "Dil Ekle" |
| 5. Eğitim ve deneyim | Sertifikalar | Sertifika adı, Veren kurum (metin), Geçerlilik bitişi (tarih); "Sertifika Ekle" |
| 6. Evraklar | Belgeler | Belge türü (seçim), Geçerlilik bitişi (tarih); "Dosya Ekle" |
| İş ve sözleşme (yalnız profil) | Ayrılış | Bildirim tarihi, Son çalışma günü (tarih), Ayrılış nedeni, Yeniden işe alınabilir mi? (seçim) |
| İş ve sözleşme (yalnız profil) | Çıkış görüşmesi | Görüşme tarihi (tarih), Yeni iş yeri (metin), Kalan izin ödendi mi? (seçim), Geri bildirim (uzun metin) |
| İzin ve zimmet (yalnız profil) | İzin | Kalan yıllık izin, İzni onaylayan, Resmî tatil takvimi (metin) |
| İzin ve zimmet (yalnız profil) | Üzerindeki eşyalar | Eşya, Seri numarası (metin), Veriliş tarihi, Geri alınış tarihi (tarih) |

- *Satır ekleme düğmeleri:* yedi "… Ekle" düğmesi (kişi, okul, iş, beceri, dil, sertifika, dosya) bir satırlık yerin parçasıdır; alan gibi `disabled` çizilir, aynı ayarla gizlenir, tıklanınca hiçbir şey yapmaz.

- *Adres:* ülke ve il listesi MOD-0048'den gelir. Adres bu modülde **ayrı kayıttır** ve 10 Ocak 2027'den sonra yazılır (BL-670); veri modeli değiştiği için kodundan önce ikinci onaylayana sorulur.
- *Belge türü* sabit koddur, adı yedi dildedir (A-10'daki listeler gibi); serbest metin yazılmaz. Kullanılmayan `EmployeeDocumentLink.DocumentType` alanı bugün serbest metindir (sözleşmede en çok 80 karakter). BL-672 onu kullanmadan önce koda çevirir: dolu kayıtlar sayılır, bilinen metin koduna eşlenir, eşlenemeyen kayıt değiştirilmez, listelenir ve İK'ya sorulur; eşleme bitmeden alan ekranda açılmaz.
- *İş sözleşmesi bilgisi* (tür, tarihler) bu modülde, çalışan ile belgenin bağı MOD-0313'tedir. MOD-0217'ye (sözleşme yönetimi) bugün alan ya da bağ yoktur; isteğe bağlı bir bağ ileride ayrı kararla eklenebilir.
- *Kapalı alan* `disabled` çizilir: değer almaz, kaydedilmez, sunucuya istek atmaz, zorunlu alan sayacına ve Kontrol adımına girmez. Modelde, sözleşmede ve veritabanında karşılığı **açılmaz**. Değer listesi ve örnek değer taşımaz.
- Ekranda "sonra" ya da "yakında" yazmaz (sahibin eski kararı). Klavye sırasına girmez; ekran okuyucu adını ve kapalı olduğunu okur.
- *Profil altı sekmedir:* Kişisel (kişi, iletişim, adres, acil durum, kişisel ve hassas kartlar), İş ve sözleşme (şirket, görev, sözleşme, ek iş bilgileri, ayrılış, çıkış görüşmesi), Eğitim ve deneyim, Evraklar, İzin ve zimmet, Geçmiş. Kartlar ayrı kalır. Canlıda kalanı olmayan sekme çizilmez: bugün Kişisel, İş ve sözleşme, Geçmiş. Boş alan "Girilmedi", başka modülden gelecek kart "Kayıt yok" yazar.
  Ayrılış (BL-671), İzin ve Üzerindeki eşyalar (BL-675) yalnız aktif çalışanın profilindedir, formda yoktur. İzin bilgisi İzin modülünün (MOD-0280-FU02) malıdır, burada yalnız görünür. Bir alan çalışınca izni o işin paketi belirler; bu dilim yeni izin açmaz.
  Birim, pozisyon ve yönetici profilde "İş ve sözleşme" bölümüne geçer. İletişim kartı bugünkü gibi yalnız `view_sensitive` ile, Geçmiş yalnız `view_status_history` ile çizilir; kapalı alan bu kuralı genişletmez. Bugünkü çalışan alan listesi ve "izinle gizlendi" metni değişmez.
- *Seçim kutuları:* formdaki her seçim kutusu Golden Compact'taki açılır kutudur (select2); düz kutu kalmaz.
- *Adım adları* tablodaki gibidir; DL-3'ün üç adı ("Kimlik ve istihdam", "Yerleşim ve sözleşme", "Kişisel iletişim") yedi dilde değişir. Adım kodda numarayla değil adıyla tanınır, çünkü numara ayara göre değişir.
- *Adım listesi:* ad, kısa açıklama, zorunlu alanı olan adımda dolan / toplam rozeti, bitince tik. Adımda hatalı alan varsa rozet hata sayısını yazar. Dar ekranda yalnız numaralar ve seçili adımın adı görünür.
- *Kontrol adımı:* üstte tek durum kutusu (hazır mı, ne eksik); altında adımların kartları, Golden Compact detay sayfasının alan görünümüyle; her kartta "Düzelt". Bir alan çalışmaya başlayınca Kontrol adımına ve onay sayfasına da eklenir; bu, o işin kabulüdür.
- *Yönetici alanı:* pozisyon seçilmeden "Pozisyon seçilince kendiliğinden gelir", pozisyonun yöneticisi yoksa "Bu pozisyonun yöneticisi yok".
- *Kaydetme:* her "İleri" ve adım değişimi, değişen alan varsa taslağı kaydeder (bugün yalnız 2. ve 4. adıma geçerken kaydediyor).
  Hatalı alan geçişi durdurmaz: yeni adım yine açılır, yazılanlar formda durur, uyarı sayfada kalır ve değer sonraki kayıtta yeniden gider. Bağlantı ya da sunucu hatasında ise bildirim çıkar, kişi adımda kalır, yazılanlar durur. Hiçbir alana dokunulmamış yeni form taslak açmaz.
- *Durum:* aynı ad ve renk listede, formda ve profilde görünür. "Onaya gönder" DL-4'te, onay sayfası DL-5'te, aktifleşme DL-6'da gelir; DL-10 bu düğmeleri koymaz.
- *Çizimin bağımsız gözden geçirilmesinden gelen kurallar (2026-12-27).* Hatalı alan varken "Taslağı kaydet" ile adım geçişi aynı sonucu söyler; biri "kaydedildi", öteki "kaydedilmedi" demez. Uyarı adım içeriğinin hemen üstünde durur, telefonda da görünür. Okunamayan tarih kutuda yazıldığı gibi kalır; değişiklikler atılınca ya da alan gizlenince hatası da kalkar. Dar ekranda hatalı adımın kutusunda işaret vardır. Telefonda "Geri" ve "İleri" yan yanadır. Profilde kapalı alan soluk çizilir (`opacity-50`), çalışan ama boş alandan ayrılır. Listede eşleşme yoksa "Sonuç bulunamadı" yazar; numarasız iptal edilmiş istekte "onayla verilir" yerine "—", profilinde "Çalışan numarası verilmedi" durur. Ekranda tek terim kullanılır: "işe giriş isteği" (bugünkü "işe alım isteği" yedi dilde değişir).
- *Çizim 8'den gelen ekran kuralları (2026-12-28).* Telefonda profil sekmeleri yan yana durur ve yana kayar (sahip kararı). Benzer kişi sorusu Kontrol adımının en üstünde kendi kartındadır; karar gerekiyorsa "Onaya gönder" kartı bunu söyler, düğme kapalıdır. İstek özeti sekmesizdir: solda bilgi kartları ve geçmiş, sağda işlemler, kayıt özeti ve kişiler; onay sayfasıyla aynı düzendir.
- *Ortak alan kartı.* Bir kez yazılır; bütün metin ve değerler dışarıdan gelir. Sade hâli (seçenek verilmeyince) başlık, tek sütun ve simge, ad, düz değer ve boş metinden oluşur; Çalışan bunu kullanır. Seçimlik ekler Toplantı ekranı (MOD-0357) içindir: başlık simgesi, kart açıklaması (`card-section-title`, `card-section-desc`), sağ üst yer (düğme ya da rozet), iki sütun (telefonda tek), tam genişlikte alan, değerin yanında soluk ek, web bağlantısı (soldan sağa, uzunsa satır kırar; yalnız `http` ve `https`), çok satırlı metin (`backbone-preview-description`; satır sonu korunur), boş alanı çizmeme. Çizilecek alanı kalmayan kart çizilmez. Kart düğme ya da işlem kuralı taşımaz; Toplantı'nın "İşlemler" kartı ayrı parçadır.
- *İşlem bildirimleri (2026-12-28).* Her işlem sonucunu ürünün ortak `showToast` parçasıyla bildirir; bugünkü yeri ve görünüşü değişmez. İşlem sayfa değiştiriyorsa bildirim gidilen sayfada çıkar: `BackboneShell.handOverToast(metin, tür)` yönlendirmeden hemen önce çağrılır, metin hazır cümledir. Çalışan'ın kendi aktarma parçası ya da anahtarı yoktur; DL-3'teki taslak iptali bu ortak yolu zaten kullanır.
  *Hatada pencere.* İşlem onay penceresinden başladıysa ve olmadıysa pencere açık, yazılan gerekçe yerinde kalır; genel hatanın bildirimi pencerenin üstünde görünür, düğme yeniden basılabilir. Bugün böyle değildir: ortak `showConfirm` yanıtı beklemeden kapanır, DL-3'teki iki iptal (formdaki ve istek özetindeki) hatada gerekçeyi kaybeder. Ortak pencereye "işlem bitene kadar açık kal" seçeneği gerekir (ortak dosya, ayrı izin); iki iptal bununla DL-10'da düzelir. Taslak silme de aynı pencereyi kullanır; o ve sonraki dilimler baştan böyle yazılır, silmenin pencere koşusu bu seçeneği bekler.
  *Hatanın yeri (sahip, 2026-12-29: "Okey, tamam").* Kişinin düzeltmesi gereken hata (gerekçe eksik ya da biçimi yanlış, kayıt bu arada değişti, kural tutmuyor) pencerenin içinde yazar; kişi düzeltene ya da pencereyi kapatana kadar kalır, bildirim çıkmaz. Genel hata (bağlantı, zaman aşımı, beklenmeyen sunucu hatası) ortak bildirimle 5 saniye görünür. İki durumda da pencere açık kalır, yazılanlar silinmez. Pencereden başlamayan işlemde düzeltilecek hata alanın yanında ya da sayfadaki uyarıdadır.
  Genel hatanın bildirimi "Yeniden deneyin." ile biter. 401 ve 403 bildirim değil, yetki görünümüdür. Alan hatası alanın altında, kalıcı durum (düzeltme istendi, onay bekliyor) sayfadaki uyarıda kalır. Bildirimde kişi adı, gerekçe ya da başka kişisel veri yazmaz. Bütün cümleler yedi dildedir.

  | İşlem | Olunca | Olmayınca | Dilim |
  |---|---|---|---|
  | Taslağı kaydet | Taslak kaydedildi. | Taslak kaydedilemedi. | DL-3 |
  | Adım geçişinde kaydetme | Bildirim yok; aynı cümle sayfa içi yazıdır | Taslak kaydedilemedi. (kişi adımda kalır) | DL-10 |
  | Benzer kişi kararı | Bugünkü cümle kalır | Bugünkü cümle kalır | DL-3 |
  | Taslağı sil | Taslak silindi. | Taslak silinemedi. | DL-3'ün ayrı parçası (AC-104) |
  | Taslağı iptal et (sahibi, süreç sahibi) | Taslak iptal edildi. | Taslak iptal edilemedi. | DL-3 |
  | Onaya gönder | Kayıt onaya gönderildi. | Onaya gönderilemedi. | DL-4 |
  | Geri çek | Kayıt geri çekildi. Yeniden taslak oldu. | Kayıt geri çekilemedi. | DL-4 |
  | Onayla | Kayıt onaylandı. Çalışan numarası verildi. | Kayıt onaylanamadı. | DL-5 |
  | Düzeltme iste | Düzeltme istendi. Kayıt girene döndü. | Düzeltme istenemedi. | DL-5 |
  | İşe girişi iptal et | İşe giriş iptal edildi. | İşe giriş iptal edilemedi. | DL-6 |
  | Görünümü kaydet; dışa aktar | Ortak listenin kendi bildirimi | Ortak listenin kendi bildirimi | — |
- *Ortak parçalar (2026-12-27).* Adım listesi ve salt okunur alan kartı yeni ortak parçadır; ilk kullanan yalnız Çalışan'dır, öteki ekranlar kendi işlerinde geçer. Alan kartının stili `backbone-preview-field`'dan gelir, sayfaya renk yazılmaz (ikon rengi BL-681).
  Profil sekmeleri `_TabCard`'a geçer. Geçici bilgi bildirimi `showToast` olur; alan hatası alanın yanında, kalıcı uyarı sayfada kalır. Geçmiş çizgisi ortak parçadır: Toplantılar kulesi yazar, Çalışan olayın adını, simgesini, rengini ve tarihini verir; kendi parçasını yazmaz. Seçim kutusu Golden Compact'taki kullanımı izler; ortak yardımcısı sonraki iştir. Satır içi ve sayfaya özel stil yoktur.
- *Canlıda gizli (sahip kararı, 2026-12-27; BL-679).* Çalışmayan alan canlıda kullanıcıya görünmez; özelliği bitince kendi yerinde açılır. Deneme ekranında kapalı görünür.
  Ayar: `FeatureFlags:ShowPendingEmployeeFields`, varsayılan `false`; ayar yoksa da gizlidir. Yalnız deneme kurulumu ortam değişkeniyle açar, `appsettings*.json` değişmez.
  Gizli alan sunucuda hiç çizilmez (CSS ile saklanmaz). Bütün alanları gizli olan kart, adım, profil bölümü ve "Hesap" sütunu da çizilmez; adımlar kalanlara göre numaralanır; adımın adı ve açıklaması gizli alanı anmaz, bu yüzden 3. adım canlıda "İletişim" diye görünür (ilk yayında canlıda dört adım: 1, 2, 3 ve 4. Kontrol). Gizli alan, kart ya da adımda zorunlu alan bulunamaz.
  Bir özellik bitince alanı bu ayardan çıkar; bu, o işin kabulüdür.

## Validation Rules

Taslak kaydında yalnız biçim ve uzunluk denetlenir, boş alan kabul edilir. Zorunluluk ve ilişki kuralları gönderimde ve karar anında
sunucuda uygulanır. Karar anında karar gününün tarihi kullanılır.

| Field | Required (gönderimde) | Format/Rule | DB-level | Pre-check |
|---|---|---|---|---|
| Şirket | Evet | Başvurulabilir şirket | — | MOD-0220 denetimi |
| Başlangıç tarihi | Evet | Gün; geçmiş olabilir (X4); bir yıldan eskiyse uyarı | — | — |
| Çalışan türü | Evet | `permanent`, `intern` (A-10) | — | — |
| Sistem kullanıcısı | Hayır | Aynı kiracıda, etkin, başka kişiye bağlı değil; tedarikçi ve platform hesabı değil | Ö-7'de iki yönde tekil | Ö-7 okuması |
| Ad, soyad | Evet | Kırpılır, en çok 100; en az bir harf; yalnız harf (her yazı), boşluk, nokta, kısa çizgi, kesme işareti (AC-106) | — | Benzer kişi |
| İkinci ad | Hayır | En çok 100; doluysa ad kuralı | — | — |
| Doğum tarihi | Evet | Bugünden önce; başlangıç gününde en az 15 yaş | Arama özeti dizini | Benzer kişi |
| İş e-postası | Evet; "İş e-postası yok" işaretliyse hayır (DL-12) | E-posta biçimi, en çok 256, küçük harfe çevrilir | Arama dizini | Benzer kişi, konu kişi |
| İş e-postası yok (DL-12) | Hayır | İşaretliyse iş e-postası boştur, kişisel e-posta ya da cep telefonundan en az biri zorunludur; hesap seçiliyse işaretlenemez; işaretliyken formda hesap seçilemez, önce işaretin kaldırılması istenir; işe alındıktan sonra profilden hesap bağlama serbesttir, işareti ve iş e-postasını değiştirmez | — | Konu kişi |
| Birim | Evet | Şirkete ait, başlangıçta açık, bitişi yazılmamış | — | MOD-0288 |
| Pozisyon | Evet | Birime ait, açık, bitişi yazılmamış, boş | Tekil kısmi (`IsOpen`) | MOD-0288 + istihdam |
| Sözleşme türü | Evet | `indefinite`, `fixed-term` (A-10) | — | — |
| Sözleşme bitişi | Yalnız belirli süreli | Başlangıçtan sonra olmalı, bugünden önce olamaz; süresizde gizli ve boş | — | — |
| Çalışma biçimi | Hayır | `full-time`, `part-time` (A-10) | — | — |
| Deneme süresi bitişi | Hayır | Başlangıçtan önce, belirli sürelide sözleşme bitişinden sonra olamaz; başlangıçtan altı aydan uzunsa uyarı | — | — |
| İlk işe giriş tarihi | Hayır | Doğumdan sonra olmalı, başlangıçtan sonra olamaz; boşsa başlangıç yazılır | — | — |
| Kişisel e-posta | Hayır | E-posta biçimi, en çok 256 | Arama özeti dizini | Benzer kişi |
| Cep telefonu | Hayır | En çok 32; rakam, boşluk, `+ - . ( )`; en az 7 rakam | — | — |
| Gerekçe (geri çevirme, geri çekme, iptal) | Evet | Kırpılır, 3–500 karakter | — | — |

- **Biçim ve ilişki (AC-106).** Ad, telefon, e-posta ve tarih aralığı (1900–2100) biçimdir: hatalıysa taslak kaydı 400 alır. Yaş ve tarihler arası kurallar ilişkidir: taslak kaydedilir, form denetimi hatayı alanıyla döndürür, gönderim ve karar reddeder. Ad kuralı yalnız kullanıcının yazdığı ada uygulanır; eşleşen kayıttan kopyalanan ada uygulanmaz.
  Kayıttan gelen ve kullanıcının göremediği doğum tarihine dayanan ilişki denetiminin sonucu o kullanıcıya hiçbir yoldan (form denetimi, gönderim ya da karar yanıtı) dönmez. Bu denetim onun "hazır" bilgisini ve gönderimini de etkilemez. Onay sayfasında tarihi görme izni olan hatayı görür. Karar anında kural tutmuyorsa kayıt "Doğum tarihini görebilen biri kontrol etmeli" nedeniyle taslağa döner; hangi kural olduğu yazılmaz. *Bilinen sınır:* bu dönüş bir onay turu harcatır. İzni olmayana, sonuçtan bağımsız olarak hep aynı cümle yazılır: "Doğum tarihine bağlı kurallar gösterilmiyor."
  *Uyarı* hata değildir: form denetimi ayrı bir listede döndürür, kaydı ve gönderimi durdurmaz. 15 yaş, bir yıl ve altı ay sınırları öneridir; yasal karşılıkları ölçülmedi. Yaş, doğum günü tamamlanan yıldır; 29 Şubat doğumlu, artık olmayan yılda 1 Mart'ta yaş alır.
- **Benzer kişi (K14):** aynı iş ya da kişisel e-posta; **ya da** aynı doğum tarihi ile büyük-küçük harf ve Türkçe karakter farkı
  gözetilmeden aynı ad-soyad. Çalışanlarda ve açık isteklerde aranır; dizinde yalnız ada bakılır ve servis kimliğiyle sorulur
  (kullanıcıya dizin arama izni verilmez). Form, gönderim ve karar anında çalışır. **İsteğin kendi açtığı kişi (`AppliedPersonId`) dizin aramasında
  aday sayılmaz**; o kişi bu arada başka bir çalışana ya da açık isteğe bağlandıysa ve başka isteğin açtığı her kişi adaydır.
- **Aday varsa karar zorunludur:** "Aynı kişi, eski kaydı kullan" ad ve doğum tarihini kilitler, eski numarayı korur; "Farklı kişi"
  onaylayıcıya gösterilir. Karardan sonra yeni aday çıkarsa karar yeniden istenir.
- **Aday zaten çalışıyorsa (AC-107).** Bekleyen ya da aktif istihdamı veya başka bir açık isteği olan aday seçilebilir; karar "Aynı kişi, zaten çalışıyor" (açık istekte "Aynı kişi, açık isteği var"; çizimde ayrı gösterilmez, yerleşimi aynıdır) olur. Ad ve doğum tarihi kopyalanmaz, taslak o kişiye bağlanmaz, kişi başına tek açık istek dizini etkilenmez.
  Aday bulunduğu, bilgilerin yazıldığı ilk adımda da söylenir (ad, doğum tarihi ya da e-posta kaydedilince denetlenir) ve adım listesinde "Karar gerekli" yazar; karar yine Kontrol'de verilir. Arama yapılamazsa ilk adımda uyarı çizilmez, Kontrol bunu söyler.
  Karar "Aynı kişi"den "Farklı kişi"ye dönünce kullanıcının önce yazdığı ad geri gelir (AC-111).
  Doğum tarihi de kullanıcının önce yazdığına döner (yazmadıysa boşalır) ve kişi bağı kalkar. Tarih yalnız kayıttan kopyalanıp üstüne yazıldığında saklanır ve geri yazılır; aday yalnız dizindeyse kopyalanmaz, kullanıcının o anki tarihi olduğu gibi kalır. "Aynı kişi"den "zaten çalışıyor" ya da "açık isteği var" kararına geçişte de üçü böyledir.
  İşaretlenip kaydedilmemiş karar varken form gönderimi açmaz ve kararın kaydedilmesini ister; işaret adım değişince kaybolmaz, sayfadan çıkarken sorulur.
  Bu kararla gönderim 409 alır; form taslağı silmeyi (gönderilmişse ya da silme henüz yoksa iptali) ya da kararı değiştirmeyi söyler. Kişinin açık işi biterse karar düşer ve yeniden istenir. "Farklı kişi" seçeneği kalır.
- **Kararda bakılan kayıtlar (AC-109).** "Aynı kişi"de seçilen, "Farklı kişi"de kararda görülmüş bütün adayların adı, numarası ve durumu istek özetinde ve onay sayfasında yazar. Eşleşme nedeni, doğum tarihi ve e-posta yazmaz. Okunamayan aday sessizce atlanmaz, "Okunamadı" yazar.
  Aday yalnız dizindeyse sonradan okunamaz; karar anındaki adı, varsa numarası ve durumu taslakta saklanır ve oradan gösterilir. Çalışan kaydı olan aday saklanmaz, güncel kayıttan okunur.
- **Aday yalnız dizindeyse** (çalışan kaydı yok, çoğunlukla pasif kişi) dizinde doğum tarihi ve numara yoktur: "Aynı kişi" **yalnız adı** kilitler, girilen doğum tarihi kalır ve
  düzeltilebilir, numara yeni alınır; onayda dizindeki aynı kişi etkinleşir.
- **Aday için dönen en az bilgi:** ad soyad, çalışan no, birim, durum ve eşleşme nedeni ("aynı e-posta", "aynı ad ve doğum tarihi", "aynı ad, yalnız dizinde"). Doğum tarihi,
  e-posta ve telefon dönmez. Kilitlenen doğum tarihi, kullanıcı aynı tarihi yazmadıysa ve `view_sensitive` yoksa "kayıtta var" diye gösterilir.
- **Konu kişi (K5):** isteğin kişisine bağlı hesap **ya da** istekte seçilen hesap (`RequestedAccountUserId`) **ya da** iş e-postası aynı olan hesap; biri
  tutarsa kullanıcı konu kişidir. İş e-postası olmayan kayıtta kişisel e-posta da karşılaştırılır (DL-12, AC-115). Konu kişi gönderemez, aday olamaz, onaylayamaz, iptal edemez, taslağı silemez ve kendi hesabını bağlayamaz (403). Bağ ve seçilen
  hesap DL-8 ile gelir; o güne dek yalnız e-postaya bakılır.
- **Adayın hesap e-postası okunamıyor:** kimlik servisi yanıt vermezse gönderme 503 ile durur: taslak değişmez; niyet, numara ve motor çağrısı yoktur, başarısız deneme denetime yazılır. Servis yanıt verir ama aday eksik ya da e-postasız dönerse o kişi aday sayılmaz. Kimse kalmazsa 409 `HCM_NO_APPROVER`. Kural adaylığı yalnız daraltır; kimseye izin vermez.
  **Karar anı (DL-5):** servis yanıt verir ama karar veren yanıtta eksikse ya da e-postasızsa konu kişi denetimi yapılamaz: **onaylama** 403 alır, neden yazar, istek beklemeyi sürdürür. Geri çevirme her zaman çalışır. Onay motorda zaten verilmişse istek nedeniyle taslağa döner, çalışan oluşmaz. Servis hiç yanıt vermezse Runtime Constraints 6 geçerlidir: istek bekler, yeniden denenir.
- **Hesap arama (DL-8).** Ad ve soyadla aranır, en az üç harf ister (Çince ad: A-22), ada göre ilk 20 sonuç döner, fazlası varsa ekran söyler; tek sonuçta bile kendiliğinden seçilmez. Tedarikçi, platform, kapalı ve bağlı hesaplar çıkmaz. Sonuçta ad soyad ve hesabın e-postası görünür; rol, son giriş, telefon ve kişi kimliği dönmez.
  Davet edilmiş ama henüz giriş yapmamış hesap da seçilebilir. Onay sayfası bağlanacak hesabın adını ve e-postasını yazar; seçilmediyse "Seçilmedi" yazar. Hesap seçimi benzer kişi kararından ayrıdır, karar değişince değişmez.
- **Tek açık iş (K7):** kişinin aynı anda bir bekleyen ya da aktif istihdamı ve bir açık isteği olur; ikisi de tekil dizinle korunur.
- **Boş pozisyon (K9):** o tarihte ve sonrasında başka istihdam yoksa ve dizinde başkasının elle birincil ataması yoksa boştur. Elle atanan
  hesabın e-postası taslaktaki iş e-postasıyla aynıysa pozisyon boş sayılır ve bu onaylayıcıya yazılır.
- **Yönetici (K13):** pozisyon zincirinde yukarı doğru ilk aktif çalışan; hesaplanır, saklanmaz.

## Failure Path to Verify

- **Eksik zorunlu alan** — 400, eksik alan listesi; taslak `Draft` kalır, veri kaybolmaz.
- **Dolu pozisyon** — ön denetimde 409 ve pozisyondaki çalışanın adı (yalnız kiracı geneli izni olana); yarışta tekil dizin ikinciyi reddeder.
- **Aynı kişinin açık isteği ya da istihdamı** — 409; var olan kayıt gösterilir, taslak ona bağlanmaz (X1; DL-11'den sonra karar kuralı AC-107'dir).
- **Onaylayıcı adayı yok** — 409 `HCM_NO_APPROVER`; istek gönderilmez, gönderene neden yazılır (X3).
- **Kendi isteğini onaylama, konu kişi olma, onay izni olmama** — 403; onay düğmesi yerine neden metni.
- **Karar anında kural tutmuyor** — onay işletilmez; istek taslağa döner, neden geçmişe yazılır (X16).
- **Şifreli alan çözülemiyor** (özeti duran, metni silinmiş alan dahil) — 500 `HCM_PROTECTED_FIELD_UNREADABLE`; alan boş gösterilmez, kayıt değişmez. İptal, geri çekme ve geri çevirme çalışır. Karar işletilirken değer bozuksa istek nedeniyle taslağa döner; anahtar sürümü ayarda yoksa bekler.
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
| `mod0251.employee.view` | Profil (Genel, İş ve sözleşme; DL-10'dan sonra Kişisel, İş ve sözleşme) ve istek özeti |
| `mod0251.employee.view_sensitive` | Profilde doğum tarihi ve İletişim sekmesi (DL-10'dan sonra Kişisel sekmesindeki iletişim kartı; MOD-0314 gelene dek geçici kural, A-13) |
| `mod0251.employee.view_status_history` | Çalışan ve istek geçmişi (gerekçeler dahil); `view_sensitive` yoksa doğum tarihi ve iletişim değerleri gizlenir |
| `mod0251.employee.create_draft` | Taslak açma, kendi taslağını düzenleme, iptal ve silme (A-21), benzer kişi kararı |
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
- Dizin ya da şirket izni eksik kullanıcıya ekran "Görme yetkiniz yok" yazar; boş seçim listesi göstermez (AC-57). Kural bütün ekranlarda DL-10 ile ölçülür ("Eksik iznin yazımı", aşağıda; AC-98).
- **Şirket arama ve doğrulama adresleri (web):** `e.create_draft` ister (AC-113); `mdm.legal-entities.read` iznini şirket servisi ayrıca denetler. Kural DL-11 ile gelir. Listedeki şirket süzgeci bu adresleri kullanmaz.
- **Listede şirket ve izin:** süzgecin seçenekleri kullanıcının görebildiği **bütün** listede bulunan şirketlerdir; seçili süzgece ve sayfaya göre değişmez. Kimlikleri ve adları HCM'in liste yanıtında döner; adları HCM, kullanıcının JWT'siyle şirket servisinden okur, bu yüzden formun iki şirket adresi ve yeni uç gerekmez. Şirket servisi yanıtsızsa süzgeç çizilmez, liste açılır. `mdm.legal-entities.read` yoksa liste yine açılır, yanıtta şirket kimliği bulunmaz, elle gönderilen şirket süzgeci 403 alır, süzgeç çizilmez, sütunda "Görme yetkiniz yok" yazar; iznin adı ve kodu yazılmaz.
- **Menü (Ö-9, AC-100):** Bağı yalnız `read-tenant-wide` taşıyan görür. Yalnız `create_draft`, `search` ya da `view` taşıyan görmez; sayfa ona zaten kapalıdır. **Bilinen sınır:** menü tek izne bakar. `read-tenant-wide` taşıyıp `search` taşımayan kişi bağı görür, sayfada yetkisiz görünümü alır. Paketteki üç İK rolü iki izni de taşır.
- **Adaylık dört izin ister:** `e.approve`, `e.read-tenant-wide` ve motorun iki izni. `read-tenant-wide` hiçbir role kendiliğinden
  gitmediği için hazır roller, biri bilerek vermedikçe aday olmaz ve listeyi göremez (A-14).
- **Kullanıma alma notu:** bu tablo rol yönetiminden verilmeden liste boş, form kapalıdır; canlı kontrolden önce verilir. Aynı anda gerekenler: kiracının kayıt
  kodu grup öneki (yoksa her gönderim döner), dört servis çiftinin kiracı hakkı, motorun izin listesindeki İK girdisi, HCM'in AuthService adresi ve iç anahtarı.

### Eksik iznin yazımı (DL-10, AC-98)

Form, liste, profil ve istek özeti, okunamayan alanın yerinde aynı sözü kullanır: "Görme yetkiniz yok". Formda ve süzgeçte ardından "Yöneticinizden yetki isteyin." gelir. Şirket izni yoksa şirket süzgeci hiç çizilmez, bu yüzden orada söz de yazmaz (AC-108). İznin adı ve kodu hiçbir ekranda, ekrandaki iletide ya da ipucunda görünmez (`unauthorized-surface-standard` §5). Form denetiminin yanıtındaki izin alanı makine içindir ve değişmez; ekran onu göstermez. Gizli kişisel alanlardaki söz çizimdeki gibi kalır: "Gizli: görme yetkiniz yok".

Hangi alanın hangi izni istediği yalnız yönetici belgesinde durur (`docs/guides/operations/post-deploy-steps.md`, HCM bölümü):

| İzin | Alan | Nerede |
|---|---|---|
| `mdm.legal-entities.read` | Şirket | Form, liste, profil, istek özeti |
| `platform.organization-units.read` | Birim | Form, liste ve birim süzgeci, profil, istek özeti |
| `platform.positions.read` | Pozisyon | Form, liste, profil, istek özeti |
| `platform.position-assignments.read` | Pozisyon ataması | Form (pozisyon alanı ve denetim listesi) |

**Dil kaynağı:** İki cümle birden çok sayfada kullanıldığı için, `SharedResource`'ta karşılığı yoksa yedi dilde oraya eklenir (`localization-standard` §3). Sayfalar bunları kendi L10n köprüsünden alır. `UnitFilterForbidden` metnindeki izin kodu çıkar.

**Sınır (UAS-001):** Sayfayı açma yetkisi olmayan kişiye sayfa iskeleti gösterilmez; yalnız ortak yetkisiz görünümü çıkar. Yukarıdaki kural yalnız sayfayı açabilen, ama sayfanın içindeki bir kaynağı okuyamayan kişi içindir.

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
| `DELETE /drafts/{id}` | Hiç gönderilmemiş taslağı sahibinin silmesi (yumuşak silme). Konu kişi 403, okunamayan taslak 409 alır | Yeni |
| `POST /drafts/{id}/cancel-any` | Süreç sahibinin iptali (`cancel-any-draft`); aynı komut: taslak (DL-3), motorda açık görevi olmayan takılı istek (DL-4) | Yeni |
| `POST /drafts/{id}/submit` | Gönderme | Değişecek (DL-1 komutu çağırır, yanıt 409 kalır; DL-4 açar) |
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
- [ ] AC-4 (zorunlu) — [DL-1] Verildi: doğum tarihi, e-posta, telefon ve gerekçe taşıyan komutlar. Yapıldı: başarı ve ret yolları koşar. Beklenen: merkezi denetim kaydında ve günlükte bu değerlerin hiçbiri yoktur; olay adı vardır. Denetim satırı işlemi yapanı taşır: kullanıcı komutunda kullanıcının kimliği, sistem komutunda sistem aktörü; ad yazılmaz.
- [ ] AC-5 (zorunlu) — [DL-1] Verildi: aynı yineleme anahtarlı iki eşzamanlı istek. Yapıldı: taslak açılır. Beklenen: tek kayıt; ikinci çağrı aynı kimliği alır; tek geçmiş ve tek denetim satırı vardır.
- [ ] AC-6 (zorunlu) — [DL-1] Verildi: A'nın taslağı. Yapıldı: aynı kiracıdan, taslak açma izni olan B tam taslağı okumak ve düzenlemek ister. Beklenen: reddedilir (DL-2'nin özet ucu bunu değiştirmez), kayıt değişmez; A kendi taslağını doğum tarihiyle birlikte geri okur.
- [ ] AC-7 (zorunlu) — [DL-1] Verildi: 31 gün önce açılmış taslak. Yapıldı: sahibi açar. Beklenen: taslak düzenlenebilir; süre dolumu yoktur.
- [ ] AC-8 (zorunlu) — [DL-1] Verildi: her taslak değişikliği. Yapıldı: kaydedilir. Beklenen: geçmişe eski ve yeni değerle bir satır eklenir; geçmiş satırını değiştiren ya da silen kod yolu yoktur; tek istisna anahtar yenilemesidir, o da değeri değil yalnız şifresini yeniler (AC-88).
- [ ] AC-9 (zorunlu) — [DL-1] Verildi: yayımlanan uç listesi. Yapıldı: taranır. Beklenen: her iş ucu izin ister; tek istisna gerekçeli `[LoginOnly]` listesidir ve DL-9'a dek boştur; `workflow-decisions` ve deneme verisi uçları hiçbir ortamda yoktur; eski form adresi 404, listede yeni kayıt düğmesi yoktur.
- [ ] AC-10 (zorunlu) — [DL-1] Verildi: 200 dönen ama "pasif", "bulunamadı" ya da bozuk gövdeli dış yanıt. Yapıldı: referans denetlenir. Beklenen: "geçerli" sayılmaz.
- [ ] AC-11 (zorunlu) — [DL-2] Verildi: iki birimde iki çalışan; yalnız `search` ve `view` taşıyan kullanıcı. Yapıldı: liste ve profil istenir. Beklenen: liste boş, profil 404; kiracı geneli izin eklenince ikisi de görünür.
- [ ] AC-12 (zorunlu) — [DL-2] Verildi: çalışanlar ve açık istekler. Yapıldı: hazır görünüm, süzgeç, arama, sıralama ve ikinci sayfa kullanılır. Beklenen: sonuç sunucudan, toplam sayı doğru; çalışan başına bir satır, açık istek başına bir satır.
- [ ] AC-13 (zorunlu) — [DL-2] Verildi: izinsiz kullanıcı. Yapıldı: liste ve profil adresi açılır. Beklenen: kabuk içinde 403 açıklaması; başlık, tablo ve düğme çizilmez, yönlendirme yok. Form adresi bu dilimde kapalıdır, DL-3'te ölçülür (AC-67).
- [ ] AC-14 (zorunlu) — [DL-2] Verildi: `view` olan, `view_sensitive` olmayan kullanıcı. Yapıldı: profil açılır. Beklenen: doğum tarihi, kişisel e-posta ve cep telefonu yanıt gövdesinde de, geçmiş satırlarında da yoktur; Genel (DL-10'dan sonra Kişisel) ve İş ve sözleşme görünür. Ayrı koşuda kaydın şifreli alanı bozuktur: bu kullanıcıda profil yine açılır; `view_sensitive` taşıyan kullanıcı hata iletisi görür, boş alan görmez.
- [ ] AC-15 (zorunlu) — [DL-2] Verildi: çalışan listesi. Yapıldı: araç çubuğu ve sunucu uçları incelenir. Beklenen: dışa aktarma girdisi ve içe aktarma yok; dışa aktarma ucu yok.
- [ ] AC-16 (zorunlu) — [DL-2] Verildi: profil. Yapıldı: başlık ve sekmeler okunur. Beklenen: kişi kimliği, sürüm ve etiket gibi teknik değer görünmez; yönetici K13'e göre bulunur, yoksa "yöneticisi yok" yazar.
- [ ] AC-17 (zorunlu) — [DL-2] Verildi: yeni alanları olmayan eski bir çalışan kaydı. Yapıldı: listelenir ve açılır. Beklenen: hata yok; eksik alan boş görünür.
- [ ] AC-18 (zorunlu) — [DL-3] Verildi: boş form. Yapıldı: son adıma doğrudan tıklanır. Beklenen: adım açılır; eksikler bağlantıyla listelenir; gönderme kapalı, taslağı kaydetme açıktır.
- [ ] AC-19 (zorunlu) — [DL-3] Verildi: üç zorunlu alan dolu. Yapıldı: sayaç okunur, sözleşme "belirli süreli" yapılır. Beklenen: önce 3 / 10, sonra 4 / 11; "süresiz"e dönünce 4 / 10 ve bitiş alanı boşalır.
- [ ] AC-20 (zorunlu) — [DL-3] Verildi: kaydedilmiş yarım taslak. Yapıldı: tarayıcı kapatılıp taslak yeniden açılır. Beklenen: bütün alanlar aynı değerle gelir.
- [ ] AC-21 (zorunlu) — [DL-3] Verildi: `IŞIK ÖZGÜR` adlı çalışan. Yapıldı: `ışık özgür` ve aynı doğum tarihi girilir; ayrıca farklı ad ve aynı iş e-postası girilir. Üçüncü koşuda ad yalnız dizinde, pasif bir kişidedir. Beklenen: üçünde de aday çıkar ve kullanıcıda dizin arama izni yoktur; dizin araması yanıt vermezse taslak kaydedilir, gönderme kapalı kalır; karar verilmeden gönderme kapalıdır.
- [ ] AC-22 (zorunlu) — [DL-3] Verildi: aday listesi. Yapıldı: "Aynı kişi" seçilir. Beklenen: ad ve doğum tarihi kilitlenir; açık isteği ya da istihdamı olan aday bağlanmaz (DL-11'e dek seçilemez; sonra AC-107 geçerlidir); yanıtta adayın doğum tarihi, e-postası ve telefonu yoktur. Ayrı koşuda aday yalnız dizinde, pasiftir: neden "aynı ad, yalnız dizinde" yazar, yalnız ad kilitlenir, girilen doğum tarihi kalır ve düzeltilebilir.
- [ ] AC-23 (zorunlu) — [DL-3] Verildi: seçili birim ve başlangıç tarihi. Yapıldı: pozisyon listesi açılır. Beklenen: yalnız o birimin boş ve açık pozisyonları vardır; seçince yönetici salt okunur dolar.
- [ ] AC-24 (zorunlu) — [DL-3] Verildi: başkasının taslağı. Yapıldı: istek özetinden ve doğrudan uçtan iptal istenir. Beklenen: `cancel-any-draft` izni olmayan reddedilir; izni olan nedenle iptal eder; nedensiz iptal 400; `cancel-any-draft` olup kiracı geneli izni olmayan 404 alır ve taslak değişmez.
- [ ] AC-25 (zorunlu) — [DL-3] Verildi: yedi dil. Yapıldı: form ve liste açılır. Beklenen: eksik anahtar ve yazılı kalmış metin yok; Arapçada adım çizelgesi ve sayaç doğru yönde.
- [ ] AC-26 (zorunlu) — [DL-10] Verildi: eksik alanı olan adım. Yapıldı: form açılır. Beklenen: adım etiketinde dolan / toplam, hatalı alanı olan adımda hata sayısı yazar; ortak sayacı kullanan öteki formların görünümü değişmez.
- [ ] AC-27 (zorunlu) — [DL-4] Verildi: eksiksiz taslak ve iki aday. Yapıldı: iki kez hızlı gönderilir. Beklenen: tek onay işi, tek ayrılmış numara; istek kilitlenir, "Onay bekliyor" olur: **güncel `If-Match` ve yeni yineleme anahtarıyla** gelen `PATCH` ve benzer kişi kararı 409 alır, taslak ve geçmiş değişmez; aynı koşu `Submitting` ve `Withdrawing` durumlarında yinelenir. Ayrı koşuda gönderme, `PATCH`'in okuması ile yazması arasına girer: `PATCH` 409 alır. Ayrı depo testinde kayıt sırayla `Submitting`, `PendingApproval` ve `Withdrawing` durumunda ve sürümü N iken düzenleme ve karar güncellemesi beklenen sürüm N ile çağrılır: hiçbir belge değişmez; gönderen ve kiracı geneli izni olmayan Admin adaylar arasında değildir.
- [ ] AC-28 (zorunlu) — [DL-4] Verildi: tek onaylayıcı gönderenin kendisi; ayrıca iş e-postası gönderenin hesap e-postasıyla aynı taslak. Yapıldı: gönderilir. Beklenen: ikisi de gönderilmez, neden yazar.
- [ ] AC-29 (zorunlu) — [DL-4] Verildi: şirkete ait olmayan birim, bitişi yazılmış pozisyon ve dolu pozisyon. Yapıldı: her biri gönderilir; ayrı koşuda form denetimi uygun sonuç verdikten sonra birim ya da pozisyon uygun olmayanla değiştirilir ve gönderilir. Beklenen: hepsinde 409 ve düzeltilecek alan; önceki uygun sonuç kullanılmaz, motorda iş açılmaz.
- [ ] AC-30 (zorunlu) — [DL-4] Verildi: onay bekleyen istek. Yapıldı: sahibi nedenle geri çeker. Beklenen: istek taslak olur, motordaki iş kapanır, neden geçmiştedir; yeniden gönderim yeni iş açar ve aynı numarayı korur.
- [ ] AC-31 (zorunlu) — [DL-4] Verildi: motor işi açtı, HCM kesinleştiremeden durdu. Yapıldı: önce düğmeyle, ayrı koşuda arka plan işiyle sürdürülür. Beklenen: bu arada taslak düzenlenemez; aynı iş bulunur, ikincisi açılmaz, istek "Onay bekliyor" olur ve ayrılmış numara iki koşuda da **dolu ve aynıdır**. Motor 409 "tamamlanmadı" derken istek bekler, süre aşımında uyarı çıkar; 404'e dönünce taslak olur. Sonradan açılan iş, sahibi taslağı iptal edince motorda kapanır. Niyetin ve kesinleşmenin birer denetim satırı vardır; yineleme ikinci satır yazmaz, arka plan satırının aktörü sistemdir.
- [ ] AC-32 (zorunlu) — [DL-4] Verildi: gönderilmiş istek. Yapıldı: motorun örnek, görev ve geçiş kayıtları okunur. Beklenen: ad, e-posta, doğum tarihi ve serbest metin yoktur.
- [ ] AC-33 (zorunlu) — [DL-5] Verildi: aday onaylayıcı. Yapıldı: onay sayfası açılır. Beklenen: başlıkta çalışanın adı; durum, başlangıç, şirket, birim ve pozisyon, yönetici, sözleşme, iş e-postası, benzer kişi kararı ve bakılan kayıtlar (AC-109), kaydı giren ve varsa "pozisyonda kendi elle ataması var" görünür (sistem kullanıcısı DL-8 ile gelir); Onayla penceresi kişiyi, pozisyonu, birimi, şirketi ve başlangıç günüyle onaylayınca ne olacağını yazar, küçük ekranda kaydırma gerektirmez, görünümü ortak pencere görünümüdür (`DitenDialogAppearance`); telefonda bilgiler düğmelerden önce gelir; "onaydan sonra iş bilgisi ekrandan değişmez" uyarısı vardır; izinsiz kullanıcı kabuk içinde 403 açıklaması görür.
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
- [ ] AC-57 (zorunlu) — [DL-3] Verildi: dizin ya da şirket okuma izni olmayan İK kullanıcısı. Yapıldı: form açılır. Beklenen: ekran alanın görülemediğini söyler; boş liste ya da sonsuz bekleme yoktur (sözü AC-98 ölçer).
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
- [ ] AC-75 (zorunlu) — [DL-8] Verildi: profilden hesap bağlama; bağ kuruldu, HCM kesinleştiremeden durdu. Ayrı koşuda onay sırasında bağ kuruldu, HCM işlemi kalıcı reddedildi; üçüncüsünde bağ onaydan önce zaten vardı. Yapıldı: arka plan işi sürdürür. Beklenen: ilkinde bağ tektir, bir geçmiş satırı ile istek ve sonuç denetim satırları vardır, süren işte kullanıcı kimliği kalmaz; ikincisinde bağ çözülür; üçüncüsünde bağa dokunulmaz. İkincinin iki ek koşusunda çözme 404 döner: `ACCOUNT_NOT_FOUND` koduyla iş tamamlanır; başka 404'te iş açık kalır ve sağlık denetimi uyarır. Ayrı koşuda ilk bağlama isteği zaman aşımına uğrar, yinelemesi kesin ret alır: HCM anahtarı kapatır, sonradan ulaşan ilk istek bağ kurmaz.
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
- [ ] AC-87 (zorunlu) — [DL-1] Verildi: iki kiracıda aynı doğum tarihi ve kişisel e-posta. Yapıldı: ham belgelerdeki özetler okunur. Beklenen: aynı kiracıda eşit, iki kiracı arasında farklıdır; ` Kisi@Example.com ` ile `kisi@example.com` aynı özeti verir; özet, kiracısız ya da şifreleme anahtarıyla hesaplanan değere eşit değildir; özet dizinleri vardır, `DateOfBirth` dizini yoktur.
- [ ] AC-88 (zorunlu) — [DL-1] Verildi: `k1` ile yazılmış taslak, silinmiş taslak, çalışan ve geçmiş. Yapıldı: `k2` eklenip güncel yapılır; yenileme işi yarıda durdurulup sürdürülür; ayrı koşuda aynı anda sahibi taslağı düzenler. Beklenen: iş bitmeden eski kayıt okunur ve özet aramasında bulunur; iş bitince ham belgelerin hepsi `k2` taşır, özetler yenilenmiştir, değerler ve `Version` aynıdır; sahibin düzenlemesi kaybolmaz. Bir kaydın değeri bozuksa iş onu atlar, ötekileri bitirir, kaydın kimliğiyle uyarır. `RenewalEnabled` kapalıyken hiçbir kayıt yenilenmez. `k1` erken çıkarılırsa servis açılmaz, sayı sıfırken açılır. Kapalıyken açılışta tek `Warning` satırı koleksiyon başına eski sürümlü kayıt sayısını verir (silinmiş, geçmiş ve yalnız özet sürümü eski olan kayıt dahil); eski kayıt yoksa ya da ayar açıksa bu uyarı yoktur. İş bitince koleksiyon başına tek `Information` satırı sıfır yazar; bozuk kayıt atlandıysa sayı sıfırdan büyüktür. Parti başına tek denetim satırı ve aynı `CorrelationId`'li tek yapısal günlük satırı vardır; iki partinin `CorrelationId`'si farklıdır; denetim satırının `EntityId`'si, yeni anahtar sürümünün `EmployeeProtectionKeyCheck` kaydının kimliğidir (şifreleme yenilendiyse şifreleme, yalnız özet yenilendiyse özet anahtarınınki); günlük satırı koleksiyonu, kayıt sayısını, eski ve yeni anahtar sürümünü taşır; ikisi de kişi verisi taşımaz.
- [ ] AC-89 (zorunlu) — [DL-1] Verildi: ham belge olarak yazılmış, doğum tarihi açık ve dolu eski çalışan; ayrı koşularda kişisel e-posta ya da telefon doludur ve üçü de boştur. Yapıldı: servis başlatılır; `count-legacy.json` sorgusu koşar. Beklenen: dolu olanlarda servis açılmaz, günlükte yalnız koleksiyon ve sayı yazar, belge değişmez; boş olanda açılır. Sayım bilinen sayıları verir, serbest sözlüğü dolu eski taslağı da sayar; çıktıda yalnız sayı vardır, veritabanı değişmez. Canlıda koşulacak dosya budur.
- [ ] AC-90 (zorunlu) — [DL-3] Verildi: şifreli kayıtlar: kişisel e-postası, girilen iş e-postasıyla aynı olan çalışan; iş e-postası, girilen kişisel e-postayla aynı olan açık istek; aynı doğum tarihli ve adlı, `k1` özetli çalışan (güncel sürüm `k2`). Yapıldı: benzer kişi denetimi koşar ve Mongo'ya giden komutlar yakalanır. Beklenen: üçü de aday çıkar; aynı doğum günlü ama başka adlı kişi ve başka kiracıdaki aynı kişi çıkmaz; komutlarda doğum tarihi ve kişisel e-posta açık geçmez (`WorkEmail` araması dışında). Ayrı koşuda "Aynı kişi" seçilir: taslaktaki doğum tarihi çalışanınkine eşittir, şifreli metni farklıdır ve sahibi onu geri okur. Başka koşuda taslağın şifreli alanı bozuktur: form iletiyi gösterir; "Listeye Dön" dışında tek düğme iptaldir, iptal tamamlanır. Ayrı koşuda aday çalışanın doğum tarihi şifreli metni silinmiş, özeti duruyordur ve "Aynı kişi" seçilir: yanıt 500 `HCM_PROTECTED_FIELD_UNREADABLE`'dır; taslak, sürüm ve geçmiş değişmez.
- [ ] AC-91 (zorunlu) — [DL-5] Verildi: onaylanmış istek; ayrı koşularda taslağın şifreli değeri bozuk ya da anahtar sürümü ayarda yok. Yapıldı: karar işletilir; ayrıca bozuk değerli bekleyen istek geri çekilir ve geri çevrilir. Beklenen: ilkinde çalışanın ham belgesinde üç alan şifrelidir, çalışan kimliğine bağlıdır, taslaktaki şifreli metinle aynı değildir ve doğru okunur; ikincisinde çalışan ve kişi oluşmaz, istek `HCM_PROTECTED_FIELD_UNREADABLE` nedeniyle bir kez taslağa döner; üçüncüsünde istek bekler, uyarı aynı nedeni gösterir, sürüm geri gelince bir kez işletilir. Geri çekme ve geri çevirme tamamlanır.
- [ ] AC-92 (zorunlu) — [DL-2] Verildi: `view`, `view_sensitive`, `view_status_history` ve kiracı geneli izin taşıyan kullanıcı; şifreli çalışan, istek ve ikisinin geçmişi. Yapıldı: ham belge AC-85'teki her bozmayla ayrı koşularda bozulur; profil, çalışan geçmişi, istek özeti ve istek geçmişi uçları çağrılır. Beklenen: bozuk alanı açan her uç 500 `HCM_PROTECTED_FIELD_UNREADABLE` verir; değer, kısmi yanıt ve boş alan dönmez. Çalışan ve çalışan geçmişinde yanıtta yalnız kod vardır; istek özeti ve istek geçmişinde koddan başka yalnız `RequestStatus` ve `ETag` bulunabilir. Ham belge değişmez; günlükte değer ve anahtar yoktur.
- [ ] AC-93 (zorunlu) — [DL-2] Verildi: ad ve e-posta içeren arama sorgusu; adlardan biri kesme işaretlidir (`O'Brien`). Yapıldı: liste sayfasının ürettiği sorgu web vekiline gider; ayrı koşularda servis 500 döner, bağlantı kurulamaz ve süre aşılır; web uygulamasının kendi `Program`'ı açılır, bütün günlük kategorileri, kapsamlar ve özel durum metni `Information` düzeyinde yakalanır. Beklenen: üç koşuda da vekilin kendi satırında yöntem, yol ve hata türü (500'de durum kodu) vardır; hiçbir kategoride sorgu dizesi, ad, adın bir parçası ya da e-posta yoktur.
- [ ] AC-94 (zorunlu) — [DL-3] Verildi: iptal edilmiş taslak. Yapıldı: sahibi güncel `If-Match` ve yeni yineleme anahtarıyla `PATCH` ve benzer kişi kararı gönderir; ayrı koşuda iptal, her iki isteğin okuması ile yazması arasına girer. Beklenen: hepsi 409 (`HCM_CONFLICT`) alır; taslak, sürüm ve geçmiş iptalin bıraktığı gibidir. Ayrı depo testinde kayıt `Cancelled` ve sürümü N iken düzenleme ve karar güncellemesi beklenen sürüm N ile çağrılır: hiçbir belge değişmez. `Draft` durumundaki taslakta aynı iki istek kabul edilir.
- [ ] AC-95 (zorunlu) — [DL-2] Verildi: `k1` ile yazılmış, üç hassas alanı dolu taslaklar ve çalışanlar. Ham belgede, ayrı kayıtlarda yalnız doğum tarihinin ve yalnız kişisel e-postanın şifreli metni silinir, özeti durur (metin `null` yapılır; ayrı koşuda belgeden kaldırılır); yalnız doğum tarihi taşıyan bir taslak ve bir çalışanda o tek metin de silinir. Karşılaştırma için yalnız telefonu dolu (doğum tarihi ve e-postanın ne metni ne özeti var) ve üç alanı da boş birer taslak ve çalışan durur. Yapıldı: her kayıt üretim deposu ve çözücüsüyle okunur; `view`, `view_sensitive` ve kiracı geneli izinli taslak sahibiyle `GET /drafts/{id}`, profil ve istek özeti çağrılır, taslakta ayrıca `PATCH /drafts/{id}`; sonra `k2` güncel yapılır ve yenileme işi koşar. Beklenen: metni silinmiş kayıtlarda her okuma 500 `HCM_PROTECTED_FIELD_UNREADABLE` verir; değer, kısmi yanıt ve boş alan dönmez (yanıtın taşıyabildikleri AC-85 ve AC-92'deki gibidir), düzenleme reddedilir; günlükte kayıt kimliği, alan adı, anahtar sürümü ve hata türü vardır, değer yoktur. Yenilemeden sonra bu kayıtların ham belgeleri koşudan öncekiyle aynıdır (özetler ve `k1` sürümleri dahil), her biri kimliğiyle uyarılır; öteki şifreli kayıtlar `k2` taşır; "Aynı kişi" kararıyla böyle bir çalışana bağlı taslakta doğum tarihi kilitli kalır; bitiş satırı taslakta ve çalışanda atlanan kayıt sayısını, geçmişte sıfır verir; `k1` ayardan çıkarılırsa servis açılmaz. Telefonlu ve boş kayıtlar hatasız okunur. Ayrı koşuda `view_sensitive` taşımayan, kiracı geneli izinli kullanıcı aynı bozuk kayıtlarla listeyi (`search`) ve yalnız `view` izniyle profili çağırır: ikisi de 200 döner, hassas alanlar çözülmez, günlüğe çözme hatası yazılmaz. İptal, geri çekme ve geri çevirme alanı açmaz; ölçüleri AC-90 ve AC-91'dedir.
- [ ] AC-96 (zorunlu) — [DL-4] Verildi: biri yanıtta eksik, biri e-postasız, biri tam üç aday; ayrı koşularda tam aday yok ve servis yanıt vermiyor. Yapıldı: gönderilir. Beklenen: ilkinde yalnız tam aday motora gider; ikincisinde 409 `HCM_NO_APPROVER`; üçüncüsünde 503. Son ikisinde niyet, numara ve motor çağrısı yoktur; ekranda iki ayrı uyarı yedi dilde görünür.
- [ ] AC-97 (zorunlu) — [DL-3] Verildi: aynı kiracıda iki taslak ve kişi kimliği olmayan, açık istihdamı olmayan bir çalışan. Yapıldı: iki taslak o çalışana aynı anda "aynı kişi" kararıyla bağlanır. Beklenen: biri kaydedilir, öteki 409; kaybeden taslak değişmez.
- [ ] AC-98 (zorunlu) — [DL-10] Verildi: sayfayı açabilen, "Eksik iznin yazımı" tablosundaki dört izinden sırayla biri eksik kullanıcı; ayrıca sayfa yetkisi hiç olmayan kullanıcı. Yapıldı: tabloda yazan ekranlar açılır. Beklenen: ilkinde alanın yerinde "Görme yetkiniz yok", formda ve çizilen süzgeçte ayrıca "Yöneticinizden yetki isteyin." 7 dilde görünür (şirket izni yoksa şirket süzgeci çizilmez, AC-108); boş liste ya da sonsuz bekleme yoktur; ikincisinde ortak yetkisiz görünüm çıkar, iskelet yoktur. İkisinde de sayfada izin adı ve kodu yoktur.
- [ ] AC-99 (zorunlu) — [DL-3] Verildi: aynı kiracıda aranan kayıtlar ve çok sayıda ilgisiz kayıt, başka kiracıda aynı kimlikli kayıtlar. Yapıldı: "Arama dizinleri" tablosundaki beş arama, deponun kurduğu gerçek süzgeçle `explain` edilir. Beklenen: seçilen plan tablodaki dizini adıyla kullanır, dizin sınırında aranan alan vardır, okunan kayıt sayısı kiracının toplamı değil eşleşen kayıt kadardır. `GetByCreateIdempotencyKeyAsync` sorgusu `ux_draft_owner_create_key` dizinini kullanır.
- [ ] AC-100 (zorunlu) — [Ö-9; yayın koşulu, DL-3 kabulünü bekletmez] Verildi: Çalışan modülü ve ikinci bir modülün hakkı açık, varsayılan olmayan yapay kiracı. Üç kullanıcı: ilki `read-tenant-wide`, `search` ve `create_draft`; ikincisi yalnız `search`; üçüncüsü yalnız `create_draft` taşır. Üçü de ikinci modülün sayfa iznini taşır. Yapıldı: hak eşitlemesi koşar, kenar çubuğu açılır. Beklenen: üçü de ikinci modülün bağını görür (menü yüklenmiştir). İlki **tek** Çalışan bağı görür ve liste açılır; öteki ikisi Çalışan bağı görmez. Eşitleme `read-tenant-wide` iznini hiçbir role vermez.
- [ ] AC-101 (zorunlu) — [DL-3 taslak iptali; DL-6 başlamadan iptal] Verildi: gerekçesinde ayırt edilebilir bir metin olan iptal. Yapıldı: taslak ve başlangıcı bekleyen istihdam iptal edilir; giden kutu ve Çalışan Geçmişi okunur. Beklenen: denetim satırında olay ve durum vardır; gerekçe, ad ve alan değeri yoktur; gerekçe geçmişte vardır ve yalnız `view_status_history` ile okunur.
- [ ] AC-102 (zorunlu) — [DL-10] Verildi: yedi dil, yeni ve kayıtlı taslak; `ShowPendingEmployeeFields` açık, kapalı ve hiç yazılmamış. Yapıldı: liste, form ve profil açılır, taslak kaydedilir, giden istek ve sunucu belgesi okunur. Beklenen: ayar açıkken "Kapalı alanların tam listesi"ndeki her alan ve yedi ekleme düğmesi yerindedir ve kapalıdır (formda 53, yalnız profilde 15 alan; profil altı sekmedir); kapalıyken ve yazılmamışken bu alanların, boş kalan kart, adım ve bölümlerin ve "Hesap" sütununun hiçbiri sayfa kaynağında yoktur, form dört adımdır, numaralar 1–4 diye boşluksuz akar, gizlenen hiçbir alan zorunlu değildir ve taslak baştan sona kaydedilir; iki durumda da istek gövdesinde, belgede, sayaçta ve Kontrol adımında adı geçmez; kapalı alan için istek atılmaz; 375 piksel, koyu tema ve Arapçada yatay taşma 0'dır; eksik metin yoktur.
- [ ] AC-103 (zorunlu) — [DL-10] Verildi: bir alanı değişmiş taslak. Yapıldı: her adıma "İleri" ile geçilir, sayfa yenilenir. Beklenen: değer her geçişte saklanmıştır; değişiklik yoksa istek gitmez, dokunulmamış yeni form taslak açmaz; hatalı alan yüzünden kayıt reddedilirse adım yine açılır, yazılan durur ve uyarı görünür; bağlantı ya da sunucu hatasında bildirim çıkar, kişi adımda kalır ve yazılan durur; formdaki her seçim kutusu select2'dir; yönetici alanı iki boş durumda iki ayrı cümle yazar.
- [ ] AC-104 (zorunlu) — [DL-3'ün ayrı parçası, DL-3 kabulünü bekletmez, DL-12'den önce biter; gönderme yarışı DL-4] Verildi: hiç gönderilmemiş taslak; geri çekilmiş taslak; başkasının taslağı; başka kiracının taslağı. Yapıldı: silinir; ayrı koşuda silme ile gönderme aynı anda gelir. Beklenen: ilki yumuşak silinir (`IsDeleted`, `DeletedAt`), listeden kalkar ve o kayda giden her uç 404 döner; aynı kişi için yeni taslak açılabilir. Geri çekilmiş taslak 409 alır, yalnız gerekçeyle iptal edilir. Başkasınınki ve başka kiracınınki 404 alır, değişmez. Yarışta yalnız biri geçer. Silme geçmişe ve denetim kaydına kişisel veri olmadan yazılır. Ekran silmeden önce sorar. İsteğin konu kişisi kendi taslağını silemez: 403. Kayıtlı gizli bilgisi okunamayan taslak silinmez: 409; yalnız gerekçeyle iptal edilir. İkisinde de taslak ve geçmiş değişmez.
- [ ] AC-105 (zorunlu) — [satırdaki dilim] Verildi: "İşlem bildirimleri" tablosundaki her işlem. Yapıldı: bir kez başarıyla, bir kez sunucu hatasıyla, bir kez kişinin düzelteceği hatayla koşulur; yedi dilde yinelenir. Beklenen: düzeltilecek hatada bildirim çıkmaz, neden pencerede (pencere yoksa alanın yanında ya da sayfada) düzeltilene ya da kapatılana kadar durur; öteki koşularda tam bir `showToast` çıkar ve cümlesi tablodakidir; tek istisna başarılı adım geçişidir, orada bildirim çıkmaz, sayfa içi yazı çıkar; sayfa değiştiren işlemde bildirim gidilen sayfadadır; hatada kayıt ve yazılanlar değişmez; işlem pencereden başladıysa pencere açık, gerekçe yerinde kalır ve ikinci deneme aynı gerekçeyle geçer (DL-3'ün pencereden başlayan iki iptalinde pencereye bağlı bütün koşular DL-10'da ölçülür; taslak silmenin bütün koşuları AC-104'ün ayrı parçasıyla ölçülür, DL-3 ve DL-10 kabulünü bekletmez); 401 ve 403'te bildirim çıkmaz; metinde kişi adı ve gerekçe yoktur.
- [ ] AC-106 (zorunlu) — [DL-11; uyarı ve iletilerin yeri DL-10; gizli tarihte gönderim DL-4, karar DL-5] Verildi: "Validation Rules" tablosundaki her değer kuralı için sınırın iki yanındaki değer; ayrıca `O'Brien`, `Al-Şahin`, `Ayşe Nur` ve Arapça, Rusça, Çince yazılmış ad. Yapıldı: taslak kaydedilir, form denetimi istenir. Beklenen: ad `123 !!`, `x@y`, üç boşluk ya da rakam içeren ad, `()` telefonu, `a@b..com` e-postası ve 0050 yılı kabul edilmez, sayılan gerçek adlar ve `+1 555.123.4567` kabul edilir; başlangıçta 15. yaş gününü dolduran geçer, bir gün eksiği geçmez; başlangıçla aynı gün biten sözleşme geçmez; ilişki hatası olan taslak kaydedilir ama denetim "uygun" demez; uyarı kaydı ve uygunluğu değiştirmez; ileti yedi dilde alanın altındadır. Ayrı koşuda doğum tarihi kayıttan gelmiştir ve kullanıcı onu göremez: kurala uyan ve uymayan değerlerde form denetiminin yanıtı ("hazır" dahil) ve gönderim sonucu (DL-4) aynıdır; görme izni olan kullanıcı hatayı görür; onayda kural tutmuyorsa istek yukarıdaki nedenle döner, çalışan oluşmaz (DL-5).
- [ ] AC-107 (zorunlu) — [DL-11; ekran DL-10; gönderim reddi DL-4] Verildi: aktif istihdamı, bekleyen istihdamı ya da başka açık isteği olan aday; ayrıca istihdamı bitmiş aday. Yapıldı: "aynı kişi" seçilip kaydedilir, sonra karar değiştirilir. Beklenen: ilk üçünde karar "zaten çalışıyor" ya da "açık isteği var" olur, ad ve doğum tarihi değişmez, denetim "uygun" demez, gönderim 409 alır; istihdamı bitmiş aday bugünkü gibi bağlanır; "farklı kişi"ye dönülebilir; kişinin açık işi bitince karar yeniden istenir. Aday uyarısı ilk adımda ve adım listesinde de görünür; "aynı kişi" ve "farklı kişi" kararında kalkar, "zaten çalışıyor" ve "açık isteği var" kararında kırmızı olarak kalır. Başka kiracının kaydı aday olmaz.
- [ ] AC-108 (zorunlu) — [DL-11 sunucu; DL-10 ekran] Verildi: iki şirkette çalışanlar ve istekler, şirketi boş bir taslak, başka kiracıda aynı şirket kimlikli kayıt. Yapıldı: liste açılır, bir, sonra iki şirkete göre süzülür; şirket servisi yanıtsızken yinelenir. Beklenen: her satır şirketini yazar, boşsa "—"; süzgeç sunucuda çalışır, sayfa ve toplam sayı ona uyar; başka kiracının kaydı gelmez; `read-tenant-wide` izni olmayan yine boş liste görür; servis yanıtsızsa liste açılır, ad yerine "Okunamadı" yazar. Çalışan profilinin özetinde de şirket vardır. Şirketleri görme izni olmayan kullanıcıda liste açılır, süzgeç yoktur, sütunda "Görme yetkiniz yok" yazar, izin adı ve kodu görünmez. Yanıtta şirket kimliği yoktur, elle gönderilen süzgeç 403 alır. Süzgeçte listede olmayan şirket çıkmaz; bir şirket seçilince ötekiler seçeneklerde kalır; servis yanıtsızken süzgeç yoktur.
- [ ] AC-109 (zorunlu) — [DL-11 istek özeti, ekranı DL-10; DL-5 onay sayfası] Verildi: "aynı kişi" ve iki adaya bakılıp "farklı kişi" denmiş iki istek; adaylardan birinin kaydı okunamaz. Yapıldı: istek özeti ve onay sayfası açılır. Beklenen: ilkinde seçilen, ikincisinde iki aday adı, numarası ve durumuyla yazar; okunamayan "Okunamadı" diye görünür; yanıtta doğum tarihi, e-posta, telefon ve eşleşme nedeni yoktur. Yalnız dizinde bulunan aday, karar anındaki adı ve durumuyla görünür; taslak belgesinde onun doğum tarihi, e-postası ve telefonu yoktur.
- [ ] AC-110 (zorunlu) — [DL-5] Verildi: onaylayıcının açık duran onay sayfası. Yapıldı: istek bu arada geri çekilir, değiştirilir ve yeniden gönderilir; sonra eski sayfadan onaylanır, ayrı koşuda geri çevrilir. Beklenen: ikisi de 409 alır, niyet ve motor çağrısı yoktur, istek "Onay bekliyor" kalır; sayfa "İstek değişti, sayfayı yenileyin" yazar. Karar ucu, sayfanın okuduğu sürümü ve gönderim numarasını ister; sürümsüz istek reddedilir.
- [ ] AC-111 (zorunlu) — [DL-11 sunucu; DL-10 ekran] Verildi: adı `Ayşe Can Yılmaz` yazılmış taslak ve başka adlı bir aday. Yapıldı: "aynı kişi" kaydedilir, sonra "farklı kişi" kaydedilir; ayrı koşuda aday işaretlenir, kaydedilmeden adım değiştirilip geri dönülür. Beklenen: ilkinde ad önce adayınki olur, sonra üç parçasıyla kullanıcının yazdığına döner ve geçmişte iki değişiklik görünür; ikincisinde işaret durur, gönderme kapalıdır, sayfadan çıkarken sorulur. Ayrı koşuda aday e-postayla eşleşir ve doğum tarihi farklıdır: "farklı kişi", ayrı koşuda "zaten çalışıyor" adayı seçilince ad ve doğum tarihi kullanıcının yazdığına döner, bağ boşalır; tarih yazılmamışsa alan boştur. Geri yazılan tarih kullanıcınındır: `view_sensitive` olmadan da kendisine görünür, düzeltilir, ilişki kuralları olağan çalışır. Arka arkaya iki ayrı adaya "aynı kişi" denirse saklanan ad ve tarih yine kullanıcının ilk yazdığıdır. Yalnız dizinde bulunan adaya "aynı kişi" denir, tarih düzeltilir, sonra "farklı kişi" denirse düzeltilen tarih kalır. Ham belgede önce yazılan tarih açık durmaz, hiçbir yanıtta dönmez, anahtar yenilemesinden sonra yeni sürümü taşır; şifreli metni bozuksa karar 500 `HCM_PROTECTED_FIELD_UNREADABLE` alır, taslak değişmez.
- [ ] AC-112 (zorunlu) — [DL-11] Verildi: 5.000 yapay çalışanı, istihdamları ve açık istekleri olan kiracı; ikinci kiracıda da kayıt. Yapıldı: liste uygulama yeniden başladıktan sonra ve sıcakken, aramasız, aramalı ve şirket süzgeciyle otuzar kez istenir. Beklenen: uygulama ısındıktan sonra isteklerin en az %95'i 2 saniyenin altında yanıt alır; ilk isteğin süresi ayrıca yazılır; ortamın gücü kanıtta yazar. Tutmazsa gerçek veri girilmez.
- [ ] AC-113 (zorunlu) — [DL-11] Verildi: `mdm.legal-entities.read` taşıyan ama `e.create_draft` taşımayan kullanıcı; ikisini de taşıyan kullanıcı. Yapıldı: formun şirket arama ve doğrulama adresleri doğrudan çağrılır. Beklenen: ilki 403 alır ve şirket servisine çağrı gitmez; ikincisi kendi kiracısının şirketlerini görür; liste, şirket süzgeci ve profil ilk kullanıcıda çalışmayı sürdürür.
- [ ] AC-114 (zorunlu) — [DL-12; hesap koşusu DL-8] Verildi: işaretli ve işaretsiz taslaklar. Yapıldı: iş e-postası boş bırakılır; işaretlenir; yalnız kişisel e-posta, yalnız telefon ve ikisi de olmadan denetlenir. Beklenen: işaretsiz boş alan eksik sayılır; işaretlide iki iletişim alanından biri yeter, ikisi de yoksa eksik alan adımıyla yazar; profil, istek özeti ve onay sayfası "Yok" yazar, "Girilmedi" yazmaz; iletiler yedi dildedir. Hesapla ilgili iki yön (hesap seçiliyken işaretleme, işaretliyken hesap seçme) DL-8'de ölçülür; ikisi de reddedilir ve nedeni yazılır. Aynı dilimde işaretli çalışana profilden hesap bağlanır: bağ kurulur, işaret ve iş e-postası değişmez.
- [ ] AC-115 (zorunlu) — [DL-12 taslak iptali ve silme; aday ve gönderme DL-4; onay DL-5; başlamadan iptal DL-6; hesap bağlama DL-8] Verildi: iş e-postası olmayan taslak; kişisel e-postası bir hesabın e-postasıyla aynı. Yapıldı: o hesap taslağı iptal eder, siler, gönderir, aday aranır, onaylar, başlamamış istihdamı iptal eder ve profilden kendi hesabını bağlar; ayrı koşuda taslakta yalnız telefon vardır. Beklenen: ilkinde hesap konu kişidir ve hepsi 403 alır, aday listesinde yoktur; ikincisinde onay sayfası hesap eşleşmesinin denetlenemediğini yazar. Karşılaştırma arama özetiyle yapılır; kişisel e-posta yanıta, günlüğe ve denetime yazılmaz.
- [ ] AC-116 (zorunlu) — [DL-8] Verildi: aynı soyadlı etkin, davetli, kapalı, tedarikçi, platform ve başka kişiye bağlı hesaplar; başka kiracıda aynı adlı hesap. Yapıldı: iki, sonra üç harfle aranır; tek sonuç veren ad aranır; 20'den çok sonuç veren ad aranır. Beklenen: iki harfte sunucu aramaz; yalnız kendi kiracısının, kimseye bağlı olmayan etkin ve davetli iç hesapları çıkar; tedarikçi, platform, kapalı, bağlı ve başka kiracının hesabı çıkmaz; ada göre ilk 20 sonuç döner, fazlası varsa "Daha fazla sonuç var, aramayı daraltın" yazar; tek sonuç kendiliğinden seçilmez; yanıtta yalnız hesap kimliği, ad soyad ve e-posta vardır, rol, son giriş, telefon ve kişi kimliği yoktur.
- [ ] AC-117 (zorunlu) — [DL-5] Verildi: gönderimden sonra hesabının e-postası silinmiş, ayrı koşuda kimlik servisi yanıtında hiç bulunmayan onaylayıcı. Yapıldı: onay sayfasından onaylar; ayrı koşuda gerekçeyle geri çevirir; ayrı koşuda karar motorda verilmiş bulunur; ayrı koşuda kimlik servisi yanıtsızdır. Beklenen: ilkinde 403 ve neden, istek "Onay bekliyor" kalır; geri çevirme geçer; motordaki onayda istek neden koduyla taslağa döner, çalışan ve kişi oluşmaz; servis yanıtsızken istek bekler ve yeniden denenir.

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
| Özeti duran, metni silinmiş alan | Çözücüdeki denetimi doğum tarihi, ayrıca kişisel e-posta için kaldır; ayrıca yenileme deposunda özetleri okumayı kaldır; ayrıca özeti de metni de olmayan alanı çözülemeyen say; ayrıca atlanan kaydı `k2` ile yaz; ayrıca doğum tarihi kilidini özete bakmadan belirle; ayrıca bitiş sayımından atlanan kaydı çıkar; ayrıca listede, ayrı koşuda `view_sensitive` taşımayan profilde hassas alanları yine de çöz | AC-95 |
| Eski açık değer | Açılıştaki açık değer denetimini kaldır; ayrıca sayım sorgusundan bir koleksiyonu çıkar | AC-89 |
| Şifreli benzer kişi araması | E-postayı yalnız kendi alanında ara; ayrıca yalnız güncel özet sürümüyle ara; ayrıca sorguya açık doğum tarihi koy; ayrıca "Aynı kişi" kararında çalışanın şifreli metnini kopyala | AC-90 |
| Onayda yeniden şifreleme | Taslağın şifreli metnini çalışana kopyala; ayrıca çözülemeyen alanı boş yazıp sürdür; ayrıca geri çekmede alanı çözmeyi dene | AC-91 |
| Tekrarsızlık ve pozisyon tekilliği | Tekil dizini kaldır | AC-5, AC-38 |
| Yarıda kalma | Niyet kaydını atla | AC-31, AC-53, AC-72…AC-75 |
| Bağlama anahtarı | Kesin retten sonra kapatma çağrısını kaldır; her 404'ü tamamlanmış say | AC-75 |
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
| Denetimde işlemi yapan | Satırdan aktörü çıkar; ayrıca sistem komutuna kullanıcı kimliği yaz | AC-4 |
| Eski doğrulama sonucu | Gönderimde denetimi yinelemeyip form denetiminin önceki sonucunu kullan | AC-29 |
| Bağ tekilliği | İki yönlü denetimi kaldır | AC-50, AC-51 |
| Aday e-postası | E-postasız adayı listede bırak; eksik adayı 503 say | AC-96 |
| Çalışan başına tek açık istek | Dizini kaldır | AC-97 |
| Eksik iznin yazımı | Bir dilden cümleyi sil; bir ekranda izin kodunu yaz; izinsiz alanı boş liste göster | AC-98 |
| Arama dizinleri | Beş dizini sırayla kaldır; her biri kendi sorgusunu kırmızı yapar | AC-99 |
| Menü bağı | Sayfa iznini `search` yap; elle yazılmış bağı geri koy; anahtarı `ExplicitGrantOnlyPermissions` listesinden çıkar | AC-100 |
| Adım rozeti | Adım kırılımını kaldır; ayrıca hatalı alanı yok say; ayrıca öteki formlara da adım kırılımı çizdir | AC-26 |
| Kapalı alanlar | Bir kapalı alandan `disabled`'ı kaldır; ayrıca bir alanı zorunlu yap; ayrıca ayarın varsayılanını açık yap; ayrıca ayar kapalıyken alanı `d-none` ile sayfada bırak; ayrıca boş kalan adımı ya da "Hesap" sütununu çiz; ayrıca adım numarasını sabit yaz | AC-102 |
| Adım geçişinde kaydetme | 3. adıma geçişte kaydetmeyi kaldır; ayrıca değişiklik yokken istek gönder; ayrıca kayıt reddedilince geçişi durdur ya da yazılanı sil; ayrıca bir seçim kutusunu düz bırak; ayrıca iki yönetici cümlesini birleştir | AC-103 |
| Taslak silme | Durum koşulunu kaldır; sahiplik koşulunu kaldır; `IsDeleted` süzgecini bir uçtan çıkar; gerçek silmeye çevir; silerken `IsOpen`'ı açık bırak; konu kişi denetimini, ayrıca okunamayan taslak denetimini kaldır | AC-104 |
| İşlem bildirimi | Bir işlemin başarı bildirimini, ayrıca hata bildirimini kaldır; bildirimi eski sayfada göster; metne kişi adını ekle; hatada pencereyi kapat; düzeltilecek hatayı bildirime taşı; genel hatayı pencereye yaz | AC-105 |
| Değer kuralları | Kuralları tek tek kaldır; yaş sınırını bir gün kaydır; uyarıyı hataya çevir; ad kuralını yalnız Latin harfe indir; görme izni denetimini ilişki sonucundan kaldır; gizli sonucu "hazır" bilgisine yansıt; karar anındaki denetimi kaldır | AC-106 |
| Zaten çalışan aday | Kararı "aynı kişi" gibi bağla; adı kopyala; denetimde kararı uygun say | AC-107 |
| Listede şirket | Süzgeci sorgudan çıkar; süzgeci sayfalamadan sonra uygula; kiracı süzgecini kaldır; izinsiz kullanıcıya süzgeci çiz; sütuna izin adını yaz; seçenekleri süzülmüş sonuçtan üret | AC-108 |
| Bakılan kayıtlar | Okunamayan adayı atla; yanıta eşleşme nedenini ekle; dizin adayının saklanan bilgisine e-posta ekle | AC-109 |
| Eskimiş onay sayfası | Karar ucunda sürüm, ayrıca gönderim numarası denetimini kaldır | AC-110 |
| Karardan dönüş | Önce yazılan adı saklamayı kaldır; adım değişince işareti sil; geçişte doğum tarihini ya da bağı bırak; geri yazılan tarihi "kayıttan geldi" say; ikinci adayda saklananı ez; saklanan tarihi açık yaz ya da yenilemeden çıkar | AC-111 |
| İptalin denetim satırı | Gerekçeyi denetim satırına ekle | AC-101 |
| Liste süresi | Şirket süzgecini sayfalamadan sonra ve satır başına ayrı okumayla uygula | AC-112 |
| Şirket arama izni | `e.create_draft` denetimini iki adresten sırayla kaldır | AC-113 |
| İş e-postası yok | İşareti eksik alan denetiminden çıkar; ayrıca iki iletişim alanı koşulunu kaldır; hesap seçimindeki işaret denetimini kaldır | AC-114 |
| İş e-postasız konu kişi | Kişisel e-posta karşılaştırmasını taslak iptali, silme, aday, gönderme, onay, başlamadan iptal ve hesap bağlamadan sırayla kaldır | AC-115 |
| Hesap arama kuralları | Üç harf koşulunu kaldır; hesap türü, durum, bağlı hesap ve kiracı süzgeçlerini sırayla kaldır; sınırı kaldır; tek sonucu kendiliğinden seç; yanıta telefonu ekle | AC-116 |
| Karar verenin e-postası | Eksik e-postayı "konu kişi değil" say; geri çevirmeyi de reddet | AC-117 |

- **Mimari denetim:** her yazma komutu denetim defterinde kayıtlı; her depo yazması aynı işlemde; HCM borç listesi 8'den 0'a iner; kabul edilmiş izlere yalnız `hcm-merkezi-iletim` eklenir.
- **Kanıt seviyesi** (Control Tower SOP §23.1): E4 = kalıcı veri + yetki ve kiracı + denetim + hata yolları, çalışan serviste; ekran şart değildir.
  E5 = ilgili öteki modüllerle birlikte.

## Teslim dilimleri

| dilim | ad | kapsadığı bölümler | gerekli kanıt seviyesi | plan yetenek kimliği | plan MVP |
|---|---|---|---|---|---|
| DL-1 | Çekirdek kayıt: model, kiracı, yetki, denetim, taslak | Owned Objects, Entity Fields, Runtime Constraints, Audited Events | E4 | plan kimliği yok | plan satırı yok |
| DL-2 | Liste ve profil | Frontend File Contract, Authorization Convention, Runtime Constraints | E4 | plan kimliği yok | plan satırı yok |
| DL-3 | Yeni çalışan formu, benzer kişi, taslak iptali | Frontend File Contract, Validation Rules | E4 | plan kimliği yok | plan satırı yok |
| DL-10 | Bütün alanların yeri (kapalı), adım tasarımı, Kontrol görünümü | Frontend File Contract | E4 | plan kimliği yok | plan satırı yok |
| DL-11 | Değer kuralları, zaten çalışan aday, listede şirket (sunucu) | Validation Rules, Frontend File Contract | E4 | plan kimliği yok | plan satırı yok |
| DL-12 | İş e-postası yok | Validation Rules, Entity Fields | E4 | plan kimliği yok | plan satırı yok |
| DL-4 | Onaya gönderme ve geri çekme | Dependencies, Validation Rules, Failure Path to Verify | E5 | plan kimliği yok | plan satırı yok |
| DL-5 | Onay sayfası ve kararın işletilmesi | Failure Path to Verify, Authorization Convention | E5 | plan kimliği yok | plan satırı yok |
| DL-6 | Aktifleşme ve başlamadan iptal | Runtime Constraints, Failure Path to Verify | E5 | plan kimliği yok | plan satırı yok |
| DL-7 | Görev Merkezi satırı | Dependencies | E5 | plan kimliği yok | plan satırı yok |
| DL-8 | Kullanıcı hesabı bağı | Ownership and Boundaries, Dependencies | E5 | plan kimliği yok | plan satırı yok |
| DL-9 | Çalışan özeti okuma (İzin için) | Dependencies, Gateway / API Routing Decision | E5 | plan kimliği yok | plan satırı yok |

Sıra yukarıdaki gibidir; DL-10, DL-1…DL-3 PR'ından ayrıdır. DL-4, DL-12'yi; DL-12 de DL-10 ve DL-11'i bekler. DL-4'ün erken yazma istisnası yalnız Ö-1, Ö-2 ve Ö-3'ü beklemez; DL-10 ve DL-12'yi o da bekler. DL-1, DL-2 ve DL-3 onaya göndermeyi beklemez ve her biri ayrı kabul edilir, ama **aynı yayında çıkar** (DL-1, "Yayın"); DL-3 yalnız dizinin
servis aramasını (Ö-3 dizin çifti, Ö-4a) ve şirketin saat dilimini (Ö-5) bekler. DL-2 ile DL-3 aynı anda yazılmaz ya da
ortak dosyalar (`EmployeesController.cs`, `CoreHrEmployeeMasterModels.cs`, `SharedResource`, `PageHelp*`) tek hatta kalır. DL-6 ve DL-7,
DL-5'e; DL-8, DL-6'ya dayanır (süren dış iş kaydı orada kurulur, ikisi de profili değiştirir).

**Tahminlerin dayanağı:** yazan ajanın çalışma süresi; dilimde dokunulacak dosya sayısı (yaklaşık, aşağıda), yarış ve yarıda kalma testlerinin
sayısı ve en az üç derleme-test-düzeltme turu varsayımı. HCM'in derleme ve test süresi **ölçülmedi**; hepsi **tahmindir**. Bağımsız inceleme, sahip kararı,
canlı kontrol ve merge bekleyişi dahil değildir. Her dilim kendi maddelerinin testlerini ve sabotaj satırlarını getirir. Yollar `services/Diten.HcmService/src/` ya da `frontend/Diten.Web/` altındadır.

## Dilim ve kabul maddeleri

Her madde bir dilime bağlıdır; bölünen madde her diliminde parçasıyla yazılır. Aynı dilimler maddenin başında köşeli ayraçla da yazılıdır. AC-83 yoktur: numarası 10 Ocak sonrasına bırakılan arama sınırı kuralına ayrılmıştır.

| Dilim | Maddeler |
|---|---|
| DL-1 | AC-1…AC-10, AC-77…AC-79, AC-84…AC-89 |
| DL-2 | AC-11…AC-17, AC-62, AC-63, AC-92, AC-93, AC-95 |
| DL-10 | AC-26, AC-98, AC-102, AC-103, AC-105 (adım geçişi, iki iptalin pencere koşusu), AC-106…AC-109 ve AC-111 (ekran) |
| DL-11 | AC-106, AC-107 (gönderim reddi DL-4), AC-108, AC-109 (istek özeti), AC-111…AC-113 |
| DL-12 | AC-114, AC-115 (taslak iptali ve silme) |
| DL-3 | AC-18…AC-25, AC-57, AC-67…AC-69, AC-76, AC-90, AC-94, AC-97, AC-99, AC-101 (taslak), AC-104 (ayrı parça), AC-105 (kendi işlemleri; iki iptalin pencere koşusu DL-10, silme ayrı parçada) |
| Ö-9, yayın koşulu | AC-100 |
| Her işlemin kendi dilimi | AC-105 |
| DL-4 | AC-27…AC-32, AC-53, AC-64, AC-65, AC-70, AC-71, AC-96, AC-104 (gönderme yarışı), AC-106 (gizli tarihte gönderim), AC-107 (gönderim reddi), AC-115 (aday ve gönderme) |
| DL-5 | AC-33…AC-40, AC-54…AC-56, AC-66, AC-72, AC-73, AC-80…AC-82, AC-91, AC-109 (onay sayfası), AC-106 (gizli tarihte karar), AC-110, AC-115 (onay), AC-117 |
| DL-6 | AC-41…AC-45, AC-74, AC-101 (istihdam), AC-115 (başlamadan iptal) |
| DL-7 | AC-46…AC-48 |
| DL-8 | AC-49…AC-52, AC-75, AC-114 (hesap koşusu), AC-115 (hesap bağlama), AC-116 |
| DL-9 | AC-58…AC-61 |

## Dilim ayrıntıları

### DL-1 — Çekirdek kayıt

- **Ön koşul:** paket onayı; A-8; A-13 (karar, 2026-12-25); `hcm-merkezi-iletim` izinin `AcceptedTrails`'e eklenmesi için Control Tower kararı (**kabul, 2026-12-24**; aynı değişiklikte
  `CT-DECISIONS.md`'ye yazılır). Başka modül işi yok.
- **Ön koşul, ortam ölçümü:** yerel ve canlı Mongo'nun çoğaltma kümesi olup olmadığı dağıtımdan önce ölçülür; yalnız `hello` yanıtında `setName` var mı diye bakılır, adres ve parola okunup
  yazılmaz, canlı ölçüm sahibin ayrı iznini ister. Tek düğüm çıkarsa kod yazılabilir (test kendi kümesini açar) ama DL-1 o ortama çıkmaz: servis hiç
  açılmaz. Kümeye çevirmek ortam işidir, bu pakette değildir.
- **Ön koşul, anahtar (canlı):** DL-1 canlıya çıkmadan önce iki anahtar ve iki güncel sürüm ayarı konur, ikinci kopyalar A-18'deki yere konur. Bu koşul kod yazımını ve yerel kabulü bekletmez. Yerelde geliştirici kendi anahtarını üretir; anahtarı olmayan bilgisayarda İK servisi açılmaz. Adım
  `docs/guides/operations/dev-environment.md` ile `post-deploy-steps.md`'ye yazılır.
- **Değişecek:** `Domain/Entities/{EmployeeDraftSession,Employee,EmploymentRecord}.cs`; `Persistence/**`;
  `Infrastructure/Middleware/TenantResolutionMiddleware.cs`; `Infrastructure/ReferenceValidation/GatewayReferenceValidationClient.cs`;
  `Controllers/Hcm/EmployeeDraftsController.cs`; Create, Patch, Get ve Submit taslak işleyicileri; `Program.cs`; klasör ayrımı.
- **Gönderme ucu.** DL-1'de denetleyici
  `SubmitEmployeeDraftCommand`'ı gönderir, `SubmitEmployeeDraftHandler` yine 409 döner (metni işleyicinin sabit kodudur), kayıt değişmez, onay başlatılmaz ve ret denetime yazılır. Komutun
  doğrulayıcısı ilk kez çalışır: `If-Match` ya da yineleme anahtarı yoksa 400. Borcun 0'a inişi bu davranışa dayanır (AC-77).
- **Hata eşlemesi.** `ValidationBehavior`'ın fırlattığı `ValidationException` dahil, DL-1 tek yerde eşler: biçim 400, beklenmeyen hata 500, ikisi de
  `Response<T>`; model bağlama hatası da (bozuk JSON, yanlış biçimli tarih, eksik zorunlu alan) 400 ve `Response<T>` döner, DL-1 testi bunu ölçer; gövdede ve günlükte kişisel veri ve özel durum metni yoktur.
- **Yeni:** `EntityBase`; `EmployeeChangeHistory`; çoğaltma kümesi denetimi ve dizin kurulumu; işlem birimi; oturum kullanıcısı bağlamı (bugün yalnız kiracı bağlamı var);
  alan şifreleme ve arama özeti bileşeni, anahtar okuma ve açılış denetimi, sayım sorgusu, anahtar yenileme işi ("Şifreli alanlar"; özetler ilk kayıttan başlayarak DL-1'de yazılır, DL-3 onlarla arar);
  `HcmCentralAuditScope`; olay ve neden kataloğu, ortak ret sınıflandırması; sağlık denetimi; `Diten.HcmService.LocalSeed`.
- **Kaldırılır:** "Kaldırılacak komutlar" (Owned Objects), uçları ve web'deki iki vekili (`ValidateReferences`, `ReviewDraft`); `EmployeeDraftPayloadGuard` (yineleme özeti işlevi taşınır),
  `DraftAuditService`, `GovernedHcmAuditAppendClient`; eski form (`Create` eylemi, `Create.cshtml`, `_Draft*.cshtml`, `create-draft*.js` ve testi). `index.js` DL-1'de değişmez: listede bugün de
  yeni kayıt düğmesi **yoktur** (araç çubuğunda yalnız süzgeç ve görünüm kaydetme var); düğme DL-3 ile gelir.
- **Yayın.** Menüde tek Çalışan bağı kalır: modül kaydındaki `/HCM/Employees`. Ö-9 sayfa iznini `mod0251.employee.read-tenant-wide` yapar. `_LayoutTenantShell.cshtml` içindeki elle yazılmış Çalışan başlığı, `/HCM/Employees/Create` bağı, açıklaması ve `canAccessHcmEmployeeDraft` değişkeni kalkar. `LEGACY-NAV-END` işareti bugün bu bloğun içindedir; silinmez, Mutabakat bağının bloğundan hemen sonraya **taşınır**. Üstteki açıklama "iki bağ" yerine "bir bağ" der. İki dil anahtarı (`HumanCapitalManagement`, `EmployeeDraftsMenu`) dosyalarda kalır.
  `dynamic-module-menu-never-silent.test.js` aynı değişiklikte güncellenir: kabukta `href="/HCM/Employees/Create"` **olmadığını** ölçer, "HCM has NO module row" beklentisi kalkar, işaretin ve Mutabakat bağının ölçümü kalır.
  **Sıra:** (1) Ö-6'nın üç anahtarı (MOD-0018-FU36) `ExplicitGrantOnlyPermissions` listesiyle ana dala girer. (2) Ö-9 yazılır; bağ yerel denemede kenar çubuğunda görülür. (3) Eski bağ kaldırılır. Ö-9 (1)'den önce birleştirilmez.
  **Canlıda** kimlik servisi Platform'dan önce çıkar. DL-1, DL-2, DL-3, Ö-9 ve kaldırma aynı yayındadır. `read-tenant-wide` elle verilene kadar Çalışan bağını kimse görmez; sayfa da o zamana kadar kapalıdır. DL-1 `/HCM/Employees/Create`'i kapatır, DL-3 yeniden açar. Aradaki geliştirme sürümünde bağın 404 vermesi **kabul edilen sınırdır**; canlıya böyle çıkılmaz.
- **Veri:** eski biçimli taslak ve çalışan, yinelenen çalışan numarası ile açık hassas değer taşıyan kayıt yalnız **sayılır**. Sayım, DL-1'in yazdığı tek salt okunur sorgu dosyasıdır (`Diten.HcmService.LocalSeed/count-legacy.json`): çıktısı yalnız toplam ve kaç kiracıda olduğudur; ad, kimlik, numara ya da değer yazmaz. Deneme aracı onu yalnız geçici
  veritabanında koşar, canlıya **bağlanmaz**. Canlıda aynı dosya **sahibin ayrı izniyle** elle koşulur. Varsa dönüştürme yapılmaz,
  sahibe sorulur; taslaklar "Eski kayıtlar ve kısmi dizin" kararıyla zararsızdır, yinelenen numara ve açık hassas değer dağıtımı durdurur.
- **Adı ve yolu sabit:** `TenantResolutionMiddleware.cs` içindeki çelişki koşulu ve `EmployeeDraftSessionRepositoryMongoTests.cs` mimari testlerce yoluyla aranır; taşınmaz, silinmez.
  `TenantContradictionGuardTests` içindeki "başlıksız istek kiracısızdır" testi AC-1 ile bilerek değişir.
- **Özeti duran, metni silinmiş alan** kuralı (AC-95) DL-2 ile gelir; DL-1 kabulünü bekletmez, DL-1 kabul kaydına yazılır.
- **Kapsam dışı:** yeni ekran; DL-3 gelene dek ekrandan taslak açılmaz. Kiracı geneli koşulu DL-2 ve DL-3 ile gelir; bu dilimde
  taslağı yalnız sahibi okur.
- **Tek başına kabul:** çalışan servise uç çağrılarıyla (E4); taslaklar uçtan açılır, 31 günlük ve eski biçimli kayıtlar deneme aracından gelir.
- **Ajan:** `backend-architect`; inceleme `security-agent`, `testing-agent`. **Tahmin:** 13–20,5 saat (yaklaşık 76 dosya; bunun 6–9,5 saati şifrelemedir: bileşen ve anahtar okuma 1–1,5, eşleme ve özetler 1–1,5, açılış denetimi ve sayım 1–1,5, yenileme işi 1–1,5, altı maddenin testleri ve tek tek bozma koşuları 2–3,5; servisin ilk
  Mongo işlemi, ilk dizinleri, ilk ileticisi ve depodaki ilk `ICentralAuditRegulated` komutları birlikte geliyor). Sürüm 9'un payı 0,5–1 saattir (tahmin): eski sürümlü kayıt sayımı ve bitiş satırı, `EntityId`, partiye özgü `CorrelationId` ve AC-88'in yeni bozma koşuları.
  **Gerçekleşen:** DL-1'in yazımı yaklaşık 72 dakika sürdü (kod sohbetinin raporu; denetim hariç, bu pakette ayrıca ölçülmedi). Yazım sürüm 9'un DL-1'e eklediği bütün şartları kapsamayabilir. Tek ölçümdür; öteki dilimlerin tahmini buna göre değiştirilmedi.

### DL-2 — Liste ve profil

- **Ön koşul:** DL-1; Ö-6 (kiracı geneli anahtar); Ö-9 yayından önce (kodu ve PR'ı bekletmez); A-4, A-6; birleştirme isteğinden önce taban satırı için sahibin ayrı izni ("Beklenen sapmalar"); AC-95'in kodu için bu sürümün onayı. Yönetici ve birim adı kullanıcının JWT'siyle okunur; Ö-4 beklenmez.
- **Değişecek:** `SearchEmployees*` (iki kaynaktan tek sayfalı sonuç: Mongo'da birleştirme, iki kolda da kiracı süzgeci; birim süzgeci;
  hazır görünümler); `Views/HCM/Employees/{Index,_Filter,_DataTable,Details,_Detail*}`; `index.js`; `details.js`; web denetleyicisinin 403 yolu;
  profil adresi (bugün `/HCM/Employees/{id}`, `Details/{id}` olur; eski adrese yalnız `index.js` gidiyor).
- **Yeni:** `GetEmployeeHistoryQuery`, `GetEmployeeDraftSummaryQuery`, `GetEmployeeDraftHistoryQuery`; `Request.cshtml` (iptal düğmesi DL-3'te gelir);
  `_DetailContact`, `_DetailHistory`; sayfa yardımı; çözülemeyen alanın iletisi yedi dilde.
- **Web vekili günlüğü** (AC-93). `Controllers/HCM/EmployeesController.cs` hata satırları ve listenin arama adresi bu dilimde değişir:
  DL-2: vekil satırı yalnız yöntem, yol (sorgusuz) ve hata türünü yazar, özel durum nesnesini vermez; servis 5xx dönünce de yöntem, yol ve durum koduyla bir satır yazar; `index.js` kesme işaretini `%27` olarak kodlar. **Kural:** adres sorgusunda ad ya da e-posta gönderen her HCM sayfası (liste, form, profil; DL-8'in hesap araması dahil) aynı kodlamayı kullanır ve AC-93'ün kesme işareti koşusunu kendi aramasında yineler. Ortak süzgece ve `Program.cs`'ye dokunulmaz, ek izin gerekmez.
- **Özeti duran, metni silinmiş alan** (AC-95). `services/Diten.HcmService/` altında değişecek: `Application/Common/Protection/EmployeeFieldProtector.cs` (`Open` denetimi), `EmployeeProtectedFieldUnreadableException.cs` (hata türü),
  `Persistence/Repositories/EmployeeProtectionRenewalRepository.cs` (yenileme özetleri de okur); testler `tests/Diten.HcmService.Application.Tests/` altında `EmployeeFieldProtectorTests.cs`, `ProtectedBindingStoreTests.cs`, `Renewal/ProtectionRenewalTests.cs`.
  Atlama ve uyarı yenilemenin var olan yoludur; yeni alan, uç, dizin, ayar ya da ekran yoktur. **Koşul:** ilk gerçek veriden ve yenileme komutunun herhangi bir gerçek veride koşmasından önce kapanır.
- **Önceden yazılmış kod.** Liste ve profil kodunun bir bölümü paket onayından önce yazılmıştı. Bu sürümün onayı o kodu açıkça kapsar: DL-2 kapsamındadır, DL-2'nin bütün maddeleriyle ölçülür ve ayrı muafiyeti yoktur.
- **Kapsam dışı:** dışa ve içe aktarma, toplu işlem, yöneticinin kendi ekibini görmesi, kapsam dışı sekmeler ("yakında" diye de
  çizilmez; kapalı bölümlerin yeri DL-10'dedir).
- **Tek başına kabul:** deneme aracının yazdığı çalışanlarla (iki şirket, beş durum, eski biçimli kayıt). DL-5'ten sonra gerçek
  akıştan doğan bir çalışanla kısaca yinelenir.
- **Ajan:** `backend-architect`, `frontend-ui-ux`, `l10n-agent`. **Tahmin:** 6,75–10 saat (yaklaşık 53 dosya, 14'ü dil dosyası,
  deneme aracı dahil). Artış 1–1,5 saattir (tahmin): AC-92'nin dört uçta bozma koşuları ve AC-93'ün bütün kategorileri yakalayan web testi. Sürüm 10'un payı 0,5–1 saattir (tahmin): üç kaynak dosyası, AC-95'in testleri ve bozma koşuları.

### DL-3 — Yeni çalışan formu, benzer kişi, taslak iptali

- **Ön koşul:** DL-1, DL-2 (istek özeti); Ö-6; **Ö-3'ün dizin çifti ve Ö-4a** (kişi arama); **Ö-5** (saat dilimi); A-10; birleştirme isteğinden önce ikinci taban satırı için
  sahibin ayrı izni. Birim, pozisyon, atama ve şirket kullanıcının JWT'siyle, elle
  atananın e-postası var olan iç uçtan okunur. Yazım Ö-4a'yı ve Ö-5'i beklemeden sahte sunucuyla başlar; kabul bekler. Ö-3'ün kalanı, Ö-4b ve Ö-10 beklenmez.
- **Değişecek:** `Create.cshtml` (DL-1'de kalkmıştı, aynı adreste yeniden yazılır; adres böylece yeniden açılır), listedeki yeni kayıt düğmesi, web denetleyicisi, `EmployeeDraftCreate` dil dosyaları; `PatchEmployeeDraftHandler` (durum denetimi).
- **Durum denetimi.** İptal edilmiş taslak bu dilimle doğar. `PATCH` ve benzer kişi kararı yalnız `Draft` durumunu kabul eder, başka her durumda 409 döner; taslak ve geçmiş değişmez. Denetim güncelleme koşulunun içindedir, yalnız önceden okumaya dayanmaz; sürüm koşulundan ayrı, kendi depo testiyle ölçülür (AC-94).
- **Yeni:** `Edit`, `_Form` ve dört adım parçası, `form.js`, `CheckEmployeeDraftQuery`, `GetEmployeeDraftOptionsQuery`,
  `DecideSimilarPersonCommand`, `CancelEmployeeDraftCommand`, `DeleteEmployeeDraftCommand`, `EmployeeDraftRules`, `SimilarPersonMatcher`, `EmployeeFormViewModel`, şirket saat dilimi istemcisi,
  taslak uçlarında kiracı geneli denetimi ve uç tarama testi; çözülemeyen taslakta ileti ve iptal düğmesi (AC-90).
- **Kapsam dışı:** "Ek iş bilgileri", adres, evrak, hassas alanlar; "Sistem kullanıcısı" (hepsinin kapalı yeri DL-10'de); gönderme düğmesi
  DL-4'e dek çizilmez.
- **Tek başına kabul:** taslak ekrandan açılır, kaydedilir, iptal edilir; benzer kişi için çalışanlar deneme aracından gelir. "Gönderme kapalı"
  maddeleri kontrol adımının "hazır değil" sonucuyla ölçülür; düğmenin kendisi DL-4'te yeniden ölçülür.
- **Ajan:** `frontend-ui-ux`, `backend-architect`, `l10n-agent`. **Tahmin:** 9–15 saat (yaklaşık 52 dosya; sürüm 10'da 6,5–10,5; artış AC-99'un dizinleri, menü bağının yerel ölçümü ve 1–2 saatle taslak silmedir (AC-104), tahmin); adım rozeti DL-10'dedir. Artış 0,5–1 saattir (tahmin): iki uçta durum denetimi, AC-94'ün depo testi ve yarış koşuları. DL-4'ün tahmini düşürülmedi; ara durumlar ve onların yarışı orada ölçülür.

### DL-10 — Bütün alanların yeri ve form tasarımı

> Önceki taslaklardaki adı DL-3b idi. Dağıtım kapısı dilim adında yalnız sayı okur; ad bu yüzden değişti, iş aynıdır. Sırası DL-3'ten hemen sonradır.

- **Ön koşul:** DL-3; sürüm 11'in onayı. DL-1…DL-3 PR'ına girmez; DL-4 bu dilimi DL-12 üzerinden bekler. Dış iki iş, ilgili ekranı bekletir: onay penceresine "açık kal" seçeneği (`_GlobalConfirmation.cshtml`, CT · Destek; sahibin ortak dosya izni) ve ortak geçmiş çizgisi (CT · Toplantılar).
- **Değişecek:** `_Form.cshtml`, `_FormStepPerson`, `_FormStepJob`, `_FormStepContact`, `_FormStepReview`, `form.js`; profil (`Details.cshtml` ve parçaları); liste ("Hesap" sütunu); ortak `required-fields-tracker.js`; form, profil ve liste dil dosyaları (7 dil); `EmployeesController.cs` ve `EmployeeFormViewModel.cs` (yalnız ayarın sayfaya taşınması). **Yeni:** ortak `_StepList` ve `PreviewField` ("Repo Scope"; sahibin ortak dosya izniyle), `_FormStepPersonal`, `_FormStepBackground`, `_FormStepDocuments` ve profil bölümleri.
- **Kapsam dışı:** alanların çalışması, sunucu, model, yeni izin, gönderme ve onay düğmeleri.
- **Kullanılan ortak parçalar:** yukarıdaki "Ortak parçalar" maddesi, ortak sayaç, onay penceresi, `showToast` ve `_TabCard`.
- **Kabul:** AC-26, AC-98, AC-102, AC-103; AC-105'in DL-10 satırı; AC-106…AC-109 ve AC-111'in ekran bölümü. **Ajan:** `frontend-ui-ux`, `l10n-agent`. **Tahmin:** 9,5–16 saat (tahmin; 0,5–1 saati AC-98 ve AC-57'nin bütün ekranlardaki sözü; 3,5–5,5 saati AC-106…AC-109 ve AC-111'in ekranlarıdır; 0,5–1 saati alan kartının Toplantı ekleri; yaklaşık 90 metin × 7 dil, bir bölümü bugün vardır ve testler dahil; 0,5–1 saati canlıda gizleme, yaklaşık 1,5–2,5 saati ortak parçalar ve `_TabCard` geçişidir).

### DL-11 — Değer kuralları, zaten çalışan aday, listede şirket (sunucu)

- **Ön koşul:** DL-3; sürüm 11'in onayı; AC-95 ve AC-99 kodu (aynı dosyalar, aynı sohbette arkasından). DL-10'un ilgili ekranları bunu bekler. DL-1…DL-3 PR'ına girmez.
- **Değişecek:** `EmployeeDraftRules.cs`, `PatchEmployeeDraftValidator.cs`, `DraftChecker.cs`, `SimilarPersonDecision.cs`, `DecideSimilarPerson*`, `EmployeeDraftSession` (zaten çalışan adayın kimliği, karardan önce yazılan ad), `SearchEmployees*`, `GetEmployeeDraftSummaryHandler.cs`, `EmployeeMasterContracts.cs`, `DraftResponseReader.cs` (tarihin kimden geldiği), anahtar yenileme (önce yazılan doğum tarihi); web'de `EmployeesController.cs` (yalnız iki şirket adresinin izni, AC-113).
- **Kapsam dışı:** gönderim, onay sayfası, yeni izin, şirkete göre veri kapsamı (A-20).
- **Kabul:** yukarıdaki tablo. **Ajan:** `backend-architect`; inceleme `testing-agent`. **Tahmin:** 6,5–11 saat (1,5–2,5 saati AC-111, önce yazılan doğum tarihinin şifrelenmesi ve yenilenmesi dahil; 0,5–1 saati AC-109'un dizin adayı; 0,5 saati gizli tarihin denetim sonucu; 1–2 saati AC-112 ve AC-113).

### DL-12 — İş e-postası yok

- **Ön koşul:** DL-10, DL-11; taslak silme (AC-104; AC-115'in silme koşusu ona dayanır); çizimin sahipçe ayrıca onaylanması (bugün çizilmedi). 10 Ocak kapsamında değildir; DL-4'ten önce biter.
- **Kapsam:** taslakta ve çalışanda `HasNoWorkEmail` (Entity Fields, varsayılan yanlış); koşullu zorunluluk; konu kişi kuralına kişisel e-posta (taslak iptali ve silme burada, gönderme ve aday DL-4'te, onay DL-5'te, başlamadan iptal DL-6'da, hesap bağlama DL-8'de kullanır); üç görünümde "Yok"; yedi dil.
- **Pozisyon:** elle atanmış kişinin aynı kişi olduğu iş e-postasıyla bulunur; iş e-postası yoksa pozisyon dolu sayılır. Bu bilinen sınırdır.
- **Ajan:** `backend-architect`, `frontend-ui-ux`, `l10n-agent`; inceleme `security-agent` (zorunlu). **Tahmin:** 6,5–11 saat (çizim ve metin 1–2, form ve kural 3–5, konu kişi 2,5–4 saati DL-4 ve DL-5'teki kullanımıyla).

### DL-4 — Onaya gönderme ve geri çekme

- **Ön koşul:** DL-3, DL-12; Ö-1, Ö-2, Ö-3 (Ö-5 DL-3 ile gelmiştir); A-2, A-5, A-14, **A-17**.
- **Erken yazma istisnası [öneri; iki onaylayanın kararı].** DL-10, DL-12, AC-95 ve AC-99 kodundan sonra, Ö-1, Ö-2 ve Ö-3 beklenmeden yalnız iki parça yazılabilir: (1) kilit ve durumlar, gönderim denetimleri, yarıda kalanı sürdüren iş ve geçmiş; (2) gönderme, geri çekme ve kilitli form ekranları. Dış çağrılar arayüzün arkasında kalır, sahte sunucu yalnız testtedir; motor, kayıt kodu ve kimlik istemcileri ön koşullar ana dala girmeden yazılmaz. Gönderme ucu 409 döndürmeye devam eder, düğme çizilmez. Bu kod DL-4 kabulü sayılmaz; DL-4'ün hiçbir maddesi onunla kapanmaz.
- **Kilit önce gelir.** `PATCH` ve benzer kişi kararının durum denetimi DL-3'te gelir (AC-94). Gönderme ucu bu denetim olmadan **açılmaz**. DL-4 yeni ara durumları (`Submitting`, `PendingApproval`, `Withdrawing`) iki uçta da ölçer: 409, taslak ve geçmiş değişmez (AC-27, AC-31).
- **Değişecek:** `SubmitEmployeeDraft*`; `CancelEmployeeDraftHandler` (geç açılan işi kapatma; süreç sahibinin takılı isteği iptali); `Infrastructure/Workflow/GatewayWorkflowStartClient.cs` yerine güvenilir istemci (bugünkü kayıtlı
  değil ve genel uca gidiyor).
- **Yeni:** `WithdrawEmployeeDraftCommand` ve iki sistem kesinleştirme komutu; aday ve kayıt kodu istemcileri; iş akışı belirteci; niyetleri kesinleştiren arka plan işi. FU06'nın
  kapsam dışı bıraktığı iki parça da buradadır ve MOD-0023 sahibinin XMC-001 iznini ister: `Seed/workflow-templates/product-identity-templates.json`
  içinde kısıtlı işe giriş şablonu ve `TrustedWorkflowStartAuthorization:Entries` ayarında İK girdisi (depoda geliştirme ayarı; canlı değeri ayrı işletim işidir).
- **Sabit neden kodları** (şablonda; kiracıya kapalı): `HIRE_APPROVED`, `HIRE_REJECTED`, `HIRE_WITHDRAWN` ve Görev Merkezi'nin gönderdiği
  `WORKCENTER_APPROVE`, `WORKCENTER_REJECT`, `WORKCENTER_DELEGATE`.
- **Kapsam dışı:** karar işletme (motorda verilmiş karar, DL-5 gelene dek isteği kilitli bekletir; bu yüzden DL-4, DL-5 olmadan kullanıma açılmaz); hatırlatma ve süre aşımı.
- **Ajan:** `backend-architect`; AC-96 ekranı için `frontend-ui-ux`, `l10n-agent`; ortam ayarı adları için `integration-agent`; inceleme `security-agent`. **Tahmin:** 10–15 saat (yaklaşık 55 dosya; sürüm 10'da 8,5–12,5; artış AC-96 ve gizli doğum tarihinde gönderimdir (AC-106), tahmin;
  motorun dört yanıtı, geç açılan iş, takılı istek ve yarıda kalma testleri).

### DL-5 — Onay sayfası ve kararın işletilmesi

- **Ön koşul:** DL-4; Ö-4a, Ö-4b (işlem anahtarı kuralıyla), Ö-10; Ö-5 DL-3 ile gelmiştir.
- **Yeni:** `Approval.cshtml`, `approval.js`, dil dosyaları; `DecideEmployeeDraftCommand`, `BeginEmployeeDraftDecisionCommand`,
  `ApplyEmployeeDraftDecisionCommand`, `GetEmployeeDraftApprovalQuery`; kararı okuyan arka plan işi; kişi açma istemcisi; dizin ve şirket istemcilerinin servis kimliği yolu; kiracı kilidi.
- **Kapsam dışı:** motorun kendi ekranları, "bilgi iste", devir düğmesi.
- **Ajan:** `backend-architect`, `frontend-ui-ux`, `l10n-agent`; inceleme `security-agent`. **Tahmin:** 11,5–19 saat (yaklaşık 42 dosya; artış AC-109, AC-110, AC-117, gizli doğum tarihinde karar ve onay penceresidir;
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
- **Bağlama anahtarının kapatılması:** bağlama kesin ret alırsa (onayda ya da profilden) HCM vazgeçmeden önce aynı anahtarı `linkOperationKey` olarak verip çözme ucunu çağırır. Kimlik servisi anahtarı kapatır; zaman aşımına uğramış ilk istek sonradan ulaşsa da bağ kuramaz. Kapatma bitmeden iş `Rejected` olmaz ve istek taslağa dönmez.
- **Kimlik servisinin yanıtları:** çözmede yalnız `ACCOUNT_NOT_FOUND` kodlu 404 tamamlanmış sayılır; başka 404 sayılmaz, iş bekler ve sağlık denetimi uyarır. 503 (`LINK_STORE_UNAVAILABLE`, `LINK_AUDIT_UNAVAILABLE`, `LINK_CONTENTION`, `LINK_RESULT_UNKNOWN`) geçicidir, aynı anahtarla yinelenir. Kod adları Ö-7'nin paketinden gelir; orada değişirse burada da değişir.
- **Kapsam dışı:** hesap açma ve kapatma, rol verme, bağı profilden kaldırma, dizindeki elle pozisyon atamasını değiştirme.
- **Ajan:** `backend-architect`, `frontend-ui-ux`; inceleme `security-agent`. **Tahmin:** 5–8 saat (yaklaşık 24 dosya; artış AC-116, AC-114 ve AC-115'in hesap koşuları ve kimlik servisinin yanıtlarıdır).

### DL-9 — Çalışan özeti okuma (İzin için)

Sahip kabul etti (A-12, 2026-12-24). İzin (MOD-0280-FU02) aktif çalışana, hesap bağına ve bu uçlara dayanır:
talep gönderme ve hak girme onlarla açılır.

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
| DeleteEmployeeDraftCommand | hcm.employee-draft.deleted | EmployeeDraftSession | b | Yalnız kayıt kimliği | — |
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
- **Her komut iki arayüzü taşır:** `ICentralAuditRegulated` (ret kaydı, Control Tower kararı, 2026-12-24; istisnasız tablodaki 18 komut) ve `ICentralAuditEventName` (tablodaki olay adı). İkisi de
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
  *Kalan iş:* yapısal günlük merkezi izin yerine geçmez. Ortak kayda alan eklemek MOD-0021'in **ayrı işidir** (iş kimliği TBD, sahibi TBD; canlıdan önce belirlenir, A-19).
  *Canlı kuralı:* o iş bitene ya da iki onaylayan bu hâli **ayrı ayrı ve yazılı** kabul edene kadar komut canlıda çalıştırılmaz, `RenewalEnabled` kapalı kalır. O süre içinde yeni anahtar eklenip güncel yapılabilir, ama eski kayıtlar yenilenmez ve eski anahtar ayardan çıkarılamaz. Ayrıca AC-95 kapanmadan `RenewalEnabled` gerçek veride açılmaz, aşağıdaki acil yol dahil.
  *Yasak nasıl kalkar:* **bu paketin onayı bu kabul değildir.** İki onaylayanın her biri bu konuda ayrı söz verir; söz `execution/approvals/approvals.tsv` notunda ya da iş defterinde tarihiyle durur.
  *Anahtar sızarsa:* komut acil durumda da ancak iki onaylayanın o olay için yazılı sözüyle çalıştırılır; genel kabulün daha önce verilmiş olması beklenmez. Koşunun günlük satırları (parti satırları ve bitiş sayımı) kanıt olarak saklanır, saklandığı yer sözün yanına yazılır.
- **İptal edilen işe giriş:** merkezi denetim kaydına yalnız "iptal edildi" (durum ya da sonuç kodu) yazılır; gerekçe, ad ve alan değerleri yalnız Çalışan Geçmişi'ndedir (AC-101). Yukarıdaki tablo buna uyar, değişmedi. Bu hâlin kabul biçimi açıktır (A-23).
- **Okuma izi:** bu sürümde okuma satırı yoktur (A-13).
- **Reddedilenler:** işleyicinin reddini `ClassifyFailure` sınıflar; ortak tek işlev; durum koduna, özel duruma ve komutun sistem komutu olup olmadığına bakar. Nedenler kataloğa yazılır:
  - `Denied`: 403 ve 404 (`HCM_ACCESS_REFUSED`; sahip olmayan ile bulunmayan aynı yanıtı aldığı için ayrılmaz).
  - `Failed`: 409 (`HCM_CONFLICT`), 503 (`HCM_DEPENDENCY_UNAVAILABLE`), beklenmeyen hata (`HCM_UNEXPECTED`), çözülemeyen şifreli alan (`HCM_PROTECTED_FIELD_UNREADABLE`), DL-1…DL-3'te gönderme (`HCM_SUBMIT_NOT_ENABLED`).
  - Yazılmaz: 400 biçim hatası (doğrulama davranışı ileticiden önce koşar) ve arka plan işinin yeniden deneyeceği geçici hata ile bekleme; yoksa her deneme satır üretirdi.
  - *Sınırlar:* ret satırı işlemin **dışında** yazılır, yazılamazsa yanıt değişmez, günlüğe düşer; nesne kimliği taşımaz. Uç hattında verilen yetki retleri
    bu kataloğun dışındadır.
- **Niyet ve kesinleşme ayrı satırdır.** Kesinleştirme komutunu düğmenin çağrısı da arka plan işi de aynı yoldan çalıştırır; aktör ilkinde kullanıcı,
  ikincisinde sistemdir. Durum zaten kesinleşmişse komut yazmaz, `DeclareNoChange` ile döner ve satır bırakmaz. Ortak iletici bir komut çalıştırmasında tek olay yazar (`CentralAuditCommandRunner`); bu yüzden niyet
  komutu yalnız niyeti yazıp biter, dış çağrıyı ve kesinleştirme komutunu ortak uygulama servisi sürer. Aradaki ilerleme işaretleri (`AppliedPersonId` gibi) ayrı satır bırakmaz.
- **Sistem adımları:** kapsam işlenen kayıttan (kiracı) ve sabit sistem aktöründen gelir; kapsam çözülemezse iş komutu hiç başlatmaz; dayandığı onay işi kimliği yazılır.
- **Defter:** `tests/architecture/audit-ledger/Diten.HcmService.md` içindeki sekiz borç komutundan beşi (doğrulama, inceleme, karar alma,
  iki deneme verisi) silinerek, üçü (Create, Patch, Submit) yola bağlanarak kapanır (Submit için ayrıca uç komutu göndermeye başlar). `## İzler`'deki aday satır (`hcm-taslak-denetimi`) dayandığı servisle birlikte kalkar, yerine
  `hcm-merkezi-iletim` (b, işaret, `ICentralAuditDeclaration`) gelir; aynı satır testteki `AcceptedTrails`'e de girer.

## Page Help (UXH-001)

- Liste ve profil için kod `EMPLOYEEMASTER`; form ve onay sayfasının kodu yazılırken `page-help-and-keyboard` kuralına göre seçilir. Her
  kod için `Help.{KOD}.Purpose`, `.Audience`, `.Step{n}`, `.Step{n}Title`, yedi dilde.
- Tur: **tur yok** (beş akıştan biri değil).

## Open Decisions (Owner)

| No | Ne zaman gerekir | Karar | Öneri |
|---|---|---|---|
| A-13 | DL-1 öncesi | Doğum tarihi, kişisel e-posta ve telefon nasıl korunur (ayrıntı aşağıda) | **KARAR (sahip, 2026-12-25):** «önerin ok» (soru: "Üç bilgi şifreli saklansın mı?"). Üç alan veritabanında şifreli saklanır; doğum tarihi ve kişisel e-posta için anahtarlı arama özeti vardır ("Şifreli alanlar"). Sahibin 2026-12-24 kararının («ayrı izin yeterli») **yerine geçer**; isteyen ikinci onaylayandır. Kalanı değişmez: ayrı izin (`view_sensitive`) sürer, okuma reddi ve okuma izi bu sürümde yok, BL-673 verileri gelmeden ikisi de zorunlu olur, gerçek veriden önce disk şifrelemesi yine doğrulanır |
| A-18 | **DL-1 canlıya çıkmadan**; kodu ve yerel kabulü bekletmez | Canlı anahtarı kim üretir, ikinci kopyayı kim saklar, ne sıklıkta değişir | **SAHİP KARARI BEKLİYOR.** Öneri sahibe depo dışında sunulur; karar ve tarihi iş defterine yazılır. Değişim: yılda bir ve sızıntı şüphesinde hemen |
| A-19 | **Canlıdan önce**; DL-1'in kodunu ve yerel kabulünü bekletmez | Ortak denetim kaydına koleksiyon, sayı ve anahtar sürümü alanı ekleyen MOD-0021 işinin sahibi kim; iş bitene kadar yenileme yapısal günlükle canlıda çalışsın mı | **AÇIK.** İşin sahibi ve kimliği TBD. Yasak iki onaylayanın ayrı yazılı sözüyle kalkar; paket onayı bu söz değildir ("Audited Events", canlı kuralı) |
| A-8 | DL-1 öncesi | Merkezi denetim kategorisi | **KARAR (sahip, 2026-12-24):** Var olan `MasterData`; yeni kategori açılmaz |
| A-4 | DL-2–3 öncesi | İK rolleri bütün şirketleri görür mü; üç yeni izin anahtarı | **KARAR (sahip, 2026-12-24):** Evet, yalnız açıkça verilen izinle. `cancel-any-draft` da kalsın: sahibi ayrılmış taslak aynı kişinin yeni girişini kilitler (X1); yükü tek izin denetimidir |
| A-6 | DL-2–3 öncesi | Taslaklar listede görünür mü | **KARAR (sahip, 2026-12-24):** Evet, prototipteki gibi; düzenleme yalnız sahibindedir |
| A-10 | DL-2–3 öncesi | Çalışan türü, sözleşme türü ve çalışma biçimi listesi nerede durur (eski K-7) | **KARAR (sahip, 2026-12-24):** İlk sürümde modülde sabit; kiracının ekleme yapması MOD-0048 ile sonra |
| A-1 | Şimdi (başka modül işi) | Kullanıcı ↔ kişi bağını hangi modül tutar (eski K-1); sonradan bağlama ikinci onay ister mi | **KARAR (sahip, 2026-12-24):** MOD-0360, kullanıcı kaydında `PersonId` (Blueprint bu bağı orada sayar). Bağ yetki vermediği için ikinci onay istenmez |
| A-2 | Şimdi (başka modül işi) | Onay dilimi FU06 DL-4 ve DL-5 bitmeden çıkar mı | **KARAR (sahip, 2026-12-24):** Hayır. Gerekçe ve ad yalnız bu modülde kalmalıdır; bunu o iki dilim sağlar |
| A-5 | Şimdi (başka modül işi) | Çalışan kodunun üç harfi ve öneki; numara ne zaman alınır | **KARAR (sahip, 2026-12-24):** `EMP`, şirketten bağımsız grup öneki (`{GRUP}-EMP-000042`; kural tablosunda çakışma görülmedi). Numara ilk gönderimde ayrılır, onayda görünür; iptal edilen istek sırada boşluk bırakır |
| A-12 | Şimdi (başka modül işi) | İzin için okuma dilimi (DL-9) yapılacak mı, kaç uçla | **KARAR (sahip, 2026-12-24):** Evet, defter İzin'i de 10 Ocak'a koyduğu için; önce iki uç, eşitleme ucu ardından |
| A-14 | Şimdi (başka modül işi) | Kiracı yöneticisi (Admin) onaylayıcı adayı olabilir mi | **KARAR (sahip, 2026-12-24):** Kendiliğinden hayır: adaylık kiracı geneli izni de ister. Kiracı bilerek verirse olur |
| A-15 | Şimdi (başka modül işi) | "Sistem kullanıcısı" formda mı kalsın, yalnız profilden mi bağlansın | **KARAR (sahip, 2026-12-24):** Formda kalır (bugünkü sahip isteği). Öteki seçeneğin kazancı: onaydaki bağlama ve geri alma adımı kalkar. Kaybı: hesap sonradan, ayrı adımla bağlanır; ad ve e-posta kendiliğinden dolmaz |
| A-17 | **Şimdi (Ö-1 için)** | İK uzmanı isteği göndersin diye ona motorun genel "onay başlat" izni mi verilsin, yoksa motor yalnız İK'nın gönderme iznine mi baksın | **KARAR (sahip, 2026-12-24):** seçenek 1, yalnız İK'nın gönderme izni; aşağıda |
| A-16 | DL-7 öncesi | Görev Merkezi satırında "Onayla" kalsın mı | Kalır (prototip). Öteki seçenek yalnız "Aç ve incele": kazancı, herkesin özeti görerek onaylaması ve tek karar yolu; kaybı, bir tık fazlası |
| A-3 | Gerçek kullanımdan önce (DL-6) | Yanlış onaylanmış, başlamış çalışan nasıl düzeltilir (BL-677 gelene dek) | Seçenek 1; aşağıda |
| A-11 | Gerçek veriden önce | İptal edilmiş ya da silinmiş taslaktaki kişisel veri ve istekte saklanan dizin adayı bilgisi (`SeenDirectoryCandidates`) ne kadar saklanır | Süre hukukça belirlenir; o güne dek silinmez. İstek özeti `view` ve kiracı geneli izinle, doğum tarihi ve iletişim ayrıca `view_sensitive` ile, geçmiş ve nedenler `view_status_history` ile görünür |
| A-21 | DL-3'ün bu parçası öncesi | Hiç gönderilmemiş taslağı sahibi silebilir mi | **SAHİP: EVET (2026-12-28; çizim 8, madde 1.5 için: "Tam okey, bu da doğru."; CT · 4Modul defter 755).** İkinci onay bu metnin onayıyla verilir; ondan önce kod yazılmaz. Kural: hiç gönderilmemiş taslak gerekçesiz, kısa bir soruyla silinir (yumuşak silme). En az bir kez gönderilmiş taslak gerekçeyle iptal edilir ve listede kalır. `cancel-any-draft` değişmez. Saklama süresi A-11'dedir |
| A-23 | **10 Ocak'tan önce**; bu metnin onayını ve kodu bekletmez | İptalin ayrıntısı merkezi denetim kaydına mı eklensin, yoksa iki onaylayan bugünkü hâli yazılı mı kabul etsin | **AÇIK.** *Öneri:* yazılı kabul. Merkezi satırda olay, durum, yapan, zaman ve kayıt kimliği vardır; gerekçe aynı kimlikle Çalışan Geçmişi'nden bulunur. Öteki seçenek MOD-0021'de ayrı iştir: ortak kayıtta gerekçe alanı yoktur, serbest metin kişisel veri taşıyabilir. Paket onayı bu kabul değildir |
| A-22 | DL-8 öncesi; bu metnin onayını ve 10 Ocak'ı bekletmez | Hesap aramasında ad Çince yazılmışsa iki karakter yetsin mi | **AÇIK.** *Öneri:* evet; aranan metin yalnız Çince (Han) karakterlerinden oluşuyorsa en az iki karakter. Neden: Çince adların çoğu iki ya da üç karakterdir, üç karakter şartı bir bölümünü aranamaz kılar. Karar gelene dek herkes için en az üç harftir; değişirse Ö-7'nin paketi de değişir |
| A-7 | Sonra | Kişisel e-posta ve telefon profilden düzeltilsin mi | Evet: iki alan, tek komut, geçmişe yazılır. Karar gelene dek salt okunur ve dilimlerde yoktur |
| A-9 | Sonra | Hatırlatma, süre aşımı, "bekleyen işler" sayfası ve K30 bildirimleri ilk sürüme girer mi (defterde sahip kararı yok) | Hayır. Karşılığı olmayan iki bildirim: **taslağı başkasınca iptal edilen sahibine haber** ve **başlamadan iptalde İK onaylayıcılarına haber**; ikisi de yalnız listede ve geçmişte görünür |
| A-20 | Sonra; bu sürümün kapsamında değil | Üç görünüm açılsın mı, hangi alanlarla: çalışan **kendi** profilini (DL-9'un özeti dışında), yönetici **ekibini** (yalnız doğrudan bağlılar ya da bütün alt zincir), İK rolü yalnız **kendi şirketini** görür | **AÇIK, sahip kararı.** Karar gelene dek üçü de yoktur ve hiçbir dilim yazmaz; Runtime Constraints 2 geçerlidir |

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
2. **Genel izni vermek (seçilmedi).** Kod değişmez; İK uzmanı satırına `platform.workflow.instances.start` girer. Seçilmemesinin nedeni: izin bu modülün
   ihtiyacından geniştir.

**A-3 seçenekleri**

1. **Hatalı kayıt kapatma (öneri).** Bir kullanıcı (`change_status`) nedenle ister, **başka** bir kullanıcı (`approve`) bu modülde doğrular;
   istihdam "İptal edildi (kayıt hatası)" olur, pozisyon boşalır, çalışan kaydı ve numara kalır; doğrusu normal yoldan yeniden girilir.
   Yanlış **ad ya da doğum tarihi** bununla düzelmez. Süreç K2 ve X5'e istisnadır. Tahmin 2–3 saat; kabul edilirse DL-6'ya kabul
   maddeleri ve denetim satırıyla eklenir.
2. **Elle veri düzeltme.** Kayıt başına yazılı karar, deneme koşusu, öncesi ve sonrası saklanır, geçmişe satır eklenir. Ekran istemez; ama canlı
   veriye elle dokunur ve sayı artınca yürümez.

**"Gelmedi" (A-3 ile birlikte karar).** Başlangıç günü gelen istihdam kendiliğinden aktif olur; kişi hiç gelmediyse bugün kapatacak yol yoktur. *Öneri:* seçenek 1'e "Gelmedi" nedeni eklenir: aynı iki kişilik yol, istihdam kapanır, pozisyon boşalır, numara kalır. Ek tahmin 0,5–1 saat. Erteleme bu sürümde yoktur.

## Ready-for-dev Checklist

İşaretsiz satırlar bu metnin onayını beklemez; her biri kendi satırında yazan adımdan önce kapanır. Kapandıklarında bu dosyada **işaretlenmez** (metin değişirse onay düşer): kanıtı ve tarihi iş defterine yazılır. Açık bir karar bir kuralı ya da kabul maddesini değiştirirse yeni sürüm ve yeni onay ister; değiştirmezse yalnız iş defterine yazılır.
Bu metnin incelemesi `execution/approvals/reviews.tsv`, onayı `execution/approvals/approvals.tsv` satırındadır; burada ayrıca işaretlenmez.

- [x] Front matter, layout, dosya düzeni, doğrulama, hata yolları, yetki, Gateway, denetim ve dilim bölümleri yazıldı
- [x] Kimlik ön kontrolü çıkış 0 (2026-12-24)
- [x] A-13 kararlı: üç alan şifreli saklanır (sahip, 2026-12-25); 2026-12-24 kararının yerine geçer
- [ ] A-18 kararlı; canlının iki anahtarı kondu, ikinci kopyaları yerinde; DL-1 canlıya çıkmadan önce (kod yazımını bekletmez)
- [ ] Canlının ortam adı `Production`'dır; ölçüldü, DL-1 canlıya çıkmadan önce
- [x] A-8, A-4, A-6, A-10, A-1, A-2, A-5, A-12, A-14, A-15 kararlı (sahip, 2026-12-24)
- [x] A-17 kararlı (sahip, 2026-12-24)
- [ ] MOD-0023-FU06'nın yeni sürümü (A-17) incelendi ve onaylandı; Ö-1'in FU06 DL-4'ünden önce
- [ ] A-23 kararlı: 10 Ocak'tan önce, iki onaylayanın yazılı sözüyle ya da MOD-0021 işiyle
- [ ] A-3 kararı DL-6'dan, A-16 kararı DL-7'den önce
- [x] `hcm-merkezi-iletim` izinin `AcceptedTrails`'e eklenmesi Control Tower'ca kabul edildi (2026-12-24)
- [x] Ret denetimi: bütün yazma komutları `ICentralAuditRegulated` taşır (Control Tower, 2026-12-24)
- [ ] Yerel ve canlı Mongo'nun çoğaltma kümesi (replica set) olduğu ölçüldü; canlı ölçüm iki onaylayanla birlikte, DL-1 canlıya çıkmadan önce
- [ ] Canlıda açık hassas değer taşıyan eski kayıt sayısı `count-legacy.json` ile, sahibin ayrı izniyle ölçüldü ve sıfır; DL-1 canlıya çıkmadan önce
- [ ] Yenileme komutunun denetim satırı: ortak kayda alan ekleyen iş bitti ya da iki onaylayan yapısal günlükle yetinmeyi ayrı ayrı, yazılı ve tarihli kabul etti (`approvals.tsv` notu ya da iş defteri; paket onayı yerine geçmez); ondan önce canlıda `RenewalEnabled` açılmaz, sızıntıdaki acil yol dışında; AC-95 kapanmadan gerçek veride açılmaz, acil yol dahil
- [ ] A-19: MOD-0021 işinin sahibi ve kimliği belirlendi; canlıdan önce
- [ ] **Canlı koşulu:** canlıdaki her şirketin saat dilimi dolu (Zaman Kaydı Ayarları, MOD-0280-FU01 DL-11); ilk gerçek çalışan girilmeden önce tek tek bakılır, yeni şirkette yinelenir. Boş şirkette kod kiracının saatiyle sürer, ama CRM "bugün"ü şirketin ülkesinden bulacağı için (MOD-0155-FU11) iki ekran farklı gün gösterebilir
- [ ] DL-1, DL-2, DL-3, Ö-9 ve eski menü bağının kaldırılması aynı yayına bağlandı; Ö-6 (FU36) onlardan önce ana dalda, canlıda kimlik servisi Platform'dan önce; yayından önce
- [ ] `tests/ui-compliance-baseline.tsv`'ye iki yeni satır için sahibin ayrı izni: ilki DL-2, ikincisi DL-3 birleştirme isteğinden önce
- [ ] Gerçek çalışan verisinden önce canlı veritabanı ve yedek diskinin şifreli olduğu doğrulandı; alan şifrelemesi bunun yerine geçmez, ad, soyad ve iş e-postası açık kalır
- [x] Patch denetim satırındaki AUD-001 §3 sapması paket sahibince kabul edildi (2026-12-24, A-8 ile)
- [ ] Ö-1…Ö-10 için XMC-001 izinleri kayıtlı, Ö-1 taşıma yolu belli; her Ö işinin kendi kodu başlamadan önce
- [ ] `EMP` satırı kayıt kodu kuralına sahip onayıyla girdi; DL-4'ten (Ö-2) önce
- [ ] Süreç belgesindeki farklar süreç sahibine iletildi; DL-3 kabulünden önce
- [ ] `execution/domains/human-capital-management/domain-config.md` ("yalnız P2 dilimi onaylı" cümlesi) bu pakete göre güncellendi; DL-1 birleştirme isteğinden önce
- [ ] `module-id-registry.md` ve `module-implementation-status.md` satırları Control Tower'ca denetlendi; DL-1 birleştirme isteğinden önce
- [x] Sürüm 6–10'un bağımsız incelemeleri UYGUN ile kapandı (2026-12-24 ve 2026-12-25; kayıtları Control Tower'dadır), içerikleri bu metindedir
- [ ] Model bağlama hatasının `Response<T>` eşlemesi (DL-1, "Hata eşlemesi") DL-1 birleştirme isteğinden önce ölçüldü
- [x] Sahibin 2026-12-28 ve 2026-12-29 kararları metne işlendi, açık kalan kararlar "Open Decisions" tablosundadır; hiçbiri bu metnin onayını bekletmez
- [ ] Bağımsız inceleme, onaydan önce yazılmış liste ve profil kodunu da kapsadı (DL-2, "Önceden yazılmış kod"); birleştirme isteğinden önce
- [ ] **Gerçek veri koşulu (AC-99 ve liste süresi):** arama dizinleri kuruldu, liste süresi ölçülüp yazıldı; ilk gerçek veriden önce
- [ ] **Gerçek veri koşulu (AC-95):** özeti duran, metni silinmiş alan kuralı kodda kapandı; ilk gerçek veriden ve yenileme komutunun herhangi bir gerçek veride koşmasından önce (DL-1 kabulünü bekletmez)
- [ ] **Gerçek veri koşulu (A-11):** iptal edilmiş ve silinmiş taslağın, ayrıca saklanan dizin adayı bilgisinin saklama süresi belirlendi; ilk gerçek veriden önce

### Yetki ve kişisel veri değişiklikleri

Liste sürüm 9'dan sonra gelenleri sayar. Sürüm 5'ten 9'a gelen yetki ve kişisel veri kuralları da bu onayın kapsamındadır: "Şifreli alanlar", "Authorization Convention", "Runtime Constraints" 1, 2 ve 8; A-1, A-4 ve A-13. İki onaylayan bu listeyi sürüm 11'in tek onayında görür; satır satır ayrı onay istenmez.

| Değişiklik | Yeri |
|---|---|
| Metni silinmiş gizli bilgi boş gösterilmez, hata verir; taslağın tamamı kapanır | AC-95 |
| Menü bağını yalnız kiracı geneli izni taşıyan görür | AC-100 |
| İptalin ayrıntısı yalnız Çalışan Geçmişi'nde; merkezi denetimde yalnız "iptal edildi". Kural bu metnin onayıyla gelir; merkezi kaydın bu hâlinin kabulü ayrıca verilir (A-23) | AC-101 |
| Formdaki şirket araması çalışan ekleme izni ister | AC-113 |
| Hesap aramasında e-posta görünür; davetli hesap seçilebilir | AC-116 |
| "İş e-postası yok": konu kişi kişisel e-postayla da aranır | AC-114, AC-115 |
| Sahibi, hiç gönderilmemiş taslağını silebilir | A-21, AC-104 |
| Göremediği doğum tarihine bağlı denetim sonucu kullanıcıya dönmez | AC-106 |
| Konu kişi kendi taslağını silemez | AC-104 |
| Gizli bilgisi okunamayan taslağı sunucu da silmez | AC-104 |
| Yalnız dizinde bulunan adayın adı, numarası ve durumu taslakta saklanır; saklama süresi açık koşuldur | AC-109 |
| Kullanıcının önce yazdığı doğum tarihi taslakta ikinci bir değer olarak, **şifreli** saklanır; karar dönünce geri yazılır, hiçbir yanıtta dönmez | AC-111 |
| E-postası bilinmeyen kişi onaylayamaz, geri çevirebilir | AC-117 |
| E-postası okunamayan kişi onaylayıcı adayı olamaz | AC-96 |
| Kararda bakılan adayların adı, numarası ve durumu istek özetini görene ve onaylayana görünür | AC-109 |
| Listede şirket görünür; şirketleri görme izni olmayana "Görme yetkiniz yok" yazar | AC-108 |
| Kullanıcının önce yazdığı ad ve zaten çalışan adayın kimliği taslakta saklanır | AC-107, AC-111 |
| Eksik izinde "Görme yetkiniz yok" yazar; izin adı ve kodu ekrana çıkmaz (AC-57 değişti) | AC-57, AC-98 |
| Onay sayfası bağlanacak hesabın adını ve e-postasını gösterir | DL-8, "Hesap arama" |
| DL-4'ün erken yazma istisnası | DL-4 |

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
  `ReturnReasonCode` yazılır; bağ yalnız `AccountLinkedByDecision` ise çözülür, bağlama kesin ret aldıysa anahtarı kapatılır (DL-8); kişi yalnız `PersonChangedByDecision` ise **ve** kiracı kilidi altında açık istihdamı olmadığı görülürse
  pasifleştirilir. Telafi bitmeden istek taslağa dönmez; dönen yazma `ApplyStage`'i de boşaltır. Böylece aynı kişiye ikinci istek araya giremez. Dönüşte `AppliedPersonId` kalır: sonraki onay aynı kişiyi etkinleştirir. Ad değişmişse
  ya da "Aynı kişi" ile başkası seçilmişse eski kişi pasif kalır, alan yeni kişiyle değişir.
- **Başlamadan iptal ve hesap bağı:** niyet `EmployeeExternalOperation`'dadır; düğme çağrıyı hemen yapar, yarıda kalanı arka plan işi aynı anahtarla sürdürür.
  - *Tek iş:* kişinin bekleyen işi varken yeni işe alım onayı, iptal ya da bağ önce onu kesin yanıtla bitirir. Kişi kapatılmadan hemen önce, kiracı kilidi altında, açık istihdamı ya da süren onayı
    olmadığı yeniden görülür; varsa ve hiç çağrı gönderilmemişse iş `Skipped` olur, gönderilmişse iş bekler ve sağlık denetimi uyarır (tek iş kuralı tutarken bu durum oluşmaz).
  - *Geç ulaşan istek* aynı anahtarı taşır ve hiçbir şeyi değiştirmez (Ö-4b, Ö-7). Yeniden işe alınmış kişi bu yüzden kapanmaz; bu güvence Ö-4b'nin kabul maddesidir, o olmadan DL-6 kabul edilmez.
  - *Kesin ret:* iptalde istihdam iptal kalır, iş `Rejected` olur ve sağlık denetimi uyarır; bağda (hesap başkasına bağlanmış) önce bağlama anahtarı kapatılır (DL-8), sonra iş `Rejected` olur, geçmişe satır yazılmaz, kullanıcı nedeni görür.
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

- **Kapanış temizliği:** modül bitince ekran çizimleri ve yerel deneme verisi kaldırılır.
- BL-670…BL-677, BL-441 ve BL-452 (Ownership and Boundaries); BL-677 gelene dek A-3.
- **Backlog önerisi (BL kimliği TBD):** ortak web günlüğü kuralının öteki sayfalara yayılması ayrı iştir (XMC-001).
- BL-071: dizindeki pozisyon atamasının istihdam kaydından türetilmesi.
- Yöneticinin ekibini görmesi, birime göre daraltılmış İK görünümü, hatırlatma ve bekleyen işler sayfası.
