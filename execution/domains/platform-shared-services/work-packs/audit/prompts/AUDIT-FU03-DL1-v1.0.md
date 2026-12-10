@[.antigravity/agents/backend-architect.md]
WP: AUDIT-FU03-DL1 · Prompt PSS-AUDIT-FU03-DL1-P v1.0
Repository: /Users/alitufanoglu/ERP-vNext · Branch: feature/pss/mod-0021-fu03-dl1 · Expected HEAD: a0e91aea2d163942ea5c8a47b54ff671f5727a8f · Worktree: /Users/alitufanoglu/ERP-vNext/.claude/worktrees/mod0021-fu03-dl1
Risk: HIGH · §9.1 sinyalleri: sözleşme, denetim, kiracı
Görev sınıfı: ürün · Paket: execution/domains/platform-shared-services/module-packs/MOD-0021-FU03-central-audit-forwarder-extensions.md
İzinli yollar: services/Diten.Building.Blocks/src/Diten.BuildingBlocks.CentralAudit/**, services/Diten.Building.Blocks/src/Diten.BuildingBlocks.CentralAudit.Core/**, services/Diten.Building.Blocks/Diten.BuildingBlocks.CentralAudit.Tests/CentralAuditCommandRunnerTests.cs, services/Diten.Building.Blocks/Diten.BuildingBlocks.CentralAudit.Tests/CentralAuditCoreAssemblyTests.cs, tests/architecture/TenantArchitecture.ArchitectureTests/AuditTrailStandardTests.cs, tests/architecture/TenantArchitecture.ArchitectureTests/AuditTrailStandard/AuditTrailMeasurement.cs
Korunan yollar: .antigravity/**, AGENTS.md, execution/**, docs/**, tests/architecture/audit-ledger/**, services/Diten.Building.Blocks/src/Diten.BuildingBlocks.CentralAudit.Abstractions/**, services/Diten.Building.Blocks/Diten.BuildingBlocks.CentralAudit.Tests/CentralAuditBehaviorTests.cs, services/Diten.Building.Blocks/Diten.BuildingBlocks.CentralAudit.Tests/CentralAuditDispatcherTests.cs, services/Diten.Building.Blocks/Diten.BuildingBlocks.CentralAudit.Tests/CentralAuditOutboxInitializerTests.cs, services/Diten.Building.Blocks/Diten.BuildingBlocks.CentralAudit.Tests/TestCommands.cs, services/Diten.Building.Blocks/Diten.BuildingBlocks.CentralAudit.Tests/TestKit.cs, services/Diten.Building.Blocks/Diten.BuildingBlocks.CentralAudit.Tests/Diten.BuildingBlocks.CentralAudit.Tests.csproj, services/Diten.CrmService/**, services/Diten.SupplyChainService/**, services/Diten.ProcurementService/**, services/Diten.InventoryService/**, services/Diten.PvgService/**, services/Diten.Platform/**, services/Diten.MdmService/**, services/Diten.AuthService/**, .github/**, gateway/**, frontend/**
Kapsanan dilim: DL-1

Önce oku (sırayla):
1. execution/domains/platform-shared-services/module-packs/MOD-0021-FU03-central-audit-forwarder-extensions.md — DL-1 bölümleri: Owned Objects (DL-1 satırları), Repo Scope ("Ortak kütüphane — mevcut / planlanan / testler", "K-10 kararı gereği — DL-1'de (AC-38)"), Protected Paths, Runtime Constraints ("Tek davranış", "Arayüz uyumu", "İç erişim", "Değer sızıntısı yok"), Backend File Convention, G-a — MediatR'sız servis için public yüzey, Acceptance Criteria AC-1…AC-5, AC-24, AC-30, AC-38, Test Expectations, Sahip Kararları K-3 ve K-10, Teslim dilimleri
2. execution/approvals/approvals.tsv — satır 163, paket onayı (sha256 3dc65ab1…, HIGH, onaylayan bestepullukcu-alt)
3. AGENTS.md
4. .antigravity/rules/audit-trail-standard.md
5. .antigravity/rules/multi-tenancy.md
6. .antigravity/rules/git-safety.md
7. .antigravity/rules/cross-module-change-consent.md
8. services/Diten.Building.Blocks/src/Diten.BuildingBlocks.CentralAudit/CentralAuditRecorder.cs — statik CentralAuditTransaction (:14-31), Ambient (:55), Begin (:82), EnlistAsync (:123), CompleteAsync (:143), AbandonAsync (:180), PendingCentralAuditEvent (:218)
9. services/Diten.Building.Blocks/src/Diten.BuildingBlocks.CentralAudit/CentralAuditBehavior.cs — bugünkü akış ve Succeeded(response) kuralı (:69-84)
10. services/Diten.Building.Blocks/src/Diten.BuildingBlocks.CentralAudit/CentralAuditServiceCollectionExtensions.cs — AddCentralAudit (:42)
11. services/Diten.Building.Blocks/src/Diten.BuildingBlocks.CentralAudit/Diten.BuildingBlocks.CentralAudit.csproj — MediatR 12.3.0 (:16), InternalsVisibleTo (:32)
12. services/Diten.Building.Blocks/Diten.BuildingBlocks.CentralAudit.Tests/TestKit.cs — bellek içi depo ve işlem modeli
13. services/Diten.Building.Blocks/Diten.BuildingBlocks.CentralAudit.Tests/CentralAuditBehaviorTests.cs — iç Begin çağrısı (:201)
14. tests/architecture/TenantArchitecture.ArchitectureTests/AuditTrailStandardTests.cs — yazıcı izi denetimi (:425-440), işaret izi (:446-477), SourceType fikstür kalıbı (:940)
15. tests/architecture/TenantArchitecture.ArchitectureTests/AuditTrailStandard/AuditTrailMeasurement.cs — WriteMemberExists, RegistrationEntryPoints

Sözleşme yüzeyleri:
- API: «Yeni HTTP ucu, izin, menü, rota, ekran, MediatR komutu ya da iş varlığı **yoktur**.» (execution/domains/platform-shared-services/module-packs/MOD-0021-FU03-central-audit-forwarder-extensions.md:115)
- İzin: «- Yeni insan HTTP yüzeyi ya da izin anahtarı yoktur.» (execution/domains/platform-shared-services/module-packs/MOD-0021-FU03-central-audit-forwarder-extensions.md:389)
- Test: «- [ ] AC-1 (zorunlu) — DL-1: `Diten.BuildingBlocks.CentralAudit.Core` MediatR'a referans vermez; test `Core_assembly_does_not_reference_MediatR`.» (execution/domains/platform-shared-services/module-packs/MOD-0021-FU03-central-audit-forwarder-extensions.md:621)
- Sabotaj: «- **Test (sabotaj).** `Core_assembly_does_not_reference_MediatR` (sabotaj: çekirdek csproj'a MediatR paketi → kırmızı) ·» (execution/domains/platform-shared-services/module-packs/MOD-0021-FU03-central-audit-forwarder-extensions.md:432)

Keşif: inceleme gerekli · rapor docs/records/audits/2026-12/mod-0021-fu03-dl1/DISCOVERY.txt@a0e91aea2 · sha256 cf8a56202a03b69a383efa8c86255f635ef0769d4465f730cbd1ca15a260c65e
Keşif kararı 1: parent — kayıt satırı MOD-0021-FU03 bu işin kendi kimliğidir (parent MOD-0021); bu iş paketin DL-1 dilimidir, yeni modül açılmaz
Keşif kararı 2: parent — paket MOD-0021-FU03-central-audit-forwarder-extensions bu işin yetki paketidir (sha256 3dc65ab1…, approvals.tsv:163); öteki ref'lerdeki kopyalar aynı paketin dallardaki sürümleridir, ayrı iş değildir
Keşif kararı 3: parent — gateway 'audit' rotası (port 5057) üst modül MOD-0021'in mevcut Platform denetim yüzeyidir; DL-1 rota, uç ya da gateway değişikliği yapmaz

Hedef ajan giriş alanları (§17.4, backend-architect):
- Hedef servis ve proje yolları: ortak kütüphane Diten.BuildingBlocks.CentralAudit (mevcut, MediatR bağdaştırıcısı) ve yeni Diten.BuildingBlocks.CentralAudit.Core (MediatR'sız) · test projesi services/Diten.Building.Blocks/Diten.BuildingBlocks.CentralAudit.Tests · mimari test projesi tests/architecture/TenantArchitecture.ArchitectureTests
- Aggregate / alanlar: yok; outbox satırının alanları ve durumları DL-1'de değişmez
- Komut / sorgu listesi: yeni MediatR komutu, sorgusu, handler ya da validator yok; yeni public yüzey ICentralAuditCommandRunner.RunAsync<T>, CentralAuditEnding, AddCentralAuditCore<TScope>
- Neden kodları: yok (red ve neden kodları DL-2)
- Doğrulayıcı kuralları: yok
- İzin anahtarları: yok
- Response<T> ve CustomBaseController: uygulanmaz (uç yok)
- Alt ajan yönlendirmesi: kullanıcıya görünen metin yok; l10n gerekmez

NE: MOD-0021-FU03 DL-1 — paketin Teslim dilimleri tablosundaki DL-1 satırı (G-a). (1) Yeni proje services/Diten.Building.Blocks/src/Diten.BuildingBlocks.CentralAudit.Core (MediatR'a referans vermez): kaydedici, depo, gönderici, istemci, seçenekler ve eşleme mevcut projeden buraya taşınır; ad alanı Diten.BuildingBlocks.CentralAudit korunur; taşınan internal üyeler internal kalır; Core csproj'u InternalsVisibleTo yalnız Diten.BuildingBlocks.CentralAudit.Tests'e verir. (2) Tek çekirdek ICentralAuditCommandRunner / CentralAuditCommandRunner: RunAsync<T>(ICentralAuditDeclaration, string requestType, Func<CancellationToken, Task<T>> body, Func<T, CentralAuditEnding> classify, CancellationToken) — Begin → Ambient ayarla → gövde → finally ile Ambient geri al → sınıflandır → Complete / Abandon. CentralAuditEnding: Succeeded(entityId, changedFields?) ya da NotSucceeded; başarısızlığın sınıfını taşımaz. Tutamaç (handle) API'si açılmaz. (3) CentralAuditBehavior<,> yalnız RunAsync(declaration, typeof(TRequest).Name, _ => next(), classify) çağırır; sınıflandırma bugünkü Succeeded(response) kuralıdır; davranışın kurucusu kaydediciyi almaz. (4) AddCentralAuditCore<TScope> çekirdeği pipeline davranışı kaydetmeden kaydeder; AddCentralAudit<TScope> = çekirdek + davranış, imzası aynı. (5) Mevcut proje Core'a ProjectReference verir; tüketicilerin csproj'u değişmez (geçişli referans). (6) Mimari test (K-10): AuditTrailStandardTests.cs içinde koşucuyu çağıran bellek içi SourceType fikstürü yol b yazıcı izi olarak tanınır. Kabul: AC-1…AC-5, AC-24, AC-30, AC-38.
NEDEN: PVG (MOD-0230) MediatR kullanmaz ve merkezi denetim kütüphanesinin tek girişi bugün MediatR pipeline davranışıdır (G-a). Sahip K-3'te (2026-12-07) «Evet, genişletilsin» dedi: kütüphane MediatR'sız servisler için public yüzeyle genişler, PVG MediatR'a geçmez. K-10'da (2026-12-08) mimari testin koşucu çağrısını yazıcı izi sayması kararlaştı. Paket 3dc65ab1 HIGH onaylıdır (approvals.tsv:163). MOD-0021 sahibi 2026-12-09'da DL-1 kodu için «Evet, biz yazalım» dedi (CT · Destek aktarımı). DL-1 sonraki dilimlerin (DL-2…DL-4) tabanıdır.
NASIL:
- Makine yükü: her dotnet build / test komutundan önce uptime koş; 1 dakikalık yük 12'den büyükse 60 saniye bekle ve yeniden ölç; 12'nin altına inmeden derleme başlatma. Testleri proje proje ve filtreyle koş; çözüm genelinde dotnet test yok.
- Önce taban çizgisi (değişiklik yapmadan): DOĞRULA 1–5'in komutları; her biri için geçen / kalan / atlanan sayılarını ve kütüphane test projesindeki mevcut üç dosyanın olgu sayılarını yaz.
- Sahipli Mongo: tüketici testleri DITEN_TEST_MONGOD="$(command -v mongod)" ve DITEN_REQUIRE_OWNED_MONGO=1 ile koşar; test atlanmaz, mongod yoksa kırmızı verir. Uygulama portu 27017 yasak; yeni veritabanı adı açılmaz.
- Sıra (önerilen): (a) Core projesi ve taşıma (derleme yeşil, mevcut testler değişmeden yeşil); (b) CentralAuditEnding ve koşucu; (c) davranışın koşucuya inceltilmesi; (d) AddCentralAuditCore; (e) yeni testler (CentralAuditCommandRunnerTests.cs, CentralAuditCoreAssemblyTests.cs); (f) mimari test fikstürü (AC-38); (g) sabotajlar; (h) tüketici takımları ve Release derlemesi.
- Bir dosyada bir public tür. Core dosyaları paketin Repo Scope "Ortak kütüphane — planlanan" listesindeki DL-1 adlarıdır (CentralAuditCommandRunner.cs, ICentralAuditCommandRunner.cs, CentralAuditEnding.cs, CentralAuditCoreServiceCollectionExtensions.cs ve taşınan türler); DL-2…DL-5 dosyaları bu dilimde açılmaz.
- Test adları paketten aynen: Core_assembly_does_not_reference_MediatR, Runner_body_enlisting_in_a_transaction_writes_the_row_in_that_transaction, AddCentralAuditCore_registers_no_pipeline_behavior, Behavior_takes_only_the_runner_and_has_no_recorder_dependency, Runner_and_behavior_write_identical_rows_for_the_same_declaration, Runner_restores_ambient_when_the_body_throws, Outbox_store_interface_members_are_exactly_the_v1_set. AC-38 testinin adı (DoR): RunnerCall_InSourceTypeFixture_CountsAsWriterTrail.
- AC-2 testi MediatR'sız bir host kurar: yalnız AddCentralAuditCore<TScope> çağrılır (AddCentralAudit değil), koşucu DI'dan alınır ve TestKit'in bellek içi deposu kullanılır; gövde işlem içinde EnlistAsync çağırır ve satırın o işlemde yazıldığı ölçülür.
- AC-30: Outbox_store_interface_members_are_exactly_the_v1_set yansıma ile ICentralAuditOutboxStore'un bugünkü üye kümesini sabit listeyle karşılaştırır; arayüz değişmez, varsayılan üye eklenmez. InternalsVisibleTo yalnız test projesine verilir (MediatR bağdaştırıcı projesine değil) ve bu da testte ölçülür.
- AC-38: fikstür kalıbı AuditTrailStandardTests.cs:940'taki SourceType örneğidir; üretim kodu ve defter (tests/architecture/audit-ledger/**) değişmez. Yazıcı izi tanıması AuditTrailMeasurement.cs'de ya da testte yapılır; mevcut mimari testlerin beklentileri değişmez.
- Geçici sabotaj düzenlemeleri (her biri ayrı uygulanır, kalıcı farkta görünmez, geri alınır): paketin G-a "Test (sabotaj)" maddesindeki yedi sabotaj (Core csproj'a MediatR paketi; davranış kurucusuna kaydedici geri; davranışta Begin kopyası ile farklı RequestType; koşucuda finally kaldırılır; koşucuda Ambient ayarlanmaz; çekirdek uzantıya davranış kaydı; arayüze bir üye eklenir) ve AC-38 için iki sabotaj (tanıma kaldırılır; fikstürden koşucu çağrısı çıkarılır). Sabotaj kuralı: her sabotaj üretim kodunu ya da ölçüm kodunu bozar, test sahtesini değil; adı verilen test kırmızı görülür, geri alınır, yeşil görülür. Derleme hatası kırmızı sayılmaz (AC-1 sabotajı derlenir: yalnız PackageReference eklenir).
- AC-4 (süreç): git diff --name-only a0e91aea2d163942ea5c8a47b54ff671f5727a8f..HEAD -- services/Diten.CrmService services/Diten.SupplyChainService services/Diten.ProcurementService services/Diten.InventoryService boş; çıktıyı rapora koy.
- AC-24 (süreç): git diff --exit-code a0e91aea2d163942ea5c8a47b54ff671f5727a8f..HEAD -- tests/architecture/audit-ledger/ çıkış 0.
- Kapsam farkı: git diff --name-only a0e91aea2d163942ea5c8a47b54ff671f5727a8f..HEAD yalnız İzinli yolları gösterir; çıktıyı rapora koy. Taban Expected HEAD'dir; Expected HEAD'in main'e göre taşıdığı CT dosyaları (kuyruk, kayıt satırları, keşif raporu) DL-1 farkı değildir.
- Paket onayı: python3 scripts/pack_approval.py check execution/domains/platform-shared-services/module-packs/MOD-0021-FU03-central-audit-forwarder-extensions.md --ref HEAD → çıkış 0; çıktıyı rapora koy.
- Gizli bilgi: iç API anahtarı, jeton ve kiracı verisi hiçbir günlüğe, test çıktısına ya da rapora yazılmaz.
- Commit ve teslim: kendi dalında yerel commit(ler), yalnız açık dosya yollarıyla stage; push ve PR yok; bitince dur ve CT'ye dal adı, HEAD sha'sı ve test sonuçlarını bildir.
YAPMA:
- İzinli yollar dışında kalıcı değişiklik; özellikle Abstractions projesi, mevcut kütüphane test dosyaları ve test csproj'u, dört tüketici servis, Platform, PvgService, defter, CI, gateway, frontend, docs, execution.
- DL-2…DL-6 işleri: ICentralAuditRegulated, ClassifyFailure, CentralAuditFailureClass, Outcome / FailureReason / ChangedFields / EventName alanları, PendingV2 / AwaitingCommandV2, DeclareNoChange, CentralAuditNotEnlistedException, okuma kaydı, ParsePrefixedGuid, Platform enum'ları.
- ICentralAuditOutboxStore'a üye (varsayılan üye dahil) eklemek ya da imzasını değiştirmek; outbox satır biçimini değiştirmek.
- Tutamaç (handle) API'si; MediatR bağdaştırıcı projesine iç erişim; Core'dan MediatR'a referans.
- Mevcut testlerin beklenen değerlerini kendi kodunu geçirmek için değiştirmek.
- Push, PR, merge, dal değiştirme, stash, reset, rebase, force.
DOĞRULA: (komutlar worktree kökünde; her dotnet komutundan önce uptime; Mongo testleri NASIL'daki iki değişkenle)
1. dotnet test services/Diten.Building.Blocks/Diten.BuildingBlocks.CentralAudit.Tests/Diten.BuildingBlocks.CentralAudit.Tests.csproj -c Debug --logger "trx;LogFileName=fu03-dl1-lib.trx" → 0 failed; NotExecuted 0; sayı = taban + yeni testler; mevcut üç dosyanın olgu sayıları taban ile aynı.
2. dotnet test tests/architecture/TenantArchitecture.ArchitectureTests/TenantArchitecture.ArchitectureTests.csproj -c Debug --filter "FullyQualifiedName~AuditTrailStandard" → 0 failed (AC-24, AC-38).
3. dotnet test services/Diten.CrmService/tests/Diten.CrmService.Application.Tests/Diten.CrmService.Application.Tests.csproj -c Debug --filter "FullyQualifiedName~CentralAudit" → 0 failed; NotExecuted 0.
4. dotnet test services/Diten.SupplyChainService/tests/Diten.SupplyChainService.Tests/Diten.SupplyChainService.Tests.csproj -c Debug --filter "FullyQualifiedName~CentralAudit" ve dotnet test services/Diten.InventoryService/tests/Diten.InventoryService.Tests/Diten.InventoryService.Tests.csproj -c Debug --filter "FullyQualifiedName~CentralAudit" → 0 failed; NotExecuted 0.
5. dotnet test services/Diten.ProcurementService/tests/Diten.ProcurementService.Api.Tests/Diten.ProcurementService.Api.Tests.csproj -c Debug --filter "FullyQualifiedName~CentralAudit" → 0 failed (filtre 0 test bulursa sayıyı yaz; Procurement kanıtı DOĞRULA 7'deki Release derlemesidir).
6. dotnet build services/Diten.Platform/tests/Diten.Platform.Application.Tests/Diten.Platform.Application.Tests.csproj -c Debug → 0 hata (kütüphaneye başvuran Platform test projesi derlenir; dosyası düzenlenmez).
7. dotnet build -c Release: services/Diten.Building.Blocks/src/Diten.BuildingBlocks.CentralAudit.Core/Diten.BuildingBlocks.CentralAudit.Core.csproj, services/Diten.Building.Blocks/src/Diten.BuildingBlocks.CentralAudit/Diten.BuildingBlocks.CentralAudit.csproj ve dört tüketicinin Api projeleri → 0 hata.
8. AC başına kanıt: AC-1, AC-2, AC-3, AC-5, AC-30, AC-38 için test adı ve sonucu; AC-4 ve AC-24 için diff çıktısı ve takım sonuçları.
Sabotajlar (her biri geçici; kırmızı test adlarını raporla):
9. NASIL'daki dokuz sabotaj — "boz, kırmızı, geri koy, yeşil"; her biri DOĞRULA 1 ya da 2'nin komutu, testin adıyla filtrelenerek.
10. git diff --check temiz; kapsam farkı yalnız İzinli yollar.
Durma koşulları:
- Worktree HEAD Expected HEAD'den farklı, dal farklı ya da başlangıçta kirli dosya → DUR.
- Tabanda DOĞRULA 1–5'te kırmızı ya da atlanan test → değişiklik yapmadan DUR ve adıyla raporla.
- İş İzinli yolların dışında kalıcı değişiklik gerektiriyorsa (tüketici servis, Abstractions, mevcut test dosyası, test csproj'u, Platform, defter) → DUR ve adıyla raporla (XMC-001).
- Taşıma bir tüketicinin kaynağını ya da csproj'unu değiştirmeyi gerektiriyorsa → DUR.
- Paket, sahip kararları ya da kod arasında çözülmeyen çelişki → DUR.
- Bir sabotaj adı verilen testi kırmızı yapmıyorsa ya da geri alma sonrası yeşile dönmüyorsa → DUR ve raporla.
- Değişiklik sonrası mevcut bir test kırılırsa → testi düzeltmeden DUR ve adıyla raporla.
- Mongo testleri atlanıyorsa ya da sahipli mongod başlamıyorsa → DUR.
- 1 dakikalık yük 15 dakika boyunca 12'nin altına inmiyorsa → DUR ve uptime çıktılarıyla raporla.
- pack_approval.py check çıkış 0 vermezse → DUR ve çıktıyı raporla.
- Commit dışında push, PR, merge gerekirse → DUR.
Rapor formatı: SOP §22 yapılandırılmış rapor (Agent Verdict · Branch / HEAD · Worktree status · Changed files · Contract flow · Failure paths · Tests (taban ve son sayılar, proje başına) · Persistence evidence (sahipli Mongo koştu, atlanmadı) · Security/RBAC/Tenant evidence (kiracı kapsamı değişmedi, sızıntı yok) · Sabotaj başına kırmızı test adı · AC başına durum · pack_approval check çıktısı · AC-4 / AC-24 / kapsam diff çıktıları).
