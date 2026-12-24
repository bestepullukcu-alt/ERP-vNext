# Ö-1: Onay motorunun gizli içerik işini taşıma

> **TASLAK, onay değil.** Taşıma, gönderme ya da kod izni vermez. Hazırlık tarihi: 2026-12-25.
> Deneme deposu yalnız okundu. Dosya kimlikleri karşılaştırıldı; **derleme ve test koşulmadı**. Saatler ajan süresidir ve tahmindir.
> İkinci sürüm: bağımsız inceleme işlendi. **Paketin yeni sürüm metni:** `o1-fu06-new-version-draft.md`; A-17 metninde ve saatte fark varsa o geçerlidir (12,5–20: devredilmiş işte başlatma sonucu +0,5–1).

## Kısa cevap

- Taşınacak **41 dosya** var (2 belge, 39 kod ve test). Ana dalla **metin çakışması yok** (ölçüldü).
- **Dal birleştirilmez, dosyalar taşınır.** Birleştirme 116 ilgisiz commit'i de getirir.
- FU06 numarası iki işe verilmiş. Öneri: numara gizli içerik işinde kalsın.
- A-17 (İK'nın kendi gönderme izni) FU06 paketine yeni sürüm ister.

## Ne ve neden

Ayşe'nin işe girişi reddedilirken yazılan gerekçe, bütün modüllerin ortak onay geçmişine düşmemeli. FU06 bunu motorda engeller ve motoru İK servisine açar.
İlk üç dilimi yazılmış ama yalnız deneme deposunda duruyor. Yeniden yazmak yerine taşınır.

## Ölçülen durum

| Konu | Sonuç |
|---|---|
| Kaynak | `lane/mod-0023-restricted-content` @ `e604ddb08` (2026-12-14) |
| Fark | `ce376a66f` ile arasında 41 dosya: 9 yeni, 32 değişen; +3397 / −79 satır |
| Uzak kopya | Deneme deposunda bu commit'i içeren uzak dal **görülmedi**: iş tek bilgisayarda duruyor olabilir |
| Ana dal | 32 dosyanın hepsi `origin/main` (`b321fb4b6`) içinde `ce376a66f`'deki hâliyle birebir aynı; 9 yeni dosya ana dalda yok |
| Ata | `ce376a66f` ana dalın atası **değil**; gerçek ortak ata `93cd3489c`, arada 116 commit var |

Çalışan paketi `ce376a66f`'yi "ortak ata" diye anıyor. Dosya içeriği için sonuç doğru, git geçmişi için değil.

**Taşınan bölüm:** DL-1 (izin listesi), DL-2 (kısıtlı şablon), DL-3 (okuma). **Yazılacak bölüm:** DL-4 ve DL-5 (19 madde). DL-6 (motorun kendi ekranları) Ö-1'de sayılmıyor.

## Dosya listesi

Kök `P/` = `services/Diten.Platform/src/`, `T/` = `services/Diten.Platform/tests/Diten.Platform.Application.Tests/`. **(Y)** yeni dosya.

| Yer | Dosyalar |
|---|---|
| Paket | `execution/domains/platform-shared-services/module-packs/MOD-0023-FU06-restricted-content.md` (Y); `…/kararlar/MOD-0023-FU06-restricted-content.karar.md` (Y) |
| MDM testi | `services/Diten.MdmService/tests/Diten.MdmService.Application.Tests/Workflow/PlatformProductIdentityWorkflowClientTests.cs` |
| `P/Diten.Platform.API/Security/` | `ConfiguredTrustedWorkflowStartAuthorizationPolicy.cs`, `TrustedServiceTokenValidationExtensions.cs`, `TrustedWorkflowConsumerRequestExecutor.cs` |
| `P/Diten.Platform.Application/Features/Workflow/` | `WorkflowModels.cs`, `WorkflowRestrictedContentReads.cs` (Y) |
| `…/Workflow/Commands/` | `CreateWorkflowDefinitionCommand.cs`, `PublishWorkflowDefinitionCommand.cs`, `WorkflowCatalogWrite.cs` (Y) |
| `…/Workflow/Handlers/CommandHandlers/` | `CreateSlaEscalationRuleHandler.cs`, `CreateWorkflowDefinitionHandler.cs`, `PublishWorkflowDefinitionHandler.cs` |
| `…/Workflow/Handlers/QueryHandlers/` | `GetMyWorkflowTasksHandler.cs`, `GetWorkflowInstanceByIdHandler.cs`, `GetWorkflowInstanceHistoryHandler.cs`, `GetWorkflowInstanceListHandler.cs`, `GetWorkflowInstancesByObjectsHandler.cs`, `GetWorkflowTaskListHandler.cs` |
| `…/Workflow/Operations/`, `Validators/` | `EnsureWorkflowTemplatesCommandLine.cs`, `WorkflowTemplateCatalog.cs`, `RestrictedWorkflowDefinitionRules.cs` (Y) |
| `P/Diten.Platform.Domain/` | `Entities/Workflow/WorkflowTemplate.cs`, `Entities/Workflow/WorkflowTemplateVersion.cs`, `Repositories/IWorkflowRepositories.cs` |
| `P/Diten.Platform.Infrastructure/` | `Persistence/Repositories/WorkflowRepositories.cs` |
| `T/Security/` | `TrustedServiceTokenValidationTests.cs`, `TrustedWorkflowConsumerSecurityTests.cs`, `TrustedWorkflowStartAuthorizationPolicyTests.cs` |
| `T/Workflow/` | `GetMyWorkflowTasksHandlerTests.cs`, `RestrictedContentDefinitionRulesTests.cs` (Y), `RestrictedContentFieldsArchitectureTests.cs` (Y), `RestrictedContentReadModelHttpMongoTests.cs` (Y), `RestrictedContentTemplateMongoTests.cs` (Y), `TrustedWorkflowCancellationMongoTests.cs`, `WorkflowCandidateDecisionMongoTests.cs`, `WorkflowCrossServiceTests.cs`, `WorkflowInstanceStartTests.cs`, `WorkflowRetentionReadMongoTests.cs`, `WorkflowStartRecoveryMongoTests.cs` |

## Ana dala henüz girmemiş dallarla çakışma

| Dal | Ortak dosya | Ne olur |
|---|---|---|
| `origin/chore/ct/wms-ct-01` ve `origin/feature/sce/` altında `mod-0186-rtest-01-…`, `mod-0192-dl4a-calc-core`, `mod-0173-…`, `mod-0178-fu02-…` | `TrustedServiceTokenValidationExtensions.cs` | **Tek gerçek çakışma.** Dosya beş dalda birebir aynı (`ae76c14f67e0`): aynı servis adı denetimini değiştiriyor (MOD-0012-FU01 kasa kitlesi). Sonra giren elle birleştirir |
| `origin/feature/pss/mod-0023-fu01-global-object-transition-gate-support` (son commit 2026-08-07) | `WorkflowModels.cs` | Eski dal; sahibi söylerse bakılır |
| `feature/pss/wf-s17-dl2-r2-wip` | `WorkflowModels.cs` ve iki test | Eski çalışma dalı; sahibi söylerse bakılır |
| `fix/workflow-approval-security`, `codex/ppm-portfolio-first-delivery` | `WorkflowModels.cs` | Aynı |
| MOD-0023-FU05 (onaylı, kodu yazılmamış) | Aynı motor dosyaları | Ö-1 sürerken başlamamalı |

## Taşıma yolu

1. **Tarama, sonra yedek.** Dal gönderilince uzakta olmayan **16 commit** herkese açık depoya çıkar (yerel bilgiye göre). Sır, e-posta ve kişi adı taraması bu 16 commit'in tamamında yapılır.
   Ön tarama (2026-12-25): özel anahtar yok; e-posta yalnız bir `example.test`. İki test sabiti `secret` adını taşıyor, gözle bakılmalı. **Kişi adı taranmadı.**
   Gönderilen kesin commit `e604ddb08`'dir; sahibin sözünde de o yazar.
2. Yeni dal **bugünkü ana daldan** açılır. Önce yalnız **iki belge** alınır: paket ve karar kaydı.
3. Pakete A-17 metni eklenir, incelenir, sahip «onayla» der. Onaylı paket olmadan kod alınmaz (`AGENTS.md` Çekirdek 7).
4. **39 kod ve test dosyası** `ce376a66f..e604ddb08` farkından tek commit'le alınır; mesajda kaynak yazılır, başka değişiklik eklenmez.
5. Dosya kimlikleri kaynakla karşılaştırılır (39/39 aynı). Platform, MDM ve kimlik servisi testleri koşar.
6. A-17, DL-4 ve DL-5 ayrı commit'lerde yazılır.
7. **Geri alma.** 39 dosya tek commit olduğu için geri alınabilir. Kısıtlı bir şablon **kurulduktan sonra** geri alma güvenli değildir: eski kod işareti tanımaz ve metni kabul eder. Önce o şablonun yeni işleri durdurulur.

**Uyarı:** kısıtlı bir şablon DL-5 bitmeden kullanıma açılmaz. O güne kadar şablon "gizli" görünür ama motor metni hâlâ kabul eder.

## A-17: pakete girecek metin

> **Güvenilir başlatmada istenen izin.** `TrustedWorkflowStartAuthorization` girdisine isteğe bağlı `RequiredPermission` alanı eklenir. Alan boşsa gönderen kullanıcıda
> bugünkü gibi `platform.workflow.instances.start` aranır. Doluysa **onun yerine** yalnız bu izin aranır. İK girdisi: `mod0251.employee.submit`.
>
> 1. İstemcinin hiçbir girdisinde alan dolu değilse bugünkü denetim bugünkü yerinde kalır; MDM için sıra ve yanıtlar değişmez.
> 2. İstemcinin dolu girdisi varsa denetim, istek gövdesi okunup **tam eşleşen** girdi bulunduktan sonra yapılır. Eşleşme bugünkü beş alana bakar.
> 3. Eşleşen girdi yoksa yanıt `WORKFLOW_TRUSTED_START_FORBIDDEN`, izin yoksa 403 `WORKFLOW_DELEGATED_USER_FORBIDDEN` olur. İkisinde de kayıt oluşmaz.
> 4. Alan yalnız kısıtlı şablonda geçerlidir. Şablonu `WorkflowInstanceStartCoordinator` okur; denetim orada, kayıt oluşmadan yapılır. Dolu girdi kısıtlı olmayan şablona giderse başlatma reddedilir.
> 5. Boşluk, joker ya da denetim karakteri taşıyan izin adı servisi açılışta durdurur (`WORKFLOW_TRUSTED_START_AUTHORIZATION_CONFIGURATION_INVALID`).
> 6. Bu izin genel başlatma ucunda hiçbir şey açmaz. Güvenilir iptal değişmez: başlatan olmak yeter.

**Neden paket yazıldığından biraz büyük:** kod bugün izne gövdeyi **okumadan önce** bakıyor. O anda hangi onay türü istendiği bilinmiyor. Bu yüzden yalnız alan eklemek yetmez, denetimin yeri de değişir.

**Ek dosyalar** (41 dosyanın dışında): `Configuration/TrustedWorkflowStartAuthorizationOptions.cs`, `ITrustedWorkflowStartAuthorizationPolicy.cs`, `StartTrustedWorkflowInstanceCommand.cs` (bugün gönderenin izinlerini taşımıyor),
`StartTrustedWorkflowInstanceHandler.cs`, `WorkflowInstanceStartCoordinator.cs` ve arayüzü `IWorkflowInstanceStartCoordinator.cs`. Arayüz değişirse `ItemActivationTrustedStartAuthorizationTests.cs` de uzlaştırılır.

## Kiracı ve yetki

Servis belirtecinin kiracısı ile gönderen kullanıcının kiracısı aynı olmalıdır; değilse 403. Bu denetim değişmez. İzin listesi yapılandırmadadır, kiracı değiştiremez.

## Kabul maddeleri (A-17 için eklenecek; numara pakette verilir)

1. Yalnız `mod0251.employee.submit` taşıyan kullanıcıyla İK girdisi başlar. İzni alınan kullanıcı **yeni belirteçle** 403 alır; denetim belirtece baktığı için eski belirteç süresi dolana dek geçer.
2. Aynı kullanıcı genel başlatma ucunda 403 alır.
3. Yalnız `platform.workflow.instances.start` taşıyan kullanıcı İK girdisini başlatamaz.
4. MDM girdisi için bütün eski testler değişmeden geçer; izinsiz kullanıcıya bozuk gövdede de 403 döner.
5. Dolu girdi kısıtlı olmayan şablonla reddedilir. 6. Bozuk izin adıyla servis açılmaz.

Taşıma için: 39/39 kod ve test dosyasının kimliği aynı; FU06'nın 13 maddesi ana dalda yeniden yeşil.

## Test ve sabotaj

| Bozulan | Kırılması gereken |
|---|---|
| Dolu alan yok sayılır, eski izin aranır | 1 ve 3 |
| İki izinden biri yeterli sayılır | 3 |
| Denetim eşleşmeden önce, istemcinin herhangi bir girdisine bakar | Başka türün girdisiyle yapılan deneme |
| Koordinatördeki kısıtlı şablon denetimi kaldırılır | 5 (koordinatörün kendi testi) |

## Kimlik çakışması

| İş | Nerede | Durum |
|---|---|---|
| Gizli içerik ve İK servis yolu | Deneme deposu, 2026-12-09'dan beri | Paket, karar kaydı ve üç dilim kod |
| Görevi yalnız başlatan iptal eder | Ana dal, sahip kararı 2026-12-09 (`docs/records/decisions/2026-12/mod0168-fu01-owner-decisions-01.md:40-54`) | Yalnız karar; paket, kayıt satırı ve kod yok |

**Öneri:** FU06 gizli içerikte kalır; iptal kuralı yeni numara alır (**ID: ayrılacak**). Kod, dal ve test adları FU06 ile yazılmış; öteki iş yalnız metin.
**Karşı görüş:** ana daldaki kayıt bir sahip kararıdır. Bu yüzden değişikliği sahip onaylar ve o ekibe haber verilir.

Düzeltilecek yerler: o karar kaydına ek not, `MOD-0168-FU01-pre-order-mobile-hardening.md` (655, 666, 667, 734, 815) ve kayıt defterine FU06 satırı. MOD-0168-FU01 paketi değişirse onayı da yenilenir.

İki kural birlikte yaşar, bir istisnayla: iptal kuralı `definitions.manage` taşıyan yöneticiye izin verir; kısıtlı görevde genel iptal **yönetici için de** 409'dur (FU06 AC-34).

**Keşif:** `--discover "workflow restricted content"`: çıkış 3, yalnız Gateway yolları; rapor `8d88f18affac…`. `--discover "workflow task cancel initiator rule"`: çıkış 3, en yakın MOD-0018-FU24; rapor `9c00345a1130…`

## Saat

| Parça | Çalışan paketi ve plan | Bu taslak |
|---|---|---|
| Taşıma ve yeşil koşu | 2–4 | 2–4 |
| A-17 | 1 | 2–3 |
| DL-4 ve DL-5 | 8–12 | 8–12 |
| **Toplam** | **11–17** | **12–19** |

## Bekleyen iş

Taşıma: Ö-4a ve Ö-4b. Bütünü: Çalışan DL-4.

## Sahibe düşen onay

Dört **ayrı** söz (`owner-permissions-xmc001.md`): (a) deneme dalını yedekleme, (b) iki belgeyi yeni dala alma, (c) FU06 numarası, (d) iptal kuralına yeni numara ve o ekibin belgeleri.
Sonra A-17'li yeni sürüme «onayla»; kod ancak ondan sonra taşınır.

Deneme dalındaki bir commit notu (`7ed4bdd80`, 2026-12-10) sahip onayından söz ediyor. Ama ne bu depoda ne o dalda onay **satırı** var; onay varsayılmaz.
**Takvime etkisi:** plan taşımayı 29–30 Aralık'a koyuyor. FU06'nın yeni sürümü o güne kadar onaylanmazsa taşıma da, onu bekleyen Ö-4a ve Çalışan DL-3 de kayar.

## Açık sorular

1. İptal kuralının yeni numarasını kim ayıracak: ön sipariş ekibi mi, CT mi? **Öneri:** o ekip.
2. FU06'nın 27. maddesi ortak denetim koduna (MOD-0021, `ClientCorrelation`) dokunmadan kapanır mı? Bilinmiyor; kapanmazsa ayrı izin istenir.
3. DL-6 (motorun kendi görev ekranları) ne zaman? Yapılmazsa o ekranda metin kutusu görünür ama motor metni reddeder.
